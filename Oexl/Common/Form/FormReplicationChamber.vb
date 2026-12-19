Imports System.Configuration
Imports System.Diagnostics
Imports System.Globalization
Imports System.IO
Imports System.Text
Imports System.Text.RegularExpressions
Imports System.Threading.Tasks
Imports System.Xml.Linq

Public Class FormReplicationChamber
    Inherits FormNoptix

    Private ReadOnly contentHost As New Panel()
    Private ReadOnly SourcePathBox As New TextBox()
    Private ReadOnly RemoteUrlBox As New TextBox()
    Private ReadOnly RemoteBranchBox As New TextBox()
    Private ReadOnly SourceTypeBox As New ComboBox()
    Private ReadOnly SourceLocationLabel As New Label()
    Private ReadOnly RemoteBranchLabel As New Label()
    Private ReadOnly SourceBrowseButton As New RoundedButton()
    Private ReadOnly OutputRootBox As New TextBox()
    Private ReadOnly ConfigurationBox As New ComboBox()
    Private ReadOnly BuildButton As New RoundedButton()
    Private ReadOnly OpenOutputButton As New RoundedButton()
    Private ReadOnly StatusLabel As New Label()
    Private ReadOnly BuildLog As New TextBox()
    Private LatestBuildPath As String = String.Empty
    Private UpdateMode As Boolean

    Public Sub New()
        Text = "Replication Chamber"
        Dim border As Integer = Math.Max(1, CInt(My.Settings.FormBorderThickness))
        ClientSize = New Size(900 + 2 * border, 640 + 40 + 2 * border)
        ApplyBorderThickness()
        PanelBody.Padding = New Padding(0, 40, 0, 0)
        contentHost.Size = New Size(900, 640)
        PanelBody.Controls.Add(contentHost)
        contentHost.Dock = DockStyle.Fill
        MinimumSize = New Size(760, 590)

        Dim heading As New Label With {
            .AutoSize = True,
            .Font = New Font("Segoe UI", 16.0!, FontStyle.Bold),
            .Location = New Point(30, 35),
            .Text = "Build your local Oexl copy"
        }
        contentHost.Controls.Add(heading)

        Dim description As New Label With {
            .AutoSize = True,
            .Location = New Point(32, 72),
            .Text = "Choose a local checkout or a remote repository, then build with your current settings."
        }
        contentHost.Controls.Add(description)

        contentHost.Controls.Add(CreateFieldLabel("Source type", 32, 110))
        SourceTypeBox.DropDownStyle = ComboBoxStyle.DropDownList
        SourceTypeBox.Items.AddRange(New Object() {"Local", "Remote"})
        SourceTypeBox.Location = New Point(32, 134)
        SourceTypeBox.Size = New Size(190, 28)
        AddHandler SourceTypeBox.SelectedIndexChanged, AddressOf SourceType_Changed
        contentHost.Controls.Add(SourceTypeBox)

        RemoteBranchLabel.AutoSize = True
        RemoteBranchLabel.Location = New Point(270, 110)
        RemoteBranchLabel.Text = "Branch or tag (optional)"
        contentHost.Controls.Add(RemoteBranchLabel)
        RemoteBranchBox.Location = New Point(270, 134)
        RemoteBranchBox.Size = New Size(300, 27)
        contentHost.Controls.Add(RemoteBranchBox)

        SourceLocationLabel.AutoSize = True
        SourceLocationLabel.Location = New Point(32, 181)
        contentHost.Controls.Add(SourceLocationLabel)
        SourcePathBox.Location = New Point(32, 205)
        SourcePathBox.Size = New Size(735, 27)
        SourcePathBox.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        contentHost.Controls.Add(SourcePathBox)

        RemoteUrlBox.Location = New Point(32, 205)
        RemoteUrlBox.Size = New Size(835, 27)
        RemoteUrlBox.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        contentHost.Controls.Add(RemoteUrlBox)

        SourceBrowseButton.Text = "Browse…"
        SourceBrowseButton.Location = New Point(777, 203)
        SourceBrowseButton.Size = New Size(90, 31)
        SourceBrowseButton.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        AddHandler SourceBrowseButton.Click, AddressOf BrowseSource_Click
        contentHost.Controls.Add(SourceBrowseButton)

        contentHost.Controls.Add(CreateFieldLabel("Local replica output folder", 32, 254))
        OutputRootBox.Location = New Point(32, 278)
        OutputRootBox.Size = New Size(735, 27)
        OutputRootBox.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        contentHost.Controls.Add(OutputRootBox)

        Dim outputBrowseButton = CreateButton("Browse…", New Point(777, 276), New Size(90, 31))
        outputBrowseButton.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        AddHandler outputBrowseButton.Click, AddressOf BrowseOutput_Click
        contentHost.Controls.Add(outputBrowseButton)

        contentHost.Controls.Add(CreateFieldLabel("Build configuration", 32, 327))
        ConfigurationBox.DropDownStyle = ComboBoxStyle.DropDownList
        ConfigurationBox.Items.AddRange(New Object() {"Release", "Debug"})
        ConfigurationBox.Location = New Point(32, 351)
        ConfigurationBox.Size = New Size(190, 28)
        contentHost.Controls.Add(ConfigurationBox)

        BuildButton.Text = "Build replica"
        BuildButton.Location = New Point(684, 341)
        BuildButton.Size = New Size(183, 42)
        BuildButton.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        AddHandler BuildButton.Click, AddressOf BuildButton_Click
        contentHost.Controls.Add(BuildButton)

        OpenOutputButton.Text = "Open last build"
        OpenOutputButton.Location = New Point(488, 341)
        OpenOutputButton.Size = New Size(184, 42)
        OpenOutputButton.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        OpenOutputButton.Enabled = False
        AddHandler OpenOutputButton.Click, AddressOf OpenOutputButton_Click
        contentHost.Controls.Add(OpenOutputButton)

        StatusLabel.AutoSize = False
        StatusLabel.Location = New Point(32, 398)
        StatusLabel.Size = New Size(835, 24)
        StatusLabel.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        StatusLabel.Text = "Ready to build."
        contentHost.Controls.Add(StatusLabel)

        BuildLog.Location = New Point(32, 428)
        BuildLog.Size = New Size(835, 175)
        BuildLog.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        BuildLog.Multiline = True
        BuildLog.ReadOnly = True
        BuildLog.ScrollBars = ScrollBars.Vertical
        BuildLog.WordWrap = False
        contentHost.Controls.Add(BuildLog)

        LoadSavedSettings()
    End Sub

    Public Sub ConfigureUpdate(repository As String, branch As String)
        UpdateMode = True
        HideOnClose = False
        Text = "Oexl Update"
        For Each control As Control In contentHost.Controls
            If TypeOf control Is Label AndAlso control.Text = "Build your local Oexl copy" Then control.Text = "Build the latest Oexl source"
            If TypeOf control Is Label AndAlso control.Text.StartsWith("Choose a local checkout") Then control.Text = "Build the official source into a separate copy, then launch it." 
        Next
        SourceTypeBox.SelectedItem = "Remote"
        RemoteUrlBox.Text = repository
        RemoteBranchBox.Text = branch
        SourceTypeBox.Enabled = False
        RemoteUrlBox.ReadOnly = True
        RemoteBranchBox.ReadOnly = True
        BuildButton.Text = "Build update"
        StatusLabel.Text = "Build the latest source, then choose whether to launch it."
        AppendLog("The build requires Git, Visual Studio MSBuild and the .NET Framework 4.8.1 Developer Pack.")
        AppendLog("Building executes the repository's build script.")
    End Sub
    Private Shared Function CreateFieldLabel(caption As String, x As Integer, y As Integer) As Label
        Return New Label With {
            .AutoSize = True,
            .Location = New Point(x, y),
            .Text = caption
        }
    End Function

    Private Shared Function CreateButton(caption As String, location As Point, size As Size) As RoundedButton
        Return New RoundedButton With {
            .Text = caption,
            .Location = location,
            .Size = size,
            .Cursor = Cursors.Hand
        }
    End Function

    Private Sub LoadSavedSettings()
        SourcePathBox.Text = My.Settings.ReplicationSourcePath
        If String.IsNullOrWhiteSpace(SourcePathBox.Text) Then
            SourcePathBox.Text = FindSourceRoot(AppDomain.CurrentDomain.BaseDirectory)
        End If

        OutputRootBox.Text = My.Settings.ReplicationOutputRoot
        If String.IsNullOrWhiteSpace(OutputRootBox.Text) Then
            OutputRootBox.Text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Oexl", "Replicas")
        End If

        Dim savedConfiguration = My.Settings.ReplicationBuildConfiguration
        If Not String.Equals(savedConfiguration, "Debug", StringComparison.OrdinalIgnoreCase) Then
            savedConfiguration = "Release"
        End If
        ConfigurationBox.SelectedItem = savedConfiguration
        RemoteUrlBox.Text = My.Settings.ReplicationRemoteUrl
        RemoteBranchBox.Text = My.Settings.ReplicationRemoteBranch
        SourceTypeBox.SelectedItem = If(String.Equals(My.Settings.ReplicationSourceType, "Remote", StringComparison.OrdinalIgnoreCase), "Remote", "Local")
        UpdateSourceControls()
    End Sub

    Private Sub SourceType_Changed(sender As Object, e As EventArgs)
        UpdateSourceControls()
    End Sub

    Private Sub UpdateSourceControls()
        Dim remote As Boolean = String.Equals(TryCast(SourceTypeBox.SelectedItem, String), "Remote", StringComparison.Ordinal)
        SourceLocationLabel.Text = If(remote, "Repository HTTPS URL", "Oexl source folder")
        SourcePathBox.Visible = Not remote
        SourceBrowseButton.Visible = Not remote
        RemoteUrlBox.Visible = remote
        RemoteBranchLabel.Visible = remote
        RemoteBranchBox.Visible = remote
        StatusLabel.Text = If(remote, "Each build clones the selected repository. Use a source you trust.", "Ready to build from the local checkout.")
    End Sub

    Private Sub BrowseSource_Click(sender As Object, e As EventArgs)
        Using dialog As New FolderBrowserDialog()
            dialog.Description = "Choose the Oexl checkout containing Oexl.sln and the Oexl project."
            dialog.SelectedPath = If(Directory.Exists(SourcePathBox.Text), SourcePathBox.Text, AppDomain.CurrentDomain.BaseDirectory)
            If dialog.ShowDialog(Me) = DialogResult.OK Then
                SourcePathBox.Text = dialog.SelectedPath
            End If
        End Using
    End Sub

    Private Sub BrowseOutput_Click(sender As Object, e As EventArgs)
        Using dialog As New FolderBrowserDialog()
            dialog.Description = "Choose a local folder where per-operator Oexl copies will be created."
            dialog.SelectedPath = If(Directory.Exists(OutputRootBox.Text), OutputRootBox.Text, Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData))
            If dialog.ShowDialog(Me) = DialogResult.OK Then
                OutputRootBox.Text = dialog.SelectedPath
            End If
        End Using
    End Sub

    Private Async Sub BuildButton_Click(sender As Object, e As EventArgs)
        Try
            Dim remote As Boolean = String.Equals(TryCast(SourceTypeBox.SelectedItem, String), "Remote", StringComparison.Ordinal)
            Dim sourceRoot As String
            Dim remoteBranch = RemoteBranchBox.Text.Trim()
            Dim gitPath As String = String.Empty
            If remote Then
                sourceRoot = ValidateRemoteUrl(RemoteUrlBox.Text.Trim())
                ValidateRemoteBranch(remoteBranch)
                gitPath = FindGitExecutable()
            Else
                sourceRoot = Path.GetFullPath(SourcePathBox.Text.Trim())
                ValidateSourceRoot(sourceRoot)
                remoteBranch = RemoteBranchBox.Text.Trim()
            End If
            Dim outputRoot = Path.GetFullPath(OutputRootBox.Text.Trim())
            Dim configurationName = CStr(ConfigurationBox.SelectedItem)

            If Not remote Then My.Settings.ReplicationSourcePath = sourceRoot
            My.Settings.ReplicationSourceType = If(remote, "Remote", "Local")
            If remote Then
                My.Settings.ReplicationRemoteUrl = sourceRoot
                My.Settings.ReplicationRemoteBranch = remoteBranch
            End If
            My.Settings.ReplicationOutputRoot = outputRoot
            My.Settings.ReplicationBuildConfiguration = configurationName
            My.Settings.Save()

            Directory.CreateDirectory(outputRoot)
            BuildLog.Clear()
            LatestBuildPath = String.Empty
            OpenOutputButton.Enabled = False
            BuildButton.Enabled = False
            StatusLabel.Text = If(remote, "Cloning source and compiling the local replica…", "Copying source and compiling the local replica…")

            LatestBuildPath = Await Task.Run(Function() BuildReplica(sourceRoot, outputRoot, configurationName, remote, remoteBranch, gitPath))
            StatusLabel.Text = "Build complete: " & LatestBuildPath
            AppendLog("Replica executable: " & LatestBuildPath)
            OpenOutputButton.Enabled = True
            If UpdateMode Then
                Dim launch = MessageBox.Show(Me, "The update was built successfully. Launch it and close this copy?", "Oexl Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If launch = DialogResult.Yes Then
                    Process.Start(New ProcessStartInfo With {
                        .FileName = LatestBuildPath,
                        .WorkingDirectory = Path.GetDirectoryName(LatestBuildPath),
                        .UseShellExecute = True
                    })
                    Application.Exit()
                End If
            End If

        Catch ex As Exception
            StatusLabel.Text = "Build failed. See the log for details."
            AppendLog(ex.ToString())
            MessageBox.Show(Me, ex.Message, "Replication Chamber", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            BuildButton.Enabled = True
        End Try
    End Sub

    Private Function BuildReplica(sourceRoot As String, outputRoot As String, configurationName As String, remote As Boolean, remoteBranch As String, gitPath As String) As String
        Dim createdAt = DateTime.Now
        Dim operatorSlug = MakeSafeName(My.Settings.OperatorName)
        Dim replicaName = "Oexl_" & operatorSlug & "_" & createdAt.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture) & "_" & Guid.NewGuid().ToString("N").Substring(0, 8)
        Dim replicaRoot = Path.Combine(outputRoot, replicaName)

        If Not remote AndAlso IsSameOrChildPath(sourceRoot, replicaRoot) Then
            Throw New InvalidOperationException("Choose an output folder outside the source checkout. The chamber will not copy a source tree into itself.")
        End If

        Dim sourceCopy = Path.Combine(replicaRoot, "Source")
        Dim buildOutput = Path.Combine(replicaRoot, "Build")
        Directory.CreateDirectory(replicaRoot)
        AppendLog("Replica folder: " & replicaRoot)
        If remote Then
            AppendLog("Cloning repository into the replica source folder…")
            CloneRemoteSource(gitPath, sourceRoot, remoteBranch, sourceCopy)
            ValidateSourceRoot(sourceCopy)
        Else
            AppendLog("Copying current source files…")
            CopySourceTree(sourceRoot, sourceCopy)
        End If

        Dim appConfigPath = Path.Combine(sourceCopy, "Oexl", "App.config")
        ApplyCurrentSettings(appConfigPath, sourceCopy, outputRoot, configurationName)

        Dim buildScript = Path.Combine(sourceCopy, "build.ps1")
        If Not File.Exists(buildScript) Then
            AppendLog("This checkout has no build script. Using the bundled build script.")
            Using scriptStream = GetType(FormReplicationChamber).Assembly.GetManifestResourceStream("Oexl.Replication.build.ps1")
                If scriptStream Is Nothing Then
                    Throw New FileNotFoundException("The bundled build script is unavailable.", buildScript)
                End If
                Using destination As New FileStream(buildScript, FileMode.CreateNew, FileAccess.Write)
                    scriptStream.CopyTo(destination)
                End Using
            End Using
        End If

        Directory.CreateDirectory(buildOutput)
        AppendLog("Invoking the repository build script (" & configurationName & ")…")

        Dim powershellPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "WindowsPowerShell", "v1.0", "powershell.exe")
        If Not File.Exists(powershellPath) Then
            powershellPath = "powershell.exe"
        End If

        Dim arguments As String = "-NoLogo -NoProfile -NonInteractive -ExecutionPolicy Bypass -File " & QuoteArgument(buildScript) &
            " -Configuration " & configurationName &
            " -OutputPath " & QuoteArgument(buildOutput) &
            " -AssemblyName " & replicaName

        Dim startInfo As New ProcessStartInfo With {
            .FileName = powershellPath,
            .Arguments = arguments,
            .WorkingDirectory = sourceCopy,
            .UseShellExecute = False,
            .CreateNoWindow = True,
            .RedirectStandardOutput = True,
            .RedirectStandardError = True
        }

        RunLoggedProcess(startInfo, "Oexl build")

        Dim executablePath = Path.Combine(buildOutput, replicaName & ".exe")
        If Not File.Exists(executablePath) Then
            Throw New FileNotFoundException("The build script succeeded but did not produce the expected executable.", executablePath)
        End If

        Return executablePath
    End Function

    Private Sub RunLoggedProcess(startInfo As ProcessStartInfo, operation As String)
        Using process As New Process()
            process.StartInfo = startInfo
            AddHandler process.OutputDataReceived, Sub(sender, e)
                                                       If e.Data IsNot Nothing Then AppendLog(e.Data)
                                                   End Sub
            AddHandler process.ErrorDataReceived, Sub(sender, e)
                                                      If e.Data IsNot Nothing Then AppendLog(e.Data)
                                                  End Sub

            If Not process.Start() Then
                Throw New InvalidOperationException(operation & " could not be started.")
            End If
            process.BeginOutputReadLine()
            process.BeginErrorReadLine()
            process.WaitForExit()
            process.WaitForExit()

            If process.ExitCode <> 0 Then
                Throw New InvalidOperationException(operation & " exited with code " & process.ExitCode.ToString(CultureInfo.InvariantCulture) & ".")
            End If
        End Using
    End Sub

    Private Sub CloneRemoteSource(gitPath As String, remoteUrl As String, branch As String, destination As String)
        Dim arguments = "clone --depth 1 --single-branch "
        If Not String.IsNullOrWhiteSpace(branch) Then
            arguments &= QuoteArgument("--branch=" & branch) & " "
        End If
        arguments &= "-- " & QuoteArgument(remoteUrl) & " " & QuoteArgument(destination)

        Dim startInfo As New ProcessStartInfo With {
            .FileName = gitPath,
            .Arguments = arguments,
            .UseShellExecute = False,
            .CreateNoWindow = True,
            .RedirectStandardOutput = True,
            .RedirectStandardError = True
        }
        startInfo.EnvironmentVariables("GIT_TERMINAL_PROMPT") = "0"
        RunLoggedProcess(startInfo, "Git clone")

        AppendLog("Source revision:")
        Dim revisionInfo As New ProcessStartInfo With {
            .FileName = gitPath,
            .Arguments = "-C " & QuoteArgument(destination) & " rev-parse HEAD",
            .UseShellExecute = False,
            .CreateNoWindow = True,
            .RedirectStandardOutput = True,
            .RedirectStandardError = True
        }
        RunLoggedProcess(revisionInfo, "Git revision lookup")
    End Sub

    Private Shared Function ValidateRemoteUrl(value As String) As String
        Dim repository As Uri = Nothing
        If Not Uri.TryCreate(value, UriKind.Absolute, repository) OrElse
           Not String.Equals(repository.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase) OrElse
           String.IsNullOrWhiteSpace(repository.Host) OrElse String.IsNullOrEmpty(repository.AbsolutePath.Trim("/"c)) OrElse
           Not String.IsNullOrEmpty(repository.UserInfo) OrElse Not String.IsNullOrEmpty(repository.Query) OrElse
           Not String.IsNullOrEmpty(repository.Fragment) OrElse Regex.IsMatch(value, "\s") Then
            Throw New ArgumentException("Enter an HTTPS repository URL without credentials, a query, or a fragment.")
        End If
        Return repository.AbsoluteUri
    End Function

    Private Shared Sub ValidateRemoteBranch(branch As String)
        If String.IsNullOrEmpty(branch) Then Return
        If branch.StartsWith("-", StringComparison.Ordinal) OrElse Regex.IsMatch(branch, "[\s\x00-\x1f\x7f""\\]") Then
            Throw New ArgumentException("Enter a valid Git branch or tag name, or leave it blank for the default branch.")
        End If
    End Sub

    Private Shared Function FindGitExecutable() As String
        Dim folders As New List(Of String)()
        For Each folder In If(Environment.GetEnvironmentVariable("PATH"), String.Empty).Split(Path.PathSeparator)
            If Not String.IsNullOrWhiteSpace(folder) Then folders.Add(folder.Trim().Trim(ChrW(34)))
        Next
        For Each root In New String() {
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs")}
            If Not String.IsNullOrWhiteSpace(root) Then folders.Add(Path.Combine(root, "Git", "cmd"))
        Next
        For Each folder In folders
            Try
                Dim candidate = Path.Combine(folder, "git.exe")
                If File.Exists(candidate) Then Return candidate
            Catch ex As ArgumentException
            End Try
        Next
        Throw New FileNotFoundException("Git was not found. Install Git for Windows or add git.exe to PATH to use a remote source.")
    End Function

    Private Shared Sub ValidateSourceRoot(sourceRoot As String)
        If Not File.Exists(Path.Combine(sourceRoot, "Oexl.sln")) OrElse
           Not File.Exists(Path.Combine(sourceRoot, "Oexl", "Oexl.vbproj")) Then
            Throw New DirectoryNotFoundException("Select the Oexl repository root containing Oexl.sln and Oexl\Oexl.vbproj.")
        End If
    End Sub

    Private Shared Sub CopySourceTree(sourceRoot As String, targetRoot As String)
        Directory.CreateDirectory(targetRoot)
        CopyDirectoryContents(sourceRoot, targetRoot)
    End Sub

    Private Shared Sub CopyDirectoryContents(sourcePath As String, targetPath As String)
        For Each filePath In Directory.EnumerateFiles(sourcePath)
            Dim fileInfo As New FileInfo(filePath)
            If (fileInfo.Attributes And FileAttributes.ReparsePoint) = FileAttributes.ReparsePoint Then Continue For
            If String.Equals(fileInfo.Extension, ".pfx", StringComparison.OrdinalIgnoreCase) OrElse
               String.Equals(fileInfo.Extension, ".user", StringComparison.OrdinalIgnoreCase) OrElse
               String.Equals(fileInfo.Extension, ".suo", StringComparison.OrdinalIgnoreCase) Then Continue For

            File.Copy(filePath, Path.Combine(targetPath, fileInfo.Name), overwrite:=True)
        Next

        For Each childPath In Directory.EnumerateDirectories(sourcePath)
            Dim directoryInfo As New DirectoryInfo(childPath)
            If (directoryInfo.Attributes And FileAttributes.ReparsePoint) = FileAttributes.ReparsePoint Then Continue For
            If IsGeneratedDirectory(directoryInfo.Name) Then Continue For

            Dim childTarget = Path.Combine(targetPath, directoryInfo.Name)
            Directory.CreateDirectory(childTarget)
            CopyDirectoryContents(childPath, childTarget)
        Next
    End Sub

    Private Shared Function IsGeneratedDirectory(directoryName As String) As Boolean
        Return String.Equals(directoryName, ".git", StringComparison.OrdinalIgnoreCase) OrElse
               String.Equals(directoryName, ".vs", StringComparison.OrdinalIgnoreCase) OrElse
               String.Equals(directoryName, "bin", StringComparison.OrdinalIgnoreCase) OrElse
               String.Equals(directoryName, "obj", StringComparison.OrdinalIgnoreCase) OrElse
               String.Equals(directoryName, "artifacts", StringComparison.OrdinalIgnoreCase)
    End Function

    Private Shared Sub ApplyCurrentSettings(appConfigPath As String, replicaSourcePath As String, replicaOutputRoot As String, configurationName As String)
        If Not File.Exists(appConfigPath) Then
            Throw New FileNotFoundException("The copied source has no Oexl App.config file.", appConfigPath)
        End If

        Dim document = XDocument.Load(appConfigPath)
        Dim userSettings = document.Root.Element("userSettings")
        Dim settingsSection = If(userSettings Is Nothing, Nothing, userSettings.Element("Oexl.My.MySettings"))
        If settingsSection Is Nothing Then
            Throw New InvalidDataException("The copied App.config does not define Oexl.My.MySettings.")
        End If

        For Each setting As SettingsProperty In My.Settings.Properties
            If setting.Name.StartsWith("Replication", StringComparison.OrdinalIgnoreCase) Then Continue For

            Dim settingNode = settingsSection.Elements("setting").FirstOrDefault(
                Function(node) String.Equals(CStr(node.Attribute("name")), setting.Name, StringComparison.Ordinal))
            If settingNode Is Nothing Then
                settingNode = New XElement("setting", New XAttribute("name", setting.Name), New XAttribute("serializeAs", "String"))
                settingsSection.Add(settingNode)
            End If

            Dim valueNode = settingNode.Element("value")
            If valueNode Is Nothing Then
                valueNode = New XElement("value")
                settingNode.Add(valueNode)
            End If

            Dim serializedValue = My.Settings.PropertyValues(setting.Name).SerializedValue
            valueNode.Value = If(serializedValue Is Nothing, String.Empty, Convert.ToString(serializedValue, CultureInfo.InvariantCulture))
        Next

        SetSettingValue(settingsSection, "ReplicationSourcePath", replicaSourcePath)
        SetSettingValue(settingsSection, "ReplicationOutputRoot", replicaOutputRoot)
        SetSettingValue(settingsSection, "ReplicationBuildConfiguration", configurationName)
        SetSettingValue(settingsSection, "ReplicationSourceType", "Local")
        SetSettingValue(settingsSection, "ReplicationRemoteUrl", My.Settings.ReplicationRemoteUrl)
        SetSettingValue(settingsSection, "ReplicationRemoteBranch", My.Settings.ReplicationRemoteBranch)

        document.Save(appConfigPath)
    End Sub

    Private Shared Sub SetSettingValue(settingsSection As XElement, settingName As String, settingValue As String)
        Dim settingNode = settingsSection.Elements("setting").FirstOrDefault(
            Function(node) String.Equals(CStr(node.Attribute("name")), settingName, StringComparison.Ordinal))
        If settingNode Is Nothing Then
            settingNode = New XElement("setting", New XAttribute("name", settingName), New XAttribute("serializeAs", "String"))
            settingsSection.Add(settingNode)
        End If

        Dim valueNode = settingNode.Element("value")
        If valueNode Is Nothing Then
            valueNode = New XElement("value")
            settingNode.Add(valueNode)
        End If
        valueNode.Value = settingValue
    End Sub

    Private Shared Function MakeSafeName(value As String) As String
        Dim safeName = Regex.Replace(If(value, String.Empty), "[^A-Za-z0-9_-]", "_").Trim("_"c)
        If String.IsNullOrWhiteSpace(safeName) Then safeName = "Operator"
        Return safeName
    End Function

    Private Shared Function FindSourceRoot(startPath As String) As String
        Dim candidate As DirectoryInfo = New DirectoryInfo(startPath)
        While candidate IsNot Nothing
            If File.Exists(Path.Combine(candidate.FullName, "Oexl.sln")) AndAlso
               File.Exists(Path.Combine(candidate.FullName, "Oexl", "Oexl.vbproj")) Then
                Return candidate.FullName
            End If
            candidate = candidate.Parent
        End While
        Return String.Empty
    End Function

    Private Shared Function IsSameOrChildPath(parentPath As String, candidatePath As String) As Boolean
        Dim parent = Path.GetFullPath(parentPath).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
        Dim candidate = Path.GetFullPath(candidatePath).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
        Return String.Equals(parent, candidate, StringComparison.OrdinalIgnoreCase) OrElse
               candidate.StartsWith(parent & Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) OrElse
               candidate.StartsWith(parent & Path.AltDirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)
    End Function

    Private Shared Function QuoteArgument(value As String) As String
        Return ChrW(34) & value & ChrW(34)
    End Function

    Private Sub AppendLog(message As String)
        If IsDisposed Then Return
        If InvokeRequired Then
            Try
                BeginInvoke(New Action(Of String)(AddressOf AppendLog), message)
            Catch ex As InvalidOperationException
            End Try
            Return
        End If

        BuildLog.AppendText(message & Environment.NewLine)
    End Sub

    Private Sub OpenOutputButton_Click(sender As Object, e As EventArgs)
        If String.IsNullOrWhiteSpace(LatestBuildPath) OrElse Not File.Exists(LatestBuildPath) Then Return
        Process.Start(New ProcessStartInfo With {
            .FileName = Path.GetDirectoryName(LatestBuildPath),
            .UseShellExecute = True
        })
    End Sub
End Class


