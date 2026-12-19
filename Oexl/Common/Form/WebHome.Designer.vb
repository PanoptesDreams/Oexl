<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class WebHome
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(WebHome))
        Me.WebViewHome = New Microsoft.Web.WebView2.WinForms.WebView2()
        CType(Me.WebViewHome, System.ComponentModel.ISupportInitialize).BeginInit()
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
        'WebViewHome
        '
        Me.WebViewHome.AllowExternalDrop = True
        Me.WebViewHome.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.WebViewHome.CreationProperties = Nothing
        Me.WebViewHome.DefaultBackgroundColor = System.Drawing.Color.White
        Me.WebViewHome.Location = New System.Drawing.Point(5, 5)
        Me.WebViewHome.Name = "WebViewHome"
        Me.WebViewHome.Size = New System.Drawing.Size(1135, 807)
        Me.WebViewHome.Source = New System.Uri("http://localhost", System.UriKind.Absolute)
        Me.WebViewHome.TabIndex = 3
        Me.WebViewHome.ZoomFactor = 1.0R
        '
        'WebHome
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1170, 818)
        Dim contentHost As New System.Windows.Forms.Panel()
        contentHost.Name = "ContentHost"
        contentHost.Size = Me.ClientSize
        contentHost.Controls.Add(Me.WebViewHome)
        Me.ForeColor = System.Drawing.Color.Indigo
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "WebHome"
        Me.Padding = New System.Windows.Forms.Padding(3, 3, 27, 3)
        Me.Text = "WebHome"
        contentHost.Controls.SetChildIndex(Me.WebViewHome, 0)
        CType(Me.WebViewHome, System.ComponentModel.ISupportInitialize).EndInit()
        Dim border As Integer = Math.Max(1, CInt(My.Settings.FormBorderThickness))
        Me.ClientSize = New System.Drawing.Size(Me.ClientSize.Width + 2 * border, Me.ClientSize.Height + 40 + 2 * border)
        Me.ApplyBorderThickness()
        Me.PanelBody.Padding = New System.Windows.Forms.Padding(0, 40, 0, 0)
        Me.PanelBody.Controls.Add(contentHost)
        contentHost.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents WebViewHome As Microsoft.Web.WebView2.WinForms.WebView2
End Class
