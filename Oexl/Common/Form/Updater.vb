Imports System.IO
Imports System.Net.Http
Imports System.Threading.Tasks

Public Class Updater
    Public Const SourceRepository As String = "https://github.com/PanoptesDreams/Oexl.git"
    Public Const SourceBranch As String = "root"
    Private Const VersionUrl As String = "https://raw.githubusercontent.com/PanoptesDreams/Oexl/root/version"

    Private Async Sub Updater_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        HideOnClose = False
        ClientSize = New Size(693, 245)
        ButtonFetchUpdate.Location = New Point(409, 174)
        ButtonFetchUpdate.Size = New Size(229, 45)
        Dim localVersion As Version = My.Application.Info.Version
        LabelCurrentVersion.Text = "Current Version - " & localVersion.ToString()
        LabelWebVersion.Text = "Web Version - Checking..."
        LabelVersionAlert.Text = "Checking published version..."
        ButtonFetchUpdate.Text = "Build latest"
        ButtonFetchUpdate.Enabled = False

        Try
            Dim versionText As String
            Using client As New HttpClient()
                client.Timeout = TimeSpan.FromSeconds(15)
                Dim bytes = Await client.GetByteArrayAsync(VersionUrl)
                Using reader As New StreamReader(New MemoryStream(bytes), detectEncodingFromByteOrderMarks:=True)
                    versionText = reader.ReadToEnd().Trim()
                End Using
            End Using

            If IsDisposed Then Return
            Dim webVersion As Version = Nothing
            If Not Version.TryParse(versionText, webVersion) Then
                Throw New InvalidDataException("The published version is invalid.")
            End If

            LabelWebVersion.Text = "Web Version - " & webVersion.ToString()
            If webVersion > localVersion Then
                LabelVersionAlert.Text = "A newer published version is available."
            ElseIf webVersion < localVersion Then
                LabelVersionAlert.Text = "Local version is newer than the published version."
            Else
                LabelVersionAlert.Text = "Published version matches the local version."
            End If
        Catch ex As Exception
            If IsDisposed Then Return
            LabelWebVersion.Text = "Web Version - Unavailable"
            LabelVersionAlert.Text = "Version check failed. You can still build from source."
        Finally
            If Not IsDisposed Then ButtonFetchUpdate.Enabled = True
        End Try
    End Sub

    Private Sub ButtonFetchUpdate_Click(sender As Object, e As EventArgs) Handles ButtonFetchUpdate.Click
        Dim chamber As New FormReplicationChamber()
        chamber.ConfigureUpdate(SourceRepository, SourceBranch)
        chamber.Show()
        Close()
    End Sub
End Class
