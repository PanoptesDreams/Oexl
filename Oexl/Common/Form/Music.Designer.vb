<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Music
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Music))
        Me.MediaPlayer1 = New AxWMPLib.AxWindowsMediaPlayer()
        Me.ListBoxMusic = New Oexl.HartListBox()
        Me.Button1 = New Oexl.RoundedButton()
        Me.ButtonRefresh = New Oexl.RoundedButton()
        Me.RoundedButton1 = New Oexl.RoundedButton()
        CType(Me.MediaPlayer1, System.ComponentModel.ISupportInitialize).BeginInit()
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
        'MediaPlayer1
        '
        Me.MediaPlayer1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.MediaPlayer1.Enabled = True
        Me.MediaPlayer1.Location = New System.Drawing.Point(23, 23)
        Me.MediaPlayer1.Name = "MediaPlayer1"
        Me.MediaPlayer1.OcxState = CType(resources.GetObject("MediaPlayer1.OcxState"), System.Windows.Forms.AxHost.State)
        Me.MediaPlayer1.Size = New System.Drawing.Size(417, 136)
        Me.MediaPlayer1.TabIndex = 3
        '
        'ListBoxMusic
        '
        Me.ListBoxMusic.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ListBoxMusic.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.ListBoxMusic.FormattingEnabled = True
        Me.ListBoxMusic.Location = New System.Drawing.Point(23, 182)
        Me.ListBoxMusic.Name = "ListBoxMusic"
        Me.ListBoxMusic.Size = New System.Drawing.Size(417, 251)
        Me.ListBoxMusic.TabIndex = 4
        '
        'Button1
        '
        Me.Button1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Button1.Location = New System.Drawing.Point(29, 459)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(97, 54)
        Me.Button1.TabIndex = 5
        Me.Button1.Text = "Boop"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'ButtonRefresh
        '
        Me.ButtonRefresh.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.ButtonRefresh.Location = New System.Drawing.Point(132, 459)
        Me.ButtonRefresh.Name = "ButtonRefresh"
        Me.ButtonRefresh.Size = New System.Drawing.Size(97, 54)
        Me.ButtonRefresh.TabIndex = 6
        Me.ButtonRefresh.Text = "Refresh"
        Me.ButtonRefresh.UseVisualStyleBackColor = True
        '
        'RoundedButton1
        '
        Me.RoundedButton1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.RoundedButton1.Location = New System.Drawing.Point(343, 459)
        Me.RoundedButton1.Name = "RoundedButton1"
        Me.RoundedButton1.Size = New System.Drawing.Size(97, 54)
        Me.RoundedButton1.TabIndex = 7
        Me.RoundedButton1.Text = "play"
        Me.RoundedButton1.UseVisualStyleBackColor = True
        '
        'Music
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(490, 593)
        Me.ContentHost.Name = "ContentHost"
        Me.ContentHost.Size = New System.Drawing.Size(478, 541)
        Me.ContentHost.Controls.Add(Me.RoundedButton1)
        Me.ContentHost.Controls.Add(Me.ButtonRefresh)
        Me.ContentHost.Controls.Add(Me.Button1)
        Me.ContentHost.Controls.Add(Me.ListBoxMusic)
        Me.ContentHost.Controls.Add(Me.MediaPlayer1)
        Me.ForeColor = System.Drawing.Color.Indigo
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(6, 8, 6, 8)
        Me.Name = "Music"
        Me.Text = "Music"
        Me.ContentHost.Controls.SetChildIndex(Me.MediaPlayer1, 0)
        Me.ContentHost.Controls.SetChildIndex(Me.ListBoxMusic, 0)
        Me.ContentHost.Controls.SetChildIndex(Me.Button1, 0)
        Me.ContentHost.Controls.SetChildIndex(Me.ButtonRefresh, 0)
        Me.ContentHost.Controls.SetChildIndex(Me.RoundedButton1, 0)
        CType(Me.MediaPlayer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelBody.Padding = New System.Windows.Forms.Padding(0, 40, 0, 0)
        Me.PanelBody.Controls.Add(Me.ContentHost)
        Me.ContentHost.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents MediaPlayer1 As AxWMPLib.AxWindowsMediaPlayer
    Friend WithEvents ListBoxMusic As HartListBox
    Friend WithEvents Button1 As RoundedButton
    Friend WithEvents ButtonRefresh As RoundedButton
    Friend WithEvents RoundedButton1 As RoundedButton
    Friend WithEvents ContentHost As System.Windows.Forms.Panel
End Class
