<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class QRCode_Builder
    Inherits System.Windows.Forms.Form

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
        components = New ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(QRCode_Builder))
        line = New Label()
        Label5 = New Label()
        TabControl1 = New TabControl()
        TabPage1 = New TabPage()
        chkHidden = New CheckBox()
        txtNetworkPassword = New TextBox()
        btnCreateWiFiQRCode = New Button()
        lblNetworkPassword = New Label()
        radioNone = New RadioButton()
        radioWPA = New RadioButton()
        radioWEP = New RadioButton()
        txtSSID = New TextBox()
        Label1 = New Label()
        TabPage2 = New TabPage()
        txtDigits = New TextBox()
        Label7 = New Label()
        txtPeriod = New TextBox()
        Label6 = New Label()
        radHOTP = New RadioButton()
        radTOTP = New RadioButton()
        btnCreateTOTPQRCode = New Button()
        txtIssuer = New TextBox()
        Label4 = New Label()
        txtSecret = New TextBox()
        Label3 = New Label()
        txtAccountName = New TextBox()
        Label8 = New Label()
        txtServiceName = New TextBox()
        Label9 = New Label()
        ToolTip = New ToolTip(components)
        TabControl1.SuspendLayout()
        TabPage1.SuspendLayout()
        TabPage2.SuspendLayout()
        SuspendLayout()
        ' 
        ' line
        ' 
        line.BackColor = Color.Black
        line.Location = New Point(0, 97)
        line.Margin = New Padding(4, 0, 4, 0)
        line.Name = "line"
        line.Size = New Size(384, 1)
        line.TabIndex = 4
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(8, 12)
        Label5.Margin = New Padding(4, 0, 4, 0)
        Label5.Name = "Label5"
        Label5.Size = New Size(343, 75)
        Label5.TabIndex = 3
        Label5.Text = resources.GetString("Label5.Text")
        ' 
        ' TabControl1
        ' 
        TabControl1.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        TabControl1.Controls.Add(TabPage1)
        TabControl1.Controls.Add(TabPage2)
        TabControl1.Location = New Point(4, 102)
        TabControl1.Margin = New Padding(4, 3, 4, 3)
        TabControl1.Name = "TabControl1"
        TabControl1.SelectedIndex = 0
        TabControl1.Size = New Size(380, 197)
        TabControl1.TabIndex = 5
        ' 
        ' TabPage1
        ' 
        TabPage1.BackColor = SystemColors.Control
        TabPage1.Controls.Add(chkHidden)
        TabPage1.Controls.Add(txtNetworkPassword)
        TabPage1.Controls.Add(btnCreateWiFiQRCode)
        TabPage1.Controls.Add(lblNetworkPassword)
        TabPage1.Controls.Add(radioNone)
        TabPage1.Controls.Add(radioWPA)
        TabPage1.Controls.Add(radioWEP)
        TabPage1.Controls.Add(txtSSID)
        TabPage1.Controls.Add(Label1)
        TabPage1.Location = New Point(4, 24)
        TabPage1.Margin = New Padding(4, 3, 4, 3)
        TabPage1.Name = "TabPage1"
        TabPage1.Padding = New Padding(4, 3, 4, 3)
        TabPage1.Size = New Size(372, 169)
        TabPage1.TabIndex = 0
        TabPage1.Text = "WiFi"
        ' 
        ' txtNetworkPassword
        ' 
        txtNetworkPassword.Enabled = False
        txtNetworkPassword.Location = New Point(12, 105)
        txtNetworkPassword.Margin = New Padding(4, 3, 4, 3)
        txtNetworkPassword.Name = "txtNetworkPassword"
        txtNetworkPassword.Size = New Size(351, 23)
        txtNetworkPassword.TabIndex = 17
        ' 
        ' btnCreateWiFiQRCode
        ' 
        btnCreateWiFiQRCode.Enabled = False
        btnCreateWiFiQRCode.Location = New Point(9, 135)
        btnCreateWiFiQRCode.Margin = New Padding(4, 3, 4, 3)
        btnCreateWiFiQRCode.Name = "btnCreateWiFiQRCode"
        btnCreateWiFiQRCode.Size = New Size(354, 27)
        btnCreateWiFiQRCode.TabIndex = 16
        btnCreateWiFiQRCode.Text = "Create WiFi QRCode"
        btnCreateWiFiQRCode.UseVisualStyleBackColor = True
        ' 
        ' lblNetworkPassword
        ' 
        lblNetworkPassword.AutoSize = True
        lblNetworkPassword.Location = New Point(6, 87)
        lblNetworkPassword.Margin = New Padding(4, 0, 4, 0)
        lblNetworkPassword.Name = "lblNetworkPassword"
        lblNetworkPassword.Size = New Size(161, 15)
        lblNetworkPassword.TabIndex = 15
        lblNetworkPassword.Text = "Network Password (Disabled)"
        ' 
        ' radioNone
        ' 
        radioNone.AutoSize = True
        radioNone.Checked = True
        radioNone.Location = New Point(9, 52)
        radioNone.Margin = New Padding(4, 3, 4, 3)
        radioNone.Name = "radioNone"
        radioNone.Size = New Size(136, 19)
        radioNone.TabIndex = 14
        radioNone.TabStop = True
        radioNone.Text = "None/Open Network"
        ToolTip.SetToolTip(radioNone, "WARNING!!!" & vbCrLf & vbCrLf & "Leaving your network open without encryption will put" & vbCrLf & "your network at risk of being hacked and/or exploited." & vbCrLf & vbCrLf & "If at all possible, use WPA/WPA2.")
        radioNone.UseVisualStyleBackColor = True
        ' 
        ' radioWPA
        ' 
        radioWPA.AutoSize = True
        radioWPA.Location = New Point(227, 52)
        radioWPA.Margin = New Padding(4, 3, 4, 3)
        radioWPA.Name = "radioWPA"
        radioWPA.Size = New Size(122, 19)
        radioWPA.TabIndex = 13
        radioWPA.Text = "WPA/WPA2/WPA3"
        ToolTip.SetToolTip(radioWPA, "Highly Recommended!!!")
        radioWPA.UseVisualStyleBackColor = True
        ' 
        ' radioWEP
        ' 
        radioWEP.AutoSize = True
        radioWEP.Location = New Point(162, 52)
        radioWEP.Margin = New Padding(4, 3, 4, 3)
        radioWEP.Name = "radioWEP"
        radioWEP.Size = New Size(49, 19)
        radioWEP.TabIndex = 12
        radioWEP.Text = "WEP"
        ToolTip.SetToolTip(radioWEP, "WARNING!!!" & vbCrLf & vbCrLf & "This encryption setting for WiFi networks is HIGHLY not" & vbCrLf & "recommended. Please use WPA/WPA2 instead.")
        radioWEP.UseVisualStyleBackColor = True
        ' 
        ' txtSSID
        ' 
        txtSSID.Location = New Point(12, 22)
        txtSSID.Margin = New Padding(4, 3, 4, 3)
        txtSSID.Name = "txtSSID"
        txtSSID.Size = New Size(352, 23)
        txtSSID.TabIndex = 11
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(6, 3)
        Label1.Margin = New Padding(4, 0, 4, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(153, 15)
        Label1.TabIndex = 10
        Label1.Text = "WiFi Network Name or SSID"
        ' 
        ' TabPage2
        ' 
        TabPage2.BackColor = SystemColors.Control
        TabPage2.Controls.Add(txtDigits)
        TabPage2.Controls.Add(Label7)
        TabPage2.Controls.Add(txtPeriod)
        TabPage2.Controls.Add(Label6)
        TabPage2.Controls.Add(radHOTP)
        TabPage2.Controls.Add(radTOTP)
        TabPage2.Controls.Add(btnCreateTOTPQRCode)
        TabPage2.Controls.Add(txtIssuer)
        TabPage2.Controls.Add(Label4)
        TabPage2.Controls.Add(txtSecret)
        TabPage2.Controls.Add(Label3)
        TabPage2.Controls.Add(txtAccountName)
        TabPage2.Controls.Add(Label8)
        TabPage2.Controls.Add(txtServiceName)
        TabPage2.Controls.Add(Label9)
        TabPage2.Location = New Point(4, 24)
        TabPage2.Margin = New Padding(4, 3, 4, 3)
        TabPage2.Name = "TabPage2"
        TabPage2.Padding = New Padding(4, 3, 4, 3)
        TabPage2.Size = New Size(372, 169)
        TabPage2.TabIndex = 1
        TabPage2.Text = "TOTP"
        ' 
        ' txtDigits
        ' 
        txtDigits.ForeColor = SystemColors.WindowText
        txtDigits.Location = New Point(296, 181)
        txtDigits.Margin = New Padding(4, 3, 4, 3)
        txtDigits.Name = "txtDigits"
        txtDigits.Size = New Size(67, 23)
        txtDigits.TabIndex = 28
        txtDigits.Text = "6"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(248, 185)
        Label7.Margin = New Padding(4, 0, 4, 0)
        Label7.Name = "Label7"
        Label7.Size = New Size(40, 15)
        Label7.TabIndex = 29
        Label7.Text = "Digits:"
        ' 
        ' txtPeriod
        ' 
        txtPeriod.ForeColor = SystemColors.WindowText
        txtPeriod.Location = New Point(59, 181)
        txtPeriod.Margin = New Padding(4, 3, 4, 3)
        txtPeriod.Name = "txtPeriod"
        txtPeriod.Size = New Size(67, 23)
        txtPeriod.TabIndex = 27
        txtPeriod.Text = "30"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(6, 185)
        Label6.Margin = New Padding(4, 0, 4, 0)
        Label6.Name = "Label6"
        Label6.Size = New Size(44, 15)
        Label6.TabIndex = 20
        Label6.Text = "Period:"
        ' 
        ' radHOTP
        ' 
        radHOTP.AutoSize = True
        radHOTP.Location = New Point(282, 150)
        radHOTP.Margin = New Padding(4, 3, 4, 3)
        radHOTP.Name = "radHOTP"
        radHOTP.Size = New Size(56, 19)
        radHOTP.TabIndex = 26
        radHOTP.Text = "HOTP"
        radHOTP.UseVisualStyleBackColor = True
        ' 
        ' radTOTP
        ' 
        radTOTP.AutoSize = True
        radTOTP.Checked = True
        radTOTP.Location = New Point(9, 150)
        radTOTP.Margin = New Padding(4, 3, 4, 3)
        radTOTP.Name = "radTOTP"
        radTOTP.Size = New Size(252, 19)
        radTOTP.TabIndex = 25
        radTOTP.TabStop = True
        radTOTP.Text = "TOTP (Default, this is the most typical type)"
        radTOTP.UseVisualStyleBackColor = True
        ' 
        ' btnCreateTOTPQRCode
        ' 
        btnCreateTOTPQRCode.Enabled = False
        btnCreateTOTPQRCode.Location = New Point(4, 211)
        btnCreateTOTPQRCode.Margin = New Padding(4, 3, 4, 3)
        btnCreateTOTPQRCode.Name = "btnCreateTOTPQRCode"
        btnCreateTOTPQRCode.Size = New Size(359, 27)
        btnCreateTOTPQRCode.TabIndex = 30
        btnCreateTOTPQRCode.Text = "Create TOTP QRCode"
        btnCreateTOTPQRCode.UseVisualStyleBackColor = True
        ' 
        ' txtIssuer
        ' 
        txtIssuer.ForeColor = Color.Gray
        txtIssuer.Location = New Point(103, 110)
        txtIssuer.Margin = New Padding(4, 3, 4, 3)
        txtIssuer.Name = "txtIssuer"
        txtIssuer.Size = New Size(260, 23)
        txtIssuer.TabIndex = 24
        txtIssuer.Text = "ex: Microsoft"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(6, 110)
        Label4.Margin = New Padding(4, 0, 4, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(61, 30)
        Label4.TabIndex = 19
        Label4.Text = "Issuer:" & vbCrLf & "(Optional)"
        ' 
        ' txtSecret
        ' 
        txtSecret.ForeColor = Color.Gray
        txtSecret.Location = New Point(103, 66)
        txtSecret.Margin = New Padding(4, 3, 4, 3)
        txtSecret.Name = "txtSecret"
        txtSecret.Size = New Size(260, 23)
        txtSecret.TabIndex = 23
        txtSecret.Text = "Required"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(6, 69)
        Label3.Margin = New Padding(4, 0, 4, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(62, 30)
        Label3.TabIndex = 18
        Label3.Text = "Secret:" & vbCrLf & "(Required)"
        ' 
        ' txtAccountName
        ' 
        txtAccountName.ForeColor = Color.Gray
        txtAccountName.Location = New Point(103, 29)
        txtAccountName.Margin = New Padding(4, 3, 4, 3)
        txtAccountName.Name = "txtAccountName"
        txtAccountName.Size = New Size(260, 23)
        txtAccountName.TabIndex = 22
        txtAccountName.Text = "ex: someone@somedomain.com"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(6, 32)
        Label8.Margin = New Padding(4, 0, 4, 0)
        Label8.Name = "Label8"
        Label8.Size = New Size(90, 30)
        Label8.TabIndex = 17
        Label8.Text = "Account Name:" & vbCrLf & "(Optional)"
        ' 
        ' txtServiceName
        ' 
        txtServiceName.ForeColor = Color.Gray
        txtServiceName.Location = New Point(103, 3)
        txtServiceName.Margin = New Padding(4, 3, 4, 3)
        txtServiceName.Name = "txtServiceName"
        txtServiceName.Size = New Size(261, 23)
        txtServiceName.TabIndex = 21
        txtServiceName.Text = "ex: Microsoft"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(6, 7)
        Label9.Margin = New Padding(4, 0, 4, 0)
        Label9.Name = "Label9"
        Label9.Size = New Size(82, 15)
        Label9.TabIndex = 16
        Label9.Text = "Service Name:"
        ' 
        ' chkHidden
        ' 
        chkHidden.AutoSize = True
        chkHidden.Location = New Point(227, 85)
        chkHidden.Margin = New Padding(4, 3, 4, 3)
        chkHidden.Name = "chkHidden"
        chkHidden.Size = New Size(118, 19)
        chkHidden.TabIndex = 18
        chkHidden.Text = "Hidden Network?"
        ToolTip.SetToolTip(chkHidden, "Check this box if the SSID is hidden when scanning for WiFi networks.")
        chkHidden.UseVisualStyleBackColor = True
        ' 
        ' QRCode_Builder
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(384, 307)
        Controls.Add(TabControl1)
        Controls.Add(line)
        Controls.Add(Label5)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Margin = New Padding(4, 3, 4, 3)
        MaximizeBox = False
        Name = "QRCode_Builder"
        Text = "QRCode Builder"
        TabControl1.ResumeLayout(False)
        TabPage1.ResumeLayout(False)
        TabPage1.PerformLayout()
        TabPage2.ResumeLayout(False)
        TabPage2.PerformLayout()
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents line As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents txtNetworkPassword As TextBox
    Friend WithEvents btnCreateWiFiQRCode As Button
    Friend WithEvents lblNetworkPassword As Label
    Friend WithEvents radioNone As RadioButton
    Friend WithEvents radioWPA As RadioButton
    Friend WithEvents radioWEP As RadioButton
    Friend WithEvents txtSSID As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents txtDigits As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtPeriod As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents radHOTP As RadioButton
    Friend WithEvents radTOTP As RadioButton
    Friend WithEvents btnCreateTOTPQRCode As Button
    Friend WithEvents txtIssuer As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtSecret As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtAccountName As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents txtServiceName As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents ToolTip As ToolTip
    Friend WithEvents chkHidden As CheckBox
End Class
