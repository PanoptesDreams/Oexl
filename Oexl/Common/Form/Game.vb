
Public Class Game


    Dim GameRoot As String = My.Settings.OperatorRoot & "\" & My.Settings.OperatorName & "\Software\Game"
    Dim GameLibrary As String = GameRoot & "\Library"
    Dim RomLibrary As String = GameRoot & "\ROM"
    Dim EmulatorRoot As String = My.Settings.OperatorRoot & "\" & My.Settings.OperatorName & "\Software\Emulation"


    Dim EmulatorPlaystation1 As String = EmulatorRoot & "\Duckstation\p.data\duckstation-qt-x64-ReleaseLTCG.exe"
    Dim EmulatorPlaystation2 As String = EmulatorRoot & "\pcsx2"
    Dim EmulatorPlaystation3 As String = EmulatorRoot & ""
    Dim EmulatorGameBoy As String = EmulatorRoot & ""
    Dim EmulatorGameBoyColor As String = EmulatorRoot & ""
    Dim EmulatorGameBoyAdvanced As String = EmulatorRoot & ""

    ' Start Emulator with ROM
    ''' <summary>
    ''' Launches a ROM using an Emulator
    ''' </summary>
    ''' <param name="Emulator">Full path to Emulator binary</param>
    ''' <param name="ROM">Full path to Disc Image</param>
    Public Sub StartEmulation(ByRef Emulator As String, ByRef ROM As String)
        If Not File.Exists(Emulator) OrElse Not File.Exists(ROM) Then
            MessageBox.Show("The emulator or game file could not be found.", "Game")
            Return
        End If

        Try
            Dim info As New ProcessStartInfo(Emulator)
            info.UseShellExecute = False
            info.WorkingDirectory = Path.GetDirectoryName(Emulator)
            info.Arguments = """" & ROM & """"
            Using launched As Process = Process.Start(info)
            End Using
        Catch ex As Exception
            MessageBox.Show("Could not launch the emulator: " & ex.Message, "Game")
        End Try
    End Sub

    Private ReadOnly GbaPage As New TabPage("GBA")
    Private ReadOnly GbaList As New ListBox()

    Private ReadOnly NoArtwork As New Label()

    Private Sub BuildGameLayout()
        ContentPanel.SuspendLayout()
        Try
            Dim root As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .RowCount = 2, .Margin = Padding.Empty}
            root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 48))
            root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 52))
            root.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
            root.RowStyles.Add(New RowStyle(SizeType.Absolute, 48))
            ContentPanel.Controls.Add(root)

            Dim details As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 5, .Margin = New Padding(0, 0, 8, 0)}
            details.RowStyles.Add(New RowStyle(SizeType.Absolute, 42))
            details.RowStyles.Add(New RowStyle(SizeType.Absolute, 52))
            details.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
            details.RowStyles.Add(New RowStyle(SizeType.Absolute, 26))
            details.RowStyles.Add(New RowStyle(SizeType.Absolute, 64))
            root.Controls.Add(details, 0, 0)

            LabelGameTitle.AutoSize = False
            LabelGameTitle.Dock = DockStyle.Fill
            LabelGameTitle.Font = New Font(Me.Font, FontStyle.Bold)
            LabelGameTitle.TextAlign = ContentAlignment.MiddleLeft
            LabelGameTitle.AutoEllipsis = True
            details.Controls.Add(LabelGameTitle, 0, 0)

            LblGameDir.AutoSize = False
            LblGameDir.Dock = DockStyle.Fill
            LblGameDir.AutoEllipsis = True
            LblGameDir.TextAlign = ContentAlignment.MiddleLeft
            details.Controls.Add(LblGameDir, 0, 1)

            Dim artwork As New Panel With {.Dock = DockStyle.Fill, .Margin = New Padding(0, 4, 0, 4)}
            picPoster.Dock = DockStyle.Fill
            picPoster.SizeMode = PictureBoxSizeMode.Zoom
            NoArtwork.Text = "No artwork available"
            NoArtwork.Dock = DockStyle.Fill
            NoArtwork.TextAlign = ContentAlignment.MiddleCenter
            artwork.Controls.Add(NoArtwork)
            artwork.Controls.Add(picPoster)
            picPoster.Visible = picPoster.Image IsNot Nothing
            details.Controls.Add(artwork, 0, 2)

            LblGenre.AutoSize = False
            LblGenre.Dock = DockStyle.Fill
            LblGenre.Text = ""
            details.Controls.Add(LblGenre, 0, 3)

            PanelInfo.Dock = DockStyle.Fill
            PanelInfo.Controls.Clear()
            Dim notes As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .RowCount = 1, .Margin = Padding.Empty}
            notes.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50))
            notes.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50))
            LabelAppNote.Text = ""
            LabelOperatorNotes.Text = ""
            LabelAppNote.Dock = DockStyle.Fill
            LabelOperatorNotes.Dock = DockStyle.Fill
            notes.Controls.Add(LabelAppNote, 0, 0)
            notes.Controls.Add(LabelOperatorNotes, 1, 0)
            PanelInfo.Controls.Add(notes)
            details.Controls.Add(PanelInfo, 0, 4)

            TabPageGameWinList.Controls.Add(ListGamesWin)
            TabPageGameXboxList.Controls.Add(ListGamesXbox)
            TabPageGamePlaystationList.Controls.Add(ListGamesPlaystation)
            TabPageGameNintendoList.Controls.Add(ListGamesNintendo)
            For Each list As ListBox In {ListGamesWin, ListGamesXbox, ListGamesPlaystation, ListGamesNintendo}
                list.Dock = DockStyle.Fill
            Next
            TabControlGameLists.TabPages.AddRange(New TabPage() {TabPageGameWinList, TabPageGameXboxList, TabPageGamePlaystationList, TabPageGameNintendoList})
            TabControlGameLists.Dock = DockStyle.Fill
            TabControlGameLists.Margin = Padding.Empty
            root.Controls.Add(TabControlGameLists, 1, 0)

            Dim actions As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .FlowDirection = FlowDirection.LeftToRight, .WrapContents = False, .Margin = Padding.Empty}
            ButtonPlayGame.Text = "Play"
            ButtonOpenGameFolder.Text = "Open folder"
            ButtonRefresh.Text = "Refresh"
            For Each button As RoundedButton In {ButtonPlayGame, ButtonOpenGameFolder, ButtonRefresh}
                button.Size = New Size(130, 40)
                button.Cursor = Cursors.Hand
                actions.Controls.Add(button)
            Next
            root.Controls.Add(actions, 0, 1)
            root.SetColumnSpan(actions, 2)
        Finally
            ContentPanel.ResumeLayout(True)
        End Try
        LayoutSubtitle()
        SubtitleIsland.BackColor = ForeColor
        SubtitleLabel.BackColor = ForeColor
        SubtitleLabel.ForeColor = BackColor
        SubtitleIsland.BringToFront()
    End Sub

    Private Sub LayoutSubtitle() Handles PanelBody.Resize
        If SubtitleIsland Is Nothing OrElse SubtitleLabel Is Nothing OrElse PanelBody Is Nothing Then Return
        Dim preferred As Size = TextRenderer.MeasureText(SubtitleLabel.Text, SubtitleLabel.Font)
        Dim width As Integer = Math.Min(Math.Max(1, PanelBody.ClientSize.Width - 16), preferred.Width + SubtitleIsland.Padding.Horizontal)
        SubtitleIsland.SetBounds((PanelBody.ClientSize.Width - width) \ 2, 35, width, preferred.Height + SubtitleIsland.Padding.Vertical)
    End Sub

    Private Sub RoundSubtitleIsland() Handles SubtitleIsland.SizeChanged
        Dim w As Integer = SubtitleIsland.ClientSize.Width
        Dim h As Integer = SubtitleIsland.ClientSize.Height
        If w < 2 OrElse h < 2 Then Return
        Dim diameter As Integer = Math.Min(w, h)
        Using shape As New System.Drawing.Drawing2D.GraphicsPath()
            shape.AddArc(0, 0, diameter, diameter, 90, 180)
            shape.AddArc(w - diameter, 0, diameter, diameter, 270, 180)
            shape.CloseFigure()
            SubtitleIsland.Region = New Region(shape)
        End Using
    End Sub
    Private Sub RefreshEmulatedGames()
        PopulateEmulatedList(ListGamesPlaystation, {"PlayStation", "PSX", "PS1"}, True)
        PopulateEmulatedList(GbaList, {"Gameboy Advance", "Game Boy Advance", "GBA"}, False)
        GameNamer()
    End Sub

    Private Sub PopulateEmulatedList(list As ListBox, folders As String(), isPsx As Boolean)
        Dim previous = TryCast(list.SelectedItem, EmulatedGame)
        Dim entries As New List(Of EmulatedGame)
        Dim seen As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        For Each folder As String In folders
            For Each romPath As String In EnumerateRomFiles(Path.Combine(RomLibrary, folder), isPsx)
                If seen.Add(romPath) Then entries.Add(New EmulatedGame(romPath, isPsx))
            Next
        Next

        list.BeginUpdate()
        Try
            list.Items.Clear()
            For Each entry As EmulatedGame In entries.OrderBy(Function(item) item.Title, StringComparer.OrdinalIgnoreCase)
                list.Items.Add(entry)
                If previous IsNot Nothing AndAlso String.Equals(previous.RomPath, entry.RomPath, StringComparison.OrdinalIgnoreCase) Then
                    list.SelectedItem = entry
                End If
            Next
            If list.SelectedIndex < 0 AndAlso list.Items.Count > 0 Then list.SelectedIndex = 0
        Finally
            list.EndUpdate()
        End Try
    End Sub

    Private Shared Iterator Function EnumerateRomFiles(root As String, isPsx As Boolean) As IEnumerable(Of String)
        For Each folder As String In SafeDirectories(root)
            Dim files As String() = SafeFiles(folder)
            Dim hasDiscDescriptor As Boolean = files.Any(Function(f) String.Equals(Path.GetExtension(f), ".cue", StringComparison.OrdinalIgnoreCase) OrElse String.Equals(Path.GetExtension(f), ".m3u", StringComparison.OrdinalIgnoreCase))
            For Each file As String In files
                Dim ext As String = Path.GetExtension(file).ToLowerInvariant()
                If (isPsx AndAlso ({".cue", ".chd", ".pbp", ".iso", ".m3u"}.Contains(ext) OrElse (ext = ".bin" AndAlso Not hasDiscDescriptor))) OrElse
                    (Not isPsx AndAlso {".gba", ".agb"}.Contains(ext)) Then
                    Yield file
                End If
            Next
        Next
    End Function

    Private Shared Iterator Function SafeDirectories(root As String) As IEnumerable(Of String)
        Dim pending As New Stack(Of String)
        If Directory.Exists(root) Then pending.Push(root)
        While pending.Count > 0
            Dim current As String = pending.Pop()
            Yield current
            Dim children As String() = {}
            Try
                children = Directory.GetDirectories(current)
            Catch ex As IOException
            Catch ex As UnauthorizedAccessException
            End Try
            For Each child As String In children
                Try
                    If (File.GetAttributes(child) And FileAttributes.ReparsePoint) = 0 Then pending.Push(child)
                Catch ex As IOException
                Catch ex As UnauthorizedAccessException
                End Try
            Next
        End While
    End Function

    Private Shared Function SafeFiles(folder As String) As String()
        Try
            Return Directory.GetFiles(folder)
        Catch ex As IOException
            Return {}
        Catch ex As UnauthorizedAccessException
            Return {}
        End Try
    End Function

    Private Function FindEmulator(isPsx As Boolean) As String
        Dim names As String() = If(isPsx,
            {"duckstation-qt-x64-ReleaseLTCG.exe", "duckstation-qt.exe", "duckstation-nogui.exe"},
            {"mGBA.exe", "mgba-qt.exe"})
        Dim folders As String() = If(isPsx, {"PlayStation", "PSX", "PS1", "Duckstation"}, {"Gameboy Advance", "Game Boy Advance", "GBA", "mGBA"})
        For Each folder As String In folders
            For Each relative As String In {"", "p.data", "portable", "bin"}
                For Each name As String In names
                    Dim candidate As String = Path.Combine(EmulatorRoot, folder, relative, name)
                    If File.Exists(candidate) Then Return candidate
                Next
            Next
        Next
        For Each folder As String In folders
            For Each directory As String In SafeDirectories(Path.Combine(EmulatorRoot, folder))
                For Each name As String In names
                    Dim candidate As String = Path.Combine(directory, name)
                    If File.Exists(candidate) Then Return candidate
                Next
            Next
        Next
        For Each name As String In names
            Dim candidate As String = Path.Combine(EmulatorRoot, name)
            If File.Exists(candidate) Then Return candidate
        Next
        Return Nothing
    End Function

    Private Function SelectedEmulatedGame() As EmulatedGame
        If TabControlGameLists.SelectedTab Is TabPageGamePlaystationList Then Return TryCast(ListGamesPlaystation.SelectedItem, EmulatedGame)
        If TabControlGameLists.SelectedTab Is GbaPage Then Return TryCast(GbaList.SelectedItem, EmulatedGame)
        Return Nothing
    End Function

    Private Sub LaunchSelectedEmulatedGame()
        Dim entry As EmulatedGame = SelectedEmulatedGame()
        If entry Is Nothing Then
            MessageBox.Show("Select a game first. Use Refresh after adding ROMs.", "Game")
            Return
        End If
        Dim emulator As String = FindEmulator(entry.IsPsx)
        If String.IsNullOrEmpty(emulator) Then
            Dim expected As String = If(entry.IsPsx, "DuckStation", "mGBA")
            MessageBox.Show(expected & " was not found under " & EmulatorRoot & ".", "Game")
            Return
        End If
        Dim rom As String = entry.RomPath
        StartEmulation(emulator, rom)
    End Sub

    Private Class EmulatedGame
        Public ReadOnly RomPath As String
        Public ReadOnly IsPsx As Boolean
        Public ReadOnly Title As String

        Public Sub New(path As String, psx As Boolean)
            RomPath = path
            IsPsx = psx
            Title = System.IO.Path.GetFileNameWithoutExtension(path)
        End Sub

        Public Overrides Function ToString() As String
            Return Title
        End Function
    End Class
    'Variable Start
    ' Debug switch not implemented yet
    ' Dim ShowTemplate As Boolean = My.Settings.DebugFeatures
    Dim ShowTemplate As Boolean = True

    'Directories
    Dim ArgusDir As String = Environment.GetEnvironmentVariable("argus")
    Dim GameLibDir As String = GameLibrary


    Dim GameboyDir As String = RomLibrary & "\Gameboy Advance"

    Dim PlayStationDir As String = RomLibrary & "\PlayStation"
    Dim PlayStation2Dir As String = RomLibrary & "\PlayStation2"
    Dim PlayStation3Dir As String = RomLibrary & "\PlayStation3"
    Dim WinDir As String = GameLibDir
    Dim XboxDir As String = RomLibrary & "\Xbox"
    Dim Xbox360Dir As String = RomLibrary & "\Xbox360"
    Dim Nintendo64Dir As String = RomLibrary & "\Nintendo64"
    Dim GameCubeDir As String = RomLibrary & "\GameCube"
    Dim WiiDir As String = RomLibrary & "\Wii"
    Dim WiiUDir As String = RomLibrary & "\WiiU"
    Dim SwitchDir As String = RomLibrary & "\Switch"

    Dim CurrentDir As String = GameLibDir

    'Buttons
    Dim PlayDr As String


    Dim GameName As String
    Dim GamePlatform As String
    Dim GameRelease As String

    'XML Dims
    Dim m_xmld As XmlDocument
    Dim m_nodelist As XmlNodeList
    Dim m_node As XmlNode


    'Form Load
    Private Sub FormGame_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        BuildGameLayout()
        TabPageGamePlaystationList.Text = "PSX"
        GbaList.Dock = DockStyle.Fill
        GbaPage.Controls.Add(GbaList)
        TabControlGameLists.TabPages.Add(GbaPage)
        AddHandler GbaList.SelectedIndexChanged, Sub(s As Object, args As EventArgs) GameNamer()
        AddHandler GbaList.DoubleClick, Sub(s As Object, args As EventArgs) LaunchSelectedEmulatedGame()
        AddHandler ListGamesPlaystation.DoubleClick, Sub(s As Object, args As EventArgs) LaunchSelectedEmulatedGame()
        TabControlGameLists.SelectedTab = TabPageGamePlaystationList
        RefreshEmulatedGames()
    End Sub

    'Game list builder
    ''' <summary>
    ''' 
    ''' </summary>
    ''' <param name="Platform">Windows, Playstation, Xbox, Nintendo</param>

    Public Sub GameListBuilder(Platform As String)

        Dim TargetList As ListBox = ListGamesWin

        'Supported Platforms:
        '3DS, Gameboy, Gameboy Color, Gameboy Advanced, Gamecube, GOG, N64, Playstation 1
        'Playstation 2, Playstation 3, Playstation Portable, Steam, Switch, Wii, Xbox, Xbox 360
        Select Case Platform

            Case = "Windows"
                CurrentDir = WinDir
                TargetList = ListGamesWin

            Case = "Playstation"
                CurrentDir = "\rom" & PlayStationDir
                TargetList = ListGamesPlaystation

                ' Case = "Xbox"
                ' CurrentDir = "\rom" & XboxDir
                'TargetList = ListGamesXbox

                ' Case = "Nintendo"
                'CurrentDir = "\rom" & GameboyDir
                'TargetList = ListGamesNintendo

        End Select


        Try
            For Each item In Directory.EnumerateDirectories(CurrentDir)

                TargetList.Items.Add(item.Remove(0, CurrentDir.Length + 1))

            Next
        Catch ex As Exception

            MsgBox("Warning, directory issue: " & ex.ToString)

        End Try


        If ShowTemplate = False Then

            Select Case Platform

                Case = "Windows"
                    TargetList.Items.RemoveAt(0)
                    TargetList.Items.RemoveAt(0)

                Case = "Playstation"

                Case = "Xbox"
                    TargetList.Items.RemoveAt(0)

                Case = "Nintendo"

            End Select

        End If

    End Sub

    'Empty
    Public Sub GameListClearer(Platform As String)

        Dim TargetList As ListBox = ListGamesWin
        Dim ItemsToScrub As Integer = 1

        Select Case Platform

            Case = "Windows"
                TargetList = ListGamesWin

            Case = "Playstation"
                TargetList = ListGamesPlaystation

            Case = "Xbox"
                TargetList = ListGamesXbox

            Case = "Nintendo"
                TargetList = ListGamesNintendo

        End Select

        ItemsToScrub = TargetList.Items.Count

        For i = 1 To ItemsToScrub
            TargetList.Items.RemoveAt(0)
        Next

    End Sub

    'Empty
    Public Sub GameThings()


    End Sub

    'Ignore for now
    Public Sub LoadGame()

        m_xmld = New XmlDocument

        'Chose document to load
        m_xmld.Load(GameLibDir + "\Windows\Argus Library\library.xml")

        'Fetch nodes
        m_nodelist = m_xmld.GetElementsByTagName("Game")


        For Each m_node In m_nodelist

            ListGamesWin.Items.Add(m_node.Item("Name").InnerText)

        Next


    End Sub


    Private Sub TabControlGameLists_SelectedIndexChanged(sender As Object, e As EventArgs) Handles TabControlGameLists.SelectedIndexChanged

        If TabControlGameLists.SelectedTab Is Nothing Then Return
        Dim CurrentTab As String = TabControlGameLists.SelectedTab.Text
        Dim GameList As ListBox

        Select Case CurrentTab
            Case = "Win"
                GameList = ListGamesWin
            Case = "Xbox"
                GameList = ListGamesXbox
            Case = "Playstation"
                GameList = ListGamesPlaystation
            Case = "Nintendo"
                GameList = ListGamesNintendo
        End Select

        GameNamer()

    End Sub

    Private Sub lstGamesWin_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListGamesWin.SelectedIndexChanged
        GameNamer()
    End Sub

    Private Sub ListGamesXbox_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListGamesXbox.SelectedIndexChanged
        GameNamer()
    End Sub

    Private Sub ListGamesPlaystation_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListGamesPlaystation.SelectedIndexChanged
        GameNamer()
    End Sub

    Private Sub ListGamesNintendo_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListGamesNintendo.SelectedIndexChanged
        GameNamer()
    End Sub


    Public Sub GameNamer()
        picPoster.Visible = picPoster.Image IsNot Nothing
        NoArtwork.Visible = picPoster.Image Is Nothing
        If TabControlGameLists.SelectedTab Is Nothing Then Return

        If TabControlGameLists.SelectedTab Is TabPageGamePlaystationList OrElse TabControlGameLists.SelectedTab Is GbaPage Then
            Dim entry As EmulatedGame = SelectedEmulatedGame()
            If entry Is Nothing Then
                CurrentDir = If(TabControlGameLists.SelectedTab Is GbaPage, GameboyDir, PlayStationDir)
                LblGameDir.Text = CurrentDir
                LabelGameTitle.Text = "No ROMs found"
            Else
                CurrentDir = Path.GetDirectoryName(entry.RomPath)
                LblGameDir.Text = CurrentDir
                LabelGameTitle.Text = entry.Title
            End If
            Return
        End If

        If TabControlGameLists.SelectedTab Is Nothing Then Return
        Dim CurrentTab As String = TabControlGameLists.SelectedTab.Text
        Dim GameList As ListBox = ListGamesWin


        Select Case CurrentTab

            Case = "Win"
                GameList = ListGamesWin
                CurrentDir = WinDir

            Case = "Xbox"
                GameList = ListGamesXbox
                CurrentDir = XboxDir

            Case = "Playstation"
                GameList = ListGamesPlaystation
                CurrentDir = PlayStationDir

            Case = "Nintendo"
                GameList = ListGamesNintendo
                CurrentDir = GameboyDir

        End Select


        CurrentDir = CurrentDir + "\" + GameList.SelectedItem
        LblGameDir.Text = CurrentDir


        If System.IO.File.Exists(CurrentDir + "\app") Then



            Using FileReader As StreamReader = File.OpenText(CurrentDir + "\app")

                Dim s As String

                s = FileReader.ReadLine()

                LabelGameTitle.Text = s

            End Using

        Else

            LabelGameTitle.Text = GameList.SelectedItem

        End If


    End Sub

    'Launch Game
    Private Sub ButtonPlayGame_Click(sender As Object, e As EventArgs) Handles ButtonPlayGame.Click

        If TabControlGameLists.SelectedTab Is TabPageGamePlaystationList OrElse TabControlGameLists.SelectedTab Is GbaPage Then
            LaunchSelectedEmulatedGame()
            Return
        End If

        Dim Arguments As String = ""
        Dim App As String = "play"
        If TabControlGameLists.SelectedTab Is Nothing Then Return
        Dim CurrentTab As String = TabControlGameLists.SelectedTab.Text
        Dim GameLauncher As New ProcessStartInfo
        Dim Game As String
        Dim WorkingDir As String = CurrentDir

        Select Case CurrentTab

            Case = "Win" 'Check for 'play' file

                If System.IO.File.Exists(CurrentDir + "\" + App) = False Then

                    MsgBox("This game is not configured correctly")
                    GoTo endsub

                ElseIf System.IO.File.Exists(CurrentDir + "\steam") = True Then

                    Dim SteamLaunch As Integer

                    SteamLaunch = MsgBox("Launch Steam Version?", vbYesNo)

                    If SteamLaunch = 1 Then

                        Using FileReader As StreamReader = File.OpenText(CurrentDir + "\Steam")

                            Dim s As String

                            s = FileReader.ReadLine()

                            'Not currently available
                            ' SteamLauncher(Convert.ToInt64(s))

                        End Using

                    End If

                End If


            Case = "Xbox"

                If System.IO.File.Exists(CurrentDir + "\default.xbe") = True Then

                    GameLauncher.FileName = XboxDir + "\emulator\cxbx-reloaded\cxbx.exe"
                    GameLauncher.WorkingDirectory = WorkingDir
                    WorkingDir = WorkingDir & "\default.xbe"


                    GameLauncher.Arguments = """" + WorkingDir + """"

                    Process.Start(GameLauncher)

                End If

                GoTo endsub

            Case = "Playstation"

                WorkingDir = PlayStationDir + "\emulator\PCSX2"
                GameLauncher.FileName = PlayStationDir + "\emulator\PCSX2\pcsx2.exe"
                GameLauncher.WorkingDirectory = WorkingDir
                Game = PlayStationDir + "\roms\" + ListGamesPlaystation.SelectedItem.ToString + "\" + ListGamesPlaystation.SelectedItem.ToString + ".iso"

                GameLauncher.Arguments = """" + Game + """" + " --portable --nogui --fullscreen"


                If File.Exists(Game) = False Then

                    MsgBox("You seem to be missing a few relics")

                    GoTo endsub

                End If

                Process.Start(GameLauncher)

                GoTo endsub

            Case = "Nintendo"

                MsgBox("Fuck")
                GoTo endsub

        End Select


        Using FileReader As StreamReader = File.OpenText(CurrentDir + "\" + App)

            Dim s As String

            s = FileReader.ReadLine()

            GameLauncher.FileName = CurrentDir + "\" + s

            GameLauncher.WorkingDirectory = WorkingDir

            If Arguments = "" Then

                'MsgBox(Game.FileName.ToString)'Debug Feature
                Process.Start(GameLauncher)
                GoTo endsub

            End If

            GameLauncher.Arguments = Arguments

            Process.Start(GameLauncher)

        End Using


endsub:
    End Sub

    'Open Current Folder
    Private Sub ButtonOpenGameFolder_Click(sender As Object, e As EventArgs) Handles ButtonOpenGameFolder.Click

        If Directory.Exists(CurrentDir) Then
            Process.Start("explorer.exe", """" & CurrentDir & """")
        Else
            MessageBox.Show("The game folder could not be found.", "Game")
        End If

    End Sub

    Private Sub ButtonRefresh_Click(sender As Object, e As EventArgs) Handles ButtonRefresh.Click

        RefreshEmulatedGames()
        Return
        ' Refresh is handled above.


    End Sub

End Class