<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Public Class Set_Control_Time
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Set_Control_Time))
        Me.SmartTimer1 = New SmartX.SmartTimer
        Me.innerForm_SetTime2 = New SmartX.SmartInnerForm
        Me.lb_sunset_calc = New SmartX.SmartLabel
        Me.lb_sunrize_calc = New SmartX.SmartLabel
        Me.lb_sunset_time = New SmartX.SmartLabel
        Me.cb_sunset_BA = New SmartX.SmartCheckBox
        Me.cb_sunrize_BA = New SmartX.SmartCheckBox
        Me.lb_sunrize_time = New SmartX.SmartLabel
        Me.cb_onlyWater_B = New SmartX.SmartCheckBox
        Me.cb_onlyWater_A = New SmartX.SmartCheckBox
        Me.cb_SupplyCheck_B = New SmartX.SmartCheckBox
        Me.cb_SupplyCheck_A = New SmartX.SmartCheckBox
        Me.cb_sunset_check = New SmartX.SmartCheckBox
        Me.cb_sunrize_check = New SmartX.SmartCheckBox
        Me.btn_Down_2 = New SmartX.SmartButton
        Me.btn_Up_2 = New SmartX.SmartButton
        Me.btn_Back_2 = New SmartX.SmartButton
        Me.btn_Save_2 = New SmartX.SmartButton
        Me.cb_supply_AmountControl_2 = New SmartX.SmartCheckBox
        Me.label_supply_End_Time = New SmartX.SmartLabel
        Me.pb_supply_area12_4 = New System.Windows.Forms.PictureBox
        Me.pb_supply_area11_4 = New System.Windows.Forms.PictureBox
        Me.pb_supply_area10_4 = New System.Windows.Forms.PictureBox
        Me.pb_supply_area9_4 = New System.Windows.Forms.PictureBox
        Me.pb_supply_area8_4 = New System.Windows.Forms.PictureBox
        Me.pb_supply_area7_4 = New System.Windows.Forms.PictureBox
        Me.pb_supply_area6_4 = New System.Windows.Forms.PictureBox
        Me.pb_supply_area5_4 = New System.Windows.Forms.PictureBox
        Me.pb_supply_area4_4 = New System.Windows.Forms.PictureBox
        Me.pb_supply_area3_4 = New System.Windows.Forms.PictureBox
        Me.pb_supply_area2_4 = New System.Windows.Forms.PictureBox
        Me.pb_supply_area1_4 = New System.Windows.Forms.PictureBox
        Me.PictureBox2 = New System.Windows.Forms.PictureBox
        Me.PictureBox1 = New System.Windows.Forms.PictureBox
        Me.label_supply_Meter_B = New SmartX.SmartLabel
        Me.label_Sunset_D_4 = New SmartX.SmartLabel
        Me.label_Sunrise_D_4 = New SmartX.SmartLabel
        Me.label_supply_Meter_A = New SmartX.SmartLabel
        Me.label_Time_D_4 = New SmartX.SmartLabel
        Me.label_supply_Time = New SmartX.SmartLabel
        Me.cb_supply_area1_2 = New SmartX.SmartCheckBox
        Me.cb_supply_area7_2 = New SmartX.SmartCheckBox
        Me.cb_supply_area6_2 = New SmartX.SmartCheckBox
        Me.cb_supply_area10_2 = New SmartX.SmartCheckBox
        Me.cb_supply_area2_2 = New SmartX.SmartCheckBox
        Me.cb_supply_area4_2 = New SmartX.SmartCheckBox
        Me.cb_supply_area8_2 = New SmartX.SmartCheckBox
        Me.cb_supply_area11_2 = New SmartX.SmartCheckBox
        Me.cb_supply_area3_2 = New SmartX.SmartCheckBox
        Me.cb_supply_area5_2 = New SmartX.SmartCheckBox
        Me.label_supply_Start_Time = New SmartX.SmartLabel
        Me.cb_supply_area9_2 = New SmartX.SmartCheckBox
        Me.cb_supply_area12_2 = New SmartX.SmartCheckBox
        Me.innerForm_SetTime1 = New SmartX.SmartInnerForm
        Me.pb_supply_area12_2 = New System.Windows.Forms.PictureBox
        Me.pb_supply_area11_2 = New System.Windows.Forms.PictureBox
        Me.pb_supply_area10_2 = New System.Windows.Forms.PictureBox
        Me.pb_supply_area9_2 = New System.Windows.Forms.PictureBox
        Me.pb_supply_area8_2 = New System.Windows.Forms.PictureBox
        Me.pb_supply_area7_2 = New System.Windows.Forms.PictureBox
        Me.pb_supply_area6_2 = New System.Windows.Forms.PictureBox
        Me.pb_supply_area5_2 = New System.Windows.Forms.PictureBox
        Me.pb_supply_area4_2 = New System.Windows.Forms.PictureBox
        Me.pb_supply_area3_2 = New System.Windows.Forms.PictureBox
        Me.pb_supply_area2_2 = New System.Windows.Forms.PictureBox
        Me.pb_supply_area1_2 = New System.Windows.Forms.PictureBox
        Me.label_Sunset_D_2 = New SmartX.SmartLabel
        Me.label_Sunrise_D_2 = New SmartX.SmartLabel
        Me.label_Time_D_2 = New SmartX.SmartLabel
        Me.cb_onlyWater_20_2 = New SmartX.SmartCheckBox
        Me.cb_onlyWater_19_2 = New SmartX.SmartCheckBox
        Me.cb_onlyWater_18_2 = New SmartX.SmartCheckBox
        Me.cb_onlyWater_17_2 = New SmartX.SmartCheckBox
        Me.cb_onlyWater_16_2 = New SmartX.SmartCheckBox
        Me.cb_onlyWater_15_2 = New SmartX.SmartCheckBox
        Me.cb_onlyWater_12_2 = New SmartX.SmartCheckBox
        Me.cb_onlyWater_14_2 = New SmartX.SmartCheckBox
        Me.cb_onlyWater_11_2 = New SmartX.SmartCheckBox
        Me.cb_onlyWater_13_2 = New SmartX.SmartCheckBox
        Me.label_supply_Amount20_2 = New SmartX.SmartLabel
        Me.label_supply_Amount19_2 = New SmartX.SmartLabel
        Me.label_supply_Amount18_2 = New SmartX.SmartLabel
        Me.label_supply_Amount17_2 = New SmartX.SmartLabel
        Me.label_supply_Amount16_2 = New SmartX.SmartLabel
        Me.label_supply_Amount15_2 = New SmartX.SmartLabel
        Me.label_supply_Amount14_2 = New SmartX.SmartLabel
        Me.label_supply_Amount13_2 = New SmartX.SmartLabel
        Me.label_supply_Amount12_2 = New SmartX.SmartLabel
        Me.label_supply_Amount11_2 = New SmartX.SmartLabel
        Me.cb_supply_time_area20_2 = New SmartX.SmartCheckBox
        Me.cb_supply_time_area19_2 = New SmartX.SmartCheckBox
        Me.cb_supply_time_area18_2 = New SmartX.SmartCheckBox
        Me.cb_supply_time_area17_2 = New SmartX.SmartCheckBox
        Me.cb_supply_time_area16_2 = New SmartX.SmartCheckBox
        Me.cb_supply_time_area15_2 = New SmartX.SmartCheckBox
        Me.cb_supply_time_area12_2 = New SmartX.SmartCheckBox
        Me.cb_supply_time_area14_2 = New SmartX.SmartCheckBox
        Me.cb_supply_time_area11_2 = New SmartX.SmartCheckBox
        Me.cb_supply_time_area13_2 = New SmartX.SmartCheckBox
        Me.cb_onlyWater_20 = New SmartX.SmartCheckBox
        Me.cb_onlyWater_19 = New SmartX.SmartCheckBox
        Me.cb_onlyWater_18 = New SmartX.SmartCheckBox
        Me.cb_onlyWater_17 = New SmartX.SmartCheckBox
        Me.cb_onlyWater_16 = New SmartX.SmartCheckBox
        Me.cb_onlyWater_15 = New SmartX.SmartCheckBox
        Me.cb_onlyWater_12 = New SmartX.SmartCheckBox
        Me.cb_onlyWater_14 = New SmartX.SmartCheckBox
        Me.cb_onlyWater_11 = New SmartX.SmartCheckBox
        Me.cb_onlyWater_13 = New SmartX.SmartCheckBox
        Me.label_supply_Amount20 = New SmartX.SmartLabel
        Me.label_supply_Amount19 = New SmartX.SmartLabel
        Me.label_supply_stime20 = New SmartX.SmartLabel
        Me.label_supply_stime19 = New SmartX.SmartLabel
        Me.label_supply_Amount18 = New SmartX.SmartLabel
        Me.label_supply_Amount17 = New SmartX.SmartLabel
        Me.label_supply_Amount16 = New SmartX.SmartLabel
        Me.label_supply_Amount15 = New SmartX.SmartLabel
        Me.label_supply_Amount14 = New SmartX.SmartLabel
        Me.label_supply_Amount13 = New SmartX.SmartLabel
        Me.label_supply_Amount12 = New SmartX.SmartLabel
        Me.label_supply_Amount11 = New SmartX.SmartLabel
        Me.label_supply_stime18 = New SmartX.SmartLabel
        Me.label_supply_stime17 = New SmartX.SmartLabel
        Me.label_supply_stime16 = New SmartX.SmartLabel
        Me.label_supply_stime15 = New SmartX.SmartLabel
        Me.label_supply_stime14 = New SmartX.SmartLabel
        Me.label_supply_stime13 = New SmartX.SmartLabel
        Me.label_supply_stime12 = New SmartX.SmartLabel
        Me.label_supply_stime11 = New SmartX.SmartLabel
        Me.cb_supply_time_area20 = New SmartX.SmartCheckBox
        Me.cb_supply_time_area19 = New SmartX.SmartCheckBox
        Me.cb_supply_time_area18 = New SmartX.SmartCheckBox
        Me.cb_supply_time_area17 = New SmartX.SmartCheckBox
        Me.cb_supply_time_area16 = New SmartX.SmartCheckBox
        Me.cb_supply_time_area15 = New SmartX.SmartCheckBox
        Me.cb_supply_time_area12 = New SmartX.SmartCheckBox
        Me.cb_supply_time_area14 = New SmartX.SmartCheckBox
        Me.cb_supply_time_area11 = New SmartX.SmartCheckBox
        Me.cb_supply_time_area13 = New SmartX.SmartCheckBox
        Me.cb_onlyWater_10_2 = New SmartX.SmartCheckBox
        Me.cb_onlyWater_9_2 = New SmartX.SmartCheckBox
        Me.cb_onlyWater_8_2 = New SmartX.SmartCheckBox
        Me.cb_onlyWater_7_2 = New SmartX.SmartCheckBox
        Me.cb_onlyWater_6_2 = New SmartX.SmartCheckBox
        Me.cb_onlyWater_3_2 = New SmartX.SmartCheckBox
        Me.cb_onlyWater_5_2 = New SmartX.SmartCheckBox
        Me.cb_onlyWater_2_2 = New SmartX.SmartCheckBox
        Me.cb_onlyWater_4_2 = New SmartX.SmartCheckBox
        Me.cb_onlyWater_1_2 = New SmartX.SmartCheckBox
        Me.label_supply_Amount10_2 = New SmartX.SmartLabel
        Me.label_supply_Amount9_2 = New SmartX.SmartLabel
        Me.label_supply_Amount8_2 = New SmartX.SmartLabel
        Me.label_supply_Amount7_2 = New SmartX.SmartLabel
        Me.label_supply_Amount6_2 = New SmartX.SmartLabel
        Me.label_supply_Amount5_2 = New SmartX.SmartLabel
        Me.label_supply_Amount4_2 = New SmartX.SmartLabel
        Me.label_supply_Amount3_2 = New SmartX.SmartLabel
        Me.label_supply_Amount2_2 = New SmartX.SmartLabel
        Me.label_supply_Amount1_2 = New SmartX.SmartLabel
        Me.cb_supply_time_area10_2 = New SmartX.SmartCheckBox
        Me.cb_supply_time_area9_2 = New SmartX.SmartCheckBox
        Me.cb_supply_time_area8_2 = New SmartX.SmartCheckBox
        Me.cb_supply_time_area7_2 = New SmartX.SmartCheckBox
        Me.cb_supply_time_area6_2 = New SmartX.SmartCheckBox
        Me.cb_supply_time_area3_2 = New SmartX.SmartCheckBox
        Me.cb_supply_time_area5_2 = New SmartX.SmartCheckBox
        Me.cb_supply_time_area2_2 = New SmartX.SmartCheckBox
        Me.cb_supply_time_area4_2 = New SmartX.SmartCheckBox
        Me.cb_supply_time_area1_2 = New SmartX.SmartCheckBox
        Me.cb_onlyWater_10 = New SmartX.SmartCheckBox
        Me.cb_onlyWater_9 = New SmartX.SmartCheckBox
        Me.cb_onlyWater_8 = New SmartX.SmartCheckBox
        Me.cb_onlyWater_7 = New SmartX.SmartCheckBox
        Me.cb_onlyWater_6 = New SmartX.SmartCheckBox
        Me.cb_onlyWater_3 = New SmartX.SmartCheckBox
        Me.cb_onlyWater_5 = New SmartX.SmartCheckBox
        Me.cb_onlyWater_2 = New SmartX.SmartCheckBox
        Me.cb_onlyWater_4 = New SmartX.SmartCheckBox
        Me.cb_onlyWater_1 = New SmartX.SmartCheckBox
        Me.label_supply_Amount10 = New SmartX.SmartLabel
        Me.label_supply_Amount9 = New SmartX.SmartLabel
        Me.label_supply_Amount8 = New SmartX.SmartLabel
        Me.label_supply_Amount7 = New SmartX.SmartLabel
        Me.label_supply_Amount6 = New SmartX.SmartLabel
        Me.label_supply_Amount5 = New SmartX.SmartLabel
        Me.label_supply_Amount4 = New SmartX.SmartLabel
        Me.label_supply_Amount3 = New SmartX.SmartLabel
        Me.label_supply_Amount2 = New SmartX.SmartLabel
        Me.label_supply_Amount1 = New SmartX.SmartLabel
        Me.cb_supply_time_area10 = New SmartX.SmartCheckBox
        Me.cb_supply_time_area9 = New SmartX.SmartCheckBox
        Me.cb_supply_time_area8 = New SmartX.SmartCheckBox
        Me.cb_supply_time_area7 = New SmartX.SmartCheckBox
        Me.cb_supply_time_area6 = New SmartX.SmartCheckBox
        Me.cb_supply_time_area3 = New SmartX.SmartCheckBox
        Me.cb_supply_time_area5 = New SmartX.SmartCheckBox
        Me.cb_supply_time_area2 = New SmartX.SmartCheckBox
        Me.cb_supply_time_area4 = New SmartX.SmartCheckBox
        Me.cb_supply_time_area1 = New SmartX.SmartCheckBox
        Me.label_supply_stime10 = New SmartX.SmartLabel
        Me.label_supply_stime9 = New SmartX.SmartLabel
        Me.label_supply_stime8 = New SmartX.SmartLabel
        Me.label_supply_stime7 = New SmartX.SmartLabel
        Me.label_supply_stime6 = New SmartX.SmartLabel
        Me.label_supply_stime5 = New SmartX.SmartLabel
        Me.label_supply_stime4 = New SmartX.SmartLabel
        Me.label_supply_stime3 = New SmartX.SmartLabel
        Me.label_supply_stime2 = New SmartX.SmartLabel
        Me.label_supply_stime1 = New SmartX.SmartLabel
        Me.cb_supply_AmountControl = New SmartX.SmartCheckBox
        Me.SmartPictureBox13 = New SmartX.SmartPictureBox
        Me.SmartPictureBox12 = New SmartX.SmartPictureBox
        Me.cb_supply_area12 = New SmartX.SmartCheckBox
        Me.cb_supply_area11 = New SmartX.SmartCheckBox
        Me.cb_supply_area10 = New SmartX.SmartCheckBox
        Me.cb_supply_area9 = New SmartX.SmartCheckBox
        Me.cb_supply_area8 = New SmartX.SmartCheckBox
        Me.cb_supply_area7 = New SmartX.SmartCheckBox
        Me.cb_supply_area6 = New SmartX.SmartCheckBox
        Me.cb_supply_area5 = New SmartX.SmartCheckBox
        Me.cb_supply_area4 = New SmartX.SmartCheckBox
        Me.cb_supply_area3 = New SmartX.SmartCheckBox
        Me.cb_supply_area2 = New SmartX.SmartCheckBox
        Me.cb_supply_area1 = New SmartX.SmartCheckBox
        Me.btn_Down = New SmartX.SmartButton
        Me.btn_Up = New SmartX.SmartButton
        Me.btn_Back = New SmartX.SmartButton
        Me.btn_Save = New SmartX.SmartButton
        Me.innerForm_SetTime2.SuspendLayout()
        Me.innerForm_SetTime1.SuspendLayout()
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
        'innerForm_SetTime2
        '
        Me.innerForm_SetTime2.BackGroundFillStyle = SmartXUIBase.SmartUIControlFormBase.BackGroundFillStyles.SolidColor_BackGroundColor
        Me.innerForm_SetTime2.BackImage = CType(resources.GetObject("innerForm_SetTime2.BackImage"), System.Drawing.Image)
        Me.innerForm_SetTime2.CenterLocation = False
        Me.innerForm_SetTime2.Controls.Add(Me.lb_sunset_calc)
        Me.innerForm_SetTime2.Controls.Add(Me.lb_sunrize_calc)
        Me.innerForm_SetTime2.Controls.Add(Me.lb_sunset_time)
        Me.innerForm_SetTime2.Controls.Add(Me.cb_sunset_BA)
        Me.innerForm_SetTime2.Controls.Add(Me.cb_sunrize_BA)
        Me.innerForm_SetTime2.Controls.Add(Me.lb_sunrize_time)
        Me.innerForm_SetTime2.Controls.Add(Me.cb_onlyWater_B)
        Me.innerForm_SetTime2.Controls.Add(Me.cb_onlyWater_A)
        Me.innerForm_SetTime2.Controls.Add(Me.cb_SupplyCheck_B)
        Me.innerForm_SetTime2.Controls.Add(Me.cb_SupplyCheck_A)
        Me.innerForm_SetTime2.Controls.Add(Me.cb_sunset_check)
        Me.innerForm_SetTime2.Controls.Add(Me.cb_sunrize_check)
        Me.innerForm_SetTime2.Controls.Add(Me.btn_Down_2)
        Me.innerForm_SetTime2.Controls.Add(Me.btn_Up_2)
        Me.innerForm_SetTime2.Controls.Add(Me.btn_Back_2)
        Me.innerForm_SetTime2.Controls.Add(Me.btn_Save_2)
        Me.innerForm_SetTime2.Controls.Add(Me.cb_supply_AmountControl_2)
        Me.innerForm_SetTime2.Controls.Add(Me.label_supply_End_Time)
        Me.innerForm_SetTime2.Controls.Add(Me.pb_supply_area12_4)
        Me.innerForm_SetTime2.Controls.Add(Me.pb_supply_area11_4)
        Me.innerForm_SetTime2.Controls.Add(Me.pb_supply_area10_4)
        Me.innerForm_SetTime2.Controls.Add(Me.pb_supply_area9_4)
        Me.innerForm_SetTime2.Controls.Add(Me.pb_supply_area8_4)
        Me.innerForm_SetTime2.Controls.Add(Me.pb_supply_area7_4)
        Me.innerForm_SetTime2.Controls.Add(Me.pb_supply_area6_4)
        Me.innerForm_SetTime2.Controls.Add(Me.pb_supply_area5_4)
        Me.innerForm_SetTime2.Controls.Add(Me.pb_supply_area4_4)
        Me.innerForm_SetTime2.Controls.Add(Me.pb_supply_area3_4)
        Me.innerForm_SetTime2.Controls.Add(Me.pb_supply_area2_4)
        Me.innerForm_SetTime2.Controls.Add(Me.pb_supply_area1_4)
        Me.innerForm_SetTime2.Controls.Add(Me.PictureBox2)
        Me.innerForm_SetTime2.Controls.Add(Me.PictureBox1)
        Me.innerForm_SetTime2.Controls.Add(Me.label_supply_Meter_B)
        Me.innerForm_SetTime2.Controls.Add(Me.label_Sunset_D_4)
        Me.innerForm_SetTime2.Controls.Add(Me.label_Sunrise_D_4)
        Me.innerForm_SetTime2.Controls.Add(Me.label_supply_Meter_A)
        Me.innerForm_SetTime2.Controls.Add(Me.label_Time_D_4)
        Me.innerForm_SetTime2.Controls.Add(Me.label_supply_Time)
        Me.innerForm_SetTime2.Controls.Add(Me.cb_supply_area1_2)
        Me.innerForm_SetTime2.Controls.Add(Me.cb_supply_area7_2)
        Me.innerForm_SetTime2.Controls.Add(Me.cb_supply_area6_2)
        Me.innerForm_SetTime2.Controls.Add(Me.cb_supply_area10_2)
        Me.innerForm_SetTime2.Controls.Add(Me.cb_supply_area2_2)
        Me.innerForm_SetTime2.Controls.Add(Me.cb_supply_area4_2)
        Me.innerForm_SetTime2.Controls.Add(Me.cb_supply_area8_2)
        Me.innerForm_SetTime2.Controls.Add(Me.cb_supply_area11_2)
        Me.innerForm_SetTime2.Controls.Add(Me.cb_supply_area3_2)
        Me.innerForm_SetTime2.Controls.Add(Me.cb_supply_area5_2)
        Me.innerForm_SetTime2.Controls.Add(Me.label_supply_Start_Time)
        Me.innerForm_SetTime2.Controls.Add(Me.cb_supply_area9_2)
        Me.innerForm_SetTime2.Controls.Add(Me.cb_supply_area12_2)
        Me.innerForm_SetTime2.GradationColorBottom = System.Drawing.Color.Gray
        Me.innerForm_SetTime2.GradationColorTop = System.Drawing.Color.White
        Me.innerForm_SetTime2.LCDDirection = SmartXUIBase.SmartUIControlFormBase.LCDDIRECTIONS.HORIZONTAL
        Me.innerForm_SetTime2.LCDSize = SmartXUIBase.SmartUIControlFormBase.LCDRESOLUTION.LCD800X480
        Me.innerForm_SetTime2.Location = New System.Drawing.Point(820, 0)
        Me.innerForm_SetTime2.Mode = SmartXUIBase.SmartUIControlFormBase.RUNMODE.DEVELOPER
        Me.innerForm_SetTime2.Name = "innerForm_SetTime2"
        Me.innerForm_SetTime2.PasswordDialog.AdminPassword = "123"
        Me.innerForm_SetTime2.PasswordDialog.Title = "관리자 비밀번호를 입력하세요"
        Me.innerForm_SetTime2.Size = New System.Drawing.Size(800, 480)
        Me.innerForm_SetTime2.SpecialFunctionClickMode = SmartXUIBase.SmartUIControlFormBase.SpecialFunctionClickModeType.SpecialFunctionClickEvent
        Me.innerForm_SetTime2.SpecialFunctionClickPointSize = 100
        '
        'lb_sunset_calc
        '
        Me.lb_sunset_calc.BackGround = Me.innerForm_SetTime2
        Me.lb_sunset_calc.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_sunset_calc.BorderColor = System.Drawing.Color.Black
        Me.lb_sunset_calc.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.lb_sunset_calc.Font = New System.Drawing.Font("Arial", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lb_sunset_calc.ForeColor = System.Drawing.Color.Gold
        Me.lb_sunset_calc.LineSpacing = 0.0!
        Me.lb_sunset_calc.Location = New System.Drawing.Point(552, 374)
        Me.lb_sunset_calc.Name = "lb_sunset_calc"
        Me.lb_sunset_calc.OverlapOptimize = True
        Me.lb_sunset_calc.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.lb_sunset_calc.Radius = 3
        Me.lb_sunset_calc.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_sunset_calc.Size = New System.Drawing.Size(83, 20)
        Me.lb_sunset_calc.TabIndex = 320
        Me.lb_sunset_calc.Text = "10:20"
        Me.lb_sunset_calc.TextColor = System.Drawing.Color.DarkOrange
        Me.lb_sunset_calc.TextColorDisable = System.Drawing.Color.Gray
        Me.lb_sunset_calc.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.lb_sunset_calc.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.lb_sunset_calc.Wordwrap = False
        '
        'lb_sunrize_calc
        '
        Me.lb_sunrize_calc.BackGround = Me.innerForm_SetTime2
        Me.lb_sunrize_calc.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_sunrize_calc.BorderColor = System.Drawing.Color.Black
        Me.lb_sunrize_calc.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.lb_sunrize_calc.Font = New System.Drawing.Font("Arial", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lb_sunrize_calc.ForeColor = System.Drawing.Color.Gold
        Me.lb_sunrize_calc.LineSpacing = 0.0!
        Me.lb_sunrize_calc.Location = New System.Drawing.Point(374, 374)
        Me.lb_sunrize_calc.Name = "lb_sunrize_calc"
        Me.lb_sunrize_calc.OverlapOptimize = True
        Me.lb_sunrize_calc.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.lb_sunrize_calc.Radius = 3
        Me.lb_sunrize_calc.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_sunrize_calc.Size = New System.Drawing.Size(83, 20)
        Me.lb_sunrize_calc.TabIndex = 319
        Me.lb_sunrize_calc.Text = "10:20"
        Me.lb_sunrize_calc.TextColor = System.Drawing.Color.DarkOrange
        Me.lb_sunrize_calc.TextColorDisable = System.Drawing.Color.Gray
        Me.lb_sunrize_calc.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.lb_sunrize_calc.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.lb_sunrize_calc.Wordwrap = False
        '
        'lb_sunset_time
        '
        Me.lb_sunset_time.BackGround = Me.innerForm_SetTime2
        Me.lb_sunset_time.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_sunset_time.BorderColor = System.Drawing.Color.Black
        Me.lb_sunset_time.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.lb_sunset_time.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lb_sunset_time.ForeColor = System.Drawing.Color.Fuchsia
        Me.lb_sunset_time.LineSpacing = 0.0!
        Me.lb_sunset_time.Location = New System.Drawing.Point(523, 342)
        Me.lb_sunset_time.Name = "lb_sunset_time"
        Me.lb_sunset_time.OverlapOptimize = True
        Me.lb_sunset_time.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.lb_sunset_time.Radius = 3
        Me.lb_sunset_time.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_sunset_time.Size = New System.Drawing.Size(40, 25)
        Me.lb_sunset_time.TabIndex = 318
        Me.lb_sunset_time.Text = "100"
        Me.lb_sunset_time.TextColor = System.Drawing.Color.Red
        Me.lb_sunset_time.TextColorDisable = System.Drawing.Color.Gray
        Me.lb_sunset_time.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.lb_sunset_time.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.lb_sunset_time.Wordwrap = False
        '
        'cb_sunset_BA
        '
        Me.cb_sunset_BA.BackGround = Me.innerForm_SetTime2
        Me.cb_sunset_BA.BackGroundColor = System.Drawing.Color.White
        Me.cb_sunset_BA.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_sunset_BA.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_sunset_BA.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_sunset_BA.CheckBoxSymbolSize = 30
        Me.cb_sunset_BA.Checked = False
        Me.cb_sunset_BA.CheckLineWidth = 3
        Me.cb_sunset_BA.ImageCheckBox = CType(resources.GetObject("cb_sunset_BA.ImageCheckBox"), System.Drawing.Image)
        Me.cb_sunset_BA.ImageUnCheckBox = CType(resources.GetObject("cb_sunset_BA.ImageUnCheckBox"), System.Drawing.Image)
        Me.cb_sunset_BA.Location = New System.Drawing.Point(581, 340)
        Me.cb_sunset_BA.Name = "cb_sunset_BA"
        Me.cb_sunset_BA.OverlapOptimize = True
        Me.cb_sunset_BA.Size = New System.Drawing.Size(30, 29)
        Me.cb_sunset_BA.TabIndex = 317
        Me.cb_sunset_BA.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_sunset_BA.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_sunset_BA.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_sunrize_BA
        '
        Me.cb_sunrize_BA.BackGround = Me.innerForm_SetTime2
        Me.cb_sunrize_BA.BackGroundColor = System.Drawing.Color.White
        Me.cb_sunrize_BA.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_sunrize_BA.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_sunrize_BA.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_sunrize_BA.CheckBoxSymbolSize = 30
        Me.cb_sunrize_BA.Checked = False
        Me.cb_sunrize_BA.CheckLineWidth = 3
        Me.cb_sunrize_BA.ImageCheckBox = CType(resources.GetObject("cb_sunrize_BA.ImageCheckBox"), System.Drawing.Image)
        Me.cb_sunrize_BA.ImageUnCheckBox = CType(resources.GetObject("cb_sunrize_BA.ImageUnCheckBox"), System.Drawing.Image)
        Me.cb_sunrize_BA.Location = New System.Drawing.Point(403, 340)
        Me.cb_sunrize_BA.Name = "cb_sunrize_BA"
        Me.cb_sunrize_BA.OverlapOptimize = True
        Me.cb_sunrize_BA.Size = New System.Drawing.Size(30, 29)
        Me.cb_sunrize_BA.TabIndex = 316
        Me.cb_sunrize_BA.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_sunrize_BA.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_sunrize_BA.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'lb_sunrize_time
        '
        Me.lb_sunrize_time.BackGround = Me.innerForm_SetTime2
        Me.lb_sunrize_time.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_sunrize_time.BorderColor = System.Drawing.Color.Black
        Me.lb_sunrize_time.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.lb_sunrize_time.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lb_sunrize_time.ForeColor = System.Drawing.Color.Fuchsia
        Me.lb_sunrize_time.LineSpacing = 0.0!
        Me.lb_sunrize_time.Location = New System.Drawing.Point(345, 342)
        Me.lb_sunrize_time.Name = "lb_sunrize_time"
        Me.lb_sunrize_time.OverlapOptimize = True
        Me.lb_sunrize_time.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.lb_sunrize_time.Radius = 3
        Me.lb_sunrize_time.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_sunrize_time.Size = New System.Drawing.Size(40, 25)
        Me.lb_sunrize_time.TabIndex = 314
        Me.lb_sunrize_time.Text = "100"
        Me.lb_sunrize_time.TextColor = System.Drawing.Color.Red
        Me.lb_sunrize_time.TextColorDisable = System.Drawing.Color.Gray
        Me.lb_sunrize_time.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.lb_sunrize_time.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.lb_sunrize_time.Wordwrap = False
        '
        'cb_onlyWater_B
        '
        Me.cb_onlyWater_B.BackGround = Me.innerForm_SetTime2
        Me.cb_onlyWater_B.BackGroundColor = System.Drawing.Color.White
        Me.cb_onlyWater_B.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_onlyWater_B.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_onlyWater_B.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_onlyWater_B.CheckBoxSymbolSize = 21
        Me.cb_onlyWater_B.Checked = False
        Me.cb_onlyWater_B.CheckLineWidth = 3
        Me.cb_onlyWater_B.ImageCheckBox = Nothing
        Me.cb_onlyWater_B.ImageUnCheckBox = Nothing
        Me.cb_onlyWater_B.Location = New System.Drawing.Point(744, 246)
        Me.cb_onlyWater_B.Name = "cb_onlyWater_B"
        Me.cb_onlyWater_B.OverlapOptimize = True
        Me.cb_onlyWater_B.Size = New System.Drawing.Size(23, 23)
        Me.cb_onlyWater_B.TabIndex = 313
        Me.cb_onlyWater_B.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_onlyWater_B.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_onlyWater_B.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_onlyWater_A
        '
        Me.cb_onlyWater_A.BackGround = Me.innerForm_SetTime2
        Me.cb_onlyWater_A.BackGroundColor = System.Drawing.Color.White
        Me.cb_onlyWater_A.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_onlyWater_A.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_onlyWater_A.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_onlyWater_A.CheckBoxSymbolSize = 21
        Me.cb_onlyWater_A.Checked = False
        Me.cb_onlyWater_A.CheckLineWidth = 3
        Me.cb_onlyWater_A.ImageCheckBox = Nothing
        Me.cb_onlyWater_A.ImageUnCheckBox = Nothing
        Me.cb_onlyWater_A.Location = New System.Drawing.Point(745, 153)
        Me.cb_onlyWater_A.Name = "cb_onlyWater_A"
        Me.cb_onlyWater_A.OverlapOptimize = True
        Me.cb_onlyWater_A.Size = New System.Drawing.Size(23, 23)
        Me.cb_onlyWater_A.TabIndex = 312
        Me.cb_onlyWater_A.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_onlyWater_A.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_onlyWater_A.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_SupplyCheck_B
        '
        Me.cb_SupplyCheck_B.BackGround = Me.innerForm_SetTime2
        Me.cb_SupplyCheck_B.BackGroundColor = System.Drawing.Color.White
        Me.cb_SupplyCheck_B.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_SupplyCheck_B.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_SupplyCheck_B.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_SupplyCheck_B.CheckBoxSymbolSize = 21
        Me.cb_SupplyCheck_B.Checked = False
        Me.cb_SupplyCheck_B.CheckLineWidth = 3
        Me.cb_SupplyCheck_B.ImageCheckBox = Nothing
        Me.cb_SupplyCheck_B.ImageUnCheckBox = Nothing
        Me.cb_SupplyCheck_B.Location = New System.Drawing.Point(601, 247)
        Me.cb_SupplyCheck_B.Name = "cb_SupplyCheck_B"
        Me.cb_SupplyCheck_B.OverlapOptimize = True
        Me.cb_SupplyCheck_B.Size = New System.Drawing.Size(23, 23)
        Me.cb_SupplyCheck_B.TabIndex = 311
        Me.cb_SupplyCheck_B.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_SupplyCheck_B.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_SupplyCheck_B.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_SupplyCheck_A
        '
        Me.cb_SupplyCheck_A.BackGround = Me.innerForm_SetTime2
        Me.cb_SupplyCheck_A.BackGroundColor = System.Drawing.Color.White
        Me.cb_SupplyCheck_A.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_SupplyCheck_A.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_SupplyCheck_A.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_SupplyCheck_A.CheckBoxSymbolSize = 21
        Me.cb_SupplyCheck_A.Checked = False
        Me.cb_SupplyCheck_A.CheckLineWidth = 3
        Me.cb_SupplyCheck_A.ImageCheckBox = Nothing
        Me.cb_SupplyCheck_A.ImageUnCheckBox = Nothing
        Me.cb_SupplyCheck_A.Location = New System.Drawing.Point(601, 154)
        Me.cb_SupplyCheck_A.Name = "cb_SupplyCheck_A"
        Me.cb_SupplyCheck_A.OverlapOptimize = True
        Me.cb_SupplyCheck_A.Size = New System.Drawing.Size(23, 23)
        Me.cb_SupplyCheck_A.TabIndex = 310
        Me.cb_SupplyCheck_A.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_SupplyCheck_A.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_SupplyCheck_A.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_sunset_check
        '
        Me.cb_sunset_check.BackGround = Me.innerForm_SetTime2
        Me.cb_sunset_check.BackGroundColor = System.Drawing.Color.White
        Me.cb_sunset_check.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_sunset_check.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_sunset_check.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_sunset_check.CheckBoxSymbolSize = 21
        Me.cb_sunset_check.Checked = False
        Me.cb_sunset_check.CheckLineWidth = 3
        Me.cb_sunset_check.ImageCheckBox = Nothing
        Me.cb_sunset_check.ImageUnCheckBox = Nothing
        Me.cb_sunset_check.Location = New System.Drawing.Point(358, 238)
        Me.cb_sunset_check.Name = "cb_sunset_check"
        Me.cb_sunset_check.OverlapOptimize = True
        Me.cb_sunset_check.Size = New System.Drawing.Size(23, 23)
        Me.cb_sunset_check.TabIndex = 309
        Me.cb_sunset_check.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_sunset_check.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_sunset_check.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_sunrize_check
        '
        Me.cb_sunrize_check.BackGround = Me.innerForm_SetTime2
        Me.cb_sunrize_check.BackGroundColor = System.Drawing.Color.White
        Me.cb_sunrize_check.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_sunrize_check.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_sunrize_check.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_sunrize_check.CheckBoxSymbolSize = 21
        Me.cb_sunrize_check.Checked = False
        Me.cb_sunrize_check.CheckLineWidth = 3
        Me.cb_sunrize_check.ImageCheckBox = Nothing
        Me.cb_sunrize_check.ImageUnCheckBox = Nothing
        Me.cb_sunrize_check.Location = New System.Drawing.Point(236, 237)
        Me.cb_sunrize_check.Name = "cb_sunrize_check"
        Me.cb_sunrize_check.OverlapOptimize = True
        Me.cb_sunrize_check.Size = New System.Drawing.Size(23, 23)
        Me.cb_sunrize_check.TabIndex = 308
        Me.cb_sunrize_check.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_sunrize_check.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_sunrize_check.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'btn_Down_2
        '
        Me.btn_Down_2.BackGround = Nothing
        Me.btn_Down_2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_Down_2.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_Down_2.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_Down_2.ButtonImageAutoSize = True
        Me.btn_Down_2.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_Down_2.ButtonText = ""
        Me.btn_Down_2.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_Down_2.GroupID = 0
        Me.btn_Down_2.ImageDisable = Nothing
        Me.btn_Down_2.ImageDown = CType(resources.GetObject("btn_Down_2.ImageDown"), System.Drawing.Image)
        Me.btn_Down_2.ImageUp = CType(resources.GetObject("btn_Down_2.ImageUp"), System.Drawing.Image)
        Me.btn_Down_2.Location = New System.Drawing.Point(560, 415)
        Me.btn_Down_2.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_Down_2.Name = "btn_Down_2"
        Me.btn_Down_2.NestedClickEventPrevent = False
        Me.btn_Down_2.OutlinePixel = 2
        Me.btn_Down_2.OverlapOptimize = True
        Me.btn_Down_2.RepeatInterval = 100
        Me.btn_Down_2.RepeatIntervalAccelerate = Nothing
        Me.btn_Down_2.RoundSize = 10
        Me.btn_Down_2.SafeInterval = 100
        Me.btn_Down_2.Size = New System.Drawing.Size(53, 58)
        Me.btn_Down_2.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.btn_Down_2.TabIndex = 293
        Me.btn_Down_2.Text = Nothing
        Me.btn_Down_2.TextColor = System.Drawing.Color.White
        Me.btn_Down_2.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_Down_2.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_Down_2.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_Down_2.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_Up_2
        '
        Me.btn_Up_2.BackGround = Nothing
        Me.btn_Up_2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_Up_2.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_Up_2.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_Up_2.ButtonImageAutoSize = True
        Me.btn_Up_2.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_Up_2.ButtonText = ""
        Me.btn_Up_2.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_Up_2.GroupID = 0
        Me.btn_Up_2.ImageDisable = Nothing
        Me.btn_Up_2.ImageDown = CType(resources.GetObject("btn_Up_2.ImageDown"), System.Drawing.Image)
        Me.btn_Up_2.ImageUp = CType(resources.GetObject("btn_Up_2.ImageUp"), System.Drawing.Image)
        Me.btn_Up_2.Location = New System.Drawing.Point(505, 415)
        Me.btn_Up_2.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_Up_2.Name = "btn_Up_2"
        Me.btn_Up_2.NestedClickEventPrevent = False
        Me.btn_Up_2.OutlinePixel = 2
        Me.btn_Up_2.OverlapOptimize = True
        Me.btn_Up_2.RepeatInterval = 100
        Me.btn_Up_2.RepeatIntervalAccelerate = Nothing
        Me.btn_Up_2.RoundSize = 10
        Me.btn_Up_2.SafeInterval = 100
        Me.btn_Up_2.Size = New System.Drawing.Size(53, 58)
        Me.btn_Up_2.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.btn_Up_2.TabIndex = 292
        Me.btn_Up_2.Text = Nothing
        Me.btn_Up_2.TextColor = System.Drawing.Color.White
        Me.btn_Up_2.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_Up_2.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_Up_2.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_Up_2.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_Back_2
        '
        Me.btn_Back_2.BackGround = Nothing
        Me.btn_Back_2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_Back_2.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_Back_2.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_Back_2.ButtonImageAutoSize = True
        Me.btn_Back_2.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_Back_2.ButtonText = ""
        Me.btn_Back_2.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_Back_2.GroupID = 0
        Me.btn_Back_2.ImageDisable = Nothing
        Me.btn_Back_2.ImageDown = CType(resources.GetObject("btn_Back_2.ImageDown"), System.Drawing.Image)
        Me.btn_Back_2.ImageUp = CType(resources.GetObject("btn_Back_2.ImageUp"), System.Drawing.Image)
        Me.btn_Back_2.Location = New System.Drawing.Point(709, 415)
        Me.btn_Back_2.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_Back_2.Name = "btn_Back_2"
        Me.btn_Back_2.NestedClickEventPrevent = False
        Me.btn_Back_2.OutlinePixel = 2
        Me.btn_Back_2.OverlapOptimize = True
        Me.btn_Back_2.RepeatInterval = 200
        Me.btn_Back_2.RepeatIntervalAccelerate = Nothing
        Me.btn_Back_2.RoundSize = 10
        Me.btn_Back_2.SafeInterval = 200
        Me.btn_Back_2.Size = New System.Drawing.Size(83, 58)
        Me.btn_Back_2.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_Back_2.TabIndex = 291
        Me.btn_Back_2.Text = Nothing
        Me.btn_Back_2.TextColor = System.Drawing.Color.White
        Me.btn_Back_2.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_Back_2.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_Back_2.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_Back_2.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_Save_2
        '
        Me.btn_Save_2.BackGround = Nothing
        Me.btn_Save_2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_Save_2.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_Save_2.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_Save_2.ButtonImageAutoSize = True
        Me.btn_Save_2.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_Save_2.ButtonText = ""
        Me.btn_Save_2.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_Save_2.GroupID = 0
        Me.btn_Save_2.ImageDisable = Nothing
        Me.btn_Save_2.ImageDown = CType(resources.GetObject("btn_Save_2.ImageDown"), System.Drawing.Image)
        Me.btn_Save_2.ImageUp = CType(resources.GetObject("btn_Save_2.ImageUp"), System.Drawing.Image)
        Me.btn_Save_2.Location = New System.Drawing.Point(637, 415)
        Me.btn_Save_2.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_Save_2.Name = "btn_Save_2"
        Me.btn_Save_2.NestedClickEventPrevent = False
        Me.btn_Save_2.OutlinePixel = 2
        Me.btn_Save_2.OverlapOptimize = True
        Me.btn_Save_2.RepeatInterval = 200
        Me.btn_Save_2.RepeatIntervalAccelerate = Nothing
        Me.btn_Save_2.RoundSize = 10
        Me.btn_Save_2.SafeInterval = 200
        Me.btn_Save_2.Size = New System.Drawing.Size(67, 58)
        Me.btn_Save_2.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_Save_2.TabIndex = 290
        Me.btn_Save_2.Text = Nothing
        Me.btn_Save_2.TextColor = System.Drawing.Color.White
        Me.btn_Save_2.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_Save_2.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_Save_2.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_Save_2.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'cb_supply_AmountControl_2
        '
        Me.cb_supply_AmountControl_2.BackGround = Me.innerForm_SetTime2
        Me.cb_supply_AmountControl_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_AmountControl_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_AmountControl_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_AmountControl_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_AmountControl_2.CheckBoxSymbolSize = 21
        Me.cb_supply_AmountControl_2.Checked = False
        Me.cb_supply_AmountControl_2.CheckLineWidth = 3
        Me.cb_supply_AmountControl_2.ImageCheckBox = Nothing
        Me.cb_supply_AmountControl_2.ImageUnCheckBox = Nothing
        Me.cb_supply_AmountControl_2.Location = New System.Drawing.Point(83, 318)
        Me.cb_supply_AmountControl_2.Name = "cb_supply_AmountControl_2"
        Me.cb_supply_AmountControl_2.OverlapOptimize = True
        Me.cb_supply_AmountControl_2.Size = New System.Drawing.Size(27, 26)
        Me.cb_supply_AmountControl_2.TabIndex = 203
        Me.cb_supply_AmountControl_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_AmountControl_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_AmountControl_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'label_supply_End_Time
        '
        Me.label_supply_End_Time.BackGround = Me.innerForm_SetTime2
        Me.label_supply_End_Time.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_End_Time.BorderColor = System.Drawing.Color.Black
        Me.label_supply_End_Time.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_End_Time.Font = New System.Drawing.Font("Arial", 14.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_End_Time.ForeColor = System.Drawing.Color.Gold
        Me.label_supply_End_Time.LineSpacing = 0.0!
        Me.label_supply_End_Time.Location = New System.Drawing.Point(322, 199)
        Me.label_supply_End_Time.Name = "label_supply_End_Time"
        Me.label_supply_End_Time.OverlapOptimize = True
        Me.label_supply_End_Time.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_End_Time.Radius = 3
        Me.label_supply_End_Time.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_End_Time.Size = New System.Drawing.Size(96, 26)
        Me.label_supply_End_Time.TabIndex = 275
        Me.label_supply_End_Time.Text = "17:30"
        Me.label_supply_End_Time.TextColor = System.Drawing.Color.Red
        Me.label_supply_End_Time.TextColorDisable = System.Drawing.Color.Red
        Me.label_supply_End_Time.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_End_Time.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_End_Time.Wordwrap = False
        '
        'pb_supply_area12_4
        '
        Me.pb_supply_area12_4.BackColor = System.Drawing.Color.Lime
        Me.pb_supply_area12_4.Location = New System.Drawing.Point(97, 238)
        Me.pb_supply_area12_4.Name = "pb_supply_area12_4"
        Me.pb_supply_area12_4.Size = New System.Drawing.Size(12, 20)
        '
        'pb_supply_area11_4
        '
        Me.pb_supply_area11_4.BackColor = System.Drawing.Color.Lime
        Me.pb_supply_area11_4.Location = New System.Drawing.Point(97, 206)
        Me.pb_supply_area11_4.Name = "pb_supply_area11_4"
        Me.pb_supply_area11_4.Size = New System.Drawing.Size(12, 20)
        '
        'pb_supply_area10_4
        '
        Me.pb_supply_area10_4.BackColor = System.Drawing.Color.Lime
        Me.pb_supply_area10_4.Location = New System.Drawing.Point(97, 172)
        Me.pb_supply_area10_4.Name = "pb_supply_area10_4"
        Me.pb_supply_area10_4.Size = New System.Drawing.Size(12, 20)
        '
        'pb_supply_area9_4
        '
        Me.pb_supply_area9_4.BackColor = System.Drawing.Color.Lime
        Me.pb_supply_area9_4.Location = New System.Drawing.Point(97, 141)
        Me.pb_supply_area9_4.Name = "pb_supply_area9_4"
        Me.pb_supply_area9_4.Size = New System.Drawing.Size(12, 20)
        '
        'pb_supply_area8_4
        '
        Me.pb_supply_area8_4.BackColor = System.Drawing.Color.Lime
        Me.pb_supply_area8_4.Location = New System.Drawing.Point(97, 108)
        Me.pb_supply_area8_4.Name = "pb_supply_area8_4"
        Me.pb_supply_area8_4.Size = New System.Drawing.Size(12, 20)
        '
        'pb_supply_area7_4
        '
        Me.pb_supply_area7_4.BackColor = System.Drawing.Color.Lime
        Me.pb_supply_area7_4.Location = New System.Drawing.Point(97, 76)
        Me.pb_supply_area7_4.Name = "pb_supply_area7_4"
        Me.pb_supply_area7_4.Size = New System.Drawing.Size(12, 20)
        '
        'pb_supply_area6_4
        '
        Me.pb_supply_area6_4.BackColor = System.Drawing.Color.Lime
        Me.pb_supply_area6_4.Location = New System.Drawing.Point(11, 238)
        Me.pb_supply_area6_4.Name = "pb_supply_area6_4"
        Me.pb_supply_area6_4.Size = New System.Drawing.Size(12, 20)
        '
        'pb_supply_area5_4
        '
        Me.pb_supply_area5_4.BackColor = System.Drawing.Color.Lime
        Me.pb_supply_area5_4.Location = New System.Drawing.Point(11, 206)
        Me.pb_supply_area5_4.Name = "pb_supply_area5_4"
        Me.pb_supply_area5_4.Size = New System.Drawing.Size(12, 20)
        '
        'pb_supply_area4_4
        '
        Me.pb_supply_area4_4.BackColor = System.Drawing.Color.Lime
        Me.pb_supply_area4_4.Location = New System.Drawing.Point(11, 173)
        Me.pb_supply_area4_4.Name = "pb_supply_area4_4"
        Me.pb_supply_area4_4.Size = New System.Drawing.Size(12, 20)
        '
        'pb_supply_area3_4
        '
        Me.pb_supply_area3_4.BackColor = System.Drawing.Color.Lime
        Me.pb_supply_area3_4.Location = New System.Drawing.Point(11, 141)
        Me.pb_supply_area3_4.Name = "pb_supply_area3_4"
        Me.pb_supply_area3_4.Size = New System.Drawing.Size(12, 20)
        '
        'pb_supply_area2_4
        '
        Me.pb_supply_area2_4.BackColor = System.Drawing.Color.Lime
        Me.pb_supply_area2_4.Location = New System.Drawing.Point(11, 108)
        Me.pb_supply_area2_4.Name = "pb_supply_area2_4"
        Me.pb_supply_area2_4.Size = New System.Drawing.Size(12, 20)
        '
        'pb_supply_area1_4
        '
        Me.pb_supply_area1_4.BackColor = System.Drawing.Color.Lime
        Me.pb_supply_area1_4.Location = New System.Drawing.Point(11, 76)
        Me.pb_supply_area1_4.Name = "pb_supply_area1_4"
        Me.pb_supply_area1_4.Size = New System.Drawing.Size(12, 20)
        '
        'PictureBox2
        '
        Me.PictureBox2.BackColor = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(154, Byte), Integer), CType(CType(6, Byte), Integer))
        Me.PictureBox2.Location = New System.Drawing.Point(122, 273)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(12, 20)
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.Lime
        Me.PictureBox1.Location = New System.Drawing.Point(65, 273)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(12, 20)
        '
        'label_supply_Meter_B
        '
        Me.label_supply_Meter_B.BackGround = Me.innerForm_SetTime2
        Me.label_supply_Meter_B.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Meter_B.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Meter_B.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Meter_B.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Meter_B.ForeColor = System.Drawing.Color.Lime
        Me.label_supply_Meter_B.LineSpacing = 0.0!
        Me.label_supply_Meter_B.Location = New System.Drawing.Point(651, 244)
        Me.label_supply_Meter_B.Name = "label_supply_Meter_B"
        Me.label_supply_Meter_B.OverlapOptimize = True
        Me.label_supply_Meter_B.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Meter_B.Radius = 3
        Me.label_supply_Meter_B.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Meter_B.Size = New System.Drawing.Size(46, 25)
        Me.label_supply_Meter_B.TabIndex = 242
        Me.label_supply_Meter_B.Text = "100"
        Me.label_supply_Meter_B.TextColor = System.Drawing.Color.Lime
        Me.label_supply_Meter_B.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_Meter_B.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Meter_B.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Meter_B.Wordwrap = False
        '
        'label_Sunset_D_4
        '
        Me.label_Sunset_D_4.BackGround = Me.innerForm_SetTime2
        Me.label_Sunset_D_4.BackGroundColor = System.Drawing.Color.White
        Me.label_Sunset_D_4.BorderColor = System.Drawing.Color.Black
        Me.label_Sunset_D_4.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_Sunset_D_4.Font = New System.Drawing.Font("Arial", 13.5!, System.Drawing.FontStyle.Bold)
        Me.label_Sunset_D_4.ForeColor = System.Drawing.Color.White
        Me.label_Sunset_D_4.LineSpacing = 0.0!
        Me.label_Sunset_D_4.Location = New System.Drawing.Point(739, 9)
        Me.label_Sunset_D_4.Name = "label_Sunset_D_4"
        Me.label_Sunset_D_4.OverlapOptimize = True
        Me.label_Sunset_D_4.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_Sunset_D_4.Radius = 3
        Me.label_Sunset_D_4.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Sunset_D_4.Size = New System.Drawing.Size(51, 25)
        Me.label_Sunset_D_4.TabIndex = 106
        Me.label_Sunset_D_4.Text = "18:03"
        Me.label_Sunset_D_4.TextColor = System.Drawing.Color.White
        Me.label_Sunset_D_4.TextColorDisable = System.Drawing.Color.Gray
        Me.label_Sunset_D_4.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_Sunset_D_4.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_Sunset_D_4.Wordwrap = False
        '
        'label_Sunrise_D_4
        '
        Me.label_Sunrise_D_4.BackGround = Me.innerForm_SetTime2
        Me.label_Sunrise_D_4.BackGroundColor = System.Drawing.Color.White
        Me.label_Sunrise_D_4.BorderColor = System.Drawing.Color.Black
        Me.label_Sunrise_D_4.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_Sunrise_D_4.Font = New System.Drawing.Font("Arial", 13.5!, System.Drawing.FontStyle.Bold)
        Me.label_Sunrise_D_4.ForeColor = System.Drawing.Color.White
        Me.label_Sunrise_D_4.LineSpacing = 0.0!
        Me.label_Sunrise_D_4.Location = New System.Drawing.Point(656, 9)
        Me.label_Sunrise_D_4.Name = "label_Sunrise_D_4"
        Me.label_Sunrise_D_4.OverlapOptimize = True
        Me.label_Sunrise_D_4.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_Sunrise_D_4.Radius = 3
        Me.label_Sunrise_D_4.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Sunrise_D_4.Size = New System.Drawing.Size(51, 25)
        Me.label_Sunrise_D_4.TabIndex = 105
        Me.label_Sunrise_D_4.Text = "13:35"
        Me.label_Sunrise_D_4.TextColor = System.Drawing.Color.White
        Me.label_Sunrise_D_4.TextColorDisable = System.Drawing.Color.Gray
        Me.label_Sunrise_D_4.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_Sunrise_D_4.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_Sunrise_D_4.Wordwrap = False
        '
        'label_supply_Meter_A
        '
        Me.label_supply_Meter_A.BackGround = Me.innerForm_SetTime2
        Me.label_supply_Meter_A.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Meter_A.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Meter_A.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Meter_A.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Meter_A.ForeColor = System.Drawing.Color.Lime
        Me.label_supply_Meter_A.LineSpacing = 0.0!
        Me.label_supply_Meter_A.Location = New System.Drawing.Point(651, 153)
        Me.label_supply_Meter_A.Name = "label_supply_Meter_A"
        Me.label_supply_Meter_A.OverlapOptimize = True
        Me.label_supply_Meter_A.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Meter_A.Radius = 3
        Me.label_supply_Meter_A.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Meter_A.Size = New System.Drawing.Size(46, 25)
        Me.label_supply_Meter_A.TabIndex = 229
        Me.label_supply_Meter_A.Text = "100"
        Me.label_supply_Meter_A.TextColor = System.Drawing.Color.Lime
        Me.label_supply_Meter_A.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_Meter_A.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Meter_A.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Meter_A.Wordwrap = False
        '
        'label_Time_D_4
        '
        Me.label_Time_D_4.BackGround = Me.innerForm_SetTime2
        Me.label_Time_D_4.BackGroundColor = System.Drawing.Color.White
        Me.label_Time_D_4.BorderColor = System.Drawing.Color.Black
        Me.label_Time_D_4.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_Time_D_4.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_Time_D_4.ForeColor = System.Drawing.Color.Black
        Me.label_Time_D_4.LineSpacing = 0.0!
        Me.label_Time_D_4.Location = New System.Drawing.Point(439, 9)
        Me.label_Time_D_4.Name = "label_Time_D_4"
        Me.label_Time_D_4.OverlapOptimize = True
        Me.label_Time_D_4.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_Time_D_4.Radius = 3
        Me.label_Time_D_4.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Time_D_4.Size = New System.Drawing.Size(181, 25)
        Me.label_Time_D_4.TabIndex = 104
        Me.label_Time_D_4.Text = "2017. 02. 26 13:35:35"
        Me.label_Time_D_4.TextColor = System.Drawing.Color.Black
        Me.label_Time_D_4.TextColorDisable = System.Drawing.Color.Gray
        Me.label_Time_D_4.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_Time_D_4.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_Time_D_4.Wordwrap = False
        '
        'label_supply_Time
        '
        Me.label_supply_Time.BackGround = Me.innerForm_SetTime2
        Me.label_supply_Time.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Time.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Time.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Time.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Time.ForeColor = System.Drawing.Color.Fuchsia
        Me.label_supply_Time.LineSpacing = 0.0!
        Me.label_supply_Time.Location = New System.Drawing.Point(444, 200)
        Me.label_supply_Time.Name = "label_supply_Time"
        Me.label_supply_Time.OverlapOptimize = True
        Me.label_supply_Time.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Time.Radius = 3
        Me.label_supply_Time.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Time.Size = New System.Drawing.Size(46, 25)
        Me.label_supply_Time.TabIndex = 223
        Me.label_supply_Time.Text = "100"
        Me.label_supply_Time.TextColor = System.Drawing.Color.Red
        Me.label_supply_Time.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_Time.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Time.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Time.Wordwrap = False
        '
        'cb_supply_area1_2
        '
        Me.cb_supply_area1_2.BackGround = Me.innerForm_SetTime2
        Me.cb_supply_area1_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_area1_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_area1_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_area1_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_area1_2.CheckBoxSymbolSize = 18
        Me.cb_supply_area1_2.Checked = False
        Me.cb_supply_area1_2.CheckLineWidth = 3
        Me.cb_supply_area1_2.ImageCheckBox = Nothing
        Me.cb_supply_area1_2.ImageUnCheckBox = Nothing
        Me.cb_supply_area1_2.Location = New System.Drawing.Point(26, 74)
        Me.cb_supply_area1_2.Name = "cb_supply_area1_2"
        Me.cb_supply_area1_2.OverlapOptimize = True
        Me.cb_supply_area1_2.Size = New System.Drawing.Size(40, 23)
        Me.cb_supply_area1_2.TabIndex = 202
        Me.cb_supply_area1_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_area1_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_area1_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_area7_2
        '
        Me.cb_supply_area7_2.BackGround = Me.innerForm_SetTime2
        Me.cb_supply_area7_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_area7_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_area7_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_area7_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_area7_2.CheckBoxSymbolSize = 18
        Me.cb_supply_area7_2.Checked = False
        Me.cb_supply_area7_2.CheckLineWidth = 3
        Me.cb_supply_area7_2.ImageCheckBox = Nothing
        Me.cb_supply_area7_2.ImageUnCheckBox = Nothing
        Me.cb_supply_area7_2.Location = New System.Drawing.Point(112, 74)
        Me.cb_supply_area7_2.Name = "cb_supply_area7_2"
        Me.cb_supply_area7_2.OverlapOptimize = True
        Me.cb_supply_area7_2.Size = New System.Drawing.Size(40, 23)
        Me.cb_supply_area7_2.TabIndex = 203
        Me.cb_supply_area7_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_area7_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_area7_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_area6_2
        '
        Me.cb_supply_area6_2.BackGround = Me.innerForm_SetTime2
        Me.cb_supply_area6_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_area6_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_area6_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_area6_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_area6_2.CheckBoxSymbolSize = 18
        Me.cb_supply_area6_2.Checked = False
        Me.cb_supply_area6_2.CheckLineWidth = 3
        Me.cb_supply_area6_2.ImageCheckBox = Nothing
        Me.cb_supply_area6_2.ImageUnCheckBox = Nothing
        Me.cb_supply_area6_2.Location = New System.Drawing.Point(26, 236)
        Me.cb_supply_area6_2.Name = "cb_supply_area6_2"
        Me.cb_supply_area6_2.OverlapOptimize = True
        Me.cb_supply_area6_2.Size = New System.Drawing.Size(40, 23)
        Me.cb_supply_area6_2.TabIndex = 204
        Me.cb_supply_area6_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_area6_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_area6_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_area10_2
        '
        Me.cb_supply_area10_2.BackGround = Me.innerForm_SetTime2
        Me.cb_supply_area10_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_area10_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_area10_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_area10_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_area10_2.CheckBoxSymbolSize = 18
        Me.cb_supply_area10_2.Checked = False
        Me.cb_supply_area10_2.CheckLineWidth = 3
        Me.cb_supply_area10_2.ImageCheckBox = Nothing
        Me.cb_supply_area10_2.ImageUnCheckBox = Nothing
        Me.cb_supply_area10_2.Location = New System.Drawing.Point(112, 171)
        Me.cb_supply_area10_2.Name = "cb_supply_area10_2"
        Me.cb_supply_area10_2.OverlapOptimize = True
        Me.cb_supply_area10_2.Size = New System.Drawing.Size(40, 23)
        Me.cb_supply_area10_2.TabIndex = 205
        Me.cb_supply_area10_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_area10_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_area10_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_area2_2
        '
        Me.cb_supply_area2_2.BackGround = Me.innerForm_SetTime2
        Me.cb_supply_area2_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_area2_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_area2_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_area2_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_area2_2.CheckBoxSymbolSize = 18
        Me.cb_supply_area2_2.Checked = False
        Me.cb_supply_area2_2.CheckLineWidth = 3
        Me.cb_supply_area2_2.ImageCheckBox = Nothing
        Me.cb_supply_area2_2.ImageUnCheckBox = Nothing
        Me.cb_supply_area2_2.Location = New System.Drawing.Point(26, 106)
        Me.cb_supply_area2_2.Name = "cb_supply_area2_2"
        Me.cb_supply_area2_2.OverlapOptimize = True
        Me.cb_supply_area2_2.Size = New System.Drawing.Size(40, 23)
        Me.cb_supply_area2_2.TabIndex = 206
        Me.cb_supply_area2_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_area2_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_area2_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_area4_2
        '
        Me.cb_supply_area4_2.BackGround = Me.innerForm_SetTime2
        Me.cb_supply_area4_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_area4_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_area4_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_area4_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_area4_2.CheckBoxSymbolSize = 18
        Me.cb_supply_area4_2.Checked = False
        Me.cb_supply_area4_2.CheckLineWidth = 3
        Me.cb_supply_area4_2.ImageCheckBox = Nothing
        Me.cb_supply_area4_2.ImageUnCheckBox = Nothing
        Me.cb_supply_area4_2.Location = New System.Drawing.Point(26, 171)
        Me.cb_supply_area4_2.Name = "cb_supply_area4_2"
        Me.cb_supply_area4_2.OverlapOptimize = True
        Me.cb_supply_area4_2.Size = New System.Drawing.Size(40, 23)
        Me.cb_supply_area4_2.TabIndex = 207
        Me.cb_supply_area4_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_area4_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_area4_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_area8_2
        '
        Me.cb_supply_area8_2.BackGround = Me.innerForm_SetTime2
        Me.cb_supply_area8_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_area8_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_area8_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_area8_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_area8_2.CheckBoxSymbolSize = 18
        Me.cb_supply_area8_2.Checked = False
        Me.cb_supply_area8_2.CheckLineWidth = 3
        Me.cb_supply_area8_2.ImageCheckBox = Nothing
        Me.cb_supply_area8_2.ImageUnCheckBox = Nothing
        Me.cb_supply_area8_2.Location = New System.Drawing.Point(112, 106)
        Me.cb_supply_area8_2.Name = "cb_supply_area8_2"
        Me.cb_supply_area8_2.OverlapOptimize = True
        Me.cb_supply_area8_2.Size = New System.Drawing.Size(40, 23)
        Me.cb_supply_area8_2.TabIndex = 208
        Me.cb_supply_area8_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_area8_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_area8_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_area11_2
        '
        Me.cb_supply_area11_2.BackGround = Me.innerForm_SetTime2
        Me.cb_supply_area11_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_area11_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_area11_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_area11_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_area11_2.CheckBoxSymbolSize = 18
        Me.cb_supply_area11_2.Checked = False
        Me.cb_supply_area11_2.CheckLineWidth = 3
        Me.cb_supply_area11_2.ImageCheckBox = Nothing
        Me.cb_supply_area11_2.ImageUnCheckBox = Nothing
        Me.cb_supply_area11_2.Location = New System.Drawing.Point(112, 204)
        Me.cb_supply_area11_2.Name = "cb_supply_area11_2"
        Me.cb_supply_area11_2.OverlapOptimize = True
        Me.cb_supply_area11_2.Size = New System.Drawing.Size(40, 23)
        Me.cb_supply_area11_2.TabIndex = 209
        Me.cb_supply_area11_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_area11_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_area11_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_area3_2
        '
        Me.cb_supply_area3_2.BackGround = Me.innerForm_SetTime2
        Me.cb_supply_area3_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_area3_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_area3_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_area3_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_area3_2.CheckBoxSymbolSize = 18
        Me.cb_supply_area3_2.Checked = False
        Me.cb_supply_area3_2.CheckLineWidth = 3
        Me.cb_supply_area3_2.ImageCheckBox = Nothing
        Me.cb_supply_area3_2.ImageUnCheckBox = Nothing
        Me.cb_supply_area3_2.Location = New System.Drawing.Point(26, 139)
        Me.cb_supply_area3_2.Name = "cb_supply_area3_2"
        Me.cb_supply_area3_2.OverlapOptimize = True
        Me.cb_supply_area3_2.Size = New System.Drawing.Size(40, 23)
        Me.cb_supply_area3_2.TabIndex = 210
        Me.cb_supply_area3_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_area3_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_area3_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_area5_2
        '
        Me.cb_supply_area5_2.BackGround = Me.innerForm_SetTime2
        Me.cb_supply_area5_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_area5_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_area5_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_area5_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_area5_2.CheckBoxSymbolSize = 18
        Me.cb_supply_area5_2.Checked = False
        Me.cb_supply_area5_2.CheckLineWidth = 3
        Me.cb_supply_area5_2.ImageCheckBox = Nothing
        Me.cb_supply_area5_2.ImageUnCheckBox = Nothing
        Me.cb_supply_area5_2.Location = New System.Drawing.Point(26, 204)
        Me.cb_supply_area5_2.Name = "cb_supply_area5_2"
        Me.cb_supply_area5_2.OverlapOptimize = True
        Me.cb_supply_area5_2.Size = New System.Drawing.Size(40, 23)
        Me.cb_supply_area5_2.TabIndex = 211
        Me.cb_supply_area5_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_area5_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_area5_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'label_supply_Start_Time
        '
        Me.label_supply_Start_Time.BackGround = Me.innerForm_SetTime2
        Me.label_supply_Start_Time.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Start_Time.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Start_Time.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Start_Time.Font = New System.Drawing.Font("Arial", 14.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Start_Time.ForeColor = System.Drawing.Color.Gold
        Me.label_supply_Start_Time.LineSpacing = 0.0!
        Me.label_supply_Start_Time.Location = New System.Drawing.Point(198, 200)
        Me.label_supply_Start_Time.Name = "label_supply_Start_Time"
        Me.label_supply_Start_Time.OverlapOptimize = True
        Me.label_supply_Start_Time.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Start_Time.Radius = 3
        Me.label_supply_Start_Time.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Start_Time.Size = New System.Drawing.Size(96, 25)
        Me.label_supply_Start_Time.TabIndex = 217
        Me.label_supply_Start_Time.Text = "08:00"
        Me.label_supply_Start_Time.TextColor = System.Drawing.Color.Red
        Me.label_supply_Start_Time.TextColorDisable = System.Drawing.Color.Red
        Me.label_supply_Start_Time.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Start_Time.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Start_Time.Wordwrap = False
        '
        'cb_supply_area9_2
        '
        Me.cb_supply_area9_2.BackGround = Me.innerForm_SetTime2
        Me.cb_supply_area9_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_area9_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_area9_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_area9_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_area9_2.CheckBoxSymbolSize = 18
        Me.cb_supply_area9_2.Checked = False
        Me.cb_supply_area9_2.CheckLineWidth = 3
        Me.cb_supply_area9_2.ImageCheckBox = Nothing
        Me.cb_supply_area9_2.ImageUnCheckBox = Nothing
        Me.cb_supply_area9_2.Location = New System.Drawing.Point(112, 139)
        Me.cb_supply_area9_2.Name = "cb_supply_area9_2"
        Me.cb_supply_area9_2.OverlapOptimize = True
        Me.cb_supply_area9_2.Size = New System.Drawing.Size(40, 23)
        Me.cb_supply_area9_2.TabIndex = 212
        Me.cb_supply_area9_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_area9_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_area9_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_area12_2
        '
        Me.cb_supply_area12_2.BackGround = Me.innerForm_SetTime2
        Me.cb_supply_area12_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_area12_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_area12_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_area12_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_area12_2.CheckBoxSymbolSize = 18
        Me.cb_supply_area12_2.Checked = False
        Me.cb_supply_area12_2.CheckLineWidth = 3
        Me.cb_supply_area12_2.ImageCheckBox = Nothing
        Me.cb_supply_area12_2.ImageUnCheckBox = Nothing
        Me.cb_supply_area12_2.Location = New System.Drawing.Point(112, 236)
        Me.cb_supply_area12_2.Name = "cb_supply_area12_2"
        Me.cb_supply_area12_2.OverlapOptimize = True
        Me.cb_supply_area12_2.Size = New System.Drawing.Size(40, 23)
        Me.cb_supply_area12_2.TabIndex = 213
        Me.cb_supply_area12_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_area12_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_area12_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'innerForm_SetTime1
        '
        Me.innerForm_SetTime1.BackGroundFillStyle = SmartXUIBase.SmartUIControlFormBase.BackGroundFillStyles.SolidColor_BackGroundColor
        Me.innerForm_SetTime1.BackImage = CType(resources.GetObject("innerForm_SetTime1.BackImage"), System.Drawing.Image)
        Me.innerForm_SetTime1.CenterLocation = False
        Me.innerForm_SetTime1.Controls.Add(Me.pb_supply_area12_2)
        Me.innerForm_SetTime1.Controls.Add(Me.pb_supply_area11_2)
        Me.innerForm_SetTime1.Controls.Add(Me.pb_supply_area10_2)
        Me.innerForm_SetTime1.Controls.Add(Me.pb_supply_area9_2)
        Me.innerForm_SetTime1.Controls.Add(Me.pb_supply_area8_2)
        Me.innerForm_SetTime1.Controls.Add(Me.pb_supply_area7_2)
        Me.innerForm_SetTime1.Controls.Add(Me.pb_supply_area6_2)
        Me.innerForm_SetTime1.Controls.Add(Me.pb_supply_area5_2)
        Me.innerForm_SetTime1.Controls.Add(Me.pb_supply_area4_2)
        Me.innerForm_SetTime1.Controls.Add(Me.pb_supply_area3_2)
        Me.innerForm_SetTime1.Controls.Add(Me.pb_supply_area2_2)
        Me.innerForm_SetTime1.Controls.Add(Me.pb_supply_area1_2)
        Me.innerForm_SetTime1.Controls.Add(Me.label_Sunset_D_2)
        Me.innerForm_SetTime1.Controls.Add(Me.label_Sunrise_D_2)
        Me.innerForm_SetTime1.Controls.Add(Me.label_Time_D_2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_onlyWater_20_2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_onlyWater_19_2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_onlyWater_18_2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_onlyWater_17_2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_onlyWater_16_2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_onlyWater_15_2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_onlyWater_12_2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_onlyWater_14_2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_onlyWater_11_2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_onlyWater_13_2)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_Amount20_2)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_Amount19_2)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_Amount18_2)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_Amount17_2)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_Amount16_2)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_Amount15_2)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_Amount14_2)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_Amount13_2)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_Amount12_2)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_Amount11_2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_time_area20_2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_time_area19_2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_time_area18_2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_time_area17_2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_time_area16_2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_time_area15_2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_time_area12_2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_time_area14_2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_time_area11_2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_time_area13_2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_onlyWater_20)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_onlyWater_19)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_onlyWater_18)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_onlyWater_17)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_onlyWater_16)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_onlyWater_15)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_onlyWater_12)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_onlyWater_14)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_onlyWater_11)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_onlyWater_13)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_Amount20)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_Amount19)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_stime20)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_stime19)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_Amount18)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_Amount17)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_Amount16)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_Amount15)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_Amount14)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_Amount13)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_Amount12)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_Amount11)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_stime18)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_stime17)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_stime16)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_stime15)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_stime14)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_stime13)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_stime12)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_stime11)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_time_area20)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_time_area19)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_time_area18)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_time_area17)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_time_area16)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_time_area15)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_time_area12)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_time_area14)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_time_area11)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_time_area13)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_onlyWater_10_2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_onlyWater_9_2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_onlyWater_8_2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_onlyWater_7_2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_onlyWater_6_2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_onlyWater_3_2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_onlyWater_5_2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_onlyWater_2_2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_onlyWater_4_2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_onlyWater_1_2)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_Amount10_2)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_Amount9_2)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_Amount8_2)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_Amount7_2)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_Amount6_2)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_Amount5_2)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_Amount4_2)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_Amount3_2)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_Amount2_2)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_Amount1_2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_time_area10_2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_time_area9_2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_time_area8_2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_time_area7_2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_time_area6_2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_time_area3_2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_time_area5_2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_time_area2_2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_time_area4_2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_time_area1_2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_onlyWater_10)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_onlyWater_9)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_onlyWater_8)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_onlyWater_7)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_onlyWater_6)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_onlyWater_3)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_onlyWater_5)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_onlyWater_2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_onlyWater_4)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_onlyWater_1)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_Amount10)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_Amount9)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_Amount8)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_Amount7)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_Amount6)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_Amount5)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_Amount4)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_Amount3)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_Amount2)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_Amount1)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_time_area10)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_time_area9)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_time_area8)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_time_area7)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_time_area6)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_time_area3)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_time_area5)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_time_area2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_time_area4)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_time_area1)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_stime10)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_stime9)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_stime8)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_stime7)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_stime6)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_stime5)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_stime4)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_stime3)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_stime2)
        Me.innerForm_SetTime1.Controls.Add(Me.label_supply_stime1)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_AmountControl)
        Me.innerForm_SetTime1.Controls.Add(Me.SmartPictureBox13)
        Me.innerForm_SetTime1.Controls.Add(Me.SmartPictureBox12)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_area12)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_area11)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_area10)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_area9)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_area8)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_area7)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_area6)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_area5)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_area4)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_area3)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_area2)
        Me.innerForm_SetTime1.Controls.Add(Me.cb_supply_area1)
        Me.innerForm_SetTime1.Controls.Add(Me.btn_Down)
        Me.innerForm_SetTime1.Controls.Add(Me.btn_Up)
        Me.innerForm_SetTime1.Controls.Add(Me.btn_Back)
        Me.innerForm_SetTime1.Controls.Add(Me.btn_Save)
        Me.innerForm_SetTime1.GradationColorBottom = System.Drawing.Color.Gray
        Me.innerForm_SetTime1.GradationColorTop = System.Drawing.Color.White
        Me.innerForm_SetTime1.LCDDirection = SmartXUIBase.SmartUIControlFormBase.LCDDIRECTIONS.HORIZONTAL
        Me.innerForm_SetTime1.LCDSize = SmartXUIBase.SmartUIControlFormBase.LCDRESOLUTION.LCD800X480
        Me.innerForm_SetTime1.Location = New System.Drawing.Point(0, 0)
        Me.innerForm_SetTime1.Mode = SmartXUIBase.SmartUIControlFormBase.RUNMODE.DEVELOPER
        Me.innerForm_SetTime1.Name = "innerForm_SetTime1"
        Me.innerForm_SetTime1.PasswordDialog.AdminPassword = "123"
        Me.innerForm_SetTime1.PasswordDialog.Title = "관리자 비밀번호를 입력하세요"
        Me.innerForm_SetTime1.Size = New System.Drawing.Size(800, 480)
        Me.innerForm_SetTime1.SpecialFunctionClickMode = SmartXUIBase.SmartUIControlFormBase.SpecialFunctionClickModeType.SpecialFunctionClickEvent
        Me.innerForm_SetTime1.SpecialFunctionClickPointSize = 100
        '
        'pb_supply_area12_2
        '
        Me.pb_supply_area12_2.BackColor = System.Drawing.Color.Lime
        Me.pb_supply_area12_2.Location = New System.Drawing.Point(80, 237)
        Me.pb_supply_area12_2.Name = "pb_supply_area12_2"
        Me.pb_supply_area12_2.Size = New System.Drawing.Size(12, 20)
        '
        'pb_supply_area11_2
        '
        Me.pb_supply_area11_2.BackColor = System.Drawing.Color.Lime
        Me.pb_supply_area11_2.Location = New System.Drawing.Point(80, 204)
        Me.pb_supply_area11_2.Name = "pb_supply_area11_2"
        Me.pb_supply_area11_2.Size = New System.Drawing.Size(12, 20)
        '
        'pb_supply_area10_2
        '
        Me.pb_supply_area10_2.BackColor = System.Drawing.Color.Lime
        Me.pb_supply_area10_2.Location = New System.Drawing.Point(80, 171)
        Me.pb_supply_area10_2.Name = "pb_supply_area10_2"
        Me.pb_supply_area10_2.Size = New System.Drawing.Size(12, 20)
        '
        'pb_supply_area9_2
        '
        Me.pb_supply_area9_2.BackColor = System.Drawing.Color.Lime
        Me.pb_supply_area9_2.Location = New System.Drawing.Point(81, 140)
        Me.pb_supply_area9_2.Name = "pb_supply_area9_2"
        Me.pb_supply_area9_2.Size = New System.Drawing.Size(12, 20)
        '
        'pb_supply_area8_2
        '
        Me.pb_supply_area8_2.BackColor = System.Drawing.Color.Lime
        Me.pb_supply_area8_2.Location = New System.Drawing.Point(80, 107)
        Me.pb_supply_area8_2.Name = "pb_supply_area8_2"
        Me.pb_supply_area8_2.Size = New System.Drawing.Size(12, 20)
        '
        'pb_supply_area7_2
        '
        Me.pb_supply_area7_2.BackColor = System.Drawing.Color.Lime
        Me.pb_supply_area7_2.Location = New System.Drawing.Point(80, 75)
        Me.pb_supply_area7_2.Name = "pb_supply_area7_2"
        Me.pb_supply_area7_2.Size = New System.Drawing.Size(12, 20)
        '
        'pb_supply_area6_2
        '
        Me.pb_supply_area6_2.BackColor = System.Drawing.Color.Lime
        Me.pb_supply_area6_2.Location = New System.Drawing.Point(12, 237)
        Me.pb_supply_area6_2.Name = "pb_supply_area6_2"
        Me.pb_supply_area6_2.Size = New System.Drawing.Size(12, 20)
        '
        'pb_supply_area5_2
        '
        Me.pb_supply_area5_2.BackColor = System.Drawing.Color.Lime
        Me.pb_supply_area5_2.Location = New System.Drawing.Point(12, 204)
        Me.pb_supply_area5_2.Name = "pb_supply_area5_2"
        Me.pb_supply_area5_2.Size = New System.Drawing.Size(12, 20)
        '
        'pb_supply_area4_2
        '
        Me.pb_supply_area4_2.BackColor = System.Drawing.Color.Lime
        Me.pb_supply_area4_2.Location = New System.Drawing.Point(12, 171)
        Me.pb_supply_area4_2.Name = "pb_supply_area4_2"
        Me.pb_supply_area4_2.Size = New System.Drawing.Size(12, 20)
        '
        'pb_supply_area3_2
        '
        Me.pb_supply_area3_2.BackColor = System.Drawing.Color.Lime
        Me.pb_supply_area3_2.Location = New System.Drawing.Point(12, 140)
        Me.pb_supply_area3_2.Name = "pb_supply_area3_2"
        Me.pb_supply_area3_2.Size = New System.Drawing.Size(12, 20)
        '
        'pb_supply_area2_2
        '
        Me.pb_supply_area2_2.BackColor = System.Drawing.Color.Lime
        Me.pb_supply_area2_2.Location = New System.Drawing.Point(12, 107)
        Me.pb_supply_area2_2.Name = "pb_supply_area2_2"
        Me.pb_supply_area2_2.Size = New System.Drawing.Size(12, 20)
        '
        'pb_supply_area1_2
        '
        Me.pb_supply_area1_2.BackColor = System.Drawing.Color.Lime
        Me.pb_supply_area1_2.Location = New System.Drawing.Point(12, 75)
        Me.pb_supply_area1_2.Name = "pb_supply_area1_2"
        Me.pb_supply_area1_2.Size = New System.Drawing.Size(12, 20)
        '
        'label_Sunset_D_2
        '
        Me.label_Sunset_D_2.BackGround = Me.innerForm_SetTime1
        Me.label_Sunset_D_2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Sunset_D_2.BorderColor = System.Drawing.Color.Black
        Me.label_Sunset_D_2.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_Sunset_D_2.Font = New System.Drawing.Font("Arial", 13.5!, System.Drawing.FontStyle.Bold)
        Me.label_Sunset_D_2.ForeColor = System.Drawing.Color.White
        Me.label_Sunset_D_2.LineSpacing = 0.0!
        Me.label_Sunset_D_2.Location = New System.Drawing.Point(740, 9)
        Me.label_Sunset_D_2.Name = "label_Sunset_D_2"
        Me.label_Sunset_D_2.OverlapOptimize = True
        Me.label_Sunset_D_2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_Sunset_D_2.Radius = 3
        Me.label_Sunset_D_2.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Sunset_D_2.Size = New System.Drawing.Size(50, 24)
        Me.label_Sunset_D_2.TabIndex = 427
        Me.label_Sunset_D_2.Text = "18:03"
        Me.label_Sunset_D_2.TextColor = System.Drawing.Color.White
        Me.label_Sunset_D_2.TextColorDisable = System.Drawing.Color.Gray
        Me.label_Sunset_D_2.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_Sunset_D_2.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_Sunset_D_2.Wordwrap = False
        '
        'label_Sunrise_D_2
        '
        Me.label_Sunrise_D_2.BackGround = Me.innerForm_SetTime1
        Me.label_Sunrise_D_2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Sunrise_D_2.BorderColor = System.Drawing.Color.Black
        Me.label_Sunrise_D_2.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_Sunrise_D_2.Font = New System.Drawing.Font("Arial", 13.5!, System.Drawing.FontStyle.Bold)
        Me.label_Sunrise_D_2.ForeColor = System.Drawing.Color.White
        Me.label_Sunrise_D_2.LineSpacing = 0.0!
        Me.label_Sunrise_D_2.Location = New System.Drawing.Point(657, 10)
        Me.label_Sunrise_D_2.Name = "label_Sunrise_D_2"
        Me.label_Sunrise_D_2.OverlapOptimize = True
        Me.label_Sunrise_D_2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_Sunrise_D_2.Radius = 3
        Me.label_Sunrise_D_2.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Sunrise_D_2.Size = New System.Drawing.Size(50, 24)
        Me.label_Sunrise_D_2.TabIndex = 426
        Me.label_Sunrise_D_2.Text = "13:35"
        Me.label_Sunrise_D_2.TextColor = System.Drawing.Color.White
        Me.label_Sunrise_D_2.TextColorDisable = System.Drawing.Color.Gray
        Me.label_Sunrise_D_2.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_Sunrise_D_2.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_Sunrise_D_2.Wordwrap = False
        '
        'label_Time_D_2
        '
        Me.label_Time_D_2.BackGround = Me.innerForm_SetTime1
        Me.label_Time_D_2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Time_D_2.BorderColor = System.Drawing.Color.Black
        Me.label_Time_D_2.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_Time_D_2.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_Time_D_2.ForeColor = System.Drawing.Color.Black
        Me.label_Time_D_2.LineSpacing = 0.0!
        Me.label_Time_D_2.Location = New System.Drawing.Point(440, 9)
        Me.label_Time_D_2.Name = "label_Time_D_2"
        Me.label_Time_D_2.OverlapOptimize = True
        Me.label_Time_D_2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_Time_D_2.Radius = 3
        Me.label_Time_D_2.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Time_D_2.Size = New System.Drawing.Size(180, 24)
        Me.label_Time_D_2.TabIndex = 425
        Me.label_Time_D_2.Text = "2017. 02. 26 13:35:35"
        Me.label_Time_D_2.TextColor = System.Drawing.Color.Black
        Me.label_Time_D_2.TextColorDisable = System.Drawing.Color.Gray
        Me.label_Time_D_2.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_Time_D_2.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_Time_D_2.Wordwrap = False
        '
        'cb_onlyWater_20_2
        '
        Me.cb_onlyWater_20_2.BackGround = Me.innerForm_SetTime1
        Me.cb_onlyWater_20_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_onlyWater_20_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_onlyWater_20_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_onlyWater_20_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_onlyWater_20_2.CheckBoxSymbolSize = 21
        Me.cb_onlyWater_20_2.Checked = False
        Me.cb_onlyWater_20_2.CheckLineWidth = 3
        Me.cb_onlyWater_20_2.ImageCheckBox = Nothing
        Me.cb_onlyWater_20_2.ImageUnCheckBox = Nothing
        Me.cb_onlyWater_20_2.Location = New System.Drawing.Point(765, 381)
        Me.cb_onlyWater_20_2.Name = "cb_onlyWater_20_2"
        Me.cb_onlyWater_20_2.OverlapOptimize = True
        Me.cb_onlyWater_20_2.Size = New System.Drawing.Size(25, 25)
        Me.cb_onlyWater_20_2.TabIndex = 424
        Me.cb_onlyWater_20_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_onlyWater_20_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_onlyWater_20_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_onlyWater_19_2
        '
        Me.cb_onlyWater_19_2.BackGround = Me.innerForm_SetTime1
        Me.cb_onlyWater_19_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_onlyWater_19_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_onlyWater_19_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_onlyWater_19_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_onlyWater_19_2.CheckBoxSymbolSize = 21
        Me.cb_onlyWater_19_2.Checked = False
        Me.cb_onlyWater_19_2.CheckLineWidth = 3
        Me.cb_onlyWater_19_2.ImageCheckBox = Nothing
        Me.cb_onlyWater_19_2.ImageUnCheckBox = Nothing
        Me.cb_onlyWater_19_2.Location = New System.Drawing.Point(765, 351)
        Me.cb_onlyWater_19_2.Name = "cb_onlyWater_19_2"
        Me.cb_onlyWater_19_2.OverlapOptimize = True
        Me.cb_onlyWater_19_2.Size = New System.Drawing.Size(25, 25)
        Me.cb_onlyWater_19_2.TabIndex = 423
        Me.cb_onlyWater_19_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_onlyWater_19_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_onlyWater_19_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_onlyWater_18_2
        '
        Me.cb_onlyWater_18_2.BackGround = Me.innerForm_SetTime1
        Me.cb_onlyWater_18_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_onlyWater_18_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_onlyWater_18_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_onlyWater_18_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_onlyWater_18_2.CheckBoxSymbolSize = 21
        Me.cb_onlyWater_18_2.Checked = False
        Me.cb_onlyWater_18_2.CheckLineWidth = 3
        Me.cb_onlyWater_18_2.ImageCheckBox = Nothing
        Me.cb_onlyWater_18_2.ImageUnCheckBox = Nothing
        Me.cb_onlyWater_18_2.Location = New System.Drawing.Point(765, 321)
        Me.cb_onlyWater_18_2.Name = "cb_onlyWater_18_2"
        Me.cb_onlyWater_18_2.OverlapOptimize = True
        Me.cb_onlyWater_18_2.Size = New System.Drawing.Size(25, 25)
        Me.cb_onlyWater_18_2.TabIndex = 422
        Me.cb_onlyWater_18_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_onlyWater_18_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_onlyWater_18_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_onlyWater_17_2
        '
        Me.cb_onlyWater_17_2.BackGround = Me.innerForm_SetTime1
        Me.cb_onlyWater_17_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_onlyWater_17_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_onlyWater_17_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_onlyWater_17_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_onlyWater_17_2.CheckBoxSymbolSize = 21
        Me.cb_onlyWater_17_2.Checked = False
        Me.cb_onlyWater_17_2.CheckLineWidth = 3
        Me.cb_onlyWater_17_2.ImageCheckBox = Nothing
        Me.cb_onlyWater_17_2.ImageUnCheckBox = Nothing
        Me.cb_onlyWater_17_2.Location = New System.Drawing.Point(765, 291)
        Me.cb_onlyWater_17_2.Name = "cb_onlyWater_17_2"
        Me.cb_onlyWater_17_2.OverlapOptimize = True
        Me.cb_onlyWater_17_2.Size = New System.Drawing.Size(25, 25)
        Me.cb_onlyWater_17_2.TabIndex = 421
        Me.cb_onlyWater_17_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_onlyWater_17_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_onlyWater_17_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_onlyWater_16_2
        '
        Me.cb_onlyWater_16_2.BackGround = Me.innerForm_SetTime1
        Me.cb_onlyWater_16_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_onlyWater_16_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_onlyWater_16_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_onlyWater_16_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_onlyWater_16_2.CheckBoxSymbolSize = 21
        Me.cb_onlyWater_16_2.Checked = False
        Me.cb_onlyWater_16_2.CheckLineWidth = 3
        Me.cb_onlyWater_16_2.ImageCheckBox = Nothing
        Me.cb_onlyWater_16_2.ImageUnCheckBox = Nothing
        Me.cb_onlyWater_16_2.Location = New System.Drawing.Point(765, 261)
        Me.cb_onlyWater_16_2.Name = "cb_onlyWater_16_2"
        Me.cb_onlyWater_16_2.OverlapOptimize = True
        Me.cb_onlyWater_16_2.Size = New System.Drawing.Size(25, 25)
        Me.cb_onlyWater_16_2.TabIndex = 420
        Me.cb_onlyWater_16_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_onlyWater_16_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_onlyWater_16_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_onlyWater_15_2
        '
        Me.cb_onlyWater_15_2.BackGround = Me.innerForm_SetTime1
        Me.cb_onlyWater_15_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_onlyWater_15_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_onlyWater_15_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_onlyWater_15_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_onlyWater_15_2.CheckBoxSymbolSize = 21
        Me.cb_onlyWater_15_2.Checked = False
        Me.cb_onlyWater_15_2.CheckLineWidth = 3
        Me.cb_onlyWater_15_2.ImageCheckBox = Nothing
        Me.cb_onlyWater_15_2.ImageUnCheckBox = Nothing
        Me.cb_onlyWater_15_2.Location = New System.Drawing.Point(765, 231)
        Me.cb_onlyWater_15_2.Name = "cb_onlyWater_15_2"
        Me.cb_onlyWater_15_2.OverlapOptimize = True
        Me.cb_onlyWater_15_2.Size = New System.Drawing.Size(25, 25)
        Me.cb_onlyWater_15_2.TabIndex = 419
        Me.cb_onlyWater_15_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_onlyWater_15_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_onlyWater_15_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_onlyWater_12_2
        '
        Me.cb_onlyWater_12_2.BackGround = Me.innerForm_SetTime1
        Me.cb_onlyWater_12_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_onlyWater_12_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_onlyWater_12_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_onlyWater_12_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_onlyWater_12_2.CheckBoxSymbolSize = 21
        Me.cb_onlyWater_12_2.Checked = False
        Me.cb_onlyWater_12_2.CheckLineWidth = 3
        Me.cb_onlyWater_12_2.ImageCheckBox = Nothing
        Me.cb_onlyWater_12_2.ImageUnCheckBox = Nothing
        Me.cb_onlyWater_12_2.Location = New System.Drawing.Point(765, 141)
        Me.cb_onlyWater_12_2.Name = "cb_onlyWater_12_2"
        Me.cb_onlyWater_12_2.OverlapOptimize = True
        Me.cb_onlyWater_12_2.Size = New System.Drawing.Size(25, 25)
        Me.cb_onlyWater_12_2.TabIndex = 418
        Me.cb_onlyWater_12_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_onlyWater_12_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_onlyWater_12_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_onlyWater_14_2
        '
        Me.cb_onlyWater_14_2.BackGround = Me.innerForm_SetTime1
        Me.cb_onlyWater_14_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_onlyWater_14_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_onlyWater_14_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_onlyWater_14_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_onlyWater_14_2.CheckBoxSymbolSize = 21
        Me.cb_onlyWater_14_2.Checked = False
        Me.cb_onlyWater_14_2.CheckLineWidth = 3
        Me.cb_onlyWater_14_2.ImageCheckBox = Nothing
        Me.cb_onlyWater_14_2.ImageUnCheckBox = Nothing
        Me.cb_onlyWater_14_2.Location = New System.Drawing.Point(765, 201)
        Me.cb_onlyWater_14_2.Name = "cb_onlyWater_14_2"
        Me.cb_onlyWater_14_2.OverlapOptimize = True
        Me.cb_onlyWater_14_2.Size = New System.Drawing.Size(25, 25)
        Me.cb_onlyWater_14_2.TabIndex = 417
        Me.cb_onlyWater_14_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_onlyWater_14_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_onlyWater_14_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_onlyWater_11_2
        '
        Me.cb_onlyWater_11_2.BackGround = Me.innerForm_SetTime1
        Me.cb_onlyWater_11_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_onlyWater_11_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_onlyWater_11_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_onlyWater_11_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_onlyWater_11_2.CheckBoxSymbolSize = 21
        Me.cb_onlyWater_11_2.Checked = False
        Me.cb_onlyWater_11_2.CheckLineWidth = 3
        Me.cb_onlyWater_11_2.ImageCheckBox = Nothing
        Me.cb_onlyWater_11_2.ImageUnCheckBox = Nothing
        Me.cb_onlyWater_11_2.Location = New System.Drawing.Point(765, 111)
        Me.cb_onlyWater_11_2.Name = "cb_onlyWater_11_2"
        Me.cb_onlyWater_11_2.OverlapOptimize = True
        Me.cb_onlyWater_11_2.Size = New System.Drawing.Size(25, 25)
        Me.cb_onlyWater_11_2.TabIndex = 416
        Me.cb_onlyWater_11_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_onlyWater_11_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_onlyWater_11_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_onlyWater_13_2
        '
        Me.cb_onlyWater_13_2.BackGround = Me.innerForm_SetTime1
        Me.cb_onlyWater_13_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_onlyWater_13_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_onlyWater_13_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_onlyWater_13_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_onlyWater_13_2.CheckBoxSymbolSize = 21
        Me.cb_onlyWater_13_2.Checked = False
        Me.cb_onlyWater_13_2.CheckLineWidth = 3
        Me.cb_onlyWater_13_2.ImageCheckBox = Nothing
        Me.cb_onlyWater_13_2.ImageUnCheckBox = Nothing
        Me.cb_onlyWater_13_2.Location = New System.Drawing.Point(765, 171)
        Me.cb_onlyWater_13_2.Name = "cb_onlyWater_13_2"
        Me.cb_onlyWater_13_2.OverlapOptimize = True
        Me.cb_onlyWater_13_2.Size = New System.Drawing.Size(25, 25)
        Me.cb_onlyWater_13_2.TabIndex = 415
        Me.cb_onlyWater_13_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_onlyWater_13_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_onlyWater_13_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'label_supply_Amount20_2
        '
        Me.label_supply_Amount20_2.BackGround = Me.innerForm_SetTime1
        Me.label_supply_Amount20_2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount20_2.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Amount20_2.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Amount20_2.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Amount20_2.ForeColor = System.Drawing.Color.Lime
        Me.label_supply_Amount20_2.LineSpacing = 0.0!
        Me.label_supply_Amount20_2.Location = New System.Drawing.Point(716, 381)
        Me.label_supply_Amount20_2.Name = "label_supply_Amount20_2"
        Me.label_supply_Amount20_2.OverlapOptimize = True
        Me.label_supply_Amount20_2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Amount20_2.Radius = 3
        Me.label_supply_Amount20_2.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount20_2.Size = New System.Drawing.Size(43, 25)
        Me.label_supply_Amount20_2.TabIndex = 414
        Me.label_supply_Amount20_2.Text = "100"
        Me.label_supply_Amount20_2.TextColor = System.Drawing.Color.Lime
        Me.label_supply_Amount20_2.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_Amount20_2.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Amount20_2.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Amount20_2.Wordwrap = False
        '
        'label_supply_Amount19_2
        '
        Me.label_supply_Amount19_2.BackGround = Me.innerForm_SetTime1
        Me.label_supply_Amount19_2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount19_2.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Amount19_2.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Amount19_2.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Amount19_2.ForeColor = System.Drawing.Color.Lime
        Me.label_supply_Amount19_2.LineSpacing = 0.0!
        Me.label_supply_Amount19_2.Location = New System.Drawing.Point(716, 351)
        Me.label_supply_Amount19_2.Name = "label_supply_Amount19_2"
        Me.label_supply_Amount19_2.OverlapOptimize = True
        Me.label_supply_Amount19_2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Amount19_2.Radius = 3
        Me.label_supply_Amount19_2.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount19_2.Size = New System.Drawing.Size(43, 25)
        Me.label_supply_Amount19_2.TabIndex = 413
        Me.label_supply_Amount19_2.Text = "100"
        Me.label_supply_Amount19_2.TextColor = System.Drawing.Color.Lime
        Me.label_supply_Amount19_2.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_Amount19_2.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Amount19_2.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Amount19_2.Wordwrap = False
        '
        'label_supply_Amount18_2
        '
        Me.label_supply_Amount18_2.BackGround = Me.innerForm_SetTime1
        Me.label_supply_Amount18_2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount18_2.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Amount18_2.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Amount18_2.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Amount18_2.ForeColor = System.Drawing.Color.Lime
        Me.label_supply_Amount18_2.LineSpacing = 0.0!
        Me.label_supply_Amount18_2.Location = New System.Drawing.Point(716, 321)
        Me.label_supply_Amount18_2.Name = "label_supply_Amount18_2"
        Me.label_supply_Amount18_2.OverlapOptimize = True
        Me.label_supply_Amount18_2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Amount18_2.Radius = 3
        Me.label_supply_Amount18_2.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount18_2.Size = New System.Drawing.Size(43, 25)
        Me.label_supply_Amount18_2.TabIndex = 412
        Me.label_supply_Amount18_2.Text = "100"
        Me.label_supply_Amount18_2.TextColor = System.Drawing.Color.Lime
        Me.label_supply_Amount18_2.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_Amount18_2.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Amount18_2.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Amount18_2.Wordwrap = False
        '
        'label_supply_Amount17_2
        '
        Me.label_supply_Amount17_2.BackGround = Me.innerForm_SetTime1
        Me.label_supply_Amount17_2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount17_2.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Amount17_2.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Amount17_2.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Amount17_2.ForeColor = System.Drawing.Color.Lime
        Me.label_supply_Amount17_2.LineSpacing = 0.0!
        Me.label_supply_Amount17_2.Location = New System.Drawing.Point(716, 291)
        Me.label_supply_Amount17_2.Name = "label_supply_Amount17_2"
        Me.label_supply_Amount17_2.OverlapOptimize = True
        Me.label_supply_Amount17_2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Amount17_2.Radius = 3
        Me.label_supply_Amount17_2.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount17_2.Size = New System.Drawing.Size(43, 25)
        Me.label_supply_Amount17_2.TabIndex = 411
        Me.label_supply_Amount17_2.Text = "100"
        Me.label_supply_Amount17_2.TextColor = System.Drawing.Color.Lime
        Me.label_supply_Amount17_2.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_Amount17_2.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Amount17_2.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Amount17_2.Wordwrap = False
        '
        'label_supply_Amount16_2
        '
        Me.label_supply_Amount16_2.BackGround = Me.innerForm_SetTime1
        Me.label_supply_Amount16_2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount16_2.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Amount16_2.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Amount16_2.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Amount16_2.ForeColor = System.Drawing.Color.Lime
        Me.label_supply_Amount16_2.LineSpacing = 0.0!
        Me.label_supply_Amount16_2.Location = New System.Drawing.Point(716, 261)
        Me.label_supply_Amount16_2.Name = "label_supply_Amount16_2"
        Me.label_supply_Amount16_2.OverlapOptimize = True
        Me.label_supply_Amount16_2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Amount16_2.Radius = 3
        Me.label_supply_Amount16_2.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount16_2.Size = New System.Drawing.Size(43, 25)
        Me.label_supply_Amount16_2.TabIndex = 410
        Me.label_supply_Amount16_2.Text = "100"
        Me.label_supply_Amount16_2.TextColor = System.Drawing.Color.Lime
        Me.label_supply_Amount16_2.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_Amount16_2.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Amount16_2.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Amount16_2.Wordwrap = False
        '
        'label_supply_Amount15_2
        '
        Me.label_supply_Amount15_2.BackGround = Me.innerForm_SetTime1
        Me.label_supply_Amount15_2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount15_2.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Amount15_2.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Amount15_2.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Amount15_2.ForeColor = System.Drawing.Color.Lime
        Me.label_supply_Amount15_2.LineSpacing = 0.0!
        Me.label_supply_Amount15_2.Location = New System.Drawing.Point(716, 231)
        Me.label_supply_Amount15_2.Name = "label_supply_Amount15_2"
        Me.label_supply_Amount15_2.OverlapOptimize = True
        Me.label_supply_Amount15_2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Amount15_2.Radius = 3
        Me.label_supply_Amount15_2.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount15_2.Size = New System.Drawing.Size(43, 25)
        Me.label_supply_Amount15_2.TabIndex = 409
        Me.label_supply_Amount15_2.Text = "100"
        Me.label_supply_Amount15_2.TextColor = System.Drawing.Color.Lime
        Me.label_supply_Amount15_2.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_Amount15_2.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Amount15_2.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Amount15_2.Wordwrap = False
        '
        'label_supply_Amount14_2
        '
        Me.label_supply_Amount14_2.BackGround = Me.innerForm_SetTime1
        Me.label_supply_Amount14_2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount14_2.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Amount14_2.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Amount14_2.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Amount14_2.ForeColor = System.Drawing.Color.Lime
        Me.label_supply_Amount14_2.LineSpacing = 0.0!
        Me.label_supply_Amount14_2.Location = New System.Drawing.Point(716, 201)
        Me.label_supply_Amount14_2.Name = "label_supply_Amount14_2"
        Me.label_supply_Amount14_2.OverlapOptimize = True
        Me.label_supply_Amount14_2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Amount14_2.Radius = 3
        Me.label_supply_Amount14_2.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount14_2.Size = New System.Drawing.Size(43, 25)
        Me.label_supply_Amount14_2.TabIndex = 408
        Me.label_supply_Amount14_2.Text = "100"
        Me.label_supply_Amount14_2.TextColor = System.Drawing.Color.Lime
        Me.label_supply_Amount14_2.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_Amount14_2.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Amount14_2.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Amount14_2.Wordwrap = False
        '
        'label_supply_Amount13_2
        '
        Me.label_supply_Amount13_2.BackGround = Me.innerForm_SetTime1
        Me.label_supply_Amount13_2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount13_2.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Amount13_2.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Amount13_2.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Amount13_2.ForeColor = System.Drawing.Color.Lime
        Me.label_supply_Amount13_2.LineSpacing = 0.0!
        Me.label_supply_Amount13_2.Location = New System.Drawing.Point(716, 171)
        Me.label_supply_Amount13_2.Name = "label_supply_Amount13_2"
        Me.label_supply_Amount13_2.OverlapOptimize = True
        Me.label_supply_Amount13_2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Amount13_2.Radius = 3
        Me.label_supply_Amount13_2.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount13_2.Size = New System.Drawing.Size(43, 25)
        Me.label_supply_Amount13_2.TabIndex = 407
        Me.label_supply_Amount13_2.Text = "100"
        Me.label_supply_Amount13_2.TextColor = System.Drawing.Color.Lime
        Me.label_supply_Amount13_2.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_Amount13_2.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Amount13_2.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Amount13_2.Wordwrap = False
        '
        'label_supply_Amount12_2
        '
        Me.label_supply_Amount12_2.BackGround = Me.innerForm_SetTime1
        Me.label_supply_Amount12_2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount12_2.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Amount12_2.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Amount12_2.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Amount12_2.ForeColor = System.Drawing.Color.Lime
        Me.label_supply_Amount12_2.LineSpacing = 0.0!
        Me.label_supply_Amount12_2.Location = New System.Drawing.Point(716, 141)
        Me.label_supply_Amount12_2.Name = "label_supply_Amount12_2"
        Me.label_supply_Amount12_2.OverlapOptimize = True
        Me.label_supply_Amount12_2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Amount12_2.Radius = 3
        Me.label_supply_Amount12_2.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount12_2.Size = New System.Drawing.Size(43, 25)
        Me.label_supply_Amount12_2.TabIndex = 406
        Me.label_supply_Amount12_2.Text = "100"
        Me.label_supply_Amount12_2.TextColor = System.Drawing.Color.Lime
        Me.label_supply_Amount12_2.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_Amount12_2.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Amount12_2.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Amount12_2.Wordwrap = False
        '
        'label_supply_Amount11_2
        '
        Me.label_supply_Amount11_2.BackGround = Me.innerForm_SetTime1
        Me.label_supply_Amount11_2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount11_2.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Amount11_2.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Amount11_2.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Amount11_2.ForeColor = System.Drawing.Color.Lime
        Me.label_supply_Amount11_2.LineSpacing = 0.0!
        Me.label_supply_Amount11_2.Location = New System.Drawing.Point(716, 111)
        Me.label_supply_Amount11_2.Name = "label_supply_Amount11_2"
        Me.label_supply_Amount11_2.OverlapOptimize = True
        Me.label_supply_Amount11_2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Amount11_2.Radius = 3
        Me.label_supply_Amount11_2.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount11_2.Size = New System.Drawing.Size(43, 25)
        Me.label_supply_Amount11_2.TabIndex = 405
        Me.label_supply_Amount11_2.Text = "100"
        Me.label_supply_Amount11_2.TextColor = System.Drawing.Color.Lime
        Me.label_supply_Amount11_2.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_Amount11_2.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Amount11_2.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Amount11_2.Wordwrap = False
        '
        'cb_supply_time_area20_2
        '
        Me.cb_supply_time_area20_2.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_time_area20_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_time_area20_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_time_area20_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_time_area20_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_time_area20_2.CheckBoxSymbolSize = 21
        Me.cb_supply_time_area20_2.Checked = False
        Me.cb_supply_time_area20_2.CheckLineWidth = 3
        Me.cb_supply_time_area20_2.ImageCheckBox = Nothing
        Me.cb_supply_time_area20_2.ImageUnCheckBox = Nothing
        Me.cb_supply_time_area20_2.Location = New System.Drawing.Point(683, 381)
        Me.cb_supply_time_area20_2.Name = "cb_supply_time_area20_2"
        Me.cb_supply_time_area20_2.OverlapOptimize = True
        Me.cb_supply_time_area20_2.Size = New System.Drawing.Size(25, 25)
        Me.cb_supply_time_area20_2.TabIndex = 404
        Me.cb_supply_time_area20_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_time_area20_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_time_area20_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_time_area19_2
        '
        Me.cb_supply_time_area19_2.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_time_area19_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_time_area19_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_time_area19_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_time_area19_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_time_area19_2.CheckBoxSymbolSize = 21
        Me.cb_supply_time_area19_2.Checked = False
        Me.cb_supply_time_area19_2.CheckLineWidth = 3
        Me.cb_supply_time_area19_2.ImageCheckBox = Nothing
        Me.cb_supply_time_area19_2.ImageUnCheckBox = Nothing
        Me.cb_supply_time_area19_2.Location = New System.Drawing.Point(683, 351)
        Me.cb_supply_time_area19_2.Name = "cb_supply_time_area19_2"
        Me.cb_supply_time_area19_2.OverlapOptimize = True
        Me.cb_supply_time_area19_2.Size = New System.Drawing.Size(25, 25)
        Me.cb_supply_time_area19_2.TabIndex = 403
        Me.cb_supply_time_area19_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_time_area19_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_time_area19_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_time_area18_2
        '
        Me.cb_supply_time_area18_2.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_time_area18_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_time_area18_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_time_area18_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_time_area18_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_time_area18_2.CheckBoxSymbolSize = 21
        Me.cb_supply_time_area18_2.Checked = False
        Me.cb_supply_time_area18_2.CheckLineWidth = 3
        Me.cb_supply_time_area18_2.ImageCheckBox = Nothing
        Me.cb_supply_time_area18_2.ImageUnCheckBox = Nothing
        Me.cb_supply_time_area18_2.Location = New System.Drawing.Point(683, 321)
        Me.cb_supply_time_area18_2.Name = "cb_supply_time_area18_2"
        Me.cb_supply_time_area18_2.OverlapOptimize = True
        Me.cb_supply_time_area18_2.Size = New System.Drawing.Size(25, 25)
        Me.cb_supply_time_area18_2.TabIndex = 402
        Me.cb_supply_time_area18_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_time_area18_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_time_area18_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_time_area17_2
        '
        Me.cb_supply_time_area17_2.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_time_area17_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_time_area17_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_time_area17_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_time_area17_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_time_area17_2.CheckBoxSymbolSize = 21
        Me.cb_supply_time_area17_2.Checked = False
        Me.cb_supply_time_area17_2.CheckLineWidth = 3
        Me.cb_supply_time_area17_2.ImageCheckBox = Nothing
        Me.cb_supply_time_area17_2.ImageUnCheckBox = Nothing
        Me.cb_supply_time_area17_2.Location = New System.Drawing.Point(683, 290)
        Me.cb_supply_time_area17_2.Name = "cb_supply_time_area17_2"
        Me.cb_supply_time_area17_2.OverlapOptimize = True
        Me.cb_supply_time_area17_2.Size = New System.Drawing.Size(25, 25)
        Me.cb_supply_time_area17_2.TabIndex = 401
        Me.cb_supply_time_area17_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_time_area17_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_time_area17_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_time_area16_2
        '
        Me.cb_supply_time_area16_2.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_time_area16_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_time_area16_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_time_area16_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_time_area16_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_time_area16_2.CheckBoxSymbolSize = 21
        Me.cb_supply_time_area16_2.Checked = False
        Me.cb_supply_time_area16_2.CheckLineWidth = 3
        Me.cb_supply_time_area16_2.ImageCheckBox = Nothing
        Me.cb_supply_time_area16_2.ImageUnCheckBox = Nothing
        Me.cb_supply_time_area16_2.Location = New System.Drawing.Point(683, 261)
        Me.cb_supply_time_area16_2.Name = "cb_supply_time_area16_2"
        Me.cb_supply_time_area16_2.OverlapOptimize = True
        Me.cb_supply_time_area16_2.Size = New System.Drawing.Size(25, 25)
        Me.cb_supply_time_area16_2.TabIndex = 400
        Me.cb_supply_time_area16_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_time_area16_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_time_area16_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_time_area15_2
        '
        Me.cb_supply_time_area15_2.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_time_area15_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_time_area15_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_time_area15_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_time_area15_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_time_area15_2.CheckBoxSymbolSize = 21
        Me.cb_supply_time_area15_2.Checked = False
        Me.cb_supply_time_area15_2.CheckLineWidth = 3
        Me.cb_supply_time_area15_2.ImageCheckBox = Nothing
        Me.cb_supply_time_area15_2.ImageUnCheckBox = Nothing
        Me.cb_supply_time_area15_2.Location = New System.Drawing.Point(683, 231)
        Me.cb_supply_time_area15_2.Name = "cb_supply_time_area15_2"
        Me.cb_supply_time_area15_2.OverlapOptimize = True
        Me.cb_supply_time_area15_2.Size = New System.Drawing.Size(25, 25)
        Me.cb_supply_time_area15_2.TabIndex = 399
        Me.cb_supply_time_area15_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_time_area15_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_time_area15_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_time_area12_2
        '
        Me.cb_supply_time_area12_2.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_time_area12_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_time_area12_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_time_area12_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_time_area12_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_time_area12_2.CheckBoxSymbolSize = 21
        Me.cb_supply_time_area12_2.Checked = False
        Me.cb_supply_time_area12_2.CheckLineWidth = 3
        Me.cb_supply_time_area12_2.ImageCheckBox = Nothing
        Me.cb_supply_time_area12_2.ImageUnCheckBox = Nothing
        Me.cb_supply_time_area12_2.Location = New System.Drawing.Point(683, 141)
        Me.cb_supply_time_area12_2.Name = "cb_supply_time_area12_2"
        Me.cb_supply_time_area12_2.OverlapOptimize = True
        Me.cb_supply_time_area12_2.Size = New System.Drawing.Size(25, 25)
        Me.cb_supply_time_area12_2.TabIndex = 398
        Me.cb_supply_time_area12_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_time_area12_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_time_area12_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_time_area14_2
        '
        Me.cb_supply_time_area14_2.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_time_area14_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_time_area14_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_time_area14_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_time_area14_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_time_area14_2.CheckBoxSymbolSize = 21
        Me.cb_supply_time_area14_2.Checked = False
        Me.cb_supply_time_area14_2.CheckLineWidth = 3
        Me.cb_supply_time_area14_2.ImageCheckBox = Nothing
        Me.cb_supply_time_area14_2.ImageUnCheckBox = Nothing
        Me.cb_supply_time_area14_2.Location = New System.Drawing.Point(683, 201)
        Me.cb_supply_time_area14_2.Name = "cb_supply_time_area14_2"
        Me.cb_supply_time_area14_2.OverlapOptimize = True
        Me.cb_supply_time_area14_2.Size = New System.Drawing.Size(25, 25)
        Me.cb_supply_time_area14_2.TabIndex = 397
        Me.cb_supply_time_area14_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_time_area14_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_time_area14_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_time_area11_2
        '
        Me.cb_supply_time_area11_2.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_time_area11_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_time_area11_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_time_area11_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_time_area11_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_time_area11_2.CheckBoxSymbolSize = 21
        Me.cb_supply_time_area11_2.Checked = False
        Me.cb_supply_time_area11_2.CheckLineWidth = 3
        Me.cb_supply_time_area11_2.ImageCheckBox = Nothing
        Me.cb_supply_time_area11_2.ImageUnCheckBox = Nothing
        Me.cb_supply_time_area11_2.Location = New System.Drawing.Point(683, 111)
        Me.cb_supply_time_area11_2.Name = "cb_supply_time_area11_2"
        Me.cb_supply_time_area11_2.OverlapOptimize = True
        Me.cb_supply_time_area11_2.Size = New System.Drawing.Size(25, 25)
        Me.cb_supply_time_area11_2.TabIndex = 396
        Me.cb_supply_time_area11_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_time_area11_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_time_area11_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_time_area13_2
        '
        Me.cb_supply_time_area13_2.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_time_area13_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_time_area13_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_time_area13_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_time_area13_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_time_area13_2.CheckBoxSymbolSize = 21
        Me.cb_supply_time_area13_2.Checked = False
        Me.cb_supply_time_area13_2.CheckLineWidth = 3
        Me.cb_supply_time_area13_2.ImageCheckBox = Nothing
        Me.cb_supply_time_area13_2.ImageUnCheckBox = Nothing
        Me.cb_supply_time_area13_2.Location = New System.Drawing.Point(683, 171)
        Me.cb_supply_time_area13_2.Name = "cb_supply_time_area13_2"
        Me.cb_supply_time_area13_2.OverlapOptimize = True
        Me.cb_supply_time_area13_2.Size = New System.Drawing.Size(25, 25)
        Me.cb_supply_time_area13_2.TabIndex = 395
        Me.cb_supply_time_area13_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_time_area13_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_time_area13_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_onlyWater_20
        '
        Me.cb_onlyWater_20.BackGround = Me.innerForm_SetTime1
        Me.cb_onlyWater_20.BackGroundColor = System.Drawing.Color.White
        Me.cb_onlyWater_20.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_onlyWater_20.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_onlyWater_20.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_onlyWater_20.CheckBoxSymbolSize = 21
        Me.cb_onlyWater_20.Checked = False
        Me.cb_onlyWater_20.CheckLineWidth = 3
        Me.cb_onlyWater_20.ImageCheckBox = Nothing
        Me.cb_onlyWater_20.ImageUnCheckBox = Nothing
        Me.cb_onlyWater_20.Location = New System.Drawing.Point(646, 381)
        Me.cb_onlyWater_20.Name = "cb_onlyWater_20"
        Me.cb_onlyWater_20.OverlapOptimize = True
        Me.cb_onlyWater_20.Size = New System.Drawing.Size(25, 25)
        Me.cb_onlyWater_20.TabIndex = 394
        Me.cb_onlyWater_20.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_onlyWater_20.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_onlyWater_20.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_onlyWater_19
        '
        Me.cb_onlyWater_19.BackGround = Me.innerForm_SetTime1
        Me.cb_onlyWater_19.BackGroundColor = System.Drawing.Color.White
        Me.cb_onlyWater_19.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_onlyWater_19.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_onlyWater_19.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_onlyWater_19.CheckBoxSymbolSize = 21
        Me.cb_onlyWater_19.Checked = False
        Me.cb_onlyWater_19.CheckLineWidth = 3
        Me.cb_onlyWater_19.ImageCheckBox = Nothing
        Me.cb_onlyWater_19.ImageUnCheckBox = Nothing
        Me.cb_onlyWater_19.Location = New System.Drawing.Point(646, 351)
        Me.cb_onlyWater_19.Name = "cb_onlyWater_19"
        Me.cb_onlyWater_19.OverlapOptimize = True
        Me.cb_onlyWater_19.Size = New System.Drawing.Size(25, 25)
        Me.cb_onlyWater_19.TabIndex = 393
        Me.cb_onlyWater_19.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_onlyWater_19.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_onlyWater_19.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_onlyWater_18
        '
        Me.cb_onlyWater_18.BackGround = Me.innerForm_SetTime1
        Me.cb_onlyWater_18.BackGroundColor = System.Drawing.Color.White
        Me.cb_onlyWater_18.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_onlyWater_18.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_onlyWater_18.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_onlyWater_18.CheckBoxSymbolSize = 21
        Me.cb_onlyWater_18.Checked = False
        Me.cb_onlyWater_18.CheckLineWidth = 3
        Me.cb_onlyWater_18.ImageCheckBox = Nothing
        Me.cb_onlyWater_18.ImageUnCheckBox = Nothing
        Me.cb_onlyWater_18.Location = New System.Drawing.Point(646, 321)
        Me.cb_onlyWater_18.Name = "cb_onlyWater_18"
        Me.cb_onlyWater_18.OverlapOptimize = True
        Me.cb_onlyWater_18.Size = New System.Drawing.Size(25, 25)
        Me.cb_onlyWater_18.TabIndex = 392
        Me.cb_onlyWater_18.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_onlyWater_18.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_onlyWater_18.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_onlyWater_17
        '
        Me.cb_onlyWater_17.BackGround = Me.innerForm_SetTime1
        Me.cb_onlyWater_17.BackGroundColor = System.Drawing.Color.White
        Me.cb_onlyWater_17.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_onlyWater_17.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_onlyWater_17.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_onlyWater_17.CheckBoxSymbolSize = 21
        Me.cb_onlyWater_17.Checked = False
        Me.cb_onlyWater_17.CheckLineWidth = 3
        Me.cb_onlyWater_17.ImageCheckBox = Nothing
        Me.cb_onlyWater_17.ImageUnCheckBox = Nothing
        Me.cb_onlyWater_17.Location = New System.Drawing.Point(646, 291)
        Me.cb_onlyWater_17.Name = "cb_onlyWater_17"
        Me.cb_onlyWater_17.OverlapOptimize = True
        Me.cb_onlyWater_17.Size = New System.Drawing.Size(25, 25)
        Me.cb_onlyWater_17.TabIndex = 391
        Me.cb_onlyWater_17.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_onlyWater_17.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_onlyWater_17.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_onlyWater_16
        '
        Me.cb_onlyWater_16.BackGround = Me.innerForm_SetTime1
        Me.cb_onlyWater_16.BackGroundColor = System.Drawing.Color.White
        Me.cb_onlyWater_16.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_onlyWater_16.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_onlyWater_16.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_onlyWater_16.CheckBoxSymbolSize = 21
        Me.cb_onlyWater_16.Checked = False
        Me.cb_onlyWater_16.CheckLineWidth = 3
        Me.cb_onlyWater_16.ImageCheckBox = Nothing
        Me.cb_onlyWater_16.ImageUnCheckBox = Nothing
        Me.cb_onlyWater_16.Location = New System.Drawing.Point(646, 261)
        Me.cb_onlyWater_16.Name = "cb_onlyWater_16"
        Me.cb_onlyWater_16.OverlapOptimize = True
        Me.cb_onlyWater_16.Size = New System.Drawing.Size(25, 25)
        Me.cb_onlyWater_16.TabIndex = 390
        Me.cb_onlyWater_16.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_onlyWater_16.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_onlyWater_16.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_onlyWater_15
        '
        Me.cb_onlyWater_15.BackGround = Me.innerForm_SetTime1
        Me.cb_onlyWater_15.BackGroundColor = System.Drawing.Color.White
        Me.cb_onlyWater_15.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_onlyWater_15.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_onlyWater_15.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_onlyWater_15.CheckBoxSymbolSize = 21
        Me.cb_onlyWater_15.Checked = False
        Me.cb_onlyWater_15.CheckLineWidth = 3
        Me.cb_onlyWater_15.ImageCheckBox = Nothing
        Me.cb_onlyWater_15.ImageUnCheckBox = Nothing
        Me.cb_onlyWater_15.Location = New System.Drawing.Point(646, 231)
        Me.cb_onlyWater_15.Name = "cb_onlyWater_15"
        Me.cb_onlyWater_15.OverlapOptimize = True
        Me.cb_onlyWater_15.Size = New System.Drawing.Size(25, 25)
        Me.cb_onlyWater_15.TabIndex = 389
        Me.cb_onlyWater_15.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_onlyWater_15.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_onlyWater_15.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_onlyWater_12
        '
        Me.cb_onlyWater_12.BackGround = Me.innerForm_SetTime1
        Me.cb_onlyWater_12.BackGroundColor = System.Drawing.Color.White
        Me.cb_onlyWater_12.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_onlyWater_12.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_onlyWater_12.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_onlyWater_12.CheckBoxSymbolSize = 21
        Me.cb_onlyWater_12.Checked = False
        Me.cb_onlyWater_12.CheckLineWidth = 3
        Me.cb_onlyWater_12.ImageCheckBox = Nothing
        Me.cb_onlyWater_12.ImageUnCheckBox = Nothing
        Me.cb_onlyWater_12.Location = New System.Drawing.Point(646, 141)
        Me.cb_onlyWater_12.Name = "cb_onlyWater_12"
        Me.cb_onlyWater_12.OverlapOptimize = True
        Me.cb_onlyWater_12.Size = New System.Drawing.Size(25, 25)
        Me.cb_onlyWater_12.TabIndex = 388
        Me.cb_onlyWater_12.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_onlyWater_12.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_onlyWater_12.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_onlyWater_14
        '
        Me.cb_onlyWater_14.BackGround = Me.innerForm_SetTime1
        Me.cb_onlyWater_14.BackGroundColor = System.Drawing.Color.White
        Me.cb_onlyWater_14.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_onlyWater_14.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_onlyWater_14.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_onlyWater_14.CheckBoxSymbolSize = 21
        Me.cb_onlyWater_14.Checked = False
        Me.cb_onlyWater_14.CheckLineWidth = 3
        Me.cb_onlyWater_14.ImageCheckBox = Nothing
        Me.cb_onlyWater_14.ImageUnCheckBox = Nothing
        Me.cb_onlyWater_14.Location = New System.Drawing.Point(646, 201)
        Me.cb_onlyWater_14.Name = "cb_onlyWater_14"
        Me.cb_onlyWater_14.OverlapOptimize = True
        Me.cb_onlyWater_14.Size = New System.Drawing.Size(25, 25)
        Me.cb_onlyWater_14.TabIndex = 387
        Me.cb_onlyWater_14.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_onlyWater_14.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_onlyWater_14.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_onlyWater_11
        '
        Me.cb_onlyWater_11.BackGround = Me.innerForm_SetTime1
        Me.cb_onlyWater_11.BackGroundColor = System.Drawing.Color.White
        Me.cb_onlyWater_11.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_onlyWater_11.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_onlyWater_11.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_onlyWater_11.CheckBoxSymbolSize = 21
        Me.cb_onlyWater_11.Checked = False
        Me.cb_onlyWater_11.CheckLineWidth = 3
        Me.cb_onlyWater_11.ImageCheckBox = Nothing
        Me.cb_onlyWater_11.ImageUnCheckBox = Nothing
        Me.cb_onlyWater_11.Location = New System.Drawing.Point(646, 111)
        Me.cb_onlyWater_11.Name = "cb_onlyWater_11"
        Me.cb_onlyWater_11.OverlapOptimize = True
        Me.cb_onlyWater_11.Size = New System.Drawing.Size(25, 25)
        Me.cb_onlyWater_11.TabIndex = 386
        Me.cb_onlyWater_11.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_onlyWater_11.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_onlyWater_11.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_onlyWater_13
        '
        Me.cb_onlyWater_13.BackGround = Me.innerForm_SetTime1
        Me.cb_onlyWater_13.BackGroundColor = System.Drawing.Color.White
        Me.cb_onlyWater_13.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_onlyWater_13.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_onlyWater_13.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_onlyWater_13.CheckBoxSymbolSize = 21
        Me.cb_onlyWater_13.Checked = False
        Me.cb_onlyWater_13.CheckLineWidth = 3
        Me.cb_onlyWater_13.ImageCheckBox = Nothing
        Me.cb_onlyWater_13.ImageUnCheckBox = Nothing
        Me.cb_onlyWater_13.Location = New System.Drawing.Point(646, 171)
        Me.cb_onlyWater_13.Name = "cb_onlyWater_13"
        Me.cb_onlyWater_13.OverlapOptimize = True
        Me.cb_onlyWater_13.Size = New System.Drawing.Size(25, 25)
        Me.cb_onlyWater_13.TabIndex = 385
        Me.cb_onlyWater_13.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_onlyWater_13.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_onlyWater_13.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'label_supply_Amount20
        '
        Me.label_supply_Amount20.BackGround = Me.innerForm_SetTime1
        Me.label_supply_Amount20.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount20.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Amount20.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Amount20.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Amount20.ForeColor = System.Drawing.Color.Lime
        Me.label_supply_Amount20.LineSpacing = 0.0!
        Me.label_supply_Amount20.Location = New System.Drawing.Point(597, 381)
        Me.label_supply_Amount20.Name = "label_supply_Amount20"
        Me.label_supply_Amount20.OverlapOptimize = True
        Me.label_supply_Amount20.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Amount20.Radius = 3
        Me.label_supply_Amount20.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount20.Size = New System.Drawing.Size(43, 25)
        Me.label_supply_Amount20.TabIndex = 384
        Me.label_supply_Amount20.Text = "100"
        Me.label_supply_Amount20.TextColor = System.Drawing.Color.Lime
        Me.label_supply_Amount20.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_Amount20.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Amount20.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Amount20.Wordwrap = False
        '
        'label_supply_Amount19
        '
        Me.label_supply_Amount19.BackGround = Me.innerForm_SetTime1
        Me.label_supply_Amount19.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount19.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Amount19.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Amount19.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Amount19.ForeColor = System.Drawing.Color.Lime
        Me.label_supply_Amount19.LineSpacing = 0.0!
        Me.label_supply_Amount19.Location = New System.Drawing.Point(597, 351)
        Me.label_supply_Amount19.Name = "label_supply_Amount19"
        Me.label_supply_Amount19.OverlapOptimize = True
        Me.label_supply_Amount19.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Amount19.Radius = 3
        Me.label_supply_Amount19.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount19.Size = New System.Drawing.Size(43, 25)
        Me.label_supply_Amount19.TabIndex = 383
        Me.label_supply_Amount19.Text = "100"
        Me.label_supply_Amount19.TextColor = System.Drawing.Color.Lime
        Me.label_supply_Amount19.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_Amount19.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Amount19.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Amount19.Wordwrap = False
        '
        'label_supply_stime20
        '
        Me.label_supply_stime20.BackGround = Me.innerForm_SetTime1
        Me.label_supply_stime20.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_stime20.BorderColor = System.Drawing.Color.Black
        Me.label_supply_stime20.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_stime20.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_stime20.ForeColor = System.Drawing.Color.Gold
        Me.label_supply_stime20.LineSpacing = 0.0!
        Me.label_supply_stime20.Location = New System.Drawing.Point(502, 381)
        Me.label_supply_stime20.Name = "label_supply_stime20"
        Me.label_supply_stime20.OverlapOptimize = True
        Me.label_supply_stime20.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_stime20.Radius = 3
        Me.label_supply_stime20.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_stime20.Size = New System.Drawing.Size(51, 25)
        Me.label_supply_stime20.TabIndex = 382
        Me.label_supply_stime20.Text = "10:20"
        Me.label_supply_stime20.TextColor = System.Drawing.Color.Red
        Me.label_supply_stime20.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_stime20.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_stime20.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_stime20.Wordwrap = False
        '
        'label_supply_stime19
        '
        Me.label_supply_stime19.BackGround = Me.innerForm_SetTime1
        Me.label_supply_stime19.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_stime19.BorderColor = System.Drawing.Color.Black
        Me.label_supply_stime19.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_stime19.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_stime19.ForeColor = System.Drawing.Color.Gold
        Me.label_supply_stime19.LineSpacing = 0.0!
        Me.label_supply_stime19.Location = New System.Drawing.Point(502, 351)
        Me.label_supply_stime19.Name = "label_supply_stime19"
        Me.label_supply_stime19.OverlapOptimize = True
        Me.label_supply_stime19.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_stime19.Radius = 3
        Me.label_supply_stime19.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_stime19.Size = New System.Drawing.Size(51, 25)
        Me.label_supply_stime19.TabIndex = 381
        Me.label_supply_stime19.Text = "10:20"
        Me.label_supply_stime19.TextColor = System.Drawing.Color.Red
        Me.label_supply_stime19.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_stime19.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_stime19.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_stime19.Wordwrap = False
        '
        'label_supply_Amount18
        '
        Me.label_supply_Amount18.BackGround = Me.innerForm_SetTime1
        Me.label_supply_Amount18.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount18.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Amount18.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Amount18.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Amount18.ForeColor = System.Drawing.Color.Lime
        Me.label_supply_Amount18.LineSpacing = 0.0!
        Me.label_supply_Amount18.Location = New System.Drawing.Point(597, 321)
        Me.label_supply_Amount18.Name = "label_supply_Amount18"
        Me.label_supply_Amount18.OverlapOptimize = True
        Me.label_supply_Amount18.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Amount18.Radius = 3
        Me.label_supply_Amount18.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount18.Size = New System.Drawing.Size(43, 25)
        Me.label_supply_Amount18.TabIndex = 380
        Me.label_supply_Amount18.Text = "100"
        Me.label_supply_Amount18.TextColor = System.Drawing.Color.Lime
        Me.label_supply_Amount18.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_Amount18.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Amount18.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Amount18.Wordwrap = False
        '
        'label_supply_Amount17
        '
        Me.label_supply_Amount17.BackGround = Me.innerForm_SetTime1
        Me.label_supply_Amount17.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount17.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Amount17.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Amount17.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Amount17.ForeColor = System.Drawing.Color.Lime
        Me.label_supply_Amount17.LineSpacing = 0.0!
        Me.label_supply_Amount17.Location = New System.Drawing.Point(597, 291)
        Me.label_supply_Amount17.Name = "label_supply_Amount17"
        Me.label_supply_Amount17.OverlapOptimize = True
        Me.label_supply_Amount17.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Amount17.Radius = 3
        Me.label_supply_Amount17.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount17.Size = New System.Drawing.Size(43, 25)
        Me.label_supply_Amount17.TabIndex = 379
        Me.label_supply_Amount17.Text = "100"
        Me.label_supply_Amount17.TextColor = System.Drawing.Color.Lime
        Me.label_supply_Amount17.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_Amount17.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Amount17.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Amount17.Wordwrap = False
        '
        'label_supply_Amount16
        '
        Me.label_supply_Amount16.BackGround = Me.innerForm_SetTime1
        Me.label_supply_Amount16.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount16.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Amount16.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Amount16.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Amount16.ForeColor = System.Drawing.Color.Lime
        Me.label_supply_Amount16.LineSpacing = 0.0!
        Me.label_supply_Amount16.Location = New System.Drawing.Point(597, 261)
        Me.label_supply_Amount16.Name = "label_supply_Amount16"
        Me.label_supply_Amount16.OverlapOptimize = True
        Me.label_supply_Amount16.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Amount16.Radius = 3
        Me.label_supply_Amount16.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount16.Size = New System.Drawing.Size(43, 25)
        Me.label_supply_Amount16.TabIndex = 378
        Me.label_supply_Amount16.Text = "100"
        Me.label_supply_Amount16.TextColor = System.Drawing.Color.Lime
        Me.label_supply_Amount16.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_Amount16.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Amount16.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Amount16.Wordwrap = False
        '
        'label_supply_Amount15
        '
        Me.label_supply_Amount15.BackGround = Me.innerForm_SetTime1
        Me.label_supply_Amount15.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount15.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Amount15.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Amount15.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Amount15.ForeColor = System.Drawing.Color.Lime
        Me.label_supply_Amount15.LineSpacing = 0.0!
        Me.label_supply_Amount15.Location = New System.Drawing.Point(597, 231)
        Me.label_supply_Amount15.Name = "label_supply_Amount15"
        Me.label_supply_Amount15.OverlapOptimize = True
        Me.label_supply_Amount15.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Amount15.Radius = 3
        Me.label_supply_Amount15.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount15.Size = New System.Drawing.Size(43, 25)
        Me.label_supply_Amount15.TabIndex = 377
        Me.label_supply_Amount15.Text = "100"
        Me.label_supply_Amount15.TextColor = System.Drawing.Color.Lime
        Me.label_supply_Amount15.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_Amount15.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Amount15.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Amount15.Wordwrap = False
        '
        'label_supply_Amount14
        '
        Me.label_supply_Amount14.BackGround = Me.innerForm_SetTime1
        Me.label_supply_Amount14.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount14.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Amount14.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Amount14.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Amount14.ForeColor = System.Drawing.Color.Lime
        Me.label_supply_Amount14.LineSpacing = 0.0!
        Me.label_supply_Amount14.Location = New System.Drawing.Point(597, 201)
        Me.label_supply_Amount14.Name = "label_supply_Amount14"
        Me.label_supply_Amount14.OverlapOptimize = True
        Me.label_supply_Amount14.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Amount14.Radius = 3
        Me.label_supply_Amount14.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount14.Size = New System.Drawing.Size(43, 25)
        Me.label_supply_Amount14.TabIndex = 376
        Me.label_supply_Amount14.Text = "100"
        Me.label_supply_Amount14.TextColor = System.Drawing.Color.Lime
        Me.label_supply_Amount14.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_Amount14.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Amount14.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Amount14.Wordwrap = False
        '
        'label_supply_Amount13
        '
        Me.label_supply_Amount13.BackGround = Me.innerForm_SetTime1
        Me.label_supply_Amount13.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount13.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Amount13.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Amount13.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Amount13.ForeColor = System.Drawing.Color.Lime
        Me.label_supply_Amount13.LineSpacing = 0.0!
        Me.label_supply_Amount13.Location = New System.Drawing.Point(597, 171)
        Me.label_supply_Amount13.Name = "label_supply_Amount13"
        Me.label_supply_Amount13.OverlapOptimize = True
        Me.label_supply_Amount13.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Amount13.Radius = 3
        Me.label_supply_Amount13.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount13.Size = New System.Drawing.Size(43, 25)
        Me.label_supply_Amount13.TabIndex = 375
        Me.label_supply_Amount13.Text = "100"
        Me.label_supply_Amount13.TextColor = System.Drawing.Color.Lime
        Me.label_supply_Amount13.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_Amount13.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Amount13.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Amount13.Wordwrap = False
        '
        'label_supply_Amount12
        '
        Me.label_supply_Amount12.BackGround = Me.innerForm_SetTime1
        Me.label_supply_Amount12.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount12.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Amount12.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Amount12.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Amount12.ForeColor = System.Drawing.Color.Lime
        Me.label_supply_Amount12.LineSpacing = 0.0!
        Me.label_supply_Amount12.Location = New System.Drawing.Point(597, 141)
        Me.label_supply_Amount12.Name = "label_supply_Amount12"
        Me.label_supply_Amount12.OverlapOptimize = True
        Me.label_supply_Amount12.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Amount12.Radius = 3
        Me.label_supply_Amount12.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount12.Size = New System.Drawing.Size(43, 25)
        Me.label_supply_Amount12.TabIndex = 374
        Me.label_supply_Amount12.Text = "100"
        Me.label_supply_Amount12.TextColor = System.Drawing.Color.Lime
        Me.label_supply_Amount12.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_Amount12.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Amount12.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Amount12.Wordwrap = False
        '
        'label_supply_Amount11
        '
        Me.label_supply_Amount11.BackGround = Me.innerForm_SetTime1
        Me.label_supply_Amount11.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount11.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Amount11.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Amount11.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Amount11.ForeColor = System.Drawing.Color.Lime
        Me.label_supply_Amount11.LineSpacing = 0.0!
        Me.label_supply_Amount11.Location = New System.Drawing.Point(597, 111)
        Me.label_supply_Amount11.Name = "label_supply_Amount11"
        Me.label_supply_Amount11.OverlapOptimize = True
        Me.label_supply_Amount11.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Amount11.Radius = 3
        Me.label_supply_Amount11.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount11.Size = New System.Drawing.Size(43, 25)
        Me.label_supply_Amount11.TabIndex = 373
        Me.label_supply_Amount11.Text = "100"
        Me.label_supply_Amount11.TextColor = System.Drawing.Color.Lime
        Me.label_supply_Amount11.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_Amount11.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Amount11.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Amount11.Wordwrap = False
        '
        'label_supply_stime18
        '
        Me.label_supply_stime18.BackGround = Me.innerForm_SetTime1
        Me.label_supply_stime18.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_stime18.BorderColor = System.Drawing.Color.Black
        Me.label_supply_stime18.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_stime18.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_stime18.ForeColor = System.Drawing.Color.Gold
        Me.label_supply_stime18.LineSpacing = 0.0!
        Me.label_supply_stime18.Location = New System.Drawing.Point(502, 321)
        Me.label_supply_stime18.Name = "label_supply_stime18"
        Me.label_supply_stime18.OverlapOptimize = True
        Me.label_supply_stime18.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_stime18.Radius = 3
        Me.label_supply_stime18.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_stime18.Size = New System.Drawing.Size(51, 25)
        Me.label_supply_stime18.TabIndex = 372
        Me.label_supply_stime18.Text = "10:20"
        Me.label_supply_stime18.TextColor = System.Drawing.Color.Red
        Me.label_supply_stime18.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_stime18.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_stime18.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_stime18.Wordwrap = False
        '
        'label_supply_stime17
        '
        Me.label_supply_stime17.BackGround = Me.innerForm_SetTime1
        Me.label_supply_stime17.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_stime17.BorderColor = System.Drawing.Color.Black
        Me.label_supply_stime17.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_stime17.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_stime17.ForeColor = System.Drawing.Color.Gold
        Me.label_supply_stime17.LineSpacing = 0.0!
        Me.label_supply_stime17.Location = New System.Drawing.Point(502, 291)
        Me.label_supply_stime17.Name = "label_supply_stime17"
        Me.label_supply_stime17.OverlapOptimize = True
        Me.label_supply_stime17.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_stime17.Radius = 3
        Me.label_supply_stime17.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_stime17.Size = New System.Drawing.Size(51, 25)
        Me.label_supply_stime17.TabIndex = 371
        Me.label_supply_stime17.Text = "10:20"
        Me.label_supply_stime17.TextColor = System.Drawing.Color.Red
        Me.label_supply_stime17.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_stime17.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_stime17.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_stime17.Wordwrap = False
        '
        'label_supply_stime16
        '
        Me.label_supply_stime16.BackGround = Me.innerForm_SetTime1
        Me.label_supply_stime16.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_stime16.BorderColor = System.Drawing.Color.Black
        Me.label_supply_stime16.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_stime16.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_stime16.ForeColor = System.Drawing.Color.Gold
        Me.label_supply_stime16.LineSpacing = 0.0!
        Me.label_supply_stime16.Location = New System.Drawing.Point(502, 261)
        Me.label_supply_stime16.Name = "label_supply_stime16"
        Me.label_supply_stime16.OverlapOptimize = True
        Me.label_supply_stime16.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_stime16.Radius = 3
        Me.label_supply_stime16.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_stime16.Size = New System.Drawing.Size(51, 25)
        Me.label_supply_stime16.TabIndex = 370
        Me.label_supply_stime16.Text = "10:20"
        Me.label_supply_stime16.TextColor = System.Drawing.Color.Red
        Me.label_supply_stime16.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_stime16.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_stime16.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_stime16.Wordwrap = False
        '
        'label_supply_stime15
        '
        Me.label_supply_stime15.BackGround = Me.innerForm_SetTime1
        Me.label_supply_stime15.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_stime15.BorderColor = System.Drawing.Color.Black
        Me.label_supply_stime15.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_stime15.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_stime15.ForeColor = System.Drawing.Color.Gold
        Me.label_supply_stime15.LineSpacing = 0.0!
        Me.label_supply_stime15.Location = New System.Drawing.Point(502, 231)
        Me.label_supply_stime15.Name = "label_supply_stime15"
        Me.label_supply_stime15.OverlapOptimize = True
        Me.label_supply_stime15.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_stime15.Radius = 3
        Me.label_supply_stime15.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_stime15.Size = New System.Drawing.Size(51, 25)
        Me.label_supply_stime15.TabIndex = 369
        Me.label_supply_stime15.Text = "10:20"
        Me.label_supply_stime15.TextColor = System.Drawing.Color.Red
        Me.label_supply_stime15.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_stime15.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_stime15.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_stime15.Wordwrap = False
        '
        'label_supply_stime14
        '
        Me.label_supply_stime14.BackGround = Me.innerForm_SetTime1
        Me.label_supply_stime14.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_stime14.BorderColor = System.Drawing.Color.Black
        Me.label_supply_stime14.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_stime14.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_stime14.ForeColor = System.Drawing.Color.Gold
        Me.label_supply_stime14.LineSpacing = 0.0!
        Me.label_supply_stime14.Location = New System.Drawing.Point(502, 201)
        Me.label_supply_stime14.Name = "label_supply_stime14"
        Me.label_supply_stime14.OverlapOptimize = True
        Me.label_supply_stime14.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_stime14.Radius = 3
        Me.label_supply_stime14.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_stime14.Size = New System.Drawing.Size(51, 25)
        Me.label_supply_stime14.TabIndex = 368
        Me.label_supply_stime14.Text = "10:20"
        Me.label_supply_stime14.TextColor = System.Drawing.Color.Red
        Me.label_supply_stime14.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_stime14.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_stime14.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_stime14.Wordwrap = False
        '
        'label_supply_stime13
        '
        Me.label_supply_stime13.BackGround = Me.innerForm_SetTime1
        Me.label_supply_stime13.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_stime13.BorderColor = System.Drawing.Color.Black
        Me.label_supply_stime13.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_stime13.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_stime13.ForeColor = System.Drawing.Color.Gold
        Me.label_supply_stime13.LineSpacing = 0.0!
        Me.label_supply_stime13.Location = New System.Drawing.Point(502, 171)
        Me.label_supply_stime13.Name = "label_supply_stime13"
        Me.label_supply_stime13.OverlapOptimize = True
        Me.label_supply_stime13.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_stime13.Radius = 3
        Me.label_supply_stime13.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_stime13.Size = New System.Drawing.Size(51, 25)
        Me.label_supply_stime13.TabIndex = 367
        Me.label_supply_stime13.Text = "10:20"
        Me.label_supply_stime13.TextColor = System.Drawing.Color.Red
        Me.label_supply_stime13.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_stime13.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_stime13.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_stime13.Wordwrap = False
        '
        'label_supply_stime12
        '
        Me.label_supply_stime12.BackGround = Me.innerForm_SetTime1
        Me.label_supply_stime12.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_stime12.BorderColor = System.Drawing.Color.Black
        Me.label_supply_stime12.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_stime12.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_stime12.ForeColor = System.Drawing.Color.Gold
        Me.label_supply_stime12.LineSpacing = 0.0!
        Me.label_supply_stime12.Location = New System.Drawing.Point(502, 141)
        Me.label_supply_stime12.Name = "label_supply_stime12"
        Me.label_supply_stime12.OverlapOptimize = True
        Me.label_supply_stime12.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_stime12.Radius = 3
        Me.label_supply_stime12.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_stime12.Size = New System.Drawing.Size(51, 25)
        Me.label_supply_stime12.TabIndex = 366
        Me.label_supply_stime12.Text = "10:20"
        Me.label_supply_stime12.TextColor = System.Drawing.Color.Red
        Me.label_supply_stime12.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_stime12.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_stime12.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_stime12.Wordwrap = False
        '
        'label_supply_stime11
        '
        Me.label_supply_stime11.BackGround = Me.innerForm_SetTime1
        Me.label_supply_stime11.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_stime11.BorderColor = System.Drawing.Color.Black
        Me.label_supply_stime11.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_stime11.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_stime11.ForeColor = System.Drawing.Color.Gold
        Me.label_supply_stime11.LineSpacing = 0.0!
        Me.label_supply_stime11.Location = New System.Drawing.Point(502, 111)
        Me.label_supply_stime11.Name = "label_supply_stime11"
        Me.label_supply_stime11.OverlapOptimize = True
        Me.label_supply_stime11.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_stime11.Radius = 3
        Me.label_supply_stime11.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_stime11.Size = New System.Drawing.Size(51, 25)
        Me.label_supply_stime11.TabIndex = 365
        Me.label_supply_stime11.Text = "10:20"
        Me.label_supply_stime11.TextColor = System.Drawing.Color.Red
        Me.label_supply_stime11.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_stime11.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_stime11.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_stime11.Wordwrap = False
        '
        'cb_supply_time_area20
        '
        Me.cb_supply_time_area20.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_time_area20.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_time_area20.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_time_area20.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_time_area20.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_time_area20.CheckBoxSymbolSize = 21
        Me.cb_supply_time_area20.Checked = False
        Me.cb_supply_time_area20.CheckLineWidth = 3
        Me.cb_supply_time_area20.ImageCheckBox = Nothing
        Me.cb_supply_time_area20.ImageUnCheckBox = Nothing
        Me.cb_supply_time_area20.Location = New System.Drawing.Point(564, 381)
        Me.cb_supply_time_area20.Name = "cb_supply_time_area20"
        Me.cb_supply_time_area20.OverlapOptimize = True
        Me.cb_supply_time_area20.Size = New System.Drawing.Size(25, 25)
        Me.cb_supply_time_area20.TabIndex = 364
        Me.cb_supply_time_area20.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_time_area20.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_time_area20.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_time_area19
        '
        Me.cb_supply_time_area19.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_time_area19.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_time_area19.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_time_area19.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_time_area19.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_time_area19.CheckBoxSymbolSize = 21
        Me.cb_supply_time_area19.Checked = False
        Me.cb_supply_time_area19.CheckLineWidth = 3
        Me.cb_supply_time_area19.ImageCheckBox = Nothing
        Me.cb_supply_time_area19.ImageUnCheckBox = Nothing
        Me.cb_supply_time_area19.Location = New System.Drawing.Point(564, 351)
        Me.cb_supply_time_area19.Name = "cb_supply_time_area19"
        Me.cb_supply_time_area19.OverlapOptimize = True
        Me.cb_supply_time_area19.Size = New System.Drawing.Size(25, 25)
        Me.cb_supply_time_area19.TabIndex = 363
        Me.cb_supply_time_area19.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_time_area19.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_time_area19.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_time_area18
        '
        Me.cb_supply_time_area18.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_time_area18.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_time_area18.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_time_area18.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_time_area18.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_time_area18.CheckBoxSymbolSize = 21
        Me.cb_supply_time_area18.Checked = False
        Me.cb_supply_time_area18.CheckLineWidth = 3
        Me.cb_supply_time_area18.ImageCheckBox = Nothing
        Me.cb_supply_time_area18.ImageUnCheckBox = Nothing
        Me.cb_supply_time_area18.Location = New System.Drawing.Point(564, 321)
        Me.cb_supply_time_area18.Name = "cb_supply_time_area18"
        Me.cb_supply_time_area18.OverlapOptimize = True
        Me.cb_supply_time_area18.Size = New System.Drawing.Size(25, 25)
        Me.cb_supply_time_area18.TabIndex = 362
        Me.cb_supply_time_area18.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_time_area18.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_time_area18.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_time_area17
        '
        Me.cb_supply_time_area17.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_time_area17.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_time_area17.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_time_area17.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_time_area17.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_time_area17.CheckBoxSymbolSize = 21
        Me.cb_supply_time_area17.Checked = False
        Me.cb_supply_time_area17.CheckLineWidth = 3
        Me.cb_supply_time_area17.ImageCheckBox = Nothing
        Me.cb_supply_time_area17.ImageUnCheckBox = Nothing
        Me.cb_supply_time_area17.Location = New System.Drawing.Point(564, 290)
        Me.cb_supply_time_area17.Name = "cb_supply_time_area17"
        Me.cb_supply_time_area17.OverlapOptimize = True
        Me.cb_supply_time_area17.Size = New System.Drawing.Size(25, 25)
        Me.cb_supply_time_area17.TabIndex = 361
        Me.cb_supply_time_area17.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_time_area17.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_time_area17.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_time_area16
        '
        Me.cb_supply_time_area16.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_time_area16.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_time_area16.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_time_area16.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_time_area16.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_time_area16.CheckBoxSymbolSize = 21
        Me.cb_supply_time_area16.Checked = False
        Me.cb_supply_time_area16.CheckLineWidth = 3
        Me.cb_supply_time_area16.ImageCheckBox = Nothing
        Me.cb_supply_time_area16.ImageUnCheckBox = Nothing
        Me.cb_supply_time_area16.Location = New System.Drawing.Point(564, 261)
        Me.cb_supply_time_area16.Name = "cb_supply_time_area16"
        Me.cb_supply_time_area16.OverlapOptimize = True
        Me.cb_supply_time_area16.Size = New System.Drawing.Size(25, 25)
        Me.cb_supply_time_area16.TabIndex = 360
        Me.cb_supply_time_area16.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_time_area16.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_time_area16.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_time_area15
        '
        Me.cb_supply_time_area15.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_time_area15.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_time_area15.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_time_area15.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_time_area15.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_time_area15.CheckBoxSymbolSize = 21
        Me.cb_supply_time_area15.Checked = False
        Me.cb_supply_time_area15.CheckLineWidth = 3
        Me.cb_supply_time_area15.ImageCheckBox = Nothing
        Me.cb_supply_time_area15.ImageUnCheckBox = Nothing
        Me.cb_supply_time_area15.Location = New System.Drawing.Point(564, 231)
        Me.cb_supply_time_area15.Name = "cb_supply_time_area15"
        Me.cb_supply_time_area15.OverlapOptimize = True
        Me.cb_supply_time_area15.Size = New System.Drawing.Size(25, 25)
        Me.cb_supply_time_area15.TabIndex = 359
        Me.cb_supply_time_area15.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_time_area15.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_time_area15.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_time_area12
        '
        Me.cb_supply_time_area12.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_time_area12.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_time_area12.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_time_area12.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_time_area12.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_time_area12.CheckBoxSymbolSize = 21
        Me.cb_supply_time_area12.Checked = False
        Me.cb_supply_time_area12.CheckLineWidth = 3
        Me.cb_supply_time_area12.ImageCheckBox = Nothing
        Me.cb_supply_time_area12.ImageUnCheckBox = Nothing
        Me.cb_supply_time_area12.Location = New System.Drawing.Point(564, 141)
        Me.cb_supply_time_area12.Name = "cb_supply_time_area12"
        Me.cb_supply_time_area12.OverlapOptimize = True
        Me.cb_supply_time_area12.Size = New System.Drawing.Size(25, 25)
        Me.cb_supply_time_area12.TabIndex = 358
        Me.cb_supply_time_area12.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_time_area12.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_time_area12.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_time_area14
        '
        Me.cb_supply_time_area14.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_time_area14.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_time_area14.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_time_area14.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_time_area14.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_time_area14.CheckBoxSymbolSize = 21
        Me.cb_supply_time_area14.Checked = False
        Me.cb_supply_time_area14.CheckLineWidth = 3
        Me.cb_supply_time_area14.ImageCheckBox = Nothing
        Me.cb_supply_time_area14.ImageUnCheckBox = Nothing
        Me.cb_supply_time_area14.Location = New System.Drawing.Point(564, 201)
        Me.cb_supply_time_area14.Name = "cb_supply_time_area14"
        Me.cb_supply_time_area14.OverlapOptimize = True
        Me.cb_supply_time_area14.Size = New System.Drawing.Size(25, 25)
        Me.cb_supply_time_area14.TabIndex = 357
        Me.cb_supply_time_area14.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_time_area14.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_time_area14.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_time_area11
        '
        Me.cb_supply_time_area11.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_time_area11.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_time_area11.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_time_area11.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_time_area11.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_time_area11.CheckBoxSymbolSize = 21
        Me.cb_supply_time_area11.Checked = False
        Me.cb_supply_time_area11.CheckLineWidth = 3
        Me.cb_supply_time_area11.ImageCheckBox = Nothing
        Me.cb_supply_time_area11.ImageUnCheckBox = Nothing
        Me.cb_supply_time_area11.Location = New System.Drawing.Point(564, 111)
        Me.cb_supply_time_area11.Name = "cb_supply_time_area11"
        Me.cb_supply_time_area11.OverlapOptimize = True
        Me.cb_supply_time_area11.Size = New System.Drawing.Size(25, 25)
        Me.cb_supply_time_area11.TabIndex = 356
        Me.cb_supply_time_area11.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_time_area11.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_time_area11.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_time_area13
        '
        Me.cb_supply_time_area13.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_time_area13.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_time_area13.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_time_area13.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_time_area13.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_time_area13.CheckBoxSymbolSize = 21
        Me.cb_supply_time_area13.Checked = False
        Me.cb_supply_time_area13.CheckLineWidth = 3
        Me.cb_supply_time_area13.ImageCheckBox = Nothing
        Me.cb_supply_time_area13.ImageUnCheckBox = Nothing
        Me.cb_supply_time_area13.Location = New System.Drawing.Point(564, 171)
        Me.cb_supply_time_area13.Name = "cb_supply_time_area13"
        Me.cb_supply_time_area13.OverlapOptimize = True
        Me.cb_supply_time_area13.Size = New System.Drawing.Size(25, 25)
        Me.cb_supply_time_area13.TabIndex = 355
        Me.cb_supply_time_area13.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_time_area13.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_time_area13.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_onlyWater_10_2
        '
        Me.cb_onlyWater_10_2.BackGround = Me.innerForm_SetTime1
        Me.cb_onlyWater_10_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_onlyWater_10_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_onlyWater_10_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_onlyWater_10_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_onlyWater_10_2.CheckBoxSymbolSize = 21
        Me.cb_onlyWater_10_2.Checked = False
        Me.cb_onlyWater_10_2.CheckLineWidth = 3
        Me.cb_onlyWater_10_2.ImageCheckBox = Nothing
        Me.cb_onlyWater_10_2.ImageUnCheckBox = Nothing
        Me.cb_onlyWater_10_2.Location = New System.Drawing.Point(440, 381)
        Me.cb_onlyWater_10_2.Name = "cb_onlyWater_10_2"
        Me.cb_onlyWater_10_2.OverlapOptimize = True
        Me.cb_onlyWater_10_2.Size = New System.Drawing.Size(25, 25)
        Me.cb_onlyWater_10_2.TabIndex = 354
        Me.cb_onlyWater_10_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_onlyWater_10_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_onlyWater_10_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_onlyWater_9_2
        '
        Me.cb_onlyWater_9_2.BackGround = Me.innerForm_SetTime1
        Me.cb_onlyWater_9_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_onlyWater_9_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_onlyWater_9_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_onlyWater_9_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_onlyWater_9_2.CheckBoxSymbolSize = 21
        Me.cb_onlyWater_9_2.Checked = False
        Me.cb_onlyWater_9_2.CheckLineWidth = 3
        Me.cb_onlyWater_9_2.ImageCheckBox = Nothing
        Me.cb_onlyWater_9_2.ImageUnCheckBox = Nothing
        Me.cb_onlyWater_9_2.Location = New System.Drawing.Point(440, 351)
        Me.cb_onlyWater_9_2.Name = "cb_onlyWater_9_2"
        Me.cb_onlyWater_9_2.OverlapOptimize = True
        Me.cb_onlyWater_9_2.Size = New System.Drawing.Size(25, 25)
        Me.cb_onlyWater_9_2.TabIndex = 353
        Me.cb_onlyWater_9_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_onlyWater_9_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_onlyWater_9_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_onlyWater_8_2
        '
        Me.cb_onlyWater_8_2.BackGround = Me.innerForm_SetTime1
        Me.cb_onlyWater_8_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_onlyWater_8_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_onlyWater_8_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_onlyWater_8_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_onlyWater_8_2.CheckBoxSymbolSize = 21
        Me.cb_onlyWater_8_2.Checked = False
        Me.cb_onlyWater_8_2.CheckLineWidth = 3
        Me.cb_onlyWater_8_2.ImageCheckBox = Nothing
        Me.cb_onlyWater_8_2.ImageUnCheckBox = Nothing
        Me.cb_onlyWater_8_2.Location = New System.Drawing.Point(440, 321)
        Me.cb_onlyWater_8_2.Name = "cb_onlyWater_8_2"
        Me.cb_onlyWater_8_2.OverlapOptimize = True
        Me.cb_onlyWater_8_2.Size = New System.Drawing.Size(25, 25)
        Me.cb_onlyWater_8_2.TabIndex = 352
        Me.cb_onlyWater_8_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_onlyWater_8_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_onlyWater_8_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_onlyWater_7_2
        '
        Me.cb_onlyWater_7_2.BackGround = Me.innerForm_SetTime1
        Me.cb_onlyWater_7_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_onlyWater_7_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_onlyWater_7_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_onlyWater_7_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_onlyWater_7_2.CheckBoxSymbolSize = 21
        Me.cb_onlyWater_7_2.Checked = False
        Me.cb_onlyWater_7_2.CheckLineWidth = 3
        Me.cb_onlyWater_7_2.ImageCheckBox = Nothing
        Me.cb_onlyWater_7_2.ImageUnCheckBox = Nothing
        Me.cb_onlyWater_7_2.Location = New System.Drawing.Point(440, 291)
        Me.cb_onlyWater_7_2.Name = "cb_onlyWater_7_2"
        Me.cb_onlyWater_7_2.OverlapOptimize = True
        Me.cb_onlyWater_7_2.Size = New System.Drawing.Size(25, 25)
        Me.cb_onlyWater_7_2.TabIndex = 351
        Me.cb_onlyWater_7_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_onlyWater_7_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_onlyWater_7_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_onlyWater_6_2
        '
        Me.cb_onlyWater_6_2.BackGround = Me.innerForm_SetTime1
        Me.cb_onlyWater_6_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_onlyWater_6_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_onlyWater_6_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_onlyWater_6_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_onlyWater_6_2.CheckBoxSymbolSize = 21
        Me.cb_onlyWater_6_2.Checked = False
        Me.cb_onlyWater_6_2.CheckLineWidth = 3
        Me.cb_onlyWater_6_2.ImageCheckBox = Nothing
        Me.cb_onlyWater_6_2.ImageUnCheckBox = Nothing
        Me.cb_onlyWater_6_2.Location = New System.Drawing.Point(440, 261)
        Me.cb_onlyWater_6_2.Name = "cb_onlyWater_6_2"
        Me.cb_onlyWater_6_2.OverlapOptimize = True
        Me.cb_onlyWater_6_2.Size = New System.Drawing.Size(25, 25)
        Me.cb_onlyWater_6_2.TabIndex = 350
        Me.cb_onlyWater_6_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_onlyWater_6_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_onlyWater_6_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_onlyWater_3_2
        '
        Me.cb_onlyWater_3_2.BackGround = Me.innerForm_SetTime1
        Me.cb_onlyWater_3_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_onlyWater_3_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_onlyWater_3_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_onlyWater_3_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_onlyWater_3_2.CheckBoxSymbolSize = 21
        Me.cb_onlyWater_3_2.Checked = False
        Me.cb_onlyWater_3_2.CheckLineWidth = 3
        Me.cb_onlyWater_3_2.ImageCheckBox = Nothing
        Me.cb_onlyWater_3_2.ImageUnCheckBox = Nothing
        Me.cb_onlyWater_3_2.Location = New System.Drawing.Point(440, 171)
        Me.cb_onlyWater_3_2.Name = "cb_onlyWater_3_2"
        Me.cb_onlyWater_3_2.OverlapOptimize = True
        Me.cb_onlyWater_3_2.Size = New System.Drawing.Size(25, 25)
        Me.cb_onlyWater_3_2.TabIndex = 349
        Me.cb_onlyWater_3_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_onlyWater_3_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_onlyWater_3_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_onlyWater_5_2
        '
        Me.cb_onlyWater_5_2.BackGround = Me.innerForm_SetTime1
        Me.cb_onlyWater_5_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_onlyWater_5_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_onlyWater_5_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_onlyWater_5_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_onlyWater_5_2.CheckBoxSymbolSize = 21
        Me.cb_onlyWater_5_2.Checked = False
        Me.cb_onlyWater_5_2.CheckLineWidth = 3
        Me.cb_onlyWater_5_2.ImageCheckBox = Nothing
        Me.cb_onlyWater_5_2.ImageUnCheckBox = Nothing
        Me.cb_onlyWater_5_2.Location = New System.Drawing.Point(440, 231)
        Me.cb_onlyWater_5_2.Name = "cb_onlyWater_5_2"
        Me.cb_onlyWater_5_2.OverlapOptimize = True
        Me.cb_onlyWater_5_2.Size = New System.Drawing.Size(25, 25)
        Me.cb_onlyWater_5_2.TabIndex = 348
        Me.cb_onlyWater_5_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_onlyWater_5_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_onlyWater_5_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_onlyWater_2_2
        '
        Me.cb_onlyWater_2_2.BackGround = Me.innerForm_SetTime1
        Me.cb_onlyWater_2_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_onlyWater_2_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_onlyWater_2_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_onlyWater_2_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_onlyWater_2_2.CheckBoxSymbolSize = 21
        Me.cb_onlyWater_2_2.Checked = False
        Me.cb_onlyWater_2_2.CheckLineWidth = 3
        Me.cb_onlyWater_2_2.ImageCheckBox = Nothing
        Me.cb_onlyWater_2_2.ImageUnCheckBox = Nothing
        Me.cb_onlyWater_2_2.Location = New System.Drawing.Point(440, 141)
        Me.cb_onlyWater_2_2.Name = "cb_onlyWater_2_2"
        Me.cb_onlyWater_2_2.OverlapOptimize = True
        Me.cb_onlyWater_2_2.Size = New System.Drawing.Size(25, 25)
        Me.cb_onlyWater_2_2.TabIndex = 347
        Me.cb_onlyWater_2_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_onlyWater_2_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_onlyWater_2_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_onlyWater_4_2
        '
        Me.cb_onlyWater_4_2.BackGround = Me.innerForm_SetTime1
        Me.cb_onlyWater_4_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_onlyWater_4_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_onlyWater_4_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_onlyWater_4_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_onlyWater_4_2.CheckBoxSymbolSize = 21
        Me.cb_onlyWater_4_2.Checked = False
        Me.cb_onlyWater_4_2.CheckLineWidth = 3
        Me.cb_onlyWater_4_2.ImageCheckBox = Nothing
        Me.cb_onlyWater_4_2.ImageUnCheckBox = Nothing
        Me.cb_onlyWater_4_2.Location = New System.Drawing.Point(440, 201)
        Me.cb_onlyWater_4_2.Name = "cb_onlyWater_4_2"
        Me.cb_onlyWater_4_2.OverlapOptimize = True
        Me.cb_onlyWater_4_2.Size = New System.Drawing.Size(25, 25)
        Me.cb_onlyWater_4_2.TabIndex = 346
        Me.cb_onlyWater_4_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_onlyWater_4_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_onlyWater_4_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_onlyWater_1_2
        '
        Me.cb_onlyWater_1_2.BackGround = Me.innerForm_SetTime1
        Me.cb_onlyWater_1_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_onlyWater_1_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_onlyWater_1_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_onlyWater_1_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_onlyWater_1_2.CheckBoxSymbolSize = 21
        Me.cb_onlyWater_1_2.Checked = False
        Me.cb_onlyWater_1_2.CheckLineWidth = 3
        Me.cb_onlyWater_1_2.ImageCheckBox = Nothing
        Me.cb_onlyWater_1_2.ImageUnCheckBox = Nothing
        Me.cb_onlyWater_1_2.Location = New System.Drawing.Point(440, 111)
        Me.cb_onlyWater_1_2.Name = "cb_onlyWater_1_2"
        Me.cb_onlyWater_1_2.OverlapOptimize = True
        Me.cb_onlyWater_1_2.Size = New System.Drawing.Size(25, 25)
        Me.cb_onlyWater_1_2.TabIndex = 345
        Me.cb_onlyWater_1_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_onlyWater_1_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_onlyWater_1_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'label_supply_Amount10_2
        '
        Me.label_supply_Amount10_2.BackGround = Me.innerForm_SetTime1
        Me.label_supply_Amount10_2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount10_2.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Amount10_2.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Amount10_2.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Amount10_2.ForeColor = System.Drawing.Color.Lime
        Me.label_supply_Amount10_2.LineSpacing = 0.0!
        Me.label_supply_Amount10_2.Location = New System.Drawing.Point(390, 381)
        Me.label_supply_Amount10_2.Name = "label_supply_Amount10_2"
        Me.label_supply_Amount10_2.OverlapOptimize = True
        Me.label_supply_Amount10_2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Amount10_2.Radius = 3
        Me.label_supply_Amount10_2.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount10_2.Size = New System.Drawing.Size(43, 25)
        Me.label_supply_Amount10_2.TabIndex = 344
        Me.label_supply_Amount10_2.Text = "100"
        Me.label_supply_Amount10_2.TextColor = System.Drawing.Color.Lime
        Me.label_supply_Amount10_2.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_Amount10_2.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Amount10_2.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Amount10_2.Wordwrap = False
        '
        'label_supply_Amount9_2
        '
        Me.label_supply_Amount9_2.BackGround = Me.innerForm_SetTime1
        Me.label_supply_Amount9_2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount9_2.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Amount9_2.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Amount9_2.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Amount9_2.ForeColor = System.Drawing.Color.Lime
        Me.label_supply_Amount9_2.LineSpacing = 0.0!
        Me.label_supply_Amount9_2.Location = New System.Drawing.Point(390, 351)
        Me.label_supply_Amount9_2.Name = "label_supply_Amount9_2"
        Me.label_supply_Amount9_2.OverlapOptimize = True
        Me.label_supply_Amount9_2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Amount9_2.Radius = 3
        Me.label_supply_Amount9_2.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount9_2.Size = New System.Drawing.Size(43, 25)
        Me.label_supply_Amount9_2.TabIndex = 343
        Me.label_supply_Amount9_2.Text = "100"
        Me.label_supply_Amount9_2.TextColor = System.Drawing.Color.Lime
        Me.label_supply_Amount9_2.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_Amount9_2.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Amount9_2.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Amount9_2.Wordwrap = False
        '
        'label_supply_Amount8_2
        '
        Me.label_supply_Amount8_2.BackGround = Me.innerForm_SetTime1
        Me.label_supply_Amount8_2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount8_2.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Amount8_2.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Amount8_2.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Amount8_2.ForeColor = System.Drawing.Color.Lime
        Me.label_supply_Amount8_2.LineSpacing = 0.0!
        Me.label_supply_Amount8_2.Location = New System.Drawing.Point(390, 321)
        Me.label_supply_Amount8_2.Name = "label_supply_Amount8_2"
        Me.label_supply_Amount8_2.OverlapOptimize = True
        Me.label_supply_Amount8_2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Amount8_2.Radius = 3
        Me.label_supply_Amount8_2.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount8_2.Size = New System.Drawing.Size(43, 25)
        Me.label_supply_Amount8_2.TabIndex = 342
        Me.label_supply_Amount8_2.Text = "100"
        Me.label_supply_Amount8_2.TextColor = System.Drawing.Color.Lime
        Me.label_supply_Amount8_2.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_Amount8_2.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Amount8_2.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Amount8_2.Wordwrap = False
        '
        'label_supply_Amount7_2
        '
        Me.label_supply_Amount7_2.BackGround = Me.innerForm_SetTime1
        Me.label_supply_Amount7_2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount7_2.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Amount7_2.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Amount7_2.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Amount7_2.ForeColor = System.Drawing.Color.Lime
        Me.label_supply_Amount7_2.LineSpacing = 0.0!
        Me.label_supply_Amount7_2.Location = New System.Drawing.Point(390, 291)
        Me.label_supply_Amount7_2.Name = "label_supply_Amount7_2"
        Me.label_supply_Amount7_2.OverlapOptimize = True
        Me.label_supply_Amount7_2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Amount7_2.Radius = 3
        Me.label_supply_Amount7_2.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount7_2.Size = New System.Drawing.Size(43, 25)
        Me.label_supply_Amount7_2.TabIndex = 341
        Me.label_supply_Amount7_2.Text = "100"
        Me.label_supply_Amount7_2.TextColor = System.Drawing.Color.Lime
        Me.label_supply_Amount7_2.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_Amount7_2.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Amount7_2.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Amount7_2.Wordwrap = False
        '
        'label_supply_Amount6_2
        '
        Me.label_supply_Amount6_2.BackGround = Me.innerForm_SetTime1
        Me.label_supply_Amount6_2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount6_2.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Amount6_2.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Amount6_2.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Amount6_2.ForeColor = System.Drawing.Color.Lime
        Me.label_supply_Amount6_2.LineSpacing = 0.0!
        Me.label_supply_Amount6_2.Location = New System.Drawing.Point(390, 261)
        Me.label_supply_Amount6_2.Name = "label_supply_Amount6_2"
        Me.label_supply_Amount6_2.OverlapOptimize = True
        Me.label_supply_Amount6_2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Amount6_2.Radius = 3
        Me.label_supply_Amount6_2.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount6_2.Size = New System.Drawing.Size(43, 25)
        Me.label_supply_Amount6_2.TabIndex = 340
        Me.label_supply_Amount6_2.Text = "100"
        Me.label_supply_Amount6_2.TextColor = System.Drawing.Color.Lime
        Me.label_supply_Amount6_2.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_Amount6_2.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Amount6_2.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Amount6_2.Wordwrap = False
        '
        'label_supply_Amount5_2
        '
        Me.label_supply_Amount5_2.BackGround = Me.innerForm_SetTime1
        Me.label_supply_Amount5_2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount5_2.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Amount5_2.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Amount5_2.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Amount5_2.ForeColor = System.Drawing.Color.Lime
        Me.label_supply_Amount5_2.LineSpacing = 0.0!
        Me.label_supply_Amount5_2.Location = New System.Drawing.Point(390, 231)
        Me.label_supply_Amount5_2.Name = "label_supply_Amount5_2"
        Me.label_supply_Amount5_2.OverlapOptimize = True
        Me.label_supply_Amount5_2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Amount5_2.Radius = 3
        Me.label_supply_Amount5_2.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount5_2.Size = New System.Drawing.Size(43, 25)
        Me.label_supply_Amount5_2.TabIndex = 339
        Me.label_supply_Amount5_2.Text = "100"
        Me.label_supply_Amount5_2.TextColor = System.Drawing.Color.Lime
        Me.label_supply_Amount5_2.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_Amount5_2.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Amount5_2.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Amount5_2.Wordwrap = False
        '
        'label_supply_Amount4_2
        '
        Me.label_supply_Amount4_2.BackGround = Me.innerForm_SetTime1
        Me.label_supply_Amount4_2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount4_2.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Amount4_2.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Amount4_2.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Amount4_2.ForeColor = System.Drawing.Color.Lime
        Me.label_supply_Amount4_2.LineSpacing = 0.0!
        Me.label_supply_Amount4_2.Location = New System.Drawing.Point(390, 201)
        Me.label_supply_Amount4_2.Name = "label_supply_Amount4_2"
        Me.label_supply_Amount4_2.OverlapOptimize = True
        Me.label_supply_Amount4_2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Amount4_2.Radius = 3
        Me.label_supply_Amount4_2.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount4_2.Size = New System.Drawing.Size(43, 25)
        Me.label_supply_Amount4_2.TabIndex = 338
        Me.label_supply_Amount4_2.Text = "100"
        Me.label_supply_Amount4_2.TextColor = System.Drawing.Color.Lime
        Me.label_supply_Amount4_2.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_Amount4_2.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Amount4_2.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Amount4_2.Wordwrap = False
        '
        'label_supply_Amount3_2
        '
        Me.label_supply_Amount3_2.BackGround = Me.innerForm_SetTime1
        Me.label_supply_Amount3_2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount3_2.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Amount3_2.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Amount3_2.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Amount3_2.ForeColor = System.Drawing.Color.Lime
        Me.label_supply_Amount3_2.LineSpacing = 0.0!
        Me.label_supply_Amount3_2.Location = New System.Drawing.Point(390, 171)
        Me.label_supply_Amount3_2.Name = "label_supply_Amount3_2"
        Me.label_supply_Amount3_2.OverlapOptimize = True
        Me.label_supply_Amount3_2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Amount3_2.Radius = 3
        Me.label_supply_Amount3_2.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount3_2.Size = New System.Drawing.Size(43, 25)
        Me.label_supply_Amount3_2.TabIndex = 337
        Me.label_supply_Amount3_2.Text = "100"
        Me.label_supply_Amount3_2.TextColor = System.Drawing.Color.Lime
        Me.label_supply_Amount3_2.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_Amount3_2.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Amount3_2.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Amount3_2.Wordwrap = False
        '
        'label_supply_Amount2_2
        '
        Me.label_supply_Amount2_2.BackGround = Me.innerForm_SetTime1
        Me.label_supply_Amount2_2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount2_2.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Amount2_2.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Amount2_2.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Amount2_2.ForeColor = System.Drawing.Color.Lime
        Me.label_supply_Amount2_2.LineSpacing = 0.0!
        Me.label_supply_Amount2_2.Location = New System.Drawing.Point(390, 141)
        Me.label_supply_Amount2_2.Name = "label_supply_Amount2_2"
        Me.label_supply_Amount2_2.OverlapOptimize = True
        Me.label_supply_Amount2_2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Amount2_2.Radius = 3
        Me.label_supply_Amount2_2.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount2_2.Size = New System.Drawing.Size(43, 25)
        Me.label_supply_Amount2_2.TabIndex = 336
        Me.label_supply_Amount2_2.Text = "100"
        Me.label_supply_Amount2_2.TextColor = System.Drawing.Color.Lime
        Me.label_supply_Amount2_2.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_Amount2_2.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Amount2_2.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Amount2_2.Wordwrap = False
        '
        'label_supply_Amount1_2
        '
        Me.label_supply_Amount1_2.BackGround = Me.innerForm_SetTime1
        Me.label_supply_Amount1_2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount1_2.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Amount1_2.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Amount1_2.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Amount1_2.ForeColor = System.Drawing.Color.Lime
        Me.label_supply_Amount1_2.LineSpacing = 0.0!
        Me.label_supply_Amount1_2.Location = New System.Drawing.Point(390, 111)
        Me.label_supply_Amount1_2.Name = "label_supply_Amount1_2"
        Me.label_supply_Amount1_2.OverlapOptimize = True
        Me.label_supply_Amount1_2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Amount1_2.Radius = 3
        Me.label_supply_Amount1_2.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount1_2.Size = New System.Drawing.Size(43, 25)
        Me.label_supply_Amount1_2.TabIndex = 335
        Me.label_supply_Amount1_2.Text = "100"
        Me.label_supply_Amount1_2.TextColor = System.Drawing.Color.Lime
        Me.label_supply_Amount1_2.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_Amount1_2.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Amount1_2.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Amount1_2.Wordwrap = False
        '
        'cb_supply_time_area10_2
        '
        Me.cb_supply_time_area10_2.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_time_area10_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_time_area10_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_time_area10_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_time_area10_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_time_area10_2.CheckBoxSymbolSize = 21
        Me.cb_supply_time_area10_2.Checked = False
        Me.cb_supply_time_area10_2.CheckLineWidth = 3
        Me.cb_supply_time_area10_2.ImageCheckBox = Nothing
        Me.cb_supply_time_area10_2.ImageUnCheckBox = Nothing
        Me.cb_supply_time_area10_2.Location = New System.Drawing.Point(356, 381)
        Me.cb_supply_time_area10_2.Name = "cb_supply_time_area10_2"
        Me.cb_supply_time_area10_2.OverlapOptimize = True
        Me.cb_supply_time_area10_2.Size = New System.Drawing.Size(25, 25)
        Me.cb_supply_time_area10_2.TabIndex = 334
        Me.cb_supply_time_area10_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_time_area10_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_time_area10_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_time_area9_2
        '
        Me.cb_supply_time_area9_2.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_time_area9_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_time_area9_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_time_area9_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_time_area9_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_time_area9_2.CheckBoxSymbolSize = 21
        Me.cb_supply_time_area9_2.Checked = False
        Me.cb_supply_time_area9_2.CheckLineWidth = 3
        Me.cb_supply_time_area9_2.ImageCheckBox = Nothing
        Me.cb_supply_time_area9_2.ImageUnCheckBox = Nothing
        Me.cb_supply_time_area9_2.Location = New System.Drawing.Point(356, 351)
        Me.cb_supply_time_area9_2.Name = "cb_supply_time_area9_2"
        Me.cb_supply_time_area9_2.OverlapOptimize = True
        Me.cb_supply_time_area9_2.Size = New System.Drawing.Size(25, 25)
        Me.cb_supply_time_area9_2.TabIndex = 333
        Me.cb_supply_time_area9_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_time_area9_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_time_area9_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_time_area8_2
        '
        Me.cb_supply_time_area8_2.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_time_area8_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_time_area8_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_time_area8_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_time_area8_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_time_area8_2.CheckBoxSymbolSize = 21
        Me.cb_supply_time_area8_2.Checked = False
        Me.cb_supply_time_area8_2.CheckLineWidth = 3
        Me.cb_supply_time_area8_2.ImageCheckBox = Nothing
        Me.cb_supply_time_area8_2.ImageUnCheckBox = Nothing
        Me.cb_supply_time_area8_2.Location = New System.Drawing.Point(356, 321)
        Me.cb_supply_time_area8_2.Name = "cb_supply_time_area8_2"
        Me.cb_supply_time_area8_2.OverlapOptimize = True
        Me.cb_supply_time_area8_2.Size = New System.Drawing.Size(25, 25)
        Me.cb_supply_time_area8_2.TabIndex = 332
        Me.cb_supply_time_area8_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_time_area8_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_time_area8_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_time_area7_2
        '
        Me.cb_supply_time_area7_2.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_time_area7_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_time_area7_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_time_area7_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_time_area7_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_time_area7_2.CheckBoxSymbolSize = 21
        Me.cb_supply_time_area7_2.Checked = False
        Me.cb_supply_time_area7_2.CheckLineWidth = 3
        Me.cb_supply_time_area7_2.ImageCheckBox = Nothing
        Me.cb_supply_time_area7_2.ImageUnCheckBox = Nothing
        Me.cb_supply_time_area7_2.Location = New System.Drawing.Point(356, 291)
        Me.cb_supply_time_area7_2.Name = "cb_supply_time_area7_2"
        Me.cb_supply_time_area7_2.OverlapOptimize = True
        Me.cb_supply_time_area7_2.Size = New System.Drawing.Size(25, 25)
        Me.cb_supply_time_area7_2.TabIndex = 331
        Me.cb_supply_time_area7_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_time_area7_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_time_area7_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_time_area6_2
        '
        Me.cb_supply_time_area6_2.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_time_area6_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_time_area6_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_time_area6_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_time_area6_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_time_area6_2.CheckBoxSymbolSize = 21
        Me.cb_supply_time_area6_2.Checked = False
        Me.cb_supply_time_area6_2.CheckLineWidth = 3
        Me.cb_supply_time_area6_2.ImageCheckBox = Nothing
        Me.cb_supply_time_area6_2.ImageUnCheckBox = Nothing
        Me.cb_supply_time_area6_2.Location = New System.Drawing.Point(356, 261)
        Me.cb_supply_time_area6_2.Name = "cb_supply_time_area6_2"
        Me.cb_supply_time_area6_2.OverlapOptimize = True
        Me.cb_supply_time_area6_2.Size = New System.Drawing.Size(25, 25)
        Me.cb_supply_time_area6_2.TabIndex = 330
        Me.cb_supply_time_area6_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_time_area6_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_time_area6_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_time_area3_2
        '
        Me.cb_supply_time_area3_2.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_time_area3_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_time_area3_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_time_area3_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_time_area3_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_time_area3_2.CheckBoxSymbolSize = 21
        Me.cb_supply_time_area3_2.Checked = False
        Me.cb_supply_time_area3_2.CheckLineWidth = 3
        Me.cb_supply_time_area3_2.ImageCheckBox = Nothing
        Me.cb_supply_time_area3_2.ImageUnCheckBox = Nothing
        Me.cb_supply_time_area3_2.Location = New System.Drawing.Point(356, 171)
        Me.cb_supply_time_area3_2.Name = "cb_supply_time_area3_2"
        Me.cb_supply_time_area3_2.OverlapOptimize = True
        Me.cb_supply_time_area3_2.Size = New System.Drawing.Size(25, 25)
        Me.cb_supply_time_area3_2.TabIndex = 329
        Me.cb_supply_time_area3_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_time_area3_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_time_area3_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_time_area5_2
        '
        Me.cb_supply_time_area5_2.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_time_area5_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_time_area5_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_time_area5_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_time_area5_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_time_area5_2.CheckBoxSymbolSize = 21
        Me.cb_supply_time_area5_2.Checked = False
        Me.cb_supply_time_area5_2.CheckLineWidth = 3
        Me.cb_supply_time_area5_2.ImageCheckBox = Nothing
        Me.cb_supply_time_area5_2.ImageUnCheckBox = Nothing
        Me.cb_supply_time_area5_2.Location = New System.Drawing.Point(356, 231)
        Me.cb_supply_time_area5_2.Name = "cb_supply_time_area5_2"
        Me.cb_supply_time_area5_2.OverlapOptimize = True
        Me.cb_supply_time_area5_2.Size = New System.Drawing.Size(25, 25)
        Me.cb_supply_time_area5_2.TabIndex = 328
        Me.cb_supply_time_area5_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_time_area5_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_time_area5_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_time_area2_2
        '
        Me.cb_supply_time_area2_2.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_time_area2_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_time_area2_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_time_area2_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_time_area2_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_time_area2_2.CheckBoxSymbolSize = 21
        Me.cb_supply_time_area2_2.Checked = False
        Me.cb_supply_time_area2_2.CheckLineWidth = 3
        Me.cb_supply_time_area2_2.ImageCheckBox = Nothing
        Me.cb_supply_time_area2_2.ImageUnCheckBox = Nothing
        Me.cb_supply_time_area2_2.Location = New System.Drawing.Point(356, 141)
        Me.cb_supply_time_area2_2.Name = "cb_supply_time_area2_2"
        Me.cb_supply_time_area2_2.OverlapOptimize = True
        Me.cb_supply_time_area2_2.Size = New System.Drawing.Size(25, 25)
        Me.cb_supply_time_area2_2.TabIndex = 327
        Me.cb_supply_time_area2_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_time_area2_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_time_area2_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_time_area4_2
        '
        Me.cb_supply_time_area4_2.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_time_area4_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_time_area4_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_time_area4_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_time_area4_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_time_area4_2.CheckBoxSymbolSize = 21
        Me.cb_supply_time_area4_2.Checked = False
        Me.cb_supply_time_area4_2.CheckLineWidth = 3
        Me.cb_supply_time_area4_2.ImageCheckBox = Nothing
        Me.cb_supply_time_area4_2.ImageUnCheckBox = Nothing
        Me.cb_supply_time_area4_2.Location = New System.Drawing.Point(356, 201)
        Me.cb_supply_time_area4_2.Name = "cb_supply_time_area4_2"
        Me.cb_supply_time_area4_2.OverlapOptimize = True
        Me.cb_supply_time_area4_2.Size = New System.Drawing.Size(25, 25)
        Me.cb_supply_time_area4_2.TabIndex = 326
        Me.cb_supply_time_area4_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_time_area4_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_time_area4_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_time_area1_2
        '
        Me.cb_supply_time_area1_2.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_time_area1_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_time_area1_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_time_area1_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_time_area1_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_time_area1_2.CheckBoxSymbolSize = 21
        Me.cb_supply_time_area1_2.Checked = False
        Me.cb_supply_time_area1_2.CheckLineWidth = 3
        Me.cb_supply_time_area1_2.ImageCheckBox = Nothing
        Me.cb_supply_time_area1_2.ImageUnCheckBox = Nothing
        Me.cb_supply_time_area1_2.Location = New System.Drawing.Point(356, 111)
        Me.cb_supply_time_area1_2.Name = "cb_supply_time_area1_2"
        Me.cb_supply_time_area1_2.OverlapOptimize = True
        Me.cb_supply_time_area1_2.Size = New System.Drawing.Size(25, 25)
        Me.cb_supply_time_area1_2.TabIndex = 325
        Me.cb_supply_time_area1_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_time_area1_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_time_area1_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_onlyWater_10
        '
        Me.cb_onlyWater_10.BackGround = Me.innerForm_SetTime1
        Me.cb_onlyWater_10.BackGroundColor = System.Drawing.Color.White
        Me.cb_onlyWater_10.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_onlyWater_10.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_onlyWater_10.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_onlyWater_10.CheckBoxSymbolSize = 21
        Me.cb_onlyWater_10.Checked = False
        Me.cb_onlyWater_10.CheckLineWidth = 3
        Me.cb_onlyWater_10.ImageCheckBox = Nothing
        Me.cb_onlyWater_10.ImageUnCheckBox = Nothing
        Me.cb_onlyWater_10.Location = New System.Drawing.Point(321, 381)
        Me.cb_onlyWater_10.Name = "cb_onlyWater_10"
        Me.cb_onlyWater_10.OverlapOptimize = True
        Me.cb_onlyWater_10.Size = New System.Drawing.Size(25, 25)
        Me.cb_onlyWater_10.TabIndex = 324
        Me.cb_onlyWater_10.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_onlyWater_10.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_onlyWater_10.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_onlyWater_9
        '
        Me.cb_onlyWater_9.BackGround = Me.innerForm_SetTime1
        Me.cb_onlyWater_9.BackGroundColor = System.Drawing.Color.White
        Me.cb_onlyWater_9.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_onlyWater_9.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_onlyWater_9.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_onlyWater_9.CheckBoxSymbolSize = 21
        Me.cb_onlyWater_9.Checked = False
        Me.cb_onlyWater_9.CheckLineWidth = 3
        Me.cb_onlyWater_9.ImageCheckBox = Nothing
        Me.cb_onlyWater_9.ImageUnCheckBox = Nothing
        Me.cb_onlyWater_9.Location = New System.Drawing.Point(321, 351)
        Me.cb_onlyWater_9.Name = "cb_onlyWater_9"
        Me.cb_onlyWater_9.OverlapOptimize = True
        Me.cb_onlyWater_9.Size = New System.Drawing.Size(25, 25)
        Me.cb_onlyWater_9.TabIndex = 323
        Me.cb_onlyWater_9.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_onlyWater_9.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_onlyWater_9.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_onlyWater_8
        '
        Me.cb_onlyWater_8.BackGround = Me.innerForm_SetTime1
        Me.cb_onlyWater_8.BackGroundColor = System.Drawing.Color.White
        Me.cb_onlyWater_8.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_onlyWater_8.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_onlyWater_8.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_onlyWater_8.CheckBoxSymbolSize = 21
        Me.cb_onlyWater_8.Checked = False
        Me.cb_onlyWater_8.CheckLineWidth = 3
        Me.cb_onlyWater_8.ImageCheckBox = Nothing
        Me.cb_onlyWater_8.ImageUnCheckBox = Nothing
        Me.cb_onlyWater_8.Location = New System.Drawing.Point(321, 321)
        Me.cb_onlyWater_8.Name = "cb_onlyWater_8"
        Me.cb_onlyWater_8.OverlapOptimize = True
        Me.cb_onlyWater_8.Size = New System.Drawing.Size(25, 25)
        Me.cb_onlyWater_8.TabIndex = 322
        Me.cb_onlyWater_8.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_onlyWater_8.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_onlyWater_8.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_onlyWater_7
        '
        Me.cb_onlyWater_7.BackGround = Me.innerForm_SetTime1
        Me.cb_onlyWater_7.BackGroundColor = System.Drawing.Color.White
        Me.cb_onlyWater_7.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_onlyWater_7.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_onlyWater_7.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_onlyWater_7.CheckBoxSymbolSize = 21
        Me.cb_onlyWater_7.Checked = False
        Me.cb_onlyWater_7.CheckLineWidth = 3
        Me.cb_onlyWater_7.ImageCheckBox = Nothing
        Me.cb_onlyWater_7.ImageUnCheckBox = Nothing
        Me.cb_onlyWater_7.Location = New System.Drawing.Point(321, 291)
        Me.cb_onlyWater_7.Name = "cb_onlyWater_7"
        Me.cb_onlyWater_7.OverlapOptimize = True
        Me.cb_onlyWater_7.Size = New System.Drawing.Size(25, 25)
        Me.cb_onlyWater_7.TabIndex = 321
        Me.cb_onlyWater_7.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_onlyWater_7.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_onlyWater_7.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_onlyWater_6
        '
        Me.cb_onlyWater_6.BackGround = Me.innerForm_SetTime1
        Me.cb_onlyWater_6.BackGroundColor = System.Drawing.Color.White
        Me.cb_onlyWater_6.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_onlyWater_6.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_onlyWater_6.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_onlyWater_6.CheckBoxSymbolSize = 21
        Me.cb_onlyWater_6.Checked = False
        Me.cb_onlyWater_6.CheckLineWidth = 3
        Me.cb_onlyWater_6.ImageCheckBox = Nothing
        Me.cb_onlyWater_6.ImageUnCheckBox = Nothing
        Me.cb_onlyWater_6.Location = New System.Drawing.Point(321, 261)
        Me.cb_onlyWater_6.Name = "cb_onlyWater_6"
        Me.cb_onlyWater_6.OverlapOptimize = True
        Me.cb_onlyWater_6.Size = New System.Drawing.Size(25, 25)
        Me.cb_onlyWater_6.TabIndex = 320
        Me.cb_onlyWater_6.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_onlyWater_6.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_onlyWater_6.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_onlyWater_3
        '
        Me.cb_onlyWater_3.BackGround = Me.innerForm_SetTime1
        Me.cb_onlyWater_3.BackGroundColor = System.Drawing.Color.White
        Me.cb_onlyWater_3.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_onlyWater_3.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_onlyWater_3.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_onlyWater_3.CheckBoxSymbolSize = 21
        Me.cb_onlyWater_3.Checked = False
        Me.cb_onlyWater_3.CheckLineWidth = 3
        Me.cb_onlyWater_3.ImageCheckBox = Nothing
        Me.cb_onlyWater_3.ImageUnCheckBox = Nothing
        Me.cb_onlyWater_3.Location = New System.Drawing.Point(321, 171)
        Me.cb_onlyWater_3.Name = "cb_onlyWater_3"
        Me.cb_onlyWater_3.OverlapOptimize = True
        Me.cb_onlyWater_3.Size = New System.Drawing.Size(25, 25)
        Me.cb_onlyWater_3.TabIndex = 319
        Me.cb_onlyWater_3.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_onlyWater_3.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_onlyWater_3.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_onlyWater_5
        '
        Me.cb_onlyWater_5.BackGround = Me.innerForm_SetTime1
        Me.cb_onlyWater_5.BackGroundColor = System.Drawing.Color.White
        Me.cb_onlyWater_5.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_onlyWater_5.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_onlyWater_5.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_onlyWater_5.CheckBoxSymbolSize = 21
        Me.cb_onlyWater_5.Checked = False
        Me.cb_onlyWater_5.CheckLineWidth = 3
        Me.cb_onlyWater_5.ImageCheckBox = Nothing
        Me.cb_onlyWater_5.ImageUnCheckBox = Nothing
        Me.cb_onlyWater_5.Location = New System.Drawing.Point(321, 231)
        Me.cb_onlyWater_5.Name = "cb_onlyWater_5"
        Me.cb_onlyWater_5.OverlapOptimize = True
        Me.cb_onlyWater_5.Size = New System.Drawing.Size(25, 25)
        Me.cb_onlyWater_5.TabIndex = 318
        Me.cb_onlyWater_5.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_onlyWater_5.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_onlyWater_5.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_onlyWater_2
        '
        Me.cb_onlyWater_2.BackGround = Me.innerForm_SetTime1
        Me.cb_onlyWater_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_onlyWater_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_onlyWater_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_onlyWater_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_onlyWater_2.CheckBoxSymbolSize = 21
        Me.cb_onlyWater_2.Checked = False
        Me.cb_onlyWater_2.CheckLineWidth = 3
        Me.cb_onlyWater_2.ImageCheckBox = Nothing
        Me.cb_onlyWater_2.ImageUnCheckBox = Nothing
        Me.cb_onlyWater_2.Location = New System.Drawing.Point(321, 141)
        Me.cb_onlyWater_2.Name = "cb_onlyWater_2"
        Me.cb_onlyWater_2.OverlapOptimize = True
        Me.cb_onlyWater_2.Size = New System.Drawing.Size(25, 25)
        Me.cb_onlyWater_2.TabIndex = 317
        Me.cb_onlyWater_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_onlyWater_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_onlyWater_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_onlyWater_4
        '
        Me.cb_onlyWater_4.BackGround = Me.innerForm_SetTime1
        Me.cb_onlyWater_4.BackGroundColor = System.Drawing.Color.White
        Me.cb_onlyWater_4.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_onlyWater_4.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_onlyWater_4.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_onlyWater_4.CheckBoxSymbolSize = 21
        Me.cb_onlyWater_4.Checked = False
        Me.cb_onlyWater_4.CheckLineWidth = 3
        Me.cb_onlyWater_4.ImageCheckBox = Nothing
        Me.cb_onlyWater_4.ImageUnCheckBox = Nothing
        Me.cb_onlyWater_4.Location = New System.Drawing.Point(321, 201)
        Me.cb_onlyWater_4.Name = "cb_onlyWater_4"
        Me.cb_onlyWater_4.OverlapOptimize = True
        Me.cb_onlyWater_4.Size = New System.Drawing.Size(25, 25)
        Me.cb_onlyWater_4.TabIndex = 316
        Me.cb_onlyWater_4.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_onlyWater_4.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_onlyWater_4.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_onlyWater_1
        '
        Me.cb_onlyWater_1.BackGround = Me.innerForm_SetTime1
        Me.cb_onlyWater_1.BackGroundColor = System.Drawing.Color.White
        Me.cb_onlyWater_1.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_onlyWater_1.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_onlyWater_1.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_onlyWater_1.CheckBoxSymbolSize = 21
        Me.cb_onlyWater_1.Checked = False
        Me.cb_onlyWater_1.CheckLineWidth = 3
        Me.cb_onlyWater_1.ImageCheckBox = Nothing
        Me.cb_onlyWater_1.ImageUnCheckBox = Nothing
        Me.cb_onlyWater_1.Location = New System.Drawing.Point(321, 111)
        Me.cb_onlyWater_1.Name = "cb_onlyWater_1"
        Me.cb_onlyWater_1.OverlapOptimize = True
        Me.cb_onlyWater_1.Size = New System.Drawing.Size(25, 25)
        Me.cb_onlyWater_1.TabIndex = 315
        Me.cb_onlyWater_1.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_onlyWater_1.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_onlyWater_1.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'label_supply_Amount10
        '
        Me.label_supply_Amount10.BackGround = Me.innerForm_SetTime1
        Me.label_supply_Amount10.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount10.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Amount10.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Amount10.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Amount10.ForeColor = System.Drawing.Color.Lime
        Me.label_supply_Amount10.LineSpacing = 0.0!
        Me.label_supply_Amount10.Location = New System.Drawing.Point(271, 381)
        Me.label_supply_Amount10.Name = "label_supply_Amount10"
        Me.label_supply_Amount10.OverlapOptimize = True
        Me.label_supply_Amount10.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Amount10.Radius = 3
        Me.label_supply_Amount10.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount10.Size = New System.Drawing.Size(43, 25)
        Me.label_supply_Amount10.TabIndex = 314
        Me.label_supply_Amount10.Text = "100"
        Me.label_supply_Amount10.TextColor = System.Drawing.Color.Lime
        Me.label_supply_Amount10.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_Amount10.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Amount10.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Amount10.Wordwrap = False
        '
        'label_supply_Amount9
        '
        Me.label_supply_Amount9.BackGround = Me.innerForm_SetTime1
        Me.label_supply_Amount9.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount9.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Amount9.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Amount9.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Amount9.ForeColor = System.Drawing.Color.Lime
        Me.label_supply_Amount9.LineSpacing = 0.0!
        Me.label_supply_Amount9.Location = New System.Drawing.Point(271, 351)
        Me.label_supply_Amount9.Name = "label_supply_Amount9"
        Me.label_supply_Amount9.OverlapOptimize = True
        Me.label_supply_Amount9.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Amount9.Radius = 3
        Me.label_supply_Amount9.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount9.Size = New System.Drawing.Size(43, 25)
        Me.label_supply_Amount9.TabIndex = 313
        Me.label_supply_Amount9.Text = "100"
        Me.label_supply_Amount9.TextColor = System.Drawing.Color.Lime
        Me.label_supply_Amount9.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_Amount9.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Amount9.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Amount9.Wordwrap = False
        '
        'label_supply_Amount8
        '
        Me.label_supply_Amount8.BackGround = Me.innerForm_SetTime1
        Me.label_supply_Amount8.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount8.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Amount8.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Amount8.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Amount8.ForeColor = System.Drawing.Color.Lime
        Me.label_supply_Amount8.LineSpacing = 0.0!
        Me.label_supply_Amount8.Location = New System.Drawing.Point(271, 321)
        Me.label_supply_Amount8.Name = "label_supply_Amount8"
        Me.label_supply_Amount8.OverlapOptimize = True
        Me.label_supply_Amount8.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Amount8.Radius = 3
        Me.label_supply_Amount8.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount8.Size = New System.Drawing.Size(43, 25)
        Me.label_supply_Amount8.TabIndex = 312
        Me.label_supply_Amount8.Text = "100"
        Me.label_supply_Amount8.TextColor = System.Drawing.Color.Lime
        Me.label_supply_Amount8.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_Amount8.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Amount8.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Amount8.Wordwrap = False
        '
        'label_supply_Amount7
        '
        Me.label_supply_Amount7.BackGround = Me.innerForm_SetTime1
        Me.label_supply_Amount7.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount7.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Amount7.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Amount7.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Amount7.ForeColor = System.Drawing.Color.Lime
        Me.label_supply_Amount7.LineSpacing = 0.0!
        Me.label_supply_Amount7.Location = New System.Drawing.Point(271, 291)
        Me.label_supply_Amount7.Name = "label_supply_Amount7"
        Me.label_supply_Amount7.OverlapOptimize = True
        Me.label_supply_Amount7.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Amount7.Radius = 3
        Me.label_supply_Amount7.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount7.Size = New System.Drawing.Size(43, 25)
        Me.label_supply_Amount7.TabIndex = 311
        Me.label_supply_Amount7.Text = "100"
        Me.label_supply_Amount7.TextColor = System.Drawing.Color.Lime
        Me.label_supply_Amount7.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_Amount7.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Amount7.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Amount7.Wordwrap = False
        '
        'label_supply_Amount6
        '
        Me.label_supply_Amount6.BackGround = Me.innerForm_SetTime1
        Me.label_supply_Amount6.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount6.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Amount6.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Amount6.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Amount6.ForeColor = System.Drawing.Color.Lime
        Me.label_supply_Amount6.LineSpacing = 0.0!
        Me.label_supply_Amount6.Location = New System.Drawing.Point(271, 261)
        Me.label_supply_Amount6.Name = "label_supply_Amount6"
        Me.label_supply_Amount6.OverlapOptimize = True
        Me.label_supply_Amount6.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Amount6.Radius = 3
        Me.label_supply_Amount6.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount6.Size = New System.Drawing.Size(43, 25)
        Me.label_supply_Amount6.TabIndex = 310
        Me.label_supply_Amount6.Text = "100"
        Me.label_supply_Amount6.TextColor = System.Drawing.Color.Lime
        Me.label_supply_Amount6.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_Amount6.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Amount6.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Amount6.Wordwrap = False
        '
        'label_supply_Amount5
        '
        Me.label_supply_Amount5.BackGround = Me.innerForm_SetTime1
        Me.label_supply_Amount5.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount5.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Amount5.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Amount5.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Amount5.ForeColor = System.Drawing.Color.Lime
        Me.label_supply_Amount5.LineSpacing = 0.0!
        Me.label_supply_Amount5.Location = New System.Drawing.Point(271, 231)
        Me.label_supply_Amount5.Name = "label_supply_Amount5"
        Me.label_supply_Amount5.OverlapOptimize = True
        Me.label_supply_Amount5.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Amount5.Radius = 3
        Me.label_supply_Amount5.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount5.Size = New System.Drawing.Size(43, 25)
        Me.label_supply_Amount5.TabIndex = 309
        Me.label_supply_Amount5.Text = "100"
        Me.label_supply_Amount5.TextColor = System.Drawing.Color.Lime
        Me.label_supply_Amount5.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_Amount5.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Amount5.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Amount5.Wordwrap = False
        '
        'label_supply_Amount4
        '
        Me.label_supply_Amount4.BackGround = Me.innerForm_SetTime1
        Me.label_supply_Amount4.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount4.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Amount4.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Amount4.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Amount4.ForeColor = System.Drawing.Color.Lime
        Me.label_supply_Amount4.LineSpacing = 0.0!
        Me.label_supply_Amount4.Location = New System.Drawing.Point(271, 201)
        Me.label_supply_Amount4.Name = "label_supply_Amount4"
        Me.label_supply_Amount4.OverlapOptimize = True
        Me.label_supply_Amount4.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Amount4.Radius = 3
        Me.label_supply_Amount4.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount4.Size = New System.Drawing.Size(43, 25)
        Me.label_supply_Amount4.TabIndex = 308
        Me.label_supply_Amount4.Text = "100"
        Me.label_supply_Amount4.TextColor = System.Drawing.Color.Lime
        Me.label_supply_Amount4.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_Amount4.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Amount4.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Amount4.Wordwrap = False
        '
        'label_supply_Amount3
        '
        Me.label_supply_Amount3.BackGround = Me.innerForm_SetTime1
        Me.label_supply_Amount3.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount3.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Amount3.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Amount3.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Amount3.ForeColor = System.Drawing.Color.Lime
        Me.label_supply_Amount3.LineSpacing = 0.0!
        Me.label_supply_Amount3.Location = New System.Drawing.Point(271, 171)
        Me.label_supply_Amount3.Name = "label_supply_Amount3"
        Me.label_supply_Amount3.OverlapOptimize = True
        Me.label_supply_Amount3.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Amount3.Radius = 3
        Me.label_supply_Amount3.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount3.Size = New System.Drawing.Size(43, 25)
        Me.label_supply_Amount3.TabIndex = 307
        Me.label_supply_Amount3.Text = "100"
        Me.label_supply_Amount3.TextColor = System.Drawing.Color.Lime
        Me.label_supply_Amount3.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_Amount3.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Amount3.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Amount3.Wordwrap = False
        '
        'label_supply_Amount2
        '
        Me.label_supply_Amount2.BackGround = Me.innerForm_SetTime1
        Me.label_supply_Amount2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount2.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Amount2.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Amount2.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Amount2.ForeColor = System.Drawing.Color.Lime
        Me.label_supply_Amount2.LineSpacing = 0.0!
        Me.label_supply_Amount2.Location = New System.Drawing.Point(271, 141)
        Me.label_supply_Amount2.Name = "label_supply_Amount2"
        Me.label_supply_Amount2.OverlapOptimize = True
        Me.label_supply_Amount2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Amount2.Radius = 3
        Me.label_supply_Amount2.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount2.Size = New System.Drawing.Size(43, 25)
        Me.label_supply_Amount2.TabIndex = 306
        Me.label_supply_Amount2.Text = "100"
        Me.label_supply_Amount2.TextColor = System.Drawing.Color.Lime
        Me.label_supply_Amount2.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_Amount2.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Amount2.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Amount2.Wordwrap = False
        '
        'label_supply_Amount1
        '
        Me.label_supply_Amount1.BackGround = Me.innerForm_SetTime1
        Me.label_supply_Amount1.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount1.BorderColor = System.Drawing.Color.Black
        Me.label_supply_Amount1.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_Amount1.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_Amount1.ForeColor = System.Drawing.Color.Lime
        Me.label_supply_Amount1.LineSpacing = 0.0!
        Me.label_supply_Amount1.Location = New System.Drawing.Point(271, 111)
        Me.label_supply_Amount1.Name = "label_supply_Amount1"
        Me.label_supply_Amount1.OverlapOptimize = True
        Me.label_supply_Amount1.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_Amount1.Radius = 3
        Me.label_supply_Amount1.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_Amount1.Size = New System.Drawing.Size(43, 25)
        Me.label_supply_Amount1.TabIndex = 305
        Me.label_supply_Amount1.Text = "100"
        Me.label_supply_Amount1.TextColor = System.Drawing.Color.Lime
        Me.label_supply_Amount1.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_Amount1.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_Amount1.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_Amount1.Wordwrap = False
        '
        'cb_supply_time_area10
        '
        Me.cb_supply_time_area10.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_time_area10.BackGroundColor = System.Drawing.Color.Black
        Me.cb_supply_time_area10.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_time_area10.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_time_area10.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_time_area10.CheckBoxSymbolSize = 21
        Me.cb_supply_time_area10.Checked = False
        Me.cb_supply_time_area10.CheckLineWidth = 3
        Me.cb_supply_time_area10.ImageCheckBox = Nothing
        Me.cb_supply_time_area10.ImageUnCheckBox = Nothing
        Me.cb_supply_time_area10.Location = New System.Drawing.Point(237, 381)
        Me.cb_supply_time_area10.Name = "cb_supply_time_area10"
        Me.cb_supply_time_area10.OverlapOptimize = True
        Me.cb_supply_time_area10.Size = New System.Drawing.Size(25, 25)
        Me.cb_supply_time_area10.TabIndex = 304
        Me.cb_supply_time_area10.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_time_area10.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_time_area10.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_time_area9
        '
        Me.cb_supply_time_area9.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_time_area9.BackGroundColor = System.Drawing.Color.Black
        Me.cb_supply_time_area9.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_time_area9.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_time_area9.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_time_area9.CheckBoxSymbolSize = 21
        Me.cb_supply_time_area9.Checked = False
        Me.cb_supply_time_area9.CheckLineWidth = 3
        Me.cb_supply_time_area9.ImageCheckBox = Nothing
        Me.cb_supply_time_area9.ImageUnCheckBox = Nothing
        Me.cb_supply_time_area9.Location = New System.Drawing.Point(237, 351)
        Me.cb_supply_time_area9.Name = "cb_supply_time_area9"
        Me.cb_supply_time_area9.OverlapOptimize = True
        Me.cb_supply_time_area9.Size = New System.Drawing.Size(25, 25)
        Me.cb_supply_time_area9.TabIndex = 303
        Me.cb_supply_time_area9.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_time_area9.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_time_area9.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_time_area8
        '
        Me.cb_supply_time_area8.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_time_area8.BackGroundColor = System.Drawing.Color.Black
        Me.cb_supply_time_area8.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_time_area8.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_time_area8.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_time_area8.CheckBoxSymbolSize = 21
        Me.cb_supply_time_area8.Checked = False
        Me.cb_supply_time_area8.CheckLineWidth = 3
        Me.cb_supply_time_area8.ImageCheckBox = Nothing
        Me.cb_supply_time_area8.ImageUnCheckBox = Nothing
        Me.cb_supply_time_area8.Location = New System.Drawing.Point(237, 321)
        Me.cb_supply_time_area8.Name = "cb_supply_time_area8"
        Me.cb_supply_time_area8.OverlapOptimize = True
        Me.cb_supply_time_area8.Size = New System.Drawing.Size(25, 25)
        Me.cb_supply_time_area8.TabIndex = 302
        Me.cb_supply_time_area8.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_time_area8.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_time_area8.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_time_area7
        '
        Me.cb_supply_time_area7.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_time_area7.BackGroundColor = System.Drawing.Color.Black
        Me.cb_supply_time_area7.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_time_area7.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_time_area7.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_time_area7.CheckBoxSymbolSize = 21
        Me.cb_supply_time_area7.Checked = False
        Me.cb_supply_time_area7.CheckLineWidth = 3
        Me.cb_supply_time_area7.ImageCheckBox = Nothing
        Me.cb_supply_time_area7.ImageUnCheckBox = Nothing
        Me.cb_supply_time_area7.Location = New System.Drawing.Point(237, 291)
        Me.cb_supply_time_area7.Name = "cb_supply_time_area7"
        Me.cb_supply_time_area7.OverlapOptimize = True
        Me.cb_supply_time_area7.Size = New System.Drawing.Size(25, 25)
        Me.cb_supply_time_area7.TabIndex = 301
        Me.cb_supply_time_area7.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_time_area7.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_time_area7.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_time_area6
        '
        Me.cb_supply_time_area6.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_time_area6.BackGroundColor = System.Drawing.Color.Black
        Me.cb_supply_time_area6.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_time_area6.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_time_area6.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_time_area6.CheckBoxSymbolSize = 21
        Me.cb_supply_time_area6.Checked = False
        Me.cb_supply_time_area6.CheckLineWidth = 3
        Me.cb_supply_time_area6.ImageCheckBox = Nothing
        Me.cb_supply_time_area6.ImageUnCheckBox = Nothing
        Me.cb_supply_time_area6.Location = New System.Drawing.Point(237, 261)
        Me.cb_supply_time_area6.Name = "cb_supply_time_area6"
        Me.cb_supply_time_area6.OverlapOptimize = True
        Me.cb_supply_time_area6.Size = New System.Drawing.Size(25, 25)
        Me.cb_supply_time_area6.TabIndex = 300
        Me.cb_supply_time_area6.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_time_area6.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_time_area6.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_time_area3
        '
        Me.cb_supply_time_area3.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_time_area3.BackGroundColor = System.Drawing.Color.Black
        Me.cb_supply_time_area3.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_time_area3.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_time_area3.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_time_area3.CheckBoxSymbolSize = 21
        Me.cb_supply_time_area3.Checked = False
        Me.cb_supply_time_area3.CheckLineWidth = 3
        Me.cb_supply_time_area3.ImageCheckBox = Nothing
        Me.cb_supply_time_area3.ImageUnCheckBox = Nothing
        Me.cb_supply_time_area3.Location = New System.Drawing.Point(237, 171)
        Me.cb_supply_time_area3.Name = "cb_supply_time_area3"
        Me.cb_supply_time_area3.OverlapOptimize = True
        Me.cb_supply_time_area3.Size = New System.Drawing.Size(25, 25)
        Me.cb_supply_time_area3.TabIndex = 299
        Me.cb_supply_time_area3.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_time_area3.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_time_area3.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_time_area5
        '
        Me.cb_supply_time_area5.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_time_area5.BackGroundColor = System.Drawing.Color.Black
        Me.cb_supply_time_area5.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_time_area5.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_time_area5.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_time_area5.CheckBoxSymbolSize = 21
        Me.cb_supply_time_area5.Checked = False
        Me.cb_supply_time_area5.CheckLineWidth = 3
        Me.cb_supply_time_area5.ImageCheckBox = Nothing
        Me.cb_supply_time_area5.ImageUnCheckBox = Nothing
        Me.cb_supply_time_area5.Location = New System.Drawing.Point(237, 231)
        Me.cb_supply_time_area5.Name = "cb_supply_time_area5"
        Me.cb_supply_time_area5.OverlapOptimize = True
        Me.cb_supply_time_area5.Size = New System.Drawing.Size(25, 25)
        Me.cb_supply_time_area5.TabIndex = 298
        Me.cb_supply_time_area5.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_time_area5.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_time_area5.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_time_area2
        '
        Me.cb_supply_time_area2.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_time_area2.BackGroundColor = System.Drawing.Color.Black
        Me.cb_supply_time_area2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_time_area2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_time_area2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_time_area2.CheckBoxSymbolSize = 21
        Me.cb_supply_time_area2.Checked = False
        Me.cb_supply_time_area2.CheckLineWidth = 3
        Me.cb_supply_time_area2.ImageCheckBox = Nothing
        Me.cb_supply_time_area2.ImageUnCheckBox = Nothing
        Me.cb_supply_time_area2.Location = New System.Drawing.Point(237, 141)
        Me.cb_supply_time_area2.Name = "cb_supply_time_area2"
        Me.cb_supply_time_area2.OverlapOptimize = True
        Me.cb_supply_time_area2.Size = New System.Drawing.Size(25, 25)
        Me.cb_supply_time_area2.TabIndex = 297
        Me.cb_supply_time_area2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_time_area2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_time_area2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_time_area4
        '
        Me.cb_supply_time_area4.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_time_area4.BackGroundColor = System.Drawing.Color.Black
        Me.cb_supply_time_area4.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_time_area4.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_time_area4.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_time_area4.CheckBoxSymbolSize = 21
        Me.cb_supply_time_area4.Checked = False
        Me.cb_supply_time_area4.CheckLineWidth = 3
        Me.cb_supply_time_area4.ImageCheckBox = Nothing
        Me.cb_supply_time_area4.ImageUnCheckBox = Nothing
        Me.cb_supply_time_area4.Location = New System.Drawing.Point(237, 201)
        Me.cb_supply_time_area4.Name = "cb_supply_time_area4"
        Me.cb_supply_time_area4.OverlapOptimize = True
        Me.cb_supply_time_area4.Size = New System.Drawing.Size(25, 25)
        Me.cb_supply_time_area4.TabIndex = 296
        Me.cb_supply_time_area4.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_time_area4.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_time_area4.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_time_area1
        '
        Me.cb_supply_time_area1.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_time_area1.BackGroundColor = System.Drawing.Color.Black
        Me.cb_supply_time_area1.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_time_area1.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_time_area1.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_time_area1.CheckBoxSymbolSize = 21
        Me.cb_supply_time_area1.Checked = False
        Me.cb_supply_time_area1.CheckLineWidth = 3
        Me.cb_supply_time_area1.ImageCheckBox = Nothing
        Me.cb_supply_time_area1.ImageUnCheckBox = Nothing
        Me.cb_supply_time_area1.Location = New System.Drawing.Point(237, 111)
        Me.cb_supply_time_area1.Name = "cb_supply_time_area1"
        Me.cb_supply_time_area1.OverlapOptimize = True
        Me.cb_supply_time_area1.Size = New System.Drawing.Size(25, 25)
        Me.cb_supply_time_area1.TabIndex = 295
        Me.cb_supply_time_area1.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_time_area1.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_time_area1.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'label_supply_stime10
        '
        Me.label_supply_stime10.BackGround = Me.innerForm_SetTime1
        Me.label_supply_stime10.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_stime10.BorderColor = System.Drawing.Color.Black
        Me.label_supply_stime10.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_stime10.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_stime10.ForeColor = System.Drawing.Color.Gold
        Me.label_supply_stime10.LineSpacing = 0.0!
        Me.label_supply_stime10.Location = New System.Drawing.Point(176, 381)
        Me.label_supply_stime10.Name = "label_supply_stime10"
        Me.label_supply_stime10.OverlapOptimize = True
        Me.label_supply_stime10.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_stime10.Radius = 3
        Me.label_supply_stime10.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_stime10.Size = New System.Drawing.Size(51, 25)
        Me.label_supply_stime10.TabIndex = 220
        Me.label_supply_stime10.Text = "10:20"
        Me.label_supply_stime10.TextColor = System.Drawing.Color.Red
        Me.label_supply_stime10.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_stime10.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_stime10.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_stime10.Wordwrap = False
        '
        'label_supply_stime9
        '
        Me.label_supply_stime9.BackGround = Me.innerForm_SetTime1
        Me.label_supply_stime9.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_stime9.BorderColor = System.Drawing.Color.Black
        Me.label_supply_stime9.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_stime9.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_stime9.ForeColor = System.Drawing.Color.Gold
        Me.label_supply_stime9.LineSpacing = 0.0!
        Me.label_supply_stime9.Location = New System.Drawing.Point(176, 351)
        Me.label_supply_stime9.Name = "label_supply_stime9"
        Me.label_supply_stime9.OverlapOptimize = True
        Me.label_supply_stime9.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_stime9.Radius = 3
        Me.label_supply_stime9.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_stime9.Size = New System.Drawing.Size(51, 25)
        Me.label_supply_stime9.TabIndex = 219
        Me.label_supply_stime9.Text = "10:20"
        Me.label_supply_stime9.TextColor = System.Drawing.Color.Red
        Me.label_supply_stime9.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_stime9.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_stime9.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_stime9.Wordwrap = False
        '
        'label_supply_stime8
        '
        Me.label_supply_stime8.BackGround = Me.innerForm_SetTime1
        Me.label_supply_stime8.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_stime8.BorderColor = System.Drawing.Color.Black
        Me.label_supply_stime8.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_stime8.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_stime8.ForeColor = System.Drawing.Color.Gold
        Me.label_supply_stime8.LineSpacing = 0.0!
        Me.label_supply_stime8.Location = New System.Drawing.Point(176, 321)
        Me.label_supply_stime8.Name = "label_supply_stime8"
        Me.label_supply_stime8.OverlapOptimize = True
        Me.label_supply_stime8.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_stime8.Radius = 3
        Me.label_supply_stime8.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_stime8.Size = New System.Drawing.Size(51, 25)
        Me.label_supply_stime8.TabIndex = 218
        Me.label_supply_stime8.Text = "10:20"
        Me.label_supply_stime8.TextColor = System.Drawing.Color.Red
        Me.label_supply_stime8.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_stime8.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_stime8.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_stime8.Wordwrap = False
        '
        'label_supply_stime7
        '
        Me.label_supply_stime7.BackGround = Me.innerForm_SetTime1
        Me.label_supply_stime7.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_stime7.BorderColor = System.Drawing.Color.Black
        Me.label_supply_stime7.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_stime7.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_stime7.ForeColor = System.Drawing.Color.Gold
        Me.label_supply_stime7.LineSpacing = 0.0!
        Me.label_supply_stime7.Location = New System.Drawing.Point(176, 291)
        Me.label_supply_stime7.Name = "label_supply_stime7"
        Me.label_supply_stime7.OverlapOptimize = True
        Me.label_supply_stime7.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_stime7.Radius = 3
        Me.label_supply_stime7.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_stime7.Size = New System.Drawing.Size(51, 25)
        Me.label_supply_stime7.TabIndex = 217
        Me.label_supply_stime7.Text = "10:20"
        Me.label_supply_stime7.TextColor = System.Drawing.Color.Red
        Me.label_supply_stime7.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_stime7.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_stime7.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_stime7.Wordwrap = False
        '
        'label_supply_stime6
        '
        Me.label_supply_stime6.BackGround = Me.innerForm_SetTime1
        Me.label_supply_stime6.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_stime6.BorderColor = System.Drawing.Color.Black
        Me.label_supply_stime6.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_stime6.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_stime6.ForeColor = System.Drawing.Color.Gold
        Me.label_supply_stime6.LineSpacing = 0.0!
        Me.label_supply_stime6.Location = New System.Drawing.Point(176, 261)
        Me.label_supply_stime6.Name = "label_supply_stime6"
        Me.label_supply_stime6.OverlapOptimize = True
        Me.label_supply_stime6.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_stime6.Radius = 3
        Me.label_supply_stime6.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_stime6.Size = New System.Drawing.Size(51, 25)
        Me.label_supply_stime6.TabIndex = 216
        Me.label_supply_stime6.Text = "10:20"
        Me.label_supply_stime6.TextColor = System.Drawing.Color.Red
        Me.label_supply_stime6.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_stime6.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_stime6.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_stime6.Wordwrap = False
        '
        'label_supply_stime5
        '
        Me.label_supply_stime5.BackGround = Me.innerForm_SetTime1
        Me.label_supply_stime5.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_stime5.BorderColor = System.Drawing.Color.Black
        Me.label_supply_stime5.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_stime5.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_stime5.ForeColor = System.Drawing.Color.Gold
        Me.label_supply_stime5.LineSpacing = 0.0!
        Me.label_supply_stime5.Location = New System.Drawing.Point(176, 231)
        Me.label_supply_stime5.Name = "label_supply_stime5"
        Me.label_supply_stime5.OverlapOptimize = True
        Me.label_supply_stime5.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_stime5.Radius = 3
        Me.label_supply_stime5.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_stime5.Size = New System.Drawing.Size(51, 25)
        Me.label_supply_stime5.TabIndex = 215
        Me.label_supply_stime5.Text = "10:20"
        Me.label_supply_stime5.TextColor = System.Drawing.Color.Red
        Me.label_supply_stime5.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_stime5.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_stime5.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_stime5.Wordwrap = False
        '
        'label_supply_stime4
        '
        Me.label_supply_stime4.BackGround = Me.innerForm_SetTime1
        Me.label_supply_stime4.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_stime4.BorderColor = System.Drawing.Color.Black
        Me.label_supply_stime4.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_stime4.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_stime4.ForeColor = System.Drawing.Color.Gold
        Me.label_supply_stime4.LineSpacing = 0.0!
        Me.label_supply_stime4.Location = New System.Drawing.Point(176, 201)
        Me.label_supply_stime4.Name = "label_supply_stime4"
        Me.label_supply_stime4.OverlapOptimize = True
        Me.label_supply_stime4.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_stime4.Radius = 3
        Me.label_supply_stime4.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_stime4.Size = New System.Drawing.Size(51, 25)
        Me.label_supply_stime4.TabIndex = 214
        Me.label_supply_stime4.Text = "10:20"
        Me.label_supply_stime4.TextColor = System.Drawing.Color.Red
        Me.label_supply_stime4.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_stime4.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_stime4.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_stime4.Wordwrap = False
        '
        'label_supply_stime3
        '
        Me.label_supply_stime3.BackGround = Me.innerForm_SetTime1
        Me.label_supply_stime3.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_stime3.BorderColor = System.Drawing.Color.Black
        Me.label_supply_stime3.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_stime3.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_stime3.ForeColor = System.Drawing.Color.Gold
        Me.label_supply_stime3.LineSpacing = 0.0!
        Me.label_supply_stime3.Location = New System.Drawing.Point(176, 171)
        Me.label_supply_stime3.Name = "label_supply_stime3"
        Me.label_supply_stime3.OverlapOptimize = True
        Me.label_supply_stime3.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_stime3.Radius = 3
        Me.label_supply_stime3.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_stime3.Size = New System.Drawing.Size(51, 25)
        Me.label_supply_stime3.TabIndex = 213
        Me.label_supply_stime3.Text = "10:20"
        Me.label_supply_stime3.TextColor = System.Drawing.Color.Red
        Me.label_supply_stime3.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_stime3.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_stime3.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_stime3.Wordwrap = False
        '
        'label_supply_stime2
        '
        Me.label_supply_stime2.BackGround = Me.innerForm_SetTime1
        Me.label_supply_stime2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_stime2.BorderColor = System.Drawing.Color.Black
        Me.label_supply_stime2.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_stime2.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_stime2.ForeColor = System.Drawing.Color.Gold
        Me.label_supply_stime2.LineSpacing = 0.0!
        Me.label_supply_stime2.Location = New System.Drawing.Point(176, 141)
        Me.label_supply_stime2.Name = "label_supply_stime2"
        Me.label_supply_stime2.OverlapOptimize = True
        Me.label_supply_stime2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_stime2.Radius = 3
        Me.label_supply_stime2.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_stime2.Size = New System.Drawing.Size(51, 25)
        Me.label_supply_stime2.TabIndex = 212
        Me.label_supply_stime2.Text = "10:20"
        Me.label_supply_stime2.TextColor = System.Drawing.Color.Red
        Me.label_supply_stime2.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_stime2.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_stime2.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_stime2.Wordwrap = False
        '
        'label_supply_stime1
        '
        Me.label_supply_stime1.BackGround = Me.innerForm_SetTime1
        Me.label_supply_stime1.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_stime1.BorderColor = System.Drawing.Color.Black
        Me.label_supply_stime1.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply_stime1.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply_stime1.ForeColor = System.Drawing.Color.Gold
        Me.label_supply_stime1.LineSpacing = 0.0!
        Me.label_supply_stime1.Location = New System.Drawing.Point(176, 111)
        Me.label_supply_stime1.Name = "label_supply_stime1"
        Me.label_supply_stime1.OverlapOptimize = True
        Me.label_supply_stime1.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply_stime1.Radius = 3
        Me.label_supply_stime1.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply_stime1.Size = New System.Drawing.Size(51, 25)
        Me.label_supply_stime1.TabIndex = 211
        Me.label_supply_stime1.Text = "10:20"
        Me.label_supply_stime1.TextColor = System.Drawing.Color.Red
        Me.label_supply_stime1.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply_stime1.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply_stime1.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply_stime1.Wordwrap = False
        '
        'cb_supply_AmountControl
        '
        Me.cb_supply_AmountControl.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_AmountControl.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_AmountControl.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_AmountControl.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_AmountControl.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_AmountControl.CheckBoxSymbolSize = 21
        Me.cb_supply_AmountControl.Checked = False
        Me.cb_supply_AmountControl.CheckLineWidth = 3
        Me.cb_supply_AmountControl.ImageCheckBox = Nothing
        Me.cb_supply_AmountControl.ImageUnCheckBox = Nothing
        Me.cb_supply_AmountControl.Location = New System.Drawing.Point(63, 310)
        Me.cb_supply_AmountControl.Name = "cb_supply_AmountControl"
        Me.cb_supply_AmountControl.OverlapOptimize = True
        Me.cb_supply_AmountControl.Size = New System.Drawing.Size(26, 26)
        Me.cb_supply_AmountControl.TabIndex = 210
        Me.cb_supply_AmountControl.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_AmountControl.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_AmountControl.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'SmartPictureBox13
        '
        Me.SmartPictureBox13.AnimationGIF = Nothing
        Me.SmartPictureBox13.BackGround = Nothing
        Me.SmartPictureBox13.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(145, Byte), Integer), CType(CType(6, Byte), Integer))
        Me.SmartPictureBox13.Image = Nothing
        Me.SmartPictureBox13.ImageType = SmartX.SmartPictureBox.ImageTypes.Normal
        Me.SmartPictureBox13.IncrementType = SmartX.SmartPictureBox.IncrementTypes.RingCount
        Me.SmartPictureBox13.Interval = 100
        Me.SmartPictureBox13.Location = New System.Drawing.Point(90, 269)
        Me.SmartPictureBox13.Name = "SmartPictureBox13"
        Me.SmartPictureBox13.OverlapOptimize = True
        Me.SmartPictureBox13.Size = New System.Drawing.Size(12, 20)
        Me.SmartPictureBox13.SizeMode = SmartX.SmartPictureBox.PictureBoxSizeMode.ResizeControl
        Me.SmartPictureBox13.TabIndex = 172
        Me.SmartPictureBox13.Text = "SmartPictureBox13"
        Me.SmartPictureBox13.TextColor = System.Drawing.Color.Black
        Me.SmartPictureBox13.TextColorDisable = System.Drawing.Color.Gray
        '
        'SmartPictureBox12
        '
        Me.SmartPictureBox12.AnimationGIF = Nothing
        Me.SmartPictureBox12.BackGround = Nothing
        Me.SmartPictureBox12.BackGroundColor = System.Drawing.Color.Lime
        Me.SmartPictureBox12.Image = Nothing
        Me.SmartPictureBox12.ImageType = SmartX.SmartPictureBox.ImageTypes.Normal
        Me.SmartPictureBox12.IncrementType = SmartX.SmartPictureBox.IncrementTypes.RingCount
        Me.SmartPictureBox12.Interval = 100
        Me.SmartPictureBox12.Location = New System.Drawing.Point(37, 270)
        Me.SmartPictureBox12.Name = "SmartPictureBox12"
        Me.SmartPictureBox12.OverlapOptimize = True
        Me.SmartPictureBox12.Size = New System.Drawing.Size(12, 20)
        Me.SmartPictureBox12.SizeMode = SmartX.SmartPictureBox.PictureBoxSizeMode.ResizeControl
        Me.SmartPictureBox12.TabIndex = 171
        Me.SmartPictureBox12.Text = "SmartPictureBox12"
        Me.SmartPictureBox12.TextColor = System.Drawing.Color.Black
        Me.SmartPictureBox12.TextColorDisable = System.Drawing.Color.Gray
        '
        'cb_supply_area12
        '
        Me.cb_supply_area12.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_area12.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_area12.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_area12.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_area12.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_area12.CheckBoxSymbolSize = 18
        Me.cb_supply_area12.Checked = False
        Me.cb_supply_area12.CheckLineWidth = 3
        Me.cb_supply_area12.ImageCheckBox = Nothing
        Me.cb_supply_area12.ImageUnCheckBox = Nothing
        Me.cb_supply_area12.Location = New System.Drawing.Point(97, 235)
        Me.cb_supply_area12.Name = "cb_supply_area12"
        Me.cb_supply_area12.OverlapOptimize = True
        Me.cb_supply_area12.Size = New System.Drawing.Size(40, 23)
        Me.cb_supply_area12.TabIndex = 169
        Me.cb_supply_area12.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_area12.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_area12.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_area11
        '
        Me.cb_supply_area11.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_area11.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_area11.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_area11.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_area11.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_area11.CheckBoxSymbolSize = 18
        Me.cb_supply_area11.Checked = False
        Me.cb_supply_area11.CheckLineWidth = 3
        Me.cb_supply_area11.ImageCheckBox = Nothing
        Me.cb_supply_area11.ImageUnCheckBox = Nothing
        Me.cb_supply_area11.Location = New System.Drawing.Point(97, 203)
        Me.cb_supply_area11.Name = "cb_supply_area11"
        Me.cb_supply_area11.OverlapOptimize = True
        Me.cb_supply_area11.Size = New System.Drawing.Size(40, 23)
        Me.cb_supply_area11.TabIndex = 167
        Me.cb_supply_area11.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_area11.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_area11.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_area10
        '
        Me.cb_supply_area10.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_area10.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_area10.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_area10.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_area10.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_area10.CheckBoxSymbolSize = 18
        Me.cb_supply_area10.Checked = False
        Me.cb_supply_area10.CheckLineWidth = 3
        Me.cb_supply_area10.ImageCheckBox = Nothing
        Me.cb_supply_area10.ImageUnCheckBox = Nothing
        Me.cb_supply_area10.Location = New System.Drawing.Point(97, 170)
        Me.cb_supply_area10.Name = "cb_supply_area10"
        Me.cb_supply_area10.OverlapOptimize = True
        Me.cb_supply_area10.Size = New System.Drawing.Size(40, 23)
        Me.cb_supply_area10.TabIndex = 165
        Me.cb_supply_area10.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_area10.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_area10.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_area9
        '
        Me.cb_supply_area9.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_area9.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_area9.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_area9.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_area9.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_area9.CheckBoxSymbolSize = 18
        Me.cb_supply_area9.Checked = False
        Me.cb_supply_area9.CheckLineWidth = 3
        Me.cb_supply_area9.ImageCheckBox = Nothing
        Me.cb_supply_area9.ImageUnCheckBox = Nothing
        Me.cb_supply_area9.Location = New System.Drawing.Point(97, 138)
        Me.cb_supply_area9.Name = "cb_supply_area9"
        Me.cb_supply_area9.OverlapOptimize = True
        Me.cb_supply_area9.Size = New System.Drawing.Size(40, 23)
        Me.cb_supply_area9.TabIndex = 163
        Me.cb_supply_area9.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_area9.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_area9.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_area8
        '
        Me.cb_supply_area8.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_area8.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_area8.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_area8.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_area8.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_area8.CheckBoxSymbolSize = 18
        Me.cb_supply_area8.Checked = False
        Me.cb_supply_area8.CheckLineWidth = 3
        Me.cb_supply_area8.ImageCheckBox = Nothing
        Me.cb_supply_area8.ImageUnCheckBox = Nothing
        Me.cb_supply_area8.Location = New System.Drawing.Point(97, 105)
        Me.cb_supply_area8.Name = "cb_supply_area8"
        Me.cb_supply_area8.OverlapOptimize = True
        Me.cb_supply_area8.Size = New System.Drawing.Size(40, 23)
        Me.cb_supply_area8.TabIndex = 161
        Me.cb_supply_area8.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_area8.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_area8.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_area7
        '
        Me.cb_supply_area7.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_area7.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_area7.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_area7.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_area7.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_area7.CheckBoxSymbolSize = 18
        Me.cb_supply_area7.Checked = False
        Me.cb_supply_area7.CheckLineWidth = 3
        Me.cb_supply_area7.ImageCheckBox = Nothing
        Me.cb_supply_area7.ImageUnCheckBox = Nothing
        Me.cb_supply_area7.Location = New System.Drawing.Point(97, 73)
        Me.cb_supply_area7.Name = "cb_supply_area7"
        Me.cb_supply_area7.OverlapOptimize = True
        Me.cb_supply_area7.Size = New System.Drawing.Size(40, 23)
        Me.cb_supply_area7.TabIndex = 159
        Me.cb_supply_area7.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_area7.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_area7.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_area6
        '
        Me.cb_supply_area6.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_area6.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_area6.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_area6.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_area6.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_area6.CheckBoxSymbolSize = 18
        Me.cb_supply_area6.Checked = False
        Me.cb_supply_area6.CheckLineWidth = 3
        Me.cb_supply_area6.ImageCheckBox = Nothing
        Me.cb_supply_area6.ImageUnCheckBox = Nothing
        Me.cb_supply_area6.Location = New System.Drawing.Point(28, 235)
        Me.cb_supply_area6.Name = "cb_supply_area6"
        Me.cb_supply_area6.OverlapOptimize = True
        Me.cb_supply_area6.Size = New System.Drawing.Size(40, 23)
        Me.cb_supply_area6.TabIndex = 157
        Me.cb_supply_area6.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_area6.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_area6.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_area5
        '
        Me.cb_supply_area5.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_area5.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_area5.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_area5.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_area5.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_area5.CheckBoxSymbolSize = 18
        Me.cb_supply_area5.Checked = False
        Me.cb_supply_area5.CheckLineWidth = 3
        Me.cb_supply_area5.ImageCheckBox = Nothing
        Me.cb_supply_area5.ImageUnCheckBox = Nothing
        Me.cb_supply_area5.Location = New System.Drawing.Point(28, 203)
        Me.cb_supply_area5.Name = "cb_supply_area5"
        Me.cb_supply_area5.OverlapOptimize = True
        Me.cb_supply_area5.Size = New System.Drawing.Size(40, 23)
        Me.cb_supply_area5.TabIndex = 155
        Me.cb_supply_area5.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_area5.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_area5.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_area4
        '
        Me.cb_supply_area4.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_area4.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_area4.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_area4.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_area4.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_area4.CheckBoxSymbolSize = 18
        Me.cb_supply_area4.Checked = False
        Me.cb_supply_area4.CheckLineWidth = 3
        Me.cb_supply_area4.ImageCheckBox = Nothing
        Me.cb_supply_area4.ImageUnCheckBox = Nothing
        Me.cb_supply_area4.Location = New System.Drawing.Point(28, 170)
        Me.cb_supply_area4.Name = "cb_supply_area4"
        Me.cb_supply_area4.OverlapOptimize = True
        Me.cb_supply_area4.Size = New System.Drawing.Size(40, 23)
        Me.cb_supply_area4.TabIndex = 153
        Me.cb_supply_area4.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_area4.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_area4.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_area3
        '
        Me.cb_supply_area3.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_area3.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_area3.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_area3.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_area3.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_area3.CheckBoxSymbolSize = 18
        Me.cb_supply_area3.Checked = False
        Me.cb_supply_area3.CheckLineWidth = 3
        Me.cb_supply_area3.ImageCheckBox = Nothing
        Me.cb_supply_area3.ImageUnCheckBox = Nothing
        Me.cb_supply_area3.Location = New System.Drawing.Point(28, 138)
        Me.cb_supply_area3.Name = "cb_supply_area3"
        Me.cb_supply_area3.OverlapOptimize = True
        Me.cb_supply_area3.Size = New System.Drawing.Size(40, 23)
        Me.cb_supply_area3.TabIndex = 151
        Me.cb_supply_area3.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_area3.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_area3.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_area2
        '
        Me.cb_supply_area2.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_area2.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_area2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_area2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_area2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_area2.CheckBoxSymbolSize = 18
        Me.cb_supply_area2.Checked = False
        Me.cb_supply_area2.CheckLineWidth = 3
        Me.cb_supply_area2.ImageCheckBox = Nothing
        Me.cb_supply_area2.ImageUnCheckBox = Nothing
        Me.cb_supply_area2.Location = New System.Drawing.Point(28, 105)
        Me.cb_supply_area2.Name = "cb_supply_area2"
        Me.cb_supply_area2.OverlapOptimize = True
        Me.cb_supply_area2.Size = New System.Drawing.Size(40, 23)
        Me.cb_supply_area2.TabIndex = 149
        Me.cb_supply_area2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_area2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_area2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_supply_area1
        '
        Me.cb_supply_area1.BackGround = Me.innerForm_SetTime1
        Me.cb_supply_area1.BackGroundColor = System.Drawing.Color.White
        Me.cb_supply_area1.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_supply_area1.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_supply_area1.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_supply_area1.CheckBoxSymbolSize = 18
        Me.cb_supply_area1.Checked = False
        Me.cb_supply_area1.CheckLineWidth = 3
        Me.cb_supply_area1.ImageCheckBox = Nothing
        Me.cb_supply_area1.ImageUnCheckBox = Nothing
        Me.cb_supply_area1.Location = New System.Drawing.Point(28, 73)
        Me.cb_supply_area1.Name = "cb_supply_area1"
        Me.cb_supply_area1.OverlapOptimize = True
        Me.cb_supply_area1.Size = New System.Drawing.Size(40, 23)
        Me.cb_supply_area1.TabIndex = 147
        Me.cb_supply_area1.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_supply_area1.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_supply_area1.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'btn_Down
        '
        Me.btn_Down.BackGround = Nothing
        Me.btn_Down.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_Down.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_Down.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_Down.ButtonImageAutoSize = True
        Me.btn_Down.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_Down.ButtonText = ""
        Me.btn_Down.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_Down.GroupID = 0
        Me.btn_Down.ImageDisable = Nothing
        Me.btn_Down.ImageDown = CType(resources.GetObject("btn_Down.ImageDown"), System.Drawing.Image)
        Me.btn_Down.ImageUp = CType(resources.GetObject("btn_Down.ImageUp"), System.Drawing.Image)
        Me.btn_Down.Location = New System.Drawing.Point(560, 415)
        Me.btn_Down.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_Down.Name = "btn_Down"
        Me.btn_Down.NestedClickEventPrevent = False
        Me.btn_Down.OutlinePixel = 2
        Me.btn_Down.OverlapOptimize = True
        Me.btn_Down.RepeatInterval = 100
        Me.btn_Down.RepeatIntervalAccelerate = Nothing
        Me.btn_Down.RoundSize = 10
        Me.btn_Down.SafeInterval = 100
        Me.btn_Down.Size = New System.Drawing.Size(53, 58)
        Me.btn_Down.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.btn_Down.TabIndex = 127
        Me.btn_Down.Text = Nothing
        Me.btn_Down.TextColor = System.Drawing.Color.White
        Me.btn_Down.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_Down.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_Down.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_Down.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_Up
        '
        Me.btn_Up.BackGround = Nothing
        Me.btn_Up.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_Up.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_Up.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_Up.ButtonImageAutoSize = True
        Me.btn_Up.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_Up.ButtonText = ""
        Me.btn_Up.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_Up.GroupID = 0
        Me.btn_Up.ImageDisable = Nothing
        Me.btn_Up.ImageDown = CType(resources.GetObject("btn_Up.ImageDown"), System.Drawing.Image)
        Me.btn_Up.ImageUp = CType(resources.GetObject("btn_Up.ImageUp"), System.Drawing.Image)
        Me.btn_Up.Location = New System.Drawing.Point(505, 415)
        Me.btn_Up.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_Up.Name = "btn_Up"
        Me.btn_Up.NestedClickEventPrevent = False
        Me.btn_Up.OutlinePixel = 2
        Me.btn_Up.OverlapOptimize = True
        Me.btn_Up.RepeatInterval = 100
        Me.btn_Up.RepeatIntervalAccelerate = Nothing
        Me.btn_Up.RoundSize = 10
        Me.btn_Up.SafeInterval = 100
        Me.btn_Up.Size = New System.Drawing.Size(53, 58)
        Me.btn_Up.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.btn_Up.TabIndex = 126
        Me.btn_Up.Text = Nothing
        Me.btn_Up.TextColor = System.Drawing.Color.White
        Me.btn_Up.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_Up.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_Up.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_Up.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_Back
        '
        Me.btn_Back.BackGround = Nothing
        Me.btn_Back.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_Back.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_Back.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_Back.ButtonImageAutoSize = True
        Me.btn_Back.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_Back.ButtonText = ""
        Me.btn_Back.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_Back.GroupID = 0
        Me.btn_Back.ImageDisable = Nothing
        Me.btn_Back.ImageDown = CType(resources.GetObject("btn_Back.ImageDown"), System.Drawing.Image)
        Me.btn_Back.ImageUp = CType(resources.GetObject("btn_Back.ImageUp"), System.Drawing.Image)
        Me.btn_Back.Location = New System.Drawing.Point(709, 415)
        Me.btn_Back.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_Back.Name = "btn_Back"
        Me.btn_Back.NestedClickEventPrevent = False
        Me.btn_Back.OutlinePixel = 2
        Me.btn_Back.OverlapOptimize = True
        Me.btn_Back.RepeatInterval = 200
        Me.btn_Back.RepeatIntervalAccelerate = Nothing
        Me.btn_Back.RoundSize = 10
        Me.btn_Back.SafeInterval = 200
        Me.btn_Back.Size = New System.Drawing.Size(83, 58)
        Me.btn_Back.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_Back.TabIndex = 124
        Me.btn_Back.Text = Nothing
        Me.btn_Back.TextColor = System.Drawing.Color.White
        Me.btn_Back.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_Back.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_Back.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_Back.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_Save
        '
        Me.btn_Save.BackGround = Nothing
        Me.btn_Save.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_Save.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_Save.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_Save.ButtonImageAutoSize = True
        Me.btn_Save.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_Save.ButtonText = ""
        Me.btn_Save.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_Save.GroupID = 0
        Me.btn_Save.ImageDisable = Nothing
        Me.btn_Save.ImageDown = CType(resources.GetObject("btn_Save.ImageDown"), System.Drawing.Image)
        Me.btn_Save.ImageUp = CType(resources.GetObject("btn_Save.ImageUp"), System.Drawing.Image)
        Me.btn_Save.Location = New System.Drawing.Point(637, 415)
        Me.btn_Save.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_Save.Name = "btn_Save"
        Me.btn_Save.NestedClickEventPrevent = False
        Me.btn_Save.OutlinePixel = 2
        Me.btn_Save.OverlapOptimize = True
        Me.btn_Save.RepeatInterval = 200
        Me.btn_Save.RepeatIntervalAccelerate = Nothing
        Me.btn_Save.RoundSize = 10
        Me.btn_Save.SafeInterval = 200
        Me.btn_Save.Size = New System.Drawing.Size(67, 58)
        Me.btn_Save.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_Save.TabIndex = 123
        Me.btn_Save.Text = Nothing
        Me.btn_Save.TextColor = System.Drawing.Color.White
        Me.btn_Save.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_Save.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_Save.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_Save.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'Set_Control_Time
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.AutoScroll = True
        Me.ClientSize = New System.Drawing.Size(1798, 1092)
        Me.ControlBox = False
        Me.Controls.Add(Me.innerForm_SetTime2)
        Me.Controls.Add(Me.innerForm_SetTime1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Name = "Set_Control_Time"
        Me.Text = "Set_Control_Time"
        Me.innerForm_SetTime2.ResumeLayout(False)
        Me.innerForm_SetTime1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents innerForm_SetTime1 As SmartX.SmartInnerForm
    Friend WithEvents cb_supply_area1 As SmartX.SmartCheckBox
    Friend WithEvents btn_Down As SmartX.SmartButton
    Friend WithEvents btn_Up As SmartX.SmartButton
    Friend WithEvents btn_Back As SmartX.SmartButton
    Friend WithEvents btn_Save As SmartX.SmartButton
    Friend WithEvents SmartPictureBox13 As SmartX.SmartPictureBox
    Friend WithEvents SmartPictureBox12 As SmartX.SmartPictureBox
    Friend WithEvents cb_supply_area12 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_area11 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_area10 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_area9 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_area8 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_area7 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_area6 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_area5 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_area4 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_area3 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_area2 As SmartX.SmartCheckBox
    Friend WithEvents cb_onlyWater_10_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_onlyWater_9_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_onlyWater_8_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_onlyWater_7_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_onlyWater_6_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_onlyWater_3_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_onlyWater_5_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_onlyWater_2_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_onlyWater_4_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_onlyWater_1_2 As SmartX.SmartCheckBox
    Friend WithEvents label_supply_Amount10_2 As SmartX.SmartLabel
    Friend WithEvents label_supply_Amount9_2 As SmartX.SmartLabel
    Friend WithEvents label_supply_Amount8_2 As SmartX.SmartLabel
    Friend WithEvents label_supply_Amount7_2 As SmartX.SmartLabel
    Friend WithEvents label_supply_Amount6_2 As SmartX.SmartLabel
    Friend WithEvents label_supply_Amount5_2 As SmartX.SmartLabel
    Friend WithEvents label_supply_Amount4_2 As SmartX.SmartLabel
    Friend WithEvents label_supply_Amount3_2 As SmartX.SmartLabel
    Friend WithEvents label_supply_Amount2_2 As SmartX.SmartLabel
    Friend WithEvents label_supply_Amount1_2 As SmartX.SmartLabel
    Friend WithEvents cb_supply_time_area10_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_time_area9_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_time_area8_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_time_area7_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_time_area6_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_time_area3_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_time_area5_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_time_area2_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_time_area4_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_time_area1_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_onlyWater_10 As SmartX.SmartCheckBox
    Friend WithEvents cb_onlyWater_9 As SmartX.SmartCheckBox
    Friend WithEvents cb_onlyWater_8 As SmartX.SmartCheckBox
    Friend WithEvents cb_onlyWater_7 As SmartX.SmartCheckBox
    Friend WithEvents cb_onlyWater_6 As SmartX.SmartCheckBox
    Friend WithEvents cb_onlyWater_3 As SmartX.SmartCheckBox
    Friend WithEvents cb_onlyWater_5 As SmartX.SmartCheckBox
    Friend WithEvents cb_onlyWater_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_onlyWater_4 As SmartX.SmartCheckBox
    Friend WithEvents cb_onlyWater_1 As SmartX.SmartCheckBox
    Friend WithEvents label_supply_Amount10 As SmartX.SmartLabel
    Friend WithEvents label_supply_Amount9 As SmartX.SmartLabel
    Friend WithEvents label_supply_Amount8 As SmartX.SmartLabel
    Friend WithEvents label_supply_Amount7 As SmartX.SmartLabel
    Friend WithEvents label_supply_Amount6 As SmartX.SmartLabel
    Friend WithEvents label_supply_Amount5 As SmartX.SmartLabel
    Friend WithEvents label_supply_Amount4 As SmartX.SmartLabel
    Friend WithEvents label_supply_Amount3 As SmartX.SmartLabel
    Friend WithEvents label_supply_Amount2 As SmartX.SmartLabel
    Friend WithEvents label_supply_Amount1 As SmartX.SmartLabel
    Friend WithEvents cb_supply_time_area10 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_time_area9 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_time_area8 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_time_area7 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_time_area6 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_time_area3 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_time_area5 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_time_area2 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_time_area4 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_time_area1 As SmartX.SmartCheckBox
    Friend WithEvents label_supply_stime10 As SmartX.SmartLabel
    Friend WithEvents label_supply_stime9 As SmartX.SmartLabel
    Friend WithEvents label_supply_stime8 As SmartX.SmartLabel
    Friend WithEvents label_supply_stime7 As SmartX.SmartLabel
    Friend WithEvents label_supply_stime6 As SmartX.SmartLabel
    Friend WithEvents label_supply_stime5 As SmartX.SmartLabel
    Friend WithEvents label_supply_stime4 As SmartX.SmartLabel
    Friend WithEvents label_supply_stime3 As SmartX.SmartLabel
    Friend WithEvents label_supply_stime2 As SmartX.SmartLabel
    Friend WithEvents label_supply_stime1 As SmartX.SmartLabel
    Friend WithEvents cb_supply_AmountControl As SmartX.SmartCheckBox
    Friend WithEvents innerForm_SetTime2 As SmartX.SmartInnerForm
    Friend WithEvents cb_supply_AmountControl_2 As SmartX.SmartCheckBox
    Friend WithEvents label_supply_End_Time As SmartX.SmartLabel
    Friend WithEvents pb_supply_area12_4 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_supply_area11_4 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_supply_area10_4 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_supply_area9_4 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_supply_area8_4 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_supply_area7_4 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_supply_area6_4 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_supply_area5_4 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_supply_area4_4 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_supply_area3_4 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_supply_area2_4 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_supply_area1_4 As System.Windows.Forms.PictureBox
    Friend WithEvents PictureBox2 As System.Windows.Forms.PictureBox
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents label_supply_Meter_B As SmartX.SmartLabel
    Friend WithEvents label_Sunset_D_4 As SmartX.SmartLabel
    Friend WithEvents label_Sunrise_D_4 As SmartX.SmartLabel
    Friend WithEvents label_supply_Meter_A As SmartX.SmartLabel
    Friend WithEvents label_Time_D_4 As SmartX.SmartLabel
    Friend WithEvents cb_supply_area1_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_area7_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_area6_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_area10_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_area2_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_area4_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_area8_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_area11_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_area3_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_area5_2 As SmartX.SmartCheckBox
    Friend WithEvents label_supply_Start_Time As SmartX.SmartLabel
    Friend WithEvents cb_supply_area9_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_area12_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_onlyWater_20_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_onlyWater_19_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_onlyWater_18_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_onlyWater_17_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_onlyWater_16_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_onlyWater_15_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_onlyWater_12_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_onlyWater_14_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_onlyWater_11_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_onlyWater_13_2 As SmartX.SmartCheckBox
    Friend WithEvents label_supply_Amount20_2 As SmartX.SmartLabel
    Friend WithEvents label_supply_Amount19_2 As SmartX.SmartLabel
    Friend WithEvents label_supply_Amount18_2 As SmartX.SmartLabel
    Friend WithEvents label_supply_Amount17_2 As SmartX.SmartLabel
    Friend WithEvents label_supply_Amount16_2 As SmartX.SmartLabel
    Friend WithEvents label_supply_Amount15_2 As SmartX.SmartLabel
    Friend WithEvents label_supply_Amount14_2 As SmartX.SmartLabel
    Friend WithEvents label_supply_Amount13_2 As SmartX.SmartLabel
    Friend WithEvents label_supply_Amount12_2 As SmartX.SmartLabel
    Friend WithEvents label_supply_Amount11_2 As SmartX.SmartLabel
    Friend WithEvents cb_supply_time_area20_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_time_area19_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_time_area18_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_time_area17_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_time_area16_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_time_area15_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_time_area12_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_time_area14_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_time_area11_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_time_area13_2 As SmartX.SmartCheckBox
    Friend WithEvents cb_onlyWater_20 As SmartX.SmartCheckBox
    Friend WithEvents cb_onlyWater_19 As SmartX.SmartCheckBox
    Friend WithEvents cb_onlyWater_18 As SmartX.SmartCheckBox
    Friend WithEvents cb_onlyWater_17 As SmartX.SmartCheckBox
    Friend WithEvents cb_onlyWater_16 As SmartX.SmartCheckBox
    Friend WithEvents cb_onlyWater_15 As SmartX.SmartCheckBox
    Friend WithEvents cb_onlyWater_12 As SmartX.SmartCheckBox
    Friend WithEvents cb_onlyWater_14 As SmartX.SmartCheckBox
    Friend WithEvents cb_onlyWater_11 As SmartX.SmartCheckBox
    Friend WithEvents cb_onlyWater_13 As SmartX.SmartCheckBox
    Friend WithEvents label_supply_Amount20 As SmartX.SmartLabel
    Friend WithEvents label_supply_Amount19 As SmartX.SmartLabel
    Friend WithEvents label_supply_stime20 As SmartX.SmartLabel
    Friend WithEvents label_supply_stime19 As SmartX.SmartLabel
    Friend WithEvents label_supply_Amount18 As SmartX.SmartLabel
    Friend WithEvents label_supply_Amount17 As SmartX.SmartLabel
    Friend WithEvents label_supply_Amount16 As SmartX.SmartLabel
    Friend WithEvents label_supply_Amount15 As SmartX.SmartLabel
    Friend WithEvents label_supply_Amount14 As SmartX.SmartLabel
    Friend WithEvents label_supply_Amount13 As SmartX.SmartLabel
    Friend WithEvents label_supply_Amount12 As SmartX.SmartLabel
    Friend WithEvents label_supply_Amount11 As SmartX.SmartLabel
    Friend WithEvents label_supply_stime18 As SmartX.SmartLabel
    Friend WithEvents label_supply_stime17 As SmartX.SmartLabel
    Friend WithEvents label_supply_stime16 As SmartX.SmartLabel
    Friend WithEvents label_supply_stime15 As SmartX.SmartLabel
    Friend WithEvents label_supply_stime14 As SmartX.SmartLabel
    Friend WithEvents label_supply_stime13 As SmartX.SmartLabel
    Friend WithEvents label_supply_stime12 As SmartX.SmartLabel
    Friend WithEvents label_supply_stime11 As SmartX.SmartLabel
    Friend WithEvents cb_supply_time_area20 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_time_area19 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_time_area18 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_time_area17 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_time_area16 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_time_area15 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_time_area12 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_time_area14 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_time_area11 As SmartX.SmartCheckBox
    Friend WithEvents cb_supply_time_area13 As SmartX.SmartCheckBox
    Friend WithEvents label_Sunset_D_2 As SmartX.SmartLabel
    Friend WithEvents label_Sunrise_D_2 As SmartX.SmartLabel
    Friend WithEvents label_Time_D_2 As SmartX.SmartLabel
    Friend WithEvents btn_Down_2 As SmartX.SmartButton
    Friend WithEvents btn_Up_2 As SmartX.SmartButton
    Friend WithEvents btn_Back_2 As SmartX.SmartButton
    Friend WithEvents btn_Save_2 As SmartX.SmartButton
    Friend WithEvents SmartTimer1 As SmartX.SmartTimer
    Friend WithEvents label_supply_Time As SmartX.SmartLabel
    Friend WithEvents cb_onlyWater_B As SmartX.SmartCheckBox
    Friend WithEvents cb_onlyWater_A As SmartX.SmartCheckBox
    Friend WithEvents cb_SupplyCheck_B As SmartX.SmartCheckBox
    Friend WithEvents cb_SupplyCheck_A As SmartX.SmartCheckBox
    Friend WithEvents cb_sunset_check As SmartX.SmartCheckBox
    Friend WithEvents cb_sunrize_check As SmartX.SmartCheckBox
    Friend WithEvents lb_sunrize_time As SmartX.SmartLabel
    Friend WithEvents lb_sunset_time As SmartX.SmartLabel
    Friend WithEvents cb_sunset_BA As SmartX.SmartCheckBox
    Friend WithEvents cb_sunrize_BA As SmartX.SmartCheckBox
    Friend WithEvents lb_sunrize_calc As SmartX.SmartLabel
    Friend WithEvents lb_sunset_calc As SmartX.SmartLabel
    Friend WithEvents pb_supply_area12_2 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_supply_area11_2 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_supply_area10_2 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_supply_area9_2 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_supply_area8_2 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_supply_area7_2 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_supply_area6_2 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_supply_area5_2 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_supply_area4_2 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_supply_area3_2 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_supply_area2_2 As System.Windows.Forms.PictureBox
    Friend WithEvents pb_supply_area1_2 As System.Windows.Forms.PictureBox
End Class
