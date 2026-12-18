Public Class Music

    'okay mother fucker, sems like you been coasting on constatns
    ' you needa fix this shit using THE MAIN SOURCE, stupid bitch


    Dim MusicDir As String = "O:\Operator\Media\Audio\Music"

    Private SongSelected As String

    Private Sub Music_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Positioner(Me, "Center-Center")
        PopulateMusic()
        If ListBoxMusic.Items.Count > 0 Then ListBoxMusic.SelectedIndex = 0
        Button1.Text = "Browse"
        ButtonRefresh.Text = "Refresh"
        AddHandler MediaPlayer1.PlayStateChange, AddressOf MediaPlayer1_PlayStateChange
    End Sub

    Private Sub ButtonRefresh_Click(sender As Object, e As EventArgs) Handles ButtonRefresh.Click
        ListBoxMusic.Items.Clear()
        PopulateMusic()
    End Sub

    Private Sub PopulateMusic()
        For Each item In Directory.EnumerateFiles(MusicDir)
            If item <> MusicDir & "\desktop.ini" AndAlso item <> MusicDir & "\yt-dlp.exe" Then
                ListBoxMusic.Items.Add(item.Remove(0, MusicDir.Length + 1))
            End If
        Next
    End Sub

    Private Sub ListBoxMusic_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListBoxMusic.SelectedIndexChanged

        SongSelected = MusicDir & "\" & ListBoxMusic.SelectedItem.ToString

        Try
            MediaPlayer1.Ctlcontrols.stop()

            Thread.Sleep(100)

            MediaPlayer1.URL = SongSelected

            MediaPlayer1.Ctlcontrols.play()


        Catch ex As Exception

            MsgBox("Unable to play media \n /n " & ex.ToString)

        End Try

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim OFD As New OpenFileDialog With {
            .InitialDirectory = MusicDir
        }
        If OFD.ShowDialog() = DialogResult.OK Then
            MediaPlayer1.URL = OFD.FileName
        End If
    End Sub

    Private Sub MediaPlayer1_PlayStateChange(sender As Object, e As AxWMPLib._WMPOCXEvents_PlayStateChangeEvent)
        ' 8 is the state code for MediaEnded
        If e.newState = 8 Then


            ListBoxMusic.SelectedIndex += 1

            SongSelected = MusicDir & "\" & ListBoxMusic.SelectedItem.ToString


        End If

        RoundedButton1.PerformClick()

    End Sub

    Private Sub RoundedButton1_Click(sender As Object, e As EventArgs) Handles RoundedButton1.Click


    End Sub
End Class


