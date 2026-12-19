Imports System.Collections.Generic
Imports System.Linq
Imports System.Management
Imports System.Threading.Tasks
Imports System.Drawing
Imports System.Windows.Forms

Public Class SystemStats
    Private ReadOnly fields As New Dictionary(Of String, Label)
    Private ReadOnly refreshButton As New RoundedButton()
    Private ReadOnly copyButton As New RoundedButton()
    Private ReadOnly status As New Label()
    Private busy As Boolean

    Private Sub SystemStats_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        BuildDashboard()
        RefreshStats()
    End Sub

    Private Sub LayoutContent() Handles PanelBody.Resize
        If SubtitleIsland Is Nothing OrElse SubtitleLabel Is Nothing OrElse PanelBody Is Nothing Then Return
        Dim preferred As Size = TextRenderer.MeasureText(SubtitleLabel.Text, SubtitleLabel.Font)
        Dim width As Integer = Math.Min(Math.Max(1, PanelBody.ClientSize.Width - 16), preferred.Width + SubtitleIsland.Padding.Horizontal)
        Dim height As Integer = preferred.Height + SubtitleIsland.Padding.Vertical
        SubtitleIsland.SetBounds((PanelBody.ClientSize.Width - width) \ 2, 35, width, height)
    End Sub

    Private Sub RoundSubtitleIsland() Handles SubtitleIsland.SizeChanged
        Dim w As Integer = SubtitleIsland.ClientSize.Width
        Dim h As Integer = SubtitleIsland.ClientSize.Height
        If w < 2 OrElse h < 2 Then Return
        Dim diameter As Integer = Math.Min(w, h)
        Using path As New System.Drawing.Drawing2D.GraphicsPath()
            path.AddArc(0, 0, diameter, diameter, 90, 180)
            path.AddArc(w - diameter, 0, diameter, diameter, 270, 180)
            path.CloseFigure()
            SubtitleIsland.Region = New Region(path)
        End Using
    End Sub
    Private Sub BuildDashboard()
        SubtitleIsland.BackColor = Me.ForeColor
        SubtitleLabel.BackColor = Me.ForeColor
        SubtitleLabel.ForeColor = Me.BackColor
        LayoutContent()
        SubtitleIsland.BringToFront()

        Dim root As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 2, .Margin = Padding.Empty}
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 44))
        ContentPanel.Controls.Add(root)

        Dim scroll As New Panel With {.Dock = DockStyle.Fill, .AutoScroll = True, .Margin = Padding.Empty}
        root.Controls.Add(scroll, 0, 0)
        Dim sections As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 3, .MinimumSize = New Size(0, 300), .Margin = Padding.Empty}
        For i As Integer = 0 To 2
            sections.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0! / 3))
        Next
        scroll.Controls.Add(sections)
        AddSection(sections, 0, "Processor", {"CPU", "CPU architecture", "Cores / threads"})
        AddSection(sections, 1, "Memory", {"Physical memory", "Available memory"})
        AddSection(sections, 2, "Operating system", {"Operating system", "Version", "Computer", "System uptime"})

        Dim footer As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 3, .RowCount = 1, .Margin = Padding.Empty}
        footer.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        footer.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 112))
        footer.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 124))
        status.AutoSize = True
        status.Anchor = AnchorStyles.Left
        footer.Controls.Add(status, 0, 0)
        refreshButton.Text = "Refresh"
        copyButton.Text = "Copy report"
        refreshButton.Dock = DockStyle.Fill
        copyButton.Dock = DockStyle.Fill
        refreshButton.Cursor = Cursors.Hand
        copyButton.Cursor = Cursors.Hand
        AddHandler refreshButton.Click, Sub() RefreshStats()
        AddHandler copyButton.Click, AddressOf CopyReport
        footer.Controls.Add(refreshButton, 1, 0)
        footer.Controls.Add(copyButton, 2, 0)
        root.Controls.Add(footer, 0, 1)
    End Sub
    Private Sub AddSection(parent As TableLayoutPanel, row As Integer, title As String, keys As String())
        Dim section As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .RowCount = keys.Length + 1, .Margin = New Padding(0, 0, 0, 4)}
        section.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25))
        section.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 75))
        section.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        Dim heading As New Label With {.Text = title, .AutoSize = True, .Font = New Font(Me.Font, FontStyle.Bold), .Margin = New Padding(0, 0, 0, 2)}
        section.Controls.Add(heading, 0, 0)
        section.SetColumnSpan(heading, 2)
        For i As Integer = 0 To keys.Length - 1
            section.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0! / keys.Length))
            Dim caption As New Label With {.Text = keys(i), .Dock = DockStyle.Fill, .TextAlign = ContentAlignment.MiddleLeft, .Margin = Padding.Empty}
            Dim value As New Label With {.Text = "Loading...", .Dock = DockStyle.Fill, .TextAlign = ContentAlignment.MiddleLeft, .AutoEllipsis = True, .Margin = Padding.Empty}
            fields(keys(i)) = value
            section.Controls.Add(caption, 0, i + 1)
            section.Controls.Add(value, 1, i + 1)
        Next
        parent.Controls.Add(section, 0, row)
    End Sub
    Private Async Sub RefreshStats()
        If busy Then Return
        busy = True
        refreshButton.Enabled = False
        copyButton.Enabled = False
        status.Text = "Reading information..."
        Try
            Dim result = Await Task.Run(Function() ReadStats())
            If IsDisposed OrElse Disposing Then Return
            For Each pair In fields
                pair.Value.Text = If(result.ContainsKey(pair.Key), result(pair.Key), "Unavailable")
            Next
            status.Text = "Updated " & DateTime.Now.ToString("T")
        Catch ex As Exception
            If Not IsDisposed Then status.Text = "Unable to update"
        Finally
            busy = False
            If Not IsDisposed AndAlso Not Disposing Then
                refreshButton.Enabled = True
                copyButton.Enabled = True
            End If
        End Try
    End Sub

    Private Shared Function ReadStats() As Dictionary(Of String, String)
        Dim result As New Dictionary(Of String, String) From {{"Computer", Environment.MachineName}}
        Try
            Using searcher As New ManagementObjectSearcher("SELECT Name, Architecture, NumberOfCores, NumberOfLogicalProcessors FROM Win32_Processor")
                Using items = searcher.Get()
                    Dim names As New List(Of String)
                    Dim architectures As New List(Of String)
                    Dim cores As Integer = 0
                    Dim threads As Integer = 0
                    For Each item As ManagementObject In items
                        Using item
                            names.Add(Convert.ToString(item("Name")).Trim())
                            cores += Convert.ToInt32(item("NumberOfCores"))
                            threads += Convert.ToInt32(item("NumberOfLogicalProcessors"))
                            Dim arch As String
                            Select Case Convert.ToString(item("Architecture"))
                                Case "0" : arch = "x86"
                                Case "9" : arch = "x64"
                                Case "5" : arch = "ARM"
                                Case "12" : arch = "ARM64"
                                Case "6" : arch = "Itanium"
                                Case Else : arch = "Unknown"
                            End Select
                            If Not architectures.Contains(arch) Then architectures.Add(arch)
                        End Using
                    Next
                    If names.Count > 0 Then
                        result("CPU") = String.Join(" / ", names.Distinct().ToArray())
                        result("CPU architecture") = String.Join(", ", architectures.ToArray())
                        result("Cores / threads") = cores & " cores / " & threads & " threads"
                    End If
                End Using
            End Using
        Catch ex As Exception
        End Try
        Try
            Using searcher As New ManagementObjectSearcher("SELECT Caption, Version, TotalVisibleMemorySize, FreePhysicalMemory, LastBootUpTime FROM Win32_OperatingSystem")
                Using items = searcher.Get()
                    For Each item As ManagementObject In items
                        Using item
                            result("Operating system") = Convert.ToString(item("Caption"))
                            result("Version") = Convert.ToString(item("Version"))
                            result("Physical memory") = FormatMemory(item("TotalVisibleMemorySize"))
                            result("Available memory") = FormatMemory(item("FreePhysicalMemory"))
                            Dim uptime = DateTime.Now - ManagementDateTimeConverter.ToDateTime(Convert.ToString(item("LastBootUpTime")))
                            result("System uptime") = uptime.Days & "d " & uptime.Hours & "h " & uptime.Minutes & "m"
                        End Using
                        Exit For
                    Next
                End Using
            End Using
        Catch ex As Exception
        End Try
        Return result
    End Function
    Private Shared Function FormatMemory(kilobytes As Object) As String
        If kilobytes Is Nothing Then Return "Unavailable"
        Return (Convert.ToDouble(kilobytes) / 1048576.0).ToString("0.0") & " GiB"
    End Function

    Private Sub CopyReport(sender As Object, e As EventArgs)
        Dim report As New System.Text.StringBuilder("System Stats" & Environment.NewLine)
        For Each key In {"CPU", "CPU architecture", "Cores / threads", "Physical memory", "Available memory", "Operating system", "Version", "Computer", "System uptime"}
            report.AppendLine(key & ": " & fields(key).Text)
        Next
        Try
            Clipboard.SetText(report.ToString())
            status.Text = "Report copied"
        Catch ex As System.Runtime.InteropServices.ExternalException
            status.Text = "Clipboard unavailable"
        End Try
    End Sub
End Class