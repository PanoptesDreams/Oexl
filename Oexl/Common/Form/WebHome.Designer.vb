<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class WebHome
    Inherits RoundedForm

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
        CType(Me.PictureBoxClose, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBoxMax, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBoxMinimize, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.WebViewHome, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PictureBoxClose
        '
        Me.PictureBoxClose.Location = New System.Drawing.Point(1146, 11)
        Me.PictureBoxClose.Margin = New System.Windows.Forms.Padding(3, 8, 8, 3)
        '
        'PictureBoxMax
        '
        Me.PictureBoxMax.Location = New System.Drawing.Point(1146, 32)
        Me.PictureBoxMax.Margin = New System.Windows.Forms.Padding(3, 8, 8, 3)
        '
        'PictureBoxMinimize
        '
        Me.PictureBoxMinimize.Location = New System.Drawing.Point(1146, 54)
        Me.PictureBoxMinimize.Margin = New System.Windows.Forms.Padding(3, 8, 8, 3)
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
        Me.Controls.Add(Me.WebViewHome)
        Me.ForeColor = System.Drawing.Color.Indigo
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "WebHome"
        Me.Padding = New System.Windows.Forms.Padding(3, 3, 27, 3)
        Me.Text = "WebHome"
        Me.Controls.SetChildIndex(Me.PictureBoxClose, 0)
        Me.Controls.SetChildIndex(Me.PictureBoxMax, 0)
        Me.Controls.SetChildIndex(Me.PictureBoxMinimize, 0)
        Me.Controls.SetChildIndex(Me.WebViewHome, 0)
        CType(Me.PictureBoxClose, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBoxMax, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBoxMinimize, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.WebViewHome, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents WebViewHome As Microsoft.Web.WebView2.WinForms.WebView2
End Class
