<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class NoteTaker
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(NoteTaker))
        Me.TextBoxNoteBody = New System.Windows.Forms.RichTextBox()
        Me.ButtonSaveNote = New Oexl.RoundedButton()
        Me.PicStatus = New System.Windows.Forms.PictureBox()
        CType(Me.PicStatus, System.ComponentModel.ISupportInitialize).BeginInit()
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
        'TextBoxNoteBody
        '
        Me.TextBoxNoteBody.Location = New System.Drawing.Point(17, 17)
        Me.TextBoxNoteBody.Name = "TextBoxNoteBody"
        Me.TextBoxNoteBody.Size = New System.Drawing.Size(825, 447)
        Me.TextBoxNoteBody.TabIndex = 4
        Me.TextBoxNoteBody.Text = ""
        '
        'ButtonSaveNote
        '
        Me.ButtonSaveNote.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.ButtonSaveNote.BackColor = System.Drawing.Color.FromArgb(CType(CType(215, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.ButtonSaveNote.Cursor = System.Windows.Forms.Cursors.Hand
        Me.ButtonSaveNote.Location = New System.Drawing.Point(18, 484)
        Me.ButtonSaveNote.Name = "ButtonSaveNote"
        Me.ButtonSaveNote.Size = New System.Drawing.Size(118, 63)
        Me.ButtonSaveNote.TabIndex = 7
        Me.ButtonSaveNote.Text = "Save Note"
        Me.ButtonSaveNote.UseVisualStyleBackColor = False
        '
        'PicStatus
        '
        Me.PicStatus.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.PicStatus.Location = New System.Drawing.Point(142, 484)
        Me.PicStatus.Name = "PicStatus"
        Me.PicStatus.Size = New System.Drawing.Size(66, 63)
        Me.PicStatus.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PicStatus.TabIndex = 8
        Me.PicStatus.TabStop = False
        '
        'NoteTaker
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(10.0!, 22.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(889, 557)
        Dim contentHost As New System.Windows.Forms.Panel()
        contentHost.Name = "ContentHost"
        contentHost.Size = Me.ClientSize
        contentHost.Controls.Add(Me.PicStatus)
        contentHost.Controls.Add(Me.ButtonSaveNote)
        contentHost.Controls.Add(Me.TextBoxNoteBody)
        Me.ForeColor = System.Drawing.Color.Indigo
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.Name = "NoteTaker"
        Me.Padding = New System.Windows.Forms.Padding(14)
        Me.Text = "NoteTaker"
        contentHost.Controls.SetChildIndex(Me.TextBoxNoteBody, 0)
        contentHost.Controls.SetChildIndex(Me.ButtonSaveNote, 0)
        contentHost.Controls.SetChildIndex(Me.PicStatus, 0)
        CType(Me.PicStatus, System.ComponentModel.ISupportInitialize).EndInit()
        Dim border As Integer = Math.Max(1, CInt(My.Settings.FormBorderThickness))
        Me.ClientSize = New System.Drawing.Size(Me.ClientSize.Width + 2 * border, Me.ClientSize.Height + 40 + 2 * border)
        Me.ApplyBorderThickness()
        Me.PanelBody.Padding = New System.Windows.Forms.Padding(0, 40, 0, 0)
        Me.PanelBody.Controls.Add(contentHost)
        contentHost.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents TextBoxNoteBody As RichTextBox
    Friend WithEvents ButtonSaveNote As RoundedButton
    Friend WithEvents PicStatus As PictureBox
End Class
