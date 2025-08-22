<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Public Class Set_Drive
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Set_Drive))
        Me.SmartTimer1 = New SmartX.SmartTimer
        Me.innerForm_EtcLine = New SmartX.SmartInnerForm
        Me.cb_EtcELine_NotUse = New SmartX.SmartCheckBox
        Me.cb_EtcELine_2AreaUse = New SmartX.SmartCheckBox
        Me.cb_EtcELine_1AreaUse = New SmartX.SmartCheckBox
        Me.cb_EtcDLine_NotUse = New SmartX.SmartCheckBox
        Me.cb_EtcDLine_2AreaUse = New SmartX.SmartCheckBox
        Me.cb_EtcDLine_1AreaUse = New SmartX.SmartCheckBox
        Me.ud_ELine_inhale_StopTime = New SmartX.SmartUpDown
        Me.ud_ELine_inhale_StartTime = New SmartX.SmartUpDown
        Me.ud_DLine_inhale_StopTime = New SmartX.SmartUpDown
        Me.ud_DLine_inhale_StartTime = New SmartX.SmartUpDown
        Me.btn_save_supply = New SmartX.SmartButton
        Me.btn_back3 = New SmartX.SmartButton
        Me.innerForm_ControlMode = New SmartX.SmartInnerForm
        Me.cb_supply_time = New SmartX.SmartCheckBox
        Me.cb_supply_mix = New SmartX.SmartCheckBox
        Me.pb_SelfControl_12 = New System.Windows.Forms.PictureBox
        Me.pb_SelfControl_11 = New System.Windows.Forms.PictureBox
        Me.pb_SelfControl_10 = New System.Windows.Forms.PictureBox
        Me.pb_SelfControl_9 = New System.Windows.Forms.PictureBox
        Me.pb_SelfControl_8 = New System.Windows.Forms.PictureBox
        Me.pb_SelfControl_7 = New System.Windows.Forms.PictureBox
        Me.pb_SelfControl_2 = New System.Windows.Forms.PictureBox
        Me.pb_SelfControl_3 = New System.Windows.Forms.PictureBox
        Me.pb_SelfControl_6 = New System.Windows.Forms.PictureBox
        Me.pb_SelfControl_5 = New System.Windows.Forms.PictureBox
        Me.pb_SelfControl_4 = New System.Windows.Forms.PictureBox
        Me.pb_SelfControl_1 = New System.Windows.Forms.PictureBox
        Me.PictureBox13 = New System.Windows.Forms.PictureBox
        Me.PictureBox14 = New System.Windows.Forms.PictureBox
        Me.btn_Oncesupply_2 = New SmartX.SmartButton
        Me.btn_Oncesupply_1 = New SmartX.SmartButton
        Me.radio_Control_Self = New SmartX.SmartRadioButton
        Me.btn_set_detail_1 = New SmartX.SmartButton
        Me.btn_Oncesupply_3 = New SmartX.SmartButton
        Me.cb_SelfControl_Area12 = New SmartX.SmartCheckBox
        Me.cb_SelfControl_Area11 = New SmartX.SmartCheckBox
        Me.cb_SelfControl_Area10 = New SmartX.SmartCheckBox
        Me.cb_SelfControl_Area9 = New SmartX.SmartCheckBox
        Me.cb_SelfControl_Area8 = New SmartX.SmartCheckBox
        Me.cb_SelfControl_Area7 = New SmartX.SmartCheckBox
        Me.cb_SelfControl_Area6 = New SmartX.SmartCheckBox
        Me.cb_SelfControl_Area5 = New SmartX.SmartCheckBox
        Me.cb_SelfControl_Area4 = New SmartX.SmartCheckBox
        Me.cb_SelfControl_Area3 = New SmartX.SmartCheckBox
        Me.cb_SelfControl_Area2 = New SmartX.SmartCheckBox
        Me.cb_SelfControl_Area1 = New SmartX.SmartCheckBox
        Me.radio_Control_Time = New SmartX.SmartRadioButton
        Me.radio_Control_Mix = New SmartX.SmartRadioButton
        Me.radio_supply_meter = New SmartX.SmartRadioButton
        Me.radio_supply_Time = New SmartX.SmartRadioButton
        Me.btn_save_ControlMode = New SmartX.SmartButton
        Me.btn_back2 = New SmartX.SmartButton
        Me.btn_set_detail_2 = New SmartX.SmartButton
        Me.innerForm_AreaSet = New SmartX.SmartInnerForm
        Me.pb_ready_12 = New System.Windows.Forms.PictureBox
        Me.pb_ready_11 = New System.Windows.Forms.PictureBox
        Me.pb_ready_10 = New System.Windows.Forms.PictureBox
        Me.pb_ready_9 = New System.Windows.Forms.PictureBox
        Me.pb_ready_8 = New System.Windows.Forms.PictureBox
        Me.pb_ready_7 = New System.Windows.Forms.PictureBox
        Me.pb_ready_6 = New System.Windows.Forms.PictureBox
        Me.pb_ready_5 = New System.Windows.Forms.PictureBox
        Me.pb_ready_4 = New System.Windows.Forms.PictureBox
        Me.pb_ready_3 = New System.Windows.Forms.PictureBox
        Me.pb_ready_2 = New System.Windows.Forms.PictureBox
        Me.pb_ready_1 = New System.Windows.Forms.PictureBox
        Me.pb_wash_12 = New System.Windows.Forms.PictureBox
        Me.pb_wash_11 = New System.Windows.Forms.PictureBox
        Me.pb_wash_10 = New System.Windows.Forms.PictureBox
        Me.pb_wash_9 = New System.Windows.Forms.PictureBox
        Me.pb_wash_8 = New System.Windows.Forms.PictureBox
        Me.pb_wash_7 = New System.Windows.Forms.PictureBox
        Me.pb_wash_6 = New System.Windows.Forms.PictureBox
        Me.pb_wash_5 = New System.Windows.Forms.PictureBox
        Me.pb_wash_4 = New System.Windows.Forms.PictureBox
        Me.pb_wash_3 = New System.Windows.Forms.PictureBox
        Me.pb_wash_2 = New System.Windows.Forms.PictureBox
        Me.btn_sameBefore = New SmartX.SmartButton
        Me.cb_ReadyTime = New SmartX.SmartCheckBox
        Me.cb_Wash = New SmartX.SmartCheckBox
        Me.ud_SupplySetting_OneSupply = New SmartX.SmartUpDown
        Me.ud_SupplySetting_PortCount = New SmartX.SmartUpDown
        Me.label_AreaChange12 = New SmartX.SmartLabel
        Me.label_AreaChange10 = New SmartX.SmartLabel
        Me.label_AreaChange11 = New SmartX.SmartLabel
        Me.label_AreaChange9 = New SmartX.SmartLabel
        Me.label_AreaChange8 = New SmartX.SmartLabel
        Me.label_AreaChange6 = New SmartX.SmartLabel
        Me.label_AreaChange7 = New SmartX.SmartLabel
        Me.label_AreaChange5 = New SmartX.SmartLabel
        Me.label_AreaChange4 = New SmartX.SmartLabel
        Me.label_AreaChange3 = New SmartX.SmartLabel
        Me.label_AreaChange2 = New SmartX.SmartLabel
        Me.label_AreaChange1 = New SmartX.SmartLabel
        Me.ud_WashTime = New SmartX.SmartUpDown
        Me.ud_ReadyTime = New SmartX.SmartUpDown
        Me.cb_ec_DLine_Check = New SmartX.SmartCheckBox
        Me.cb_ph_CLine_Check = New SmartX.SmartCheckBox
        Me.ud_ecValue_Setting = New SmartX.SmartUpDown
        Me.cb_ec_ELine_Check = New SmartX.SmartCheckBox
        Me.cb_ph_DLine_Check = New SmartX.SmartCheckBox
        Me.cb_ec_BLine_Check = New SmartX.SmartCheckBox
        Me.cb_ec_ALine_Check = New SmartX.SmartCheckBox
        Me.pb_areaSet_12 = New System.Windows.Forms.PictureBox
        Me.pb_areaSet_11 = New System.Windows.Forms.PictureBox
        Me.pb_areaSet_10 = New System.Windows.Forms.PictureBox
        Me.pb_areaSet_9 = New System.Windows.Forms.PictureBox
        Me.pb_areaSet_8 = New System.Windows.Forms.PictureBox
        Me.pb_areaSet_7 = New System.Windows.Forms.PictureBox
        Me.pb_areaSet_2 = New System.Windows.Forms.PictureBox
        Me.pb_areaSet_3 = New System.Windows.Forms.PictureBox
        Me.pb_areaSet_6 = New System.Windows.Forms.PictureBox
        Me.pb_areaSet_5 = New System.Windows.Forms.PictureBox
        Me.pb_areaSet_4 = New System.Windows.Forms.PictureBox
        Me.pb_areaSet_1 = New System.Windows.Forms.PictureBox
        Me.pb_wash_1 = New System.Windows.Forms.PictureBox
        Me.label_area = New SmartX.SmartLabel
        Me.radio_TimeSupply = New SmartX.SmartRadioButton
        Me.radio_MeterSupply = New SmartX.SmartRadioButton
        Me.label_Supply_area12 = New SmartX.SmartLabel
        Me.label_Supply_area11 = New SmartX.SmartLabel
        Me.label_Supply_area10 = New SmartX.SmartLabel
        Me.label_Supply_area9 = New SmartX.SmartLabel
        Me.label_Supply_area8 = New SmartX.SmartLabel
        Me.label_Supply_area7 = New SmartX.SmartLabel
        Me.label_Supply_area6 = New SmartX.SmartLabel
        Me.label_Supply_area5 = New SmartX.SmartLabel
        Me.label_Supply_area4 = New SmartX.SmartLabel
        Me.label_Supply_area3 = New SmartX.SmartLabel
        Me.label_Supply_area2 = New SmartX.SmartLabel
        Me.label_Supply_area1 = New SmartX.SmartLabel
        Me.label_pH_area12 = New SmartX.SmartLabel
        Me.label_pH_area11 = New SmartX.SmartLabel
        Me.label_pH_area10 = New SmartX.SmartLabel
        Me.label_pH_area9 = New SmartX.SmartLabel
        Me.label_pH_area8 = New SmartX.SmartLabel
        Me.label_pH_area7 = New SmartX.SmartLabel
        Me.label_pH_area6 = New SmartX.SmartLabel
        Me.label_pH_area5 = New SmartX.SmartLabel
        Me.label_pH_area4 = New SmartX.SmartLabel
        Me.label_pH_area3 = New SmartX.SmartLabel
        Me.label_pH_area2 = New SmartX.SmartLabel
        Me.label_pH_area1 = New SmartX.SmartLabel
        Me.label_EC_area12 = New SmartX.SmartLabel
        Me.label_EC_area11 = New SmartX.SmartLabel
        Me.label_EC_area10 = New SmartX.SmartLabel
        Me.label_EC_area9 = New SmartX.SmartLabel
        Me.label_EC_area8 = New SmartX.SmartLabel
        Me.label_EC_area7 = New SmartX.SmartLabel
        Me.label_EC_area6 = New SmartX.SmartLabel
        Me.label_EC_area5 = New SmartX.SmartLabel
        Me.label_EC_area4 = New SmartX.SmartLabel
        Me.label_EC_area3 = New SmartX.SmartLabel
        Me.label_EC_area2 = New SmartX.SmartLabel
        Me.label_EC_area1 = New SmartX.SmartLabel
        Me.btn_save_AreaSet = New SmartX.SmartButton
        Me.btn_back1 = New SmartX.SmartButton
        Me.ud_phValue_Setting = New SmartX.SmartUpDown
        Me.ud_SupplyTime = New SmartX.SmartUpDown
        Me.ud_SupplySetting_AllAreaSupply = New SmartX.SmartUpDown
        Me.btn_sameConfig1 = New SmartX.SmartButton
        Me.ud_WashAmount = New SmartX.SmartUpDown
        Me.innerForm_DriveMenu = New SmartX.SmartInnerForm
        Me.btn_back0 = New SmartX.SmartLabel
        Me.cb_todayWatherStopSetting = New SmartX.SmartCheckBox
        Me.btn_SensorInfo = New SmartX.SmartLabel
        Me.btn_DrivingMonitor = New SmartX.SmartLabel
        Me.btn_Setting = New SmartX.SmartLabel
        Me.btn_ViewData = New SmartX.SmartLabel
        Me.btn_EtcLineSetting = New SmartX.SmartLabel
        Me.btn_ControlMode = New SmartX.SmartLabel
        Me.btn_AreaSet = New SmartX.SmartLabel
        Me.innerForm_EtcLine.SuspendLayout()
        Me.innerForm_ControlMode.SuspendLayout()
        Me.innerForm_AreaSet.SuspendLayout()
        Me.innerForm_DriveMenu.SuspendLayout()
        Me.SuspendLayout()
        '
        'SmartTimer1
        '
        Me.SmartTimer1.CounterMode = SmartX.SmartTimer.CounterModes.Up_Counter
        Me.SmartTimer1.Interval = 100
        Me.SmartTimer1.IntervalSeries = Nothing
        Me.SmartTimer1.TimeCount = CType(100000000000, Long)
        Me.SmartTimer1.TimeFormStringSeparator = ":"
        '
        'innerForm_EtcLine
        '
        Me.innerForm_EtcLine.BackGroundFillStyle = SmartXUIBase.SmartUIControlFormBase.BackGroundFillStyles.SolidColor_BackGroundColor
        Me.innerForm_EtcLine.BackImage = CType(resources.GetObject("innerForm_EtcLine.BackImage"), System.Drawing.Image)
        Me.innerForm_EtcLine.CenterLocation = False
        Me.innerForm_EtcLine.Controls.Add(Me.cb_EtcELine_NotUse)
        Me.innerForm_EtcLine.Controls.Add(Me.cb_EtcELine_2AreaUse)
        Me.innerForm_EtcLine.Controls.Add(Me.cb_EtcELine_1AreaUse)
        Me.innerForm_EtcLine.Controls.Add(Me.cb_EtcDLine_NotUse)
        Me.innerForm_EtcLine.Controls.Add(Me.cb_EtcDLine_2AreaUse)
        Me.innerForm_EtcLine.Controls.Add(Me.cb_EtcDLine_1AreaUse)
        Me.innerForm_EtcLine.Controls.Add(Me.ud_ELine_inhale_StopTime)
        Me.innerForm_EtcLine.Controls.Add(Me.ud_ELine_inhale_StartTime)
        Me.innerForm_EtcLine.Controls.Add(Me.ud_DLine_inhale_StopTime)
        Me.innerForm_EtcLine.Controls.Add(Me.ud_DLine_inhale_StartTime)
        Me.innerForm_EtcLine.Controls.Add(Me.btn_save_supply)
        Me.innerForm_EtcLine.Controls.Add(Me.btn_back3)
        Me.innerForm_EtcLine.GradationColorBottom = System.Drawing.Color.Gray
        Me.innerForm_EtcLine.GradationColorTop = System.Drawing.Color.White
        Me.innerForm_EtcLine.LCDDirection = SmartXUIBase.SmartUIControlFormBase.LCDDIRECTIONS.HORIZONTAL
        Me.innerForm_EtcLine.LCDSize = SmartXUIBase.SmartUIControlFormBase.LCDRESOLUTION.LCD800X480
        Me.innerForm_EtcLine.Location = New System.Drawing.Point(0, 500)
        Me.innerForm_EtcLine.Mode = SmartXUIBase.SmartUIControlFormBase.RUNMODE.DEVELOPER
        Me.innerForm_EtcLine.Name = "innerForm_EtcLine"
        Me.innerForm_EtcLine.PasswordDialog.AdminPassword = "123"
        Me.innerForm_EtcLine.PasswordDialog.Title = "관리자 비밀번호를 입력하세요"
        Me.innerForm_EtcLine.Size = New System.Drawing.Size(800, 480)
        Me.innerForm_EtcLine.SpecialFunctionClickMode = SmartXUIBase.SmartUIControlFormBase.SpecialFunctionClickModeType.SpecialFunctionClickEvent
        Me.innerForm_EtcLine.SpecialFunctionClickPointSize = 100
        '
        'cb_EtcELine_NotUse
        '
        Me.cb_EtcELine_NotUse.BackGround = Me.innerForm_EtcLine
        Me.cb_EtcELine_NotUse.BackGroundColor = System.Drawing.Color.White
        Me.cb_EtcELine_NotUse.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_EtcELine_NotUse.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_EtcELine_NotUse.CheckBoxOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_EtcELine_NotUse.CheckBoxSymbolSize = 18
        Me.cb_EtcELine_NotUse.Checked = False
        Me.cb_EtcELine_NotUse.CheckLineWidth = 3
        Me.cb_EtcELine_NotUse.ImageCheckBox = Nothing
        Me.cb_EtcELine_NotUse.ImageUnCheckBox = Nothing
        Me.cb_EtcELine_NotUse.Location = New System.Drawing.Point(535, 289)
        Me.cb_EtcELine_NotUse.Name = "cb_EtcELine_NotUse"
        Me.cb_EtcELine_NotUse.OverlapOptimize = True
        Me.cb_EtcELine_NotUse.Size = New System.Drawing.Size(80, 20)
        Me.cb_EtcELine_NotUse.TabIndex = 349
        Me.cb_EtcELine_NotUse.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_EtcELine_NotUse.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_EtcELine_NotUse.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_EtcELine_2AreaUse
        '
        Me.cb_EtcELine_2AreaUse.BackGround = Me.innerForm_EtcLine
        Me.cb_EtcELine_2AreaUse.BackGroundColor = System.Drawing.Color.White
        Me.cb_EtcELine_2AreaUse.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_EtcELine_2AreaUse.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_EtcELine_2AreaUse.CheckBoxOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_EtcELine_2AreaUse.CheckBoxSymbolSize = 18
        Me.cb_EtcELine_2AreaUse.Checked = False
        Me.cb_EtcELine_2AreaUse.CheckLineWidth = 3
        Me.cb_EtcELine_2AreaUse.ImageCheckBox = Nothing
        Me.cb_EtcELine_2AreaUse.ImageUnCheckBox = Nothing
        Me.cb_EtcELine_2AreaUse.Location = New System.Drawing.Point(535, 261)
        Me.cb_EtcELine_2AreaUse.Name = "cb_EtcELine_2AreaUse"
        Me.cb_EtcELine_2AreaUse.OverlapOptimize = True
        Me.cb_EtcELine_2AreaUse.Size = New System.Drawing.Size(80, 20)
        Me.cb_EtcELine_2AreaUse.TabIndex = 348
        Me.cb_EtcELine_2AreaUse.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_EtcELine_2AreaUse.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_EtcELine_2AreaUse.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_EtcELine_1AreaUse
        '
        Me.cb_EtcELine_1AreaUse.BackGround = Me.innerForm_EtcLine
        Me.cb_EtcELine_1AreaUse.BackGroundColor = System.Drawing.Color.White
        Me.cb_EtcELine_1AreaUse.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_EtcELine_1AreaUse.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_EtcELine_1AreaUse.CheckBoxOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_EtcELine_1AreaUse.CheckBoxSymbolSize = 18
        Me.cb_EtcELine_1AreaUse.Checked = False
        Me.cb_EtcELine_1AreaUse.CheckLineWidth = 3
        Me.cb_EtcELine_1AreaUse.ImageCheckBox = Nothing
        Me.cb_EtcELine_1AreaUse.ImageUnCheckBox = Nothing
        Me.cb_EtcELine_1AreaUse.Location = New System.Drawing.Point(535, 234)
        Me.cb_EtcELine_1AreaUse.Name = "cb_EtcELine_1AreaUse"
        Me.cb_EtcELine_1AreaUse.OverlapOptimize = True
        Me.cb_EtcELine_1AreaUse.Size = New System.Drawing.Size(80, 20)
        Me.cb_EtcELine_1AreaUse.TabIndex = 347
        Me.cb_EtcELine_1AreaUse.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_EtcELine_1AreaUse.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_EtcELine_1AreaUse.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_EtcDLine_NotUse
        '
        Me.cb_EtcDLine_NotUse.BackGround = Me.innerForm_EtcLine
        Me.cb_EtcDLine_NotUse.BackGroundColor = System.Drawing.Color.White
        Me.cb_EtcDLine_NotUse.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_EtcDLine_NotUse.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_EtcDLine_NotUse.CheckBoxOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_EtcDLine_NotUse.CheckBoxSymbolSize = 18
        Me.cb_EtcDLine_NotUse.Checked = False
        Me.cb_EtcDLine_NotUse.CheckLineWidth = 3
        Me.cb_EtcDLine_NotUse.ImageCheckBox = Nothing
        Me.cb_EtcDLine_NotUse.ImageUnCheckBox = Nothing
        Me.cb_EtcDLine_NotUse.Location = New System.Drawing.Point(132, 289)
        Me.cb_EtcDLine_NotUse.Name = "cb_EtcDLine_NotUse"
        Me.cb_EtcDLine_NotUse.OverlapOptimize = True
        Me.cb_EtcDLine_NotUse.Size = New System.Drawing.Size(80, 20)
        Me.cb_EtcDLine_NotUse.TabIndex = 346
        Me.cb_EtcDLine_NotUse.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_EtcDLine_NotUse.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_EtcDLine_NotUse.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_EtcDLine_2AreaUse
        '
        Me.cb_EtcDLine_2AreaUse.BackGround = Me.innerForm_EtcLine
        Me.cb_EtcDLine_2AreaUse.BackGroundColor = System.Drawing.Color.White
        Me.cb_EtcDLine_2AreaUse.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_EtcDLine_2AreaUse.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_EtcDLine_2AreaUse.CheckBoxOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_EtcDLine_2AreaUse.CheckBoxSymbolSize = 18
        Me.cb_EtcDLine_2AreaUse.Checked = False
        Me.cb_EtcDLine_2AreaUse.CheckLineWidth = 3
        Me.cb_EtcDLine_2AreaUse.ImageCheckBox = Nothing
        Me.cb_EtcDLine_2AreaUse.ImageUnCheckBox = Nothing
        Me.cb_EtcDLine_2AreaUse.Location = New System.Drawing.Point(132, 261)
        Me.cb_EtcDLine_2AreaUse.Name = "cb_EtcDLine_2AreaUse"
        Me.cb_EtcDLine_2AreaUse.OverlapOptimize = True
        Me.cb_EtcDLine_2AreaUse.Size = New System.Drawing.Size(80, 20)
        Me.cb_EtcDLine_2AreaUse.TabIndex = 345
        Me.cb_EtcDLine_2AreaUse.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_EtcDLine_2AreaUse.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_EtcDLine_2AreaUse.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_EtcDLine_1AreaUse
        '
        Me.cb_EtcDLine_1AreaUse.BackGround = Me.innerForm_EtcLine
        Me.cb_EtcDLine_1AreaUse.BackGroundColor = System.Drawing.Color.White
        Me.cb_EtcDLine_1AreaUse.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_EtcDLine_1AreaUse.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_EtcDLine_1AreaUse.CheckBoxOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_EtcDLine_1AreaUse.CheckBoxSymbolSize = 18
        Me.cb_EtcDLine_1AreaUse.Checked = False
        Me.cb_EtcDLine_1AreaUse.CheckLineWidth = 3
        Me.cb_EtcDLine_1AreaUse.ImageCheckBox = Nothing
        Me.cb_EtcDLine_1AreaUse.ImageUnCheckBox = Nothing
        Me.cb_EtcDLine_1AreaUse.Location = New System.Drawing.Point(132, 234)
        Me.cb_EtcDLine_1AreaUse.Name = "cb_EtcDLine_1AreaUse"
        Me.cb_EtcDLine_1AreaUse.OverlapOptimize = True
        Me.cb_EtcDLine_1AreaUse.Size = New System.Drawing.Size(80, 20)
        Me.cb_EtcDLine_1AreaUse.TabIndex = 344
        Me.cb_EtcDLine_1AreaUse.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_EtcDLine_1AreaUse.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_EtcDLine_1AreaUse.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'ud_ELine_inhale_StopTime
        '
        Me.ud_ELine_inhale_StopTime.BackGround = Nothing
        Me.ud_ELine_inhale_StopTime.BackGroundColor = System.Drawing.Color.Black
        Me.ud_ELine_inhale_StopTime.BorderColor = System.Drawing.Color.White
        Me.ud_ELine_inhale_StopTime.BorderStyle = SmartX.SmartUpDown.BORDERSTYLES.FixedSingle
        '
        '
        '
        Me.ud_ELine_inhale_StopTime.ButtonDown.BackGround = Nothing
        Me.ud_ELine_inhale_StopTime.ButtonDown.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_ELine_inhale_StopTime.ButtonDown.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_ELine_inhale_StopTime.ButtonDown.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_ELine_inhale_StopTime.ButtonDown.ButtonImageAutoSize = False
        Me.ud_ELine_inhale_StopTime.ButtonDown.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_ELine_inhale_StopTime.ButtonDown.ButtonText = ""
        Me.ud_ELine_inhale_StopTime.ButtonDown.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_ELine_inhale_StopTime.ButtonDown.GroupID = 0
        Me.ud_ELine_inhale_StopTime.ButtonDown.ImageDisable = Nothing
        Me.ud_ELine_inhale_StopTime.ButtonDown.ImageDown = CType(resources.GetObject("resource.ImageDown"), System.Drawing.Image)
        Me.ud_ELine_inhale_StopTime.ButtonDown.ImageUp = CType(resources.GetObject("resource.ImageUp"), System.Drawing.Image)
        Me.ud_ELine_inhale_StopTime.ButtonDown.Location = New System.Drawing.Point(78, 3)
        Me.ud_ELine_inhale_StopTime.ButtonDown.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_ELine_inhale_StopTime.ButtonDown.Name = "SmartUpDown_m_butDown"
        Me.ud_ELine_inhale_StopTime.ButtonDown.NestedClickEventPrevent = False
        Me.ud_ELine_inhale_StopTime.ButtonDown.OutlinePixel = 1
        Me.ud_ELine_inhale_StopTime.ButtonDown.OverlapOptimize = True
        Me.ud_ELine_inhale_StopTime.ButtonDown.RepeatInterval = 100
        Me.ud_ELine_inhale_StopTime.ButtonDown.RepeatIntervalAccelerate = Nothing
        Me.ud_ELine_inhale_StopTime.ButtonDown.RoundSize = 10
        Me.ud_ELine_inhale_StopTime.ButtonDown.SafeInterval = 100
        Me.ud_ELine_inhale_StopTime.ButtonDown.Size = New System.Drawing.Size(30, 27)
        Me.ud_ELine_inhale_StopTime.ButtonDown.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_ELine_inhale_StopTime.ButtonDown.TabIndex = 0
        Me.ud_ELine_inhale_StopTime.ButtonDown.Text = Nothing
        Me.ud_ELine_inhale_StopTime.ButtonDown.TextColor = System.Drawing.Color.White
        Me.ud_ELine_inhale_StopTime.ButtonDown.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_ELine_inhale_StopTime.ButtonDown.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_ELine_inhale_StopTime.ButtonDown.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_ELine_inhale_StopTime.ButtonDown.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        '
        '
        Me.ud_ELine_inhale_StopTime.ButtonUp.BackGround = Nothing
        Me.ud_ELine_inhale_StopTime.ButtonUp.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_ELine_inhale_StopTime.ButtonUp.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_ELine_inhale_StopTime.ButtonUp.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_ELine_inhale_StopTime.ButtonUp.ButtonImageAutoSize = False
        Me.ud_ELine_inhale_StopTime.ButtonUp.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_ELine_inhale_StopTime.ButtonUp.ButtonText = ""
        Me.ud_ELine_inhale_StopTime.ButtonUp.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_ELine_inhale_StopTime.ButtonUp.GroupID = 0
        Me.ud_ELine_inhale_StopTime.ButtonUp.ImageDisable = Nothing
        Me.ud_ELine_inhale_StopTime.ButtonUp.ImageDown = CType(resources.GetObject("resource.ImageDown1"), System.Drawing.Image)
        Me.ud_ELine_inhale_StopTime.ButtonUp.ImageUp = CType(resources.GetObject("resource.ImageUp1"), System.Drawing.Image)
        Me.ud_ELine_inhale_StopTime.ButtonUp.Location = New System.Drawing.Point(47, 3)
        Me.ud_ELine_inhale_StopTime.ButtonUp.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_ELine_inhale_StopTime.ButtonUp.Name = "SmartUpDown_m_butUp"
        Me.ud_ELine_inhale_StopTime.ButtonUp.NestedClickEventPrevent = False
        Me.ud_ELine_inhale_StopTime.ButtonUp.OutlinePixel = 1
        Me.ud_ELine_inhale_StopTime.ButtonUp.OverlapOptimize = True
        Me.ud_ELine_inhale_StopTime.ButtonUp.RepeatInterval = 100
        Me.ud_ELine_inhale_StopTime.ButtonUp.RepeatIntervalAccelerate = Nothing
        Me.ud_ELine_inhale_StopTime.ButtonUp.RoundSize = 10
        Me.ud_ELine_inhale_StopTime.ButtonUp.SafeInterval = 100
        Me.ud_ELine_inhale_StopTime.ButtonUp.Size = New System.Drawing.Size(30, 27)
        Me.ud_ELine_inhale_StopTime.ButtonUp.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_ELine_inhale_StopTime.ButtonUp.TabIndex = 1
        Me.ud_ELine_inhale_StopTime.ButtonUp.Text = Nothing
        Me.ud_ELine_inhale_StopTime.ButtonUp.TextColor = System.Drawing.Color.White
        Me.ud_ELine_inhale_StopTime.ButtonUp.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_ELine_inhale_StopTime.ButtonUp.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_ELine_inhale_StopTime.ButtonUp.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_ELine_inhale_StopTime.ButtonUp.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        Me.ud_ELine_inhale_StopTime.DataSource = Nothing
        Me.ud_ELine_inhale_StopTime.Font = New System.Drawing.Font("Tahoma", 16.0!, System.Drawing.FontStyle.Bold)
        Me.ud_ELine_inhale_StopTime.FormatString = ""
        Me.ud_ELine_inhale_StopTime.Increment = New Decimal(New Integer() {1, 0, 0, 0})
        Me.ud_ELine_inhale_StopTime.LayoutStyle = SmartX.SmartUpDown.LAYOUTSTYPES.CUSTOM
        Me.ud_ELine_inhale_StopTime.Location = New System.Drawing.Point(587, 164)
        Me.ud_ELine_inhale_StopTime.Maximum = New Decimal(New Integer() {30, 0, 0, 0})
        Me.ud_ELine_inhale_StopTime.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.ud_ELine_inhale_StopTime.Name = "ud_ELine_inhale_StopTime"
        Me.ud_ELine_inhale_StopTime.OverlapOptimize = True
        Me.ud_ELine_inhale_StopTime.RepeatInterval = 100
        Me.ud_ELine_inhale_StopTime.RepeatIntervalAccelerate = Nothing
        Me.ud_ELine_inhale_StopTime.SafeInterval = 100
        Me.ud_ELine_inhale_StopTime.SelectItemIndex = 0
        Me.ud_ELine_inhale_StopTime.Size = New System.Drawing.Size(110, 32)
        Me.ud_ELine_inhale_StopTime.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_ELine_inhale_StopTime.TabIndex = 336
        Me.ud_ELine_inhale_StopTime.TextColor = System.Drawing.Color.Red
        Me.ud_ELine_inhale_StopTime.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_ELine_inhale_StopTime.TextHAlign = SmartX.SmartUpDown.TextHorAlign.Right
        Me.ud_ELine_inhale_StopTime.TextHeight = 30
        Me.ud_ELine_inhale_StopTime.TextLabelBoundaryLine = True
        Me.ud_ELine_inhale_StopTime.TextLocation = New System.Drawing.Point(0, 0)
        Me.ud_ELine_inhale_StopTime.TextVAlign = SmartX.SmartUpDown.TextVerAlign.Middle
        Me.ud_ELine_inhale_StopTime.TextWidth = 45
        Me.ud_ELine_inhale_StopTime.Units = ""
        Me.ud_ELine_inhale_StopTime.UpDownButtonSize = 30
        Me.ud_ELine_inhale_StopTime.Value = New Decimal(New Integer() {1, 0, 0, 0})
        Me.ud_ELine_inhale_StopTime.ValueItems = Nothing
        '
        'ud_ELine_inhale_StartTime
        '
        Me.ud_ELine_inhale_StartTime.BackGround = Nothing
        Me.ud_ELine_inhale_StartTime.BackGroundColor = System.Drawing.Color.Black
        Me.ud_ELine_inhale_StartTime.BorderColor = System.Drawing.Color.White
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
        Me.ud_ELine_inhale_StartTime.ButtonDown.ImageDown = CType(resources.GetObject("resource.ImageDown2"), System.Drawing.Image)
        Me.ud_ELine_inhale_StartTime.ButtonDown.ImageUp = CType(resources.GetObject("resource.ImageUp2"), System.Drawing.Image)
        Me.ud_ELine_inhale_StartTime.ButtonDown.Location = New System.Drawing.Point(78, 3)
        Me.ud_ELine_inhale_StartTime.ButtonDown.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_ELine_inhale_StartTime.ButtonDown.Name = "SmartUpDown_m_butDown"
        Me.ud_ELine_inhale_StartTime.ButtonDown.NestedClickEventPrevent = False
        Me.ud_ELine_inhale_StartTime.ButtonDown.OutlinePixel = 1
        Me.ud_ELine_inhale_StartTime.ButtonDown.OverlapOptimize = True
        Me.ud_ELine_inhale_StartTime.ButtonDown.RepeatInterval = 100
        Me.ud_ELine_inhale_StartTime.ButtonDown.RepeatIntervalAccelerate = Nothing
        Me.ud_ELine_inhale_StartTime.ButtonDown.RoundSize = 10
        Me.ud_ELine_inhale_StartTime.ButtonDown.SafeInterval = 100
        Me.ud_ELine_inhale_StartTime.ButtonDown.Size = New System.Drawing.Size(30, 27)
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
        Me.ud_ELine_inhale_StartTime.ButtonUp.ImageDown = CType(resources.GetObject("resource.ImageDown3"), System.Drawing.Image)
        Me.ud_ELine_inhale_StartTime.ButtonUp.ImageUp = CType(resources.GetObject("resource.ImageUp3"), System.Drawing.Image)
        Me.ud_ELine_inhale_StartTime.ButtonUp.Location = New System.Drawing.Point(47, 3)
        Me.ud_ELine_inhale_StartTime.ButtonUp.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_ELine_inhale_StartTime.ButtonUp.Name = "SmartUpDown_m_butUp"
        Me.ud_ELine_inhale_StartTime.ButtonUp.NestedClickEventPrevent = False
        Me.ud_ELine_inhale_StartTime.ButtonUp.OutlinePixel = 1
        Me.ud_ELine_inhale_StartTime.ButtonUp.OverlapOptimize = True
        Me.ud_ELine_inhale_StartTime.ButtonUp.RepeatInterval = 100
        Me.ud_ELine_inhale_StartTime.ButtonUp.RepeatIntervalAccelerate = Nothing
        Me.ud_ELine_inhale_StartTime.ButtonUp.RoundSize = 10
        Me.ud_ELine_inhale_StartTime.ButtonUp.SafeInterval = 100
        Me.ud_ELine_inhale_StartTime.ButtonUp.Size = New System.Drawing.Size(30, 27)
        Me.ud_ELine_inhale_StartTime.ButtonUp.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_ELine_inhale_StartTime.ButtonUp.TabIndex = 1
        Me.ud_ELine_inhale_StartTime.ButtonUp.Text = Nothing
        Me.ud_ELine_inhale_StartTime.ButtonUp.TextColor = System.Drawing.Color.White
        Me.ud_ELine_inhale_StartTime.ButtonUp.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_ELine_inhale_StartTime.ButtonUp.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_ELine_inhale_StartTime.ButtonUp.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_ELine_inhale_StartTime.ButtonUp.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        Me.ud_ELine_inhale_StartTime.DataSource = Nothing
        Me.ud_ELine_inhale_StartTime.Font = New System.Drawing.Font("Tahoma", 16.0!, System.Drawing.FontStyle.Bold)
        Me.ud_ELine_inhale_StartTime.FormatString = ""
        Me.ud_ELine_inhale_StartTime.Increment = New Decimal(New Integer() {1, 0, 0, 0})
        Me.ud_ELine_inhale_StartTime.LayoutStyle = SmartX.SmartUpDown.LAYOUTSTYPES.CUSTOM
        Me.ud_ELine_inhale_StartTime.Location = New System.Drawing.Point(587, 105)
        Me.ud_ELine_inhale_StartTime.Maximum = New Decimal(New Integer() {15, 0, 0, 0})
        Me.ud_ELine_inhale_StartTime.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.ud_ELine_inhale_StartTime.Name = "ud_ELine_inhale_StartTime"
        Me.ud_ELine_inhale_StartTime.OverlapOptimize = True
        Me.ud_ELine_inhale_StartTime.RepeatInterval = 100
        Me.ud_ELine_inhale_StartTime.RepeatIntervalAccelerate = Nothing
        Me.ud_ELine_inhale_StartTime.SafeInterval = 100
        Me.ud_ELine_inhale_StartTime.SelectItemIndex = 0
        Me.ud_ELine_inhale_StartTime.Size = New System.Drawing.Size(110, 32)
        Me.ud_ELine_inhale_StartTime.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_ELine_inhale_StartTime.TabIndex = 335
        Me.ud_ELine_inhale_StartTime.TextColor = System.Drawing.Color.Red
        Me.ud_ELine_inhale_StartTime.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_ELine_inhale_StartTime.TextHAlign = SmartX.SmartUpDown.TextHorAlign.Right
        Me.ud_ELine_inhale_StartTime.TextHeight = 30
        Me.ud_ELine_inhale_StartTime.TextLabelBoundaryLine = True
        Me.ud_ELine_inhale_StartTime.TextLocation = New System.Drawing.Point(0, 0)
        Me.ud_ELine_inhale_StartTime.TextVAlign = SmartX.SmartUpDown.TextVerAlign.Middle
        Me.ud_ELine_inhale_StartTime.TextWidth = 45
        Me.ud_ELine_inhale_StartTime.Units = ""
        Me.ud_ELine_inhale_StartTime.UpDownButtonSize = 30
        Me.ud_ELine_inhale_StartTime.Value = New Decimal(New Integer() {1, 0, 0, 0})
        Me.ud_ELine_inhale_StartTime.ValueItems = Nothing
        '
        'ud_DLine_inhale_StopTime
        '
        Me.ud_DLine_inhale_StopTime.BackGround = Nothing
        Me.ud_DLine_inhale_StopTime.BackGroundColor = System.Drawing.Color.Black
        Me.ud_DLine_inhale_StopTime.BorderColor = System.Drawing.Color.White
        Me.ud_DLine_inhale_StopTime.BorderStyle = SmartX.SmartUpDown.BORDERSTYLES.FixedSingle
        '
        '
        '
        Me.ud_DLine_inhale_StopTime.ButtonDown.BackGround = Nothing
        Me.ud_DLine_inhale_StopTime.ButtonDown.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_DLine_inhale_StopTime.ButtonDown.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_DLine_inhale_StopTime.ButtonDown.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_DLine_inhale_StopTime.ButtonDown.ButtonImageAutoSize = False
        Me.ud_DLine_inhale_StopTime.ButtonDown.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_DLine_inhale_StopTime.ButtonDown.ButtonText = ""
        Me.ud_DLine_inhale_StopTime.ButtonDown.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_DLine_inhale_StopTime.ButtonDown.GroupID = 0
        Me.ud_DLine_inhale_StopTime.ButtonDown.ImageDisable = Nothing
        Me.ud_DLine_inhale_StopTime.ButtonDown.ImageDown = CType(resources.GetObject("resource.ImageDown4"), System.Drawing.Image)
        Me.ud_DLine_inhale_StopTime.ButtonDown.ImageUp = CType(resources.GetObject("resource.ImageUp4"), System.Drawing.Image)
        Me.ud_DLine_inhale_StopTime.ButtonDown.Location = New System.Drawing.Point(78, 3)
        Me.ud_DLine_inhale_StopTime.ButtonDown.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_DLine_inhale_StopTime.ButtonDown.Name = "SmartUpDown_m_butDown"
        Me.ud_DLine_inhale_StopTime.ButtonDown.NestedClickEventPrevent = False
        Me.ud_DLine_inhale_StopTime.ButtonDown.OutlinePixel = 1
        Me.ud_DLine_inhale_StopTime.ButtonDown.OverlapOptimize = True
        Me.ud_DLine_inhale_StopTime.ButtonDown.RepeatInterval = 100
        Me.ud_DLine_inhale_StopTime.ButtonDown.RepeatIntervalAccelerate = Nothing
        Me.ud_DLine_inhale_StopTime.ButtonDown.RoundSize = 10
        Me.ud_DLine_inhale_StopTime.ButtonDown.SafeInterval = 100
        Me.ud_DLine_inhale_StopTime.ButtonDown.Size = New System.Drawing.Size(30, 27)
        Me.ud_DLine_inhale_StopTime.ButtonDown.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_DLine_inhale_StopTime.ButtonDown.TabIndex = 0
        Me.ud_DLine_inhale_StopTime.ButtonDown.Text = Nothing
        Me.ud_DLine_inhale_StopTime.ButtonDown.TextColor = System.Drawing.Color.White
        Me.ud_DLine_inhale_StopTime.ButtonDown.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_DLine_inhale_StopTime.ButtonDown.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_DLine_inhale_StopTime.ButtonDown.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_DLine_inhale_StopTime.ButtonDown.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        '
        '
        Me.ud_DLine_inhale_StopTime.ButtonUp.BackGround = Nothing
        Me.ud_DLine_inhale_StopTime.ButtonUp.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_DLine_inhale_StopTime.ButtonUp.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_DLine_inhale_StopTime.ButtonUp.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_DLine_inhale_StopTime.ButtonUp.ButtonImageAutoSize = False
        Me.ud_DLine_inhale_StopTime.ButtonUp.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_DLine_inhale_StopTime.ButtonUp.ButtonText = ""
        Me.ud_DLine_inhale_StopTime.ButtonUp.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_DLine_inhale_StopTime.ButtonUp.GroupID = 0
        Me.ud_DLine_inhale_StopTime.ButtonUp.ImageDisable = Nothing
        Me.ud_DLine_inhale_StopTime.ButtonUp.ImageDown = CType(resources.GetObject("resource.ImageDown5"), System.Drawing.Image)
        Me.ud_DLine_inhale_StopTime.ButtonUp.ImageUp = CType(resources.GetObject("resource.ImageUp5"), System.Drawing.Image)
        Me.ud_DLine_inhale_StopTime.ButtonUp.Location = New System.Drawing.Point(47, 3)
        Me.ud_DLine_inhale_StopTime.ButtonUp.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_DLine_inhale_StopTime.ButtonUp.Name = "SmartUpDown_m_butUp"
        Me.ud_DLine_inhale_StopTime.ButtonUp.NestedClickEventPrevent = False
        Me.ud_DLine_inhale_StopTime.ButtonUp.OutlinePixel = 1
        Me.ud_DLine_inhale_StopTime.ButtonUp.OverlapOptimize = True
        Me.ud_DLine_inhale_StopTime.ButtonUp.RepeatInterval = 100
        Me.ud_DLine_inhale_StopTime.ButtonUp.RepeatIntervalAccelerate = Nothing
        Me.ud_DLine_inhale_StopTime.ButtonUp.RoundSize = 10
        Me.ud_DLine_inhale_StopTime.ButtonUp.SafeInterval = 100
        Me.ud_DLine_inhale_StopTime.ButtonUp.Size = New System.Drawing.Size(30, 27)
        Me.ud_DLine_inhale_StopTime.ButtonUp.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_DLine_inhale_StopTime.ButtonUp.TabIndex = 1
        Me.ud_DLine_inhale_StopTime.ButtonUp.Text = Nothing
        Me.ud_DLine_inhale_StopTime.ButtonUp.TextColor = System.Drawing.Color.White
        Me.ud_DLine_inhale_StopTime.ButtonUp.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_DLine_inhale_StopTime.ButtonUp.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_DLine_inhale_StopTime.ButtonUp.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_DLine_inhale_StopTime.ButtonUp.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        Me.ud_DLine_inhale_StopTime.DataSource = Nothing
        Me.ud_DLine_inhale_StopTime.Font = New System.Drawing.Font("Tahoma", 16.0!, System.Drawing.FontStyle.Bold)
        Me.ud_DLine_inhale_StopTime.FormatString = ""
        Me.ud_DLine_inhale_StopTime.Increment = New Decimal(New Integer() {1, 0, 0, 0})
        Me.ud_DLine_inhale_StopTime.LayoutStyle = SmartX.SmartUpDown.LAYOUTSTYPES.CUSTOM
        Me.ud_DLine_inhale_StopTime.Location = New System.Drawing.Point(189, 164)
        Me.ud_DLine_inhale_StopTime.Maximum = New Decimal(New Integer() {30, 0, 0, 0})
        Me.ud_DLine_inhale_StopTime.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.ud_DLine_inhale_StopTime.Name = "ud_DLine_inhale_StopTime"
        Me.ud_DLine_inhale_StopTime.OverlapOptimize = True
        Me.ud_DLine_inhale_StopTime.RepeatInterval = 100
        Me.ud_DLine_inhale_StopTime.RepeatIntervalAccelerate = Nothing
        Me.ud_DLine_inhale_StopTime.SafeInterval = 100
        Me.ud_DLine_inhale_StopTime.SelectItemIndex = 0
        Me.ud_DLine_inhale_StopTime.Size = New System.Drawing.Size(110, 32)
        Me.ud_DLine_inhale_StopTime.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_DLine_inhale_StopTime.TabIndex = 334
        Me.ud_DLine_inhale_StopTime.TextColor = System.Drawing.Color.Red
        Me.ud_DLine_inhale_StopTime.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_DLine_inhale_StopTime.TextHAlign = SmartX.SmartUpDown.TextHorAlign.Right
        Me.ud_DLine_inhale_StopTime.TextHeight = 30
        Me.ud_DLine_inhale_StopTime.TextLabelBoundaryLine = True
        Me.ud_DLine_inhale_StopTime.TextLocation = New System.Drawing.Point(0, 0)
        Me.ud_DLine_inhale_StopTime.TextVAlign = SmartX.SmartUpDown.TextVerAlign.Middle
        Me.ud_DLine_inhale_StopTime.TextWidth = 45
        Me.ud_DLine_inhale_StopTime.Units = ""
        Me.ud_DLine_inhale_StopTime.UpDownButtonSize = 30
        Me.ud_DLine_inhale_StopTime.Value = New Decimal(New Integer() {1, 0, 0, 0})
        Me.ud_DLine_inhale_StopTime.ValueItems = Nothing
        '
        'ud_DLine_inhale_StartTime
        '
        Me.ud_DLine_inhale_StartTime.BackGround = Nothing
        Me.ud_DLine_inhale_StartTime.BackGroundColor = System.Drawing.Color.Black
        Me.ud_DLine_inhale_StartTime.BorderColor = System.Drawing.Color.White
        Me.ud_DLine_inhale_StartTime.BorderStyle = SmartX.SmartUpDown.BORDERSTYLES.FixedSingle
        '
        '
        '
        Me.ud_DLine_inhale_StartTime.ButtonDown.BackGround = Nothing
        Me.ud_DLine_inhale_StartTime.ButtonDown.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_DLine_inhale_StartTime.ButtonDown.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_DLine_inhale_StartTime.ButtonDown.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_DLine_inhale_StartTime.ButtonDown.ButtonImageAutoSize = False
        Me.ud_DLine_inhale_StartTime.ButtonDown.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_DLine_inhale_StartTime.ButtonDown.ButtonText = ""
        Me.ud_DLine_inhale_StartTime.ButtonDown.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_DLine_inhale_StartTime.ButtonDown.GroupID = 0
        Me.ud_DLine_inhale_StartTime.ButtonDown.ImageDisable = Nothing
        Me.ud_DLine_inhale_StartTime.ButtonDown.ImageDown = CType(resources.GetObject("resource.ImageDown6"), System.Drawing.Image)
        Me.ud_DLine_inhale_StartTime.ButtonDown.ImageUp = CType(resources.GetObject("resource.ImageUp6"), System.Drawing.Image)
        Me.ud_DLine_inhale_StartTime.ButtonDown.Location = New System.Drawing.Point(78, 3)
        Me.ud_DLine_inhale_StartTime.ButtonDown.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_DLine_inhale_StartTime.ButtonDown.Name = "SmartUpDown_m_butDown"
        Me.ud_DLine_inhale_StartTime.ButtonDown.NestedClickEventPrevent = False
        Me.ud_DLine_inhale_StartTime.ButtonDown.OutlinePixel = 1
        Me.ud_DLine_inhale_StartTime.ButtonDown.OverlapOptimize = True
        Me.ud_DLine_inhale_StartTime.ButtonDown.RepeatInterval = 100
        Me.ud_DLine_inhale_StartTime.ButtonDown.RepeatIntervalAccelerate = Nothing
        Me.ud_DLine_inhale_StartTime.ButtonDown.RoundSize = 10
        Me.ud_DLine_inhale_StartTime.ButtonDown.SafeInterval = 100
        Me.ud_DLine_inhale_StartTime.ButtonDown.Size = New System.Drawing.Size(30, 27)
        Me.ud_DLine_inhale_StartTime.ButtonDown.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_DLine_inhale_StartTime.ButtonDown.TabIndex = 0
        Me.ud_DLine_inhale_StartTime.ButtonDown.Text = Nothing
        Me.ud_DLine_inhale_StartTime.ButtonDown.TextColor = System.Drawing.Color.White
        Me.ud_DLine_inhale_StartTime.ButtonDown.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_DLine_inhale_StartTime.ButtonDown.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_DLine_inhale_StartTime.ButtonDown.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_DLine_inhale_StartTime.ButtonDown.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        '
        '
        Me.ud_DLine_inhale_StartTime.ButtonUp.BackGround = Nothing
        Me.ud_DLine_inhale_StartTime.ButtonUp.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_DLine_inhale_StartTime.ButtonUp.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_DLine_inhale_StartTime.ButtonUp.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_DLine_inhale_StartTime.ButtonUp.ButtonImageAutoSize = False
        Me.ud_DLine_inhale_StartTime.ButtonUp.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_DLine_inhale_StartTime.ButtonUp.ButtonText = ""
        Me.ud_DLine_inhale_StartTime.ButtonUp.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_DLine_inhale_StartTime.ButtonUp.GroupID = 0
        Me.ud_DLine_inhale_StartTime.ButtonUp.ImageDisable = Nothing
        Me.ud_DLine_inhale_StartTime.ButtonUp.ImageDown = CType(resources.GetObject("resource.ImageDown7"), System.Drawing.Image)
        Me.ud_DLine_inhale_StartTime.ButtonUp.ImageUp = CType(resources.GetObject("resource.ImageUp7"), System.Drawing.Image)
        Me.ud_DLine_inhale_StartTime.ButtonUp.Location = New System.Drawing.Point(47, 3)
        Me.ud_DLine_inhale_StartTime.ButtonUp.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_DLine_inhale_StartTime.ButtonUp.Name = "SmartUpDown_m_butUp"
        Me.ud_DLine_inhale_StartTime.ButtonUp.NestedClickEventPrevent = False
        Me.ud_DLine_inhale_StartTime.ButtonUp.OutlinePixel = 1
        Me.ud_DLine_inhale_StartTime.ButtonUp.OverlapOptimize = True
        Me.ud_DLine_inhale_StartTime.ButtonUp.RepeatInterval = 100
        Me.ud_DLine_inhale_StartTime.ButtonUp.RepeatIntervalAccelerate = Nothing
        Me.ud_DLine_inhale_StartTime.ButtonUp.RoundSize = 10
        Me.ud_DLine_inhale_StartTime.ButtonUp.SafeInterval = 100
        Me.ud_DLine_inhale_StartTime.ButtonUp.Size = New System.Drawing.Size(30, 27)
        Me.ud_DLine_inhale_StartTime.ButtonUp.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_DLine_inhale_StartTime.ButtonUp.TabIndex = 1
        Me.ud_DLine_inhale_StartTime.ButtonUp.Text = Nothing
        Me.ud_DLine_inhale_StartTime.ButtonUp.TextColor = System.Drawing.Color.White
        Me.ud_DLine_inhale_StartTime.ButtonUp.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_DLine_inhale_StartTime.ButtonUp.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_DLine_inhale_StartTime.ButtonUp.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_DLine_inhale_StartTime.ButtonUp.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        Me.ud_DLine_inhale_StartTime.DataSource = Nothing
        Me.ud_DLine_inhale_StartTime.Font = New System.Drawing.Font("Tahoma", 16.0!, System.Drawing.FontStyle.Bold)
        Me.ud_DLine_inhale_StartTime.FormatString = ""
        Me.ud_DLine_inhale_StartTime.Increment = New Decimal(New Integer() {1, 0, 0, 0})
        Me.ud_DLine_inhale_StartTime.LayoutStyle = SmartX.SmartUpDown.LAYOUTSTYPES.CUSTOM
        Me.ud_DLine_inhale_StartTime.Location = New System.Drawing.Point(189, 105)
        Me.ud_DLine_inhale_StartTime.Maximum = New Decimal(New Integer() {15, 0, 0, 0})
        Me.ud_DLine_inhale_StartTime.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.ud_DLine_inhale_StartTime.Name = "ud_DLine_inhale_StartTime"
        Me.ud_DLine_inhale_StartTime.OverlapOptimize = True
        Me.ud_DLine_inhale_StartTime.RepeatInterval = 100
        Me.ud_DLine_inhale_StartTime.RepeatIntervalAccelerate = Nothing
        Me.ud_DLine_inhale_StartTime.SafeInterval = 100
        Me.ud_DLine_inhale_StartTime.SelectItemIndex = 0
        Me.ud_DLine_inhale_StartTime.Size = New System.Drawing.Size(110, 32)
        Me.ud_DLine_inhale_StartTime.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_DLine_inhale_StartTime.TabIndex = 263
        Me.ud_DLine_inhale_StartTime.TextColor = System.Drawing.Color.Red
        Me.ud_DLine_inhale_StartTime.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_DLine_inhale_StartTime.TextHAlign = SmartX.SmartUpDown.TextHorAlign.Right
        Me.ud_DLine_inhale_StartTime.TextHeight = 30
        Me.ud_DLine_inhale_StartTime.TextLabelBoundaryLine = True
        Me.ud_DLine_inhale_StartTime.TextLocation = New System.Drawing.Point(0, 0)
        Me.ud_DLine_inhale_StartTime.TextVAlign = SmartX.SmartUpDown.TextVerAlign.Middle
        Me.ud_DLine_inhale_StartTime.TextWidth = 45
        Me.ud_DLine_inhale_StartTime.Units = ""
        Me.ud_DLine_inhale_StartTime.UpDownButtonSize = 30
        Me.ud_DLine_inhale_StartTime.Value = New Decimal(New Integer() {1, 0, 0, 0})
        Me.ud_DLine_inhale_StartTime.ValueItems = Nothing
        '
        'btn_save_supply
        '
        Me.btn_save_supply.BackGround = Nothing
        Me.btn_save_supply.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_save_supply.ButtonColor = System.Drawing.Color.Gray
        Me.btn_save_supply.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_save_supply.ButtonImageAutoSize = True
        Me.btn_save_supply.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_save_supply.ButtonText = ""
        Me.btn_save_supply.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_save_supply.GroupID = 0
        Me.btn_save_supply.ImageDisable = Nothing
        Me.btn_save_supply.ImageDown = CType(resources.GetObject("btn_save_supply.ImageDown"), System.Drawing.Image)
        Me.btn_save_supply.ImageUp = CType(resources.GetObject("btn_save_supply.ImageUp"), System.Drawing.Image)
        Me.btn_save_supply.Location = New System.Drawing.Point(621, 408)
        Me.btn_save_supply.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_save_supply.Name = "btn_save_supply"
        Me.btn_save_supply.NestedClickEventPrevent = False
        Me.btn_save_supply.OutlinePixel = 1
        Me.btn_save_supply.OverlapOptimize = True
        Me.btn_save_supply.RepeatInterval = 200
        Me.btn_save_supply.RepeatIntervalAccelerate = Nothing
        Me.btn_save_supply.RoundSize = 10
        Me.btn_save_supply.SafeInterval = 200
        Me.btn_save_supply.Size = New System.Drawing.Size(75, 65)
        Me.btn_save_supply.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_save_supply.TabIndex = 3
        Me.btn_save_supply.Text = Nothing
        Me.btn_save_supply.TextColor = System.Drawing.Color.Black
        Me.btn_save_supply.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_save_supply.TextDownColor = System.Drawing.Color.White
        Me.btn_save_supply.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_save_supply.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_back3
        '
        Me.btn_back3.BackGround = Nothing
        Me.btn_back3.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_back3.ButtonColor = System.Drawing.Color.Gray
        Me.btn_back3.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_back3.ButtonImageAutoSize = True
        Me.btn_back3.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_back3.ButtonText = ""
        Me.btn_back3.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_back3.GroupID = 0
        Me.btn_back3.ImageDisable = Nothing
        Me.btn_back3.ImageDown = CType(resources.GetObject("btn_back3.ImageDown"), System.Drawing.Image)
        Me.btn_back3.ImageUp = CType(resources.GetObject("btn_back3.ImageUp"), System.Drawing.Image)
        Me.btn_back3.Location = New System.Drawing.Point(700, 408)
        Me.btn_back3.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_back3.Name = "btn_back3"
        Me.btn_back3.NestedClickEventPrevent = False
        Me.btn_back3.OutlinePixel = 1
        Me.btn_back3.OverlapOptimize = True
        Me.btn_back3.RepeatInterval = 200
        Me.btn_back3.RepeatIntervalAccelerate = Nothing
        Me.btn_back3.RoundSize = 10
        Me.btn_back3.SafeInterval = 200
        Me.btn_back3.Size = New System.Drawing.Size(93, 65)
        Me.btn_back3.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_back3.TabIndex = 2
        Me.btn_back3.Text = Nothing
        Me.btn_back3.TextColor = System.Drawing.Color.Black
        Me.btn_back3.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_back3.TextDownColor = System.Drawing.Color.White
        Me.btn_back3.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_back3.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'innerForm_ControlMode
        '
        Me.innerForm_ControlMode.BackGroundFillStyle = SmartXUIBase.SmartUIControlFormBase.BackGroundFillStyles.SolidColor_BackGroundColor
        Me.innerForm_ControlMode.BackImage = CType(resources.GetObject("innerForm_ControlMode.BackImage"), System.Drawing.Image)
        Me.innerForm_ControlMode.CenterLocation = False
        Me.innerForm_ControlMode.Controls.Add(Me.cb_supply_time)
        Me.innerForm_ControlMode.Controls.Add(Me.cb_supply_mix)
        Me.innerForm_ControlMode.Controls.Add(Me.pb_SelfControl_12)
        Me.innerForm_ControlMode.Controls.Add(Me.pb_SelfControl_11)
        Me.innerForm_ControlMode.Controls.Add(Me.pb_SelfControl_10)
        Me.innerForm_ControlMode.Controls.Add(Me.pb_SelfControl_9)
        Me.innerForm_ControlMode.Controls.Add(Me.pb_SelfControl_8)
        Me.innerForm_ControlMode.Controls.Add(Me.pb_SelfControl_7)
        Me.innerForm_ControlMode.Controls.Add(Me.pb_SelfControl_2)
        Me.innerForm_ControlMode.Controls.Add(Me.pb_SelfControl_3)
        Me.innerForm_ControlMode.Controls.Add(Me.pb_SelfControl_6)
        Me.innerForm_ControlMode.Controls.Add(Me.pb_SelfControl_5)
        Me.innerForm_ControlMode.Controls.Add(Me.pb_SelfControl_4)
        Me.innerForm_ControlMode.Controls.Add(Me.pb_SelfControl_1)
        Me.innerForm_ControlMode.Controls.Add(Me.PictureBox13)
        Me.innerForm_ControlMode.Controls.Add(Me.PictureBox14)
        Me.innerForm_ControlMode.Controls.Add(Me.btn_Oncesupply_2)
        Me.innerForm_ControlMode.Controls.Add(Me.btn_Oncesupply_1)
        Me.innerForm_ControlMode.Controls.Add(Me.radio_Control_Self)
        Me.innerForm_ControlMode.Controls.Add(Me.btn_set_detail_1)
        Me.innerForm_ControlMode.Controls.Add(Me.btn_Oncesupply_3)
        Me.innerForm_ControlMode.Controls.Add(Me.cb_SelfControl_Area12)
        Me.innerForm_ControlMode.Controls.Add(Me.cb_SelfControl_Area11)
        Me.innerForm_ControlMode.Controls.Add(Me.cb_SelfControl_Area10)
        Me.innerForm_ControlMode.Controls.Add(Me.cb_SelfControl_Area9)
        Me.innerForm_ControlMode.Controls.Add(Me.cb_SelfControl_Area8)
        Me.innerForm_ControlMode.Controls.Add(Me.cb_SelfControl_Area7)
        Me.innerForm_ControlMode.Controls.Add(Me.cb_SelfControl_Area6)
        Me.innerForm_ControlMode.Controls.Add(Me.cb_SelfControl_Area5)
        Me.innerForm_ControlMode.Controls.Add(Me.cb_SelfControl_Area4)
        Me.innerForm_ControlMode.Controls.Add(Me.cb_SelfControl_Area3)
        Me.innerForm_ControlMode.Controls.Add(Me.cb_SelfControl_Area2)
        Me.innerForm_ControlMode.Controls.Add(Me.cb_SelfControl_Area1)
        Me.innerForm_ControlMode.Controls.Add(Me.radio_Control_Time)
        Me.innerForm_ControlMode.Controls.Add(Me.radio_Control_Mix)
        Me.innerForm_ControlMode.Controls.Add(Me.radio_supply_meter)
        Me.innerForm_ControlMode.Controls.Add(Me.radio_supply_Time)
        Me.innerForm_ControlMode.Controls.Add(Me.btn_save_ControlMode)
        Me.innerForm_ControlMode.Controls.Add(Me.btn_back2)
        Me.innerForm_ControlMode.Controls.Add(Me.btn_set_detail_2)
        Me.innerForm_ControlMode.GradationColorBottom = System.Drawing.Color.Gray
        Me.innerForm_ControlMode.GradationColorTop = System.Drawing.Color.White
        Me.innerForm_ControlMode.LCDDirection = SmartXUIBase.SmartUIControlFormBase.LCDDIRECTIONS.HORIZONTAL
        Me.innerForm_ControlMode.LCDSize = SmartXUIBase.SmartUIControlFormBase.LCDRESOLUTION.LCD800X480
        Me.innerForm_ControlMode.Location = New System.Drawing.Point(1640, 0)
        Me.innerForm_ControlMode.Mode = SmartXUIBase.SmartUIControlFormBase.RUNMODE.DEVELOPER
        Me.innerForm_ControlMode.Name = "innerForm_ControlMode"
        Me.innerForm_ControlMode.PasswordDialog.AdminPassword = "123"
        Me.innerForm_ControlMode.PasswordDialog.Title = "관리자 비밀번호를 입력하세요"
        Me.innerForm_ControlMode.Size = New System.Drawing.Size(800, 480)
        Me.innerForm_ControlMode.SpecialFunctionClickMode = SmartXUIBase.SmartUIControlFormBase.SpecialFunctionClickModeType.SpecialFunctionClickEvent
        Me.innerForm_ControlMode.SpecialFunctionClickPointSize = 100
        '
        'cb_supply_time
        '
        Me.cb_supply_time.BackGround = Me.innerForm_ControlMode
        Me.cb_supply_time.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_time.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_time.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_time.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_time.CheckBoxSymbolSize = 16
        Me.cb_supply_time.Checked = False
        Me.cb_supply_time.CheckLineWidth = 3
        Me.cb_supply_time.ImageCheckBox = Nothing
        Me.cb_supply_time.ImageUnCheckBox = Nothing
        Me.cb_supply_time.Location = New System.Drawing.Point(683, 367)
        Me.cb_supply_time.Name = "cb_supply_time"
        Me.cb_supply_time.OverlapOptimize = True
        Me.cb_supply_time.Size = New System.Drawing.Size(66, 18)
        Me.cb_supply_time.TabIndex = 33
        Me.cb_supply_time.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_time.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_time.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_mix
        '
        Me.cb_supply_mix.BackGround = Me.innerForm_ControlMode
        Me.cb_supply_mix.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_mix.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_mix.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_mix.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_mix.CheckBoxSymbolSize = 16
        Me.cb_supply_mix.Checked = False
        Me.cb_supply_mix.CheckLineWidth = 3
        Me.cb_supply_mix.ImageCheckBox = Nothing
        Me.cb_supply_mix.ImageUnCheckBox = Nothing
        Me.cb_supply_mix.Location = New System.Drawing.Point(683, 342)
        Me.cb_supply_mix.Name = "cb_supply_mix"
        Me.cb_supply_mix.OverlapOptimize = True
        Me.cb_supply_mix.Size = New System.Drawing.Size(66, 18)
        Me.cb_supply_mix.TabIndex = 32
        Me.cb_supply_mix.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_mix.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_mix.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'pb_SelfControl_12
        '
        Me.pb_SelfControl_12.BackColor = System.Drawing.Color.Lime
        Me.pb_SelfControl_12.Location = New System.Drawing.Point(669, 276)
        Me.pb_SelfControl_12.Name = "pb_SelfControl_12"
        Me.pb_SelfControl_12.Size = New System.Drawing.Size(12, 20)
        '
        'pb_SelfControl_11
        '
        Me.pb_SelfControl_11.BackColor = System.Drawing.Color.Lime
        Me.pb_SelfControl_11.Location = New System.Drawing.Point(669, 245)
        Me.pb_SelfControl_11.Name = "pb_SelfControl_11"
        Me.pb_SelfControl_11.Size = New System.Drawing.Size(12, 20)
        '
        'pb_SelfControl_10
        '
        Me.pb_SelfControl_10.BackColor = System.Drawing.Color.Lime
        Me.pb_SelfControl_10.Location = New System.Drawing.Point(669, 212)
        Me.pb_SelfControl_10.Name = "pb_SelfControl_10"
        Me.pb_SelfControl_10.Size = New System.Drawing.Size(12, 20)
        '
        'pb_SelfControl_9
        '
        Me.pb_SelfControl_9.BackColor = System.Drawing.Color.Lime
        Me.pb_SelfControl_9.Location = New System.Drawing.Point(669, 183)
        Me.pb_SelfControl_9.Name = "pb_SelfControl_9"
        Me.pb_SelfControl_9.Size = New System.Drawing.Size(12, 20)
        '
        'pb_SelfControl_8
        '
        Me.pb_SelfControl_8.BackColor = System.Drawing.Color.Lime
        Me.pb_SelfControl_8.Location = New System.Drawing.Point(669, 150)
        Me.pb_SelfControl_8.Name = "pb_SelfControl_8"
        Me.pb_SelfControl_8.Size = New System.Drawing.Size(12, 20)
        '
        'pb_SelfControl_7
        '
        Me.pb_SelfControl_7.BackColor = System.Drawing.Color.Lime
        Me.pb_SelfControl_7.Location = New System.Drawing.Point(669, 121)
        Me.pb_SelfControl_7.Name = "pb_SelfControl_7"
        Me.pb_SelfControl_7.Size = New System.Drawing.Size(12, 20)
        '
        'pb_SelfControl_2
        '
        Me.pb_SelfControl_2.BackColor = System.Drawing.Color.Lime
        Me.pb_SelfControl_2.Location = New System.Drawing.Point(575, 149)
        Me.pb_SelfControl_2.Name = "pb_SelfControl_2"
        Me.pb_SelfControl_2.Size = New System.Drawing.Size(12, 20)
        '
        'pb_SelfControl_3
        '
        Me.pb_SelfControl_3.BackColor = System.Drawing.Color.Lime
        Me.pb_SelfControl_3.Location = New System.Drawing.Point(575, 183)
        Me.pb_SelfControl_3.Name = "pb_SelfControl_3"
        Me.pb_SelfControl_3.Size = New System.Drawing.Size(12, 20)
        '
        'pb_SelfControl_6
        '
        Me.pb_SelfControl_6.BackColor = System.Drawing.Color.Lime
        Me.pb_SelfControl_6.Location = New System.Drawing.Point(575, 276)
        Me.pb_SelfControl_6.Name = "pb_SelfControl_6"
        Me.pb_SelfControl_6.Size = New System.Drawing.Size(12, 20)
        '
        'pb_SelfControl_5
        '
        Me.pb_SelfControl_5.BackColor = System.Drawing.Color.Lime
        Me.pb_SelfControl_5.Location = New System.Drawing.Point(575, 245)
        Me.pb_SelfControl_5.Name = "pb_SelfControl_5"
        Me.pb_SelfControl_5.Size = New System.Drawing.Size(12, 20)
        '
        'pb_SelfControl_4
        '
        Me.pb_SelfControl_4.BackColor = System.Drawing.Color.Lime
        Me.pb_SelfControl_4.Location = New System.Drawing.Point(575, 214)
        Me.pb_SelfControl_4.Name = "pb_SelfControl_4"
        Me.pb_SelfControl_4.Size = New System.Drawing.Size(12, 20)
        '
        'pb_SelfControl_1
        '
        Me.pb_SelfControl_1.BackColor = System.Drawing.Color.Lime
        Me.pb_SelfControl_1.Location = New System.Drawing.Point(575, 121)
        Me.pb_SelfControl_1.Name = "pb_SelfControl_1"
        Me.pb_SelfControl_1.Size = New System.Drawing.Size(12, 20)
        '
        'PictureBox13
        '
        Me.PictureBox13.BackColor = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(145, Byte), Integer), CType(CType(6, Byte), Integer))
        Me.PictureBox13.Location = New System.Drawing.Point(704, 308)
        Me.PictureBox13.Name = "PictureBox13"
        Me.PictureBox13.Size = New System.Drawing.Size(12, 20)
        '
        'PictureBox14
        '
        Me.PictureBox14.BackColor = System.Drawing.Color.Lime
        Me.PictureBox14.Location = New System.Drawing.Point(646, 308)
        Me.PictureBox14.Name = "PictureBox14"
        Me.PictureBox14.Size = New System.Drawing.Size(12, 20)
        '
        'btn_Oncesupply_2
        '
        Me.btn_Oncesupply_2.BackGround = Nothing
        Me.btn_Oncesupply_2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_Oncesupply_2.ButtonColor = System.Drawing.Color.Gray
        Me.btn_Oncesupply_2.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_Oncesupply_2.ButtonImageAutoSize = True
        Me.btn_Oncesupply_2.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_Oncesupply_2.ButtonText = ""
        Me.btn_Oncesupply_2.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_Oncesupply_2.GroupID = 0
        Me.btn_Oncesupply_2.ImageDisable = Nothing
        Me.btn_Oncesupply_2.ImageDown = CType(resources.GetObject("btn_Oncesupply_2.ImageDown"), System.Drawing.Image)
        Me.btn_Oncesupply_2.ImageUp = CType(resources.GetObject("btn_Oncesupply_2.ImageUp"), System.Drawing.Image)
        Me.btn_Oncesupply_2.Location = New System.Drawing.Point(406, 343)
        Me.btn_Oncesupply_2.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_Oncesupply_2.Name = "btn_Oncesupply_2"
        Me.btn_Oncesupply_2.NestedClickEventPrevent = False
        Me.btn_Oncesupply_2.OutlinePixel = 1
        Me.btn_Oncesupply_2.OverlapOptimize = True
        Me.btn_Oncesupply_2.RepeatInterval = 200
        Me.btn_Oncesupply_2.RepeatIntervalAccelerate = Nothing
        Me.btn_Oncesupply_2.RoundSize = 10
        Me.btn_Oncesupply_2.SafeInterval = 200
        Me.btn_Oncesupply_2.Size = New System.Drawing.Size(78, 33)
        Me.btn_Oncesupply_2.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_Oncesupply_2.TabIndex = 31
        Me.btn_Oncesupply_2.Text = Nothing
        Me.btn_Oncesupply_2.TextColor = System.Drawing.Color.Black
        Me.btn_Oncesupply_2.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_Oncesupply_2.TextDownColor = System.Drawing.Color.White
        Me.btn_Oncesupply_2.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_Oncesupply_2.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_Oncesupply_1
        '
        Me.btn_Oncesupply_1.BackGround = Nothing
        Me.btn_Oncesupply_1.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_Oncesupply_1.ButtonColor = System.Drawing.Color.Gray
        Me.btn_Oncesupply_1.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_Oncesupply_1.ButtonImageAutoSize = True
        Me.btn_Oncesupply_1.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_Oncesupply_1.ButtonText = ""
        Me.btn_Oncesupply_1.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_Oncesupply_1.GroupID = 0
        Me.btn_Oncesupply_1.ImageDisable = Nothing
        Me.btn_Oncesupply_1.ImageDown = CType(resources.GetObject("btn_Oncesupply_1.ImageDown"), System.Drawing.Image)
        Me.btn_Oncesupply_1.ImageUp = CType(resources.GetObject("btn_Oncesupply_1.ImageUp"), System.Drawing.Image)
        Me.btn_Oncesupply_1.Location = New System.Drawing.Point(141, 343)
        Me.btn_Oncesupply_1.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_Oncesupply_1.Name = "btn_Oncesupply_1"
        Me.btn_Oncesupply_1.NestedClickEventPrevent = False
        Me.btn_Oncesupply_1.OutlinePixel = 1
        Me.btn_Oncesupply_1.OverlapOptimize = True
        Me.btn_Oncesupply_1.RepeatInterval = 200
        Me.btn_Oncesupply_1.RepeatIntervalAccelerate = Nothing
        Me.btn_Oncesupply_1.RoundSize = 10
        Me.btn_Oncesupply_1.SafeInterval = 200
        Me.btn_Oncesupply_1.Size = New System.Drawing.Size(78, 33)
        Me.btn_Oncesupply_1.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_Oncesupply_1.TabIndex = 30
        Me.btn_Oncesupply_1.Text = Nothing
        Me.btn_Oncesupply_1.TextColor = System.Drawing.Color.Black
        Me.btn_Oncesupply_1.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_Oncesupply_1.TextDownColor = System.Drawing.Color.White
        Me.btn_Oncesupply_1.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_Oncesupply_1.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'radio_Control_Self
        '
        Me.radio_Control_Self.BackGround = Me.innerForm_ControlMode
        Me.radio_Control_Self.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_Control_Self.Checked = True
        Me.radio_Control_Self.GroupID = 20
        Me.radio_Control_Self.ImageCheckRadioButton = Nothing
        Me.radio_Control_Self.ImageUnCheckRadioButton = Nothing
        Me.radio_Control_Self.Location = New System.Drawing.Point(605, 44)
        Me.radio_Control_Self.Name = "radio_Control_Self"
        Me.radio_Control_Self.OutputOnly = False
        Me.radio_Control_Self.OverlapOptimize = True
        Me.radio_Control_Self.RadioBackColor = System.Drawing.Color.White
        Me.radio_Control_Self.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_Control_Self.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_Control_Self.RadioSymbolSize = 20
        Me.radio_Control_Self.Shadow = False
        Me.radio_Control_Self.Size = New System.Drawing.Size(111, 36)
        Me.radio_Control_Self.TabIndex = 29
        Me.radio_Control_Self.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_Control_Self.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_Control_Self.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'btn_set_detail_1
        '
        Me.btn_set_detail_1.BackGround = Nothing
        Me.btn_set_detail_1.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_set_detail_1.ButtonColor = System.Drawing.Color.Gray
        Me.btn_set_detail_1.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_set_detail_1.ButtonImageAutoSize = True
        Me.btn_set_detail_1.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_set_detail_1.ButtonText = ""
        Me.btn_set_detail_1.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_set_detail_1.GroupID = 0
        Me.btn_set_detail_1.ImageDisable = Nothing
        Me.btn_set_detail_1.ImageDown = CType(resources.GetObject("btn_set_detail_1.ImageDown"), System.Drawing.Image)
        Me.btn_set_detail_1.ImageUp = CType(resources.GetObject("btn_set_detail_1.ImageUp"), System.Drawing.Image)
        Me.btn_set_detail_1.Location = New System.Drawing.Point(57, 343)
        Me.btn_set_detail_1.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_set_detail_1.Name = "btn_set_detail_1"
        Me.btn_set_detail_1.NestedClickEventPrevent = False
        Me.btn_set_detail_1.OutlinePixel = 1
        Me.btn_set_detail_1.OverlapOptimize = True
        Me.btn_set_detail_1.RepeatInterval = 200
        Me.btn_set_detail_1.RepeatIntervalAccelerate = Nothing
        Me.btn_set_detail_1.RoundSize = 10
        Me.btn_set_detail_1.SafeInterval = 200
        Me.btn_set_detail_1.Size = New System.Drawing.Size(78, 33)
        Me.btn_set_detail_1.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_set_detail_1.TabIndex = 27
        Me.btn_set_detail_1.Text = Nothing
        Me.btn_set_detail_1.TextColor = System.Drawing.Color.Black
        Me.btn_set_detail_1.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_set_detail_1.TextDownColor = System.Drawing.Color.White
        Me.btn_set_detail_1.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_set_detail_1.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_Oncesupply_3
        '
        Me.btn_Oncesupply_3.BackGround = Nothing
        Me.btn_Oncesupply_3.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_Oncesupply_3.ButtonColor = System.Drawing.Color.Gray
        Me.btn_Oncesupply_3.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_Oncesupply_3.ButtonImageAutoSize = True
        Me.btn_Oncesupply_3.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_Oncesupply_3.ButtonText = ""
        Me.btn_Oncesupply_3.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_Oncesupply_3.GroupID = 0
        Me.btn_Oncesupply_3.ImageDisable = Nothing
        Me.btn_Oncesupply_3.ImageDown = CType(resources.GetObject("btn_Oncesupply_3.ImageDown"), System.Drawing.Image)
        Me.btn_Oncesupply_3.ImageUp = CType(resources.GetObject("btn_Oncesupply_3.ImageUp"), System.Drawing.Image)
        Me.btn_Oncesupply_3.Location = New System.Drawing.Point(559, 349)
        Me.btn_Oncesupply_3.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_Oncesupply_3.Name = "btn_Oncesupply_3"
        Me.btn_Oncesupply_3.NestedClickEventPrevent = False
        Me.btn_Oncesupply_3.OutlinePixel = 1
        Me.btn_Oncesupply_3.OverlapOptimize = True
        Me.btn_Oncesupply_3.RepeatInterval = 200
        Me.btn_Oncesupply_3.RepeatIntervalAccelerate = Nothing
        Me.btn_Oncesupply_3.RoundSize = 10
        Me.btn_Oncesupply_3.SafeInterval = 200
        Me.btn_Oncesupply_3.Size = New System.Drawing.Size(78, 33)
        Me.btn_Oncesupply_3.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_Oncesupply_3.TabIndex = 26
        Me.btn_Oncesupply_3.Text = Nothing
        Me.btn_Oncesupply_3.TextColor = System.Drawing.Color.Black
        Me.btn_Oncesupply_3.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_Oncesupply_3.TextDownColor = System.Drawing.Color.White
        Me.btn_Oncesupply_3.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_Oncesupply_3.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'cb_SelfControl_Area12
        '
        Me.cb_SelfControl_Area12.BackGround = Me.innerForm_ControlMode
        Me.cb_SelfControl_Area12.BackGroundColor = System.Drawing.Color.White
        Me.cb_SelfControl_Area12.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_SelfControl_Area12.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_SelfControl_Area12.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_SelfControl_Area12.CheckBoxSymbolSize = 20
        Me.cb_SelfControl_Area12.Checked = False
        Me.cb_SelfControl_Area12.CheckLineWidth = 3
        Me.cb_SelfControl_Area12.ImageCheckBox = Nothing
        Me.cb_SelfControl_Area12.ImageUnCheckBox = Nothing
        Me.cb_SelfControl_Area12.Location = New System.Drawing.Point(684, 274)
        Me.cb_SelfControl_Area12.Name = "cb_SelfControl_Area12"
        Me.cb_SelfControl_Area12.OverlapOptimize = True
        Me.cb_SelfControl_Area12.Size = New System.Drawing.Size(66, 22)
        Me.cb_SelfControl_Area12.TabIndex = 25
        Me.cb_SelfControl_Area12.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_SelfControl_Area12.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_SelfControl_Area12.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_SelfControl_Area11
        '
        Me.cb_SelfControl_Area11.BackGround = Me.innerForm_ControlMode
        Me.cb_SelfControl_Area11.BackGroundColor = System.Drawing.Color.White
        Me.cb_SelfControl_Area11.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_SelfControl_Area11.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_SelfControl_Area11.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_SelfControl_Area11.CheckBoxSymbolSize = 20
        Me.cb_SelfControl_Area11.Checked = False
        Me.cb_SelfControl_Area11.CheckLineWidth = 3
        Me.cb_SelfControl_Area11.ImageCheckBox = Nothing
        Me.cb_SelfControl_Area11.ImageUnCheckBox = Nothing
        Me.cb_SelfControl_Area11.Location = New System.Drawing.Point(684, 243)
        Me.cb_SelfControl_Area11.Name = "cb_SelfControl_Area11"
        Me.cb_SelfControl_Area11.OverlapOptimize = True
        Me.cb_SelfControl_Area11.Size = New System.Drawing.Size(66, 22)
        Me.cb_SelfControl_Area11.TabIndex = 24
        Me.cb_SelfControl_Area11.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_SelfControl_Area11.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_SelfControl_Area11.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_SelfControl_Area10
        '
        Me.cb_SelfControl_Area10.BackGround = Me.innerForm_ControlMode
        Me.cb_SelfControl_Area10.BackGroundColor = System.Drawing.Color.White
        Me.cb_SelfControl_Area10.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_SelfControl_Area10.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_SelfControl_Area10.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_SelfControl_Area10.CheckBoxSymbolSize = 20
        Me.cb_SelfControl_Area10.Checked = False
        Me.cb_SelfControl_Area10.CheckLineWidth = 3
        Me.cb_SelfControl_Area10.ImageCheckBox = Nothing
        Me.cb_SelfControl_Area10.ImageUnCheckBox = Nothing
        Me.cb_SelfControl_Area10.Location = New System.Drawing.Point(684, 212)
        Me.cb_SelfControl_Area10.Name = "cb_SelfControl_Area10"
        Me.cb_SelfControl_Area10.OverlapOptimize = True
        Me.cb_SelfControl_Area10.Size = New System.Drawing.Size(66, 22)
        Me.cb_SelfControl_Area10.TabIndex = 23
        Me.cb_SelfControl_Area10.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_SelfControl_Area10.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_SelfControl_Area10.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_SelfControl_Area9
        '
        Me.cb_SelfControl_Area9.BackGround = Me.innerForm_ControlMode
        Me.cb_SelfControl_Area9.BackGroundColor = System.Drawing.Color.White
        Me.cb_SelfControl_Area9.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_SelfControl_Area9.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_SelfControl_Area9.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_SelfControl_Area9.CheckBoxSymbolSize = 20
        Me.cb_SelfControl_Area9.Checked = False
        Me.cb_SelfControl_Area9.CheckLineWidth = 3
        Me.cb_SelfControl_Area9.ImageCheckBox = Nothing
        Me.cb_SelfControl_Area9.ImageUnCheckBox = Nothing
        Me.cb_SelfControl_Area9.Location = New System.Drawing.Point(684, 181)
        Me.cb_SelfControl_Area9.Name = "cb_SelfControl_Area9"
        Me.cb_SelfControl_Area9.OverlapOptimize = True
        Me.cb_SelfControl_Area9.Size = New System.Drawing.Size(66, 22)
        Me.cb_SelfControl_Area9.TabIndex = 22
        Me.cb_SelfControl_Area9.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_SelfControl_Area9.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_SelfControl_Area9.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_SelfControl_Area8
        '
        Me.cb_SelfControl_Area8.BackGround = Me.innerForm_ControlMode
        Me.cb_SelfControl_Area8.BackGroundColor = System.Drawing.Color.White
        Me.cb_SelfControl_Area8.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_SelfControl_Area8.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_SelfControl_Area8.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_SelfControl_Area8.CheckBoxSymbolSize = 20
        Me.cb_SelfControl_Area8.Checked = False
        Me.cb_SelfControl_Area8.CheckLineWidth = 3
        Me.cb_SelfControl_Area8.ImageCheckBox = Nothing
        Me.cb_SelfControl_Area8.ImageUnCheckBox = Nothing
        Me.cb_SelfControl_Area8.Location = New System.Drawing.Point(684, 150)
        Me.cb_SelfControl_Area8.Name = "cb_SelfControl_Area8"
        Me.cb_SelfControl_Area8.OverlapOptimize = True
        Me.cb_SelfControl_Area8.Size = New System.Drawing.Size(66, 22)
        Me.cb_SelfControl_Area8.TabIndex = 21
        Me.cb_SelfControl_Area8.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_SelfControl_Area8.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_SelfControl_Area8.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_SelfControl_Area7
        '
        Me.cb_SelfControl_Area7.BackGround = Me.innerForm_ControlMode
        Me.cb_SelfControl_Area7.BackGroundColor = System.Drawing.Color.White
        Me.cb_SelfControl_Area7.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_SelfControl_Area7.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_SelfControl_Area7.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_SelfControl_Area7.CheckBoxSymbolSize = 20
        Me.cb_SelfControl_Area7.Checked = False
        Me.cb_SelfControl_Area7.CheckLineWidth = 3
        Me.cb_SelfControl_Area7.ImageCheckBox = Nothing
        Me.cb_SelfControl_Area7.ImageUnCheckBox = Nothing
        Me.cb_SelfControl_Area7.Location = New System.Drawing.Point(684, 119)
        Me.cb_SelfControl_Area7.Name = "cb_SelfControl_Area7"
        Me.cb_SelfControl_Area7.OverlapOptimize = True
        Me.cb_SelfControl_Area7.Size = New System.Drawing.Size(66, 22)
        Me.cb_SelfControl_Area7.TabIndex = 20
        Me.cb_SelfControl_Area7.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_SelfControl_Area7.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_SelfControl_Area7.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_SelfControl_Area6
        '
        Me.cb_SelfControl_Area6.BackGround = Me.innerForm_ControlMode
        Me.cb_SelfControl_Area6.BackGroundColor = System.Drawing.Color.White
        Me.cb_SelfControl_Area6.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_SelfControl_Area6.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_SelfControl_Area6.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_SelfControl_Area6.CheckBoxSymbolSize = 20
        Me.cb_SelfControl_Area6.Checked = False
        Me.cb_SelfControl_Area6.CheckLineWidth = 3
        Me.cb_SelfControl_Area6.ImageCheckBox = Nothing
        Me.cb_SelfControl_Area6.ImageUnCheckBox = Nothing
        Me.cb_SelfControl_Area6.Location = New System.Drawing.Point(592, 274)
        Me.cb_SelfControl_Area6.Name = "cb_SelfControl_Area6"
        Me.cb_SelfControl_Area6.OverlapOptimize = True
        Me.cb_SelfControl_Area6.Size = New System.Drawing.Size(66, 22)
        Me.cb_SelfControl_Area6.TabIndex = 19
        Me.cb_SelfControl_Area6.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_SelfControl_Area6.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_SelfControl_Area6.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_SelfControl_Area5
        '
        Me.cb_SelfControl_Area5.BackGround = Me.innerForm_ControlMode
        Me.cb_SelfControl_Area5.BackGroundColor = System.Drawing.Color.White
        Me.cb_SelfControl_Area5.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_SelfControl_Area5.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_SelfControl_Area5.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_SelfControl_Area5.CheckBoxSymbolSize = 20
        Me.cb_SelfControl_Area5.Checked = False
        Me.cb_SelfControl_Area5.CheckLineWidth = 3
        Me.cb_SelfControl_Area5.ImageCheckBox = Nothing
        Me.cb_SelfControl_Area5.ImageUnCheckBox = Nothing
        Me.cb_SelfControl_Area5.Location = New System.Drawing.Point(592, 243)
        Me.cb_SelfControl_Area5.Name = "cb_SelfControl_Area5"
        Me.cb_SelfControl_Area5.OverlapOptimize = True
        Me.cb_SelfControl_Area5.Size = New System.Drawing.Size(66, 22)
        Me.cb_SelfControl_Area5.TabIndex = 18
        Me.cb_SelfControl_Area5.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_SelfControl_Area5.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_SelfControl_Area5.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_SelfControl_Area4
        '
        Me.cb_SelfControl_Area4.BackGround = Me.innerForm_ControlMode
        Me.cb_SelfControl_Area4.BackGroundColor = System.Drawing.Color.White
        Me.cb_SelfControl_Area4.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_SelfControl_Area4.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_SelfControl_Area4.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_SelfControl_Area4.CheckBoxSymbolSize = 20
        Me.cb_SelfControl_Area4.Checked = False
        Me.cb_SelfControl_Area4.CheckLineWidth = 3
        Me.cb_SelfControl_Area4.ImageCheckBox = Nothing
        Me.cb_SelfControl_Area4.ImageUnCheckBox = Nothing
        Me.cb_SelfControl_Area4.Location = New System.Drawing.Point(592, 212)
        Me.cb_SelfControl_Area4.Name = "cb_SelfControl_Area4"
        Me.cb_SelfControl_Area4.OverlapOptimize = True
        Me.cb_SelfControl_Area4.Size = New System.Drawing.Size(66, 22)
        Me.cb_SelfControl_Area4.TabIndex = 17
        Me.cb_SelfControl_Area4.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_SelfControl_Area4.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_SelfControl_Area4.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_SelfControl_Area3
        '
        Me.cb_SelfControl_Area3.BackGround = Me.innerForm_ControlMode
        Me.cb_SelfControl_Area3.BackGroundColor = System.Drawing.Color.White
        Me.cb_SelfControl_Area3.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_SelfControl_Area3.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_SelfControl_Area3.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_SelfControl_Area3.CheckBoxSymbolSize = 20
        Me.cb_SelfControl_Area3.Checked = False
        Me.cb_SelfControl_Area3.CheckLineWidth = 3
        Me.cb_SelfControl_Area3.ImageCheckBox = Nothing
        Me.cb_SelfControl_Area3.ImageUnCheckBox = Nothing
        Me.cb_SelfControl_Area3.Location = New System.Drawing.Point(592, 181)
        Me.cb_SelfControl_Area3.Name = "cb_SelfControl_Area3"
        Me.cb_SelfControl_Area3.OverlapOptimize = True
        Me.cb_SelfControl_Area3.Size = New System.Drawing.Size(66, 22)
        Me.cb_SelfControl_Area3.TabIndex = 16
        Me.cb_SelfControl_Area3.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_SelfControl_Area3.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_SelfControl_Area3.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_SelfControl_Area2
        '
        Me.cb_SelfControl_Area2.BackGround = Me.innerForm_ControlMode
        Me.cb_SelfControl_Area2.BackGroundColor = System.Drawing.Color.White
        Me.cb_SelfControl_Area2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_SelfControl_Area2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_SelfControl_Area2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_SelfControl_Area2.CheckBoxSymbolSize = 20
        Me.cb_SelfControl_Area2.Checked = False
        Me.cb_SelfControl_Area2.CheckLineWidth = 3
        Me.cb_SelfControl_Area2.ImageCheckBox = Nothing
        Me.cb_SelfControl_Area2.ImageUnCheckBox = Nothing
        Me.cb_SelfControl_Area2.Location = New System.Drawing.Point(592, 150)
        Me.cb_SelfControl_Area2.Name = "cb_SelfControl_Area2"
        Me.cb_SelfControl_Area2.OverlapOptimize = True
        Me.cb_SelfControl_Area2.Size = New System.Drawing.Size(66, 22)
        Me.cb_SelfControl_Area2.TabIndex = 15
        Me.cb_SelfControl_Area2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_SelfControl_Area2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_SelfControl_Area2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_SelfControl_Area1
        '
        Me.cb_SelfControl_Area1.BackGround = Me.innerForm_ControlMode
        Me.cb_SelfControl_Area1.BackGroundColor = System.Drawing.Color.White
        Me.cb_SelfControl_Area1.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_SelfControl_Area1.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_SelfControl_Area1.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_SelfControl_Area1.CheckBoxSymbolSize = 20
        Me.cb_SelfControl_Area1.Checked = False
        Me.cb_SelfControl_Area1.CheckLineWidth = 3
        Me.cb_SelfControl_Area1.ImageCheckBox = Nothing
        Me.cb_SelfControl_Area1.ImageUnCheckBox = Nothing
        Me.cb_SelfControl_Area1.Location = New System.Drawing.Point(592, 119)
        Me.cb_SelfControl_Area1.Name = "cb_SelfControl_Area1"
        Me.cb_SelfControl_Area1.OverlapOptimize = True
        Me.cb_SelfControl_Area1.Size = New System.Drawing.Size(66, 22)
        Me.cb_SelfControl_Area1.TabIndex = 14
        Me.cb_SelfControl_Area1.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_SelfControl_Area1.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_SelfControl_Area1.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'radio_Control_Time
        '
        Me.radio_Control_Time.BackGround = Me.innerForm_ControlMode
        Me.radio_Control_Time.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_Control_Time.Checked = False
        Me.radio_Control_Time.GroupID = 20
        Me.radio_Control_Time.ImageCheckRadioButton = Nothing
        Me.radio_Control_Time.ImageUnCheckRadioButton = Nothing
        Me.radio_Control_Time.Location = New System.Drawing.Point(343, 44)
        Me.radio_Control_Time.Name = "radio_Control_Time"
        Me.radio_Control_Time.OutputOnly = False
        Me.radio_Control_Time.OverlapOptimize = True
        Me.radio_Control_Time.RadioBackColor = System.Drawing.Color.White
        Me.radio_Control_Time.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_Control_Time.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_Control_Time.RadioSymbolSize = 20
        Me.radio_Control_Time.Shadow = False
        Me.radio_Control_Time.Size = New System.Drawing.Size(111, 36)
        Me.radio_Control_Time.TabIndex = 12
        Me.radio_Control_Time.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_Control_Time.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_Control_Time.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_Control_Mix
        '
        Me.radio_Control_Mix.BackGround = Me.innerForm_ControlMode
        Me.radio_Control_Mix.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_Control_Mix.Checked = False
        Me.radio_Control_Mix.GroupID = 20
        Me.radio_Control_Mix.ImageCheckRadioButton = Nothing
        Me.radio_Control_Mix.ImageUnCheckRadioButton = Nothing
        Me.radio_Control_Mix.Location = New System.Drawing.Point(75, 44)
        Me.radio_Control_Mix.Name = "radio_Control_Mix"
        Me.radio_Control_Mix.OutputOnly = False
        Me.radio_Control_Mix.OverlapOptimize = True
        Me.radio_Control_Mix.RadioBackColor = System.Drawing.Color.White
        Me.radio_Control_Mix.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_Control_Mix.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_Control_Mix.RadioSymbolSize = 20
        Me.radio_Control_Mix.Shadow = False
        Me.radio_Control_Mix.Size = New System.Drawing.Size(111, 36)
        Me.radio_Control_Mix.TabIndex = 11
        Me.radio_Control_Mix.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_Control_Mix.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_Control_Mix.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_supply_meter
        '
        Me.radio_supply_meter.BackGround = Me.innerForm_ControlMode
        Me.radio_supply_meter.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_supply_meter.Checked = False
        Me.radio_supply_meter.GroupID = 21
        Me.radio_supply_meter.ImageCheckRadioButton = Nothing
        Me.radio_supply_meter.ImageUnCheckRadioButton = Nothing
        Me.radio_supply_meter.Location = New System.Drawing.Point(345, 153)
        Me.radio_supply_meter.Name = "radio_supply_meter"
        Me.radio_supply_meter.OutputOnly = False
        Me.radio_supply_meter.OverlapOptimize = True
        Me.radio_supply_meter.RadioBackColor = System.Drawing.Color.White
        Me.radio_supply_meter.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_supply_meter.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_supply_meter.RadioSymbolSize = 20
        Me.radio_supply_meter.Shadow = False
        Me.radio_supply_meter.Size = New System.Drawing.Size(111, 36)
        Me.radio_supply_meter.TabIndex = 10
        Me.radio_supply_meter.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_supply_meter.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_supply_meter.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_supply_Time
        '
        Me.radio_supply_Time.BackGround = Me.innerForm_ControlMode
        Me.radio_supply_Time.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_supply_Time.Checked = False
        Me.radio_supply_Time.GroupID = 21
        Me.radio_supply_Time.ImageCheckRadioButton = Nothing
        Me.radio_supply_Time.ImageUnCheckRadioButton = Nothing
        Me.radio_supply_Time.Location = New System.Drawing.Point(344, 100)
        Me.radio_supply_Time.Name = "radio_supply_Time"
        Me.radio_supply_Time.OutputOnly = False
        Me.radio_supply_Time.OverlapOptimize = True
        Me.radio_supply_Time.RadioBackColor = System.Drawing.Color.White
        Me.radio_supply_Time.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_supply_Time.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_supply_Time.RadioSymbolSize = 20
        Me.radio_supply_Time.Shadow = False
        Me.radio_supply_Time.Size = New System.Drawing.Size(111, 36)
        Me.radio_supply_Time.TabIndex = 9
        Me.radio_supply_Time.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_supply_Time.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_supply_Time.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'btn_save_ControlMode
        '
        Me.btn_save_ControlMode.BackGround = Nothing
        Me.btn_save_ControlMode.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_save_ControlMode.ButtonColor = System.Drawing.Color.Gray
        Me.btn_save_ControlMode.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_save_ControlMode.ButtonImageAutoSize = True
        Me.btn_save_ControlMode.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_save_ControlMode.ButtonText = ""
        Me.btn_save_ControlMode.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_save_ControlMode.GroupID = 0
        Me.btn_save_ControlMode.ImageDisable = Nothing
        Me.btn_save_ControlMode.ImageDown = CType(resources.GetObject("btn_save_ControlMode.ImageDown"), System.Drawing.Image)
        Me.btn_save_ControlMode.ImageUp = CType(resources.GetObject("btn_save_ControlMode.ImageUp"), System.Drawing.Image)
        Me.btn_save_ControlMode.Location = New System.Drawing.Point(621, 408)
        Me.btn_save_ControlMode.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_save_ControlMode.Name = "btn_save_ControlMode"
        Me.btn_save_ControlMode.NestedClickEventPrevent = False
        Me.btn_save_ControlMode.OutlinePixel = 1
        Me.btn_save_ControlMode.OverlapOptimize = True
        Me.btn_save_ControlMode.RepeatInterval = 200
        Me.btn_save_ControlMode.RepeatIntervalAccelerate = Nothing
        Me.btn_save_ControlMode.RoundSize = 10
        Me.btn_save_ControlMode.SafeInterval = 200
        Me.btn_save_ControlMode.Size = New System.Drawing.Size(75, 65)
        Me.btn_save_ControlMode.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_save_ControlMode.TabIndex = 5
        Me.btn_save_ControlMode.Text = Nothing
        Me.btn_save_ControlMode.TextColor = System.Drawing.Color.Black
        Me.btn_save_ControlMode.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_save_ControlMode.TextDownColor = System.Drawing.Color.White
        Me.btn_save_ControlMode.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_save_ControlMode.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_back2
        '
        Me.btn_back2.BackGround = Nothing
        Me.btn_back2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_back2.ButtonColor = System.Drawing.Color.Gray
        Me.btn_back2.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_back2.ButtonImageAutoSize = True
        Me.btn_back2.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_back2.ButtonText = ""
        Me.btn_back2.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_back2.GroupID = 0
        Me.btn_back2.ImageDisable = Nothing
        Me.btn_back2.ImageDown = CType(resources.GetObject("btn_back2.ImageDown"), System.Drawing.Image)
        Me.btn_back2.ImageUp = CType(resources.GetObject("btn_back2.ImageUp"), System.Drawing.Image)
        Me.btn_back2.Location = New System.Drawing.Point(700, 408)
        Me.btn_back2.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_back2.Name = "btn_back2"
        Me.btn_back2.NestedClickEventPrevent = False
        Me.btn_back2.OutlinePixel = 1
        Me.btn_back2.OverlapOptimize = True
        Me.btn_back2.RepeatInterval = 200
        Me.btn_back2.RepeatIntervalAccelerate = Nothing
        Me.btn_back2.RoundSize = 10
        Me.btn_back2.SafeInterval = 200
        Me.btn_back2.Size = New System.Drawing.Size(93, 65)
        Me.btn_back2.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_back2.TabIndex = 4
        Me.btn_back2.Text = Nothing
        Me.btn_back2.TextColor = System.Drawing.Color.Black
        Me.btn_back2.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_back2.TextDownColor = System.Drawing.Color.White
        Me.btn_back2.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_back2.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_set_detail_2
        '
        Me.btn_set_detail_2.BackGround = Nothing
        Me.btn_set_detail_2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_set_detail_2.ButtonColor = System.Drawing.Color.Gray
        Me.btn_set_detail_2.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_set_detail_2.ButtonImageAutoSize = True
        Me.btn_set_detail_2.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_set_detail_2.ButtonText = ""
        Me.btn_set_detail_2.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_set_detail_2.GroupID = 0
        Me.btn_set_detail_2.ImageDisable = Nothing
        Me.btn_set_detail_2.ImageDown = CType(resources.GetObject("btn_set_detail_2.ImageDown"), System.Drawing.Image)
        Me.btn_set_detail_2.ImageUp = CType(resources.GetObject("btn_set_detail_2.ImageUp"), System.Drawing.Image)
        Me.btn_set_detail_2.Location = New System.Drawing.Point(323, 343)
        Me.btn_set_detail_2.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_set_detail_2.Name = "btn_set_detail_2"
        Me.btn_set_detail_2.NestedClickEventPrevent = False
        Me.btn_set_detail_2.OutlinePixel = 1
        Me.btn_set_detail_2.OverlapOptimize = True
        Me.btn_set_detail_2.RepeatInterval = 200
        Me.btn_set_detail_2.RepeatIntervalAccelerate = Nothing
        Me.btn_set_detail_2.RoundSize = 10
        Me.btn_set_detail_2.SafeInterval = 200
        Me.btn_set_detail_2.Size = New System.Drawing.Size(78, 33)
        Me.btn_set_detail_2.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_set_detail_2.TabIndex = 28
        Me.btn_set_detail_2.Text = Nothing
        Me.btn_set_detail_2.TextColor = System.Drawing.Color.Black
        Me.btn_set_detail_2.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_set_detail_2.TextDownColor = System.Drawing.Color.White
        Me.btn_set_detail_2.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_set_detail_2.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'innerForm_AreaSet
        '
        Me.innerForm_AreaSet.BackGroundFillStyle = SmartXUIBase.SmartUIControlFormBase.BackGroundFillStyles.SolidColor_BackGroundColor
        Me.innerForm_AreaSet.BackImage = CType(resources.GetObject("innerForm_AreaSet.BackImage"), System.Drawing.Image)
        Me.innerForm_AreaSet.CenterLocation = False
        Me.innerForm_AreaSet.Controls.Add(Me.pb_ready_12)
        Me.innerForm_AreaSet.Controls.Add(Me.pb_ready_11)
        Me.innerForm_AreaSet.Controls.Add(Me.pb_ready_10)
        Me.innerForm_AreaSet.Controls.Add(Me.pb_ready_9)
        Me.innerForm_AreaSet.Controls.Add(Me.pb_ready_8)
        Me.innerForm_AreaSet.Controls.Add(Me.pb_ready_7)
        Me.innerForm_AreaSet.Controls.Add(Me.pb_ready_6)
        Me.innerForm_AreaSet.Controls.Add(Me.pb_ready_5)
        Me.innerForm_AreaSet.Controls.Add(Me.pb_ready_4)
        Me.innerForm_AreaSet.Controls.Add(Me.pb_ready_3)
        Me.innerForm_AreaSet.Controls.Add(Me.pb_ready_2)
        Me.innerForm_AreaSet.Controls.Add(Me.pb_ready_1)
        Me.innerForm_AreaSet.Controls.Add(Me.pb_wash_12)
        Me.innerForm_AreaSet.Controls.Add(Me.pb_wash_11)
        Me.innerForm_AreaSet.Controls.Add(Me.pb_wash_10)
        Me.innerForm_AreaSet.Controls.Add(Me.pb_wash_9)
        Me.innerForm_AreaSet.Controls.Add(Me.pb_wash_8)
        Me.innerForm_AreaSet.Controls.Add(Me.pb_wash_7)
        Me.innerForm_AreaSet.Controls.Add(Me.pb_wash_6)
        Me.innerForm_AreaSet.Controls.Add(Me.pb_wash_5)
        Me.innerForm_AreaSet.Controls.Add(Me.pb_wash_4)
        Me.innerForm_AreaSet.Controls.Add(Me.pb_wash_3)
        Me.innerForm_AreaSet.Controls.Add(Me.pb_wash_2)
        Me.innerForm_AreaSet.Controls.Add(Me.btn_sameBefore)
        Me.innerForm_AreaSet.Controls.Add(Me.cb_ReadyTime)
        Me.innerForm_AreaSet.Controls.Add(Me.cb_Wash)
        Me.innerForm_AreaSet.Controls.Add(Me.ud_SupplySetting_OneSupply)
        Me.innerForm_AreaSet.Controls.Add(Me.ud_SupplySetting_PortCount)
        Me.innerForm_AreaSet.Controls.Add(Me.label_AreaChange12)
        Me.innerForm_AreaSet.Controls.Add(Me.label_AreaChange10)
        Me.innerForm_AreaSet.Controls.Add(Me.label_AreaChange11)
        Me.innerForm_AreaSet.Controls.Add(Me.label_AreaChange9)
        Me.innerForm_AreaSet.Controls.Add(Me.label_AreaChange8)
        Me.innerForm_AreaSet.Controls.Add(Me.label_AreaChange6)
        Me.innerForm_AreaSet.Controls.Add(Me.label_AreaChange7)
        Me.innerForm_AreaSet.Controls.Add(Me.label_AreaChange5)
        Me.innerForm_AreaSet.Controls.Add(Me.label_AreaChange4)
        Me.innerForm_AreaSet.Controls.Add(Me.label_AreaChange3)
        Me.innerForm_AreaSet.Controls.Add(Me.label_AreaChange2)
        Me.innerForm_AreaSet.Controls.Add(Me.label_AreaChange1)
        Me.innerForm_AreaSet.Controls.Add(Me.ud_WashTime)
        Me.innerForm_AreaSet.Controls.Add(Me.ud_ReadyTime)
        Me.innerForm_AreaSet.Controls.Add(Me.cb_ec_DLine_Check)
        Me.innerForm_AreaSet.Controls.Add(Me.cb_ph_CLine_Check)
        Me.innerForm_AreaSet.Controls.Add(Me.ud_ecValue_Setting)
        Me.innerForm_AreaSet.Controls.Add(Me.cb_ec_ELine_Check)
        Me.innerForm_AreaSet.Controls.Add(Me.cb_ph_DLine_Check)
        Me.innerForm_AreaSet.Controls.Add(Me.cb_ec_BLine_Check)
        Me.innerForm_AreaSet.Controls.Add(Me.cb_ec_ALine_Check)
        Me.innerForm_AreaSet.Controls.Add(Me.pb_areaSet_12)
        Me.innerForm_AreaSet.Controls.Add(Me.pb_areaSet_11)
        Me.innerForm_AreaSet.Controls.Add(Me.pb_areaSet_10)
        Me.innerForm_AreaSet.Controls.Add(Me.pb_areaSet_9)
        Me.innerForm_AreaSet.Controls.Add(Me.pb_areaSet_8)
        Me.innerForm_AreaSet.Controls.Add(Me.pb_areaSet_7)
        Me.innerForm_AreaSet.Controls.Add(Me.pb_areaSet_2)
        Me.innerForm_AreaSet.Controls.Add(Me.pb_areaSet_3)
        Me.innerForm_AreaSet.Controls.Add(Me.pb_areaSet_6)
        Me.innerForm_AreaSet.Controls.Add(Me.pb_areaSet_5)
        Me.innerForm_AreaSet.Controls.Add(Me.pb_areaSet_4)
        Me.innerForm_AreaSet.Controls.Add(Me.pb_areaSet_1)
        Me.innerForm_AreaSet.Controls.Add(Me.pb_wash_1)
        Me.innerForm_AreaSet.Controls.Add(Me.label_area)
        Me.innerForm_AreaSet.Controls.Add(Me.radio_TimeSupply)
        Me.innerForm_AreaSet.Controls.Add(Me.radio_MeterSupply)
        Me.innerForm_AreaSet.Controls.Add(Me.label_Supply_area12)
        Me.innerForm_AreaSet.Controls.Add(Me.label_Supply_area11)
        Me.innerForm_AreaSet.Controls.Add(Me.label_Supply_area10)
        Me.innerForm_AreaSet.Controls.Add(Me.label_Supply_area9)
        Me.innerForm_AreaSet.Controls.Add(Me.label_Supply_area8)
        Me.innerForm_AreaSet.Controls.Add(Me.label_Supply_area7)
        Me.innerForm_AreaSet.Controls.Add(Me.label_Supply_area6)
        Me.innerForm_AreaSet.Controls.Add(Me.label_Supply_area5)
        Me.innerForm_AreaSet.Controls.Add(Me.label_Supply_area4)
        Me.innerForm_AreaSet.Controls.Add(Me.label_Supply_area3)
        Me.innerForm_AreaSet.Controls.Add(Me.label_Supply_area2)
        Me.innerForm_AreaSet.Controls.Add(Me.label_Supply_area1)
        Me.innerForm_AreaSet.Controls.Add(Me.label_pH_area12)
        Me.innerForm_AreaSet.Controls.Add(Me.label_pH_area11)
        Me.innerForm_AreaSet.Controls.Add(Me.label_pH_area10)
        Me.innerForm_AreaSet.Controls.Add(Me.label_pH_area9)
        Me.innerForm_AreaSet.Controls.Add(Me.label_pH_area8)
        Me.innerForm_AreaSet.Controls.Add(Me.label_pH_area7)
        Me.innerForm_AreaSet.Controls.Add(Me.label_pH_area6)
        Me.innerForm_AreaSet.Controls.Add(Me.label_pH_area5)
        Me.innerForm_AreaSet.Controls.Add(Me.label_pH_area4)
        Me.innerForm_AreaSet.Controls.Add(Me.label_pH_area3)
        Me.innerForm_AreaSet.Controls.Add(Me.label_pH_area2)
        Me.innerForm_AreaSet.Controls.Add(Me.label_pH_area1)
        Me.innerForm_AreaSet.Controls.Add(Me.label_EC_area12)
        Me.innerForm_AreaSet.Controls.Add(Me.label_EC_area11)
        Me.innerForm_AreaSet.Controls.Add(Me.label_EC_area10)
        Me.innerForm_AreaSet.Controls.Add(Me.label_EC_area9)
        Me.innerForm_AreaSet.Controls.Add(Me.label_EC_area8)
        Me.innerForm_AreaSet.Controls.Add(Me.label_EC_area7)
        Me.innerForm_AreaSet.Controls.Add(Me.label_EC_area6)
        Me.innerForm_AreaSet.Controls.Add(Me.label_EC_area5)
        Me.innerForm_AreaSet.Controls.Add(Me.label_EC_area4)
        Me.innerForm_AreaSet.Controls.Add(Me.label_EC_area3)
        Me.innerForm_AreaSet.Controls.Add(Me.label_EC_area2)
        Me.innerForm_AreaSet.Controls.Add(Me.label_EC_area1)
        Me.innerForm_AreaSet.Controls.Add(Me.btn_save_AreaSet)
        Me.innerForm_AreaSet.Controls.Add(Me.btn_back1)
        Me.innerForm_AreaSet.Controls.Add(Me.ud_phValue_Setting)
        Me.innerForm_AreaSet.Controls.Add(Me.ud_SupplyTime)
        Me.innerForm_AreaSet.Controls.Add(Me.ud_SupplySetting_AllAreaSupply)
        Me.innerForm_AreaSet.Controls.Add(Me.btn_sameConfig1)
        Me.innerForm_AreaSet.Controls.Add(Me.ud_WashAmount)
        Me.innerForm_AreaSet.GradationColorBottom = System.Drawing.Color.Gray
        Me.innerForm_AreaSet.GradationColorTop = System.Drawing.Color.White
        Me.innerForm_AreaSet.LCDDirection = SmartXUIBase.SmartUIControlFormBase.LCDDIRECTIONS.HORIZONTAL
        Me.innerForm_AreaSet.LCDSize = SmartXUIBase.SmartUIControlFormBase.LCDRESOLUTION.LCD800X480
        Me.innerForm_AreaSet.Location = New System.Drawing.Point(820, 0)
        Me.innerForm_AreaSet.Mode = SmartXUIBase.SmartUIControlFormBase.RUNMODE.DEVELOPER
        Me.innerForm_AreaSet.Name = "innerForm_AreaSet"
        Me.innerForm_AreaSet.PasswordDialog.AdminPassword = "123"
        Me.innerForm_AreaSet.PasswordDialog.Title = "관리자 비밀번호를 입력하세요"
        Me.innerForm_AreaSet.Size = New System.Drawing.Size(800, 480)
        Me.innerForm_AreaSet.SpecialFunctionClickMode = SmartXUIBase.SmartUIControlFormBase.SpecialFunctionClickModeType.SpecialFunctionClickEvent
        Me.innerForm_AreaSet.SpecialFunctionClickPointSize = 100
        '
        'pb_ready_12
        '
        Me.pb_ready_12.BackColor = System.Drawing.Color.Lime
        Me.pb_ready_12.Image = CType(resources.GetObject("pb_ready_12.Image"), System.Drawing.Image)
        Me.pb_ready_12.Location = New System.Drawing.Point(351, 378)
        Me.pb_ready_12.Name = "pb_ready_12"
        Me.pb_ready_12.Size = New System.Drawing.Size(39, 25)
        Me.pb_ready_12.Visible = False
        '
        'pb_ready_11
        '
        Me.pb_ready_11.BackColor = System.Drawing.Color.Lime
        Me.pb_ready_11.Image = CType(resources.GetObject("pb_ready_11.Image"), System.Drawing.Image)
        Me.pb_ready_11.Location = New System.Drawing.Point(351, 351)
        Me.pb_ready_11.Name = "pb_ready_11"
        Me.pb_ready_11.Size = New System.Drawing.Size(39, 25)
        Me.pb_ready_11.Visible = False
        '
        'pb_ready_10
        '
        Me.pb_ready_10.BackColor = System.Drawing.Color.Lime
        Me.pb_ready_10.Image = CType(resources.GetObject("pb_ready_10.Image"), System.Drawing.Image)
        Me.pb_ready_10.Location = New System.Drawing.Point(351, 324)
        Me.pb_ready_10.Name = "pb_ready_10"
        Me.pb_ready_10.Size = New System.Drawing.Size(39, 25)
        Me.pb_ready_10.Visible = False
        '
        'pb_ready_9
        '
        Me.pb_ready_9.BackColor = System.Drawing.Color.Lime
        Me.pb_ready_9.Image = CType(resources.GetObject("pb_ready_9.Image"), System.Drawing.Image)
        Me.pb_ready_9.Location = New System.Drawing.Point(351, 297)
        Me.pb_ready_9.Name = "pb_ready_9"
        Me.pb_ready_9.Size = New System.Drawing.Size(39, 25)
        Me.pb_ready_9.Visible = False
        '
        'pb_ready_8
        '
        Me.pb_ready_8.BackColor = System.Drawing.Color.Lime
        Me.pb_ready_8.Image = CType(resources.GetObject("pb_ready_8.Image"), System.Drawing.Image)
        Me.pb_ready_8.Location = New System.Drawing.Point(351, 270)
        Me.pb_ready_8.Name = "pb_ready_8"
        Me.pb_ready_8.Size = New System.Drawing.Size(39, 25)
        Me.pb_ready_8.Visible = False
        '
        'pb_ready_7
        '
        Me.pb_ready_7.BackColor = System.Drawing.Color.Lime
        Me.pb_ready_7.Image = CType(resources.GetObject("pb_ready_7.Image"), System.Drawing.Image)
        Me.pb_ready_7.Location = New System.Drawing.Point(351, 243)
        Me.pb_ready_7.Name = "pb_ready_7"
        Me.pb_ready_7.Size = New System.Drawing.Size(39, 25)
        Me.pb_ready_7.Visible = False
        '
        'pb_ready_6
        '
        Me.pb_ready_6.BackColor = System.Drawing.Color.Lime
        Me.pb_ready_6.Image = CType(resources.GetObject("pb_ready_6.Image"), System.Drawing.Image)
        Me.pb_ready_6.Location = New System.Drawing.Point(351, 216)
        Me.pb_ready_6.Name = "pb_ready_6"
        Me.pb_ready_6.Size = New System.Drawing.Size(39, 25)
        Me.pb_ready_6.Visible = False
        '
        'pb_ready_5
        '
        Me.pb_ready_5.BackColor = System.Drawing.Color.Lime
        Me.pb_ready_5.Image = CType(resources.GetObject("pb_ready_5.Image"), System.Drawing.Image)
        Me.pb_ready_5.Location = New System.Drawing.Point(351, 189)
        Me.pb_ready_5.Name = "pb_ready_5"
        Me.pb_ready_5.Size = New System.Drawing.Size(39, 25)
        Me.pb_ready_5.Visible = False
        '
        'pb_ready_4
        '
        Me.pb_ready_4.BackColor = System.Drawing.Color.Lime
        Me.pb_ready_4.Image = CType(resources.GetObject("pb_ready_4.Image"), System.Drawing.Image)
        Me.pb_ready_4.Location = New System.Drawing.Point(351, 162)
        Me.pb_ready_4.Name = "pb_ready_4"
        Me.pb_ready_4.Size = New System.Drawing.Size(39, 25)
        Me.pb_ready_4.Visible = False
        '
        'pb_ready_3
        '
        Me.pb_ready_3.BackColor = System.Drawing.Color.Lime
        Me.pb_ready_3.Image = CType(resources.GetObject("pb_ready_3.Image"), System.Drawing.Image)
        Me.pb_ready_3.Location = New System.Drawing.Point(351, 135)
        Me.pb_ready_3.Name = "pb_ready_3"
        Me.pb_ready_3.Size = New System.Drawing.Size(39, 25)
        Me.pb_ready_3.Visible = False
        '
        'pb_ready_2
        '
        Me.pb_ready_2.BackColor = System.Drawing.Color.Lime
        Me.pb_ready_2.Image = CType(resources.GetObject("pb_ready_2.Image"), System.Drawing.Image)
        Me.pb_ready_2.Location = New System.Drawing.Point(351, 108)
        Me.pb_ready_2.Name = "pb_ready_2"
        Me.pb_ready_2.Size = New System.Drawing.Size(39, 25)
        Me.pb_ready_2.Visible = False
        '
        'pb_ready_1
        '
        Me.pb_ready_1.BackColor = System.Drawing.Color.Lime
        Me.pb_ready_1.Image = CType(resources.GetObject("pb_ready_1.Image"), System.Drawing.Image)
        Me.pb_ready_1.Location = New System.Drawing.Point(351, 81)
        Me.pb_ready_1.Name = "pb_ready_1"
        Me.pb_ready_1.Size = New System.Drawing.Size(39, 25)
        Me.pb_ready_1.Visible = False
        '
        'pb_wash_12
        '
        Me.pb_wash_12.BackColor = System.Drawing.Color.Lime
        Me.pb_wash_12.Image = CType(resources.GetObject("pb_wash_12.Image"), System.Drawing.Image)
        Me.pb_wash_12.Location = New System.Drawing.Point(309, 378)
        Me.pb_wash_12.Name = "pb_wash_12"
        Me.pb_wash_12.Size = New System.Drawing.Size(39, 25)
        Me.pb_wash_12.Visible = False
        '
        'pb_wash_11
        '
        Me.pb_wash_11.BackColor = System.Drawing.Color.Lime
        Me.pb_wash_11.Image = CType(resources.GetObject("pb_wash_11.Image"), System.Drawing.Image)
        Me.pb_wash_11.Location = New System.Drawing.Point(309, 351)
        Me.pb_wash_11.Name = "pb_wash_11"
        Me.pb_wash_11.Size = New System.Drawing.Size(39, 25)
        Me.pb_wash_11.Visible = False
        '
        'pb_wash_10
        '
        Me.pb_wash_10.BackColor = System.Drawing.Color.Lime
        Me.pb_wash_10.Image = CType(resources.GetObject("pb_wash_10.Image"), System.Drawing.Image)
        Me.pb_wash_10.Location = New System.Drawing.Point(309, 324)
        Me.pb_wash_10.Name = "pb_wash_10"
        Me.pb_wash_10.Size = New System.Drawing.Size(39, 25)
        Me.pb_wash_10.Visible = False
        '
        'pb_wash_9
        '
        Me.pb_wash_9.BackColor = System.Drawing.Color.Lime
        Me.pb_wash_9.Image = CType(resources.GetObject("pb_wash_9.Image"), System.Drawing.Image)
        Me.pb_wash_9.Location = New System.Drawing.Point(309, 297)
        Me.pb_wash_9.Name = "pb_wash_9"
        Me.pb_wash_9.Size = New System.Drawing.Size(39, 25)
        Me.pb_wash_9.Visible = False
        '
        'pb_wash_8
        '
        Me.pb_wash_8.BackColor = System.Drawing.Color.Lime
        Me.pb_wash_8.Image = CType(resources.GetObject("pb_wash_8.Image"), System.Drawing.Image)
        Me.pb_wash_8.Location = New System.Drawing.Point(309, 270)
        Me.pb_wash_8.Name = "pb_wash_8"
        Me.pb_wash_8.Size = New System.Drawing.Size(39, 25)
        Me.pb_wash_8.Visible = False
        '
        'pb_wash_7
        '
        Me.pb_wash_7.BackColor = System.Drawing.Color.Lime
        Me.pb_wash_7.Image = CType(resources.GetObject("pb_wash_7.Image"), System.Drawing.Image)
        Me.pb_wash_7.Location = New System.Drawing.Point(309, 243)
        Me.pb_wash_7.Name = "pb_wash_7"
        Me.pb_wash_7.Size = New System.Drawing.Size(39, 25)
        Me.pb_wash_7.Visible = False
        '
        'pb_wash_6
        '
        Me.pb_wash_6.BackColor = System.Drawing.Color.Lime
        Me.pb_wash_6.Image = CType(resources.GetObject("pb_wash_6.Image"), System.Drawing.Image)
        Me.pb_wash_6.Location = New System.Drawing.Point(309, 216)
        Me.pb_wash_6.Name = "pb_wash_6"
        Me.pb_wash_6.Size = New System.Drawing.Size(39, 25)
        Me.pb_wash_6.Visible = False
        '
        'pb_wash_5
        '
        Me.pb_wash_5.BackColor = System.Drawing.Color.Lime
        Me.pb_wash_5.Image = CType(resources.GetObject("pb_wash_5.Image"), System.Drawing.Image)
        Me.pb_wash_5.Location = New System.Drawing.Point(309, 189)
        Me.pb_wash_5.Name = "pb_wash_5"
        Me.pb_wash_5.Size = New System.Drawing.Size(39, 25)
        Me.pb_wash_5.Visible = False
        '
        'pb_wash_4
        '
        Me.pb_wash_4.BackColor = System.Drawing.Color.Lime
        Me.pb_wash_4.Image = CType(resources.GetObject("pb_wash_4.Image"), System.Drawing.Image)
        Me.pb_wash_4.Location = New System.Drawing.Point(309, 162)
        Me.pb_wash_4.Name = "pb_wash_4"
        Me.pb_wash_4.Size = New System.Drawing.Size(39, 25)
        Me.pb_wash_4.Visible = False
        '
        'pb_wash_3
        '
        Me.pb_wash_3.BackColor = System.Drawing.Color.Lime
        Me.pb_wash_3.Image = CType(resources.GetObject("pb_wash_3.Image"), System.Drawing.Image)
        Me.pb_wash_3.Location = New System.Drawing.Point(309, 135)
        Me.pb_wash_3.Name = "pb_wash_3"
        Me.pb_wash_3.Size = New System.Drawing.Size(39, 25)
        Me.pb_wash_3.Visible = False
        '
        'pb_wash_2
        '
        Me.pb_wash_2.BackColor = System.Drawing.Color.Lime
        Me.pb_wash_2.Image = CType(resources.GetObject("pb_wash_2.Image"), System.Drawing.Image)
        Me.pb_wash_2.Location = New System.Drawing.Point(309, 108)
        Me.pb_wash_2.Name = "pb_wash_2"
        Me.pb_wash_2.Size = New System.Drawing.Size(39, 25)
        Me.pb_wash_2.Visible = False
        '
        'btn_sameBefore
        '
        Me.btn_sameBefore.BackGround = Nothing
        Me.btn_sameBefore.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_sameBefore.ButtonColor = System.Drawing.Color.Gray
        Me.btn_sameBefore.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_sameBefore.ButtonImageAutoSize = True
        Me.btn_sameBefore.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_sameBefore.ButtonText = ""
        Me.btn_sameBefore.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_sameBefore.GroupID = 0
        Me.btn_sameBefore.ImageDisable = Nothing
        Me.btn_sameBefore.ImageDown = CType(resources.GetObject("btn_sameBefore.ImageDown"), System.Drawing.Image)
        Me.btn_sameBefore.ImageUp = CType(resources.GetObject("btn_sameBefore.ImageUp"), System.Drawing.Image)
        Me.btn_sameBefore.Location = New System.Drawing.Point(715, 127)
        Me.btn_sameBefore.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_sameBefore.Name = "btn_sameBefore"
        Me.btn_sameBefore.NestedClickEventPrevent = False
        Me.btn_sameBefore.OutlinePixel = 1
        Me.btn_sameBefore.OverlapOptimize = True
        Me.btn_sameBefore.RepeatInterval = 200
        Me.btn_sameBefore.RepeatIntervalAccelerate = Nothing
        Me.btn_sameBefore.RoundSize = 10
        Me.btn_sameBefore.SafeInterval = 200
        Me.btn_sameBefore.Size = New System.Drawing.Size(74, 51)
        Me.btn_sameBefore.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_sameBefore.TabIndex = 301
        Me.btn_sameBefore.Text = Nothing
        Me.btn_sameBefore.TextColor = System.Drawing.Color.Black
        Me.btn_sameBefore.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_sameBefore.TextDownColor = System.Drawing.Color.White
        Me.btn_sameBefore.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_sameBefore.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'cb_ReadyTime
        '
        Me.cb_ReadyTime.BackGround = Nothing
        Me.cb_ReadyTime.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.cb_ReadyTime.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_ReadyTime.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_ReadyTime.CheckBoxOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_ReadyTime.CheckBoxSymbolSize = 18
        Me.cb_ReadyTime.Checked = False
        Me.cb_ReadyTime.CheckLineWidth = 3
        Me.cb_ReadyTime.ImageCheckBox = Nothing
        Me.cb_ReadyTime.ImageUnCheckBox = Nothing
        Me.cb_ReadyTime.Location = New System.Drawing.Point(523, 348)
        Me.cb_ReadyTime.Name = "cb_ReadyTime"
        Me.cb_ReadyTime.OverlapOptimize = True
        Me.cb_ReadyTime.Size = New System.Drawing.Size(19, 21)
        Me.cb_ReadyTime.TabIndex = 266
        Me.cb_ReadyTime.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_ReadyTime.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_ReadyTime.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_Wash
        '
        Me.cb_Wash.BackGround = Nothing
        Me.cb_Wash.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.cb_Wash.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_Wash.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_Wash.CheckBoxOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_Wash.CheckBoxSymbolSize = 18
        Me.cb_Wash.Checked = False
        Me.cb_Wash.CheckLineWidth = 3
        Me.cb_Wash.ImageCheckBox = Nothing
        Me.cb_Wash.ImageUnCheckBox = Nothing
        Me.cb_Wash.Location = New System.Drawing.Point(524, 274)
        Me.cb_Wash.Name = "cb_Wash"
        Me.cb_Wash.OverlapOptimize = True
        Me.cb_Wash.Size = New System.Drawing.Size(19, 21)
        Me.cb_Wash.TabIndex = 265
        Me.cb_Wash.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_Wash.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_Wash.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'ud_SupplySetting_OneSupply
        '
        Me.ud_SupplySetting_OneSupply.BackGround = Me.innerForm_AreaSet
        Me.ud_SupplySetting_OneSupply.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_SupplySetting_OneSupply.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_SupplySetting_OneSupply.BorderStyle = SmartX.SmartUpDown.BORDERSTYLES.FixedSingle
        '
        '
        '
        Me.ud_SupplySetting_OneSupply.ButtonDown.BackGround = Nothing
        Me.ud_SupplySetting_OneSupply.ButtonDown.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_SupplySetting_OneSupply.ButtonDown.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_SupplySetting_OneSupply.ButtonDown.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_SupplySetting_OneSupply.ButtonDown.ButtonImageAutoSize = False
        Me.ud_SupplySetting_OneSupply.ButtonDown.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_SupplySetting_OneSupply.ButtonDown.ButtonText = ""
        Me.ud_SupplySetting_OneSupply.ButtonDown.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_SupplySetting_OneSupply.ButtonDown.GroupID = 0
        Me.ud_SupplySetting_OneSupply.ButtonDown.ImageDisable = Nothing
        Me.ud_SupplySetting_OneSupply.ButtonDown.ImageDown = CType(resources.GetObject("resource.ImageDown8"), System.Drawing.Image)
        Me.ud_SupplySetting_OneSupply.ButtonDown.ImageUp = CType(resources.GetObject("resource.ImageUp8"), System.Drawing.Image)
        Me.ud_SupplySetting_OneSupply.ButtonDown.Location = New System.Drawing.Point(76, 0)
        Me.ud_SupplySetting_OneSupply.ButtonDown.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_SupplySetting_OneSupply.ButtonDown.Name = "SmartUpDown_m_butDown"
        Me.ud_SupplySetting_OneSupply.ButtonDown.NestedClickEventPrevent = False
        Me.ud_SupplySetting_OneSupply.ButtonDown.OutlinePixel = 1
        Me.ud_SupplySetting_OneSupply.ButtonDown.OverlapOptimize = True
        Me.ud_SupplySetting_OneSupply.ButtonDown.RepeatInterval = 100
        Me.ud_SupplySetting_OneSupply.ButtonDown.RepeatIntervalAccelerate = Nothing
        Me.ud_SupplySetting_OneSupply.ButtonDown.RoundSize = 10
        Me.ud_SupplySetting_OneSupply.ButtonDown.SafeInterval = 100
        Me.ud_SupplySetting_OneSupply.ButtonDown.Size = New System.Drawing.Size(30, 27)
        Me.ud_SupplySetting_OneSupply.ButtonDown.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_SupplySetting_OneSupply.ButtonDown.TabIndex = 0
        Me.ud_SupplySetting_OneSupply.ButtonDown.Text = Nothing
        Me.ud_SupplySetting_OneSupply.ButtonDown.TextColor = System.Drawing.Color.White
        Me.ud_SupplySetting_OneSupply.ButtonDown.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_SupplySetting_OneSupply.ButtonDown.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_SupplySetting_OneSupply.ButtonDown.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_SupplySetting_OneSupply.ButtonDown.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        '
        '
        Me.ud_SupplySetting_OneSupply.ButtonUp.BackGround = Nothing
        Me.ud_SupplySetting_OneSupply.ButtonUp.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_SupplySetting_OneSupply.ButtonUp.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_SupplySetting_OneSupply.ButtonUp.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_SupplySetting_OneSupply.ButtonUp.ButtonImageAutoSize = False
        Me.ud_SupplySetting_OneSupply.ButtonUp.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_SupplySetting_OneSupply.ButtonUp.ButtonText = ""
        Me.ud_SupplySetting_OneSupply.ButtonUp.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_SupplySetting_OneSupply.ButtonUp.GroupID = 0
        Me.ud_SupplySetting_OneSupply.ButtonUp.ImageDisable = Nothing
        Me.ud_SupplySetting_OneSupply.ButtonUp.ImageDown = CType(resources.GetObject("resource.ImageDown9"), System.Drawing.Image)
        Me.ud_SupplySetting_OneSupply.ButtonUp.ImageUp = CType(resources.GetObject("resource.ImageUp9"), System.Drawing.Image)
        Me.ud_SupplySetting_OneSupply.ButtonUp.Location = New System.Drawing.Point(45, 0)
        Me.ud_SupplySetting_OneSupply.ButtonUp.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_SupplySetting_OneSupply.ButtonUp.Name = "SmartUpDown_m_butUp"
        Me.ud_SupplySetting_OneSupply.ButtonUp.NestedClickEventPrevent = False
        Me.ud_SupplySetting_OneSupply.ButtonUp.OutlinePixel = 1
        Me.ud_SupplySetting_OneSupply.ButtonUp.OverlapOptimize = True
        Me.ud_SupplySetting_OneSupply.ButtonUp.RepeatInterval = 100
        Me.ud_SupplySetting_OneSupply.ButtonUp.RepeatIntervalAccelerate = Nothing
        Me.ud_SupplySetting_OneSupply.ButtonUp.RoundSize = 10
        Me.ud_SupplySetting_OneSupply.ButtonUp.SafeInterval = 100
        Me.ud_SupplySetting_OneSupply.ButtonUp.Size = New System.Drawing.Size(30, 27)
        Me.ud_SupplySetting_OneSupply.ButtonUp.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_SupplySetting_OneSupply.ButtonUp.TabIndex = 1
        Me.ud_SupplySetting_OneSupply.ButtonUp.Text = Nothing
        Me.ud_SupplySetting_OneSupply.ButtonUp.TextColor = System.Drawing.Color.White
        Me.ud_SupplySetting_OneSupply.ButtonUp.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_SupplySetting_OneSupply.ButtonUp.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_SupplySetting_OneSupply.ButtonUp.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_SupplySetting_OneSupply.ButtonUp.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        Me.ud_SupplySetting_OneSupply.DataSource = Nothing
        Me.ud_SupplySetting_OneSupply.Font = New System.Drawing.Font("Tahoma", 16.0!, System.Drawing.FontStyle.Bold)
        Me.ud_SupplySetting_OneSupply.FormatString = ""
        Me.ud_SupplySetting_OneSupply.Increment = New Decimal(New Integer() {1, 0, 0, 0})
        Me.ud_SupplySetting_OneSupply.LayoutStyle = SmartX.SmartUpDown.LAYOUTSTYPES.CUSTOM
        Me.ud_SupplySetting_OneSupply.Location = New System.Drawing.Point(676, 233)
        Me.ud_SupplySetting_OneSupply.Maximum = New Decimal(New Integer() {300, 0, 0, 0})
        Me.ud_SupplySetting_OneSupply.Minimum = New Decimal(New Integer() {50, 0, 0, 0})
        Me.ud_SupplySetting_OneSupply.Name = "ud_SupplySetting_OneSupply"
        Me.ud_SupplySetting_OneSupply.OverlapOptimize = True
        Me.ud_SupplySetting_OneSupply.RepeatInterval = 100
        Me.ud_SupplySetting_OneSupply.RepeatIntervalAccelerate = Nothing
        Me.ud_SupplySetting_OneSupply.SafeInterval = 100
        Me.ud_SupplySetting_OneSupply.SelectItemIndex = 0
        Me.ud_SupplySetting_OneSupply.Size = New System.Drawing.Size(106, 27)
        Me.ud_SupplySetting_OneSupply.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_SupplySetting_OneSupply.TabIndex = 264
        Me.ud_SupplySetting_OneSupply.TextColor = System.Drawing.Color.Red
        Me.ud_SupplySetting_OneSupply.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_SupplySetting_OneSupply.TextHAlign = SmartX.SmartUpDown.TextHorAlign.Right
        Me.ud_SupplySetting_OneSupply.TextHeight = 26
        Me.ud_SupplySetting_OneSupply.TextLabelBoundaryLine = True
        Me.ud_SupplySetting_OneSupply.TextLocation = New System.Drawing.Point(0, 0)
        Me.ud_SupplySetting_OneSupply.TextVAlign = SmartX.SmartUpDown.TextVerAlign.Middle
        Me.ud_SupplySetting_OneSupply.TextWidth = 42
        Me.ud_SupplySetting_OneSupply.Units = ""
        Me.ud_SupplySetting_OneSupply.UpDownButtonSize = 30
        Me.ud_SupplySetting_OneSupply.Value = New Decimal(New Integer() {50, 0, 0, 0})
        Me.ud_SupplySetting_OneSupply.ValueItems = Nothing
        '
        'ud_SupplySetting_PortCount
        '
        Me.ud_SupplySetting_PortCount.BackGround = Me.innerForm_AreaSet
        Me.ud_SupplySetting_PortCount.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_SupplySetting_PortCount.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_SupplySetting_PortCount.BorderStyle = SmartX.SmartUpDown.BORDERSTYLES.FixedSingle
        '
        '
        '
        Me.ud_SupplySetting_PortCount.ButtonDown.BackGround = Nothing
        Me.ud_SupplySetting_PortCount.ButtonDown.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_SupplySetting_PortCount.ButtonDown.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_SupplySetting_PortCount.ButtonDown.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_SupplySetting_PortCount.ButtonDown.ButtonImageAutoSize = False
        Me.ud_SupplySetting_PortCount.ButtonDown.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_SupplySetting_PortCount.ButtonDown.ButtonText = ""
        Me.ud_SupplySetting_PortCount.ButtonDown.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_SupplySetting_PortCount.ButtonDown.GroupID = 0
        Me.ud_SupplySetting_PortCount.ButtonDown.ImageDisable = Nothing
        Me.ud_SupplySetting_PortCount.ButtonDown.ImageDown = CType(resources.GetObject("resource.ImageDown10"), System.Drawing.Image)
        Me.ud_SupplySetting_PortCount.ButtonDown.ImageUp = CType(resources.GetObject("resource.ImageUp10"), System.Drawing.Image)
        Me.ud_SupplySetting_PortCount.ButtonDown.Location = New System.Drawing.Point(93, 0)
        Me.ud_SupplySetting_PortCount.ButtonDown.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_SupplySetting_PortCount.ButtonDown.Name = "SmartUpDown_m_butDown"
        Me.ud_SupplySetting_PortCount.ButtonDown.NestedClickEventPrevent = False
        Me.ud_SupplySetting_PortCount.ButtonDown.OutlinePixel = 1
        Me.ud_SupplySetting_PortCount.ButtonDown.OverlapOptimize = True
        Me.ud_SupplySetting_PortCount.ButtonDown.RepeatInterval = 100
        Me.ud_SupplySetting_PortCount.ButtonDown.RepeatIntervalAccelerate = Nothing
        Me.ud_SupplySetting_PortCount.ButtonDown.RoundSize = 10
        Me.ud_SupplySetting_PortCount.ButtonDown.SafeInterval = 100
        Me.ud_SupplySetting_PortCount.ButtonDown.Size = New System.Drawing.Size(30, 27)
        Me.ud_SupplySetting_PortCount.ButtonDown.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_SupplySetting_PortCount.ButtonDown.TabIndex = 0
        Me.ud_SupplySetting_PortCount.ButtonDown.Text = Nothing
        Me.ud_SupplySetting_PortCount.ButtonDown.TextColor = System.Drawing.Color.White
        Me.ud_SupplySetting_PortCount.ButtonDown.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_SupplySetting_PortCount.ButtonDown.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_SupplySetting_PortCount.ButtonDown.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_SupplySetting_PortCount.ButtonDown.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        '
        '
        Me.ud_SupplySetting_PortCount.ButtonUp.BackGround = Nothing
        Me.ud_SupplySetting_PortCount.ButtonUp.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_SupplySetting_PortCount.ButtonUp.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_SupplySetting_PortCount.ButtonUp.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_SupplySetting_PortCount.ButtonUp.ButtonImageAutoSize = False
        Me.ud_SupplySetting_PortCount.ButtonUp.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_SupplySetting_PortCount.ButtonUp.ButtonText = ""
        Me.ud_SupplySetting_PortCount.ButtonUp.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_SupplySetting_PortCount.ButtonUp.GroupID = 0
        Me.ud_SupplySetting_PortCount.ButtonUp.ImageDisable = Nothing
        Me.ud_SupplySetting_PortCount.ButtonUp.ImageDown = CType(resources.GetObject("resource.ImageDown11"), System.Drawing.Image)
        Me.ud_SupplySetting_PortCount.ButtonUp.ImageUp = CType(resources.GetObject("resource.ImageUp11"), System.Drawing.Image)
        Me.ud_SupplySetting_PortCount.ButtonUp.Location = New System.Drawing.Point(62, 0)
        Me.ud_SupplySetting_PortCount.ButtonUp.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_SupplySetting_PortCount.ButtonUp.Name = "SmartUpDown_m_butUp"
        Me.ud_SupplySetting_PortCount.ButtonUp.NestedClickEventPrevent = False
        Me.ud_SupplySetting_PortCount.ButtonUp.OutlinePixel = 1
        Me.ud_SupplySetting_PortCount.ButtonUp.OverlapOptimize = True
        Me.ud_SupplySetting_PortCount.ButtonUp.RepeatInterval = 100
        Me.ud_SupplySetting_PortCount.ButtonUp.RepeatIntervalAccelerate = Nothing
        Me.ud_SupplySetting_PortCount.ButtonUp.RoundSize = 10
        Me.ud_SupplySetting_PortCount.ButtonUp.SafeInterval = 100
        Me.ud_SupplySetting_PortCount.ButtonUp.Size = New System.Drawing.Size(30, 27)
        Me.ud_SupplySetting_PortCount.ButtonUp.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_SupplySetting_PortCount.ButtonUp.TabIndex = 1
        Me.ud_SupplySetting_PortCount.ButtonUp.Text = Nothing
        Me.ud_SupplySetting_PortCount.ButtonUp.TextColor = System.Drawing.Color.White
        Me.ud_SupplySetting_PortCount.ButtonUp.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_SupplySetting_PortCount.ButtonUp.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_SupplySetting_PortCount.ButtonUp.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_SupplySetting_PortCount.ButtonUp.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        Me.ud_SupplySetting_PortCount.DataSource = Nothing
        Me.ud_SupplySetting_PortCount.Font = New System.Drawing.Font("Tahoma", 15.0!, System.Drawing.FontStyle.Bold)
        Me.ud_SupplySetting_PortCount.FormatString = ""
        Me.ud_SupplySetting_PortCount.Increment = New Decimal(New Integer() {10, 0, 0, 0})
        Me.ud_SupplySetting_PortCount.LayoutStyle = SmartX.SmartUpDown.LAYOUTSTYPES.CUSTOM
        Me.ud_SupplySetting_PortCount.Location = New System.Drawing.Point(534, 233)
        Me.ud_SupplySetting_PortCount.Maximum = New Decimal(New Integer() {10000, 0, 0, 0})
        Me.ud_SupplySetting_PortCount.Minimum = New Decimal(New Integer() {10, 0, 0, 0})
        Me.ud_SupplySetting_PortCount.Name = "ud_SupplySetting_PortCount"
        Me.ud_SupplySetting_PortCount.OverlapOptimize = True
        Me.ud_SupplySetting_PortCount.RepeatInterval = 100
        Me.ud_SupplySetting_PortCount.RepeatIntervalAccelerate = Nothing
        Me.ud_SupplySetting_PortCount.SafeInterval = 100
        Me.ud_SupplySetting_PortCount.SelectItemIndex = 0
        Me.ud_SupplySetting_PortCount.Size = New System.Drawing.Size(123, 27)
        Me.ud_SupplySetting_PortCount.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_SupplySetting_PortCount.TabIndex = 263
        Me.ud_SupplySetting_PortCount.TextColor = System.Drawing.Color.Red
        Me.ud_SupplySetting_PortCount.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_SupplySetting_PortCount.TextHAlign = SmartX.SmartUpDown.TextHorAlign.Right
        Me.ud_SupplySetting_PortCount.TextHeight = 26
        Me.ud_SupplySetting_PortCount.TextLabelBoundaryLine = True
        Me.ud_SupplySetting_PortCount.TextLocation = New System.Drawing.Point(0, 0)
        Me.ud_SupplySetting_PortCount.TextVAlign = SmartX.SmartUpDown.TextVerAlign.Middle
        Me.ud_SupplySetting_PortCount.TextWidth = 60
        Me.ud_SupplySetting_PortCount.Units = ""
        Me.ud_SupplySetting_PortCount.UpDownButtonSize = 30
        Me.ud_SupplySetting_PortCount.Value = New Decimal(New Integer() {10, 0, 0, 0})
        Me.ud_SupplySetting_PortCount.ValueItems = Nothing
        '
        'label_AreaChange12
        '
        Me.label_AreaChange12.BackGround = Me.innerForm_AreaSet
        Me.label_AreaChange12.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_AreaChange12.BorderColor = System.Drawing.Color.Black
        Me.label_AreaChange12.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_AreaChange12.LineSpacing = 0.0!
        Me.label_AreaChange12.Location = New System.Drawing.Point(48, 380)
        Me.label_AreaChange12.Name = "label_AreaChange12"
        Me.label_AreaChange12.OverlapOptimize = True
        Me.label_AreaChange12.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_AreaChange12.Radius = 3
        Me.label_AreaChange12.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_AreaChange12.Size = New System.Drawing.Size(60, 21)
        Me.label_AreaChange12.TabIndex = 247
        Me.label_AreaChange12.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_AreaChange12.TextColorDisable = System.Drawing.Color.Gray
        Me.label_AreaChange12.TextHAlign = SmartX.SmartLabel.TextHorAlign.Left
        Me.label_AreaChange12.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_AreaChange12.Wordwrap = False
        '
        'label_AreaChange10
        '
        Me.label_AreaChange10.BackGround = Me.innerForm_AreaSet
        Me.label_AreaChange10.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_AreaChange10.BorderColor = System.Drawing.Color.Black
        Me.label_AreaChange10.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_AreaChange10.LineSpacing = 0.0!
        Me.label_AreaChange10.Location = New System.Drawing.Point(48, 326)
        Me.label_AreaChange10.Name = "label_AreaChange10"
        Me.label_AreaChange10.OverlapOptimize = True
        Me.label_AreaChange10.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_AreaChange10.Radius = 3
        Me.label_AreaChange10.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_AreaChange10.Size = New System.Drawing.Size(60, 21)
        Me.label_AreaChange10.TabIndex = 246
        Me.label_AreaChange10.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_AreaChange10.TextColorDisable = System.Drawing.Color.Gray
        Me.label_AreaChange10.TextHAlign = SmartX.SmartLabel.TextHorAlign.Left
        Me.label_AreaChange10.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_AreaChange10.Wordwrap = False
        '
        'label_AreaChange11
        '
        Me.label_AreaChange11.BackGround = Me.innerForm_AreaSet
        Me.label_AreaChange11.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_AreaChange11.BorderColor = System.Drawing.Color.Black
        Me.label_AreaChange11.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_AreaChange11.LineSpacing = 0.0!
        Me.label_AreaChange11.Location = New System.Drawing.Point(48, 353)
        Me.label_AreaChange11.Name = "label_AreaChange11"
        Me.label_AreaChange11.OverlapOptimize = True
        Me.label_AreaChange11.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_AreaChange11.Radius = 3
        Me.label_AreaChange11.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_AreaChange11.Size = New System.Drawing.Size(60, 21)
        Me.label_AreaChange11.TabIndex = 245
        Me.label_AreaChange11.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_AreaChange11.TextColorDisable = System.Drawing.Color.Gray
        Me.label_AreaChange11.TextHAlign = SmartX.SmartLabel.TextHorAlign.Left
        Me.label_AreaChange11.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_AreaChange11.Wordwrap = False
        '
        'label_AreaChange9
        '
        Me.label_AreaChange9.BackGround = Me.innerForm_AreaSet
        Me.label_AreaChange9.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_AreaChange9.BorderColor = System.Drawing.Color.Black
        Me.label_AreaChange9.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_AreaChange9.LineSpacing = 0.0!
        Me.label_AreaChange9.Location = New System.Drawing.Point(48, 299)
        Me.label_AreaChange9.Name = "label_AreaChange9"
        Me.label_AreaChange9.OverlapOptimize = True
        Me.label_AreaChange9.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_AreaChange9.Radius = 3
        Me.label_AreaChange9.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_AreaChange9.Size = New System.Drawing.Size(60, 21)
        Me.label_AreaChange9.TabIndex = 244
        Me.label_AreaChange9.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_AreaChange9.TextColorDisable = System.Drawing.Color.Gray
        Me.label_AreaChange9.TextHAlign = SmartX.SmartLabel.TextHorAlign.Left
        Me.label_AreaChange9.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_AreaChange9.Wordwrap = False
        '
        'label_AreaChange8
        '
        Me.label_AreaChange8.BackGround = Me.innerForm_AreaSet
        Me.label_AreaChange8.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_AreaChange8.BorderColor = System.Drawing.Color.Black
        Me.label_AreaChange8.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_AreaChange8.LineSpacing = 0.0!
        Me.label_AreaChange8.Location = New System.Drawing.Point(48, 272)
        Me.label_AreaChange8.Name = "label_AreaChange8"
        Me.label_AreaChange8.OverlapOptimize = True
        Me.label_AreaChange8.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_AreaChange8.Radius = 3
        Me.label_AreaChange8.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_AreaChange8.Size = New System.Drawing.Size(60, 21)
        Me.label_AreaChange8.TabIndex = 243
        Me.label_AreaChange8.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_AreaChange8.TextColorDisable = System.Drawing.Color.Gray
        Me.label_AreaChange8.TextHAlign = SmartX.SmartLabel.TextHorAlign.Left
        Me.label_AreaChange8.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_AreaChange8.Wordwrap = False
        '
        'label_AreaChange6
        '
        Me.label_AreaChange6.BackGround = Me.innerForm_AreaSet
        Me.label_AreaChange6.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_AreaChange6.BorderColor = System.Drawing.Color.Black
        Me.label_AreaChange6.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_AreaChange6.LineSpacing = 0.0!
        Me.label_AreaChange6.Location = New System.Drawing.Point(48, 218)
        Me.label_AreaChange6.Name = "label_AreaChange6"
        Me.label_AreaChange6.OverlapOptimize = True
        Me.label_AreaChange6.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_AreaChange6.Radius = 3
        Me.label_AreaChange6.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_AreaChange6.Size = New System.Drawing.Size(60, 21)
        Me.label_AreaChange6.TabIndex = 242
        Me.label_AreaChange6.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_AreaChange6.TextColorDisable = System.Drawing.Color.Gray
        Me.label_AreaChange6.TextHAlign = SmartX.SmartLabel.TextHorAlign.Left
        Me.label_AreaChange6.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_AreaChange6.Wordwrap = False
        '
        'label_AreaChange7
        '
        Me.label_AreaChange7.BackGround = Me.innerForm_AreaSet
        Me.label_AreaChange7.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_AreaChange7.BorderColor = System.Drawing.Color.Black
        Me.label_AreaChange7.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_AreaChange7.LineSpacing = 0.0!
        Me.label_AreaChange7.Location = New System.Drawing.Point(48, 245)
        Me.label_AreaChange7.Name = "label_AreaChange7"
        Me.label_AreaChange7.OverlapOptimize = True
        Me.label_AreaChange7.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_AreaChange7.Radius = 3
        Me.label_AreaChange7.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_AreaChange7.Size = New System.Drawing.Size(60, 21)
        Me.label_AreaChange7.TabIndex = 241
        Me.label_AreaChange7.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_AreaChange7.TextColorDisable = System.Drawing.Color.Gray
        Me.label_AreaChange7.TextHAlign = SmartX.SmartLabel.TextHorAlign.Left
        Me.label_AreaChange7.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_AreaChange7.Wordwrap = False
        '
        'label_AreaChange5
        '
        Me.label_AreaChange5.BackGround = Me.innerForm_AreaSet
        Me.label_AreaChange5.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_AreaChange5.BorderColor = System.Drawing.Color.Black
        Me.label_AreaChange5.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_AreaChange5.LineSpacing = 0.0!
        Me.label_AreaChange5.Location = New System.Drawing.Point(48, 191)
        Me.label_AreaChange5.Name = "label_AreaChange5"
        Me.label_AreaChange5.OverlapOptimize = True
        Me.label_AreaChange5.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_AreaChange5.Radius = 3
        Me.label_AreaChange5.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_AreaChange5.Size = New System.Drawing.Size(60, 21)
        Me.label_AreaChange5.TabIndex = 240
        Me.label_AreaChange5.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_AreaChange5.TextColorDisable = System.Drawing.Color.Gray
        Me.label_AreaChange5.TextHAlign = SmartX.SmartLabel.TextHorAlign.Left
        Me.label_AreaChange5.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_AreaChange5.Wordwrap = False
        '
        'label_AreaChange4
        '
        Me.label_AreaChange4.BackGround = Me.innerForm_AreaSet
        Me.label_AreaChange4.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_AreaChange4.BorderColor = System.Drawing.Color.Black
        Me.label_AreaChange4.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_AreaChange4.LineSpacing = 0.0!
        Me.label_AreaChange4.Location = New System.Drawing.Point(48, 164)
        Me.label_AreaChange4.Name = "label_AreaChange4"
        Me.label_AreaChange4.OverlapOptimize = True
        Me.label_AreaChange4.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_AreaChange4.Radius = 3
        Me.label_AreaChange4.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_AreaChange4.Size = New System.Drawing.Size(60, 21)
        Me.label_AreaChange4.TabIndex = 239
        Me.label_AreaChange4.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_AreaChange4.TextColorDisable = System.Drawing.Color.Gray
        Me.label_AreaChange4.TextHAlign = SmartX.SmartLabel.TextHorAlign.Left
        Me.label_AreaChange4.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_AreaChange4.Wordwrap = False
        '
        'label_AreaChange3
        '
        Me.label_AreaChange3.BackGround = Me.innerForm_AreaSet
        Me.label_AreaChange3.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_AreaChange3.BorderColor = System.Drawing.Color.Black
        Me.label_AreaChange3.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_AreaChange3.LineSpacing = 0.0!
        Me.label_AreaChange3.Location = New System.Drawing.Point(48, 137)
        Me.label_AreaChange3.Name = "label_AreaChange3"
        Me.label_AreaChange3.OverlapOptimize = True
        Me.label_AreaChange3.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_AreaChange3.Radius = 3
        Me.label_AreaChange3.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_AreaChange3.Size = New System.Drawing.Size(60, 21)
        Me.label_AreaChange3.TabIndex = 238
        Me.label_AreaChange3.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_AreaChange3.TextColorDisable = System.Drawing.Color.Gray
        Me.label_AreaChange3.TextHAlign = SmartX.SmartLabel.TextHorAlign.Left
        Me.label_AreaChange3.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_AreaChange3.Wordwrap = False
        '
        'label_AreaChange2
        '
        Me.label_AreaChange2.BackGround = Me.innerForm_AreaSet
        Me.label_AreaChange2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_AreaChange2.BorderColor = System.Drawing.Color.Black
        Me.label_AreaChange2.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_AreaChange2.LineSpacing = 0.0!
        Me.label_AreaChange2.Location = New System.Drawing.Point(48, 110)
        Me.label_AreaChange2.Name = "label_AreaChange2"
        Me.label_AreaChange2.OverlapOptimize = True
        Me.label_AreaChange2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_AreaChange2.Radius = 3
        Me.label_AreaChange2.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_AreaChange2.Size = New System.Drawing.Size(60, 21)
        Me.label_AreaChange2.TabIndex = 237
        Me.label_AreaChange2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_AreaChange2.TextColorDisable = System.Drawing.Color.Gray
        Me.label_AreaChange2.TextHAlign = SmartX.SmartLabel.TextHorAlign.Left
        Me.label_AreaChange2.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_AreaChange2.Wordwrap = False
        '
        'label_AreaChange1
        '
        Me.label_AreaChange1.BackGround = Me.innerForm_AreaSet
        Me.label_AreaChange1.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_AreaChange1.BorderColor = System.Drawing.Color.Black
        Me.label_AreaChange1.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_AreaChange1.LineSpacing = 0.0!
        Me.label_AreaChange1.Location = New System.Drawing.Point(48, 83)
        Me.label_AreaChange1.Name = "label_AreaChange1"
        Me.label_AreaChange1.OverlapOptimize = True
        Me.label_AreaChange1.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_AreaChange1.Radius = 3
        Me.label_AreaChange1.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_AreaChange1.Size = New System.Drawing.Size(60, 21)
        Me.label_AreaChange1.TabIndex = 236
        Me.label_AreaChange1.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_AreaChange1.TextColorDisable = System.Drawing.Color.Gray
        Me.label_AreaChange1.TextHAlign = SmartX.SmartLabel.TextHorAlign.Left
        Me.label_AreaChange1.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_AreaChange1.Wordwrap = False
        '
        'ud_WashTime
        '
        Me.ud_WashTime.BackGround = Me.innerForm_AreaSet
        Me.ud_WashTime.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_WashTime.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_WashTime.BorderStyle = SmartX.SmartUpDown.BORDERSTYLES.FixedSingle
        '
        '
        '
        Me.ud_WashTime.ButtonDown.BackGround = Nothing
        Me.ud_WashTime.ButtonDown.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_WashTime.ButtonDown.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_WashTime.ButtonDown.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_WashTime.ButtonDown.ButtonImageAutoSize = False
        Me.ud_WashTime.ButtonDown.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_WashTime.ButtonDown.ButtonText = ""
        Me.ud_WashTime.ButtonDown.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_WashTime.ButtonDown.GroupID = 0
        Me.ud_WashTime.ButtonDown.ImageDisable = Nothing
        Me.ud_WashTime.ButtonDown.ImageDown = CType(resources.GetObject("resource.ImageDown12"), System.Drawing.Image)
        Me.ud_WashTime.ButtonDown.ImageUp = CType(resources.GetObject("resource.ImageUp12"), System.Drawing.Image)
        Me.ud_WashTime.ButtonDown.Location = New System.Drawing.Point(91, 0)
        Me.ud_WashTime.ButtonDown.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_WashTime.ButtonDown.Name = "SmartUpDown_m_butDown"
        Me.ud_WashTime.ButtonDown.NestedClickEventPrevent = False
        Me.ud_WashTime.ButtonDown.OutlinePixel = 1
        Me.ud_WashTime.ButtonDown.OverlapOptimize = True
        Me.ud_WashTime.ButtonDown.RepeatInterval = 100
        Me.ud_WashTime.ButtonDown.RepeatIntervalAccelerate = Nothing
        Me.ud_WashTime.ButtonDown.RoundSize = 10
        Me.ud_WashTime.ButtonDown.SafeInterval = 100
        Me.ud_WashTime.ButtonDown.Size = New System.Drawing.Size(30, 27)
        Me.ud_WashTime.ButtonDown.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_WashTime.ButtonDown.TabIndex = 0
        Me.ud_WashTime.ButtonDown.Text = Nothing
        Me.ud_WashTime.ButtonDown.TextColor = System.Drawing.Color.White
        Me.ud_WashTime.ButtonDown.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_WashTime.ButtonDown.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_WashTime.ButtonDown.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_WashTime.ButtonDown.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        '
        '
        Me.ud_WashTime.ButtonUp.BackGround = Nothing
        Me.ud_WashTime.ButtonUp.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_WashTime.ButtonUp.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_WashTime.ButtonUp.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_WashTime.ButtonUp.ButtonImageAutoSize = False
        Me.ud_WashTime.ButtonUp.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_WashTime.ButtonUp.ButtonText = ""
        Me.ud_WashTime.ButtonUp.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_WashTime.ButtonUp.GroupID = 0
        Me.ud_WashTime.ButtonUp.ImageDisable = Nothing
        Me.ud_WashTime.ButtonUp.ImageDown = CType(resources.GetObject("resource.ImageDown13"), System.Drawing.Image)
        Me.ud_WashTime.ButtonUp.ImageUp = CType(resources.GetObject("resource.ImageUp13"), System.Drawing.Image)
        Me.ud_WashTime.ButtonUp.Location = New System.Drawing.Point(60, 0)
        Me.ud_WashTime.ButtonUp.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_WashTime.ButtonUp.Name = "SmartUpDown_m_butUp"
        Me.ud_WashTime.ButtonUp.NestedClickEventPrevent = False
        Me.ud_WashTime.ButtonUp.OutlinePixel = 1
        Me.ud_WashTime.ButtonUp.OverlapOptimize = True
        Me.ud_WashTime.ButtonUp.RepeatInterval = 100
        Me.ud_WashTime.ButtonUp.RepeatIntervalAccelerate = Nothing
        Me.ud_WashTime.ButtonUp.RoundSize = 10
        Me.ud_WashTime.ButtonUp.SafeInterval = 100
        Me.ud_WashTime.ButtonUp.Size = New System.Drawing.Size(30, 27)
        Me.ud_WashTime.ButtonUp.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_WashTime.ButtonUp.TabIndex = 1
        Me.ud_WashTime.ButtonUp.Text = Nothing
        Me.ud_WashTime.ButtonUp.TextColor = System.Drawing.Color.White
        Me.ud_WashTime.ButtonUp.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_WashTime.ButtonUp.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_WashTime.ButtonUp.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_WashTime.ButtonUp.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        Me.ud_WashTime.DataSource = Nothing
        Me.ud_WashTime.Font = New System.Drawing.Font("Tahoma", 16.0!, System.Drawing.FontStyle.Bold)
        Me.ud_WashTime.FormatString = "0"
        Me.ud_WashTime.Increment = New Decimal(New Integer() {1, 0, 0, 0})
        Me.ud_WashTime.LayoutStyle = SmartX.SmartUpDown.LAYOUTSTYPES.CUSTOM
        Me.ud_WashTime.Location = New System.Drawing.Point(660, 302)
        Me.ud_WashTime.Maximum = New Decimal(New Integer() {99, 0, 0, 0})
        Me.ud_WashTime.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.ud_WashTime.Name = "ud_WashTime"
        Me.ud_WashTime.OverlapOptimize = True
        Me.ud_WashTime.RepeatInterval = 100
        Me.ud_WashTime.RepeatIntervalAccelerate = Nothing
        Me.ud_WashTime.SafeInterval = 100
        Me.ud_WashTime.SelectItemIndex = 0
        Me.ud_WashTime.Size = New System.Drawing.Size(120, 26)
        Me.ud_WashTime.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_WashTime.TabIndex = 191
        Me.ud_WashTime.TextColor = System.Drawing.Color.Red
        Me.ud_WashTime.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_WashTime.TextHAlign = SmartX.SmartUpDown.TextHorAlign.Right
        Me.ud_WashTime.TextHeight = 25
        Me.ud_WashTime.TextLabelBoundaryLine = True
        Me.ud_WashTime.TextLocation = New System.Drawing.Point(0, 0)
        Me.ud_WashTime.TextVAlign = SmartX.SmartUpDown.TextVerAlign.Middle
        Me.ud_WashTime.TextWidth = 38
        Me.ud_WashTime.Units = ""
        Me.ud_WashTime.UpDownButtonSize = 30
        Me.ud_WashTime.Value = New Decimal(New Integer() {10, 0, 0, 0})
        Me.ud_WashTime.ValueItems = Nothing
        '
        'ud_ReadyTime
        '
        Me.ud_ReadyTime.BackGround = Me.innerForm_AreaSet
        Me.ud_ReadyTime.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_ReadyTime.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_ReadyTime.BorderStyle = SmartX.SmartUpDown.BORDERSTYLES.FixedSingle
        '
        '
        '
        Me.ud_ReadyTime.ButtonDown.BackGround = Nothing
        Me.ud_ReadyTime.ButtonDown.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_ReadyTime.ButtonDown.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_ReadyTime.ButtonDown.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_ReadyTime.ButtonDown.ButtonImageAutoSize = False
        Me.ud_ReadyTime.ButtonDown.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_ReadyTime.ButtonDown.ButtonText = ""
        Me.ud_ReadyTime.ButtonDown.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_ReadyTime.ButtonDown.GroupID = 0
        Me.ud_ReadyTime.ButtonDown.ImageDisable = Nothing
        Me.ud_ReadyTime.ButtonDown.ImageDown = CType(resources.GetObject("resource.ImageDown14"), System.Drawing.Image)
        Me.ud_ReadyTime.ButtonDown.ImageUp = CType(resources.GetObject("resource.ImageUp14"), System.Drawing.Image)
        Me.ud_ReadyTime.ButtonDown.Location = New System.Drawing.Point(91, 0)
        Me.ud_ReadyTime.ButtonDown.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_ReadyTime.ButtonDown.Name = "SmartUpDown_m_butDown"
        Me.ud_ReadyTime.ButtonDown.NestedClickEventPrevent = False
        Me.ud_ReadyTime.ButtonDown.OutlinePixel = 1
        Me.ud_ReadyTime.ButtonDown.OverlapOptimize = True
        Me.ud_ReadyTime.ButtonDown.RepeatInterval = 100
        Me.ud_ReadyTime.ButtonDown.RepeatIntervalAccelerate = Nothing
        Me.ud_ReadyTime.ButtonDown.RoundSize = 10
        Me.ud_ReadyTime.ButtonDown.SafeInterval = 100
        Me.ud_ReadyTime.ButtonDown.Size = New System.Drawing.Size(30, 27)
        Me.ud_ReadyTime.ButtonDown.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_ReadyTime.ButtonDown.TabIndex = 0
        Me.ud_ReadyTime.ButtonDown.Text = Nothing
        Me.ud_ReadyTime.ButtonDown.TextColor = System.Drawing.Color.White
        Me.ud_ReadyTime.ButtonDown.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_ReadyTime.ButtonDown.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_ReadyTime.ButtonDown.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_ReadyTime.ButtonDown.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        '
        '
        Me.ud_ReadyTime.ButtonUp.BackGround = Nothing
        Me.ud_ReadyTime.ButtonUp.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_ReadyTime.ButtonUp.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_ReadyTime.ButtonUp.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_ReadyTime.ButtonUp.ButtonImageAutoSize = False
        Me.ud_ReadyTime.ButtonUp.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_ReadyTime.ButtonUp.ButtonText = ""
        Me.ud_ReadyTime.ButtonUp.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_ReadyTime.ButtonUp.GroupID = 0
        Me.ud_ReadyTime.ButtonUp.ImageDisable = Nothing
        Me.ud_ReadyTime.ButtonUp.ImageDown = CType(resources.GetObject("resource.ImageDown15"), System.Drawing.Image)
        Me.ud_ReadyTime.ButtonUp.ImageUp = CType(resources.GetObject("resource.ImageUp15"), System.Drawing.Image)
        Me.ud_ReadyTime.ButtonUp.Location = New System.Drawing.Point(60, 0)
        Me.ud_ReadyTime.ButtonUp.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_ReadyTime.ButtonUp.Name = "SmartUpDown_m_butUp"
        Me.ud_ReadyTime.ButtonUp.NestedClickEventPrevent = False
        Me.ud_ReadyTime.ButtonUp.OutlinePixel = 1
        Me.ud_ReadyTime.ButtonUp.OverlapOptimize = True
        Me.ud_ReadyTime.ButtonUp.RepeatInterval = 100
        Me.ud_ReadyTime.ButtonUp.RepeatIntervalAccelerate = Nothing
        Me.ud_ReadyTime.ButtonUp.RoundSize = 10
        Me.ud_ReadyTime.ButtonUp.SafeInterval = 100
        Me.ud_ReadyTime.ButtonUp.Size = New System.Drawing.Size(30, 27)
        Me.ud_ReadyTime.ButtonUp.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_ReadyTime.ButtonUp.TabIndex = 1
        Me.ud_ReadyTime.ButtonUp.Text = Nothing
        Me.ud_ReadyTime.ButtonUp.TextColor = System.Drawing.Color.White
        Me.ud_ReadyTime.ButtonUp.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_ReadyTime.ButtonUp.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_ReadyTime.ButtonUp.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_ReadyTime.ButtonUp.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        Me.ud_ReadyTime.DataSource = Nothing
        Me.ud_ReadyTime.Font = New System.Drawing.Font("Tahoma", 16.0!, System.Drawing.FontStyle.Bold)
        Me.ud_ReadyTime.FormatString = ""
        Me.ud_ReadyTime.Increment = New Decimal(New Integer() {1, 0, 0, 0})
        Me.ud_ReadyTime.LayoutStyle = SmartX.SmartUpDown.LAYOUTSTYPES.CUSTOM
        Me.ud_ReadyTime.Location = New System.Drawing.Point(661, 372)
        Me.ud_ReadyTime.Maximum = New Decimal(New Integer() {30, 0, 0, 0})
        Me.ud_ReadyTime.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.ud_ReadyTime.Name = "ud_ReadyTime"
        Me.ud_ReadyTime.OverlapOptimize = True
        Me.ud_ReadyTime.RepeatInterval = 100
        Me.ud_ReadyTime.RepeatIntervalAccelerate = Nothing
        Me.ud_ReadyTime.SafeInterval = 100
        Me.ud_ReadyTime.SelectItemIndex = 0
        Me.ud_ReadyTime.Size = New System.Drawing.Size(120, 26)
        Me.ud_ReadyTime.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_ReadyTime.TabIndex = 173
        Me.ud_ReadyTime.TextColor = System.Drawing.Color.Red
        Me.ud_ReadyTime.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_ReadyTime.TextHAlign = SmartX.SmartUpDown.TextHorAlign.Right
        Me.ud_ReadyTime.TextHeight = 25
        Me.ud_ReadyTime.TextLabelBoundaryLine = True
        Me.ud_ReadyTime.TextLocation = New System.Drawing.Point(0, 0)
        Me.ud_ReadyTime.TextVAlign = SmartX.SmartUpDown.TextVerAlign.Middle
        Me.ud_ReadyTime.TextWidth = 38
        Me.ud_ReadyTime.Units = ""
        Me.ud_ReadyTime.UpDownButtonSize = 30
        Me.ud_ReadyTime.Value = New Decimal(New Integer() {5, 0, 0, 0})
        Me.ud_ReadyTime.ValueItems = Nothing
        '
        'cb_ec_DLine_Check
        '
        Me.cb_ec_DLine_Check.BackGround = Me.innerForm_AreaSet
        Me.cb_ec_DLine_Check.BackGroundColor = System.Drawing.Color.White
        Me.cb_ec_DLine_Check.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_ec_DLine_Check.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_ec_DLine_Check.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_ec_DLine_Check.CheckBoxSymbolSize = 17
        Me.cb_ec_DLine_Check.Checked = False
        Me.cb_ec_DLine_Check.CheckLineWidth = 3
        Me.cb_ec_DLine_Check.ImageCheckBox = Nothing
        Me.cb_ec_DLine_Check.ImageUnCheckBox = Nothing
        Me.cb_ec_DLine_Check.Location = New System.Drawing.Point(624, 74)
        Me.cb_ec_DLine_Check.Name = "cb_ec_DLine_Check"
        Me.cb_ec_DLine_Check.OverlapOptimize = True
        Me.cb_ec_DLine_Check.Size = New System.Drawing.Size(19, 18)
        Me.cb_ec_DLine_Check.TabIndex = 171
        Me.cb_ec_DLine_Check.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_ec_DLine_Check.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_ec_DLine_Check.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_ph_CLine_Check
        '
        Me.cb_ph_CLine_Check.BackGround = Me.innerForm_AreaSet
        Me.cb_ph_CLine_Check.BackGroundColor = System.Drawing.Color.White
        Me.cb_ph_CLine_Check.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_ph_CLine_Check.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_ph_CLine_Check.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_ph_CLine_Check.CheckBoxSymbolSize = 17
        Me.cb_ph_CLine_Check.Checked = True
        Me.cb_ph_CLine_Check.CheckLineWidth = 3
        Me.cb_ph_CLine_Check.ImageCheckBox = Nothing
        Me.cb_ph_CLine_Check.ImageUnCheckBox = Nothing
        Me.cb_ph_CLine_Check.Location = New System.Drawing.Point(579, 142)
        Me.cb_ph_CLine_Check.Name = "cb_ph_CLine_Check"
        Me.cb_ph_CLine_Check.OverlapOptimize = True
        Me.cb_ph_CLine_Check.Size = New System.Drawing.Size(19, 18)
        Me.cb_ph_CLine_Check.TabIndex = 170
        Me.cb_ph_CLine_Check.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_ph_CLine_Check.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_ph_CLine_Check.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'ud_ecValue_Setting
        '
        Me.ud_ecValue_Setting.BackGround = Me.innerForm_AreaSet
        Me.ud_ecValue_Setting.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_ecValue_Setting.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_ecValue_Setting.BorderStyle = SmartX.SmartUpDown.BORDERSTYLES.FixedSingle
        '
        '
        '
        Me.ud_ecValue_Setting.ButtonDown.BackGround = Nothing
        Me.ud_ecValue_Setting.ButtonDown.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_ecValue_Setting.ButtonDown.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_ecValue_Setting.ButtonDown.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_ecValue_Setting.ButtonDown.ButtonImageAutoSize = False
        Me.ud_ecValue_Setting.ButtonDown.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_ecValue_Setting.ButtonDown.ButtonText = ""
        Me.ud_ecValue_Setting.ButtonDown.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_ecValue_Setting.ButtonDown.GroupID = 0
        Me.ud_ecValue_Setting.ButtonDown.ImageDisable = Nothing
        Me.ud_ecValue_Setting.ButtonDown.ImageDown = CType(resources.GetObject("resource.ImageDown16"), System.Drawing.Image)
        Me.ud_ecValue_Setting.ButtonDown.ImageUp = CType(resources.GetObject("resource.ImageUp16"), System.Drawing.Image)
        Me.ud_ecValue_Setting.ButtonDown.Location = New System.Drawing.Point(78, 3)
        Me.ud_ecValue_Setting.ButtonDown.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_ecValue_Setting.ButtonDown.Name = "SmartUpDown_m_butDown"
        Me.ud_ecValue_Setting.ButtonDown.NestedClickEventPrevent = False
        Me.ud_ecValue_Setting.ButtonDown.OutlinePixel = 1
        Me.ud_ecValue_Setting.ButtonDown.OverlapOptimize = True
        Me.ud_ecValue_Setting.ButtonDown.RepeatInterval = 100
        Me.ud_ecValue_Setting.ButtonDown.RepeatIntervalAccelerate = Nothing
        Me.ud_ecValue_Setting.ButtonDown.RoundSize = 10
        Me.ud_ecValue_Setting.ButtonDown.SafeInterval = 100
        Me.ud_ecValue_Setting.ButtonDown.Size = New System.Drawing.Size(30, 27)
        Me.ud_ecValue_Setting.ButtonDown.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_ecValue_Setting.ButtonDown.TabIndex = 0
        Me.ud_ecValue_Setting.ButtonDown.Text = Nothing
        Me.ud_ecValue_Setting.ButtonDown.TextColor = System.Drawing.Color.White
        Me.ud_ecValue_Setting.ButtonDown.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_ecValue_Setting.ButtonDown.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_ecValue_Setting.ButtonDown.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_ecValue_Setting.ButtonDown.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        '
        '
        Me.ud_ecValue_Setting.ButtonUp.BackGround = Nothing
        Me.ud_ecValue_Setting.ButtonUp.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_ecValue_Setting.ButtonUp.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_ecValue_Setting.ButtonUp.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_ecValue_Setting.ButtonUp.ButtonImageAutoSize = False
        Me.ud_ecValue_Setting.ButtonUp.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_ecValue_Setting.ButtonUp.ButtonText = ""
        Me.ud_ecValue_Setting.ButtonUp.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_ecValue_Setting.ButtonUp.GroupID = 0
        Me.ud_ecValue_Setting.ButtonUp.ImageDisable = Nothing
        Me.ud_ecValue_Setting.ButtonUp.ImageDown = CType(resources.GetObject("resource.ImageDown17"), System.Drawing.Image)
        Me.ud_ecValue_Setting.ButtonUp.ImageUp = CType(resources.GetObject("resource.ImageUp17"), System.Drawing.Image)
        Me.ud_ecValue_Setting.ButtonUp.Location = New System.Drawing.Point(47, 3)
        Me.ud_ecValue_Setting.ButtonUp.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_ecValue_Setting.ButtonUp.Name = "SmartUpDown_m_butUp"
        Me.ud_ecValue_Setting.ButtonUp.NestedClickEventPrevent = False
        Me.ud_ecValue_Setting.ButtonUp.OutlinePixel = 1
        Me.ud_ecValue_Setting.ButtonUp.OverlapOptimize = True
        Me.ud_ecValue_Setting.ButtonUp.RepeatInterval = 100
        Me.ud_ecValue_Setting.ButtonUp.RepeatIntervalAccelerate = Nothing
        Me.ud_ecValue_Setting.ButtonUp.RoundSize = 10
        Me.ud_ecValue_Setting.ButtonUp.SafeInterval = 100
        Me.ud_ecValue_Setting.ButtonUp.Size = New System.Drawing.Size(30, 27)
        Me.ud_ecValue_Setting.ButtonUp.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_ecValue_Setting.ButtonUp.TabIndex = 1
        Me.ud_ecValue_Setting.ButtonUp.Text = Nothing
        Me.ud_ecValue_Setting.ButtonUp.TextColor = System.Drawing.Color.White
        Me.ud_ecValue_Setting.ButtonUp.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_ecValue_Setting.ButtonUp.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_ecValue_Setting.ButtonUp.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_ecValue_Setting.ButtonUp.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        Me.ud_ecValue_Setting.DataSource = Nothing
        Me.ud_ecValue_Setting.Font = New System.Drawing.Font("Tahoma", 16.0!, System.Drawing.FontStyle.Bold)
        Me.ud_ecValue_Setting.FormatString = "0.0"
        Me.ud_ecValue_Setting.Increment = New Decimal(New Integer() {1, 0, 0, 65536})
        Me.ud_ecValue_Setting.LayoutStyle = SmartX.SmartUpDown.LAYOUTSTYPES.CUSTOM
        Me.ud_ecValue_Setting.Location = New System.Drawing.Point(402, 73)
        Me.ud_ecValue_Setting.Maximum = New Decimal(New Integer() {90, 0, 0, 65536})
        Me.ud_ecValue_Setting.Minimum = New Decimal(New Integer() {3, 0, 0, 65536})
        Me.ud_ecValue_Setting.Name = "ud_ecValue_Setting"
        Me.ud_ecValue_Setting.OverlapOptimize = True
        Me.ud_ecValue_Setting.RepeatInterval = 100
        Me.ud_ecValue_Setting.RepeatIntervalAccelerate = Nothing
        Me.ud_ecValue_Setting.SafeInterval = 100
        Me.ud_ecValue_Setting.SelectItemIndex = 0
        Me.ud_ecValue_Setting.Size = New System.Drawing.Size(110, 32)
        Me.ud_ecValue_Setting.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_ecValue_Setting.TabIndex = 169
        Me.ud_ecValue_Setting.TextColor = System.Drawing.Color.Red
        Me.ud_ecValue_Setting.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_ecValue_Setting.TextHAlign = SmartX.SmartUpDown.TextHorAlign.Right
        Me.ud_ecValue_Setting.TextHeight = 30
        Me.ud_ecValue_Setting.TextLabelBoundaryLine = True
        Me.ud_ecValue_Setting.TextLocation = New System.Drawing.Point(0, 0)
        Me.ud_ecValue_Setting.TextVAlign = SmartX.SmartUpDown.TextVerAlign.Middle
        Me.ud_ecValue_Setting.TextWidth = 44
        Me.ud_ecValue_Setting.Units = ""
        Me.ud_ecValue_Setting.UpDownButtonSize = 30
        Me.ud_ecValue_Setting.Value = New Decimal(New Integer() {3, 0, 0, 0})
        Me.ud_ecValue_Setting.ValueItems = Nothing
        '
        'cb_ec_ELine_Check
        '
        Me.cb_ec_ELine_Check.BackGround = Me.innerForm_AreaSet
        Me.cb_ec_ELine_Check.BackGroundColor = System.Drawing.Color.White
        Me.cb_ec_ELine_Check.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_ec_ELine_Check.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_ec_ELine_Check.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_ec_ELine_Check.CheckBoxSymbolSize = 17
        Me.cb_ec_ELine_Check.Checked = False
        Me.cb_ec_ELine_Check.CheckLineWidth = 3
        Me.cb_ec_ELine_Check.ImageCheckBox = Nothing
        Me.cb_ec_ELine_Check.ImageUnCheckBox = Nothing
        Me.cb_ec_ELine_Check.Location = New System.Drawing.Point(671, 74)
        Me.cb_ec_ELine_Check.Name = "cb_ec_ELine_Check"
        Me.cb_ec_ELine_Check.OverlapOptimize = True
        Me.cb_ec_ELine_Check.Size = New System.Drawing.Size(19, 18)
        Me.cb_ec_ELine_Check.TabIndex = 168
        Me.cb_ec_ELine_Check.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_ec_ELine_Check.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_ec_ELine_Check.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_ph_DLine_Check
        '
        Me.cb_ph_DLine_Check.BackGround = Me.innerForm_AreaSet
        Me.cb_ph_DLine_Check.BackGroundColor = System.Drawing.Color.White
        Me.cb_ph_DLine_Check.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_ph_DLine_Check.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_ph_DLine_Check.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_ph_DLine_Check.CheckBoxSymbolSize = 17
        Me.cb_ph_DLine_Check.Checked = False
        Me.cb_ph_DLine_Check.CheckLineWidth = 3
        Me.cb_ph_DLine_Check.ImageCheckBox = Nothing
        Me.cb_ph_DLine_Check.ImageUnCheckBox = Nothing
        Me.cb_ph_DLine_Check.Location = New System.Drawing.Point(624, 142)
        Me.cb_ph_DLine_Check.Name = "cb_ph_DLine_Check"
        Me.cb_ph_DLine_Check.OverlapOptimize = True
        Me.cb_ph_DLine_Check.Size = New System.Drawing.Size(19, 18)
        Me.cb_ph_DLine_Check.TabIndex = 167
        Me.cb_ph_DLine_Check.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_ph_DLine_Check.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_ph_DLine_Check.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_ec_BLine_Check
        '
        Me.cb_ec_BLine_Check.BackGround = Me.innerForm_AreaSet
        Me.cb_ec_BLine_Check.BackGroundColor = System.Drawing.Color.White
        Me.cb_ec_BLine_Check.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_ec_BLine_Check.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_ec_BLine_Check.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_ec_BLine_Check.CheckBoxSymbolSize = 17
        Me.cb_ec_BLine_Check.Checked = True
        Me.cb_ec_BLine_Check.CheckLineWidth = 3
        Me.cb_ec_BLine_Check.ImageCheckBox = Nothing
        Me.cb_ec_BLine_Check.ImageUnCheckBox = Nothing
        Me.cb_ec_BLine_Check.Location = New System.Drawing.Point(579, 74)
        Me.cb_ec_BLine_Check.Name = "cb_ec_BLine_Check"
        Me.cb_ec_BLine_Check.OverlapOptimize = True
        Me.cb_ec_BLine_Check.Size = New System.Drawing.Size(19, 18)
        Me.cb_ec_BLine_Check.TabIndex = 166
        Me.cb_ec_BLine_Check.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_ec_BLine_Check.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_ec_BLine_Check.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_ec_ALine_Check
        '
        Me.cb_ec_ALine_Check.BackGround = Me.innerForm_AreaSet
        Me.cb_ec_ALine_Check.BackGroundColor = System.Drawing.Color.White
        Me.cb_ec_ALine_Check.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_ec_ALine_Check.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_ec_ALine_Check.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_ec_ALine_Check.CheckBoxSymbolSize = 17
        Me.cb_ec_ALine_Check.Checked = True
        Me.cb_ec_ALine_Check.CheckLineWidth = 3
        Me.cb_ec_ALine_Check.ImageCheckBox = Nothing
        Me.cb_ec_ALine_Check.ImageUnCheckBox = Nothing
        Me.cb_ec_ALine_Check.Location = New System.Drawing.Point(534, 74)
        Me.cb_ec_ALine_Check.Name = "cb_ec_ALine_Check"
        Me.cb_ec_ALine_Check.OverlapOptimize = True
        Me.cb_ec_ALine_Check.Size = New System.Drawing.Size(19, 18)
        Me.cb_ec_ALine_Check.TabIndex = 165
        Me.cb_ec_ALine_Check.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_ec_ALine_Check.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_ec_ALine_Check.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'pb_areaSet_12
        '
        Me.pb_areaSet_12.BackColor = System.Drawing.Color.Lime
        Me.pb_areaSet_12.Location = New System.Drawing.Point(20, 381)
        Me.pb_areaSet_12.Name = "pb_areaSet_12"
        Me.pb_areaSet_12.Size = New System.Drawing.Size(12, 20)
        '
        'pb_areaSet_11
        '
        Me.pb_areaSet_11.BackColor = System.Drawing.Color.Lime
        Me.pb_areaSet_11.Location = New System.Drawing.Point(20, 353)
        Me.pb_areaSet_11.Name = "pb_areaSet_11"
        Me.pb_areaSet_11.Size = New System.Drawing.Size(12, 20)
        '
        'pb_areaSet_10
        '
        Me.pb_areaSet_10.BackColor = System.Drawing.Color.Lime
        Me.pb_areaSet_10.Location = New System.Drawing.Point(20, 326)
        Me.pb_areaSet_10.Name = "pb_areaSet_10"
        Me.pb_areaSet_10.Size = New System.Drawing.Size(12, 20)
        '
        'pb_areaSet_9
        '
        Me.pb_areaSet_9.BackColor = System.Drawing.Color.Lime
        Me.pb_areaSet_9.Location = New System.Drawing.Point(20, 300)
        Me.pb_areaSet_9.Name = "pb_areaSet_9"
        Me.pb_areaSet_9.Size = New System.Drawing.Size(12, 20)
        '
        'pb_areaSet_8
        '
        Me.pb_areaSet_8.BackColor = System.Drawing.Color.Lime
        Me.pb_areaSet_8.Location = New System.Drawing.Point(20, 273)
        Me.pb_areaSet_8.Name = "pb_areaSet_8"
        Me.pb_areaSet_8.Size = New System.Drawing.Size(12, 20)
        '
        'pb_areaSet_7
        '
        Me.pb_areaSet_7.BackColor = System.Drawing.Color.Lime
        Me.pb_areaSet_7.Location = New System.Drawing.Point(20, 246)
        Me.pb_areaSet_7.Name = "pb_areaSet_7"
        Me.pb_areaSet_7.Size = New System.Drawing.Size(12, 20)
        '
        'pb_areaSet_2
        '
        Me.pb_areaSet_2.BackColor = System.Drawing.Color.Lime
        Me.pb_areaSet_2.Location = New System.Drawing.Point(20, 111)
        Me.pb_areaSet_2.Name = "pb_areaSet_2"
        Me.pb_areaSet_2.Size = New System.Drawing.Size(12, 20)
        '
        'pb_areaSet_3
        '
        Me.pb_areaSet_3.BackColor = System.Drawing.Color.Lime
        Me.pb_areaSet_3.Location = New System.Drawing.Point(20, 138)
        Me.pb_areaSet_3.Name = "pb_areaSet_3"
        Me.pb_areaSet_3.Size = New System.Drawing.Size(12, 20)
        '
        'pb_areaSet_6
        '
        Me.pb_areaSet_6.BackColor = System.Drawing.Color.Lime
        Me.pb_areaSet_6.Location = New System.Drawing.Point(20, 219)
        Me.pb_areaSet_6.Name = "pb_areaSet_6"
        Me.pb_areaSet_6.Size = New System.Drawing.Size(12, 20)
        '
        'pb_areaSet_5
        '
        Me.pb_areaSet_5.BackColor = System.Drawing.Color.Lime
        Me.pb_areaSet_5.Location = New System.Drawing.Point(20, 192)
        Me.pb_areaSet_5.Name = "pb_areaSet_5"
        Me.pb_areaSet_5.Size = New System.Drawing.Size(12, 20)
        '
        'pb_areaSet_4
        '
        Me.pb_areaSet_4.BackColor = System.Drawing.Color.Lime
        Me.pb_areaSet_4.Location = New System.Drawing.Point(20, 165)
        Me.pb_areaSet_4.Name = "pb_areaSet_4"
        Me.pb_areaSet_4.Size = New System.Drawing.Size(12, 20)
        '
        'pb_areaSet_1
        '
        Me.pb_areaSet_1.BackColor = System.Drawing.Color.Lime
        Me.pb_areaSet_1.Location = New System.Drawing.Point(20, 84)
        Me.pb_areaSet_1.Name = "pb_areaSet_1"
        Me.pb_areaSet_1.Size = New System.Drawing.Size(12, 20)
        '
        'pb_wash_1
        '
        Me.pb_wash_1.BackColor = System.Drawing.Color.Lime
        Me.pb_wash_1.Image = CType(resources.GetObject("pb_wash_1.Image"), System.Drawing.Image)
        Me.pb_wash_1.Location = New System.Drawing.Point(309, 81)
        Me.pb_wash_1.Name = "pb_wash_1"
        Me.pb_wash_1.Size = New System.Drawing.Size(39, 25)
        Me.pb_wash_1.Visible = False
        '
        'label_area
        '
        Me.label_area.BackGround = Me.innerForm_AreaSet
        Me.label_area.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_area.BorderColor = System.Drawing.Color.White
        Me.label_area.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_area.Font = New System.Drawing.Font("Arial", 18.0!, System.Drawing.FontStyle.Bold)
        Me.label_area.ForeColor = System.Drawing.Color.White
        Me.label_area.LineSpacing = 0.0!
        Me.label_area.Location = New System.Drawing.Point(454, 11)
        Me.label_area.Name = "label_area"
        Me.label_area.OverlapOptimize = True
        Me.label_area.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_area.Radius = 3
        Me.label_area.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_area.Size = New System.Drawing.Size(31, 21)
        Me.label_area.TabIndex = 136
        Me.label_area.Text = "12"
        Me.label_area.TextColor = System.Drawing.Color.White
        Me.label_area.TextColorDisable = System.Drawing.Color.Gray
        Me.label_area.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_area.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_area.Wordwrap = False
        '
        'radio_TimeSupply
        '
        Me.radio_TimeSupply.BackGround = Me.innerForm_AreaSet
        Me.radio_TimeSupply.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_TimeSupply.Checked = True
        Me.radio_TimeSupply.GroupID = 200
        Me.radio_TimeSupply.ImageCheckRadioButton = Nothing
        Me.radio_TimeSupply.ImageUnCheckRadioButton = Nothing
        Me.radio_TimeSupply.Location = New System.Drawing.Point(327, 14)
        Me.radio_TimeSupply.Name = "radio_TimeSupply"
        Me.radio_TimeSupply.OutputOnly = False
        Me.radio_TimeSupply.OverlapOptimize = True
        Me.radio_TimeSupply.RadioBackColor = System.Drawing.Color.White
        Me.radio_TimeSupply.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_TimeSupply.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_TimeSupply.RadioSymbolSize = 14
        Me.radio_TimeSupply.Shadow = False
        Me.radio_TimeSupply.Size = New System.Drawing.Size(42, 20)
        Me.radio_TimeSupply.TabIndex = 126
        Me.radio_TimeSupply.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_TimeSupply.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_TimeSupply.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_MeterSupply
        '
        Me.radio_MeterSupply.BackGround = Me.innerForm_AreaSet
        Me.radio_MeterSupply.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_MeterSupply.Checked = False
        Me.radio_MeterSupply.GroupID = 200
        Me.radio_MeterSupply.ImageCheckRadioButton = Nothing
        Me.radio_MeterSupply.ImageUnCheckRadioButton = Nothing
        Me.radio_MeterSupply.Location = New System.Drawing.Point(248, 14)
        Me.radio_MeterSupply.Name = "radio_MeterSupply"
        Me.radio_MeterSupply.OutputOnly = False
        Me.radio_MeterSupply.OverlapOptimize = True
        Me.radio_MeterSupply.RadioBackColor = System.Drawing.Color.White
        Me.radio_MeterSupply.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_MeterSupply.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_MeterSupply.RadioSymbolSize = 14
        Me.radio_MeterSupply.Shadow = False
        Me.radio_MeterSupply.Size = New System.Drawing.Size(42, 20)
        Me.radio_MeterSupply.TabIndex = 125
        Me.radio_MeterSupply.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_MeterSupply.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_MeterSupply.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'label_Supply_area12
        '
        Me.label_Supply_area12.BackGround = Me.innerForm_AreaSet
        Me.label_Supply_area12.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Supply_area12.BorderColor = System.Drawing.Color.Black
        Me.label_Supply_area12.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_Supply_area12.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.label_Supply_area12.ForeColor = System.Drawing.Color.Red
        Me.label_Supply_area12.LineSpacing = 0.0!
        Me.label_Supply_area12.Location = New System.Drawing.Point(242, 380)
        Me.label_Supply_area12.Name = "label_Supply_area12"
        Me.label_Supply_area12.OverlapOptimize = True
        Me.label_Supply_area12.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_Supply_area12.Radius = 3
        Me.label_Supply_area12.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Supply_area12.Size = New System.Drawing.Size(63, 21)
        Me.label_Supply_area12.TabIndex = 76
        Me.label_Supply_area12.Text = "500"
        Me.label_Supply_area12.TextColor = System.Drawing.Color.Red
        Me.label_Supply_area12.TextColorDisable = System.Drawing.Color.Gray
        Me.label_Supply_area12.TextHAlign = SmartX.SmartLabel.TextHorAlign.Right
        Me.label_Supply_area12.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_Supply_area12.Wordwrap = False
        '
        'label_Supply_area11
        '
        Me.label_Supply_area11.BackGround = Me.innerForm_AreaSet
        Me.label_Supply_area11.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Supply_area11.BorderColor = System.Drawing.Color.Black
        Me.label_Supply_area11.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_Supply_area11.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.label_Supply_area11.ForeColor = System.Drawing.Color.Red
        Me.label_Supply_area11.LineSpacing = 0.0!
        Me.label_Supply_area11.Location = New System.Drawing.Point(242, 353)
        Me.label_Supply_area11.Name = "label_Supply_area11"
        Me.label_Supply_area11.OverlapOptimize = True
        Me.label_Supply_area11.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_Supply_area11.Radius = 3
        Me.label_Supply_area11.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Supply_area11.Size = New System.Drawing.Size(63, 21)
        Me.label_Supply_area11.TabIndex = 75
        Me.label_Supply_area11.Text = "500"
        Me.label_Supply_area11.TextColor = System.Drawing.Color.Red
        Me.label_Supply_area11.TextColorDisable = System.Drawing.Color.Gray
        Me.label_Supply_area11.TextHAlign = SmartX.SmartLabel.TextHorAlign.Right
        Me.label_Supply_area11.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_Supply_area11.Wordwrap = False
        '
        'label_Supply_area10
        '
        Me.label_Supply_area10.BackGround = Me.innerForm_AreaSet
        Me.label_Supply_area10.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Supply_area10.BorderColor = System.Drawing.Color.Black
        Me.label_Supply_area10.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_Supply_area10.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.label_Supply_area10.ForeColor = System.Drawing.Color.Red
        Me.label_Supply_area10.LineSpacing = 0.0!
        Me.label_Supply_area10.Location = New System.Drawing.Point(242, 326)
        Me.label_Supply_area10.Name = "label_Supply_area10"
        Me.label_Supply_area10.OverlapOptimize = True
        Me.label_Supply_area10.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_Supply_area10.Radius = 3
        Me.label_Supply_area10.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Supply_area10.Size = New System.Drawing.Size(63, 21)
        Me.label_Supply_area10.TabIndex = 74
        Me.label_Supply_area10.Text = "500"
        Me.label_Supply_area10.TextColor = System.Drawing.Color.Red
        Me.label_Supply_area10.TextColorDisable = System.Drawing.Color.Gray
        Me.label_Supply_area10.TextHAlign = SmartX.SmartLabel.TextHorAlign.Right
        Me.label_Supply_area10.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_Supply_area10.Wordwrap = False
        '
        'label_Supply_area9
        '
        Me.label_Supply_area9.BackGround = Me.innerForm_AreaSet
        Me.label_Supply_area9.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Supply_area9.BorderColor = System.Drawing.Color.Black
        Me.label_Supply_area9.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_Supply_area9.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.label_Supply_area9.ForeColor = System.Drawing.Color.Red
        Me.label_Supply_area9.LineSpacing = 0.0!
        Me.label_Supply_area9.Location = New System.Drawing.Point(242, 299)
        Me.label_Supply_area9.Name = "label_Supply_area9"
        Me.label_Supply_area9.OverlapOptimize = True
        Me.label_Supply_area9.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_Supply_area9.Radius = 3
        Me.label_Supply_area9.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Supply_area9.Size = New System.Drawing.Size(63, 21)
        Me.label_Supply_area9.TabIndex = 73
        Me.label_Supply_area9.Text = "500"
        Me.label_Supply_area9.TextColor = System.Drawing.Color.Red
        Me.label_Supply_area9.TextColorDisable = System.Drawing.Color.Gray
        Me.label_Supply_area9.TextHAlign = SmartX.SmartLabel.TextHorAlign.Right
        Me.label_Supply_area9.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_Supply_area9.Wordwrap = False
        '
        'label_Supply_area8
        '
        Me.label_Supply_area8.BackGround = Me.innerForm_AreaSet
        Me.label_Supply_area8.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Supply_area8.BorderColor = System.Drawing.Color.Black
        Me.label_Supply_area8.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_Supply_area8.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.label_Supply_area8.ForeColor = System.Drawing.Color.Red
        Me.label_Supply_area8.LineSpacing = 0.0!
        Me.label_Supply_area8.Location = New System.Drawing.Point(242, 272)
        Me.label_Supply_area8.Name = "label_Supply_area8"
        Me.label_Supply_area8.OverlapOptimize = True
        Me.label_Supply_area8.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_Supply_area8.Radius = 3
        Me.label_Supply_area8.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Supply_area8.Size = New System.Drawing.Size(63, 21)
        Me.label_Supply_area8.TabIndex = 72
        Me.label_Supply_area8.Text = "500"
        Me.label_Supply_area8.TextColor = System.Drawing.Color.Red
        Me.label_Supply_area8.TextColorDisable = System.Drawing.Color.Gray
        Me.label_Supply_area8.TextHAlign = SmartX.SmartLabel.TextHorAlign.Right
        Me.label_Supply_area8.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_Supply_area8.Wordwrap = False
        '
        'label_Supply_area7
        '
        Me.label_Supply_area7.BackGround = Me.innerForm_AreaSet
        Me.label_Supply_area7.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Supply_area7.BorderColor = System.Drawing.Color.Black
        Me.label_Supply_area7.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_Supply_area7.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.label_Supply_area7.ForeColor = System.Drawing.Color.Red
        Me.label_Supply_area7.LineSpacing = 0.0!
        Me.label_Supply_area7.Location = New System.Drawing.Point(242, 245)
        Me.label_Supply_area7.Name = "label_Supply_area7"
        Me.label_Supply_area7.OverlapOptimize = True
        Me.label_Supply_area7.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_Supply_area7.Radius = 3
        Me.label_Supply_area7.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Supply_area7.Size = New System.Drawing.Size(63, 21)
        Me.label_Supply_area7.TabIndex = 71
        Me.label_Supply_area7.Text = "500"
        Me.label_Supply_area7.TextColor = System.Drawing.Color.Red
        Me.label_Supply_area7.TextColorDisable = System.Drawing.Color.Gray
        Me.label_Supply_area7.TextHAlign = SmartX.SmartLabel.TextHorAlign.Right
        Me.label_Supply_area7.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_Supply_area7.Wordwrap = False
        '
        'label_Supply_area6
        '
        Me.label_Supply_area6.BackGround = Me.innerForm_AreaSet
        Me.label_Supply_area6.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Supply_area6.BorderColor = System.Drawing.Color.Black
        Me.label_Supply_area6.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_Supply_area6.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.label_Supply_area6.ForeColor = System.Drawing.Color.Red
        Me.label_Supply_area6.LineSpacing = 0.0!
        Me.label_Supply_area6.Location = New System.Drawing.Point(242, 218)
        Me.label_Supply_area6.Name = "label_Supply_area6"
        Me.label_Supply_area6.OverlapOptimize = True
        Me.label_Supply_area6.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_Supply_area6.Radius = 3
        Me.label_Supply_area6.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Supply_area6.Size = New System.Drawing.Size(63, 21)
        Me.label_Supply_area6.TabIndex = 70
        Me.label_Supply_area6.Text = "500"
        Me.label_Supply_area6.TextColor = System.Drawing.Color.Red
        Me.label_Supply_area6.TextColorDisable = System.Drawing.Color.Gray
        Me.label_Supply_area6.TextHAlign = SmartX.SmartLabel.TextHorAlign.Right
        Me.label_Supply_area6.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_Supply_area6.Wordwrap = False
        '
        'label_Supply_area5
        '
        Me.label_Supply_area5.BackGround = Me.innerForm_AreaSet
        Me.label_Supply_area5.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Supply_area5.BorderColor = System.Drawing.Color.Black
        Me.label_Supply_area5.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_Supply_area5.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.label_Supply_area5.ForeColor = System.Drawing.Color.Red
        Me.label_Supply_area5.LineSpacing = 0.0!
        Me.label_Supply_area5.Location = New System.Drawing.Point(242, 191)
        Me.label_Supply_area5.Name = "label_Supply_area5"
        Me.label_Supply_area5.OverlapOptimize = True
        Me.label_Supply_area5.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_Supply_area5.Radius = 3
        Me.label_Supply_area5.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Supply_area5.Size = New System.Drawing.Size(63, 21)
        Me.label_Supply_area5.TabIndex = 69
        Me.label_Supply_area5.Text = "500"
        Me.label_Supply_area5.TextColor = System.Drawing.Color.Red
        Me.label_Supply_area5.TextColorDisable = System.Drawing.Color.Gray
        Me.label_Supply_area5.TextHAlign = SmartX.SmartLabel.TextHorAlign.Right
        Me.label_Supply_area5.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_Supply_area5.Wordwrap = False
        '
        'label_Supply_area4
        '
        Me.label_Supply_area4.BackGround = Me.innerForm_AreaSet
        Me.label_Supply_area4.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Supply_area4.BorderColor = System.Drawing.Color.Black
        Me.label_Supply_area4.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_Supply_area4.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.label_Supply_area4.ForeColor = System.Drawing.Color.Red
        Me.label_Supply_area4.LineSpacing = 0.0!
        Me.label_Supply_area4.Location = New System.Drawing.Point(242, 164)
        Me.label_Supply_area4.Name = "label_Supply_area4"
        Me.label_Supply_area4.OverlapOptimize = True
        Me.label_Supply_area4.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_Supply_area4.Radius = 3
        Me.label_Supply_area4.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Supply_area4.Size = New System.Drawing.Size(63, 21)
        Me.label_Supply_area4.TabIndex = 68
        Me.label_Supply_area4.Text = "500"
        Me.label_Supply_area4.TextColor = System.Drawing.Color.Red
        Me.label_Supply_area4.TextColorDisable = System.Drawing.Color.Gray
        Me.label_Supply_area4.TextHAlign = SmartX.SmartLabel.TextHorAlign.Right
        Me.label_Supply_area4.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_Supply_area4.Wordwrap = False
        '
        'label_Supply_area3
        '
        Me.label_Supply_area3.BackGround = Me.innerForm_AreaSet
        Me.label_Supply_area3.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Supply_area3.BorderColor = System.Drawing.Color.Black
        Me.label_Supply_area3.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_Supply_area3.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.label_Supply_area3.ForeColor = System.Drawing.Color.Red
        Me.label_Supply_area3.LineSpacing = 0.0!
        Me.label_Supply_area3.Location = New System.Drawing.Point(242, 137)
        Me.label_Supply_area3.Name = "label_Supply_area3"
        Me.label_Supply_area3.OverlapOptimize = True
        Me.label_Supply_area3.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_Supply_area3.Radius = 3
        Me.label_Supply_area3.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Supply_area3.Size = New System.Drawing.Size(63, 21)
        Me.label_Supply_area3.TabIndex = 67
        Me.label_Supply_area3.Text = "500"
        Me.label_Supply_area3.TextColor = System.Drawing.Color.Red
        Me.label_Supply_area3.TextColorDisable = System.Drawing.Color.Gray
        Me.label_Supply_area3.TextHAlign = SmartX.SmartLabel.TextHorAlign.Right
        Me.label_Supply_area3.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_Supply_area3.Wordwrap = False
        '
        'label_Supply_area2
        '
        Me.label_Supply_area2.BackGround = Me.innerForm_AreaSet
        Me.label_Supply_area2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Supply_area2.BorderColor = System.Drawing.Color.Black
        Me.label_Supply_area2.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_Supply_area2.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.label_Supply_area2.ForeColor = System.Drawing.Color.Red
        Me.label_Supply_area2.LineSpacing = 0.0!
        Me.label_Supply_area2.Location = New System.Drawing.Point(242, 110)
        Me.label_Supply_area2.Name = "label_Supply_area2"
        Me.label_Supply_area2.OverlapOptimize = True
        Me.label_Supply_area2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_Supply_area2.Radius = 3
        Me.label_Supply_area2.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Supply_area2.Size = New System.Drawing.Size(63, 21)
        Me.label_Supply_area2.TabIndex = 66
        Me.label_Supply_area2.Text = "500"
        Me.label_Supply_area2.TextColor = System.Drawing.Color.Red
        Me.label_Supply_area2.TextColorDisable = System.Drawing.Color.Gray
        Me.label_Supply_area2.TextHAlign = SmartX.SmartLabel.TextHorAlign.Right
        Me.label_Supply_area2.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_Supply_area2.Wordwrap = False
        '
        'label_Supply_area1
        '
        Me.label_Supply_area1.BackGround = Me.innerForm_AreaSet
        Me.label_Supply_area1.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Supply_area1.BorderColor = System.Drawing.Color.Black
        Me.label_Supply_area1.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_Supply_area1.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.label_Supply_area1.ForeColor = System.Drawing.Color.Red
        Me.label_Supply_area1.LineSpacing = 0.0!
        Me.label_Supply_area1.Location = New System.Drawing.Point(242, 83)
        Me.label_Supply_area1.Name = "label_Supply_area1"
        Me.label_Supply_area1.OverlapOptimize = True
        Me.label_Supply_area1.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_Supply_area1.Radius = 3
        Me.label_Supply_area1.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Supply_area1.Size = New System.Drawing.Size(63, 21)
        Me.label_Supply_area1.TabIndex = 65
        Me.label_Supply_area1.Text = "500"
        Me.label_Supply_area1.TextColor = System.Drawing.Color.Red
        Me.label_Supply_area1.TextColorDisable = System.Drawing.Color.Gray
        Me.label_Supply_area1.TextHAlign = SmartX.SmartLabel.TextHorAlign.Right
        Me.label_Supply_area1.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_Supply_area1.Wordwrap = False
        '
        'label_pH_area12
        '
        Me.label_pH_area12.BackGround = Me.innerForm_AreaSet
        Me.label_pH_area12.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_pH_area12.BorderColor = System.Drawing.Color.Black
        Me.label_pH_area12.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_pH_area12.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.label_pH_area12.ForeColor = System.Drawing.Color.Red
        Me.label_pH_area12.LineSpacing = 0.0!
        Me.label_pH_area12.Location = New System.Drawing.Point(179, 381)
        Me.label_pH_area12.Name = "label_pH_area12"
        Me.label_pH_area12.OverlapOptimize = True
        Me.label_pH_area12.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_pH_area12.Radius = 3
        Me.label_pH_area12.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_pH_area12.Size = New System.Drawing.Size(57, 21)
        Me.label_pH_area12.TabIndex = 64
        Me.label_pH_area12.Text = "6.0"
        Me.label_pH_area12.TextColor = System.Drawing.Color.Red
        Me.label_pH_area12.TextColorDisable = System.Drawing.Color.Gray
        Me.label_pH_area12.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_pH_area12.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_pH_area12.Wordwrap = False
        '
        'label_pH_area11
        '
        Me.label_pH_area11.BackGround = Me.innerForm_AreaSet
        Me.label_pH_area11.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_pH_area11.BorderColor = System.Drawing.Color.Black
        Me.label_pH_area11.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_pH_area11.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.label_pH_area11.ForeColor = System.Drawing.Color.Red
        Me.label_pH_area11.LineSpacing = 0.0!
        Me.label_pH_area11.Location = New System.Drawing.Point(179, 353)
        Me.label_pH_area11.Name = "label_pH_area11"
        Me.label_pH_area11.OverlapOptimize = True
        Me.label_pH_area11.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_pH_area11.Radius = 3
        Me.label_pH_area11.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_pH_area11.Size = New System.Drawing.Size(57, 21)
        Me.label_pH_area11.TabIndex = 63
        Me.label_pH_area11.Text = "6.0"
        Me.label_pH_area11.TextColor = System.Drawing.Color.Red
        Me.label_pH_area11.TextColorDisable = System.Drawing.Color.Gray
        Me.label_pH_area11.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_pH_area11.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_pH_area11.Wordwrap = False
        '
        'label_pH_area10
        '
        Me.label_pH_area10.BackGround = Me.innerForm_AreaSet
        Me.label_pH_area10.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_pH_area10.BorderColor = System.Drawing.Color.Black
        Me.label_pH_area10.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_pH_area10.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.label_pH_area10.ForeColor = System.Drawing.Color.Red
        Me.label_pH_area10.LineSpacing = 0.0!
        Me.label_pH_area10.Location = New System.Drawing.Point(179, 326)
        Me.label_pH_area10.Name = "label_pH_area10"
        Me.label_pH_area10.OverlapOptimize = True
        Me.label_pH_area10.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_pH_area10.Radius = 3
        Me.label_pH_area10.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_pH_area10.Size = New System.Drawing.Size(57, 21)
        Me.label_pH_area10.TabIndex = 62
        Me.label_pH_area10.Text = "6.0"
        Me.label_pH_area10.TextColor = System.Drawing.Color.Red
        Me.label_pH_area10.TextColorDisable = System.Drawing.Color.Gray
        Me.label_pH_area10.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_pH_area10.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_pH_area10.Wordwrap = False
        '
        'label_pH_area9
        '
        Me.label_pH_area9.BackGround = Me.innerForm_AreaSet
        Me.label_pH_area9.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_pH_area9.BorderColor = System.Drawing.Color.Black
        Me.label_pH_area9.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_pH_area9.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.label_pH_area9.ForeColor = System.Drawing.Color.Red
        Me.label_pH_area9.LineSpacing = 0.0!
        Me.label_pH_area9.Location = New System.Drawing.Point(179, 299)
        Me.label_pH_area9.Name = "label_pH_area9"
        Me.label_pH_area9.OverlapOptimize = True
        Me.label_pH_area9.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_pH_area9.Radius = 3
        Me.label_pH_area9.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_pH_area9.Size = New System.Drawing.Size(57, 21)
        Me.label_pH_area9.TabIndex = 61
        Me.label_pH_area9.Text = "6.0"
        Me.label_pH_area9.TextColor = System.Drawing.Color.Red
        Me.label_pH_area9.TextColorDisable = System.Drawing.Color.Gray
        Me.label_pH_area9.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_pH_area9.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_pH_area9.Wordwrap = False
        '
        'label_pH_area8
        '
        Me.label_pH_area8.BackGround = Me.innerForm_AreaSet
        Me.label_pH_area8.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_pH_area8.BorderColor = System.Drawing.Color.Black
        Me.label_pH_area8.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_pH_area8.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.label_pH_area8.ForeColor = System.Drawing.Color.Red
        Me.label_pH_area8.LineSpacing = 0.0!
        Me.label_pH_area8.Location = New System.Drawing.Point(179, 272)
        Me.label_pH_area8.Name = "label_pH_area8"
        Me.label_pH_area8.OverlapOptimize = True
        Me.label_pH_area8.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_pH_area8.Radius = 3
        Me.label_pH_area8.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_pH_area8.Size = New System.Drawing.Size(57, 21)
        Me.label_pH_area8.TabIndex = 60
        Me.label_pH_area8.Text = "6.0"
        Me.label_pH_area8.TextColor = System.Drawing.Color.Red
        Me.label_pH_area8.TextColorDisable = System.Drawing.Color.Gray
        Me.label_pH_area8.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_pH_area8.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_pH_area8.Wordwrap = False
        '
        'label_pH_area7
        '
        Me.label_pH_area7.BackGround = Me.innerForm_AreaSet
        Me.label_pH_area7.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_pH_area7.BorderColor = System.Drawing.Color.Black
        Me.label_pH_area7.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_pH_area7.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.label_pH_area7.ForeColor = System.Drawing.Color.Red
        Me.label_pH_area7.LineSpacing = 0.0!
        Me.label_pH_area7.Location = New System.Drawing.Point(179, 245)
        Me.label_pH_area7.Name = "label_pH_area7"
        Me.label_pH_area7.OverlapOptimize = True
        Me.label_pH_area7.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_pH_area7.Radius = 3
        Me.label_pH_area7.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_pH_area7.Size = New System.Drawing.Size(57, 21)
        Me.label_pH_area7.TabIndex = 59
        Me.label_pH_area7.Text = "6.0"
        Me.label_pH_area7.TextColor = System.Drawing.Color.Red
        Me.label_pH_area7.TextColorDisable = System.Drawing.Color.Gray
        Me.label_pH_area7.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_pH_area7.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_pH_area7.Wordwrap = False
        '
        'label_pH_area6
        '
        Me.label_pH_area6.BackGround = Me.innerForm_AreaSet
        Me.label_pH_area6.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_pH_area6.BorderColor = System.Drawing.Color.Black
        Me.label_pH_area6.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_pH_area6.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.label_pH_area6.ForeColor = System.Drawing.Color.Red
        Me.label_pH_area6.LineSpacing = 0.0!
        Me.label_pH_area6.Location = New System.Drawing.Point(179, 218)
        Me.label_pH_area6.Name = "label_pH_area6"
        Me.label_pH_area6.OverlapOptimize = True
        Me.label_pH_area6.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_pH_area6.Radius = 3
        Me.label_pH_area6.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_pH_area6.Size = New System.Drawing.Size(57, 21)
        Me.label_pH_area6.TabIndex = 58
        Me.label_pH_area6.Text = "6.0"
        Me.label_pH_area6.TextColor = System.Drawing.Color.Red
        Me.label_pH_area6.TextColorDisable = System.Drawing.Color.Gray
        Me.label_pH_area6.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_pH_area6.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_pH_area6.Wordwrap = False
        '
        'label_pH_area5
        '
        Me.label_pH_area5.BackGround = Me.innerForm_AreaSet
        Me.label_pH_area5.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_pH_area5.BorderColor = System.Drawing.Color.Black
        Me.label_pH_area5.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_pH_area5.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.label_pH_area5.ForeColor = System.Drawing.Color.Red
        Me.label_pH_area5.LineSpacing = 0.0!
        Me.label_pH_area5.Location = New System.Drawing.Point(179, 191)
        Me.label_pH_area5.Name = "label_pH_area5"
        Me.label_pH_area5.OverlapOptimize = True
        Me.label_pH_area5.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_pH_area5.Radius = 3
        Me.label_pH_area5.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_pH_area5.Size = New System.Drawing.Size(57, 21)
        Me.label_pH_area5.TabIndex = 57
        Me.label_pH_area5.Text = "6.0"
        Me.label_pH_area5.TextColor = System.Drawing.Color.Red
        Me.label_pH_area5.TextColorDisable = System.Drawing.Color.Gray
        Me.label_pH_area5.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_pH_area5.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_pH_area5.Wordwrap = False
        '
        'label_pH_area4
        '
        Me.label_pH_area4.BackGround = Me.innerForm_AreaSet
        Me.label_pH_area4.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_pH_area4.BorderColor = System.Drawing.Color.Black
        Me.label_pH_area4.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_pH_area4.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.label_pH_area4.ForeColor = System.Drawing.Color.Red
        Me.label_pH_area4.LineSpacing = 0.0!
        Me.label_pH_area4.Location = New System.Drawing.Point(179, 164)
        Me.label_pH_area4.Name = "label_pH_area4"
        Me.label_pH_area4.OverlapOptimize = True
        Me.label_pH_area4.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_pH_area4.Radius = 3
        Me.label_pH_area4.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_pH_area4.Size = New System.Drawing.Size(57, 21)
        Me.label_pH_area4.TabIndex = 56
        Me.label_pH_area4.Text = "6.0"
        Me.label_pH_area4.TextColor = System.Drawing.Color.Red
        Me.label_pH_area4.TextColorDisable = System.Drawing.Color.Gray
        Me.label_pH_area4.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_pH_area4.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_pH_area4.Wordwrap = False
        '
        'label_pH_area3
        '
        Me.label_pH_area3.BackGround = Me.innerForm_AreaSet
        Me.label_pH_area3.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_pH_area3.BorderColor = System.Drawing.Color.Black
        Me.label_pH_area3.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_pH_area3.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.label_pH_area3.ForeColor = System.Drawing.Color.Red
        Me.label_pH_area3.LineSpacing = 0.0!
        Me.label_pH_area3.Location = New System.Drawing.Point(179, 137)
        Me.label_pH_area3.Name = "label_pH_area3"
        Me.label_pH_area3.OverlapOptimize = True
        Me.label_pH_area3.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_pH_area3.Radius = 3
        Me.label_pH_area3.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_pH_area3.Size = New System.Drawing.Size(57, 21)
        Me.label_pH_area3.TabIndex = 55
        Me.label_pH_area3.Text = "6.0"
        Me.label_pH_area3.TextColor = System.Drawing.Color.Red
        Me.label_pH_area3.TextColorDisable = System.Drawing.Color.Gray
        Me.label_pH_area3.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_pH_area3.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_pH_area3.Wordwrap = False
        '
        'label_pH_area2
        '
        Me.label_pH_area2.BackGround = Me.innerForm_AreaSet
        Me.label_pH_area2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_pH_area2.BorderColor = System.Drawing.Color.Black
        Me.label_pH_area2.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_pH_area2.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.label_pH_area2.ForeColor = System.Drawing.Color.Red
        Me.label_pH_area2.LineSpacing = 0.0!
        Me.label_pH_area2.Location = New System.Drawing.Point(179, 110)
        Me.label_pH_area2.Name = "label_pH_area2"
        Me.label_pH_area2.OverlapOptimize = True
        Me.label_pH_area2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_pH_area2.Radius = 3
        Me.label_pH_area2.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_pH_area2.Size = New System.Drawing.Size(57, 21)
        Me.label_pH_area2.TabIndex = 54
        Me.label_pH_area2.Text = "6.0"
        Me.label_pH_area2.TextColor = System.Drawing.Color.Red
        Me.label_pH_area2.TextColorDisable = System.Drawing.Color.Gray
        Me.label_pH_area2.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_pH_area2.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_pH_area2.Wordwrap = False
        '
        'label_pH_area1
        '
        Me.label_pH_area1.BackGround = Me.innerForm_AreaSet
        Me.label_pH_area1.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_pH_area1.BorderColor = System.Drawing.Color.Black
        Me.label_pH_area1.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_pH_area1.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.label_pH_area1.ForeColor = System.Drawing.Color.Red
        Me.label_pH_area1.LineSpacing = 0.0!
        Me.label_pH_area1.Location = New System.Drawing.Point(179, 83)
        Me.label_pH_area1.Name = "label_pH_area1"
        Me.label_pH_area1.OverlapOptimize = True
        Me.label_pH_area1.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_pH_area1.Radius = 3
        Me.label_pH_area1.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_pH_area1.Size = New System.Drawing.Size(57, 21)
        Me.label_pH_area1.TabIndex = 53
        Me.label_pH_area1.Text = "6.0"
        Me.label_pH_area1.TextColor = System.Drawing.Color.Red
        Me.label_pH_area1.TextColorDisable = System.Drawing.Color.Gray
        Me.label_pH_area1.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_pH_area1.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_pH_area1.Wordwrap = False
        '
        'label_EC_area12
        '
        Me.label_EC_area12.BackGround = Me.innerForm_AreaSet
        Me.label_EC_area12.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_EC_area12.BorderColor = System.Drawing.Color.Black
        Me.label_EC_area12.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_EC_area12.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.label_EC_area12.ForeColor = System.Drawing.Color.Red
        Me.label_EC_area12.LineSpacing = 0.0!
        Me.label_EC_area12.Location = New System.Drawing.Point(115, 380)
        Me.label_EC_area12.Name = "label_EC_area12"
        Me.label_EC_area12.OverlapOptimize = True
        Me.label_EC_area12.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_EC_area12.Radius = 3
        Me.label_EC_area12.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_EC_area12.Size = New System.Drawing.Size(57, 21)
        Me.label_EC_area12.TabIndex = 52
        Me.label_EC_area12.Text = "1.0"
        Me.label_EC_area12.TextColor = System.Drawing.Color.Red
        Me.label_EC_area12.TextColorDisable = System.Drawing.Color.Gray
        Me.label_EC_area12.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_EC_area12.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_EC_area12.Wordwrap = False
        '
        'label_EC_area11
        '
        Me.label_EC_area11.BackGround = Me.innerForm_AreaSet
        Me.label_EC_area11.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_EC_area11.BorderColor = System.Drawing.Color.Black
        Me.label_EC_area11.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_EC_area11.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.label_EC_area11.ForeColor = System.Drawing.Color.Red
        Me.label_EC_area11.LineSpacing = 0.0!
        Me.label_EC_area11.Location = New System.Drawing.Point(115, 353)
        Me.label_EC_area11.Name = "label_EC_area11"
        Me.label_EC_area11.OverlapOptimize = True
        Me.label_EC_area11.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_EC_area11.Radius = 3
        Me.label_EC_area11.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_EC_area11.Size = New System.Drawing.Size(57, 21)
        Me.label_EC_area11.TabIndex = 51
        Me.label_EC_area11.Text = "1.0"
        Me.label_EC_area11.TextColor = System.Drawing.Color.Red
        Me.label_EC_area11.TextColorDisable = System.Drawing.Color.Gray
        Me.label_EC_area11.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_EC_area11.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_EC_area11.Wordwrap = False
        '
        'label_EC_area10
        '
        Me.label_EC_area10.BackGround = Me.innerForm_AreaSet
        Me.label_EC_area10.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_EC_area10.BorderColor = System.Drawing.Color.Black
        Me.label_EC_area10.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_EC_area10.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.label_EC_area10.ForeColor = System.Drawing.Color.Red
        Me.label_EC_area10.LineSpacing = 0.0!
        Me.label_EC_area10.Location = New System.Drawing.Point(115, 326)
        Me.label_EC_area10.Name = "label_EC_area10"
        Me.label_EC_area10.OverlapOptimize = True
        Me.label_EC_area10.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_EC_area10.Radius = 3
        Me.label_EC_area10.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_EC_area10.Size = New System.Drawing.Size(57, 21)
        Me.label_EC_area10.TabIndex = 50
        Me.label_EC_area10.Text = "1.0"
        Me.label_EC_area10.TextColor = System.Drawing.Color.Red
        Me.label_EC_area10.TextColorDisable = System.Drawing.Color.Gray
        Me.label_EC_area10.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_EC_area10.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_EC_area10.Wordwrap = False
        '
        'label_EC_area9
        '
        Me.label_EC_area9.BackGround = Me.innerForm_AreaSet
        Me.label_EC_area9.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_EC_area9.BorderColor = System.Drawing.Color.Black
        Me.label_EC_area9.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_EC_area9.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.label_EC_area9.ForeColor = System.Drawing.Color.Red
        Me.label_EC_area9.LineSpacing = 0.0!
        Me.label_EC_area9.Location = New System.Drawing.Point(115, 299)
        Me.label_EC_area9.Name = "label_EC_area9"
        Me.label_EC_area9.OverlapOptimize = True
        Me.label_EC_area9.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_EC_area9.Radius = 3
        Me.label_EC_area9.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_EC_area9.Size = New System.Drawing.Size(57, 21)
        Me.label_EC_area9.TabIndex = 49
        Me.label_EC_area9.Text = "1.0"
        Me.label_EC_area9.TextColor = System.Drawing.Color.Red
        Me.label_EC_area9.TextColorDisable = System.Drawing.Color.Gray
        Me.label_EC_area9.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_EC_area9.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_EC_area9.Wordwrap = False
        '
        'label_EC_area8
        '
        Me.label_EC_area8.BackGround = Me.innerForm_AreaSet
        Me.label_EC_area8.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_EC_area8.BorderColor = System.Drawing.Color.Black
        Me.label_EC_area8.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_EC_area8.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.label_EC_area8.ForeColor = System.Drawing.Color.Red
        Me.label_EC_area8.LineSpacing = 0.0!
        Me.label_EC_area8.Location = New System.Drawing.Point(115, 272)
        Me.label_EC_area8.Name = "label_EC_area8"
        Me.label_EC_area8.OverlapOptimize = True
        Me.label_EC_area8.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_EC_area8.Radius = 3
        Me.label_EC_area8.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_EC_area8.Size = New System.Drawing.Size(57, 21)
        Me.label_EC_area8.TabIndex = 48
        Me.label_EC_area8.Text = "1.0"
        Me.label_EC_area8.TextColor = System.Drawing.Color.Red
        Me.label_EC_area8.TextColorDisable = System.Drawing.Color.Gray
        Me.label_EC_area8.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_EC_area8.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_EC_area8.Wordwrap = False
        '
        'label_EC_area7
        '
        Me.label_EC_area7.BackGround = Me.innerForm_AreaSet
        Me.label_EC_area7.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_EC_area7.BorderColor = System.Drawing.Color.Black
        Me.label_EC_area7.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_EC_area7.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.label_EC_area7.ForeColor = System.Drawing.Color.Red
        Me.label_EC_area7.LineSpacing = 0.0!
        Me.label_EC_area7.Location = New System.Drawing.Point(115, 245)
        Me.label_EC_area7.Name = "label_EC_area7"
        Me.label_EC_area7.OverlapOptimize = True
        Me.label_EC_area7.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_EC_area7.Radius = 3
        Me.label_EC_area7.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_EC_area7.Size = New System.Drawing.Size(57, 21)
        Me.label_EC_area7.TabIndex = 47
        Me.label_EC_area7.Text = "1.0"
        Me.label_EC_area7.TextColor = System.Drawing.Color.Red
        Me.label_EC_area7.TextColorDisable = System.Drawing.Color.Gray
        Me.label_EC_area7.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_EC_area7.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_EC_area7.Wordwrap = False
        '
        'label_EC_area6
        '
        Me.label_EC_area6.BackGround = Me.innerForm_AreaSet
        Me.label_EC_area6.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_EC_area6.BorderColor = System.Drawing.Color.Black
        Me.label_EC_area6.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_EC_area6.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.label_EC_area6.ForeColor = System.Drawing.Color.Red
        Me.label_EC_area6.LineSpacing = 0.0!
        Me.label_EC_area6.Location = New System.Drawing.Point(115, 218)
        Me.label_EC_area6.Name = "label_EC_area6"
        Me.label_EC_area6.OverlapOptimize = True
        Me.label_EC_area6.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_EC_area6.Radius = 3
        Me.label_EC_area6.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_EC_area6.Size = New System.Drawing.Size(57, 21)
        Me.label_EC_area6.TabIndex = 46
        Me.label_EC_area6.Text = "1.0"
        Me.label_EC_area6.TextColor = System.Drawing.Color.Red
        Me.label_EC_area6.TextColorDisable = System.Drawing.Color.Gray
        Me.label_EC_area6.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_EC_area6.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_EC_area6.Wordwrap = False
        '
        'label_EC_area5
        '
        Me.label_EC_area5.BackGround = Me.innerForm_AreaSet
        Me.label_EC_area5.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_EC_area5.BorderColor = System.Drawing.Color.Black
        Me.label_EC_area5.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_EC_area5.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.label_EC_area5.ForeColor = System.Drawing.Color.Red
        Me.label_EC_area5.LineSpacing = 0.0!
        Me.label_EC_area5.Location = New System.Drawing.Point(115, 191)
        Me.label_EC_area5.Name = "label_EC_area5"
        Me.label_EC_area5.OverlapOptimize = True
        Me.label_EC_area5.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_EC_area5.Radius = 3
        Me.label_EC_area5.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_EC_area5.Size = New System.Drawing.Size(57, 21)
        Me.label_EC_area5.TabIndex = 45
        Me.label_EC_area5.Text = "1.0"
        Me.label_EC_area5.TextColor = System.Drawing.Color.Red
        Me.label_EC_area5.TextColorDisable = System.Drawing.Color.Gray
        Me.label_EC_area5.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_EC_area5.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_EC_area5.Wordwrap = False
        '
        'label_EC_area4
        '
        Me.label_EC_area4.BackGround = Me.innerForm_AreaSet
        Me.label_EC_area4.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_EC_area4.BorderColor = System.Drawing.Color.Black
        Me.label_EC_area4.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_EC_area4.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.label_EC_area4.ForeColor = System.Drawing.Color.Red
        Me.label_EC_area4.LineSpacing = 0.0!
        Me.label_EC_area4.Location = New System.Drawing.Point(115, 164)
        Me.label_EC_area4.Name = "label_EC_area4"
        Me.label_EC_area4.OverlapOptimize = True
        Me.label_EC_area4.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_EC_area4.Radius = 3
        Me.label_EC_area4.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_EC_area4.Size = New System.Drawing.Size(57, 21)
        Me.label_EC_area4.TabIndex = 44
        Me.label_EC_area4.Text = "1.0"
        Me.label_EC_area4.TextColor = System.Drawing.Color.Red
        Me.label_EC_area4.TextColorDisable = System.Drawing.Color.Gray
        Me.label_EC_area4.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_EC_area4.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_EC_area4.Wordwrap = False
        '
        'label_EC_area3
        '
        Me.label_EC_area3.BackGround = Me.innerForm_AreaSet
        Me.label_EC_area3.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_EC_area3.BorderColor = System.Drawing.Color.Black
        Me.label_EC_area3.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_EC_area3.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.label_EC_area3.ForeColor = System.Drawing.Color.Red
        Me.label_EC_area3.LineSpacing = 0.0!
        Me.label_EC_area3.Location = New System.Drawing.Point(115, 137)
        Me.label_EC_area3.Name = "label_EC_area3"
        Me.label_EC_area3.OverlapOptimize = True
        Me.label_EC_area3.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_EC_area3.Radius = 3
        Me.label_EC_area3.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_EC_area3.Size = New System.Drawing.Size(57, 21)
        Me.label_EC_area3.TabIndex = 43
        Me.label_EC_area3.Text = "1.0"
        Me.label_EC_area3.TextColor = System.Drawing.Color.Red
        Me.label_EC_area3.TextColorDisable = System.Drawing.Color.Gray
        Me.label_EC_area3.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_EC_area3.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_EC_area3.Wordwrap = False
        '
        'label_EC_area2
        '
        Me.label_EC_area2.BackGround = Me.innerForm_AreaSet
        Me.label_EC_area2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_EC_area2.BorderColor = System.Drawing.Color.Black
        Me.label_EC_area2.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_EC_area2.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.label_EC_area2.ForeColor = System.Drawing.Color.Red
        Me.label_EC_area2.LineSpacing = 0.0!
        Me.label_EC_area2.Location = New System.Drawing.Point(115, 110)
        Me.label_EC_area2.Name = "label_EC_area2"
        Me.label_EC_area2.OverlapOptimize = True
        Me.label_EC_area2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_EC_area2.Radius = 3
        Me.label_EC_area2.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_EC_area2.Size = New System.Drawing.Size(57, 21)
        Me.label_EC_area2.TabIndex = 42
        Me.label_EC_area2.Text = "1.0"
        Me.label_EC_area2.TextColor = System.Drawing.Color.Red
        Me.label_EC_area2.TextColorDisable = System.Drawing.Color.Gray
        Me.label_EC_area2.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_EC_area2.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_EC_area2.Wordwrap = False
        '
        'label_EC_area1
        '
        Me.label_EC_area1.BackGround = Me.innerForm_AreaSet
        Me.label_EC_area1.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_EC_area1.BorderColor = System.Drawing.Color.Black
        Me.label_EC_area1.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_EC_area1.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.label_EC_area1.ForeColor = System.Drawing.Color.Red
        Me.label_EC_area1.LineSpacing = 0.0!
        Me.label_EC_area1.Location = New System.Drawing.Point(115, 83)
        Me.label_EC_area1.Name = "label_EC_area1"
        Me.label_EC_area1.OverlapOptimize = True
        Me.label_EC_area1.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_EC_area1.Radius = 3
        Me.label_EC_area1.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_EC_area1.Size = New System.Drawing.Size(57, 21)
        Me.label_EC_area1.TabIndex = 41
        Me.label_EC_area1.Text = "1.0"
        Me.label_EC_area1.TextColor = System.Drawing.Color.Red
        Me.label_EC_area1.TextColorDisable = System.Drawing.Color.Gray
        Me.label_EC_area1.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_EC_area1.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_EC_area1.Wordwrap = False
        '
        'btn_save_AreaSet
        '
        Me.btn_save_AreaSet.BackGround = Nothing
        Me.btn_save_AreaSet.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_save_AreaSet.ButtonColor = System.Drawing.Color.Gray
        Me.btn_save_AreaSet.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_save_AreaSet.ButtonImageAutoSize = True
        Me.btn_save_AreaSet.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_save_AreaSet.ButtonText = ""
        Me.btn_save_AreaSet.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_save_AreaSet.GroupID = 0
        Me.btn_save_AreaSet.ImageDisable = Nothing
        Me.btn_save_AreaSet.ImageDown = CType(resources.GetObject("btn_save_AreaSet.ImageDown"), System.Drawing.Image)
        Me.btn_save_AreaSet.ImageUp = CType(resources.GetObject("btn_save_AreaSet.ImageUp"), System.Drawing.Image)
        Me.btn_save_AreaSet.Location = New System.Drawing.Point(621, 408)
        Me.btn_save_AreaSet.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_save_AreaSet.Name = "btn_save_AreaSet"
        Me.btn_save_AreaSet.NestedClickEventPrevent = False
        Me.btn_save_AreaSet.OutlinePixel = 1
        Me.btn_save_AreaSet.OverlapOptimize = True
        Me.btn_save_AreaSet.RepeatInterval = 200
        Me.btn_save_AreaSet.RepeatIntervalAccelerate = Nothing
        Me.btn_save_AreaSet.RoundSize = 10
        Me.btn_save_AreaSet.SafeInterval = 200
        Me.btn_save_AreaSet.Size = New System.Drawing.Size(75, 65)
        Me.btn_save_AreaSet.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_save_AreaSet.TabIndex = 3
        Me.btn_save_AreaSet.Text = Nothing
        Me.btn_save_AreaSet.TextColor = System.Drawing.Color.Black
        Me.btn_save_AreaSet.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_save_AreaSet.TextDownColor = System.Drawing.Color.White
        Me.btn_save_AreaSet.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_save_AreaSet.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_back1
        '
        Me.btn_back1.BackGround = Nothing
        Me.btn_back1.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_back1.ButtonColor = System.Drawing.Color.Gray
        Me.btn_back1.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_back1.ButtonImageAutoSize = True
        Me.btn_back1.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_back1.ButtonText = ""
        Me.btn_back1.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_back1.GroupID = 0
        Me.btn_back1.ImageDisable = Nothing
        Me.btn_back1.ImageDown = CType(resources.GetObject("btn_back1.ImageDown"), System.Drawing.Image)
        Me.btn_back1.ImageUp = CType(resources.GetObject("btn_back1.ImageUp"), System.Drawing.Image)
        Me.btn_back1.Location = New System.Drawing.Point(700, 408)
        Me.btn_back1.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_back1.Name = "btn_back1"
        Me.btn_back1.NestedClickEventPrevent = False
        Me.btn_back1.OutlinePixel = 1
        Me.btn_back1.OverlapOptimize = True
        Me.btn_back1.RepeatInterval = 200
        Me.btn_back1.RepeatIntervalAccelerate = Nothing
        Me.btn_back1.RoundSize = 10
        Me.btn_back1.SafeInterval = 200
        Me.btn_back1.Size = New System.Drawing.Size(93, 65)
        Me.btn_back1.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_back1.TabIndex = 2
        Me.btn_back1.Text = Nothing
        Me.btn_back1.TextColor = System.Drawing.Color.Black
        Me.btn_back1.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_back1.TextDownColor = System.Drawing.Color.White
        Me.btn_back1.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_back1.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'ud_phValue_Setting
        '
        Me.ud_phValue_Setting.BackGround = Me.innerForm_AreaSet
        Me.ud_phValue_Setting.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_phValue_Setting.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_phValue_Setting.BorderStyle = SmartX.SmartUpDown.BORDERSTYLES.FixedSingle
        '
        '
        '
        Me.ud_phValue_Setting.ButtonDown.BackGround = Nothing
        Me.ud_phValue_Setting.ButtonDown.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_phValue_Setting.ButtonDown.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_phValue_Setting.ButtonDown.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_phValue_Setting.ButtonDown.ButtonImageAutoSize = False
        Me.ud_phValue_Setting.ButtonDown.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_phValue_Setting.ButtonDown.ButtonText = ""
        Me.ud_phValue_Setting.ButtonDown.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_phValue_Setting.ButtonDown.GroupID = 0
        Me.ud_phValue_Setting.ButtonDown.ImageDisable = Nothing
        Me.ud_phValue_Setting.ButtonDown.ImageDown = CType(resources.GetObject("resource.ImageDown18"), System.Drawing.Image)
        Me.ud_phValue_Setting.ButtonDown.ImageUp = CType(resources.GetObject("resource.ImageUp18"), System.Drawing.Image)
        Me.ud_phValue_Setting.ButtonDown.Location = New System.Drawing.Point(78, 3)
        Me.ud_phValue_Setting.ButtonDown.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_phValue_Setting.ButtonDown.Name = "SmartUpDown_m_butDown"
        Me.ud_phValue_Setting.ButtonDown.NestedClickEventPrevent = False
        Me.ud_phValue_Setting.ButtonDown.OutlinePixel = 1
        Me.ud_phValue_Setting.ButtonDown.OverlapOptimize = True
        Me.ud_phValue_Setting.ButtonDown.RepeatInterval = 100
        Me.ud_phValue_Setting.ButtonDown.RepeatIntervalAccelerate = Nothing
        Me.ud_phValue_Setting.ButtonDown.RoundSize = 10
        Me.ud_phValue_Setting.ButtonDown.SafeInterval = 100
        Me.ud_phValue_Setting.ButtonDown.Size = New System.Drawing.Size(30, 27)
        Me.ud_phValue_Setting.ButtonDown.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_phValue_Setting.ButtonDown.TabIndex = 0
        Me.ud_phValue_Setting.ButtonDown.Text = Nothing
        Me.ud_phValue_Setting.ButtonDown.TextColor = System.Drawing.Color.White
        Me.ud_phValue_Setting.ButtonDown.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_phValue_Setting.ButtonDown.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_phValue_Setting.ButtonDown.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_phValue_Setting.ButtonDown.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        '
        '
        Me.ud_phValue_Setting.ButtonUp.BackGround = Nothing
        Me.ud_phValue_Setting.ButtonUp.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_phValue_Setting.ButtonUp.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_phValue_Setting.ButtonUp.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_phValue_Setting.ButtonUp.ButtonImageAutoSize = False
        Me.ud_phValue_Setting.ButtonUp.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_phValue_Setting.ButtonUp.ButtonText = ""
        Me.ud_phValue_Setting.ButtonUp.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_phValue_Setting.ButtonUp.GroupID = 0
        Me.ud_phValue_Setting.ButtonUp.ImageDisable = Nothing
        Me.ud_phValue_Setting.ButtonUp.ImageDown = CType(resources.GetObject("resource.ImageDown19"), System.Drawing.Image)
        Me.ud_phValue_Setting.ButtonUp.ImageUp = CType(resources.GetObject("resource.ImageUp19"), System.Drawing.Image)
        Me.ud_phValue_Setting.ButtonUp.Location = New System.Drawing.Point(47, 3)
        Me.ud_phValue_Setting.ButtonUp.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_phValue_Setting.ButtonUp.Name = "SmartUpDown_m_butUp"
        Me.ud_phValue_Setting.ButtonUp.NestedClickEventPrevent = False
        Me.ud_phValue_Setting.ButtonUp.OutlinePixel = 1
        Me.ud_phValue_Setting.ButtonUp.OverlapOptimize = True
        Me.ud_phValue_Setting.ButtonUp.RepeatInterval = 100
        Me.ud_phValue_Setting.ButtonUp.RepeatIntervalAccelerate = Nothing
        Me.ud_phValue_Setting.ButtonUp.RoundSize = 10
        Me.ud_phValue_Setting.ButtonUp.SafeInterval = 100
        Me.ud_phValue_Setting.ButtonUp.Size = New System.Drawing.Size(30, 27)
        Me.ud_phValue_Setting.ButtonUp.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_phValue_Setting.ButtonUp.TabIndex = 1
        Me.ud_phValue_Setting.ButtonUp.Text = Nothing
        Me.ud_phValue_Setting.ButtonUp.TextColor = System.Drawing.Color.White
        Me.ud_phValue_Setting.ButtonUp.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_phValue_Setting.ButtonUp.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_phValue_Setting.ButtonUp.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_phValue_Setting.ButtonUp.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        Me.ud_phValue_Setting.DataSource = Nothing
        Me.ud_phValue_Setting.Font = New System.Drawing.Font("Tahoma", 16.0!, System.Drawing.FontStyle.Bold)
        Me.ud_phValue_Setting.FormatString = "0.0"
        Me.ud_phValue_Setting.Increment = New Decimal(New Integer() {1, 0, 0, 65536})
        Me.ud_phValue_Setting.LayoutStyle = SmartX.SmartUpDown.LAYOUTSTYPES.CUSTOM
        Me.ud_phValue_Setting.Location = New System.Drawing.Point(401, 142)
        Me.ud_phValue_Setting.Maximum = New Decimal(New Integer() {90, 0, 0, 65536})
        Me.ud_phValue_Setting.Minimum = New Decimal(New Integer() {4, 0, 0, 0})
        Me.ud_phValue_Setting.Name = "ud_phValue_Setting"
        Me.ud_phValue_Setting.OverlapOptimize = True
        Me.ud_phValue_Setting.RepeatInterval = 100
        Me.ud_phValue_Setting.RepeatIntervalAccelerate = Nothing
        Me.ud_phValue_Setting.SafeInterval = 100
        Me.ud_phValue_Setting.SelectItemIndex = 0
        Me.ud_phValue_Setting.Size = New System.Drawing.Size(110, 32)
        Me.ud_phValue_Setting.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_phValue_Setting.TabIndex = 172
        Me.ud_phValue_Setting.TextColor = System.Drawing.Color.Red
        Me.ud_phValue_Setting.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_phValue_Setting.TextHAlign = SmartX.SmartUpDown.TextHorAlign.Right
        Me.ud_phValue_Setting.TextHeight = 30
        Me.ud_phValue_Setting.TextLabelBoundaryLine = True
        Me.ud_phValue_Setting.TextLocation = New System.Drawing.Point(0, 0)
        Me.ud_phValue_Setting.TextVAlign = SmartX.SmartUpDown.TextVerAlign.Middle
        Me.ud_phValue_Setting.TextWidth = 44
        Me.ud_phValue_Setting.Units = ""
        Me.ud_phValue_Setting.UpDownButtonSize = 30
        Me.ud_phValue_Setting.Value = New Decimal(New Integer() {4, 0, 0, 0})
        Me.ud_phValue_Setting.ValueItems = Nothing
        '
        'ud_SupplyTime
        '
        Me.ud_SupplyTime.BackGround = Me.innerForm_AreaSet
        Me.ud_SupplyTime.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_SupplyTime.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_SupplyTime.BorderStyle = SmartX.SmartUpDown.BORDERSTYLES.FixedSingle
        '
        '
        '
        Me.ud_SupplyTime.ButtonDown.BackGround = Nothing
        Me.ud_SupplyTime.ButtonDown.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_SupplyTime.ButtonDown.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_SupplyTime.ButtonDown.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_SupplyTime.ButtonDown.ButtonImageAutoSize = False
        Me.ud_SupplyTime.ButtonDown.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_SupplyTime.ButtonDown.ButtonText = ""
        Me.ud_SupplyTime.ButtonDown.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_SupplyTime.ButtonDown.GroupID = 0
        Me.ud_SupplyTime.ButtonDown.ImageDisable = Nothing
        Me.ud_SupplyTime.ButtonDown.ImageDown = CType(resources.GetObject("resource.ImageDown20"), System.Drawing.Image)
        Me.ud_SupplyTime.ButtonDown.ImageUp = CType(resources.GetObject("resource.ImageUp20"), System.Drawing.Image)
        Me.ud_SupplyTime.ButtonDown.Location = New System.Drawing.Point(84, 0)
        Me.ud_SupplyTime.ButtonDown.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_SupplyTime.ButtonDown.Name = "SmartUpDown_m_butDown"
        Me.ud_SupplyTime.ButtonDown.NestedClickEventPrevent = False
        Me.ud_SupplyTime.ButtonDown.OutlinePixel = 1
        Me.ud_SupplyTime.ButtonDown.OverlapOptimize = True
        Me.ud_SupplyTime.ButtonDown.RepeatInterval = 100
        Me.ud_SupplyTime.ButtonDown.RepeatIntervalAccelerate = Nothing
        Me.ud_SupplyTime.ButtonDown.RoundSize = 10
        Me.ud_SupplyTime.ButtonDown.SafeInterval = 100
        Me.ud_SupplyTime.ButtonDown.Size = New System.Drawing.Size(30, 27)
        Me.ud_SupplyTime.ButtonDown.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_SupplyTime.ButtonDown.TabIndex = 0
        Me.ud_SupplyTime.ButtonDown.Text = Nothing
        Me.ud_SupplyTime.ButtonDown.TextColor = System.Drawing.Color.White
        Me.ud_SupplyTime.ButtonDown.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_SupplyTime.ButtonDown.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_SupplyTime.ButtonDown.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_SupplyTime.ButtonDown.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        '
        '
        Me.ud_SupplyTime.ButtonUp.BackGround = Nothing
        Me.ud_SupplyTime.ButtonUp.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_SupplyTime.ButtonUp.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_SupplyTime.ButtonUp.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_SupplyTime.ButtonUp.ButtonImageAutoSize = False
        Me.ud_SupplyTime.ButtonUp.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_SupplyTime.ButtonUp.ButtonText = ""
        Me.ud_SupplyTime.ButtonUp.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_SupplyTime.ButtonUp.GroupID = 0
        Me.ud_SupplyTime.ButtonUp.ImageDisable = Nothing
        Me.ud_SupplyTime.ButtonUp.ImageDown = CType(resources.GetObject("resource.ImageDown21"), System.Drawing.Image)
        Me.ud_SupplyTime.ButtonUp.ImageUp = CType(resources.GetObject("resource.ImageUp21"), System.Drawing.Image)
        Me.ud_SupplyTime.ButtonUp.Location = New System.Drawing.Point(53, 0)
        Me.ud_SupplyTime.ButtonUp.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_SupplyTime.ButtonUp.Name = "SmartUpDown_m_butUp"
        Me.ud_SupplyTime.ButtonUp.NestedClickEventPrevent = False
        Me.ud_SupplyTime.ButtonUp.OutlinePixel = 1
        Me.ud_SupplyTime.ButtonUp.OverlapOptimize = True
        Me.ud_SupplyTime.ButtonUp.RepeatInterval = 100
        Me.ud_SupplyTime.ButtonUp.RepeatIntervalAccelerate = Nothing
        Me.ud_SupplyTime.ButtonUp.RoundSize = 10
        Me.ud_SupplyTime.ButtonUp.SafeInterval = 100
        Me.ud_SupplyTime.ButtonUp.Size = New System.Drawing.Size(30, 27)
        Me.ud_SupplyTime.ButtonUp.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_SupplyTime.ButtonUp.TabIndex = 1
        Me.ud_SupplyTime.ButtonUp.Text = Nothing
        Me.ud_SupplyTime.ButtonUp.TextColor = System.Drawing.Color.White
        Me.ud_SupplyTime.ButtonUp.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_SupplyTime.ButtonUp.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_SupplyTime.ButtonUp.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_SupplyTime.ButtonUp.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        Me.ud_SupplyTime.DataSource = Nothing
        Me.ud_SupplyTime.Font = New System.Drawing.Font("Tahoma", 16.0!, System.Drawing.FontStyle.Bold)
        Me.ud_SupplyTime.FormatString = ""
        Me.ud_SupplyTime.Increment = New Decimal(New Integer() {1, 0, 0, 0})
        Me.ud_SupplyTime.LayoutStyle = SmartX.SmartUpDown.LAYOUTSTYPES.CUSTOM
        Me.ud_SupplyTime.Location = New System.Drawing.Point(404, 233)
        Me.ud_SupplyTime.Maximum = New Decimal(New Integer() {300, 0, 0, 0})
        Me.ud_SupplyTime.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.ud_SupplyTime.Name = "ud_SupplyTime"
        Me.ud_SupplyTime.OverlapOptimize = True
        Me.ud_SupplyTime.RepeatInterval = 100
        Me.ud_SupplyTime.RepeatIntervalAccelerate = Nothing
        Me.ud_SupplyTime.SafeInterval = 100
        Me.ud_SupplyTime.SelectItemIndex = 0
        Me.ud_SupplyTime.Size = New System.Drawing.Size(114, 27)
        Me.ud_SupplyTime.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_SupplyTime.TabIndex = 45
        Me.ud_SupplyTime.TextColor = System.Drawing.Color.Red
        Me.ud_SupplyTime.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_SupplyTime.TextHAlign = SmartX.SmartUpDown.TextHorAlign.Right
        Me.ud_SupplyTime.TextHeight = 26
        Me.ud_SupplyTime.TextLabelBoundaryLine = True
        Me.ud_SupplyTime.TextLocation = New System.Drawing.Point(0, 0)
        Me.ud_SupplyTime.TextVAlign = SmartX.SmartUpDown.TextVerAlign.Middle
        Me.ud_SupplyTime.TextWidth = 51
        Me.ud_SupplyTime.Units = ""
        Me.ud_SupplyTime.UpDownButtonSize = 30
        Me.ud_SupplyTime.Value = New Decimal(New Integer() {3, 0, 0, 0})
        Me.ud_SupplyTime.ValueItems = Nothing
        '
        'ud_SupplySetting_AllAreaSupply
        '
        Me.ud_SupplySetting_AllAreaSupply.BackGround = Me.innerForm_AreaSet
        Me.ud_SupplySetting_AllAreaSupply.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_SupplySetting_AllAreaSupply.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_SupplySetting_AllAreaSupply.BorderStyle = SmartX.SmartUpDown.BORDERSTYLES.FixedSingle
        '
        '
        '
        Me.ud_SupplySetting_AllAreaSupply.ButtonDown.BackGround = Nothing
        Me.ud_SupplySetting_AllAreaSupply.ButtonDown.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_SupplySetting_AllAreaSupply.ButtonDown.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_SupplySetting_AllAreaSupply.ButtonDown.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_SupplySetting_AllAreaSupply.ButtonDown.ButtonImageAutoSize = False
        Me.ud_SupplySetting_AllAreaSupply.ButtonDown.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_SupplySetting_AllAreaSupply.ButtonDown.ButtonText = ""
        Me.ud_SupplySetting_AllAreaSupply.ButtonDown.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_SupplySetting_AllAreaSupply.ButtonDown.GroupID = 0
        Me.ud_SupplySetting_AllAreaSupply.ButtonDown.ImageDisable = Nothing
        Me.ud_SupplySetting_AllAreaSupply.ButtonDown.ImageDown = CType(resources.GetObject("resource.ImageDown22"), System.Drawing.Image)
        Me.ud_SupplySetting_AllAreaSupply.ButtonDown.ImageUp = CType(resources.GetObject("resource.ImageUp22"), System.Drawing.Image)
        Me.ud_SupplySetting_AllAreaSupply.ButtonDown.Location = New System.Drawing.Point(84, 0)
        Me.ud_SupplySetting_AllAreaSupply.ButtonDown.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_SupplySetting_AllAreaSupply.ButtonDown.Name = "SmartUpDown_m_butDown"
        Me.ud_SupplySetting_AllAreaSupply.ButtonDown.NestedClickEventPrevent = False
        Me.ud_SupplySetting_AllAreaSupply.ButtonDown.OutlinePixel = 1
        Me.ud_SupplySetting_AllAreaSupply.ButtonDown.OverlapOptimize = True
        Me.ud_SupplySetting_AllAreaSupply.ButtonDown.RepeatInterval = 100
        Me.ud_SupplySetting_AllAreaSupply.ButtonDown.RepeatIntervalAccelerate = Nothing
        Me.ud_SupplySetting_AllAreaSupply.ButtonDown.RoundSize = 10
        Me.ud_SupplySetting_AllAreaSupply.ButtonDown.SafeInterval = 100
        Me.ud_SupplySetting_AllAreaSupply.ButtonDown.Size = New System.Drawing.Size(30, 27)
        Me.ud_SupplySetting_AllAreaSupply.ButtonDown.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_SupplySetting_AllAreaSupply.ButtonDown.TabIndex = 0
        Me.ud_SupplySetting_AllAreaSupply.ButtonDown.Text = Nothing
        Me.ud_SupplySetting_AllAreaSupply.ButtonDown.TextColor = System.Drawing.Color.White
        Me.ud_SupplySetting_AllAreaSupply.ButtonDown.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_SupplySetting_AllAreaSupply.ButtonDown.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_SupplySetting_AllAreaSupply.ButtonDown.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_SupplySetting_AllAreaSupply.ButtonDown.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        '
        '
        Me.ud_SupplySetting_AllAreaSupply.ButtonUp.BackGround = Nothing
        Me.ud_SupplySetting_AllAreaSupply.ButtonUp.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_SupplySetting_AllAreaSupply.ButtonUp.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_SupplySetting_AllAreaSupply.ButtonUp.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_SupplySetting_AllAreaSupply.ButtonUp.ButtonImageAutoSize = False
        Me.ud_SupplySetting_AllAreaSupply.ButtonUp.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_SupplySetting_AllAreaSupply.ButtonUp.ButtonText = ""
        Me.ud_SupplySetting_AllAreaSupply.ButtonUp.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_SupplySetting_AllAreaSupply.ButtonUp.GroupID = 0
        Me.ud_SupplySetting_AllAreaSupply.ButtonUp.ImageDisable = Nothing
        Me.ud_SupplySetting_AllAreaSupply.ButtonUp.ImageDown = CType(resources.GetObject("resource.ImageDown23"), System.Drawing.Image)
        Me.ud_SupplySetting_AllAreaSupply.ButtonUp.ImageUp = CType(resources.GetObject("resource.ImageUp23"), System.Drawing.Image)
        Me.ud_SupplySetting_AllAreaSupply.ButtonUp.Location = New System.Drawing.Point(53, 0)
        Me.ud_SupplySetting_AllAreaSupply.ButtonUp.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_SupplySetting_AllAreaSupply.ButtonUp.Name = "SmartUpDown_m_butUp"
        Me.ud_SupplySetting_AllAreaSupply.ButtonUp.NestedClickEventPrevent = False
        Me.ud_SupplySetting_AllAreaSupply.ButtonUp.OutlinePixel = 1
        Me.ud_SupplySetting_AllAreaSupply.ButtonUp.OverlapOptimize = True
        Me.ud_SupplySetting_AllAreaSupply.ButtonUp.RepeatInterval = 100
        Me.ud_SupplySetting_AllAreaSupply.ButtonUp.RepeatIntervalAccelerate = Nothing
        Me.ud_SupplySetting_AllAreaSupply.ButtonUp.RoundSize = 10
        Me.ud_SupplySetting_AllAreaSupply.ButtonUp.SafeInterval = 100
        Me.ud_SupplySetting_AllAreaSupply.ButtonUp.Size = New System.Drawing.Size(30, 27)
        Me.ud_SupplySetting_AllAreaSupply.ButtonUp.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_SupplySetting_AllAreaSupply.ButtonUp.TabIndex = 1
        Me.ud_SupplySetting_AllAreaSupply.ButtonUp.Text = Nothing
        Me.ud_SupplySetting_AllAreaSupply.ButtonUp.TextColor = System.Drawing.Color.White
        Me.ud_SupplySetting_AllAreaSupply.ButtonUp.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_SupplySetting_AllAreaSupply.ButtonUp.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_SupplySetting_AllAreaSupply.ButtonUp.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_SupplySetting_AllAreaSupply.ButtonUp.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        Me.ud_SupplySetting_AllAreaSupply.DataSource = Nothing
        Me.ud_SupplySetting_AllAreaSupply.Font = New System.Drawing.Font("Tahoma", 16.0!, System.Drawing.FontStyle.Bold)
        Me.ud_SupplySetting_AllAreaSupply.FormatString = ""
        Me.ud_SupplySetting_AllAreaSupply.Increment = New Decimal(New Integer() {10, 0, 0, 0})
        Me.ud_SupplySetting_AllAreaSupply.LayoutStyle = SmartX.SmartUpDown.LAYOUTSTYPES.CUSTOM
        Me.ud_SupplySetting_AllAreaSupply.Location = New System.Drawing.Point(404, 233)
        Me.ud_SupplySetting_AllAreaSupply.Maximum = New Decimal(New Integer() {1990, 0, 0, 0})
        Me.ud_SupplySetting_AllAreaSupply.Minimum = New Decimal(New Integer() {10, 0, 0, 0})
        Me.ud_SupplySetting_AllAreaSupply.Name = "ud_SupplySetting_AllAreaSupply"
        Me.ud_SupplySetting_AllAreaSupply.OverlapOptimize = True
        Me.ud_SupplySetting_AllAreaSupply.RepeatInterval = 100
        Me.ud_SupplySetting_AllAreaSupply.RepeatIntervalAccelerate = Nothing
        Me.ud_SupplySetting_AllAreaSupply.SafeInterval = 100
        Me.ud_SupplySetting_AllAreaSupply.SelectItemIndex = 0
        Me.ud_SupplySetting_AllAreaSupply.Size = New System.Drawing.Size(114, 27)
        Me.ud_SupplySetting_AllAreaSupply.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_SupplySetting_AllAreaSupply.TabIndex = 283
        Me.ud_SupplySetting_AllAreaSupply.TextColor = System.Drawing.Color.Red
        Me.ud_SupplySetting_AllAreaSupply.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_SupplySetting_AllAreaSupply.TextHAlign = SmartX.SmartUpDown.TextHorAlign.Right
        Me.ud_SupplySetting_AllAreaSupply.TextHeight = 26
        Me.ud_SupplySetting_AllAreaSupply.TextLabelBoundaryLine = True
        Me.ud_SupplySetting_AllAreaSupply.TextLocation = New System.Drawing.Point(0, 0)
        Me.ud_SupplySetting_AllAreaSupply.TextVAlign = SmartX.SmartUpDown.TextVerAlign.Middle
        Me.ud_SupplySetting_AllAreaSupply.TextWidth = 51
        Me.ud_SupplySetting_AllAreaSupply.Units = ""
        Me.ud_SupplySetting_AllAreaSupply.UpDownButtonSize = 30
        Me.ud_SupplySetting_AllAreaSupply.Value = New Decimal(New Integer() {10, 0, 0, 0})
        Me.ud_SupplySetting_AllAreaSupply.ValueItems = Nothing
        '
        'btn_sameConfig1
        '
        Me.btn_sameConfig1.BackGround = Nothing
        Me.btn_sameConfig1.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_sameConfig1.ButtonColor = System.Drawing.Color.Gray
        Me.btn_sameConfig1.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_sameConfig1.ButtonImageAutoSize = True
        Me.btn_sameConfig1.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_sameConfig1.ButtonText = ""
        Me.btn_sameConfig1.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_sameConfig1.GroupID = 0
        Me.btn_sameConfig1.ImageDisable = Nothing
        Me.btn_sameConfig1.ImageDown = CType(resources.GetObject("btn_sameConfig1.ImageDown"), System.Drawing.Image)
        Me.btn_sameConfig1.ImageUp = CType(resources.GetObject("btn_sameConfig1.ImageUp"), System.Drawing.Image)
        Me.btn_sameConfig1.Location = New System.Drawing.Point(715, 74)
        Me.btn_sameConfig1.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_sameConfig1.Name = "btn_sameConfig1"
        Me.btn_sameConfig1.NestedClickEventPrevent = False
        Me.btn_sameConfig1.OutlinePixel = 1
        Me.btn_sameConfig1.OverlapOptimize = True
        Me.btn_sameConfig1.RepeatInterval = 200
        Me.btn_sameConfig1.RepeatIntervalAccelerate = Nothing
        Me.btn_sameConfig1.RoundSize = 10
        Me.btn_sameConfig1.SafeInterval = 200
        Me.btn_sameConfig1.Size = New System.Drawing.Size(74, 51)
        Me.btn_sameConfig1.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_sameConfig1.TabIndex = 299
        Me.btn_sameConfig1.Text = Nothing
        Me.btn_sameConfig1.TextColor = System.Drawing.Color.Black
        Me.btn_sameConfig1.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_sameConfig1.TextDownColor = System.Drawing.Color.White
        Me.btn_sameConfig1.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_sameConfig1.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'ud_WashAmount
        '
        Me.ud_WashAmount.BackGround = Me.innerForm_AreaSet
        Me.ud_WashAmount.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_WashAmount.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_WashAmount.BorderStyle = SmartX.SmartUpDown.BORDERSTYLES.FixedSingle
        '
        '
        '
        Me.ud_WashAmount.ButtonDown.BackGround = Nothing
        Me.ud_WashAmount.ButtonDown.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_WashAmount.ButtonDown.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_WashAmount.ButtonDown.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_WashAmount.ButtonDown.ButtonImageAutoSize = False
        Me.ud_WashAmount.ButtonDown.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_WashAmount.ButtonDown.ButtonText = ""
        Me.ud_WashAmount.ButtonDown.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_WashAmount.ButtonDown.GroupID = 0
        Me.ud_WashAmount.ButtonDown.ImageDisable = Nothing
        Me.ud_WashAmount.ButtonDown.ImageDown = CType(resources.GetObject("resource.ImageDown24"), System.Drawing.Image)
        Me.ud_WashAmount.ButtonDown.ImageUp = CType(resources.GetObject("resource.ImageUp24"), System.Drawing.Image)
        Me.ud_WashAmount.ButtonDown.Location = New System.Drawing.Point(91, 0)
        Me.ud_WashAmount.ButtonDown.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_WashAmount.ButtonDown.Name = "SmartUpDown_m_butDown"
        Me.ud_WashAmount.ButtonDown.NestedClickEventPrevent = False
        Me.ud_WashAmount.ButtonDown.OutlinePixel = 1
        Me.ud_WashAmount.ButtonDown.OverlapOptimize = True
        Me.ud_WashAmount.ButtonDown.RepeatInterval = 100
        Me.ud_WashAmount.ButtonDown.RepeatIntervalAccelerate = Nothing
        Me.ud_WashAmount.ButtonDown.RoundSize = 10
        Me.ud_WashAmount.ButtonDown.SafeInterval = 100
        Me.ud_WashAmount.ButtonDown.Size = New System.Drawing.Size(30, 27)
        Me.ud_WashAmount.ButtonDown.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_WashAmount.ButtonDown.TabIndex = 0
        Me.ud_WashAmount.ButtonDown.Text = Nothing
        Me.ud_WashAmount.ButtonDown.TextColor = System.Drawing.Color.White
        Me.ud_WashAmount.ButtonDown.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_WashAmount.ButtonDown.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_WashAmount.ButtonDown.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_WashAmount.ButtonDown.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        '
        '
        Me.ud_WashAmount.ButtonUp.BackGround = Nothing
        Me.ud_WashAmount.ButtonUp.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_WashAmount.ButtonUp.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_WashAmount.ButtonUp.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_WashAmount.ButtonUp.ButtonImageAutoSize = False
        Me.ud_WashAmount.ButtonUp.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_WashAmount.ButtonUp.ButtonText = ""
        Me.ud_WashAmount.ButtonUp.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_WashAmount.ButtonUp.GroupID = 0
        Me.ud_WashAmount.ButtonUp.ImageDisable = Nothing
        Me.ud_WashAmount.ButtonUp.ImageDown = CType(resources.GetObject("resource.ImageDown25"), System.Drawing.Image)
        Me.ud_WashAmount.ButtonUp.ImageUp = CType(resources.GetObject("resource.ImageUp25"), System.Drawing.Image)
        Me.ud_WashAmount.ButtonUp.Location = New System.Drawing.Point(60, 0)
        Me.ud_WashAmount.ButtonUp.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_WashAmount.ButtonUp.Name = "SmartUpDown_m_butUp"
        Me.ud_WashAmount.ButtonUp.NestedClickEventPrevent = False
        Me.ud_WashAmount.ButtonUp.OutlinePixel = 1
        Me.ud_WashAmount.ButtonUp.OverlapOptimize = True
        Me.ud_WashAmount.ButtonUp.RepeatInterval = 100
        Me.ud_WashAmount.ButtonUp.RepeatIntervalAccelerate = Nothing
        Me.ud_WashAmount.ButtonUp.RoundSize = 10
        Me.ud_WashAmount.ButtonUp.SafeInterval = 100
        Me.ud_WashAmount.ButtonUp.Size = New System.Drawing.Size(30, 27)
        Me.ud_WashAmount.ButtonUp.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_WashAmount.ButtonUp.TabIndex = 1
        Me.ud_WashAmount.ButtonUp.Text = Nothing
        Me.ud_WashAmount.ButtonUp.TextColor = System.Drawing.Color.White
        Me.ud_WashAmount.ButtonUp.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_WashAmount.ButtonUp.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_WashAmount.ButtonUp.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_WashAmount.ButtonUp.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        Me.ud_WashAmount.DataSource = Nothing
        Me.ud_WashAmount.Font = New System.Drawing.Font("Tahoma", 16.0!, System.Drawing.FontStyle.Bold)
        Me.ud_WashAmount.FormatString = ""
        Me.ud_WashAmount.Increment = New Decimal(New Integer() {10, 0, 0, 0})
        Me.ud_WashAmount.LayoutStyle = SmartX.SmartUpDown.LAYOUTSTYPES.CUSTOM
        Me.ud_WashAmount.Location = New System.Drawing.Point(660, 302)
        Me.ud_WashAmount.Maximum = New Decimal(New Integer() {200, 0, 0, 0})
        Me.ud_WashAmount.Minimum = New Decimal(New Integer() {0, 0, 0, 0})
        Me.ud_WashAmount.Name = "ud_WashAmount"
        Me.ud_WashAmount.OverlapOptimize = True
        Me.ud_WashAmount.RepeatInterval = 100
        Me.ud_WashAmount.RepeatIntervalAccelerate = Nothing
        Me.ud_WashAmount.SafeInterval = 100
        Me.ud_WashAmount.SelectItemIndex = 0
        Me.ud_WashAmount.Size = New System.Drawing.Size(120, 26)
        Me.ud_WashAmount.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_WashAmount.TabIndex = 300
        Me.ud_WashAmount.TextColor = System.Drawing.Color.Red
        Me.ud_WashAmount.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_WashAmount.TextHAlign = SmartX.SmartUpDown.TextHorAlign.Right
        Me.ud_WashAmount.TextHeight = 25
        Me.ud_WashAmount.TextLabelBoundaryLine = True
        Me.ud_WashAmount.TextLocation = New System.Drawing.Point(0, 0)
        Me.ud_WashAmount.TextVAlign = SmartX.SmartUpDown.TextVerAlign.Middle
        Me.ud_WashAmount.TextWidth = 38
        Me.ud_WashAmount.Units = ""
        Me.ud_WashAmount.UpDownButtonSize = 30
        Me.ud_WashAmount.Value = New Decimal(New Integer() {50, 0, 0, 0})
        Me.ud_WashAmount.ValueItems = Nothing
        '
        'innerForm_DriveMenu
        '
        Me.innerForm_DriveMenu.BackGroundFillStyle = SmartXUIBase.SmartUIControlFormBase.BackGroundFillStyles.SolidColor_BackGroundColor
        Me.innerForm_DriveMenu.BackImage = CType(resources.GetObject("innerForm_DriveMenu.BackImage"), System.Drawing.Image)
        Me.innerForm_DriveMenu.CenterLocation = False
        Me.innerForm_DriveMenu.Controls.Add(Me.btn_back0)
        Me.innerForm_DriveMenu.Controls.Add(Me.cb_todayWatherStopSetting)
        Me.innerForm_DriveMenu.Controls.Add(Me.btn_SensorInfo)
        Me.innerForm_DriveMenu.Controls.Add(Me.btn_DrivingMonitor)
        Me.innerForm_DriveMenu.Controls.Add(Me.btn_Setting)
        Me.innerForm_DriveMenu.Controls.Add(Me.btn_ViewData)
        Me.innerForm_DriveMenu.Controls.Add(Me.btn_EtcLineSetting)
        Me.innerForm_DriveMenu.Controls.Add(Me.btn_ControlMode)
        Me.innerForm_DriveMenu.Controls.Add(Me.btn_AreaSet)
        Me.innerForm_DriveMenu.GradationColorBottom = System.Drawing.Color.Gray
        Me.innerForm_DriveMenu.GradationColorTop = System.Drawing.Color.White
        Me.innerForm_DriveMenu.LCDDirection = SmartXUIBase.SmartUIControlFormBase.LCDDIRECTIONS.HORIZONTAL
        Me.innerForm_DriveMenu.LCDSize = SmartXUIBase.SmartUIControlFormBase.LCDRESOLUTION.LCD800X480
        Me.innerForm_DriveMenu.Location = New System.Drawing.Point(0, 0)
        Me.innerForm_DriveMenu.Mode = SmartXUIBase.SmartUIControlFormBase.RUNMODE.DEVELOPER
        Me.innerForm_DriveMenu.Name = "innerForm_DriveMenu"
        Me.innerForm_DriveMenu.PasswordDialog.AdminPassword = "123"
        Me.innerForm_DriveMenu.PasswordDialog.Title = "관리자 비밀번호를 입력하세요"
        Me.innerForm_DriveMenu.Size = New System.Drawing.Size(800, 480)
        Me.innerForm_DriveMenu.SpecialFunctionClickMode = SmartXUIBase.SmartUIControlFormBase.SpecialFunctionClickModeType.SpecialFunctionClickEvent
        Me.innerForm_DriveMenu.SpecialFunctionClickPointSize = 100
        '
        'btn_back0
        '
        Me.btn_back0.BackGround = Me.innerForm_DriveMenu
        Me.btn_back0.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_back0.BorderColor = System.Drawing.Color.Black
        Me.btn_back0.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.btn_back0.LineSpacing = 0.0!
        Me.btn_back0.Location = New System.Drawing.Point(702, 407)
        Me.btn_back0.Name = "btn_back0"
        Me.btn_back0.OverlapOptimize = True
        Me.btn_back0.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.btn_back0.Radius = 3
        Me.btn_back0.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_back0.Size = New System.Drawing.Size(87, 67)
        Me.btn_back0.TabIndex = 14
        Me.btn_back0.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_back0.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_back0.TextHAlign = SmartX.SmartLabel.TextHorAlign.Left
        Me.btn_back0.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.btn_back0.Wordwrap = False
        '
        'cb_todayWatherStopSetting
        '
        Me.cb_todayWatherStopSetting.BackGround = Me.innerForm_DriveMenu
        Me.cb_todayWatherStopSetting.BackGroundColor = System.Drawing.Color.White
        Me.cb_todayWatherStopSetting.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_todayWatherStopSetting.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_todayWatherStopSetting.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_todayWatherStopSetting.CheckBoxSymbolSize = 20
        Me.cb_todayWatherStopSetting.Checked = False
        Me.cb_todayWatherStopSetting.CheckLineWidth = 3
        Me.cb_todayWatherStopSetting.ForeColor = System.Drawing.Color.Red
        Me.cb_todayWatherStopSetting.ImageCheckBox = Nothing
        Me.cb_todayWatherStopSetting.ImageUnCheckBox = Nothing
        Me.cb_todayWatherStopSetting.Location = New System.Drawing.Point(77, 316)
        Me.cb_todayWatherStopSetting.Name = "cb_todayWatherStopSetting"
        Me.cb_todayWatherStopSetting.OverlapOptimize = True
        Me.cb_todayWatherStopSetting.Size = New System.Drawing.Size(135, 40)
        Me.cb_todayWatherStopSetting.TabIndex = 13
        Me.cb_todayWatherStopSetting.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_todayWatherStopSetting.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_todayWatherStopSetting.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'btn_SensorInfo
        '
        Me.btn_SensorInfo.BackGround = Me.innerForm_DriveMenu
        Me.btn_SensorInfo.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_SensorInfo.BorderColor = System.Drawing.Color.Black
        Me.btn_SensorInfo.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.btn_SensorInfo.LineSpacing = 0.0!
        Me.btn_SensorInfo.Location = New System.Drawing.Point(703, 338)
        Me.btn_SensorInfo.Name = "btn_SensorInfo"
        Me.btn_SensorInfo.OverlapOptimize = True
        Me.btn_SensorInfo.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.btn_SensorInfo.Radius = 3
        Me.btn_SensorInfo.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_SensorInfo.Size = New System.Drawing.Size(87, 67)
        Me.btn_SensorInfo.TabIndex = 12
        Me.btn_SensorInfo.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_SensorInfo.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_SensorInfo.TextHAlign = SmartX.SmartLabel.TextHorAlign.Left
        Me.btn_SensorInfo.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.btn_SensorInfo.Wordwrap = False
        '
        'btn_DrivingMonitor
        '
        Me.btn_DrivingMonitor.BackGround = Me.innerForm_DriveMenu
        Me.btn_DrivingMonitor.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_DrivingMonitor.BorderColor = System.Drawing.Color.Black
        Me.btn_DrivingMonitor.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.btn_DrivingMonitor.LineSpacing = 0.0!
        Me.btn_DrivingMonitor.Location = New System.Drawing.Point(703, 268)
        Me.btn_DrivingMonitor.Name = "btn_DrivingMonitor"
        Me.btn_DrivingMonitor.OverlapOptimize = True
        Me.btn_DrivingMonitor.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.btn_DrivingMonitor.Radius = 3
        Me.btn_DrivingMonitor.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_DrivingMonitor.Size = New System.Drawing.Size(87, 67)
        Me.btn_DrivingMonitor.TabIndex = 11
        Me.btn_DrivingMonitor.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_DrivingMonitor.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_DrivingMonitor.TextHAlign = SmartX.SmartLabel.TextHorAlign.Left
        Me.btn_DrivingMonitor.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.btn_DrivingMonitor.Wordwrap = False
        '
        'btn_Setting
        '
        Me.btn_Setting.BackGround = Me.innerForm_DriveMenu
        Me.btn_Setting.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_Setting.BorderColor = System.Drawing.Color.Black
        Me.btn_Setting.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.btn_Setting.LineSpacing = 0.0!
        Me.btn_Setting.Location = New System.Drawing.Point(703, 128)
        Me.btn_Setting.Name = "btn_Setting"
        Me.btn_Setting.OverlapOptimize = True
        Me.btn_Setting.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.btn_Setting.Radius = 3
        Me.btn_Setting.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_Setting.Size = New System.Drawing.Size(87, 67)
        Me.btn_Setting.TabIndex = 9
        Me.btn_Setting.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_Setting.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_Setting.TextHAlign = SmartX.SmartLabel.TextHorAlign.Left
        Me.btn_Setting.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.btn_Setting.Wordwrap = False
        '
        'btn_ViewData
        '
        Me.btn_ViewData.BackGround = Me.innerForm_DriveMenu
        Me.btn_ViewData.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_ViewData.BorderColor = System.Drawing.Color.Black
        Me.btn_ViewData.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.btn_ViewData.LineSpacing = 0.0!
        Me.btn_ViewData.Location = New System.Drawing.Point(703, 57)
        Me.btn_ViewData.Name = "btn_ViewData"
        Me.btn_ViewData.OverlapOptimize = True
        Me.btn_ViewData.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.btn_ViewData.Radius = 3
        Me.btn_ViewData.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_ViewData.Size = New System.Drawing.Size(87, 67)
        Me.btn_ViewData.TabIndex = 8
        Me.btn_ViewData.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_ViewData.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_ViewData.TextHAlign = SmartX.SmartLabel.TextHorAlign.Left
        Me.btn_ViewData.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.btn_ViewData.Wordwrap = False
        '
        'btn_EtcLineSetting
        '
        Me.btn_EtcLineSetting.BackGround = Me.innerForm_DriveMenu
        Me.btn_EtcLineSetting.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_EtcLineSetting.BorderColor = System.Drawing.Color.Black
        Me.btn_EtcLineSetting.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.btn_EtcLineSetting.LineSpacing = 0.0!
        Me.btn_EtcLineSetting.Location = New System.Drawing.Point(354, 262)
        Me.btn_EtcLineSetting.Name = "btn_EtcLineSetting"
        Me.btn_EtcLineSetting.OverlapOptimize = True
        Me.btn_EtcLineSetting.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.btn_EtcLineSetting.Radius = 3
        Me.btn_EtcLineSetting.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_EtcLineSetting.Size = New System.Drawing.Size(340, 142)
        Me.btn_EtcLineSetting.TabIndex = 7
        Me.btn_EtcLineSetting.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_EtcLineSetting.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_EtcLineSetting.TextHAlign = SmartX.SmartLabel.TextHorAlign.Left
        Me.btn_EtcLineSetting.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.btn_EtcLineSetting.Wordwrap = False
        '
        'btn_ControlMode
        '
        Me.btn_ControlMode.BackGround = Me.innerForm_DriveMenu
        Me.btn_ControlMode.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_ControlMode.BorderColor = System.Drawing.Color.Black
        Me.btn_ControlMode.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.btn_ControlMode.LineSpacing = 0.0!
        Me.btn_ControlMode.Location = New System.Drawing.Point(354, 80)
        Me.btn_ControlMode.Name = "btn_ControlMode"
        Me.btn_ControlMode.OverlapOptimize = True
        Me.btn_ControlMode.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.btn_ControlMode.Radius = 3
        Me.btn_ControlMode.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_ControlMode.Size = New System.Drawing.Size(340, 145)
        Me.btn_ControlMode.TabIndex = 6
        Me.btn_ControlMode.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_ControlMode.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_ControlMode.TextHAlign = SmartX.SmartLabel.TextHorAlign.Left
        Me.btn_ControlMode.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.btn_ControlMode.Wordwrap = False
        '
        'btn_AreaSet
        '
        Me.btn_AreaSet.BackGround = Me.innerForm_DriveMenu
        Me.btn_AreaSet.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_AreaSet.BorderColor = System.Drawing.Color.Black
        Me.btn_AreaSet.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.btn_AreaSet.LineSpacing = 0.0!
        Me.btn_AreaSet.Location = New System.Drawing.Point(10, 77)
        Me.btn_AreaSet.Name = "btn_AreaSet"
        Me.btn_AreaSet.OverlapOptimize = True
        Me.btn_AreaSet.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.btn_AreaSet.Radius = 3
        Me.btn_AreaSet.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_AreaSet.Size = New System.Drawing.Size(338, 225)
        Me.btn_AreaSet.TabIndex = 5
        Me.btn_AreaSet.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_AreaSet.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_AreaSet.TextHAlign = SmartX.SmartLabel.TextHorAlign.Left
        Me.btn_AreaSet.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.btn_AreaSet.Wordwrap = False
        '
        'Set_Drive
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.AutoScroll = True
        Me.ClientSize = New System.Drawing.Size(2736, 1084)
        Me.ControlBox = False
        Me.Controls.Add(Me.innerForm_EtcLine)
        Me.Controls.Add(Me.innerForm_ControlMode)
        Me.Controls.Add(Me.innerForm_AreaSet)
        Me.Controls.Add(Me.innerForm_DriveMenu)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Name = "Set_Drive"
        Me.Text = "Set_Drive"
        Me.innerForm_EtcLine.ResumeLayout(False)
        Me.innerForm_ControlMode.ResumeLayout(False)
        Me.innerForm_AreaSet.ResumeLayout(False)
        Me.innerForm_DriveMenu.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents innerForm_DriveMenu As SmartX.SmartInnerForm
    Friend WithEvents btn_back0 As SmartX.SmartLabel
    Friend WithEvents cb_todayWatherStopSetting As SmartX.SmartCheckBox
    Friend WithEvents btn_SensorInfo As SmartX.SmartLabel
    Friend WithEvents btn_DrivingMonitor As SmartX.SmartLabel
    Friend WithEvents btn_Setting As SmartX.SmartLabel
    Friend WithEvents btn_ViewData As SmartX.SmartLabel
    Friend WithEvents btn_EtcLineSetting As SmartX.SmartLabel
    Friend WithEvents btn_ControlMode As SmartX.SmartLabel
    Friend WithEvents btn_AreaSet As SmartX.SmartLabel
    Friend WithEvents innerForm_AreaSet As SmartX.SmartInnerForm
    Friend WithEvents pb_ready_12 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_ready_11 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_ready_10 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_ready_9 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_ready_8 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_ready_7 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_ready_6 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_ready_5 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_ready_4 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_ready_3 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_ready_2 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_ready_1 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_wash_12 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_wash_11 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_wash_10 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_wash_9 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_wash_8 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_wash_7 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_wash_6 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_wash_5 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_wash_4 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_wash_3 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_wash_2 As System.Windows.Forms.PictureBox
    Friend WithEvents btn_sameBefore As SmartX.SmartButton
    Friend WithEvents cb_ReadyTime As SmartX.SmartCheckBox
    Friend WithEvents cb_Wash As SmartX.SmartCheckBox
    Friend WithEvents ud_SupplySetting_OneSupply As SmartX.SmartUpDown
    Friend WithEvents ud_SupplySetting_PortCount As SmartX.SmartUpDown
    Friend WithEvents label_AreaChange12 As SmartX.SmartLabel
    Friend WithEvents label_AreaChange10 As SmartX.SmartLabel
    Friend WithEvents label_AreaChange11 As SmartX.SmartLabel
    Friend WithEvents label_AreaChange9 As SmartX.SmartLabel
    Friend WithEvents label_AreaChange8 As SmartX.SmartLabel
    Friend WithEvents label_AreaChange6 As SmartX.SmartLabel
    Friend WithEvents label_AreaChange7 As SmartX.SmartLabel
    Friend WithEvents label_AreaChange5 As SmartX.SmartLabel
    Friend WithEvents label_AreaChange4 As SmartX.SmartLabel
    Friend WithEvents label_AreaChange3 As SmartX.SmartLabel
    Friend WithEvents label_AreaChange2 As SmartX.SmartLabel
    Friend WithEvents label_AreaChange1 As SmartX.SmartLabel
    Friend WithEvents ud_WashTime As SmartX.SmartUpDown
    Friend WithEvents ud_ReadyTime As SmartX.SmartUpDown
    Friend WithEvents cb_ec_DLine_Check As SmartX.SmartCheckBox
    Friend WithEvents cb_ph_CLine_Check As SmartX.SmartCheckBox
    Friend WithEvents ud_ecValue_Setting As SmartX.SmartUpDown
    Friend WithEvents cb_ec_ELine_Check As SmartX.SmartCheckBox
    Friend WithEvents cb_ph_DLine_Check As SmartX.SmartCheckBox
    Friend WithEvents cb_ec_BLine_Check As SmartX.SmartCheckBox
    Friend WithEvents cb_ec_ALine_Check As SmartX.SmartCheckBox
    Friend WithEvents pb_areaSet_12 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_areaSet_11 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_areaSet_10 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_areaSet_9 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_areaSet_8 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_areaSet_7 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_areaSet_2 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_areaSet_3 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_areaSet_6 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_areaSet_5 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_areaSet_4 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_areaSet_1 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_wash_1 As System.Windows.Forms.PictureBox
    Friend WithEvents label_area As SmartX.SmartLabel
    Friend WithEvents radio_TimeSupply As SmartX.SmartRadioButton
    Friend WithEvents radio_MeterSupply As SmartX.SmartRadioButton
    Friend WithEvents label_Supply_area12 As SmartX.SmartLabel
    Friend WithEvents label_Supply_area11 As SmartX.SmartLabel
    Friend WithEvents label_Supply_area10 As SmartX.SmartLabel
    Friend WithEvents label_Supply_area9 As SmartX.SmartLabel
    Friend WithEvents label_Supply_area8 As SmartX.SmartLabel
    Friend WithEvents label_Supply_area7 As SmartX.SmartLabel
    Friend WithEvents label_Supply_area6 As SmartX.SmartLabel
    Friend WithEvents label_Supply_area5 As SmartX.SmartLabel
    Friend WithEvents label_Supply_area4 As SmartX.SmartLabel
    Friend WithEvents label_Supply_area3 As SmartX.SmartLabel
    Friend WithEvents label_Supply_area2 As SmartX.SmartLabel
    Friend WithEvents label_Supply_area1 As SmartX.SmartLabel
    Friend WithEvents label_pH_area12 As SmartX.SmartLabel
    Friend WithEvents label_pH_area11 As SmartX.SmartLabel
    Friend WithEvents label_pH_area10 As SmartX.SmartLabel
    Friend WithEvents label_pH_area9 As SmartX.SmartLabel
    Friend WithEvents label_pH_area8 As SmartX.SmartLabel
    Friend WithEvents label_pH_area7 As SmartX.SmartLabel
    Friend WithEvents label_pH_area6 As SmartX.SmartLabel
    Friend WithEvents label_pH_area5 As SmartX.SmartLabel
    Friend WithEvents label_pH_area4 As SmartX.SmartLabel
    Friend WithEvents label_pH_area3 As SmartX.SmartLabel
    Friend WithEvents label_pH_area2 As SmartX.SmartLabel
    Friend WithEvents label_pH_area1 As SmartX.SmartLabel
    Friend WithEvents label_EC_area12 As SmartX.SmartLabel
    Friend WithEvents label_EC_area11 As SmartX.SmartLabel
    Friend WithEvents label_EC_area10 As SmartX.SmartLabel
    Friend WithEvents label_EC_area9 As SmartX.SmartLabel
    Friend WithEvents label_EC_area8 As SmartX.SmartLabel
    Friend WithEvents label_EC_area7 As SmartX.SmartLabel
    Friend WithEvents label_EC_area6 As SmartX.SmartLabel
    Friend WithEvents label_EC_area5 As SmartX.SmartLabel
    Friend WithEvents label_EC_area4 As SmartX.SmartLabel
    Friend WithEvents label_EC_area3 As SmartX.SmartLabel
    Friend WithEvents label_EC_area2 As SmartX.SmartLabel
    Friend WithEvents label_EC_area1 As SmartX.SmartLabel
    Friend WithEvents btn_save_AreaSet As SmartX.SmartButton
    Friend WithEvents btn_back1 As SmartX.SmartButton
    Friend WithEvents ud_phValue_Setting As SmartX.SmartUpDown
    Friend WithEvents ud_SupplyTime As SmartX.SmartUpDown
    Friend WithEvents ud_SupplySetting_AllAreaSupply As SmartX.SmartUpDown
    Friend WithEvents btn_sameConfig1 As SmartX.SmartButton
    Friend WithEvents ud_WashAmount As SmartX.SmartUpDown
    Friend WithEvents innerForm_ControlMode As SmartX.SmartInnerForm
    Friend WithEvents pb_SelfControl_12 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_SelfControl_11 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_SelfControl_10 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_SelfControl_9 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_SelfControl_8 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_SelfControl_7 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_SelfControl_2 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_SelfControl_3 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_SelfControl_6 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_SelfControl_5 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_SelfControl_4 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_SelfControl_1 As System.Windows.Forms.PictureBox
    Friend WithEvents PictureBox13 As System.Windows.Forms.PictureBox
    Friend WithEvents PictureBox14 As System.Windows.Forms.PictureBox
    Friend WithEvents btn_Oncesupply_2 As SmartX.SmartButton
    Friend WithEvents btn_Oncesupply_1 As SmartX.SmartButton
    Friend WithEvents radio_Control_Self As SmartX.SmartRadioButton
    Friend WithEvents btn_set_detail_1 As SmartX.SmartButton
    Friend WithEvents btn_Oncesupply_3 As SmartX.SmartButton
    Friend WithEvents cb_SelfControl_Area12 As SmartX.SmartCheckBox
    Friend WithEvents cb_SelfControl_Area11 As SmartX.SmartCheckBox
    Friend WithEvents cb_SelfControl_Area10 As SmartX.SmartCheckBox
    Friend WithEvents cb_SelfControl_Area9 As SmartX.SmartCheckBox
    Friend WithEvents cb_SelfControl_Area8 As SmartX.SmartCheckBox
    Friend WithEvents cb_SelfControl_Area7 As SmartX.SmartCheckBox
    Friend WithEvents cb_SelfControl_Area6 As SmartX.SmartCheckBox
    Friend WithEvents cb_SelfControl_Area5 As SmartX.SmartCheckBox
    Friend WithEvents cb_SelfControl_Area4 As SmartX.SmartCheckBox
    Friend WithEvents cb_SelfControl_Area3 As SmartX.SmartCheckBox
    Friend WithEvents cb_SelfControl_Area2 As SmartX.SmartCheckBox
    Friend WithEvents cb_SelfControl_Area1 As SmartX.SmartCheckBox
    Friend WithEvents radio_Control_Time As SmartX.SmartRadioButton
    Friend WithEvents radio_Control_Mix As SmartX.SmartRadioButton
    Friend WithEvents radio_supply_meter As SmartX.SmartRadioButton
    Friend WithEvents radio_supply_Time As SmartX.SmartRadioButton
    Friend WithEvents btn_save_ControlMode As SmartX.SmartButton
    Friend WithEvents btn_back2 As SmartX.SmartButton
    Friend WithEvents btn_set_detail_2 As SmartX.SmartButton
    Friend WithEvents innerForm_EtcLine As SmartX.SmartInnerForm
    Friend WithEvents ud_ELine_inhale_StopTime As SmartX.SmartUpDown
    Friend WithEvents ud_ELine_inhale_StartTime As SmartX.SmartUpDown
    Friend WithEvents ud_DLine_inhale_StopTime As SmartX.SmartUpDown
    Friend WithEvents ud_DLine_inhale_StartTime As SmartX.SmartUpDown
    Friend WithEvents btn_save_supply As SmartX.SmartButton
    Friend WithEvents btn_back3 As SmartX.SmartButton
    Friend WithEvents SmartTimer1 As SmartX.SmartTimer
    Friend WithEvents cb_supply_time As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_mix As SmartX.SmartCheckBox
    Friend WithEvents cb_EtcDLine_1AreaUse As SmartX.SmartCheckBox
    Friend WithEvents cb_EtcDLine_NotUse As SmartX.SmartCheckBox
    Friend WithEvents cb_EtcDLine_2AreaUse As SmartX.SmartCheckBox
    Friend WithEvents cb_EtcELine_NotUse As SmartX.SmartCheckBox
    Friend WithEvents cb_EtcELine_2AreaUse As SmartX.SmartCheckBox
    Friend WithEvents cb_EtcELine_1AreaUse As SmartX.SmartCheckBox
End Class
