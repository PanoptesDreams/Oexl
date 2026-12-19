<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Launcher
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Launcher))
        Me.LabelOperatorName = New System.Windows.Forms.Label()
        Me.LabelGreeting = New System.Windows.Forms.Label()
        Me.PictureBoxOperatorAvatar = New System.Windows.Forms.PictureBox()
        Me.PictureBoxToolbox = New System.Windows.Forms.PictureBox()
        Me.PictureBoxShutdown = New System.Windows.Forms.PictureBox()
        CType(Me.PictureBoxOperatorAvatar, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBoxToolbox, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBoxShutdown, System.ComponentModel.ISupportInitialize).BeginInit()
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
        'LabelOperatorName
        '
        Me.LabelOperatorName.AutoSize = True
        Me.LabelOperatorName.Location = New System.Drawing.Point(7, 39)
        Me.LabelOperatorName.Name = "LabelOperatorName"
        Me.LabelOperatorName.Size = New System.Drawing.Size(114, 20)
        Me.LabelOperatorName.TabIndex = 1
        Me.LabelOperatorName.Text = "OperatorName"
        '
        'LabelGreeting
        '
        Me.LabelGreeting.AutoSize = True
        Me.LabelGreeting.Location = New System.Drawing.Point(7, 19)
        Me.LabelGreeting.Name = "LabelGreeting"
        Me.LabelGreeting.Size = New System.Drawing.Size(71, 20)
        Me.LabelGreeting.TabIndex = 2
        Me.LabelGreeting.Text = "Greeting"
        '
        'PictureBoxOperatorAvatar
        '
        Me.PictureBoxOperatorAvatar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.PictureBoxOperatorAvatar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PictureBoxOperatorAvatar.Location = New System.Drawing.Point(363, 13)
        Me.PictureBoxOperatorAvatar.Name = "PictureBoxOperatorAvatar"
        Me.PictureBoxOperatorAvatar.Size = New System.Drawing.Size(51, 50)
        Me.PictureBoxOperatorAvatar.TabIndex = 3
        Me.PictureBoxOperatorAvatar.TabStop = False
        '
        'PictureBoxToolbox
        '
        Me.PictureBoxToolbox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.PictureBoxToolbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PictureBoxToolbox.Location = New System.Drawing.Point(249, 13)
        Me.PictureBoxToolbox.Name = "PictureBoxToolbox"
        Me.PictureBoxToolbox.Padding = New System.Windows.Forms.Padding(3)
        Me.PictureBoxToolbox.Size = New System.Drawing.Size(51, 50)
        Me.PictureBoxToolbox.TabIndex = 4
        Me.PictureBoxToolbox.TabStop = False
        '
        'PictureBoxShutdown
        '
        Me.PictureBoxShutdown.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.PictureBoxShutdown.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PictureBoxShutdown.Location = New System.Drawing.Point(306, 13)
        Me.PictureBoxShutdown.Name = "PictureBoxShutdown"
        Me.PictureBoxShutdown.Padding = New System.Windows.Forms.Padding(3)
        Me.PictureBoxShutdown.Size = New System.Drawing.Size(51, 50)
        Me.PictureBoxShutdown.TabIndex = 5
        Me.PictureBoxShutdown.TabStop = False
        '
        'Launcher
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(824, 83)
        Dim contentHost As New System.Windows.Forms.Panel()
        contentHost.Name = "ContentHost"
        contentHost.Size = Me.ClientSize
        contentHost.Controls.Add(Me.PictureBoxShutdown)
        contentHost.Controls.Add(Me.PictureBoxToolbox)
        contentHost.Controls.Add(Me.PictureBoxOperatorAvatar)
        contentHost.Controls.Add(Me.LabelGreeting)
        contentHost.Controls.Add(Me.LabelOperatorName)
        Me.ForeColor = System.Drawing.Color.Purple
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(6, 8, 6, 8)
        Me.Name = "Launcher"
        Me.Padding = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Text = "Launcher"
        contentHost.Controls.SetChildIndex(Me.LabelOperatorName, 0)
        contentHost.Controls.SetChildIndex(Me.LabelGreeting, 0)
        contentHost.Controls.SetChildIndex(Me.PictureBoxOperatorAvatar, 0)
        contentHost.Controls.SetChildIndex(Me.PictureBoxToolbox, 0)
        contentHost.Controls.SetChildIndex(Me.PictureBoxShutdown, 0)
        CType(Me.PictureBoxOperatorAvatar, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBoxToolbox, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBoxShutdown, System.ComponentModel.ISupportInitialize).EndInit()
        Dim border As Integer = Math.Max(1, CInt(My.Settings.FormBorderThickness))
        Me.ClientSize = New System.Drawing.Size(Me.ClientSize.Width + 2 * border, Me.ClientSize.Height + 40 + 2 * border)
        Me.ApplyBorderThickness()
        Me.PanelBody.Padding = New System.Windows.Forms.Padding(0, 40, 0, 0)
        Me.PanelBody.Controls.Add(contentHost)
        contentHost.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents LabelOperatorName As Label
    Friend WithEvents LabelGreeting As Label
    Friend WithEvents PictureBoxOperatorAvatar As PictureBox
    Friend WithEvents PictureBoxToolbox As PictureBox
    Friend WithEvents PictureBoxShutdown As PictureBox
End Class
