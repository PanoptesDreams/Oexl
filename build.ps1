[CmdletBinding()]
param(
    [ValidateSet('Debug', 'Release')]
    [string] $Configuration = 'Release',

    [string] $OutputPath = '',

    [ValidatePattern('^[A-Za-z_][A-Za-z0-9_.-]*$')]
    [string] $AssemblyName = 'Oexl',

    [switch] $CheckOnly
)

$ErrorActionPreference = 'Stop'
$repoRoot = [System.IO.Path]::GetFullPath($PSScriptRoot)
$solutionPath = Join-Path $repoRoot 'Oexl.sln'
$projectPath = Join-Path $repoRoot 'Oexl\Oexl.vbproj'
$packagesRoot = Join-Path $repoRoot 'packages'

function Find-MSBuild {
    $onPath = Get-Command 'MSBuild.exe' -ErrorAction SilentlyContinue
    if ($null -ne $onPath) {
        return $onPath.Source
    }

    $programFilesX86 = [System.Environment]::GetFolderPath([System.Environment+SpecialFolder]::ProgramFilesX86)
    $vswhere = Join-Path $programFilesX86 'Microsoft Visual Studio\Installer\vswhere.exe'
    if (Test-Path -LiteralPath $vswhere) {
        try {
            $installations = & $vswhere -latest -products '*' -requires Microsoft.Component.MSBuild -find 'MSBuild\**\Bin\MSBuild.exe' 2>$null
            $match = $installations | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
            if ($null -ne $match) {
                return $match
            }
        } catch {
            # Continue with standard install paths if vswhere cannot be launched.
        }
    }

    $versions = @(
        @{ Year = '2026'; Toolset = 'Current' },
        @{ Year = '18'; Toolset = 'Current' },
        @{ Year = '2022'; Toolset = 'Current' },
        @{ Year = '2019'; Toolset = 'Current' },
        @{ Year = '2017'; Toolset = '15.0' }
    )
    $editions = @('BuildTools', 'Community', 'Professional', 'Enterprise')
    $roots = @($programFilesX86, [System.Environment]::GetFolderPath([System.Environment+SpecialFolder]::ProgramFiles)) | Select-Object -Unique
    foreach ($root in $roots) {
        foreach ($version in $versions) {
            foreach ($edition in $editions) {
                $candidate = Join-Path $root ("Microsoft Visual Studio\{0}\{1}\MSBuild\{2}\Bin\MSBuild.exe" -f $version.Year, $edition, $version.Toolset)
                if (Test-Path -LiteralPath $candidate) {
                    return $candidate
                }
            }
        }
    }

    throw 'MSBuild.exe was not found. Install a supported Visual Studio Build Tools release with the .NET desktop build tools, or add MSBuild.exe to PATH.'
}

function Assert-RequiredFile([string] $Path, [string] $Description) {
    if (-not (Test-Path -LiteralPath $Path -PathType Leaf)) {
        throw ("Required {0} is missing: {1}" -f $Description, $Path)
    }
}

Assert-RequiredFile $solutionPath 'Oexl solution'
Assert-RequiredFile $projectPath 'Oexl Visual Basic project'

$targetingPack = Join-Path ([System.Environment]::GetFolderPath([System.Environment+SpecialFolder]::ProgramFilesX86)) 'Reference Assemblies\Microsoft\Framework\.NETFramework\v4.8.1'
if (-not (Test-Path -LiteralPath $targetingPack -PathType Container)) {
    throw 'The .NET Framework 4.8.1 Developer Pack targeting assemblies are missing. Install the .NET Framework 4.8.1 Developer Pack, then rerun this command.'
}

function Get-MissingPackageFiles {
    $projectXml = [xml](Get-Content -LiteralPath $projectPath -Raw)
    foreach ($hintPath in $projectXml.SelectNodes("//*[local-name()='HintPath']")) {
        $relativePackagePath = $hintPath.InnerText -replace '^\.\.\\packages\\', '' -replace '/', '\\'
        $packageFile = Join-Path $packagesRoot $relativePackagePath
        if (-not (Test-Path -LiteralPath $packageFile -PathType Leaf)) { $packageFile }
    }
    $webViewTargets = Join-Path $packagesRoot 'Microsoft.Web.WebView2.1.0.2151.40\build\Microsoft.Web.WebView2.targets'
    if (-not (Test-Path -LiteralPath $webViewTargets -PathType Leaf)) { $webViewTargets }
}

$msbuild = Find-MSBuild
Write-Host ("MSBuild: {0}" -f $msbuild)
Write-Host 'Target framework: .NET Framework 4.8.1'

$missingPackages = @(Get-MissingPackageFiles)
if ($missingPackages.Count -gt 0) {
    if ($CheckOnly) {
        throw ("NuGet files are missing. Run build.ps1 to restore them. First missing file: {0}" -f $missingPackages[0])
    }
    Write-Host 'Restoring pinned NuGet packages into the repository packages folder.'
    & $msbuild $solutionPath /t:Restore /p:RestorePackagesConfig=true /nologo /verbosity:minimal
    if ($LASTEXITCODE -ne 0) {
        throw ("NuGet restore failed with exit code {0}." -f $LASTEXITCODE)
    }
    $missingPackages = @(Get-MissingPackageFiles)
    if ($missingPackages.Count -gt 0) {
        throw ("NuGet restore left required files missing. First missing file: {0}" -f $missingPackages[0])
    }
}
Write-Host 'NuGet dependencies are available.'

if ($CheckOnly) {
    Write-Host 'Build prerequisites are available.' -ForegroundColor Green
    exit 0
}

if ([string]::IsNullOrWhiteSpace($OutputPath)) {
    $OutputPath = Join-Path $repoRoot ("artifacts\{0}" -f $Configuration)
}
$OutputPath = [System.IO.Path]::GetFullPath($OutputPath)
if (-not $OutputPath.EndsWith([string][System.IO.Path]::DirectorySeparatorChar)) {
    $OutputPath += [System.IO.Path]::DirectorySeparatorChar
}
New-Item -ItemType Directory -Path $OutputPath -Force | Out-Null

$arguments = @(
    $solutionPath,
    '/nologo',
    '/m',
    '/t:Rebuild',
    '/verbosity:minimal',
    ("/p:Configuration={0}" -f $Configuration),
    ("/p:OutputPath={0}" -f $OutputPath),
    ("/p:AssemblyName={0}" -f $AssemblyName),
    '/p:SignAssembly=false',
    '/p:RunPostBuildEvent=Never'
)

Write-Host ("Building {0} configuration to {1}" -f $Configuration, $OutputPath)
& $msbuild @arguments
if ($LASTEXITCODE -ne 0) {
    throw ("MSBuild failed with exit code {0}." -f $LASTEXITCODE)
}

$executablePath = Join-Path $OutputPath ($AssemblyName + '.exe')
Assert-RequiredFile $executablePath 'build output executable'
Write-Host ("Build succeeded: {0}" -f $executablePath) -ForegroundColor Green
