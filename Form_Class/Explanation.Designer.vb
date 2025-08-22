<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Public Class Explanation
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Explanation))
        Me.inner_Main2 = New SmartX.SmartInnerForm
        Me.SmartButton1 = New SmartX.SmartButton
        Me.ud_ELine_inhale_StartTime = New SmartX.SmartUpDown
        Me.btn_reset = New SmartX.SmartButton
        Me.lb_Total_Water_3day = New SmartX.SmartLabel
        Me.lb_Next_Cycle = New SmartX.SmartLabel
        Me.lb_Such_Water = New SmartX.SmartLabel
        Me.lb_such_Solar = New SmartX.SmartLabel
        Me.lb_grow_Total_Water = New SmartX.SmartLabel
        Me.date_Such = New System.Windows.Forms.DateTimePicker
        Me.lb_grow_Solar = New SmartX.SmartLabel
        Me.lb_grow_E = New SmartX.SmartLabel
        Me.lb_grow_S = New SmartX.SmartLabel
        Me.lb_grow_E_D = New SmartX.SmartLabel
        Me.lb_grow_E_M = New SmartX.SmartLabel
        Me.lb_grow_E_Y = New SmartX.SmartLabel
        Me.lb_grow_S_D = New SmartX.SmartLabel
        Me.lb_grow_S_M = New SmartX.SmartLabel
        Me.lb_grow_S_Y = New SmartX.SmartLabel
        Me.label_t_Solar2 = New SmartX.SmartLabel
        Me.label_todaySuppy2 = New SmartX.SmartLabel
        Me.label_wegihtSenserValue_A = New SmartX.SmartLabel
        Me.label_Out_Water_A = New SmartX.SmartLabel
        Me.label_Out_PH_A = New SmartX.SmartLabel
        Me.label_Out_EC_A = New SmartX.SmartLabel
        Me.label_Moisture_A = New SmartX.SmartLabel
        Me.label_Medium_Temp_A = New SmartX.SmartLabel
        Me.label_Co2_A = New SmartX.SmartLabel
        Me.label_humidity_A = New SmartX.SmartLabel
        Me.label_temperature_A = New SmartX.SmartLabel
        Me.lb_End_Cycle = New SmartX.SmartLabel
        Me.lb_Total_Water_1day = New SmartX.SmartLabel
        Me.lb_Supply_Cycle = New SmartX.SmartLabel
        Me.label_todaySuppy = New SmartX.SmartLabel
        Me.lb_Total_Water_today = New SmartX.SmartLabel
        Me.lb_Total_Water_2day = New SmartX.SmartLabel
        Me.label_Server_Com = New SmartX.SmartLabel
        Me.label_Com_status = New SmartX.SmartLabel
        Me.label_d_Solar = New SmartX.SmartLabel
        Me.label_t_Solar = New SmartX.SmartLabel
        Me.label_Solar = New SmartX.SmartLabel
        Me.label_Version_M = New SmartX.SmartLabel
        Me.label_Sunset_M = New SmartX.SmartLabel
        Me.label_Time_M = New SmartX.SmartLabel
        Me.label_Sunrise_M = New SmartX.SmartLabel
        Me.btn_Off2 = New SmartX.SmartLabel
        Me.btn_ViewData2 = New SmartX.SmartLabel
        Me.btn_DrivingMonitor2 = New SmartX.SmartLabel
        Me.btn_Setting2 = New SmartX.SmartLabel
        Me.btn_DrivingSetting2 = New SmartX.SmartLabel
        Me.inner_DeviceSettingInfo = New SmartX.SmartInnerForm
        Me.btn_back7 = New SmartX.SmartButton
        Me.inner_Main2.SuspendLayout()
        Me.inner_DeviceSettingInfo.SuspendLayout()
        Me.SuspendLayout()
        '
        'inner_Main2
        '
        Me.inner_Main2.BackGroundFillStyle = SmartXUIBase.SmartUIControlFormBase.BackGroundFillStyles.SolidColor_BackGroundColor
        Me.inner_Main2.BackImage = CType(resources.GetObject("inner_Main2.BackImage"), System.Drawing.Image)
        Me.inner_Main2.CenterLocation = False
        Me.inner_Main2.Controls.Add(Me.SmartButton1)
        Me.inner_Main2.Controls.Add(Me.ud_ELine_inhale_StartTime)
        Me.inner_Main2.Controls.Add(Me.btn_reset)
        Me.inner_Main2.Controls.Add(Me.lb_Total_Water_3day)
        Me.inner_Main2.Controls.Add(Me.lb_Next_Cycle)
        Me.inner_Main2.Controls.Add(Me.lb_Such_Water)
        Me.inner_Main2.Controls.Add(Me.lb_such_Solar)
        Me.inner_Main2.Controls.Add(Me.lb_grow_Total_Water)
        Me.inner_Main2.Controls.Add(Me.date_Such)
        Me.inner_Main2.Controls.Add(Me.lb_grow_Solar)
        Me.inner_Main2.Controls.Add(Me.lb_grow_E)
        Me.inner_Main2.Controls.Add(Me.lb_grow_S)
        Me.inner_Main2.Controls.Add(Me.lb_grow_E_D)
        Me.inner_Main2.Controls.Add(Me.lb_grow_E_M)
        Me.inner_Main2.Controls.Add(Me.lb_grow_E_Y)
        Me.inner_Main2.Controls.Add(Me.lb_grow_S_D)
        Me.inner_Main2.Controls.Add(Me.lb_grow_S_M)
        Me.inner_Main2.Controls.Add(Me.lb_grow_S_Y)
        Me.inner_Main2.Controls.Add(Me.label_t_Solar2)
        Me.inner_Main2.Controls.Add(Me.label_todaySuppy2)
        Me.inner_Main2.Controls.Add(Me.label_wegihtSenserValue_A)
        Me.inner_Main2.Controls.Add(Me.label_Out_Water_A)
        Me.inner_Main2.Controls.Add(Me.label_Out_PH_A)
        Me.inner_Main2.Controls.Add(Me.label_Out_EC_A)
        Me.inner_Main2.Controls.Add(Me.label_Moisture_A)
        Me.inner_Main2.Controls.Add(Me.label_Medium_Temp_A)
        Me.inner_Main2.Controls.Add(Me.label_Co2_A)
        Me.inner_Main2.Controls.Add(Me.label_humidity_A)
        Me.inner_Main2.Controls.Add(Me.label_temperature_A)
        Me.inner_Main2.Controls.Add(Me.lb_End_Cycle)
        Me.inner_Main2.Controls.Add(Me.lb_Total_Water_1day)
        Me.inner_Main2.Controls.Add(Me.lb_Supply_Cycle)
        Me.inner_Main2.Controls.Add(Me.label_todaySuppy)
        Me.inner_Main2.Controls.Add(Me.lb_Total_Water_today)
        Me.inner_Main2.Controls.Add(Me.lb_Total_Water_2day)
        Me.inner_Main2.Controls.Add(Me.label_Server_Com)
        Me.inner_Main2.Controls.Add(Me.label_Com_status)
        Me.inner_Main2.Controls.Add(Me.label_d_Solar)
        Me.inner_Main2.Controls.Add(Me.label_t_Solar)
        Me.inner_Main2.Controls.Add(Me.label_Solar)
        Me.inner_Main2.Controls.Add(Me.label_Version_M)
        Me.inner_Main2.Controls.Add(Me.label_Sunset_M)
        Me.inner_Main2.Controls.Add(Me.label_Time_M)
        Me.inner_Main2.Controls.Add(Me.label_Sunrise_M)
        Me.inner_Main2.Controls.Add(Me.btn_Off2)
        Me.inner_Main2.Controls.Add(Me.btn_ViewData2)
        Me.inner_Main2.Controls.Add(Me.btn_DrivingMonitor2)
        Me.inner_Main2.Controls.Add(Me.btn_Setting2)
        Me.inner_Main2.Controls.Add(Me.btn_DrivingSetting2)
        Me.inner_Main2.GradationColorBottom = System.Drawing.Color.Gray
        Me.inner_Main2.GradationColorTop = System.Drawing.Color.White
        Me.inner_Main2.LCDDirection = SmartXUIBase.SmartUIControlFormBase.LCDDIRECTIONS.HORIZONTAL
        Me.inner_Main2.LCDSize = SmartXUIBase.SmartUIControlFormBase.LCDRESOLUTION.LCD800X480
        Me.inner_Main2.Location = New System.Drawing.Point(820, 0)
        Me.inner_Main2.Mode = SmartXUIBase.SmartUIControlFormBase.RUNMODE.DEVELOPER
        Me.inner_Main2.Name = "inner_Main2"
        Me.inner_Main2.PasswordDialog.AdminPassword = "123"
        Me.inner_Main2.PasswordDialog.Title = "관리자 비밀번호를 입력하세요"
        Me.inner_Main2.Size = New System.Drawing.Size(800, 480)
        Me.inner_Main2.SpecialFunctionClickMode = SmartXUIBase.SmartUIControlFormBase.SpecialFunctionClickModeType.SpecialFunctionClickEvent
        Me.inner_Main2.SpecialFunctionClickPointSize = 100
        '
        'SmartButton1
        '
        Me.SmartButton1.BackGround = Nothing
        Me.SmartButton1.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.SmartButton1.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.SmartButton1.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.SmartButton1.ButtonImageAutoSize = True
        Me.SmartButton1.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.SmartButton1.ButtonText = ""
        Me.SmartButton1.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.SmartButton1.GroupID = 0
        Me.SmartButton1.ImageDisable = Nothing
        Me.SmartButton1.ImageDown = CType(resources.GetObject("SmartButton1.ImageDown"), System.Drawing.Image)
        Me.SmartButton1.ImageUp = CType(resources.GetObject("SmartButton1.ImageUp"), System.Drawing.Image)
        Me.SmartButton1.Location = New System.Drawing.Point(645, 282)
        Me.SmartButton1.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.SmartButton1.Name = "SmartButton1"
        Me.SmartButton1.NestedClickEventPrevent = False
        Me.SmartButton1.OutlinePixel = 2
        Me.SmartButton1.OverlapOptimize = True
        Me.SmartButton1.RepeatInterval = 200
        Me.SmartButton1.RepeatIntervalAccelerate = Nothing
        Me.SmartButton1.RoundSize = 10
        Me.SmartButton1.SafeInterval = 200
        Me.SmartButton1.Size = New System.Drawing.Size(43, 22)
        Me.SmartButton1.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.SmartButton1.TabIndex = 784
        Me.SmartButton1.Text = Nothing
        Me.SmartButton1.TextColor = System.Drawing.Color.White
        Me.SmartButton1.TextColorDisable = System.Drawing.Color.Gray
        Me.SmartButton1.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.SmartButton1.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.SmartButton1.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'ud_ELine_inhale_StartTime
        '
        Me.ud_ELine_inhale_StartTime.BackGround = Me.inner_Main2
        Me.ud_ELine_inhale_StartTime.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_ELine_inhale_StartTime.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_ELine_inhale_StartTime.BorderStyle = SmartX.SmartUpDown.BORDERSTYLES.FixedSingle
        '
        '
        '
        Me.ud_ELine_inhale_StartTime.ButtonDown.BackGround = Nothing
        Me.ud_ELine_inhale_StartTime.ButtonDown.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_ELine_inhale_StartTime.ButtonDown.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_ELine_inhale_StartTime.ButtonDown.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_ELine_inhale_StartTime.ButtonDown.ButtonImageAutoSize = False
        Me.ud_ELine_inhale_StartTime.ButtonDown.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_ELine_inhale_StartTime.ButtonDown.ButtonText = ""
        Me.ud_ELine_inhale_StartTime.ButtonDown.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_ELine_inhale_StartTime.ButtonDown.GroupID = 0
        Me.ud_ELine_inhale_StartTime.ButtonDown.ImageDisable = Nothing
        Me.ud_ELine_inhale_StartTime.ButtonDown.ImageDown = CType(resources.GetObject("resource.ImageDown"), System.Drawing.Image)
        Me.ud_ELine_inhale_StartTime.ButtonDown.ImageUp = CType(resources.GetObject("resource.ImageUp"), System.Drawing.Image)
        Me.ud_ELine_inhale_StartTime.ButtonDown.Location = New System.Drawing.Point(73, 0)
        Me.ud_ELine_inhale_StartTime.ButtonDown.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_ELine_inhale_StartTime.ButtonDown.Name = "SmartUpDown_m_butDown"
        Me.ud_ELine_inhale_StartTime.ButtonDown.NestedClickEventPrevent = False
        Me.ud_ELine_inhale_StartTime.ButtonDown.OutlinePixel = 1
        Me.ud_ELine_inhale_StartTime.ButtonDown.OverlapOptimize = True
        Me.ud_ELine_inhale_StartTime.ButtonDown.RepeatInterval = 200
        Me.ud_ELine_inhale_StartTime.ButtonDown.RepeatIntervalAccelerate = Nothing
        Me.ud_ELine_inhale_StartTime.ButtonDown.RoundSize = 10
        Me.ud_ELine_inhale_StartTime.ButtonDown.SafeInterval = 100
        Me.ud_ELine_inhale_StartTime.ButtonDown.Size = New System.Drawing.Size(24, 22)
        Me.ud_ELine_inhale_StartTime.ButtonDown.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_ELine_inhale_StartTime.ButtonDown.TabIndex = 0
        Me.ud_ELine_inhale_StartTime.ButtonDown.Text = Nothing
        Me.ud_ELine_inhale_StartTime.ButtonDown.TextColor = System.Drawing.Color.White
        Me.ud_ELine_inhale_StartTime.ButtonDown.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_ELine_inhale_StartTime.ButtonDown.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_ELine_inhale_StartTime.ButtonDown.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_ELine_inhale_StartTime.ButtonDown.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        '
        '
        Me.ud_ELine_inhale_StartTime.ButtonUp.BackGround = Nothing
        Me.ud_ELine_inhale_StartTime.ButtonUp.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_ELine_inhale_StartTime.ButtonUp.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_ELine_inhale_StartTime.ButtonUp.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_ELine_inhale_StartTime.ButtonUp.ButtonImageAutoSize = False
        Me.ud_ELine_inhale_StartTime.ButtonUp.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_ELine_inhale_StartTime.ButtonUp.ButtonText = ""
        Me.ud_ELine_inhale_StartTime.ButtonUp.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_ELine_inhale_StartTime.ButtonUp.GroupID = 0
        Me.ud_ELine_inhale_StartTime.ButtonUp.ImageDisable = Nothing
        Me.ud_ELine_inhale_StartTime.ButtonUp.ImageDown = CType(resources.GetObject("resource.ImageDown1"), System.Drawing.Image)
        Me.ud_ELine_inhale_StartTime.ButtonUp.ImageUp = CType(resources.GetObject("resource.ImageUp1"), System.Drawing.Image)
        Me.ud_ELine_inhale_StartTime.ButtonUp.Location = New System.Drawing.Point(48, 0)
        Me.ud_ELine_inhale_StartTime.ButtonUp.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_ELine_inhale_StartTime.ButtonUp.Name = "SmartUpDown_m_butUp"
        Me.ud_ELine_inhale_StartTime.ButtonUp.NestedClickEventPrevent = False
        Me.ud_ELine_inhale_StartTime.ButtonUp.OutlinePixel = 1
        Me.ud_ELine_inhale_StartTime.ButtonUp.OverlapOptimize = True
        Me.ud_ELine_inhale_StartTime.ButtonUp.RepeatInterval = 200
        Me.ud_ELine_inhale_StartTime.ButtonUp.RepeatIntervalAccelerate = Nothing
        Me.ud_ELine_inhale_StartTime.ButtonUp.RoundSize = 10
        Me.ud_ELine_inhale_StartTime.ButtonUp.SafeInterval = 100
        Me.ud_ELine_inhale_StartTime.ButtonUp.Size = New System.Drawing.Size(24, 22)
        Me.ud_ELine_inhale_StartTime.ButtonUp.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_ELine_inhale_StartTime.ButtonUp.TabIndex = 1
        Me.ud_ELine_inhale_StartTime.ButtonUp.Text = Nothing
        Me.ud_ELine_inhale_StartTime.ButtonUp.TextColor = System.Drawing.Color.White
        Me.ud_ELine_inhale_StartTime.ButtonUp.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_ELine_inhale_StartTime.ButtonUp.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_ELine_inhale_StartTime.ButtonUp.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_ELine_inhale_StartTime.ButtonUp.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        Me.ud_ELine_inhale_StartTime.DataSource = Nothing
        Me.ud_ELine_inhale_StartTime.Font = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.ud_ELine_inhale_StartTime.FormatString = ""
        Me.ud_ELine_inhale_StartTime.Increment = New Decimal(New Integer() {1, 0, 0, 0})
        Me.ud_ELine_inhale_StartTime.LayoutStyle = SmartX.SmartUpDown.LAYOUTSTYPES.CUSTOM
        Me.ud_ELine_inhale_StartTime.Location = New System.Drawing.Point(594, 335)
        Me.ud_ELine_inhale_StartTime.Maximum = New Decimal(New Integer() {365, 0, 0, 0})
        Me.ud_ELine_inhale_StartTime.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.ud_ELine_inhale_StartTime.Name = "ud_ELine_inhale_StartTime"
        Me.ud_ELine_inhale_StartTime.OverlapOptimize = True
        Me.ud_ELine_inhale_StartTime.RepeatInterval = 200
        Me.ud_ELine_inhale_StartTime.RepeatIntervalAccelerate = Nothing
        Me.ud_ELine_inhale_StartTime.SafeInterval = 100
        Me.ud_ELine_inhale_StartTime.SelectItemIndex = 0
        Me.ud_ELine_inhale_StartTime.Size = New System.Drawing.Size(97, 22)
        Me.ud_ELine_inhale_StartTime.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_ELine_inhale_StartTime.TabIndex = 783
        Me.ud_ELine_inhale_StartTime.TextColor = System.Drawing.Color.Red
        Me.ud_ELine_inhale_StartTime.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_ELine_inhale_StartTime.TextHAlign = SmartX.SmartUpDown.TextHorAlign.Middle
        Me.ud_ELine_inhale_StartTime.TextHeight = 21
        Me.ud_ELine_inhale_StartTime.TextLabelBoundaryLine = True
        Me.ud_ELine_inhale_StartTime.TextLocation = New System.Drawing.Point(0, 0)
        Me.ud_ELine_inhale_StartTime.TextVAlign = SmartX.SmartUpDown.TextVerAlign.Middle
        Me.ud_ELine_inhale_StartTime.TextWidth = 47
        Me.ud_ELine_inhale_StartTime.Units = ""
        Me.ud_ELine_inhale_StartTime.UpDownButtonSize = 30
        Me.ud_ELine_inhale_StartTime.Value = New Decimal(New Integer() {1, 0, 0, 0})
        Me.ud_ELine_inhale_StartTime.ValueItems = Nothing
        '
        'btn_reset
        '
        Me.btn_reset.BackGround = Nothing
        Me.btn_reset.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_reset.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_reset.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_reset.ButtonImageAutoSize = True
        Me.btn_reset.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_reset.ButtonText = ""
        Me.btn_reset.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_reset.GroupID = 0
        Me.btn_reset.ImageDisable = Nothing
        Me.btn_reset.ImageDown = CType(resources.GetObject("btn_reset.ImageDown"), System.Drawing.Image)
        Me.btn_reset.ImageUp = CType(resources.GetObject("btn_reset.ImageUp"), System.Drawing.Image)
        Me.btn_reset.Location = New System.Drawing.Point(665, 74)
        Me.btn_reset.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_reset.Name = "btn_reset"
        Me.btn_reset.NestedClickEventPrevent = False
        Me.btn_reset.OutlinePixel = 2
        Me.btn_reset.OverlapOptimize = True
        Me.btn_reset.RepeatInterval = 200
        Me.btn_reset.RepeatIntervalAccelerate = Nothing
        Me.btn_reset.RoundSize = 10
        Me.btn_reset.SafeInterval = 200
        Me.btn_reset.Size = New System.Drawing.Size(26, 56)
        Me.btn_reset.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_reset.TabIndex = 782
        Me.btn_reset.Text = Nothing
        Me.btn_reset.TextColor = System.Drawing.Color.White
        Me.btn_reset.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_reset.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_reset.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_reset.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'lb_Total_Water_3day
        '
        Me.lb_Total_Water_3day.BackGround = Me.inner_Main2
        Me.lb_Total_Water_3day.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_Total_Water_3day.BorderColor = System.Drawing.Color.Black
        Me.lb_Total_Water_3day.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.lb_Total_Water_3day.Font = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lb_Total_Water_3day.ForeColor = System.Drawing.Color.Blue
        Me.lb_Total_Water_3day.LineSpacing = 0.0!
        Me.lb_Total_Water_3day.Location = New System.Drawing.Point(612, 219)
        Me.lb_Total_Water_3day.Name = "lb_Total_Water_3day"
        Me.lb_Total_Water_3day.OverlapOptimize = True
        Me.lb_Total_Water_3day.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.lb_Total_Water_3day.Radius = 3
        Me.lb_Total_Water_3day.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_Total_Water_3day.Size = New System.Drawing.Size(60, 24)
        Me.lb_Total_Water_3day.TabIndex = 777
        Me.lb_Total_Water_3day.Text = "-"
        Me.lb_Total_Water_3day.TextColor = System.Drawing.Color.Black
        Me.lb_Total_Water_3day.TextColorDisable = System.Drawing.Color.Gray
        Me.lb_Total_Water_3day.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.lb_Total_Water_3day.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.lb_Total_Water_3day.Wordwrap = False
        '
        'lb_Next_Cycle
        '
        Me.lb_Next_Cycle.BackGround = Me.inner_Main2
        Me.lb_Next_Cycle.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_Next_Cycle.BorderColor = System.Drawing.Color.Black
        Me.lb_Next_Cycle.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.lb_Next_Cycle.Font = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lb_Next_Cycle.ForeColor = System.Drawing.Color.Blue
        Me.lb_Next_Cycle.LineSpacing = 0.0!
        Me.lb_Next_Cycle.Location = New System.Drawing.Point(429, 219)
        Me.lb_Next_Cycle.Name = "lb_Next_Cycle"
        Me.lb_Next_Cycle.OverlapOptimize = True
        Me.lb_Next_Cycle.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.lb_Next_Cycle.Radius = 3
        Me.lb_Next_Cycle.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_Next_Cycle.Size = New System.Drawing.Size(50, 23)
        Me.lb_Next_Cycle.TabIndex = 776
        Me.lb_Next_Cycle.Text = "10000"
        Me.lb_Next_Cycle.TextColor = System.Drawing.Color.OrangeRed
        Me.lb_Next_Cycle.TextColorDisable = System.Drawing.Color.Gray
        Me.lb_Next_Cycle.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.lb_Next_Cycle.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.lb_Next_Cycle.Wordwrap = False
        '
        'lb_Such_Water
        '
        Me.lb_Such_Water.BackGround = Me.inner_Main2
        Me.lb_Such_Water.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_Such_Water.BorderColor = System.Drawing.Color.Black
        Me.lb_Such_Water.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.lb_Such_Water.Font = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lb_Such_Water.ForeColor = System.Drawing.Color.Red
        Me.lb_Such_Water.LineSpacing = 0.0!
        Me.lb_Such_Water.Location = New System.Drawing.Point(596, 385)
        Me.lb_Such_Water.Name = "lb_Such_Water"
        Me.lb_Such_Water.OverlapOptimize = True
        Me.lb_Such_Water.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.lb_Such_Water.Radius = 3
        Me.lb_Such_Water.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_Such_Water.Size = New System.Drawing.Size(68, 18)
        Me.lb_Such_Water.TabIndex = 774
        Me.lb_Such_Water.Text = "---"
        Me.lb_Such_Water.TextColor = System.Drawing.Color.Red
        Me.lb_Such_Water.TextColorDisable = System.Drawing.Color.Gray
        Me.lb_Such_Water.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.lb_Such_Water.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.lb_Such_Water.Wordwrap = False
        '
        'lb_such_Solar
        '
        Me.lb_such_Solar.BackGround = Me.inner_Main2
        Me.lb_such_Solar.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_such_Solar.BorderColor = System.Drawing.Color.Black
        Me.lb_such_Solar.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.lb_such_Solar.Font = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lb_such_Solar.ForeColor = System.Drawing.Color.Red
        Me.lb_such_Solar.LineSpacing = 0.0!
        Me.lb_such_Solar.Location = New System.Drawing.Point(596, 361)
        Me.lb_such_Solar.Name = "lb_such_Solar"
        Me.lb_such_Solar.OverlapOptimize = True
        Me.lb_such_Solar.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.lb_such_Solar.Radius = 3
        Me.lb_such_Solar.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_such_Solar.Size = New System.Drawing.Size(68, 18)
        Me.lb_such_Solar.TabIndex = 773
        Me.lb_such_Solar.Text = "---"
        Me.lb_such_Solar.TextColor = System.Drawing.Color.Red
        Me.lb_such_Solar.TextColorDisable = System.Drawing.Color.Gray
        Me.lb_such_Solar.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.lb_such_Solar.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.lb_such_Solar.Wordwrap = False
        '
        'lb_grow_Total_Water
        '
        Me.lb_grow_Total_Water.BackGround = Me.inner_Main2
        Me.lb_grow_Total_Water.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_grow_Total_Water.BorderColor = System.Drawing.Color.Black
        Me.lb_grow_Total_Water.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.lb_grow_Total_Water.Font = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lb_grow_Total_Water.ForeColor = System.Drawing.Color.Black
        Me.lb_grow_Total_Water.LineSpacing = 0.0!
        Me.lb_grow_Total_Water.Location = New System.Drawing.Point(435, 386)
        Me.lb_grow_Total_Water.Name = "lb_grow_Total_Water"
        Me.lb_grow_Total_Water.OverlapOptimize = True
        Me.lb_grow_Total_Water.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.lb_grow_Total_Water.Radius = 3
        Me.lb_grow_Total_Water.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_grow_Total_Water.Size = New System.Drawing.Size(75, 16)
        Me.lb_grow_Total_Water.TabIndex = 768
        Me.lb_grow_Total_Water.Text = "1000000"
        Me.lb_grow_Total_Water.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.lb_grow_Total_Water.TextColorDisable = System.Drawing.Color.Gray
        Me.lb_grow_Total_Water.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.lb_grow_Total_Water.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.lb_grow_Total_Water.Wordwrap = False
        '
        'date_Such
        '
        Me.date_Such.CalendarFont = New System.Drawing.Font("Tahoma", 11.0!, System.Drawing.FontStyle.Regular)
        Me.date_Such.CustomFormat = "yyyy년MM월dd일"
        Me.date_Such.Font = New System.Drawing.Font("맑은 고딕", 11.0!, System.Drawing.FontStyle.Regular)
        Me.date_Such.Location = New System.Drawing.Point(542, 306)
        Me.date_Such.Name = "date_Such"
        Me.date_Such.Size = New System.Drawing.Size(150, 27)
        Me.date_Such.TabIndex = 41
        Me.date_Such.Value = New Date(2021, 3, 11, 0, 0, 0, 0)
        '
        'lb_grow_Solar
        '
        Me.lb_grow_Solar.BackGround = Me.inner_Main2
        Me.lb_grow_Solar.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_grow_Solar.BorderColor = System.Drawing.Color.Black
        Me.lb_grow_Solar.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.lb_grow_Solar.Font = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lb_grow_Solar.ForeColor = System.Drawing.Color.Black
        Me.lb_grow_Solar.LineSpacing = 0.0!
        Me.lb_grow_Solar.Location = New System.Drawing.Point(436, 362)
        Me.lb_grow_Solar.Name = "lb_grow_Solar"
        Me.lb_grow_Solar.OverlapOptimize = True
        Me.lb_grow_Solar.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.lb_grow_Solar.Radius = 3
        Me.lb_grow_Solar.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_grow_Solar.Size = New System.Drawing.Size(75, 16)
        Me.lb_grow_Solar.TabIndex = 767
        Me.lb_grow_Solar.Text = "999"
        Me.lb_grow_Solar.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.lb_grow_Solar.TextColorDisable = System.Drawing.Color.Gray
        Me.lb_grow_Solar.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.lb_grow_Solar.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.lb_grow_Solar.Wordwrap = False
        '
        'lb_grow_E
        '
        Me.lb_grow_E.BackGround = Me.inner_Main2
        Me.lb_grow_E.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_grow_E.BorderColor = System.Drawing.Color.Black
        Me.lb_grow_E.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.lb_grow_E.Font = New System.Drawing.Font("Arial", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lb_grow_E.ForeColor = System.Drawing.Color.Black
        Me.lb_grow_E.LineSpacing = 0.0!
        Me.lb_grow_E.Location = New System.Drawing.Point(485, 333)
        Me.lb_grow_E.Name = "lb_grow_E"
        Me.lb_grow_E.OverlapOptimize = True
        Me.lb_grow_E.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.lb_grow_E.Radius = 3
        Me.lb_grow_E.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_grow_E.Size = New System.Drawing.Size(24, 16)
        Me.lb_grow_E.TabIndex = 766
        Me.lb_grow_E.Text = "999"
        Me.lb_grow_E.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.lb_grow_E.TextColorDisable = System.Drawing.Color.Gray
        Me.lb_grow_E.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.lb_grow_E.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.lb_grow_E.Wordwrap = False
        '
        'lb_grow_S
        '
        Me.lb_grow_S.BackGround = Me.inner_Main2
        Me.lb_grow_S.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_grow_S.BorderColor = System.Drawing.Color.Black
        Me.lb_grow_S.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.lb_grow_S.Font = New System.Drawing.Font("Arial", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lb_grow_S.ForeColor = System.Drawing.Color.Black
        Me.lb_grow_S.LineSpacing = 0.0!
        Me.lb_grow_S.Location = New System.Drawing.Point(405, 333)
        Me.lb_grow_S.Name = "lb_grow_S"
        Me.lb_grow_S.OverlapOptimize = True
        Me.lb_grow_S.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.lb_grow_S.Radius = 3
        Me.lb_grow_S.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_grow_S.Size = New System.Drawing.Size(24, 16)
        Me.lb_grow_S.TabIndex = 765
        Me.lb_grow_S.Text = "999"
        Me.lb_grow_S.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.lb_grow_S.TextColorDisable = System.Drawing.Color.Gray
        Me.lb_grow_S.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.lb_grow_S.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.lb_grow_S.Wordwrap = False
        '
        'lb_grow_E_D
        '
        Me.lb_grow_E_D.BackGround = Me.inner_Main2
        Me.lb_grow_E_D.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_grow_E_D.BorderColor = System.Drawing.Color.Black
        Me.lb_grow_E_D.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.lb_grow_E_D.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lb_grow_E_D.ForeColor = System.Drawing.Color.Black
        Me.lb_grow_E_D.LineSpacing = 0.0!
        Me.lb_grow_E_D.Location = New System.Drawing.Point(492, 309)
        Me.lb_grow_E_D.Name = "lb_grow_E_D"
        Me.lb_grow_E_D.OverlapOptimize = True
        Me.lb_grow_E_D.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.lb_grow_E_D.Radius = 3
        Me.lb_grow_E_D.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_grow_E_D.Size = New System.Drawing.Size(20, 16)
        Me.lb_grow_E_D.TabIndex = 764
        Me.lb_grow_E_D.Text = "30"
        Me.lb_grow_E_D.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.lb_grow_E_D.TextColorDisable = System.Drawing.Color.Gray
        Me.lb_grow_E_D.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.lb_grow_E_D.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.lb_grow_E_D.Wordwrap = False
        '
        'lb_grow_E_M
        '
        Me.lb_grow_E_M.BackGround = Me.inner_Main2
        Me.lb_grow_E_M.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_grow_E_M.BorderColor = System.Drawing.Color.Black
        Me.lb_grow_E_M.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.lb_grow_E_M.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lb_grow_E_M.ForeColor = System.Drawing.Color.Black
        Me.lb_grow_E_M.LineSpacing = 0.0!
        Me.lb_grow_E_M.Location = New System.Drawing.Point(459, 309)
        Me.lb_grow_E_M.Name = "lb_grow_E_M"
        Me.lb_grow_E_M.OverlapOptimize = True
        Me.lb_grow_E_M.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.lb_grow_E_M.Radius = 3
        Me.lb_grow_E_M.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_grow_E_M.Size = New System.Drawing.Size(20, 16)
        Me.lb_grow_E_M.TabIndex = 763
        Me.lb_grow_E_M.Text = "12"
        Me.lb_grow_E_M.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.lb_grow_E_M.TextColorDisable = System.Drawing.Color.Gray
        Me.lb_grow_E_M.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.lb_grow_E_M.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.lb_grow_E_M.Wordwrap = False
        '
        'lb_grow_E_Y
        '
        Me.lb_grow_E_Y.BackGround = Me.inner_Main2
        Me.lb_grow_E_Y.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_grow_E_Y.BorderColor = System.Drawing.Color.Black
        Me.lb_grow_E_Y.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.lb_grow_E_Y.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lb_grow_E_Y.ForeColor = System.Drawing.Color.Black
        Me.lb_grow_E_Y.LineSpacing = 0.0!
        Me.lb_grow_E_Y.Location = New System.Drawing.Point(405, 309)
        Me.lb_grow_E_Y.Name = "lb_grow_E_Y"
        Me.lb_grow_E_Y.OverlapOptimize = True
        Me.lb_grow_E_Y.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.lb_grow_E_Y.Radius = 3
        Me.lb_grow_E_Y.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_grow_E_Y.Size = New System.Drawing.Size(42, 16)
        Me.lb_grow_E_Y.TabIndex = 762
        Me.lb_grow_E_Y.Text = "2021"
        Me.lb_grow_E_Y.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.lb_grow_E_Y.TextColorDisable = System.Drawing.Color.Gray
        Me.lb_grow_E_Y.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.lb_grow_E_Y.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.lb_grow_E_Y.Wordwrap = False
        '
        'lb_grow_S_D
        '
        Me.lb_grow_S_D.BackGround = Me.inner_Main2
        Me.lb_grow_S_D.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_grow_S_D.BorderColor = System.Drawing.Color.Black
        Me.lb_grow_S_D.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.lb_grow_S_D.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lb_grow_S_D.ForeColor = System.Drawing.Color.Black
        Me.lb_grow_S_D.LineSpacing = 0.0!
        Me.lb_grow_S_D.Location = New System.Drawing.Point(492, 285)
        Me.lb_grow_S_D.Name = "lb_grow_S_D"
        Me.lb_grow_S_D.OverlapOptimize = True
        Me.lb_grow_S_D.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.lb_grow_S_D.Radius = 3
        Me.lb_grow_S_D.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_grow_S_D.Size = New System.Drawing.Size(20, 16)
        Me.lb_grow_S_D.TabIndex = 761
        Me.lb_grow_S_D.Text = "30"
        Me.lb_grow_S_D.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.lb_grow_S_D.TextColorDisable = System.Drawing.Color.Gray
        Me.lb_grow_S_D.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.lb_grow_S_D.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.lb_grow_S_D.Wordwrap = False
        '
        'lb_grow_S_M
        '
        Me.lb_grow_S_M.BackGround = Me.inner_Main2
        Me.lb_grow_S_M.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_grow_S_M.BorderColor = System.Drawing.Color.Black
        Me.lb_grow_S_M.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.lb_grow_S_M.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lb_grow_S_M.ForeColor = System.Drawing.Color.Black
        Me.lb_grow_S_M.LineSpacing = 0.0!
        Me.lb_grow_S_M.Location = New System.Drawing.Point(459, 285)
        Me.lb_grow_S_M.Name = "lb_grow_S_M"
        Me.lb_grow_S_M.OverlapOptimize = True
        Me.lb_grow_S_M.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.lb_grow_S_M.Radius = 3
        Me.lb_grow_S_M.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_grow_S_M.Size = New System.Drawing.Size(20, 16)
        Me.lb_grow_S_M.TabIndex = 760
        Me.lb_grow_S_M.Text = "12"
        Me.lb_grow_S_M.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.lb_grow_S_M.TextColorDisable = System.Drawing.Color.Gray
        Me.lb_grow_S_M.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.lb_grow_S_M.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.lb_grow_S_M.Wordwrap = False
        '
        'lb_grow_S_Y
        '
        Me.lb_grow_S_Y.BackGround = Me.inner_Main2
        Me.lb_grow_S_Y.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_grow_S_Y.BorderColor = System.Drawing.Color.Black
        Me.lb_grow_S_Y.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.lb_grow_S_Y.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lb_grow_S_Y.ForeColor = System.Drawing.Color.Black
        Me.lb_grow_S_Y.LineSpacing = 0.0!
        Me.lb_grow_S_Y.Location = New System.Drawing.Point(405, 285)
        Me.lb_grow_S_Y.Name = "lb_grow_S_Y"
        Me.lb_grow_S_Y.OverlapOptimize = True
        Me.lb_grow_S_Y.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.lb_grow_S_Y.Radius = 3
        Me.lb_grow_S_Y.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_grow_S_Y.Size = New System.Drawing.Size(42, 16)
        Me.lb_grow_S_Y.TabIndex = 759
        Me.lb_grow_S_Y.Text = "2021"
        Me.lb_grow_S_Y.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.lb_grow_S_Y.TextColorDisable = System.Drawing.Color.Gray
        Me.lb_grow_S_Y.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.lb_grow_S_Y.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.lb_grow_S_Y.Wordwrap = False
        '
        'label_t_Solar2
        '
        Me.label_t_Solar2.BackGround = Me.inner_Main2
        Me.label_t_Solar2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_t_Solar2.BorderColor = System.Drawing.Color.Black
        Me.label_t_Solar2.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_t_Solar2.Font = New System.Drawing.Font("Arial", 10.0!, System.Drawing.FontStyle.Bold)
        Me.label_t_Solar2.ForeColor = System.Drawing.Color.DarkOrange
        Me.label_t_Solar2.LineSpacing = 0.0!
        Me.label_t_Solar2.Location = New System.Drawing.Point(129, 186)
        Me.label_t_Solar2.Name = "label_t_Solar2"
        Me.label_t_Solar2.OverlapOptimize = True
        Me.label_t_Solar2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_t_Solar2.Radius = 3
        Me.label_t_Solar2.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_t_Solar2.Size = New System.Drawing.Size(52, 28)
        Me.label_t_Solar2.TabIndex = 758
        Me.label_t_Solar2.Text = "295.5"
        Me.label_t_Solar2.TextColor = System.Drawing.Color.OrangeRed
        Me.label_t_Solar2.TextColorDisable = System.Drawing.Color.Gray
        Me.label_t_Solar2.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_t_Solar2.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_t_Solar2.Wordwrap = False
        '
        'label_todaySuppy2
        '
        Me.label_todaySuppy2.BackGround = Me.inner_Main2
        Me.label_todaySuppy2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_todaySuppy2.BorderColor = System.Drawing.Color.Black
        Me.label_todaySuppy2.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_todaySuppy2.Font = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.label_todaySuppy2.ForeColor = System.Drawing.Color.Blue
        Me.label_todaySuppy2.LineSpacing = 0.0!
        Me.label_todaySuppy2.Location = New System.Drawing.Point(612, 106)
        Me.label_todaySuppy2.Name = "label_todaySuppy2"
        Me.label_todaySuppy2.OverlapOptimize = True
        Me.label_todaySuppy2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_todaySuppy2.Radius = 3
        Me.label_todaySuppy2.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_todaySuppy2.Size = New System.Drawing.Size(48, 24)
        Me.label_todaySuppy2.TabIndex = 757
        Me.label_todaySuppy2.Text = "60"
        Me.label_todaySuppy2.TextColor = System.Drawing.Color.OrangeRed
        Me.label_todaySuppy2.TextColorDisable = System.Drawing.Color.Gray
        Me.label_todaySuppy2.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_todaySuppy2.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_todaySuppy2.Wordwrap = False
        '
        'label_wegihtSenserValue_A
        '
        Me.label_wegihtSenserValue_A.BackGround = Me.inner_Main2
        Me.label_wegihtSenserValue_A.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_wegihtSenserValue_A.BorderColor = System.Drawing.Color.Black
        Me.label_wegihtSenserValue_A.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_wegihtSenserValue_A.Font = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.label_wegihtSenserValue_A.ForeColor = System.Drawing.Color.DarkRed
        Me.label_wegihtSenserValue_A.LineSpacing = 0.0!
        Me.label_wegihtSenserValue_A.Location = New System.Drawing.Point(96, 357)
        Me.label_wegihtSenserValue_A.Name = "label_wegihtSenserValue_A"
        Me.label_wegihtSenserValue_A.OverlapOptimize = True
        Me.label_wegihtSenserValue_A.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_wegihtSenserValue_A.Radius = 3
        Me.label_wegihtSenserValue_A.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_wegihtSenserValue_A.Size = New System.Drawing.Size(64, 16)
        Me.label_wegihtSenserValue_A.TabIndex = 755
        Me.label_wegihtSenserValue_A.Text = "40.3"
        Me.label_wegihtSenserValue_A.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_wegihtSenserValue_A.TextColorDisable = System.Drawing.Color.Gray
        Me.label_wegihtSenserValue_A.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_wegihtSenserValue_A.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_wegihtSenserValue_A.Wordwrap = False
        '
        'label_Out_Water_A
        '
        Me.label_Out_Water_A.BackGround = Me.inner_Main2
        Me.label_Out_Water_A.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Out_Water_A.BorderColor = System.Drawing.Color.Black
        Me.label_Out_Water_A.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_Out_Water_A.Font = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.label_Out_Water_A.ForeColor = System.Drawing.Color.Black
        Me.label_Out_Water_A.LineSpacing = 0.0!
        Me.label_Out_Water_A.Location = New System.Drawing.Point(270, 356)
        Me.label_Out_Water_A.Name = "label_Out_Water_A"
        Me.label_Out_Water_A.OverlapOptimize = True
        Me.label_Out_Water_A.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_Out_Water_A.Radius = 3
        Me.label_Out_Water_A.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Out_Water_A.Size = New System.Drawing.Size(50, 17)
        Me.label_Out_Water_A.TabIndex = 747
        Me.label_Out_Water_A.Text = "50"
        Me.label_Out_Water_A.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_Out_Water_A.TextColorDisable = System.Drawing.Color.Gray
        Me.label_Out_Water_A.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_Out_Water_A.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_Out_Water_A.Wordwrap = False
        '
        'label_Out_PH_A
        '
        Me.label_Out_PH_A.BackGround = Me.inner_Main2
        Me.label_Out_PH_A.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Out_PH_A.BorderColor = System.Drawing.Color.Black
        Me.label_Out_PH_A.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_Out_PH_A.Font = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.label_Out_PH_A.ForeColor = System.Drawing.Color.Black
        Me.label_Out_PH_A.LineSpacing = 0.0!
        Me.label_Out_PH_A.Location = New System.Drawing.Point(270, 312)
        Me.label_Out_PH_A.Name = "label_Out_PH_A"
        Me.label_Out_PH_A.OverlapOptimize = True
        Me.label_Out_PH_A.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_Out_PH_A.Radius = 3
        Me.label_Out_PH_A.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Out_PH_A.Size = New System.Drawing.Size(62, 18)
        Me.label_Out_PH_A.TabIndex = 746
        Me.label_Out_PH_A.Text = "3.82"
        Me.label_Out_PH_A.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_Out_PH_A.TextColorDisable = System.Drawing.Color.Gray
        Me.label_Out_PH_A.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_Out_PH_A.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_Out_PH_A.Wordwrap = False
        '
        'label_Out_EC_A
        '
        Me.label_Out_EC_A.BackGround = Me.inner_Main2
        Me.label_Out_EC_A.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Out_EC_A.BorderColor = System.Drawing.Color.Black
        Me.label_Out_EC_A.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_Out_EC_A.Font = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.label_Out_EC_A.ForeColor = System.Drawing.Color.Black
        Me.label_Out_EC_A.LineSpacing = 0.0!
        Me.label_Out_EC_A.Location = New System.Drawing.Point(196, 311)
        Me.label_Out_EC_A.Name = "label_Out_EC_A"
        Me.label_Out_EC_A.OverlapOptimize = True
        Me.label_Out_EC_A.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_Out_EC_A.Radius = 3
        Me.label_Out_EC_A.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Out_EC_A.Size = New System.Drawing.Size(36, 18)
        Me.label_Out_EC_A.TabIndex = 745
        Me.label_Out_EC_A.Text = "1.21"
        Me.label_Out_EC_A.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_Out_EC_A.TextColorDisable = System.Drawing.Color.Gray
        Me.label_Out_EC_A.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_Out_EC_A.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_Out_EC_A.Wordwrap = False
        '
        'label_Moisture_A
        '
        Me.label_Moisture_A.BackGround = Me.inner_Main2
        Me.label_Moisture_A.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Moisture_A.BorderColor = System.Drawing.Color.Black
        Me.label_Moisture_A.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_Moisture_A.Font = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.label_Moisture_A.ForeColor = System.Drawing.Color.Black
        Me.label_Moisture_A.LineSpacing = 0.0!
        Me.label_Moisture_A.Location = New System.Drawing.Point(97, 312)
        Me.label_Moisture_A.Name = "label_Moisture_A"
        Me.label_Moisture_A.OverlapOptimize = True
        Me.label_Moisture_A.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_Moisture_A.Radius = 3
        Me.label_Moisture_A.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Moisture_A.Size = New System.Drawing.Size(40, 18)
        Me.label_Moisture_A.TabIndex = 744
        Me.label_Moisture_A.Text = "30"
        Me.label_Moisture_A.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_Moisture_A.TextColorDisable = System.Drawing.Color.Gray
        Me.label_Moisture_A.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_Moisture_A.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_Moisture_A.Wordwrap = False
        '
        'label_Medium_Temp_A
        '
        Me.label_Medium_Temp_A.BackGround = Me.inner_Main2
        Me.label_Medium_Temp_A.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Medium_Temp_A.BorderColor = System.Drawing.Color.Black
        Me.label_Medium_Temp_A.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_Medium_Temp_A.Font = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.label_Medium_Temp_A.ForeColor = System.Drawing.Color.Black
        Me.label_Medium_Temp_A.LineSpacing = 0.0!
        Me.label_Medium_Temp_A.Location = New System.Drawing.Point(23, 312)
        Me.label_Medium_Temp_A.Name = "label_Medium_Temp_A"
        Me.label_Medium_Temp_A.OverlapOptimize = True
        Me.label_Medium_Temp_A.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_Medium_Temp_A.Radius = 3
        Me.label_Medium_Temp_A.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Medium_Temp_A.Size = New System.Drawing.Size(49, 17)
        Me.label_Medium_Temp_A.TabIndex = 743
        Me.label_Medium_Temp_A.Text = "21.1"
        Me.label_Medium_Temp_A.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_Medium_Temp_A.TextColorDisable = System.Drawing.Color.Gray
        Me.label_Medium_Temp_A.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_Medium_Temp_A.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_Medium_Temp_A.Wordwrap = False
        '
        'label_Co2_A
        '
        Me.label_Co2_A.BackGround = Me.inner_Main2
        Me.label_Co2_A.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Co2_A.BorderColor = System.Drawing.Color.Black
        Me.label_Co2_A.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_Co2_A.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.label_Co2_A.ForeColor = System.Drawing.Color.Blue
        Me.label_Co2_A.LineSpacing = 0.0!
        Me.label_Co2_A.Location = New System.Drawing.Point(255, 172)
        Me.label_Co2_A.Name = "label_Co2_A"
        Me.label_Co2_A.OverlapOptimize = True
        Me.label_Co2_A.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_Co2_A.Radius = 3
        Me.label_Co2_A.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Co2_A.Size = New System.Drawing.Size(60, 42)
        Me.label_Co2_A.TabIndex = 742
        Me.label_Co2_A.Text = "1500"
        Me.label_Co2_A.TextColor = System.Drawing.Color.Black
        Me.label_Co2_A.TextColorDisable = System.Drawing.Color.Gray
        Me.label_Co2_A.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_Co2_A.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_Co2_A.Wordwrap = False
        '
        'label_humidity_A
        '
        Me.label_humidity_A.BackGround = Me.inner_Main2
        Me.label_humidity_A.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_humidity_A.BorderColor = System.Drawing.Color.Black
        Me.label_humidity_A.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_humidity_A.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.label_humidity_A.ForeColor = System.Drawing.Color.Lime
        Me.label_humidity_A.LineSpacing = 0.0!
        Me.label_humidity_A.Location = New System.Drawing.Point(255, 122)
        Me.label_humidity_A.Name = "label_humidity_A"
        Me.label_humidity_A.OverlapOptimize = True
        Me.label_humidity_A.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_humidity_A.Radius = 3
        Me.label_humidity_A.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_humidity_A.Size = New System.Drawing.Size(65, 42)
        Me.label_humidity_A.TabIndex = 741
        Me.label_humidity_A.Text = "50"
        Me.label_humidity_A.TextColor = System.Drawing.Color.Black
        Me.label_humidity_A.TextColorDisable = System.Drawing.Color.Gray
        Me.label_humidity_A.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_humidity_A.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_humidity_A.Wordwrap = False
        '
        'label_temperature_A
        '
        Me.label_temperature_A.BackGround = Me.inner_Main2
        Me.label_temperature_A.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_temperature_A.BorderColor = System.Drawing.Color.Black
        Me.label_temperature_A.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_temperature_A.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.label_temperature_A.ForeColor = System.Drawing.Color.Red
        Me.label_temperature_A.LineSpacing = 0.0!
        Me.label_temperature_A.Location = New System.Drawing.Point(255, 74)
        Me.label_temperature_A.Name = "label_temperature_A"
        Me.label_temperature_A.OverlapOptimize = True
        Me.label_temperature_A.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_temperature_A.Radius = 3
        Me.label_temperature_A.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_temperature_A.Size = New System.Drawing.Size(65, 42)
        Me.label_temperature_A.TabIndex = 740
        Me.label_temperature_A.Text = "21.1"
        Me.label_temperature_A.TextColor = System.Drawing.Color.Black
        Me.label_temperature_A.TextColorDisable = System.Drawing.Color.Gray
        Me.label_temperature_A.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_temperature_A.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_temperature_A.Wordwrap = False
        '
        'lb_End_Cycle
        '
        Me.lb_End_Cycle.BackGround = Me.inner_Main2
        Me.lb_End_Cycle.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_End_Cycle.BorderColor = System.Drawing.Color.Black
        Me.lb_End_Cycle.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.lb_End_Cycle.Font = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lb_End_Cycle.ForeColor = System.Drawing.Color.Blue
        Me.lb_End_Cycle.LineSpacing = 0.0!
        Me.lb_End_Cycle.Location = New System.Drawing.Point(429, 191)
        Me.lb_End_Cycle.Name = "lb_End_Cycle"
        Me.lb_End_Cycle.OverlapOptimize = True
        Me.lb_End_Cycle.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.lb_End_Cycle.Radius = 3
        Me.lb_End_Cycle.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_End_Cycle.Size = New System.Drawing.Size(50, 23)
        Me.lb_End_Cycle.TabIndex = 739
        Me.lb_End_Cycle.Text = "10000"
        Me.lb_End_Cycle.TextColor = System.Drawing.Color.OrangeRed
        Me.lb_End_Cycle.TextColorDisable = System.Drawing.Color.Gray
        Me.lb_End_Cycle.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.lb_End_Cycle.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.lb_End_Cycle.Wordwrap = False
        '
        'lb_Total_Water_1day
        '
        Me.lb_Total_Water_1day.BackGround = Me.inner_Main2
        Me.lb_Total_Water_1day.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_Total_Water_1day.BorderColor = System.Drawing.Color.Black
        Me.lb_Total_Water_1day.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.lb_Total_Water_1day.Font = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lb_Total_Water_1day.ForeColor = System.Drawing.Color.Blue
        Me.lb_Total_Water_1day.LineSpacing = 0.0!
        Me.lb_Total_Water_1day.Location = New System.Drawing.Point(613, 162)
        Me.lb_Total_Water_1day.Name = "lb_Total_Water_1day"
        Me.lb_Total_Water_1day.OverlapOptimize = True
        Me.lb_Total_Water_1day.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.lb_Total_Water_1day.Radius = 3
        Me.lb_Total_Water_1day.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_Total_Water_1day.Size = New System.Drawing.Size(60, 24)
        Me.lb_Total_Water_1day.TabIndex = 738
        Me.lb_Total_Water_1day.Text = "-"
        Me.lb_Total_Water_1day.TextColor = System.Drawing.Color.Black
        Me.lb_Total_Water_1day.TextColorDisable = System.Drawing.Color.Gray
        Me.lb_Total_Water_1day.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.lb_Total_Water_1day.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.lb_Total_Water_1day.Wordwrap = False
        '
        'lb_Supply_Cycle
        '
        Me.lb_Supply_Cycle.BackGround = Me.inner_Main2
        Me.lb_Supply_Cycle.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_Supply_Cycle.BorderColor = System.Drawing.Color.Black
        Me.lb_Supply_Cycle.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.lb_Supply_Cycle.Font = New System.Drawing.Font("Arial", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lb_Supply_Cycle.ForeColor = System.Drawing.Color.Blue
        Me.lb_Supply_Cycle.LineSpacing = 0.0!
        Me.lb_Supply_Cycle.Location = New System.Drawing.Point(430, 164)
        Me.lb_Supply_Cycle.Name = "lb_Supply_Cycle"
        Me.lb_Supply_Cycle.OverlapOptimize = True
        Me.lb_Supply_Cycle.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.lb_Supply_Cycle.Radius = 3
        Me.lb_Supply_Cycle.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_Supply_Cycle.Size = New System.Drawing.Size(70, 22)
        Me.lb_Supply_Cycle.TabIndex = 737
        Me.lb_Supply_Cycle.Text = "매일운전"
        Me.lb_Supply_Cycle.TextColor = System.Drawing.Color.Black
        Me.lb_Supply_Cycle.TextColorDisable = System.Drawing.Color.Gray
        Me.lb_Supply_Cycle.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.lb_Supply_Cycle.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.lb_Supply_Cycle.Wordwrap = False
        '
        'label_todaySuppy
        '
        Me.label_todaySuppy.BackGround = Me.inner_Main2
        Me.label_todaySuppy.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_todaySuppy.BorderColor = System.Drawing.Color.Black
        Me.label_todaySuppy.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_todaySuppy.Font = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.label_todaySuppy.ForeColor = System.Drawing.Color.Blue
        Me.label_todaySuppy.LineSpacing = 0.0!
        Me.label_todaySuppy.Location = New System.Drawing.Point(612, 75)
        Me.label_todaySuppy.Name = "label_todaySuppy"
        Me.label_todaySuppy.OverlapOptimize = True
        Me.label_todaySuppy.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_todaySuppy.Radius = 3
        Me.label_todaySuppy.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_todaySuppy.Size = New System.Drawing.Size(48, 24)
        Me.label_todaySuppy.TabIndex = 736
        Me.label_todaySuppy.Text = "60"
        Me.label_todaySuppy.TextColor = System.Drawing.Color.OrangeRed
        Me.label_todaySuppy.TextColorDisable = System.Drawing.Color.Gray
        Me.label_todaySuppy.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_todaySuppy.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_todaySuppy.Wordwrap = False
        '
        'lb_Total_Water_today
        '
        Me.lb_Total_Water_today.BackGround = Me.inner_Main2
        Me.lb_Total_Water_today.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_Total_Water_today.BorderColor = System.Drawing.Color.Black
        Me.lb_Total_Water_today.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.lb_Total_Water_today.Font = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lb_Total_Water_today.ForeColor = System.Drawing.Color.Blue
        Me.lb_Total_Water_today.LineSpacing = 0.0!
        Me.lb_Total_Water_today.Location = New System.Drawing.Point(613, 135)
        Me.lb_Total_Water_today.Name = "lb_Total_Water_today"
        Me.lb_Total_Water_today.OverlapOptimize = True
        Me.lb_Total_Water_today.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.lb_Total_Water_today.Radius = 3
        Me.lb_Total_Water_today.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_Total_Water_today.Size = New System.Drawing.Size(60, 24)
        Me.lb_Total_Water_today.TabIndex = 735
        Me.lb_Total_Water_today.Text = "5000"
        Me.lb_Total_Water_today.TextColor = System.Drawing.Color.Black
        Me.lb_Total_Water_today.TextColorDisable = System.Drawing.Color.Gray
        Me.lb_Total_Water_today.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.lb_Total_Water_today.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.lb_Total_Water_today.Wordwrap = False
        '
        'lb_Total_Water_2day
        '
        Me.lb_Total_Water_2day.BackGround = Me.inner_Main2
        Me.lb_Total_Water_2day.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_Total_Water_2day.BorderColor = System.Drawing.Color.Black
        Me.lb_Total_Water_2day.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.lb_Total_Water_2day.Font = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lb_Total_Water_2day.ForeColor = System.Drawing.Color.Blue
        Me.lb_Total_Water_2day.LineSpacing = 0.0!
        Me.lb_Total_Water_2day.Location = New System.Drawing.Point(613, 191)
        Me.lb_Total_Water_2day.Name = "lb_Total_Water_2day"
        Me.lb_Total_Water_2day.OverlapOptimize = True
        Me.lb_Total_Water_2day.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.lb_Total_Water_2day.Radius = 3
        Me.lb_Total_Water_2day.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_Total_Water_2day.Size = New System.Drawing.Size(60, 24)
        Me.lb_Total_Water_2day.TabIndex = 734
        Me.lb_Total_Water_2day.Text = "-"
        Me.lb_Total_Water_2day.TextColor = System.Drawing.Color.Black
        Me.lb_Total_Water_2day.TextColorDisable = System.Drawing.Color.Gray
        Me.lb_Total_Water_2day.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.lb_Total_Water_2day.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.lb_Total_Water_2day.Wordwrap = False
        '
        'label_Server_Com
        '
        Me.label_Server_Com.BackGround = Me.inner_Main2
        Me.label_Server_Com.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Server_Com.BorderColor = System.Drawing.Color.Black
        Me.label_Server_Com.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_Server_Com.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_Server_Com.ForeColor = System.Drawing.Color.Blue
        Me.label_Server_Com.LineSpacing = 0.0!
        Me.label_Server_Com.Location = New System.Drawing.Point(430, 74)
        Me.label_Server_Com.Name = "label_Server_Com"
        Me.label_Server_Com.OverlapOptimize = True
        Me.label_Server_Com.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_Server_Com.Radius = 3
        Me.label_Server_Com.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Server_Com.Size = New System.Drawing.Size(70, 24)
        Me.label_Server_Com.TabIndex = 733
        Me.label_Server_Com.Text = "양호"
        Me.label_Server_Com.TextColor = System.Drawing.Color.Black
        Me.label_Server_Com.TextColorDisable = System.Drawing.Color.Gray
        Me.label_Server_Com.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_Server_Com.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_Server_Com.Wordwrap = False
        '
        'label_Com_status
        '
        Me.label_Com_status.BackGround = Me.inner_Main2
        Me.label_Com_status.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Com_status.BorderColor = System.Drawing.Color.Black
        Me.label_Com_status.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_Com_status.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_Com_status.ForeColor = System.Drawing.Color.Blue
        Me.label_Com_status.LineSpacing = 0.0!
        Me.label_Com_status.Location = New System.Drawing.Point(430, 104)
        Me.label_Com_status.Name = "label_Com_status"
        Me.label_Com_status.OverlapOptimize = True
        Me.label_Com_status.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_Com_status.Radius = 3
        Me.label_Com_status.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Com_status.Size = New System.Drawing.Size(70, 24)
        Me.label_Com_status.TabIndex = 732
        Me.label_Com_status.Text = "양호"
        Me.label_Com_status.TextColor = System.Drawing.Color.Black
        Me.label_Com_status.TextColorDisable = System.Drawing.Color.Gray
        Me.label_Com_status.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_Com_status.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_Com_status.Wordwrap = False
        '
        'label_d_Solar
        '
        Me.label_d_Solar.BackGround = Me.inner_Main2
        Me.label_d_Solar.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_d_Solar.BorderColor = System.Drawing.Color.Black
        Me.label_d_Solar.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_d_Solar.Font = New System.Drawing.Font("Arial", 14.0!, System.Drawing.FontStyle.Bold)
        Me.label_d_Solar.ForeColor = System.Drawing.Color.DarkOrange
        Me.label_d_Solar.LineSpacing = 0.0!
        Me.label_d_Solar.Location = New System.Drawing.Point(89, 112)
        Me.label_d_Solar.Name = "label_d_Solar"
        Me.label_d_Solar.OverlapOptimize = True
        Me.label_d_Solar.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_d_Solar.Radius = 3
        Me.label_d_Solar.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_d_Solar.Size = New System.Drawing.Size(70, 32)
        Me.label_d_Solar.TabIndex = 730
        Me.label_d_Solar.Text = "3.5"
        Me.label_d_Solar.TextColor = System.Drawing.Color.OrangeRed
        Me.label_d_Solar.TextColorDisable = System.Drawing.Color.Gray
        Me.label_d_Solar.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_d_Solar.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_d_Solar.Wordwrap = False
        '
        'label_t_Solar
        '
        Me.label_t_Solar.BackGround = Me.inner_Main2
        Me.label_t_Solar.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_t_Solar.BorderColor = System.Drawing.Color.Black
        Me.label_t_Solar.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_t_Solar.Font = New System.Drawing.Font("Arial", 10.0!, System.Drawing.FontStyle.Bold)
        Me.label_t_Solar.ForeColor = System.Drawing.Color.DarkOrange
        Me.label_t_Solar.LineSpacing = 0.0!
        Me.label_t_Solar.Location = New System.Drawing.Point(129, 150)
        Me.label_t_Solar.Name = "label_t_Solar"
        Me.label_t_Solar.OverlapOptimize = True
        Me.label_t_Solar.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_t_Solar.Radius = 3
        Me.label_t_Solar.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_t_Solar.Size = New System.Drawing.Size(52, 29)
        Me.label_t_Solar.TabIndex = 729
        Me.label_t_Solar.Text = "100000"
        Me.label_t_Solar.TextColor = System.Drawing.Color.OrangeRed
        Me.label_t_Solar.TextColorDisable = System.Drawing.Color.Gray
        Me.label_t_Solar.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_t_Solar.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_t_Solar.Wordwrap = False
        '
        'label_Solar
        '
        Me.label_Solar.BackGround = Me.inner_Main2
        Me.label_Solar.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Solar.BorderColor = System.Drawing.Color.Black
        Me.label_Solar.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_Solar.Font = New System.Drawing.Font("Arial", 14.0!, System.Drawing.FontStyle.Bold)
        Me.label_Solar.ForeColor = System.Drawing.Color.DarkOrange
        Me.label_Solar.LineSpacing = 0.0!
        Me.label_Solar.Location = New System.Drawing.Point(90, 74)
        Me.label_Solar.Name = "label_Solar"
        Me.label_Solar.OverlapOptimize = True
        Me.label_Solar.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_Solar.Radius = 3
        Me.label_Solar.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Solar.Size = New System.Drawing.Size(70, 32)
        Me.label_Solar.TabIndex = 728
        Me.label_Solar.Text = "1.3"
        Me.label_Solar.TextColor = System.Drawing.Color.OrangeRed
        Me.label_Solar.TextColorDisable = System.Drawing.Color.Gray
        Me.label_Solar.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_Solar.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_Solar.Wordwrap = False
        '
        'label_Version_M
        '
        Me.label_Version_M.BackGround = Me.inner_Main2
        Me.label_Version_M.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Version_M.BorderColor = System.Drawing.Color.Black
        Me.label_Version_M.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_Version_M.Font = New System.Drawing.Font("Arial", 13.5!, System.Drawing.FontStyle.Bold)
        Me.label_Version_M.ForeColor = System.Drawing.Color.White
        Me.label_Version_M.LineSpacing = 0.0!
        Me.label_Version_M.Location = New System.Drawing.Point(609, 6)
        Me.label_Version_M.Name = "label_Version_M"
        Me.label_Version_M.OverlapOptimize = True
        Me.label_Version_M.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_Version_M.Radius = 3
        Me.label_Version_M.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Version_M.Size = New System.Drawing.Size(83, 31)
        Me.label_Version_M.TabIndex = 727
        Me.label_Version_M.Text = "IM-1.0s"
        Me.label_Version_M.TextColor = System.Drawing.Color.White
        Me.label_Version_M.TextColorDisable = System.Drawing.Color.Gray
        Me.label_Version_M.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_Version_M.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_Version_M.Wordwrap = False
        '
        'label_Sunset_M
        '
        Me.label_Sunset_M.BackGround = Me.inner_Main2
        Me.label_Sunset_M.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Sunset_M.BorderColor = System.Drawing.Color.Black
        Me.label_Sunset_M.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_Sunset_M.Font = New System.Drawing.Font("Arial", 13.5!, System.Drawing.FontStyle.Bold)
        Me.label_Sunset_M.ForeColor = System.Drawing.Color.White
        Me.label_Sunset_M.LineSpacing = 0.0!
        Me.label_Sunset_M.Location = New System.Drawing.Point(498, 9)
        Me.label_Sunset_M.Name = "label_Sunset_M"
        Me.label_Sunset_M.OverlapOptimize = True
        Me.label_Sunset_M.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_Sunset_M.Radius = 3
        Me.label_Sunset_M.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Sunset_M.Size = New System.Drawing.Size(64, 23)
        Me.label_Sunset_M.TabIndex = 726
        Me.label_Sunset_M.Text = "18:03"
        Me.label_Sunset_M.TextColor = System.Drawing.Color.White
        Me.label_Sunset_M.TextColorDisable = System.Drawing.Color.Gray
        Me.label_Sunset_M.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_Sunset_M.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_Sunset_M.Wordwrap = False
        '
        'label_Time_M
        '
        Me.label_Time_M.BackGround = Me.inner_Main2
        Me.label_Time_M.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Time_M.BorderColor = System.Drawing.Color.Black
        Me.label_Time_M.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_Time_M.Font = New System.Drawing.Font("Arial", 13.5!, System.Drawing.FontStyle.Bold)
        Me.label_Time_M.ForeColor = System.Drawing.Color.Black
        Me.label_Time_M.LineSpacing = 0.0!
        Me.label_Time_M.Location = New System.Drawing.Point(78, 9)
        Me.label_Time_M.Name = "label_Time_M"
        Me.label_Time_M.OverlapOptimize = True
        Me.label_Time_M.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_Time_M.Radius = 3
        Me.label_Time_M.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Time_M.Size = New System.Drawing.Size(211, 23)
        Me.label_Time_M.TabIndex = 724
        Me.label_Time_M.Text = "2017. 11. 07 08:35:35"
        Me.label_Time_M.TextColor = System.Drawing.Color.Black
        Me.label_Time_M.TextColorDisable = System.Drawing.Color.Gray
        Me.label_Time_M.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_Time_M.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_Time_M.Wordwrap = False
        '
        'label_Sunrise_M
        '
        Me.label_Sunrise_M.BackGround = Me.inner_Main2
        Me.label_Sunrise_M.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Sunrise_M.BorderColor = System.Drawing.Color.Black
        Me.label_Sunrise_M.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_Sunrise_M.Font = New System.Drawing.Font("Arial", 13.5!, System.Drawing.FontStyle.Bold)
        Me.label_Sunrise_M.ForeColor = System.Drawing.Color.White
        Me.label_Sunrise_M.LineSpacing = 0.0!
        Me.label_Sunrise_M.Location = New System.Drawing.Point(361, 9)
        Me.label_Sunrise_M.Name = "label_Sunrise_M"
        Me.label_Sunrise_M.OverlapOptimize = True
        Me.label_Sunrise_M.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_Sunrise_M.Radius = 3
        Me.label_Sunrise_M.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Sunrise_M.Size = New System.Drawing.Size(64, 23)
        Me.label_Sunrise_M.TabIndex = 725
        Me.label_Sunrise_M.Text = "13:35"
        Me.label_Sunrise_M.TextColor = System.Drawing.Color.White
        Me.label_Sunrise_M.TextColorDisable = System.Drawing.Color.Gray
        Me.label_Sunrise_M.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_Sunrise_M.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_Sunrise_M.Wordwrap = False
        '
        'btn_Off2
        '
        Me.btn_Off2.BackGround = Me.inner_Main2
        Me.btn_Off2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_Off2.BorderColor = System.Drawing.Color.Black
        Me.btn_Off2.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.btn_Off2.LineSpacing = 0.0!
        Me.btn_Off2.Location = New System.Drawing.Point(701, 408)
        Me.btn_Off2.Name = "btn_Off2"
        Me.btn_Off2.OverlapOptimize = True
        Me.btn_Off2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.btn_Off2.Radius = 3
        Me.btn_Off2.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_Off2.Size = New System.Drawing.Size(89, 65)
        Me.btn_Off2.TabIndex = 723
        Me.btn_Off2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_Off2.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_Off2.TextHAlign = SmartX.SmartLabel.TextHorAlign.Left
        Me.btn_Off2.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.btn_Off2.Wordwrap = False
        '
        'btn_ViewData2
        '
        Me.btn_ViewData2.BackGround = Me.inner_Main2
        Me.btn_ViewData2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_ViewData2.BorderColor = System.Drawing.Color.Black
        Me.btn_ViewData2.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.btn_ViewData2.LineSpacing = 0.0!
        Me.btn_ViewData2.Location = New System.Drawing.Point(700, 59)
        Me.btn_ViewData2.Name = "btn_ViewData2"
        Me.btn_ViewData2.OverlapOptimize = True
        Me.btn_ViewData2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.btn_ViewData2.Radius = 3
        Me.btn_ViewData2.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_ViewData2.Size = New System.Drawing.Size(89, 65)
        Me.btn_ViewData2.TabIndex = 719
        Me.btn_ViewData2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_ViewData2.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_ViewData2.TextHAlign = SmartX.SmartLabel.TextHorAlign.Left
        Me.btn_ViewData2.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.btn_ViewData2.Wordwrap = False
        '
        'btn_DrivingMonitor2
        '
        Me.btn_DrivingMonitor2.BackGround = Me.inner_Main2
        Me.btn_DrivingMonitor2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_DrivingMonitor2.BorderColor = System.Drawing.Color.Black
        Me.btn_DrivingMonitor2.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.btn_DrivingMonitor2.LineSpacing = 0.0!
        Me.btn_DrivingMonitor2.Location = New System.Drawing.Point(700, 268)
        Me.btn_DrivingMonitor2.Name = "btn_DrivingMonitor2"
        Me.btn_DrivingMonitor2.OverlapOptimize = True
        Me.btn_DrivingMonitor2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.btn_DrivingMonitor2.Radius = 3
        Me.btn_DrivingMonitor2.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_DrivingMonitor2.Size = New System.Drawing.Size(89, 65)
        Me.btn_DrivingMonitor2.TabIndex = 722
        Me.btn_DrivingMonitor2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_DrivingMonitor2.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_DrivingMonitor2.TextHAlign = SmartX.SmartLabel.TextHorAlign.Left
        Me.btn_DrivingMonitor2.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.btn_DrivingMonitor2.Wordwrap = False
        '
        'btn_Setting2
        '
        Me.btn_Setting2.BackGround = Me.inner_Main2
        Me.btn_Setting2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_Setting2.BorderColor = System.Drawing.Color.Black
        Me.btn_Setting2.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.btn_Setting2.LineSpacing = 0.0!
        Me.btn_Setting2.Location = New System.Drawing.Point(700, 128)
        Me.btn_Setting2.Name = "btn_Setting2"
        Me.btn_Setting2.OverlapOptimize = True
        Me.btn_Setting2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.btn_Setting2.Radius = 3
        Me.btn_Setting2.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_Setting2.Size = New System.Drawing.Size(89, 65)
        Me.btn_Setting2.TabIndex = 720
        Me.btn_Setting2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_Setting2.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_Setting2.TextHAlign = SmartX.SmartLabel.TextHorAlign.Left
        Me.btn_Setting2.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.btn_Setting2.Wordwrap = False
        '
        'btn_DrivingSetting2
        '
        Me.btn_DrivingSetting2.BackGround = Me.inner_Main2
        Me.btn_DrivingSetting2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_DrivingSetting2.BorderColor = System.Drawing.Color.Black
        Me.btn_DrivingSetting2.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.btn_DrivingSetting2.LineSpacing = 0.0!
        Me.btn_DrivingSetting2.Location = New System.Drawing.Point(700, 198)
        Me.btn_DrivingSetting2.Name = "btn_DrivingSetting2"
        Me.btn_DrivingSetting2.OverlapOptimize = True
        Me.btn_DrivingSetting2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.btn_DrivingSetting2.Radius = 3
        Me.btn_DrivingSetting2.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_DrivingSetting2.Size = New System.Drawing.Size(89, 65)
        Me.btn_DrivingSetting2.TabIndex = 721
        Me.btn_DrivingSetting2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_DrivingSetting2.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_DrivingSetting2.TextHAlign = SmartX.SmartLabel.TextHorAlign.Left
        Me.btn_DrivingSetting2.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.btn_DrivingSetting2.Wordwrap = False
        '
        'inner_DeviceSettingInfo
        '
        Me.inner_DeviceSettingInfo.BackGroundFillStyle = SmartXUIBase.SmartUIControlFormBase.BackGroundFillStyles.SolidColor_BackGroundColor
        Me.inner_DeviceSettingInfo.BackImage = CType(resources.GetObject("inner_DeviceSettingInfo.BackImage"), System.Drawing.Image)
        Me.inner_DeviceSettingInfo.CenterLocation = False
        Me.inner_DeviceSettingInfo.Controls.Add(Me.btn_back7)
        Me.inner_DeviceSettingInfo.GradationColorBottom = System.Drawing.Color.Gray
        Me.inner_DeviceSettingInfo.GradationColorTop = System.Drawing.Color.White
        Me.inner_DeviceSettingInfo.LCDDirection = SmartXUIBase.SmartUIControlFormBase.LCDDIRECTIONS.HORIZONTAL
        Me.inner_DeviceSettingInfo.LCDSize = SmartXUIBase.SmartUIControlFormBase.LCDRESOLUTION.LCD800X480
        Me.inner_DeviceSettingInfo.Location = New System.Drawing.Point(0, 0)
        Me.inner_DeviceSettingInfo.Mode = SmartXUIBase.SmartUIControlFormBase.RUNMODE.DEVELOPER
        Me.inner_DeviceSettingInfo.Name = "inner_DeviceSettingInfo"
        Me.inner_DeviceSettingInfo.PasswordDialog.AdminPassword = "123"
        Me.inner_DeviceSettingInfo.PasswordDialog.Title = "관리자 비밀번호를 입력하세요"
        Me.inner_DeviceSettingInfo.Size = New System.Drawing.Size(800, 480)
        Me.inner_DeviceSettingInfo.SpecialFunctionClickMode = SmartXUIBase.SmartUIControlFormBase.SpecialFunctionClickModeType.SpecialFunctionClickEvent
        Me.inner_DeviceSettingInfo.SpecialFunctionClickPointSize = 100
        '
        'btn_back7
        '
        Me.btn_back7.BackGround = Nothing
        Me.btn_back7.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_back7.ButtonColor = System.Drawing.Color.Gray
        Me.btn_back7.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_back7.ButtonImageAutoSize = True
        Me.btn_back7.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_back7.ButtonText = ""
        Me.btn_back7.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_back7.GroupID = 0
        Me.btn_back7.ImageDisable = Nothing
        Me.btn_back7.ImageDown = CType(resources.GetObject("btn_back7.ImageDown"), System.Drawing.Image)
        Me.btn_back7.ImageUp = CType(resources.GetObject("btn_back7.ImageUp"), System.Drawing.Image)
        Me.btn_back7.Location = New System.Drawing.Point(700, 408)
        Me.btn_back7.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_back7.Name = "btn_back7"
        Me.btn_back7.NestedClickEventPrevent = False
        Me.btn_back7.OutlinePixel = 1
        Me.btn_back7.OverlapOptimize = True
        Me.btn_back7.RepeatInterval = 200
        Me.btn_back7.RepeatIntervalAccelerate = Nothing
        Me.btn_back7.RoundSize = 10
        Me.btn_back7.SafeInterval = 200
        Me.btn_back7.Size = New System.Drawing.Size(93, 65)
        Me.btn_back7.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_back7.TabIndex = 12
        Me.btn_back7.Text = Nothing
        Me.btn_back7.TextColor = System.Drawing.Color.Black
        Me.btn_back7.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_back7.TextDownColor = System.Drawing.Color.White
        Me.btn_back7.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_back7.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'Explanation
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.AutoScroll = True
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1688, 975)
        Me.ControlBox = False
        Me.Controls.Add(Me.inner_Main2)
        Me.Controls.Add(Me.inner_DeviceSettingInfo)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Name = "Explanation"
        Me.Text = "Explanation"
        Me.inner_Main2.ResumeLayout(False)
        Me.inner_DeviceSettingInfo.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents inner_DeviceSettingInfo As SmartX.SmartInnerForm
    Friend WithEvents btn_back7 As SmartX.SmartButton
    Friend WithEvents inner_Main2 As SmartX.SmartInnerForm
    Friend WithEvents lb_Total_Water_3day As SmartX.SmartLabel
    Friend WithEvents lb_Next_Cycle As SmartX.SmartLabel
    Friend WithEvents lb_Such_Water As SmartX.SmartLabel
    Friend WithEvents lb_such_Solar As SmartX.SmartLabel
    Friend WithEvents lb_grow_Total_Water As SmartX.SmartLabel
    Friend WithEvents date_Such As System.Windows.Forms.DateTimePicker
    Friend WithEvents lb_grow_Solar As SmartX.SmartLabel
    Friend WithEvents lb_grow_E As SmartX.SmartLabel
    Friend WithEvents lb_grow_S As SmartX.SmartLabel
    Friend WithEvents lb_grow_E_D As SmartX.SmartLabel
    Friend WithEvents lb_grow_E_M As SmartX.SmartLabel
    Friend WithEvents lb_grow_E_Y As SmartX.SmartLabel
    Friend WithEvents lb_grow_S_D As SmartX.SmartLabel
    Friend WithEvents lb_grow_S_M As SmartX.SmartLabel
    Friend WithEvents lb_grow_S_Y As SmartX.SmartLabel
    Friend WithEvents label_t_Solar2 As SmartX.SmartLabel
    Friend WithEvents label_todaySuppy2 As SmartX.SmartLabel
    Friend WithEvents label_wegihtSenserValue_A As SmartX.SmartLabel
    Friend WithEvents label_Out_Water_A As SmartX.SmartLabel
    Friend WithEvents label_Out_PH_A As SmartX.SmartLabel
    Friend WithEvents label_Out_EC_A As SmartX.SmartLabel
    Friend WithEvents label_Moisture_A As SmartX.SmartLabel
    Friend WithEvents label_Medium_Temp_A As SmartX.SmartLabel
    Friend WithEvents label_Co2_A As SmartX.SmartLabel
    Friend WithEvents label_humidity_A As SmartX.SmartLabel
    Friend WithEvents label_temperature_A As SmartX.SmartLabel
    Friend WithEvents lb_End_Cycle As SmartX.SmartLabel
    Friend WithEvents lb_Total_Water_1day As SmartX.SmartLabel
    Friend WithEvents lb_Supply_Cycle As SmartX.SmartLabel
    Friend WithEvents label_todaySuppy As SmartX.SmartLabel
    Friend WithEvents lb_Total_Water_today As SmartX.SmartLabel
    Friend WithEvents lb_Total_Water_2day As SmartX.SmartLabel
    Friend WithEvents label_Server_Com As SmartX.SmartLabel
    Friend WithEvents label_Com_status As SmartX.SmartLabel
    Friend WithEvents label_d_Solar As SmartX.SmartLabel
    Friend WithEvents label_t_Solar As SmartX.SmartLabel
    Friend WithEvents label_Solar As SmartX.SmartLabel
    Friend WithEvents label_Version_M As SmartX.SmartLabel
    Friend WithEvents label_Sunset_M As SmartX.SmartLabel
    Friend WithEvents label_Time_M As SmartX.SmartLabel
    Friend WithEvents label_Sunrise_M As SmartX.SmartLabel
    Friend WithEvents btn_Off2 As SmartX.SmartLabel
    Friend WithEvents btn_ViewData2 As SmartX.SmartLabel
    Friend WithEvents btn_DrivingMonitor2 As SmartX.SmartLabel
    Friend WithEvents btn_Setting2 As SmartX.SmartLabel
    Friend WithEvents btn_DrivingSetting2 As SmartX.SmartLabel
    Friend WithEvents btn_reset As SmartX.SmartButton
    Friend WithEvents ud_ELine_inhale_StartTime As SmartX.SmartUpDown
    Friend WithEvents SmartButton1 As SmartX.SmartButton
End Class
