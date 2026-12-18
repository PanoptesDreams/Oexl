# Building Oexl from the command line

Oexl is a Windows Forms application targeting .NET Framework 4.8.1. The build uses the pinned NuGet versions in `Oexl\packages.config`. When the repository's `packages` folder is absent or incomplete, the build restores the missing packages with MSBuild.

## Install the build tools

Install **Visual Studio Build Tools 2022 or later** and select the **.NET desktop build tools** workload. It installs MSBuild and the Visual Basic compiler without installing the full Visual Studio IDE. In the workload's optional components, include the **.NET Framework 4.8.1 targeting pack** (or install the [4.8.1 Developer Pack](https://learn.microsoft.com/dotnet/framework/install/guide-for-developers)).

Microsoft lists MSBuild and the C#/Visual Basic compilers as required components of the .NET desktop build tools workload, with the 4.8.1 targeting pack available as an optional component in current releases ([Build Tools workload components](https://learn.microsoft.com/en-us/visualstudio/install/workload-component-id-vs-build-tools?view=vs-2026)).

The .NET Framework runtime alone is not enough to compile Oexl; MSBuild needs the 4.8.1 reference assemblies. Windows PowerShell 5.1 is included with supported Windows installations.

## Check prerequisites

Open Windows PowerShell in the repository root and run:

```powershell
.\build.ps1 -CheckOnly
```

The script locates MSBuild through `PATH`, Visual Studio Installer's `vswhere.exe`, or the standard Visual Studio installation folders. It checks the .NET Framework targeting pack and every NuGet assembly referenced by the project. `-CheckOnly` reports missing packages without downloading them.

## Build

Run a Release build:

```powershell
.\build.ps1
```

By default, the executable and its runtime files are written to `artifacts\Release`. To choose a different configuration, output folder, or assembly identity:

```powershell
.\build.ps1 -Configuration Debug -OutputPath .\artifacts\Operator -AssemblyName Oexl_Operator
```

The same script is used by the Replication Chamber. It builds the copied source with the operator's current built-in `My.Settings` values as that copy's defaults. The replica gets its own assembly name and user-settings identity.

## Build from a remote repository

Install Git for Windows to use the chamber's **Remote** source option. Enter an HTTPS repository URL, such as `https://github.com/owner/Oexl.git` or `https://gitlab.example.com/group/Oexl.git`. Leave the branch or tag blank to use the repository's default branch. Each build makes a fresh shallow clone and records the commit ID in the log. The local checkout option remains available.

For private repositories, configure Git's credential manager before building. The chamber rejects credentials in URLs and does not store tokens. The selected repository must contain `Oexl.sln`, `Oexl\Oexl.vbproj`, and `build.ps1`. Building runs that repository's build script, so choose a repository you trust.

Builds from this script are unsigned and skip the legacy post-build version-file update. This avoids requiring a private signing key and keeps output under the selected directory. The project currently embeds an incrementing wildcard assembly version, so builds from different times can have different version metadata even when their sources match.

## If a dependency is missing

Run `.\build.ps1` to restore missing packages automatically. To restore them separately with MSBuild 16.5 or later, run the following from a Visual Studio developer command prompt. See [Microsoft's NuGet restore guidance](https://learn.microsoft.com/en-us/nuget/schema/msbuild-targets#restoring-packagereference-and-packagesconfig-projects-with-msbuild).

```powershell
msbuild .\Oexl.sln /t:Restore /p:RestorePackagesConfig=true
```

Then rerun `.\build.ps1 -CheckOnly` and `.\build.ps1`.

## Updating from Oexl

Open **Updater** from Toolbox, Settings, or the tray's Exit menu. The updater checks the published version file and opens the Replication Chamber with the official repository and `root` branch selected. Choose **Build update** to clone and compile the source into a separate folder. After a successful build, choose whether to launch the new copy and close the current one. The current copy remains available if the build fails.

Updating requires Git for Windows and the build prerequisites above. The published version file is advisory and can lag source changes. Building remains available when the version check fails or reports the same version. If the checkout lacks `build.ps1`, the chamber uses the script bundled with the running application. The new copy uses a separate assembly identity and receives the current built-in settings as defaults.
