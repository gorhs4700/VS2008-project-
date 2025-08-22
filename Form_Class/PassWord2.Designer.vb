<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Public Class PassWord2
    Inherits System.Windows.Forms.Form

    'Form은 Dispose를 재정의하여 구성 요소 목록을 정리합니다.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Windows Form 디자이너에 필요합니다.
    Private components As System.ComponentModel.IContainer

    '참고: 다음 프로시저는 Windows Form 디자이너에 필요합니다.
    '수정하려면 Windows Form 디자이너를 사용하십시오.  
    '코드 편집기를 사용하여 수정하지 마십시오.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(PassWord2))
        Me.SmartInnerForm1 = New SmartX.SmartInnerForm
        Me.text_nowPassword = New System.Windows.Forms.TextBox
        Me.network_keybord = New SmartX.SmartKeyboard
        Me.btn_passwordChange = New SmartX.SmartButton
        Me.SmartInnerForm1.SuspendLayout()
        Me.SuspendLayout()
        '
        'SmartInnerForm1
        '
        Me.SmartInnerForm1.BackGroundFillStyle = SmartXUIBase.SmartUIControlFormBase.BackGroundFillStyles.UseBackImage
        Me.SmartInnerForm1.BackImage = CType(resources.GetObject("SmartInnerForm1.BackImage"), System.Drawing.Image)
        Me.SmartInnerForm1.CenterLocation = False
        Me.SmartInnerForm1.Controls.Add(Me.text_nowPassword)
        Me.SmartInnerForm1.Controls.Add(Me.network_keybord)
        Me.SmartInnerForm1.Controls.Add(Me.btn_passwordChange)
        Me.SmartInnerForm1.GradationColorBottom = System.Drawing.Color.Gray
        Me.SmartInnerForm1.GradationColorTop = System.Drawing.Color.White
        Me.SmartInnerForm1.LCDDirection = SmartXUIBase.SmartUIControlFormBase.LCDDIRECTIONS.HORIZONTAL
        Me.SmartInnerForm1.LCDSize = SmartXUIBase.SmartUIControlFormBase.LCDRESOLUTION.CUSTOMIZING
        Me.SmartInnerForm1.Location = New System.Drawing.Point(0, 0)
        Me.SmartInnerForm1.Mode = SmartXUIBase.SmartUIControlFormBase.RUNMODE.RUNTIME
        Me.SmartInnerForm1.Name = "SmartInnerForm1"
        Me.SmartInnerForm1.PasswordDialog.AdminPassword = "123"
        Me.SmartInnerForm1.PasswordDialog.Title = "관리자 비밀번호를 입력하세요"
        Me.SmartInnerForm1.Size = New System.Drawing.Size(250, 288)
        Me.SmartInnerForm1.SpecialFunctionClickMode = SmartXUIBase.SmartUIControlFormBase.SpecialFunctionClickModeType.SpecialFunctionClickEvent
        Me.SmartInnerForm1.SpecialFunctionClickPointSize = 100
        '
        'text_nowPassword
        '
        Me.text_nowPassword.Font = New System.Drawing.Font("Tahoma", 15.0!, System.Drawing.FontStyle.Regular)
        Me.text_nowPassword.Location = New System.Drawing.Point(72, 5)
        Me.text_nowPassword.MaxLength = 4
        Me.text_nowPassword.Name = "text_nowPassword"
        Me.text_nowPassword.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.text_nowPassword.Size = New System.Drawing.Size(96, 31)
        Me.text_nowPassword.TabIndex = 44
        '
        'network_keybord
        '
        Me.network_keybord.BackGround = Nothing
        Me.network_keybord.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.network_keybord.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.network_keybord.BorderStyle = SmartX.SmartKeyboard.BorderStyles.RoundRectFill
        Me.network_keybord.ControlKeyDisable = True
        Me.network_keybord.DesignMinimize = False
        Me.network_keybord.HanYoungKeyDisable = False
        Me.network_keybord.KeyBoardBackImage = Nothing
        Me.network_keybord.KeyboardType = SmartX.SmartKeyboard.KEYBOARDTYPES.NUMERICAL
        Me.network_keybord.KeyFillColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(101, Byte), Integer))
        Me.network_keybord.KeyOutLineColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.network_keybord.KeyOutLineWidth = 1
        Me.network_keybord.KeyPressFillColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.network_keybord.KeyPressImage1 = Nothing
        Me.network_keybord.KeyPressImage2 = Nothing
        Me.network_keybord.KeyPressImage3 = Nothing
        Me.network_keybord.KeyPressOutLineColor = System.Drawing.Color.FromArgb(CType(CType(73, Byte), Integer), CType(CType(73, Byte), Integer), CType(CType(73, Byte), Integer))
        Me.network_keybord.KeyPressTextColor = System.Drawing.Color.FromArgb(CType(CType(147, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.network_keybord.KeyTextColor = System.Drawing.Color.White
        Me.network_keybord.KeyTextFont = New System.Drawing.Font("Arial", 17.0!, System.Drawing.FontStyle.Bold)
        Me.network_keybord.KeyUpImage1 = Nothing
        Me.network_keybord.KeyUpImage2 = Nothing
        Me.network_keybord.KeyUpImage3 = Nothing
        Me.network_keybord.Location = New System.Drawing.Point(5, 43)
        Me.network_keybord.MarginLeftRight = 7
        Me.network_keybord.MarginTopBottom = 7
        Me.network_keybord.Name = "network_keybord"
        Me.network_keybord.OverlapOptimize = True
        Me.network_keybord.Radius = 5
        Me.network_keybord.RoundedCorners = True
        Me.network_keybord.RoundRectFillColor = System.Drawing.Color.MidnightBlue
        Me.network_keybord.Size = New System.Drawing.Size(240, 240)
        Me.network_keybord.SizeRunTime = New System.Drawing.Size(240, 240)
        Me.network_keybord.TabIndex = 43
        Me.network_keybord.TABKeyDisable = False
        Me.network_keybord.TargetInputObject = Nothing
        Me.network_keybord.TextColor = System.Drawing.Color.Black
        Me.network_keybord.TextColorDisable = System.Drawing.Color.Gray
        Me.network_keybord.ThemeStyle = SmartX.SmartKeyboard.KEYBOARDTHEMESTYLE.CUSTOMIZED_LITE
        '
        'btn_passwordChange
        '
        Me.btn_passwordChange.BackGround = Nothing
        Me.btn_passwordChange.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_passwordChange.ButtonColor = System.Drawing.Color.Gray
        Me.btn_passwordChange.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_passwordChange.ButtonImageAutoSize = True
        Me.btn_passwordChange.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_passwordChange.ButtonText = ""
        Me.btn_passwordChange.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_passwordChange.GroupID = 0
        Me.btn_passwordChange.ImageDisable = Nothing
        Me.btn_passwordChange.ImageDown = CType(resources.GetObject("btn_passwordChange.ImageDown"), System.Drawing.Image)
        Me.btn_passwordChange.ImageUp = CType(resources.GetObject("btn_passwordChange.ImageUp"), System.Drawing.Image)
        Me.btn_passwordChange.Location = New System.Drawing.Point(187, 8)
        Me.btn_passwordChange.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_passwordChange.Name = "btn_passwordChange"
        Me.btn_passwordChange.NestedClickEventPrevent = False
        Me.btn_passwordChange.OutlinePixel = 1
        Me.btn_passwordChange.OverlapOptimize = True
        Me.btn_passwordChange.RepeatInterval = 200
        Me.btn_passwordChange.RepeatIntervalAccelerate = Nothing
        Me.btn_passwordChange.RoundSize = 10
        Me.btn_passwordChange.SafeInterval = 200
        Me.btn_passwordChange.Size = New System.Drawing.Size(48, 27)
        Me.btn_passwordChange.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_passwordChange.TabIndex = 42
        Me.btn_passwordChange.Text = Nothing
        Me.btn_passwordChange.TextColor = System.Drawing.Color.Black
        Me.btn_passwordChange.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_passwordChange.TextDownColor = System.Drawing.Color.White
        Me.btn_passwordChange.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_passwordChange.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'PassWord2
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.AutoScroll = True
        Me.ClientSize = New System.Drawing.Size(250, 288)
        Me.ControlBox = False
        Me.Controls.Add(Me.SmartInnerForm1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Name = "PassWord2"
        Me.Text = "PassWord2"
        Me.SmartInnerForm1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents SmartInnerForm1 As SmartX.SmartInnerForm
    Friend WithEvents text_nowPassword As System.Windows.Forms.TextBox
    Friend WithEvents network_keybord As SmartX.SmartKeyboard
    Friend WithEvents btn_passwordChange As SmartX.SmartButton
End Class
