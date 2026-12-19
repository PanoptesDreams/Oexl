Imports System.ComponentModel
Imports System.Configuration
Imports System.Globalization
Imports System.Linq

Public Class Settings
    Private Class SettingEditor
        Public Definition As SettingsProperty
        Public Input As Control
        Public Original As Object
        Public DisplayText As String
    End Class

    Private ReadOnly editors As New List(Of SettingEditor)
    Private ReadOnly rows As New TableLayoutPanel()
    Private ReadOnly status As New Label()
    Private loading As Boolean
    Private dirty As Boolean

    Private Sub Settings_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' The designer supplies the form shell. The settings list comes from My.Settings.
        Panel1.Parent.Visible = False
        PanelBody.Padding = New Padding(0, 40, 0, 0)

        Dim layout As New TableLayoutPanel With {
            .Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 3,
            .Padding = New Padding(16), .BackColor = SystemColors.Control
        }
        layout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        layout.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        layout.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        layout.RowStyles.Add(New RowStyle(SizeType.AutoSize))

        Dim toolbar As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .AutoSize = True, .WrapContents = True}
        AddAction(toolbar, "Save changes", AddressOf SaveChanges)
        AddAction(toolbar, "Reload", AddressOf ReloadSettings)
        AddAction(toolbar, "Change avatar", AddressOf ChangeAvatar)
        AddAction(toolbar, "Updater", Sub() Summon(Updater))
        AddAction(toolbar, "Restart", AddressOf RestartApplication)
        layout.Controls.Add(toolbar, 0, 0)

        Dim scroller As New Panel With {.Dock = DockStyle.Fill, .AutoScroll = True, .BackColor = SystemColors.Window}
        rows.ColumnCount = 3
        rows.AutoSize = True
        rows.AutoSizeMode = AutoSizeMode.GrowAndShrink
        rows.Dock = DockStyle.Top
        rows.Padding = New Padding(8)
        rows.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 255))
        rows.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 100))
        rows.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        scroller.Controls.Add(rows)
        layout.Controls.Add(scroller, 0, 1)

        status.AutoSize = True
        status.ForeColor = SystemColors.ControlText
        status.Padding = New Padding(0, 6, 0, 0)
        layout.Controls.Add(status, 0, 2)
        PanelBody.Controls.Add(layout)
        layout.BringToFront()
        BuildEditors()
    End Sub

    Private Sub AddAction(host As FlowLayoutPanel, caption As String, action As Action)
        Dim button As New Button With {.Text = caption, .AutoSize = True, .Padding = New Padding(8, 3, 8, 3)}
        AddHandler button.Click, Sub(sender As Object, e As EventArgs) action()
        host.Controls.Add(button)
    End Sub

    Private Sub BuildEditors()
        loading = True
        rows.SuspendLayout()
        Try
            For Each control As Control In rows.Controls.Cast(Of Control)().ToArray()
                control.Dispose()
            Next
            rows.Controls.Clear()
            rows.RowStyles.Clear()
            rows.RowCount = 0
            editors.Clear()
            AddHeading("Setting", "Type", "Value")

            For Each definition As SettingsProperty In My.Settings.Properties.Cast(Of SettingsProperty)().OrderBy(Function(p) p.Name)
                Dim entry As New SettingEditor With {.Definition = definition, .Original = My.Settings(definition.Name)}
                Dim input As Control
                Dim editable As Boolean = definition.Attributes(GetType(UserScopedSettingAttribute)) IsNot Nothing
                If definition.PropertyType Is GetType(Boolean) Then
                    Dim check As New CheckBox With {.Checked = CBool(entry.Original), .Enabled = editable, .AutoSize = True}
                    AddHandler check.CheckedChanged, AddressOf EditorChanged
                    input = check
                ElseIf definition.PropertyType Is GetType(Color) Then
                    Dim color As Color = CType(entry.Original, Color)
                    Dim button As New Button With {.Text = ColorText(color), .Tag = color, .AutoSize = True, .Enabled = editable}
                    AddHandler button.Click, AddressOf PickColor
                    input = button
                Else
                    Dim converter As TypeConverter = TypeDescriptor.GetConverter(definition.PropertyType)
                    Dim text As String = If(entry.Original Is Nothing, String.Empty, converter.ConvertToInvariantString(entry.Original))
                    Dim box As New TextBox With {.Text = text, .ReadOnly = Not editable, .Dock = DockStyle.Fill}
                    If definition.Name = "WindowTransforms" Then
                        box.Multiline = True
                        box.ScrollBars = ScrollBars.Vertical
                        box.Height = 72
                    End If
                    AddHandler box.TextChanged, AddressOf EditorChanged
                    input = box
                End If

                entry.Input = input
                entry.DisplayText = input.Text
                editors.Add(entry)
                Dim index As Integer = rows.RowCount
                rows.RowCount += 1
                rows.RowStyles.Add(New RowStyle(SizeType.AutoSize))
                rows.Controls.Add(MakeLabel(definition.Name), 0, index)
                rows.Controls.Add(MakeLabel(definition.PropertyType.Name), 1, index)
                input.Margin = New Padding(4)
                rows.Controls.Add(input, 2, index)
            Next
            dirty = False
            status.Text = editors.Count.ToString() & " settings"
        Finally
            rows.ResumeLayout()
            loading = False
        End Try
    End Sub

    Private Function MakeLabel(text As String) As Label
        Return New Label With {.Text = text, .AutoSize = True, .Margin = New Padding(4, 7, 4, 4), .ForeColor = SystemColors.WindowText}
    End Function

    Private Sub AddHeading(first As String, second As String, third As String)
        Dim index As Integer = rows.RowCount
        rows.RowCount += 1
        rows.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        Dim captions() As String = {first, second, third}
        For column As Integer = 0 To captions.Length - 1
            Dim label As Label = MakeLabel(captions(column))
            label.Font = New Font(label.Font, FontStyle.Bold)
            rows.Controls.Add(label, column, index)
        Next
    End Sub

    Private Function ColorText(color As Color) As String
        Return TypeDescriptor.GetConverter(GetType(Color)).ConvertToInvariantString(color)
    End Function

    Private Sub PickColor(sender As Object, e As EventArgs)
        Dim button As Button = DirectCast(sender, Button)
        Using dialog As New ColorDialog With {.Color = CType(button.Tag, Color), .FullOpen = True}
            If dialog.ShowDialog(Me) = DialogResult.OK Then
                button.Tag = dialog.Color
                button.Text = ColorText(dialog.Color)
                EditorChanged(sender, EventArgs.Empty)
            End If
        End Using
    End Sub

    Private Sub EditorChanged(sender As Object, e As EventArgs)
        If loading Then Return
        dirty = True
        status.Text = "Unsaved changes"
    End Sub

    Private Function ReadEditor(entry As SettingEditor) As Object
        If TypeOf entry.Input Is CheckBox Then Return DirectCast(entry.Input, CheckBox).Checked
        If TypeOf entry.Input Is Button Then Return DirectCast(entry.Input, Button).Tag
        Dim text As String = entry.Input.Text
        If entry.Definition.PropertyType Is GetType(String) Then Return text
        Return TypeDescriptor.GetConverter(entry.Definition.PropertyType).ConvertFromInvariantString(text)
    End Function

    Private Sub SaveChanges()
        Dim changes As New Dictionary(Of String, Object)
        Dim previous As New Dictionary(Of String, Object)
        For Each entry As SettingEditor In editors
            If entry.Definition.Attributes(GetType(UserScopedSettingAttribute)) Is Nothing Then Continue For
            If TypeOf entry.Input Is TextBox AndAlso entry.Input.Text = entry.DisplayText Then Continue For
            Try
                Dim value As Object = ReadEditor(entry)
                If Not Object.Equals(value, entry.Original) Then changes.Add(entry.Definition.Name, value)
            Catch ex As Exception
                MessageBox.Show(Me, entry.Definition.Name & ": " & ex.Message, "Invalid setting", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                entry.Input.Focus()
                Return
            End Try
        Next

        If changes.Count = 0 Then
            dirty = False
            status.Text = "No changes to save"
            Return
        End If

        Try
            For Each change In changes
                previous.Add(change.Key, My.Settings(change.Key))
                My.Settings(change.Key) = change.Value
            Next
            My.Settings.Save()
        Catch ex As Exception
            For Each oldValue In previous
                My.Settings(oldValue.Key) = oldValue.Value
            Next
            MessageBox.Show(Me, ex.Message, "Could not save settings", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End Try

        If changes.ContainsKey("FormBorderThickness") Then
            For Each window As Form In Application.OpenForms
                Dim noptix As FormNoptix = TryCast(window, FormNoptix)
                If noptix IsNot Nothing Then noptix.ApplyBorderThickness()
                window.Invalidate()
            Next
        End If
        BuildEditors()
        status.Text = "Settings saved"
    End Sub

    Private Sub ReloadSettings()
        If dirty AndAlso MessageBox.Show(Me, "Discard unsaved changes?", "Reload settings", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
        Try
            My.Settings.Reload()
            BuildEditors()
            status.Text = "Settings reloaded"
        Catch ex As Exception
            MessageBox.Show(Me, ex.Message, "Could not reload settings", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub RestartApplication()
        If dirty AndAlso MessageBox.Show(Me, "Restart without saving changes?", "Restart", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
        Application.Restart()
    End Sub

    Private Sub ChangeAvatar()
        Using dialog As New OpenFileDialog With {.Filter = "Image files|*.png;*.jpg;*.jpeg;*.bmp;*.gif|All files|*.*"}
            If dialog.ShowDialog(Me) <> DialogResult.OK Then Return
            Try
                Dim folder As String = Path.Combine(My.Settings.OperatorRoot & "\" & My.Settings.OperatorName, "Operator")
                Directory.CreateDirectory(folder)
                Dim destination As String = Path.Combine(folder, "avatar.png")
                Using source As Image = Image.FromFile(dialog.FileName)
                    Using bitmap As New Bitmap(source)
                        If File.Exists(destination) Then
                            File.Copy(destination, Path.Combine(folder, "avatar-" & Guid.NewGuid().ToString("N") & ".png"))
                        End If
                        bitmap.Save(destination, System.Drawing.Imaging.ImageFormat.Png)
                    End Using
                End Using
                Launcher.LoadOperatorAvatar()
                status.Text = "Avatar updated"
            Catch ex As Exception
                MessageBox.Show(Me, ex.Message, "Could not change avatar", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    Private Sub ConfirmClose(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If dirty AndAlso e.CloseReason = CloseReason.UserClosing Then
            If MessageBox.Show(Me, "Discard unsaved changes?", "Close settings", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then e.Cancel = True
        End If
    End Sub
End Class
