<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Public Class Msg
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Msg))
        Me.SmartInnerForm1 = New SmartX.SmartInnerForm
        Me.btn_Close = New SmartX.SmartButton
        Me.btn_No = New SmartX.SmartButton
        Me.btn_Yes = New SmartX.SmartButton
        Me.SmartInnerForm1.SuspendLayout()
        Me.SuspendLayout()
        '
        'SmartInnerForm1
        '
        Me.SmartInnerForm1.BackGroundFillStyle = SmartXUIBase.SmartUIControlFormBase.BackGroundFillStyles.UseBackImage
        Me.SmartInnerForm1.BackImage = CType(resources.GetObject("SmartInnerForm1.BackImage"), System.Drawing.Image)
        Me.SmartInnerForm1.CenterLocation = False
        Me.SmartInnerForm1.Controls.Add(Me.btn_Close)
        Me.SmartInnerForm1.Controls.Add(Me.btn_No)
        Me.SmartInnerForm1.Controls.Add(Me.btn_Yes)
        Me.SmartInnerForm1.GradationColorBottom = System.Drawing.Color.Gray
        Me.SmartInnerForm1.GradationColorTop = System.Drawing.Color.White
        Me.SmartInnerForm1.LCDDirection = SmartXUIBase.SmartUIControlFormBase.LCDDIRECTIONS.HORIZONTAL
        Me.SmartInnerForm1.LCDSize = SmartXUIBase.SmartUIControlFormBase.LCDRESOLUTION.CUSTOMIZING
        Me.SmartInnerForm1.Location = New System.Drawing.Point(0, 0)
        Me.SmartInnerForm1.Mode = SmartXUIBase.SmartUIControlFormBase.RUNMODE.RUNTIME
        Me.SmartInnerForm1.Name = "SmartInnerForm1"
        Me.SmartInnerForm1.PasswordDialog.AdminPassword = "123"
        Me.SmartInnerForm1.PasswordDialog.Title = "관리자 비밀번호를 입력하세요"
        Me.SmartInnerForm1.Size = New System.Drawing.Size(260, 165)
        Me.SmartInnerForm1.SpecialFunctionClickMode = SmartXUIBase.SmartUIControlFormBase.SpecialFunctionClickModeType.SpecialFunctionClickEvent
        Me.SmartInnerForm1.SpecialFunctionClickPointSize = 100
        '
        'btn_Close
        '
        Me.btn_Close.BackGround = Nothing
        Me.btn_Close.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_Close.ButtonColor = System.Drawing.Color.Gray
        Me.btn_Close.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_Close.ButtonImageAutoSize = True
        Me.btn_Close.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_Close.ButtonText = ""
        Me.btn_Close.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_Close.GroupID = 0
        Me.btn_Close.ImageDisable = Nothing
        Me.btn_Close.ImageDown = CType(resources.GetObject("btn_Close.ImageDown"), System.Drawing.Image)
        Me.btn_Close.ImageUp = CType(resources.GetObject("btn_Close.ImageUp"), System.Drawing.Image)
        Me.btn_Close.Location = New System.Drawing.Point(99, 117)
        Me.btn_Close.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_Close.Name = "btn_Close"
        Me.btn_Close.NestedClickEventPrevent = False
        Me.btn_Close.OutlinePixel = 1
        Me.btn_Close.OverlapOptimize = True
        Me.btn_Close.RepeatInterval = 200
        Me.btn_Close.RepeatIntervalAccelerate = Nothing
        Me.btn_Close.RoundSize = 10
        Me.btn_Close.SafeInterval = 200
        Me.btn_Close.Size = New System.Drawing.Size(60, 27)
        Me.btn_Close.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_Close.TabIndex = 16
        Me.btn_Close.Text = Nothing
        Me.btn_Close.TextColor = System.Drawing.Color.Black
        Me.btn_Close.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_Close.TextDownColor = System.Drawing.Color.White
        Me.btn_Close.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_Close.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_No
        '
        Me.btn_No.BackGround = Nothing
        Me.btn_No.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_No.ButtonColor = System.Drawing.Color.Gray
        Me.btn_No.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_No.ButtonImageAutoSize = True
        Me.btn_No.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_No.ButtonText = ""
        Me.btn_No.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_No.GroupID = 0
        Me.btn_No.ImageDisable = Nothing
        Me.btn_No.ImageDown = CType(resources.GetObject("btn_No.ImageDown"), System.Drawing.Image)
        Me.btn_No.ImageUp = CType(resources.GetObject("btn_No.ImageUp"), System.Drawing.Image)
        Me.btn_No.Location = New System.Drawing.Point(137, 117)
        Me.btn_No.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_No.Name = "btn_No"
        Me.btn_No.NestedClickEventPrevent = False
        Me.btn_No.OutlinePixel = 1
        Me.btn_No.OverlapOptimize = True
        Me.btn_No.RepeatInterval = 200
        Me.btn_No.RepeatIntervalAccelerate = Nothing
        Me.btn_No.RoundSize = 10
        Me.btn_No.SafeInterval = 200
        Me.btn_No.Size = New System.Drawing.Size(60, 27)
        Me.btn_No.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_No.TabIndex = 15
        Me.btn_No.Text = Nothing
        Me.btn_No.TextColor = System.Drawing.Color.Black
        Me.btn_No.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_No.TextDownColor = System.Drawing.Color.White
        Me.btn_No.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_No.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_Yes
        '
        Me.btn_Yes.BackGround = Nothing
        Me.btn_Yes.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_Yes.ButtonColor = System.Drawing.Color.Gray
        Me.btn_Yes.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_Yes.ButtonImageAutoSize = True
        Me.btn_Yes.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_Yes.ButtonText = ""
        Me.btn_Yes.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_Yes.GroupID = 0
        Me.btn_Yes.ImageDisable = Nothing
        Me.btn_Yes.ImageDown = CType(resources.GetObject("btn_Yes.ImageDown"), System.Drawing.Image)
        Me.btn_Yes.ImageUp = CType(resources.GetObject("btn_Yes.ImageUp"), System.Drawing.Image)
        Me.btn_Yes.Location = New System.Drawing.Point(61, 117)
        Me.btn_Yes.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_Yes.Name = "btn_Yes"
        Me.btn_Yes.NestedClickEventPrevent = False
        Me.btn_Yes.OutlinePixel = 1
        Me.btn_Yes.OverlapOptimize = True
        Me.btn_Yes.RepeatInterval = 200
        Me.btn_Yes.RepeatIntervalAccelerate = Nothing
        Me.btn_Yes.RoundSize = 10
        Me.btn_Yes.SafeInterval = 200
        Me.btn_Yes.Size = New System.Drawing.Size(60, 27)
        Me.btn_Yes.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_Yes.TabIndex = 14
        Me.btn_Yes.Text = Nothing
        Me.btn_Yes.TextColor = System.Drawing.Color.Black
        Me.btn_Yes.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_Yes.TextDownColor = System.Drawing.Color.White
        Me.btn_Yes.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_Yes.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'Msg
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.ClientSize = New System.Drawing.Size(260, 165)
        Me.ControlBox = False
        Me.Controls.Add(Me.SmartInnerForm1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Name = "Msg"
        Me.Text = "Msg"
        Me.SmartInnerForm1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents SmartInnerForm1 As SmartX.SmartInnerForm
    Friend WithEvents btn_Close As SmartX.SmartButton
    Friend WithEvents btn_No As SmartX.SmartButton
    Friend WithEvents btn_Yes As SmartX.SmartButton
End Class
