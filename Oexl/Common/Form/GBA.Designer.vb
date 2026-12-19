<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class GBA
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(GBA))
        Me.ContentHost = New System.Windows.Forms.Panel()
        Me.ButtonTemplate = New Oexl.RoundedButton()
        CType(Me.PictureBoxClose, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBoxMax, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBoxMinimize, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelBody.SuspendLayout()
        Me.PanelAnchorTop.SuspendLayout()
        Me.ContentHost.SuspendLayout()
        Me.SuspendLayout()
        '
        'PanelBody
        '
        Me.PanelBody.Controls.Add(Me.ContentHost)
        Me.PanelBody.Padding = New System.Windows.Forms.Padding(0, 40, 0, 0)
        Me.PanelBody.Controls.SetChildIndex(Me.ContentHost, 0)
        Me.PanelBody.Controls.SetChildIndex(Me.PictureBoxMax, 0)
        Me.PanelBody.Controls.SetChildIndex(Me.PictureBoxMinimize, 0)
        Me.PanelBody.Controls.SetChildIndex(Me.PictureBoxClose, 0)
        '
        'ContentHost
        '
        Me.ContentHost.Controls.Add(Me.ButtonTemplate)
        Me.ContentHost.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ContentHost.Location = New System.Drawing.Point(0, 40)
        Me.ContentHost.Name = "ContentHost"
        Me.ContentHost.Size = New System.Drawing.Size(1223, 972)
        Me.ContentHost.TabIndex = 3
        '
        'ButtonTemplate
        '
        Me.ButtonTemplate.BackColor = System.Drawing.Color.FromArgb(CType(CType(215, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.ButtonTemplate.Cursor = System.Windows.Forms.Cursors.Hand
        Me.ButtonTemplate.Location = New System.Drawing.Point(4, 10)
        Me.ButtonTemplate.Name = "ButtonTemplate"
        Me.ButtonTemplate.Size = New System.Drawing.Size(106, 60)
        Me.ButtonTemplate.TabIndex = 10
        Me.ButtonTemplate.Text = "Fire Red"
        Me.ButtonTemplate.UseVisualStyleBackColor = False
        '
        'GBA
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(462, 288)
        Me.ForeColor = System.Drawing.Color.Indigo
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "GBA"
        Me.Text = "GBA"
        Me.TitleStyle = Oexl.FormTitleStyle.Notch
        CType(Me.PictureBoxClose, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBoxMax, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBoxMinimize, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelBody.ResumeLayout(False)
        Me.PanelAnchorTop.ResumeLayout(False)
        Me.PanelAnchorTop.PerformLayout()
        Me.ContentHost.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents ButtonTemplate As RoundedButton
    Friend WithEvents ContentHost As System.Windows.Forms.Panel
End Class
