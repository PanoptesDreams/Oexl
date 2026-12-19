<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Recap
    Inherits FormNoptix

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Recap))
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
        'Recap
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(10.0!, 22.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Dim contentHost As New System.Windows.Forms.Panel()
        contentHost.Name = "ContentHost"
        contentHost.Size = Me.ClientSize
        Me.ForeColor = System.Drawing.Color.Indigo
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Recap"
        Me.Text = "Recap"
        Dim border As Integer = Math.Max(1, CInt(My.Settings.FormBorderThickness))
        Me.ClientSize = New System.Drawing.Size(Me.ClientSize.Width + 2 * border, Me.ClientSize.Height + 40 + 2 * border)
        Me.ApplyBorderThickness()
        Me.PanelBody.Padding = New System.Windows.Forms.Padding(0, 40, 0, 0)
        Me.PanelBody.Controls.Add(contentHost)
        contentHost.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ResumeLayout(False)

    End Sub
End Class
