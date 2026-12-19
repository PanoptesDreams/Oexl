<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class WingetInstaller
    Inherits FormNoptix

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(WingetInstaller))
        Me.ComboBoxApps = New System.Windows.Forms.ComboBox()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.ButtonExecute = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'PictureBoxClose
        '
        '
        'PictureBoxMax
        '
        '
        'PictureBoxMinimize
        '
        '
        'ComboBoxApps
        '
        Me.ComboBoxApps.FormattingEnabled = True
        Me.ComboBoxApps.Location = New System.Drawing.Point(6, 6)
        Me.ComboBoxApps.Name = "ComboBoxApps"
        Me.ComboBoxApps.Size = New System.Drawing.Size(289, 28)
        Me.ComboBoxApps.TabIndex = 3
        '
        'TextBox1
        '
        Me.TextBox1.Location = New System.Drawing.Point(6, 40)
        Me.TextBox1.Multiline = True
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(289, 258)
        Me.TextBox1.TabIndex = 4
        '
        'ButtonExecute
        '
        Me.ButtonExecute.Location = New System.Drawing.Point(311, 218)
        Me.ButtonExecute.Name = "ButtonExecute"
        Me.ButtonExecute.Size = New System.Drawing.Size(83, 80)
        Me.ButtonExecute.TabIndex = 5
        Me.ButtonExecute.Text = "Oddish"
        Me.ButtonExecute.UseVisualStyleBackColor = True
        '
        'WingetInstaller
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(398, 302)
        Dim contentHost As New System.Windows.Forms.Panel()
        contentHost.Name = "ContentHost"
        contentHost.Size = Me.ClientSize
        contentHost.Controls.Add(Me.ButtonExecute)
        contentHost.Controls.Add(Me.TextBox1)
        contentHost.Controls.Add(Me.ComboBoxApps)
        Me.ForeColor = System.Drawing.Color.DarkOrchid
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "WingetInstaller"
        Me.Text = "WingetInstaller"
        contentHost.Controls.SetChildIndex(Me.ComboBoxApps, 0)
        contentHost.Controls.SetChildIndex(Me.TextBox1, 0)
        contentHost.Controls.SetChildIndex(Me.ButtonExecute, 0)
        Dim border As Integer = Math.Max(1, CInt(My.Settings.FormBorderThickness))
        Me.ClientSize = New System.Drawing.Size(Me.ClientSize.Width + 2 * border, Me.ClientSize.Height + 40 + 2 * border)
        Me.ApplyBorderThickness()
        Me.PanelBody.Padding = New System.Windows.Forms.Padding(0, 40, 0, 0)
        Me.PanelBody.Controls.Add(contentHost)
        contentHost.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents ComboBoxApps As ComboBox
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents ButtonExecute As Button
End Class
