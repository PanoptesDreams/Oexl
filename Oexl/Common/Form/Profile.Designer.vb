<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Profile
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
        Me.ContentHost = New System.Windows.Forms.Panel()
        components = New System.ComponentModel.Container
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(812, 502)
        Me.ContentHost.Name = "ContentHost"
        Me.ContentHost.Size = New System.Drawing.Size(800, 450)
        Me.Text = "Profile"
        Me.PanelBody.Padding = New System.Windows.Forms.Padding(0, 40, 0, 0)
        Me.PanelBody.Controls.Add(Me.ContentHost)
        Me.ContentHost.Dock = System.Windows.Forms.DockStyle.Fill
    End Sub
    Friend WithEvents ContentHost As System.Windows.Forms.Panel
End Class
