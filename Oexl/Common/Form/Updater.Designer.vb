<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Updater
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Updater))
        Me.LabelCurrentVersion = New System.Windows.Forms.Label()
        Me.LabelVersionAlert = New System.Windows.Forms.Label()
        Me.LabelWebVersion = New System.Windows.Forms.Label()
        Me.ButtonFetchUpdate = New Oexl.RoundedButton()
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
        'LabelCurrentVersion
        '
        Me.LabelCurrentVersion.AutoSize = True
        Me.LabelCurrentVersion.Location = New System.Drawing.Point(36, 50)
        Me.LabelCurrentVersion.Name = "LabelCurrentVersion"
        Me.LabelCurrentVersion.Size = New System.Drawing.Size(152, 22)
        Me.LabelCurrentVersion.TabIndex = 4
        Me.LabelCurrentVersion.Text = "Current Version - "
        '
        'LabelVersionAlert
        '
        Me.LabelVersionAlert.AutoSize = True
        Me.LabelVersionAlert.Location = New System.Drawing.Point(36, 92)
        Me.LabelVersionAlert.Name = "LabelVersionAlert"
        Me.LabelVersionAlert.Size = New System.Drawing.Size(35, 22)
        Me.LabelVersionAlert.TabIndex = 5
        Me.LabelVersionAlert.Text = ". . ."
        '
        'LabelWebVersion
        '
        Me.LabelWebVersion.AutoSize = True
        Me.LabelWebVersion.Location = New System.Drawing.Point(36, 134)
        Me.LabelWebVersion.Name = "LabelWebVersion"
        Me.LabelWebVersion.Size = New System.Drawing.Size(129, 22)
        Me.LabelWebVersion.TabIndex = 6
        Me.LabelWebVersion.Text = "Web Version - "
        '
        'ButtonFetchUpdate
        '
        Me.ButtonFetchUpdate.Enabled = False
        Me.ButtonFetchUpdate.Location = New System.Drawing.Point(409, 51)
        Me.ButtonFetchUpdate.Name = "ButtonFetchUpdate"
        Me.ButtonFetchUpdate.Size = New System.Drawing.Size(229, 106)
        Me.ButtonFetchUpdate.TabIndex = 3
        Me.ButtonFetchUpdate.Text = "Fetch Update"
        Me.ButtonFetchUpdate.UseVisualStyleBackColor = True
        '
        'Updater
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(10.0!, 22.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(693, 197)
        Dim contentHost As New System.Windows.Forms.Panel()
        contentHost.Name = "ContentHost"
        contentHost.Size = Me.ClientSize
        contentHost.Controls.Add(Me.LabelWebVersion)
        contentHost.Controls.Add(Me.LabelVersionAlert)
        contentHost.Controls.Add(Me.LabelCurrentVersion)
        contentHost.Controls.Add(Me.ButtonFetchUpdate)
        Me.ForeColor = System.Drawing.Color.Indigo
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Updater"
        Me.Text = "Updater"
        contentHost.Controls.SetChildIndex(Me.ButtonFetchUpdate, 0)
        contentHost.Controls.SetChildIndex(Me.LabelCurrentVersion, 0)
        contentHost.Controls.SetChildIndex(Me.LabelVersionAlert, 0)
        contentHost.Controls.SetChildIndex(Me.LabelWebVersion, 0)
        Dim border As Integer = Math.Max(1, CInt(My.Settings.FormBorderThickness))
        Me.ClientSize = New System.Drawing.Size(Me.ClientSize.Width + 2 * border, Me.ClientSize.Height + 40 + 2 * border)
        Me.ApplyBorderThickness()
        Me.PanelBody.Padding = New System.Windows.Forms.Padding(0, 40, 0, 0)
        Me.PanelBody.Controls.Add(contentHost)
        contentHost.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents LabelCurrentVersion As Label
    Friend WithEvents LabelVersionAlert As Label
    Friend WithEvents LabelWebVersion As Label
    Friend WithEvents ButtonFetchUpdate As RoundedButton
End Class
