<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class SystemStats
    Inherits FormNoptix

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.ContentPanel = New System.Windows.Forms.Panel()
        Me.SubtitleIsland = New Oexl.HartPanel()
        Me.SubtitleLabel = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'ContentPanel
        '
        Me.ContentPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ContentPanel.Name = "ContentPanel"
        Me.ContentPanel.TabIndex = 0
        '
        '
        'SystemStats
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(760, 620)
        Me.MinimumSize = New System.Drawing.Size(500, 380)
        Me.Name = "SystemStats"
        Me.Text = "System Stats"
        Me.ContentPanel.Padding = New System.Windows.Forms.Padding(8, 66, 8, 8)
        Me.PanelBody.Controls.Add(Me.ContentPanel)
        Me.SubtitleIsland.Name = "SubtitleIsland"
        Me.SubtitleIsland.Padding = New System.Windows.Forms.Padding(12, 4, 12, 4)
        Me.SubtitleLabel.AutoSize = False
        Me.SubtitleLabel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SubtitleLabel.Text = "Hardware and operating system overview"
        Me.SubtitleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.SubtitleIsland.Controls.Add(Me.SubtitleLabel)
        Me.PanelBody.Controls.Add(Me.SubtitleIsland)
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents ContentPanel As System.Windows.Forms.Panel
    Friend WithEvents SubtitleIsland As Oexl.HartPanel
    Friend WithEvents SubtitleLabel As System.Windows.Forms.Label
End Class