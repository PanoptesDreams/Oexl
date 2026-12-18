Public Class Toolbox


    Private Sub Toolbox_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Positioner(Me, "Left-Center")

        HideOnClose = False ' Close don't hide


    End Sub


    Private Sub ButtonAddFont_Click(sender As Object, e As EventArgs) Handles ButtonAddFont.Click

        InstallFontFromFile()

    End Sub


    Private Sub RoundedButton1_Click(sender As Object, e As EventArgs) Handles ButtonRenameSystem.Click

        RenameSystem(InputBox("Please enter a name", "Name System"))

    End Sub


    Private Sub ButtonAddOperator_Click(sender As Object, e As EventArgs) Handles ButtonAddOperator.Click

        CreateOperator(InputBox("Please enter a name", "Create new Operator"))

    End Sub

    Private Sub ButtonBuildOperatorTree_Click(sender As Object, e As EventArgs) Handles ButtonBuildOperatorTree.Click

        BuildOperatorTree(InputBox("Please enter an existing Operator", "Build Operator tree"))

    End Sub

    Private Sub ButtonWingetInstall_Click(sender As Object, e As EventArgs) Handles ButtonWingetInstall.Click

        Summon(WingetInstaller)

    End Sub

    Private Sub ButtonAlcoholCalc_Click(sender As Object, e As EventArgs) Handles ButtonAlcoholCalc.Click

        Summon(AlcoholCalulator)

    End Sub

    Private Sub ButtonNotes_Click(sender As Object, e As EventArgs) Handles ButtonNotes.Click

        Summon(Notebook)

    End Sub

    Private Sub ButtonToolbox_Click(sender As Object, e As EventArgs) Handles ButtonSettings.Click

        Summon(Settings)

    End Sub

    Private Sub ButtonApplications_Click(sender As Object, e As EventArgs) Handles ButtonApplications.Click

        Summon(Applications)

    End Sub

    Private Sub ButtonNotesPlusOne_Click(sender As Object, e As EventArgs) Handles ButtonNotesPlusOne.Click

        Summon(NoteTaker)

    End Sub

    Private Sub ButtonShortcutArrowRemove_Click(sender As Object, e As EventArgs) Handles ButtonShortcutArrowRemove.Click

        RemoveShortcutArrow()

    End Sub

    Private Sub ButtonSystemStats_Click(sender As Object, e As EventArgs) Handles ButtonSystemStats.Click

        Summon(SystemStats)

    End Sub

    Private Sub ButtonGame_Click(sender As Object, e As EventArgs) Handles ButtonGame.Click

        Summon(Game)

    End Sub

    Private Sub ButtonToDo_Click(sender As Object, e As EventArgs) Handles ButtonToDo.Click

        Summon(ToDo)

    End Sub

    Private Sub ButtonUpdater_Click(sender As Object, e As EventArgs) Handles ButtonUpdater.Click

        Summon(Updater)

    End Sub

    Private Sub ButtonWebHome_Click(sender As Object, e As EventArgs) Handles ButtonWebHome.Click

        Summon(WebHome)

    End Sub

    Private Sub ButtonWifi_Click(sender As Object, e As EventArgs) Handles ButtonWifi.Click
        Summon(WiFi)
    End Sub

    Private Sub ButtonThemeMode_Click(sender As Object, e As EventArgs) Handles ButtonThemeMode.Click
        MsgBox(GetTheme.ToString)
    End Sub

    Private Sub ButtonMusic_Click(sender As Object, e As EventArgs) Handles ButtonMusic.Click
        Summon(Music)
    End Sub

    Private Sub ButtonNoptix_Click(sender As Object, e As EventArgs) Handles ButtonNoptix.Click
        Summon(FormNoptix)
    End Sub

    Private Sub ButtonNewToolbox_Click(sender As Object, e As EventArgs) Handles ButtonNewToolbox.Click
        Summon(FormToolbox)
    End Sub

    Private Sub ButtonReplicationChamber_Click(sender As Object, e As EventArgs) Handles ButtonReplicationChamber.Click
        Summon(FormReplicationChamber)
    End Sub
End Class
