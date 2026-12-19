<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ToDo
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ToDo))
        Me.ListToDo = New System.Windows.Forms.CheckedListBox()
        Me.HartPanel1 = New Oexl.HartPanel()
        Me.HartPanel1.SuspendLayout()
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
        'ListToDo
        '
        Me.ListToDo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ListToDo.FormattingEnabled = True
        Me.ListToDo.Location = New System.Drawing.Point(1, 1)
        Me.ListToDo.Name = "ListToDo"
        Me.ListToDo.Size = New System.Drawing.Size(386, 773)
        Me.ListToDo.TabIndex = 3
        '
        'HartPanel1
        '
        Me.HartPanel1.Controls.Add(Me.ListToDo)
        Me.HartPanel1.Location = New System.Drawing.Point(2, 27)
        Me.HartPanel1.Margin = New System.Windows.Forms.Padding(1)
        Me.HartPanel1.Name = "HartPanel1"
        Me.HartPanel1.Padding = New System.Windows.Forms.Padding(1)
        Me.HartPanel1.Size = New System.Drawing.Size(388, 775)
        Me.HartPanel1.TabIndex = 4
        '
        'ToDo
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(10.0!, 22.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(401, 804)
        Dim contentHost As New System.Windows.Forms.Panel()
        contentHost.Name = "ContentHost"
        contentHost.Size = Me.ClientSize
        contentHost.Controls.Add(Me.HartPanel1)
        Me.ForeColor = System.Drawing.Color.Indigo
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(4, 6, 4, 6)
        Me.Name = "ToDo"
        Me.Text = "ToDo"
        contentHost.Controls.SetChildIndex(Me.HartPanel1, 0)
        Me.HartPanel1.ResumeLayout(False)
        Dim border As Integer = Math.Max(1, CInt(My.Settings.FormBorderThickness))
        Me.ClientSize = New System.Drawing.Size(Me.ClientSize.Width + 2 * border, Me.ClientSize.Height + 40 + 2 * border)
        Me.ApplyBorderThickness()
        Me.PanelBody.Padding = New System.Windows.Forms.Padding(0, 40, 0, 0)
        Me.PanelBody.Controls.Add(contentHost)
        contentHost.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents ListToDo As CheckedListBox
    Friend WithEvents HartPanel1 As HartPanel
End Class
