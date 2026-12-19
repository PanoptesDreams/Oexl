<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Game
    Inherits FormNoptix

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.ContentPanel = New Panel()
        Me.SubtitleIsland = New HartPanel()
        Me.SubtitleLabel = New Label()
        Me.TabControlGameLists = New TabControl()
        Me.TabPageGameWinList = New TabPage("Win")
        Me.TabPageGameXboxList = New TabPage("Xbox")
        Me.TabPageGamePlaystationList = New TabPage("PSX")
        Me.TabPageGameNintendoList = New TabPage("Nintendo")
        Me.ListGamesWin = New ListBox()
        Me.ListGamesXbox = New ListBox()
        Me.ListGamesPlaystation = New ListBox()
        Me.ListGamesNintendo = New ListBox()
        Me.LabelGameTitle = New Label()
        Me.LblGameDir = New Label()
        Me.LblGenre = New Label()
        Me.PanelInfo = New Panel()
        Me.LabelAppNote = New Label()
        Me.LabelOperatorNotes = New Label()
        Me.picGameIcon = New PictureBox()
        Me.picPoster = New PictureBox()
        Me.picPlatform = New PictureBox()
        Me.ButtonPlayGame = New RoundedButton()
        Me.ButtonOpenGameFolder = New RoundedButton()
        Me.ButtonRefresh = New RoundedButton()
        Me.SuspendLayout()
        Me.ContentPanel.Dock = DockStyle.Fill
        Me.ContentPanel.Padding = New Padding(12, 68, 12, 12)
        Me.ContentPanel.Name = "ContentPanel"
        Me.SubtitleIsland.Name = "SubtitleIsland"
        Me.SubtitleIsland.Padding = New Padding(12, 4, 12, 4)
        Me.SubtitleLabel.AutoSize = False
        Me.SubtitleLabel.Dock = DockStyle.Fill
        Me.SubtitleLabel.Text = "Game library and emulation"
        Me.SubtitleLabel.TextAlign = ContentAlignment.MiddleCenter
        Me.SubtitleIsland.Controls.Add(Me.SubtitleLabel)
        Me.PanelBody.Controls.Add(Me.ContentPanel)
        Me.PanelBody.Controls.Add(Me.SubtitleIsland)
        Me.ClientSize = New Size(1000, 650)
        Me.MinimumSize = New Size(640, 450)
        Me.Name = "Game"
        Me.Text = "Game"
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents ContentPanel As Panel
    Friend WithEvents SubtitleIsland As HartPanel
    Friend WithEvents SubtitleLabel As Label
    Friend WithEvents TabControlGameLists As TabControl
    Friend WithEvents TabPageGameWinList As TabPage
    Friend WithEvents TabPageGameXboxList As TabPage
    Friend WithEvents TabPageGamePlaystationList As TabPage
    Friend WithEvents TabPageGameNintendoList As TabPage
    Friend WithEvents ListGamesWin As ListBox
    Friend WithEvents ListGamesXbox As ListBox
    Friend WithEvents ListGamesPlaystation As ListBox
    Friend WithEvents ListGamesNintendo As ListBox
    Friend WithEvents LabelGameTitle As Label
    Friend WithEvents LblGameDir As Label
    Friend WithEvents LblGenre As Label
    Friend WithEvents PanelInfo As Panel
    Friend WithEvents LabelAppNote As Label
    Friend WithEvents LabelOperatorNotes As Label
    Friend WithEvents picGameIcon As PictureBox
    Friend WithEvents picPoster As PictureBox
    Friend WithEvents picPlatform As PictureBox
    Friend WithEvents ButtonPlayGame As RoundedButton
    Friend WithEvents ButtonOpenGameFolder As RoundedButton
    Friend WithEvents ButtonRefresh As RoundedButton
End Class