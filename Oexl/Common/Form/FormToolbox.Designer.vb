<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormToolbox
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormToolbox))
        CType(Me.PictureBoxClose, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBoxMax, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBoxMinimize, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelBody.SuspendLayout()
        Me.SuspendLayout()
        '
        'PictureBoxClose
        '
        Me.PictureBoxClose.Location = New System.Drawing.Point(780, 9)
        '
        'PictureBoxMax
        '
        Me.PictureBoxMax.Location = New System.Drawing.Point(747, 9)
        '
        'PictureBoxMinimize
        '
        Me.PictureBoxMinimize.Location = New System.Drawing.Point(714, 9)
        '
        'LabelFormTitle
        '
        Me.LabelFormTitle.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LabelFormTitle.Location = New System.Drawing.Point(363, 9)
        Me.LabelFormTitle.Size = New System.Drawing.Size(101, 21)
        Me.LabelFormTitle.Text = "RoudedForm"
        '
        'Panel2
        '
        Me.Panel2.Location = New System.Drawing.Point(829, 19)
        Me.Panel2.Size = New System.Drawing.Size(19, 452)
        '
        'PanelAnchorLeft
        '
        Me.PanelAnchorLeft.Size = New System.Drawing.Size(19, 452)
        '
        'PanelAnchorBottom
        '
        Me.PanelAnchorBottom.Location = New System.Drawing.Point(19, 471)
        Me.PanelAnchorBottom.Size = New System.Drawing.Size(810, 19)
        '
        'PanelAnchorTopRight
        '
        Me.PanelAnchorTopRight.Location = New System.Drawing.Point(829, 0)
        '
        'PanelAnchorBottomRight
        '
        Me.PanelAnchorBottomRight.Location = New System.Drawing.Point(829, 471)
        '
        'PanelAnchorBottomLeft
        '
        Me.PanelAnchorBottomLeft.Location = New System.Drawing.Point(0, 471)
        '
        'PanelBody
        '
        Me.PanelBody.Location = New System.Drawing.Point(19, 19)
        Me.PanelBody.Size = New System.Drawing.Size(810, 452)
        '
        'Panel1
        '
        Me.Panel1.Size = New System.Drawing.Size(810, 19)
        '
        'FormToolbox
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 21.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(848, 490)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FormToolbox"
        Me.Text = "Form1"
        CType(Me.PictureBoxClose, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBoxMax, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBoxMinimize, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelBody.ResumeLayout(False)
        Me.PanelBody.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
End Class
