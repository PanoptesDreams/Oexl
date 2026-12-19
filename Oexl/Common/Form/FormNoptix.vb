Imports System.Drawing.Drawing2D

Public Class FormNoptix
    ' The designer constructs inherited forms without a fully initialized application.
    Private ReadOnly Property IsDesignSurface As Boolean
        Get
            Return Me.DesignMode OrElse
                (Me.Site IsNot Nothing AndAlso Me.Site.DesignMode) OrElse
                System.ComponentModel.LicenseManager.UsageMode = System.ComponentModel.LicenseUsageMode.Designtime
        End Get
    End Property

    ' Keep normal bounds separate from maximized and minimized bounds.
    Private transformTracking As Boolean
    Private applyingTransform As Boolean
    Private normalTransform As Rectangle
    Private transformChanged As Boolean

    Friend Function TryRestoreCustomTransform() As Boolean
        If transformTracking AndAlso transformChanged Then
            applyingTransform = True
            Try
                Bounds = FitToArea(normalTransform, Screen.FromRectangle(normalTransform).WorkingArea)
            Finally
                applyingTransform = False
            End Try
            Return True
        End If

        Dim key As String = Me.GetType().FullName
        For Each entry As String In If(My.Settings.WindowTransforms, String.Empty).Split(ChrW(10))
            Dim parts() As String = entry.Trim().Split("|"c)
            If parts.Length <> 5 OrElse parts(0) <> key Then Continue For

            Dim values(3) As Integer
            Dim valid As Boolean = True
            For i As Integer = 0 To 3
                If Not Integer.TryParse(parts(i + 1), Global.System.Globalization.NumberStyles.Integer, Global.System.Globalization.CultureInfo.InvariantCulture, values(i)) Then valid = False
            Next
            If Not valid OrElse values(2) <= 0 OrElse values(3) <= 0 Then Continue For

            applyingTransform = True
            Try
                Dim restored As New Rectangle(values(0), values(1), values(2), values(3))
                Bounds = FitToArea(restored, Screen.FromRectangle(restored).WorkingArea)
            Finally
                applyingTransform = False
            End Try
            Return True
        Next
        Return False
    End Function

    Private Function FitToArea(boundsToFit As Rectangle, area As Rectangle) As Rectangle
        Dim width As Integer = Math.Min(boundsToFit.Width, area.Width)
        Dim height As Integer = Math.Min(boundsToFit.Height, area.Height)
        Dim x As Integer = Math.Max(area.Left, Math.Min(boundsToFit.X, area.Right - width))
        Dim y As Integer = Math.Max(area.Top, Math.Min(boundsToFit.Y, area.Bottom - height))
        Return New Rectangle(x, y, width, height)
    End Function

    Friend Sub ConstrainToDisplay()
        Bounds = FitToArea(Bounds, Screen.FromRectangle(Bounds).WorkingArea)
    End Sub

    Private Sub TrackTransform(sender As Object, e As EventArgs) Handles Me.LocationChanged, Me.SizeChanged
        If Not transformTracking OrElse applyingTransform OrElse WindowState <> FormWindowState.Normal Then Return
        If Bounds <> normalTransform Then
            normalTransform = Bounds
            transformChanged = True
        End If
    End Sub

    Private Sub StartTransformTracking(sender As Object, e As EventArgs) Handles MyBase.Shown
        normalTransform = Bounds
        transformTracking = True
    End Sub

    Private Sub SaveTransform()
        If Not transformChanged Then Return

        Dim key As String = Me.GetType().FullName
        Dim entries As New List(Of String)
        For Each entry As String In If(My.Settings.WindowTransforms, String.Empty).Split(ChrW(10))
            Dim line As String = entry.Trim()
            If line.Length > 0 AndAlso Not line.StartsWith(key & "|", StringComparison.Ordinal) Then entries.Add(line)
        Next
        entries.Add(String.Format(Global.System.Globalization.CultureInfo.InvariantCulture, "{0}|{1}|{2}|{3}|{4}", key, normalTransform.X, normalTransform.Y, normalTransform.Width, normalTransform.Height))
        My.Settings.WindowTransforms = String.Join(vbLf, entries)
        Try
            My.Settings.Save()
            transformChanged = False
        Catch ex As Exception
            System.Diagnostics.Trace.TraceWarning("Could not save window bounds: " & ex.Message)
        End Try
    End Sub

    Private Sub SaveTransformOnHide(sender As Object, e As EventArgs) Handles Me.VisibleChanged
        If Not Visible Then SaveTransform()
    End Sub

    Private Sub SaveTransformOnClose(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        SaveTransform()
    End Sub

    ' Notes
    ' • The default form size of 1880x1000 is semi-arbitrary and was chosen for two reasons:
    '   1) It is slightly smaller than the common 1920x1080 resolution
    '   2) The Visual Studio IDE has behavioral issues when inheriting and editing this form,
    '      that being the child form is forced to the lower right corner of the screen.


    ' Border
    Private BorderPath As New GraphicsPath()
    Private BorderColor As Color = BorderColorize(BackColor)
    Private BorderRadius As Integer = 20
    Private appliedBorderThickness As Integer
    Private titleNotch As NotchedTitlePanel
    Private currentTitleStyle As FormTitleStyle = FormTitleStyle.Notch

    <System.ComponentModel.Category("Appearance"), System.ComponentModel.DefaultValue(FormTitleStyle.Notch)>
    Public Property TitleStyle As FormTitleStyle
        Get
            Return currentTitleStyle
        End Get
        Set(value As FormTitleStyle)
            If Not [Enum].IsDefined(GetType(FormTitleStyle), value) Then Throw New ArgumentOutOfRangeException(NameOf(value))
            If currentTitleStyle = value Then Return
            currentTitleStyle = value
            LayoutTitleNotch()
        End Set
    End Property

    Private Class NotchedTitlePanel
        Inherits Panel

        Public Property NotchColor As Color
        Public Property SolidBar As Boolean

        Public Sub New()
            SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.SupportsTransparentBackColor, True)
            BackColor = Color.Transparent
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            Dim w As Single = ClientSize.Width - 1
            Dim h As Single = ClientSize.Height - 1
            If w <= 0 OrElse h <= 0 Then Return
            If SolidBar Then
                Using brush As New SolidBrush(NotchColor)
                    e.Graphics.FillRectangle(brush, ClientRectangle)
                End Using
                Return
            End If
            Dim s As Single = Math.Min(h / 2, w / 6)
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
            Using shape As New GraphicsPath()
                shape.StartFigure()
                shape.AddBezier(0, 0, s, 0, s, h, 2 * s, h)
                shape.AddLine(2 * s, h, w - 2 * s, h)
                shape.AddBezier(w - 2 * s, h, w - s, h, w - s, 0, w, 0)
                shape.CloseFigure()
                Using brush As New SolidBrush(NotchColor)
                    e.Graphics.FillPath(brush, shape)
                End Using
            End Using
        End Sub
    End Class

    Private Sub InitializeTitleNotch()
        If titleNotch IsNot Nothing Then Return
        titleNotch = New NotchedTitlePanel With {.NotchColor = BorderColorize(BackColor), .Cursor = Cursors.SizeAll}
        PanelBody.Controls.Add(titleNotch)
        titleNotch.Controls.Add(LabelFormTitle)
        LabelFormTitle.AutoSize = False
        LabelFormTitle.Dock = DockStyle.None
        LabelFormTitle.BackColor = Color.Transparent
        LabelFormTitle.AutoEllipsis = True
        LabelFormTitle.TextAlign = ContentAlignment.MiddleCenter
        LabelFormTitle.Cursor = Cursors.SizeAll
        AddHandler titleNotch.MouseDown, AddressOf Form_MouseDown
        AddHandler titleNotch.MouseMove, AddressOf Form_MouseMove
        AddHandler titleNotch.MouseUp, AddressOf Form_MouseUp
        AddHandler PanelBody.Resize, AddressOf LayoutFormHeader
        AddHandler LabelFormTitle.TextChanged, AddressOf LayoutFormHeader
        AddHandler LabelFormTitle.FontChanged, AddressOf LayoutFormHeader
        For Each button As PictureBox In New PictureBox() {PictureBoxMinimize, PictureBoxMax, PictureBoxClose}
            button.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        Next
        LayoutFormHeader(Nothing, EventArgs.Empty)
    End Sub

    Private Sub LayoutFormHeader(sender As Object, e As EventArgs)
        If PanelBody Is Nothing OrElse PictureBoxClose Is Nothing OrElse PictureBoxMax Is Nothing OrElse PictureBoxMinimize Is Nothing Then Return

        Dim headerHeight As Integer = TextRenderer.MeasureText(LabelFormTitle.Text, LabelFormTitle.Font).Height + 10
        Dim right As Integer = Math.Max(0, PanelBody.ClientSize.Width - 6)
        For Each button As PictureBox In New PictureBox() {PictureBoxClose, PictureBoxMax, PictureBoxMinimize}
            right -= button.Width
            button.Location = New Point(Math.Max(0, right), Math.Max(0, (headerHeight - button.Height) \ 2))
            right -= 6
        Next

        LayoutTitleNotch()
    End Sub

    Private Sub BringCaptionButtonsToFront()
        PictureBoxMinimize.BringToFront()
        PictureBoxMax.BringToFront()
        PictureBoxClose.BringToFront()
    End Sub
    Private Sub LayoutTitleNotch()
        If titleNotch Is Nothing Then Return
        titleNotch.Visible = currentTitleStyle <> FormTitleStyle.None
        If currentTitleStyle = FormTitleStyle.None Then
            BringCaptionButtonsToFront()
            Return
        End If
        Dim textSize As Size = TextRenderer.MeasureText(LabelFormTitle.Text, LabelFormTitle.Font)
        Dim height As Integer = textSize.Height + 10
        titleNotch.SolidBar = currentTitleStyle = FormTitleStyle.Chonk
        If titleNotch.SolidBar Then
            titleNotch.SetBounds(0, 0, PanelBody.ClientSize.Width, height)
            LabelFormTitle.SetBounds(0, 0, titleNotch.Width, height - 3)
            titleNotch.SendToBack()
            titleNotch.Invalidate()
            BringCaptionButtonsToFront()
            Return
        End If
        Dim availableWidth As Integer = Math.Max(0, PictureBoxMinimize.Left - 6)
        Dim width As Integer = Math.Min(availableWidth, textSize.Width + 4 * height)
        Dim inset As Integer = Math.Min(height, width \ 3)
        Dim left As Integer = Math.Min((PanelBody.ClientSize.Width - width) \ 2, availableWidth - width)
        titleNotch.SetBounds(left, 0, width, height)
        LabelFormTitle.SetBounds(inset, 0, Math.Max(0, width - 2 * inset), height - 3)
        titleNotch.BringToFront()
        BringCaptionButtonsToFront()
        titleNotch.Invalidate()
    End Sub

    Friend Sub ApplyBorderThickness()
        If IsDesignSurface Then Return
        Dim thickness As Integer = Math.Max(1, CInt(My.Settings.FormBorderThickness))
        If thickness = appliedBorderThickness OrElse PanelBody Is Nothing Then Return
        appliedBorderThickness = thickness

        Dim innerWidth As Integer = Math.Max(0, ClientSize.Width - 2 * thickness)
        Dim sideHeight As Integer = Math.Max(0, ClientSize.Height - 2 * thickness)
        SuspendLayout()
        Try
            Me.Padding = New Padding(thickness)
            For Each anchor As Panel In New Panel() {PanelAnchorTop, PanelAnchorBottom, PanelAnchorLeft, PanelAnchorRight, PanelAnchorTopLeft, PanelAnchorTopRight, PanelAnchorBottomLeft, PanelAnchorBottomRight}
                anchor.AutoSize = False
            Next
            PanelAnchorTop.Padding = Padding.Empty
            PanelAnchorTop.SetBounds(thickness, 0, innerWidth, thickness)
            PanelAnchorTopLeft.SetBounds(0, 0, thickness, thickness)
            PanelAnchorTopRight.SetBounds(ClientSize.Width - thickness, 0, thickness, thickness)
            PanelAnchorLeft.SetBounds(0, thickness, thickness, sideHeight)
            PanelAnchorRight.SetBounds(ClientSize.Width - thickness, thickness, thickness, sideHeight)
            PanelAnchorBottomLeft.SetBounds(0, ClientSize.Height - thickness, thickness, thickness)
            PanelAnchorBottomRight.SetBounds(ClientSize.Width - thickness, ClientSize.Height - thickness, thickness, thickness)
            PanelAnchorBottom.SetBounds(thickness, ClientSize.Height - thickness, innerWidth, thickness)
            PanelBody.SetBounds(thickness, thickness, innerWidth, sideHeight)
        Finally
            ResumeLayout(True)
        End Try
        LayoutFormHeader(Nothing, EventArgs.Empty)
        Invalidate()
    End Sub

    Private Sub Form_Activated(sender As Object, e As EventArgs) Handles Me.Activated
        If IsDesignSurface Then Return
        ApplyBorderThickness()
    End Sub

    ' Movement
    Private isDragging As Boolean = False
    Private mouseOffset As Point
    Private cursorUp As Point

    ' Close Toggle
    Public HideOnClose As Boolean = True

    ' Form Loading event handler
    Private Sub RoundedForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If IsDesignSurface Then Return
        BorderRadius = Math.Max(1, CInt(My.Settings.FormRadius))

        BackColor = My.Settings.OperatorColorPrimary
        ForeColor = My.Settings.OperatorColorSecondary
        UpdateEdgeColors()
        ApplyBorderThickness()

        ' ToolStrip
        LabelFormTitle.Text = Text
        InitializeTitleNotch()
        'PanelToolStrip.BackColor = My.Settings.OperatorColorPrimary
        'PanelToolStrip.ForeColor = My.Settings.OperatorColorSecondary

        SetRoundEdges() ' Define the initial shape of the GraphicsPath object to be rounded corners

        Positioner(Me, "Center-Center")

        Icon = My.Resources.oexl_small

    End Sub

    Private Sub UpdateEdgeColors()
        If IsDesignSurface Then Return
        Dim edgeColor As Color = BorderColorize(BackColor)
        For Each anchor As Panel In New Panel() {PanelAnchorTop, PanelAnchorBottom, PanelAnchorLeft, PanelAnchorRight, PanelAnchorTopLeft, PanelAnchorTopRight, PanelAnchorBottomLeft, PanelAnchorBottomRight}
            If anchor IsNot Nothing Then anchor.BackColor = edgeColor
        Next
        If My.Settings.SystemDebug Then
            If PanelAnchorTop IsNot Nothing Then PanelAnchorTop.BackColor = Color.LimeGreen
            If PanelAnchorBottom IsNot Nothing Then PanelAnchorBottom.BackColor = Color.Magenta
            If PanelAnchorLeft IsNot Nothing Then PanelAnchorLeft.BackColor = Color.DarkOrange
            If PanelAnchorRight IsNot Nothing Then PanelAnchorRight.BackColor = Color.DeepSkyBlue
            If PanelAnchorTopLeft IsNot Nothing Then PanelAnchorTopLeft.BackColor = Color.Red
            If PanelAnchorTopRight IsNot Nothing Then PanelAnchorTopRight.BackColor = Color.Yellow
            If PanelAnchorBottomLeft IsNot Nothing Then PanelAnchorBottomLeft.BackColor = Color.Violet
            If PanelAnchorBottomRight IsNot Nothing Then PanelAnchorBottomRight.BackColor = Color.Turquoise
        End If
        If titleNotch IsNot Nothing Then
            titleNotch.NotchColor = edgeColor
            titleNotch.Invalidate()
        End If
    End Sub

    ' Observe the control tree so dynamically created layouts are visible too.
    Private ReadOnly debugControls As New HashSet(Of Control)
    Private debugActive As Boolean

    Private Function IsResizeAnchor(control As Control) As Boolean
        Return control Is PanelAnchorTop OrElse control Is PanelAnchorBottom OrElse
            control Is PanelAnchorLeft OrElse control Is PanelAnchorRight OrElse
            control Is PanelAnchorTopLeft OrElse control Is PanelAnchorTopRight OrElse
            control Is PanelAnchorBottomLeft OrElse control Is PanelAnchorBottomRight
    End Function

    Private Sub ObserveDebugControl(control As Control)
        If Not debugControls.Add(control) Then Return
        AddHandler control.ControlAdded, AddressOf DebugControlAdded
        AddHandler control.ControlRemoved, AddressOf DebugControlRemoved
        If control IsNot Me AndAlso Not IsResizeAnchor(control) AndAlso control IsNot titleNotch AndAlso
            (TypeOf control Is Panel OrElse TypeOf control Is Label OrElse TypeOf control Is PictureBox OrElse TypeOf control Is GroupBox) Then
            AddHandler control.Paint, AddressOf PaintDebugOutline
            control.Invalidate()
        End If
        For Each child As Control In control.Controls
            ObserveDebugControl(child)
        Next
    End Sub

    Private Sub StopObservingDebugControl(control As Control)
        If Not debugControls.Remove(control) Then Return
        RemoveHandler control.ControlAdded, AddressOf DebugControlAdded
        RemoveHandler control.ControlRemoved, AddressOf DebugControlRemoved
        RemoveHandler control.Paint, AddressOf PaintDebugOutline
        If Not control.IsDisposed Then control.Invalidate()
        For Each child As Control In control.Controls
            StopObservingDebugControl(child)
        Next
    End Sub

    Private Sub DebugControlAdded(sender As Object, e As ControlEventArgs)
        ObserveDebugControl(e.Control)
    End Sub

    Private Sub DebugControlRemoved(sender As Object, e As ControlEventArgs)
        StopObservingDebugControl(e.Control)
    End Sub

    Private Sub PaintDebugOutline(sender As Object, e As PaintEventArgs)
        Dim control As Control = DirectCast(sender, Control)
        If control.ClientSize.Width < 2 OrElse control.ClientSize.Height < 2 Then Return
        Dim outlineColor As Color = Color.DeepSkyBlue
        If TypeOf control Is Label Then outlineColor = Color.Magenta
        If TypeOf control Is PictureBox Then outlineColor = Color.DarkOrange
        If TypeOf control Is GroupBox Then outlineColor = Color.LimeGreen
        Using pen As New Pen(outlineColor)
            pen.DashStyle = DashStyle.Dot
            e.Graphics.DrawRectangle(pen, 0, 0, control.ClientSize.Width - 1, control.ClientSize.Height - 1)
        End Using
    End Sub

    Private Sub RefreshSystemDebug()
        If debugActive <> My.Settings.SystemDebug Then
            debugActive = My.Settings.SystemDebug
            If debugActive Then
                ObserveDebugControl(Me)
            Else
                StopObservingDebugControl(Me)
            End If
        End If
        UpdateEdgeColors()
    End Sub

    Private Sub DebugSettingChanged(sender As Object, e As System.ComponentModel.PropertyChangedEventArgs)
        If e.PropertyName = NameOf(My.Settings.SystemDebug) Then RefreshSystemDebug()
    End Sub

    Private Sub StartSystemDebug(sender As Object, e As EventArgs) Handles MyBase.Load
        If IsDesignSurface Then Return
        AddHandler My.Settings.PropertyChanged, AddressOf DebugSettingChanged
        RefreshSystemDebug()
    End Sub

    Private Sub StopSystemDebug(sender As Object, e As EventArgs) Handles Me.Disposed
        If IsDesignSurface Then Return
        RemoveHandler My.Settings.PropertyChanged, AddressOf DebugSettingChanged
        StopObservingDebugControl(Me)
    End Sub

    Private Sub Form_BackColorChanged(sender As Object, e As EventArgs) Handles Me.BackColorChanged
        UpdateEdgeColors()
    End Sub


    Private Function BorderColorize(ByVal color As Color) As Color

        'Calculate the perceived brightness of the color using the formula for relative luminance from the sRGB color space.
        Dim luminance As Double = 0.2126 * color.R + 0.7152 * color.G + 0.0722 * color.B

        'Determine whether the color is closer to white or black based on its perceived brightness.
        Dim isLightColor As Boolean = (luminance > 128)

        'Calculate the amount of brightness change needed to produce a visible border.
        Dim delta As Integer = If(isLightColor, -20, 20)

        'Adjust the color brightness by the delta value to produce the new color.
        Dim newR As Integer = color.R + delta
        Dim newG As Integer = color.G + delta
        Dim newB As Integer = color.B + delta

        'Check if any of the RGB values fall outside the valid range of 0-255
        If newR < 0 Then
            newR = Math.Abs(newR)
        ElseIf newR > 255 Then
            newR = 255 - (newR - 255)
        End If

        If newG < 0 Then
            newG = Math.Abs(newG)
        ElseIf newG > 255 Then
            newG = 255 - (newG - 255)
        End If

        If newB < 0 Then
            newB = Math.Abs(newB)
        ElseIf newB > 255 Then
            newB = 255 - (newB - 255)
        End If

        Dim newColor As Color = Color.FromArgb(newR, newG, newB)

        Return newColor

    End Function


    Private Sub RoundedForm_Resize(sender As Object, e As EventArgs) Handles Me.Resize

        SetRoundEdges() ' Update the shape of the GraphicsPath object to match the new size of the form

    End Sub


    Private Sub SetRoundEdges() ' Define the shape of the GraphicsPath object to be rounded corners
        If IsDesignSurface OrElse BorderPath Is Nothing OrElse Width < BorderRadius OrElse Height < BorderRadius Then Return

        BorderPath.Reset()
        BorderPath.StartFigure()

        BorderPath.AddArc(New Rectangle(0, 0, BorderRadius, BorderRadius), 180, 90)
        BorderPath.AddLine(BorderRadius, 0, Me.Width - BorderRadius, 0)
        BorderPath.AddArc(New Rectangle(Me.Width - BorderRadius, 0, BorderRadius, BorderRadius), -90, 90)
        BorderPath.AddLine(Me.Width, 20, Me.Width, Me.Height - BorderRadius)
        BorderPath.AddArc(New Rectangle(Me.Width - BorderRadius, Me.Height - BorderRadius, BorderRadius, BorderRadius), 0, 90)
        BorderPath.AddLine(Me.Width - BorderRadius, Me.Height, BorderRadius, Me.Height)
        BorderPath.AddArc(New Rectangle(0, Me.Height - BorderRadius, BorderRadius, BorderRadius), 90, 90)

        BorderPath.CloseFigure()

        Me.Region = New Region(BorderPath) ' Set the form's Region property to the GraphicsPath object

    End Sub

    ' Form Painting event Handler
    Private Sub RoundedForm_Paint(sender As Object, e As PaintEventArgs) Handles Me.Paint
        If IsDesignSurface OrElse BorderPath Is Nothing Then Return

        BorderColor = BorderColorize(BackColor)

        ' Draw a custom border using Pen and predetermined Arc Paths in SetRoundEdges()
        Using pen1 As New Pen(BorderColor, Math.Max(1, appliedBorderThickness))
            e.Graphics.DrawPath(pen1, BorderPath)
        End Using

    End Sub

#Region "Form Movement"

    Private Sub Form_MouseDown(sender As Object, e As MouseEventArgs) Handles PanelBody.MouseDown, LabelFormTitle.MouseDown

        If WindowState <> FormWindowState.Normal Then Return

        If e.Button = MouseButtons.Left Then


            isDragging = True

            Dim screenPoint As Point = DirectCast(sender, Control).PointToScreen(e.Location)
            mouseOffset = New Point(Left - screenPoint.X, Top - screenPoint.Y)

        End If

    End Sub

    Private Sub Form_MouseMove(sender As Object, e As MouseEventArgs) Handles PanelBody.MouseMove, LabelFormTitle.MouseMove

        If isDragging AndAlso WindowState = FormWindowState.Normal Then

            Dim mousePos As Point = MousePosition

            mousePos.Offset(mouseOffset.X, mouseOffset.Y)

            Dim proposed As New Rectangle(mousePos, Size)
            Bounds = FitToArea(proposed, Screen.FromPoint(MousePosition).WorkingArea)

        End If

    End Sub

    Private Sub Form_MouseUp(sender As Object, e As MouseEventArgs) Handles PanelBody.MouseUp, LabelFormTitle.MouseUp

        If e.Button = MouseButtons.Left Then

            isDragging = False

            cursorUp = MousePosition ' What exactly does this do again?
            ' I think it's a vestige of the "last position" system from argus-legacy

        End If

    End Sub

#End Region

#Region "Form Resizing"

    <Flags>
    Private Enum ResizeEdges
        None = 0
        Left = 1
        Right = 2
        Top = 4
        Bottom = 8
    End Enum

    Private activeResizeEdges As ResizeEdges = ResizeEdges.None
    Private resizeStartBounds As Rectangle
    Private resizeStartCursor As Point
    Private resizeArea As Rectangle
    Private resizePanel As Panel
    Private resizeFromMaximized As Boolean

    Private Sub Anchor_MouseDown(sender As Object, e As MouseEventArgs) Handles PanelAnchorLeft.MouseDown, PanelAnchorRight.MouseDown, PanelAnchorTop.MouseDown, PanelAnchorBottom.MouseDown, PanelAnchorTopLeft.MouseDown, PanelAnchorTopRight.MouseDown, PanelAnchorBottomLeft.MouseDown, PanelAnchorBottomRight.MouseDown
        If e.Button <> MouseButtons.Left OrElse WindowState = FormWindowState.Minimized Then Return

        Dim edges As ResizeEdges = ResizeEdges.None
        If sender Is PanelAnchorLeft OrElse sender Is PanelAnchorTopLeft OrElse sender Is PanelAnchorBottomLeft Then edges = edges Or ResizeEdges.Left
        If sender Is PanelAnchorRight OrElse sender Is PanelAnchorTopRight OrElse sender Is PanelAnchorBottomRight Then edges = edges Or ResizeEdges.Right
        If sender Is PanelAnchorTop OrElse sender Is PanelAnchorTopLeft OrElse sender Is PanelAnchorTopRight Then edges = edges Or ResizeEdges.Top
        If sender Is PanelAnchorBottom OrElse sender Is PanelAnchorBottomLeft OrElse sender Is PanelAnchorBottomRight Then edges = edges Or ResizeEdges.Bottom

        activeResizeEdges = edges
        resizeFromMaximized = WindowState = FormWindowState.Maximized
        resizeArea = Screen.FromRectangle(Bounds).WorkingArea
        resizeStartBounds = If(resizeFromMaximized, resizeArea, Bounds)
        resizeStartCursor = MousePosition
        resizePanel = DirectCast(sender, Panel)
        resizePanel.Capture = True
    End Sub

    Private Sub Anchor_MouseMove(sender As Object, e As MouseEventArgs) Handles PanelAnchorLeft.MouseMove, PanelAnchorRight.MouseMove, PanelAnchorTop.MouseMove, PanelAnchorBottom.MouseMove, PanelAnchorTopLeft.MouseMove, PanelAnchorTopRight.MouseMove, PanelAnchorBottomLeft.MouseMove, PanelAnchorBottomRight.MouseMove
        If activeResizeEdges = ResizeEdges.None OrElse sender IsNot resizePanel Then Return

        Dim deltaX As Integer = MousePosition.X - resizeStartCursor.X
        Dim deltaY As Integer = MousePosition.Y - resizeStartCursor.Y

        If resizeFromMaximized Then
            Dim horizontal As Boolean = (activeResizeEdges And (ResizeEdges.Left Or ResizeEdges.Right)) <> ResizeEdges.None
            Dim vertical As Boolean = (activeResizeEdges And (ResizeEdges.Top Or ResizeEdges.Bottom)) <> ResizeEdges.None
            If Not ((horizontal AndAlso deltaX <> 0) OrElse (vertical AndAlso deltaY <> 0)) Then Return

            ' Restore only when the user actually moves an edge.
            Dim panel As Panel = resizePanel
            Dim edges As ResizeEdges = activeResizeEdges
            resizeFromMaximized = False
            WindowState = FormWindowState.Normal
            Bounds = resizeStartBounds
            activeResizeEdges = edges
            resizePanel = panel
            panel.Capture = True
        End If

        Dim width As Integer = resizeStartBounds.Width
        Dim height As Integer = resizeStartBounds.Height
        Dim leftEdge As Boolean = (activeResizeEdges And ResizeEdges.Left) <> ResizeEdges.None
        Dim topEdge As Boolean = (activeResizeEdges And ResizeEdges.Top) <> ResizeEdges.None

        If leftEdge Then width -= deltaX
        If (activeResizeEdges And ResizeEdges.Right) <> ResizeEdges.None Then width += deltaX
        If topEdge Then height -= deltaY
        If (activeResizeEdges And ResizeEdges.Bottom) <> ResizeEdges.None Then height += deltaY

        Dim minWidth As Integer = Math.Max(BorderRadius, Math.Max(1, MinimumSize.Width))
        Dim minHeight As Integer = Math.Max(BorderRadius, Math.Max(1, MinimumSize.Height))
        width = Math.Max(minWidth, width)
        height = Math.Max(minHeight, height)
        If MaximumSize.Width > 0 Then width = Math.Min(width, MaximumSize.Width)
        If MaximumSize.Height > 0 Then height = Math.Min(height, MaximumSize.Height)

        If leftEdge Then width = Math.Min(width, resizeStartBounds.Right - resizeArea.Left)
        If (activeResizeEdges And ResizeEdges.Right) <> ResizeEdges.None Then width = Math.Min(width, resizeArea.Right - resizeStartBounds.Left)
        If topEdge Then height = Math.Min(height, resizeStartBounds.Bottom - resizeArea.Top)
        If (activeResizeEdges And ResizeEdges.Bottom) <> ResizeEdges.None Then height = Math.Min(height, resizeArea.Bottom - resizeStartBounds.Top)

        Dim x As Integer = If(leftEdge, resizeStartBounds.Right - width, resizeStartBounds.Left)
        Dim y As Integer = If(topEdge, resizeStartBounds.Bottom - height, resizeStartBounds.Top)
        Bounds = New Rectangle(x, y, width, height)
    End Sub

    Private Sub Anchor_MouseUp(sender As Object, e As MouseEventArgs) Handles PanelAnchorLeft.MouseUp, PanelAnchorRight.MouseUp, PanelAnchorTop.MouseUp, PanelAnchorBottom.MouseUp, PanelAnchorTopLeft.MouseUp, PanelAnchorTopRight.MouseUp, PanelAnchorBottomLeft.MouseUp, PanelAnchorBottomRight.MouseUp
        If e.Button <> MouseButtons.Left OrElse sender IsNot resizePanel Then Return

        Dim panel As Panel = resizePanel
        activeResizeEdges = ResizeEdges.None
        resizeFromMaximized = False
        resizePanel = Nothing
        panel.Capture = False
    End Sub

    Private Sub Anchor_MouseCaptureChanged(sender As Object, e As EventArgs) Handles PanelAnchorLeft.MouseCaptureChanged, PanelAnchorRight.MouseCaptureChanged, PanelAnchorTop.MouseCaptureChanged, PanelAnchorBottom.MouseCaptureChanged, PanelAnchorTopLeft.MouseCaptureChanged, PanelAnchorTopRight.MouseCaptureChanged, PanelAnchorBottomLeft.MouseCaptureChanged, PanelAnchorBottomRight.MouseCaptureChanged
        If sender Is resizePanel AndAlso Not resizePanel.Capture Then
            activeResizeEdges = ResizeEdges.None
            resizeFromMaximized = False
            resizePanel = Nothing
        End If
    End Sub

#End Region

#Region "Buttons"

    ' Close Button
    Private Sub PictureBoxClose_MouseEnter(sender As Object, e As EventArgs) Handles PictureBoxClose.MouseEnter ' Change close button to highlighted

        PictureBoxClose.BackgroundImage = My.Resources.circle

    End Sub

    Private Sub PictureBoxClose_MouseLeave(sender As Object, e As EventArgs) Handles PictureBoxClose.MouseLeave ' Change close button to away

        PictureBoxClose.BackgroundImage = My.Resources.circle_grey

    End Sub

    Private Sub PictureBoxClose_Click(sender As Object, e As EventArgs) Handles PictureBoxClose.Click

        If HideOnClose = True Then
            Hide()
        Else
            Close()
        End If

    End Sub

    ' Maximize
    Private WithEvents inflationTimer As New System.Windows.Forms.Timer With {.Interval = 16}
    Private ReadOnly inflationClock As New System.Diagnostics.Stopwatch()
    Private inflationStart As Rectangle
    Private inflationTarget As Rectangle
    Private inflationHeld As Boolean

    Private Sub PictureBoxMax_MouseDown(sender As Object, e As MouseEventArgs) Handles PictureBoxMax.MouseDown
        If e.Button <> MouseButtons.Left OrElse WindowState = FormWindowState.Minimized Then Return
        inflationHeld = False
        inflationStart = Bounds
        Dim area As Rectangle = Screen.FromRectangle(Bounds).WorkingArea
        Dim width As Integer = area.Width
        Dim height As Integer = area.Height
        If MaximumSize.Width > 0 Then width = Math.Min(width, MaximumSize.Width)
        If MaximumSize.Height > 0 Then height = Math.Min(height, MaximumSize.Height)
        inflationTarget = New Rectangle(area.Left + (area.Width - width) \ 2, area.Top + (area.Height - height) \ 2, width, height)
        PictureBoxMax.Capture = True
        inflationClock.Restart()
        inflationTimer.Start()
    End Sub

    Private Sub InflationTimer_Tick(sender As Object, e As EventArgs) Handles inflationTimer.Tick
        Const holdDelay As Double = 400
        Const inflationDuration As Double = 2000
        Dim elapsed As Double = inflationClock.Elapsed.TotalMilliseconds - holdDelay
        If elapsed < 0 Then Return
        inflationHeld = True
        If WindowState <> FormWindowState.Normal Then Return

        Dim progress As Double = Math.Min(1.0, elapsed / inflationDuration)
        Dim nextBounds As New Rectangle(
            CInt(inflationStart.X + (inflationTarget.X - inflationStart.X) * progress),
            CInt(inflationStart.Y + (inflationTarget.Y - inflationStart.Y) * progress),
            CInt(inflationStart.Width + (inflationTarget.Width - inflationStart.Width) * progress),
            CInt(inflationStart.Height + (inflationTarget.Height - inflationStart.Height) * progress))
        If Bounds <> nextBounds Then Bounds = nextBounds
        If progress >= 1 Then
            inflationTimer.Stop()
            ' Preserve the original bounds for the normal restore action.
            applyingTransform = True
            Try
                Bounds = inflationStart
                WindowState = FormWindowState.Maximized
                normalTransform = inflationStart
                transformChanged = True
            Finally
                applyingTransform = False
            End Try
        End If
    End Sub

    Private Sub StopInflation() Handles Me.Deactivate, Me.FormClosed, Me.Disposed
        inflationTimer.Stop()
        inflationClock.Stop()
    End Sub

    Private Sub PictureBoxMax_MouseCaptureChanged(sender As Object, e As EventArgs) Handles PictureBoxMax.MouseCaptureChanged
        If Not PictureBoxMax.Capture Then StopInflation()
    End Sub

    Private Sub PictureBoxMax_MouseUp(sender As Object, e As MouseEventArgs) Handles PictureBoxMax.MouseUp
        If e.Button <> MouseButtons.Left Then Return
        inflationTimer.Stop()
        inflationClock.Stop()
    End Sub

    Private Sub PictureBoxMax_MouseEnter(sender As Object, e As EventArgs) Handles PictureBoxMax.MouseEnter

        If WindowState = FormWindowState.Maximized Then
            PictureBoxMax.BackgroundImage = My.Resources.square
        Else
            PictureBoxMax.BackgroundImage = My.Resources.square
        End If

    End Sub

    Private Sub PictureBoxMax_MouseLeave(sender As Object, e As EventArgs) Handles PictureBoxMax.MouseLeave

        If WindowState = FormWindowState.Maximized Then
            PictureBoxMax.BackgroundImage = My.Resources.square_grey
        Else
            PictureBoxMax.BackgroundImage = My.Resources.square_grey
        End If

    End Sub

    Private Sub PictureBoxMax_Click(sender As Object, e As EventArgs) Handles PictureBoxMax.Click

        If inflationHeld Then Return
        ToggleMaximized(Me)

    End Sub

    ' Minimize
    Private Sub PictureBoxMinimize_MouseEnter(sender As Object, e As EventArgs) Handles PictureBoxMinimize.MouseEnter

        PictureBoxMinimize.BackgroundImage = My.Resources.triangle

    End Sub

    Private Sub PictureBoxMinimize_MouseLeave(sender As Object, e As EventArgs) Handles PictureBoxMinimize.MouseLeave

        PictureBoxMinimize.BackgroundImage = My.Resources.triangle_grey

    End Sub

    Private Sub PictureBoxMinimize_Click(sender As Object, e As EventArgs) Handles PictureBoxMinimize.Click

        WindowState = FormWindowState.Minimized

    End Sub

#End Region

End Class

Public Enum FormTitleStyle
    None
    Notch
    Chonk
End Enum
