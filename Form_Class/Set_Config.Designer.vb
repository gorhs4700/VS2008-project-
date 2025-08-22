<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Public Class Set_Config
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Set_Config))
        Me.SmartConfigs1 = New SmartX.SmartConfigs
        Me.SmartFile1 = New SmartX.SmartFile
        Me.Timer1 = New System.Windows.Forms.Timer
        Me.gb_pHSetting = New SmartX.SmartGroupBox
        Me.btn_ph_init = New System.Windows.Forms.Button
        Me.lb_ph_highSetting = New SmartX.SmartLabel
        Me.lb_ph_lowSetting = New SmartX.SmartLabel
        Me.SmartLabel5 = New SmartX.SmartLabel
        Me.SmartLabel6 = New SmartX.SmartLabel
        Me.btn_ph_high = New System.Windows.Forms.Button
        Me.btn_ph_low = New System.Windows.Forms.Button
        Me.btn_ph_ok = New System.Windows.Forms.Button
        Me.gb_ECSetting = New SmartX.SmartGroupBox
        Me.btn_ec_init = New System.Windows.Forms.Button
        Me.lb_ec_highSetting = New SmartX.SmartLabel
        Me.lb_ec_lowSetting = New SmartX.SmartLabel
        Me.SmartLabel2 = New SmartX.SmartLabel
        Me.SmartLabel1 = New SmartX.SmartLabel
        Me.btn_ec_high = New System.Windows.Forms.Button
        Me.btn_ec_low = New System.Windows.Forms.Button
        Me.btn_ec_ok = New System.Windows.Forms.Button
        Me.inner_DeviceTest = New SmartX.SmartInnerForm
        Me.btn_test25 = New SmartX.SmartButton
        Me.btn_test24 = New SmartX.SmartButton
        Me.btn_test23 = New SmartX.SmartButton
        Me.btn_test22 = New SmartX.SmartButton
        Me.btn_test21 = New SmartX.SmartButton
        Me.btn_test20 = New SmartX.SmartButton
        Me.btn_test19 = New SmartX.SmartButton
        Me.btn_test18 = New SmartX.SmartButton
        Me.btn_test17 = New SmartX.SmartButton
        Me.btn_test16 = New SmartX.SmartButton
        Me.btn_test15 = New SmartX.SmartButton
        Me.btn_test14 = New SmartX.SmartButton
        Me.btn_test10 = New SmartX.SmartButton
        Me.btn_test9 = New SmartX.SmartButton
        Me.btn_test8 = New SmartX.SmartButton
        Me.btn_test7 = New SmartX.SmartButton
        Me.btn_test6 = New SmartX.SmartButton
        Me.btn_test5 = New SmartX.SmartButton
        Me.btn_test4 = New SmartX.SmartButton
        Me.btn_test2 = New SmartX.SmartButton
        Me.btn_test3 = New SmartX.SmartButton
        Me.btn_test1 = New SmartX.SmartButton
        Me.btn_back7 = New SmartX.SmartButton
        Me.inner_SetCom = New SmartX.SmartInnerForm
        Me.network_keybord = New SmartX.SmartKeyboard
        Me.radio_N = New SmartX.SmartRadioButton
        Me.form_IpSetting = New SmartX.SmartGroupBox
        Me.txt_etcport = New System.Windows.Forms.TextBox
        Me.txt_etcip = New System.Windows.Forms.TextBox
        Me.label_deviceGateWay = New System.Windows.Forms.TextBox
        Me.label_deviceServer = New System.Windows.Forms.TextBox
        Me.label_networkClose = New SmartX.SmartLabel
        Me.label_networkInit = New SmartX.SmartLabel
        Me.label_devicePort = New System.Windows.Forms.TextBox
        Me.label_deviceSerialNumber = New System.Windows.Forms.TextBox
        Me.label_deviceIp = New System.Windows.Forms.TextBox
        Me.radio_MR = New SmartX.SmartRadioButton
        Me.radio_R = New SmartX.SmartRadioButton
        Me.radio_serverN = New SmartX.SmartRadioButton
        Me.radio_etcServer = New SmartX.SmartRadioButton
        Me.radio_WellsysServerY = New SmartX.SmartRadioButton
        Me.radio_FarmserverY = New SmartX.SmartRadioButton
        Me.cb_password = New SmartX.SmartCheckBox
        Me.btn_num1 = New SmartX.SmartButton
        Me.tb_password = New System.Windows.Forms.TextBox
        Me.btn_networkSetting = New SmartX.SmartButton
        Me.btn_Load = New SmartX.SmartButton
        Me.btn_backUp = New SmartX.SmartButton
        Me.ud_COM = New SmartX.SmartUpDown
        Me.btn_comSave = New SmartX.SmartButton
        Me.btn_sound = New SmartX.SmartButton
        Me.btn_date = New SmartX.SmartButton
        Me.btn_calibration = New SmartX.SmartButton
        Me.btn_save_comset = New SmartX.SmartButton
        Me.btn_back6 = New SmartX.SmartButton
        Me.inner_SetSensorCorrection = New SmartX.SmartInnerForm
        Me.btn_save_correction = New SmartX.SmartButton
        Me.btn_back5 = New SmartX.SmartButton
        Me.cb_AutoUpdate = New SmartX.SmartCheckBox
        Me.ud_MinWatherValueSetting = New SmartX.SmartUpDown
        Me.ud_MaxWatherValueSetting = New SmartX.SmartUpDown
        Me.label_NowSenSerValue = New SmartX.SmartLabel
        Me.label_NowMoistureConTent = New SmartX.SmartLabel
        Me.ud_CO2_correctionV_A = New SmartX.SmartUpDown
        Me.label_CO2_correction_A = New SmartX.SmartLabel
        Me.label_CO2_A = New SmartX.SmartLabel
        Me.ud_rHumidity_correctionV_A = New SmartX.SmartUpDown
        Me.label_rHumidity_correction_A = New SmartX.SmartLabel
        Me.label_rHumidity_A = New SmartX.SmartLabel
        Me.ud_rTemp_correctionV_A = New SmartX.SmartUpDown
        Me.label_rTemp_correction_A = New SmartX.SmartLabel
        Me.label_rTemp_A = New SmartX.SmartLabel
        Me.ud_mTemp_correctionV = New SmartX.SmartUpDown
        Me.label_mTemp_correction = New SmartX.SmartLabel
        Me.label_mTemp = New SmartX.SmartLabel
        Me.ud_solar_correctionV = New SmartX.SmartUpDown
        Me.label_solar_correction = New SmartX.SmartLabel
        Me.label_solar = New SmartX.SmartLabel
        Me.ud_monitorPh_correctionV = New SmartX.SmartUpDown
        Me.label_monitorPh_correction = New SmartX.SmartLabel
        Me.label_monitorPh = New SmartX.SmartLabel
        Me.ud_ph_correctionV = New SmartX.SmartUpDown
        Me.label_ph_correction = New SmartX.SmartLabel
        Me.label_ph = New SmartX.SmartLabel
        Me.ud_ec_correctionV = New SmartX.SmartUpDown
        Me.label_ec_correction = New SmartX.SmartLabel
        Me.label_ec = New SmartX.SmartLabel
        Me.inner_SetAlert = New SmartX.SmartInnerForm
        Me.btn_alam_Clear = New SmartX.SmartButton
        Me.btn_alam_Use = New SmartX.SmartButton
        Me.btn_save_alert = New SmartX.SmartButton
        Me.btn_back4 = New SmartX.SmartButton
        Me.radio_ReStart_N = New SmartX.SmartRadioButton
        Me.radio_ReStart_Y = New SmartX.SmartRadioButton
        Me.radio_FluxWarning_N = New SmartX.SmartRadioButton
        Me.radio_FluxWarning_Y = New SmartX.SmartRadioButton
        Me.radio_LowWaterWarning_N = New SmartX.SmartRadioButton
        Me.radio_LowWaterWarning_Y = New SmartX.SmartRadioButton
        Me.radio_phValue_distinction_N = New SmartX.SmartRadioButton
        Me.radio_phValue_distinction_Y = New SmartX.SmartRadioButton
        Me.radio_pHWarning_N = New SmartX.SmartRadioButton
        Me.radio_pHWarning_Y = New SmartX.SmartRadioButton
        Me.radio_ECWarning_N = New SmartX.SmartRadioButton
        Me.radio_ECWarning_Y = New SmartX.SmartRadioButton
        Me.ud_Restart_Count = New SmartX.SmartUpDown
        Me.ud_Restart_Time = New SmartX.SmartUpDown
        Me.ud_discharge_low = New SmartX.SmartUpDown
        Me.ud_discharge_high = New SmartX.SmartUpDown
        Me.ud_phValue_distinction = New SmartX.SmartUpDown
        Me.ud_ph_low = New SmartX.SmartUpDown
        Me.ud_ph_high = New SmartX.SmartUpDown
        Me.ud_ec_low = New SmartX.SmartUpDown
        Me.ud_ec_high = New SmartX.SmartUpDown
        Me.cb_alam_FluxWarning = New SmartX.SmartCheckBox
        Me.cb_Stop_FluxWarning = New SmartX.SmartCheckBox
        Me.cb_alam_lowWater = New SmartX.SmartCheckBox
        Me.cb_Stop_lowWater = New SmartX.SmartCheckBox
        Me.cb_alam_phValue_distinction = New SmartX.SmartCheckBox
        Me.cb_Stop_phValue_distinction = New SmartX.SmartCheckBox
        Me.cb_alam_ph = New SmartX.SmartCheckBox
        Me.cb_Stop_ph = New SmartX.SmartCheckBox
        Me.cb_alam_ec = New SmartX.SmartCheckBox
        Me.cb_Stop_ec = New SmartX.SmartCheckBox
        Me.inner_SetValve = New SmartX.SmartInnerForm
        Me.cb_agitator_User = New SmartX.SmartCheckBox
        Me.ud_agitator_StopTime = New SmartX.SmartUpDown
        Me.ud_agitator_PlayTime = New SmartX.SmartUpDown
        Me.ud_agitator_EndTime = New SmartX.SmartUpDown
        Me.btn_save_valve = New SmartX.SmartButton
        Me.btn_back3 = New SmartX.SmartButton
        Me.ud_agitator_StartTime = New SmartX.SmartUpDown
        Me.innerForm_SetBase = New SmartX.SmartInnerForm
        Me.radio_sensor_1 = New SmartX.SmartRadioButton
        Me.radio_sensor_2 = New SmartX.SmartRadioButton
        Me.btn_save_base = New SmartX.SmartButton
        Me.btn_back1 = New SmartX.SmartButton
        Me.cb_sensor_3 = New SmartX.SmartCheckBox
        Me.cb_sensor_2 = New SmartX.SmartCheckBox
        Me.cb_sensor_1 = New SmartX.SmartCheckBox
        Me.ud_supplyInterval = New SmartX.SmartUpDown
        Me.radio_monitorPhSensor_N = New SmartX.SmartRadioButton
        Me.radio_monitorPhSensor_Y = New SmartX.SmartRadioButton
        Me.radio_SupplyCycle_2 = New SmartX.SmartRadioButton
        Me.radio_SupplyCycle_1 = New SmartX.SmartRadioButton
        Me.radio_supply_sec = New SmartX.SmartRadioButton
        Me.radio_supply_min = New SmartX.SmartRadioButton
        Me.radio_decimapoint_2 = New SmartX.SmartRadioButton
        Me.radio_decimapoint_1 = New SmartX.SmartRadioButton
        Me.radio_Insolation_N = New SmartX.SmartRadioButton
        Me.radio_Insolation_Y = New SmartX.SmartRadioButton
        Me.radio_FlowMeter_N = New SmartX.SmartRadioButton
        Me.radio_FlowMeter_Y = New SmartX.SmartRadioButton
        Me.datepicker_harvestDate = New System.Windows.Forms.DateTimePicker
        Me.datepicker_plantDate = New System.Windows.Forms.DateTimePicker
        Me.ud_Line_1_cnt = New SmartX.SmartUpDown
        Me.radio_Eline_3 = New SmartX.SmartRadioButton
        Me.radio_Eline_2 = New SmartX.SmartRadioButton
        Me.radio_Dline_4 = New SmartX.SmartRadioButton
        Me.radio_Dline_3 = New SmartX.SmartRadioButton
        Me.radio_Dline_2 = New SmartX.SmartRadioButton
        Me.radio_Eline_1 = New SmartX.SmartRadioButton
        Me.radio_Dline_1 = New SmartX.SmartRadioButton
        Me.radio_Cline_2 = New SmartX.SmartRadioButton
        Me.radio_Cline_1 = New SmartX.SmartRadioButton
        Me.radio_Bline_1 = New SmartX.SmartRadioButton
        Me.radio_Aline_1 = New SmartX.SmartRadioButton
        Me.radio_200 = New SmartX.SmartRadioButton
        Me.radio_150 = New SmartX.SmartRadioButton
        Me.radio_100 = New SmartX.SmartRadioButton
        Me.ud_Area2_2_cnt = New SmartX.SmartUpDown
        Me.ud_Area2_1_cnt = New SmartX.SmartUpDown
        Me.cb_AreaControl = New SmartX.SmartCheckBox
        Me.SmartLabel7 = New SmartX.SmartLabel
        Me.innerForm_SetMenu = New SmartX.SmartInnerForm
        Me.btn_test = New SmartX.SmartLabel
        Me.btn_comset = New SmartX.SmartLabel
        Me.btn_correction = New SmartX.SmartLabel
        Me.btn_alert = New SmartX.SmartLabel
        Me.btn_valve = New SmartX.SmartLabel
        Me.btn_base = New SmartX.SmartLabel
        Me.btn_SettingInfomation = New SmartX.SmartLabel
        Me.btn_back0 = New SmartX.SmartLabel
        Me.btn_DrivingMonitor = New SmartX.SmartLabel
        Me.btn_DrivingSetting = New SmartX.SmartLabel
        Me.btn_SensorInfo = New SmartX.SmartLabel
        Me.btn_ViewData = New SmartX.SmartLabel
        Me.gb_pHSetting.SuspendLayout()
        Me.gb_ECSetting.SuspendLayout()
        Me.inner_DeviceTest.SuspendLayout()
        Me.inner_SetCom.SuspendLayout()
        Me.form_IpSetting.SuspendLayout()
        Me.inner_SetSensorCorrection.SuspendLayout()
        Me.inner_SetAlert.SuspendLayout()
        Me.inner_SetValve.SuspendLayout()
        Me.innerForm_SetBase.SuspendLayout()
        Me.innerForm_SetMenu.SuspendLayout()
        Me.SuspendLayout()
        '
        'SmartFile1
        '
        Me.SmartFile1.FilePathName = Nothing
        '
        'gb_pHSetting
        '
        Me.gb_pHSetting.BackGround = Nothing
        Me.gb_pHSetting.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.gb_pHSetting.BackImage = Nothing
        Me.gb_pHSetting.Controls.Add(Me.btn_ph_init)
        Me.gb_pHSetting.Controls.Add(Me.lb_ph_highSetting)
        Me.gb_pHSetting.Controls.Add(Me.lb_ph_lowSetting)
        Me.gb_pHSetting.Controls.Add(Me.SmartLabel5)
        Me.gb_pHSetting.Controls.Add(Me.SmartLabel6)
        Me.gb_pHSetting.Controls.Add(Me.btn_ph_high)
        Me.gb_pHSetting.Controls.Add(Me.btn_ph_low)
        Me.gb_pHSetting.Controls.Add(Me.btn_ph_ok)
        Me.gb_pHSetting.Font = New System.Drawing.Font("Arial", 14.0!, System.Drawing.FontStyle.Bold)
        Me.gb_pHSetting.ForeColor = System.Drawing.Color.White
        Me.gb_pHSetting.FrameLineColor1 = System.Drawing.Color.Gray
        Me.gb_pHSetting.FrameLineColor2 = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.gb_pHSetting.FrameLineThickness = 1
        Me.gb_pHSetting.FrameStyle = SmartX.SmartGroupBox.FRAMESTYLES.RoundRectangle
        Me.gb_pHSetting.HeaderHeightOffset = 5
        Me.gb_pHSetting.Location = New System.Drawing.Point(1175, 998)
        Me.gb_pHSetting.Name = "gb_pHSetting"
        Me.gb_pHSetting.RoundRadius = 5
        Me.gb_pHSetting.Size = New System.Drawing.Size(307, 154)
        Me.gb_pHSetting.TabIndex = 88
        Me.gb_pHSetting.Text = "pH 보정세팅"
        Me.gb_pHSetting.TextColor = System.Drawing.Color.White
        '
        'btn_ph_init
        '
        Me.btn_ph_init.Location = New System.Drawing.Point(232, 80)
        Me.btn_ph_init.Name = "btn_ph_init"
        Me.btn_ph_init.Size = New System.Drawing.Size(60, 50)
        Me.btn_ph_init.TabIndex = 36
        Me.btn_ph_init.Text = "초기화"
        '
        'lb_ph_highSetting
        '
        Me.lb_ph_highSetting.BackGround = Nothing
        Me.lb_ph_highSetting.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_ph_highSetting.BorderColor = System.Drawing.Color.Black
        Me.lb_ph_highSetting.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.lb_ph_highSetting.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Regular)
        Me.lb_ph_highSetting.ForeColor = System.Drawing.Color.White
        Me.lb_ph_highSetting.LineSpacing = 0.0!
        Me.lb_ph_highSetting.Location = New System.Drawing.Point(73, 87)
        Me.lb_ph_highSetting.Name = "lb_ph_highSetting"
        Me.lb_ph_highSetting.OverlapOptimize = True
        Me.lb_ph_highSetting.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.lb_ph_highSetting.Radius = 3
        Me.lb_ph_highSetting.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_ph_highSetting.Size = New System.Drawing.Size(50, 40)
        Me.lb_ph_highSetting.TabIndex = 35
        Me.lb_ph_highSetting.Text = "9999"
        Me.lb_ph_highSetting.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.lb_ph_highSetting.TextColorDisable = System.Drawing.Color.Gray
        Me.lb_ph_highSetting.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.lb_ph_highSetting.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.lb_ph_highSetting.Wordwrap = False
        '
        'lb_ph_lowSetting
        '
        Me.lb_ph_lowSetting.BackGround = Nothing
        Me.lb_ph_lowSetting.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_ph_lowSetting.BorderColor = System.Drawing.Color.Black
        Me.lb_ph_lowSetting.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.lb_ph_lowSetting.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Regular)
        Me.lb_ph_lowSetting.ForeColor = System.Drawing.Color.White
        Me.lb_ph_lowSetting.LineSpacing = 0.0!
        Me.lb_ph_lowSetting.Location = New System.Drawing.Point(73, 35)
        Me.lb_ph_lowSetting.Name = "lb_ph_lowSetting"
        Me.lb_ph_lowSetting.OverlapOptimize = True
        Me.lb_ph_lowSetting.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.lb_ph_lowSetting.Radius = 3
        Me.lb_ph_lowSetting.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_ph_lowSetting.Size = New System.Drawing.Size(50, 40)
        Me.lb_ph_lowSetting.TabIndex = 34
        Me.lb_ph_lowSetting.Text = "9999"
        Me.lb_ph_lowSetting.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.lb_ph_lowSetting.TextColorDisable = System.Drawing.Color.Gray
        Me.lb_ph_lowSetting.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.lb_ph_lowSetting.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.lb_ph_lowSetting.Wordwrap = False
        '
        'SmartLabel5
        '
        Me.SmartLabel5.BackGround = Nothing
        Me.SmartLabel5.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.SmartLabel5.BorderColor = System.Drawing.Color.Black
        Me.SmartLabel5.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.SmartLabel5.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Regular)
        Me.SmartLabel5.ForeColor = System.Drawing.Color.White
        Me.SmartLabel5.LineSpacing = 0.0!
        Me.SmartLabel5.Location = New System.Drawing.Point(16, 87)
        Me.SmartLabel5.Name = "SmartLabel5"
        Me.SmartLabel5.OverlapOptimize = True
        Me.SmartLabel5.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.SmartLabel5.Radius = 3
        Me.SmartLabel5.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.SmartLabel5.Size = New System.Drawing.Size(50, 40)
        Me.SmartLabel5.TabIndex = 33
        Me.SmartLabel5.Text = "high:"
        Me.SmartLabel5.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.SmartLabel5.TextColorDisable = System.Drawing.Color.Gray
        Me.SmartLabel5.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.SmartLabel5.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.SmartLabel5.Wordwrap = False
        '
        'SmartLabel6
        '
        Me.SmartLabel6.BackGround = Nothing
        Me.SmartLabel6.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.SmartLabel6.BorderColor = System.Drawing.Color.Black
        Me.SmartLabel6.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.SmartLabel6.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Regular)
        Me.SmartLabel6.ForeColor = System.Drawing.Color.White
        Me.SmartLabel6.LineSpacing = 0.0!
        Me.SmartLabel6.Location = New System.Drawing.Point(16, 35)
        Me.SmartLabel6.Name = "SmartLabel6"
        Me.SmartLabel6.OverlapOptimize = True
        Me.SmartLabel6.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.SmartLabel6.Radius = 3
        Me.SmartLabel6.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.SmartLabel6.Size = New System.Drawing.Size(50, 40)
        Me.SmartLabel6.TabIndex = 32
        Me.SmartLabel6.Text = "Low:"
        Me.SmartLabel6.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.SmartLabel6.TextColorDisable = System.Drawing.Color.Gray
        Me.SmartLabel6.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.SmartLabel6.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.SmartLabel6.Wordwrap = False
        '
        'btn_ph_high
        '
        Me.btn_ph_high.Location = New System.Drawing.Point(130, 80)
        Me.btn_ph_high.Name = "btn_ph_high"
        Me.btn_ph_high.Size = New System.Drawing.Size(90, 50)
        Me.btn_ph_high.TabIndex = 27
        Me.btn_ph_high.Text = "보정 high"
        '
        'btn_ph_low
        '
        Me.btn_ph_low.Location = New System.Drawing.Point(130, 24)
        Me.btn_ph_low.Name = "btn_ph_low"
        Me.btn_ph_low.Size = New System.Drawing.Size(90, 50)
        Me.btn_ph_low.TabIndex = 26
        Me.btn_ph_low.Text = "보정 low"
        '
        'btn_ph_ok
        '
        Me.btn_ph_ok.Location = New System.Drawing.Point(232, 24)
        Me.btn_ph_ok.Name = "btn_ph_ok"
        Me.btn_ph_ok.Size = New System.Drawing.Size(60, 50)
        Me.btn_ph_ok.TabIndex = 28
        Me.btn_ph_ok.Text = "적용"
        '
        'gb_ECSetting
        '
        Me.gb_ECSetting.BackGround = Nothing
        Me.gb_ECSetting.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.gb_ECSetting.BackImage = Nothing
        Me.gb_ECSetting.Controls.Add(Me.btn_ec_init)
        Me.gb_ECSetting.Controls.Add(Me.lb_ec_highSetting)
        Me.gb_ECSetting.Controls.Add(Me.lb_ec_lowSetting)
        Me.gb_ECSetting.Controls.Add(Me.SmartLabel2)
        Me.gb_ECSetting.Controls.Add(Me.SmartLabel1)
        Me.gb_ECSetting.Controls.Add(Me.btn_ec_high)
        Me.gb_ECSetting.Controls.Add(Me.btn_ec_low)
        Me.gb_ECSetting.Controls.Add(Me.btn_ec_ok)
        Me.gb_ECSetting.Font = New System.Drawing.Font("Arial", 14.0!, System.Drawing.FontStyle.Bold)
        Me.gb_ECSetting.ForeColor = System.Drawing.Color.White
        Me.gb_ECSetting.FrameLineColor1 = System.Drawing.Color.Gray
        Me.gb_ECSetting.FrameLineColor2 = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.gb_ECSetting.FrameLineThickness = 1
        Me.gb_ECSetting.FrameStyle = SmartX.SmartGroupBox.FRAMESTYLES.RoundRectangle
        Me.gb_ECSetting.HeaderHeightOffset = 5
        Me.gb_ECSetting.Location = New System.Drawing.Point(837, 1002)
        Me.gb_ECSetting.Name = "gb_ECSetting"
        Me.gb_ECSetting.RoundRadius = 5
        Me.gb_ECSetting.Size = New System.Drawing.Size(307, 154)
        Me.gb_ECSetting.TabIndex = 87
        Me.gb_ECSetting.Text = "EC 보정세팅"
        Me.gb_ECSetting.TextColor = System.Drawing.Color.White
        '
        'btn_ec_init
        '
        Me.btn_ec_init.Location = New System.Drawing.Point(232, 80)
        Me.btn_ec_init.Name = "btn_ec_init"
        Me.btn_ec_init.Size = New System.Drawing.Size(60, 50)
        Me.btn_ec_init.TabIndex = 36
        Me.btn_ec_init.Text = "초기화"
        '
        'lb_ec_highSetting
        '
        Me.lb_ec_highSetting.BackGround = Nothing
        Me.lb_ec_highSetting.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_ec_highSetting.BorderColor = System.Drawing.Color.Black
        Me.lb_ec_highSetting.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.lb_ec_highSetting.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Regular)
        Me.lb_ec_highSetting.ForeColor = System.Drawing.Color.White
        Me.lb_ec_highSetting.LineSpacing = 0.0!
        Me.lb_ec_highSetting.Location = New System.Drawing.Point(73, 87)
        Me.lb_ec_highSetting.Name = "lb_ec_highSetting"
        Me.lb_ec_highSetting.OverlapOptimize = True
        Me.lb_ec_highSetting.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.lb_ec_highSetting.Radius = 3
        Me.lb_ec_highSetting.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_ec_highSetting.Size = New System.Drawing.Size(50, 40)
        Me.lb_ec_highSetting.TabIndex = 35
        Me.lb_ec_highSetting.Text = "9999"
        Me.lb_ec_highSetting.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.lb_ec_highSetting.TextColorDisable = System.Drawing.Color.Gray
        Me.lb_ec_highSetting.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.lb_ec_highSetting.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.lb_ec_highSetting.Wordwrap = False
        '
        'lb_ec_lowSetting
        '
        Me.lb_ec_lowSetting.BackGround = Nothing
        Me.lb_ec_lowSetting.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_ec_lowSetting.BorderColor = System.Drawing.Color.Black
        Me.lb_ec_lowSetting.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.lb_ec_lowSetting.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Regular)
        Me.lb_ec_lowSetting.ForeColor = System.Drawing.Color.White
        Me.lb_ec_lowSetting.LineSpacing = 0.0!
        Me.lb_ec_lowSetting.Location = New System.Drawing.Point(73, 35)
        Me.lb_ec_lowSetting.Name = "lb_ec_lowSetting"
        Me.lb_ec_lowSetting.OverlapOptimize = True
        Me.lb_ec_lowSetting.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.lb_ec_lowSetting.Radius = 3
        Me.lb_ec_lowSetting.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.lb_ec_lowSetting.Size = New System.Drawing.Size(50, 40)
        Me.lb_ec_lowSetting.TabIndex = 34
        Me.lb_ec_lowSetting.Text = "9999"
        Me.lb_ec_lowSetting.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.lb_ec_lowSetting.TextColorDisable = System.Drawing.Color.Gray
        Me.lb_ec_lowSetting.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.lb_ec_lowSetting.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.lb_ec_lowSetting.Wordwrap = False
        '
        'SmartLabel2
        '
        Me.SmartLabel2.BackGround = Nothing
        Me.SmartLabel2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.SmartLabel2.BorderColor = System.Drawing.Color.Black
        Me.SmartLabel2.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.SmartLabel2.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Regular)
        Me.SmartLabel2.ForeColor = System.Drawing.Color.White
        Me.SmartLabel2.LineSpacing = 0.0!
        Me.SmartLabel2.Location = New System.Drawing.Point(16, 87)
        Me.SmartLabel2.Name = "SmartLabel2"
        Me.SmartLabel2.OverlapOptimize = True
        Me.SmartLabel2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.SmartLabel2.Radius = 3
        Me.SmartLabel2.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.SmartLabel2.Size = New System.Drawing.Size(50, 40)
        Me.SmartLabel2.TabIndex = 33
        Me.SmartLabel2.Text = "high:"
        Me.SmartLabel2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.SmartLabel2.TextColorDisable = System.Drawing.Color.Gray
        Me.SmartLabel2.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.SmartLabel2.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.SmartLabel2.Wordwrap = False
        '
        'SmartLabel1
        '
        Me.SmartLabel1.BackGround = Nothing
        Me.SmartLabel1.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.SmartLabel1.BorderColor = System.Drawing.Color.Black
        Me.SmartLabel1.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.SmartLabel1.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Regular)
        Me.SmartLabel1.ForeColor = System.Drawing.Color.White
        Me.SmartLabel1.LineSpacing = 0.0!
        Me.SmartLabel1.Location = New System.Drawing.Point(16, 35)
        Me.SmartLabel1.Name = "SmartLabel1"
        Me.SmartLabel1.OverlapOptimize = True
        Me.SmartLabel1.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.SmartLabel1.Radius = 3
        Me.SmartLabel1.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.SmartLabel1.Size = New System.Drawing.Size(50, 40)
        Me.SmartLabel1.TabIndex = 32
        Me.SmartLabel1.Text = "Low:"
        Me.SmartLabel1.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.SmartLabel1.TextColorDisable = System.Drawing.Color.Gray
        Me.SmartLabel1.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.SmartLabel1.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.SmartLabel1.Wordwrap = False
        '
        'btn_ec_high
        '
        Me.btn_ec_high.Location = New System.Drawing.Point(130, 80)
        Me.btn_ec_high.Name = "btn_ec_high"
        Me.btn_ec_high.Size = New System.Drawing.Size(90, 50)
        Me.btn_ec_high.TabIndex = 27
        Me.btn_ec_high.Text = "보정 high"
        '
        'btn_ec_low
        '
        Me.btn_ec_low.Location = New System.Drawing.Point(130, 24)
        Me.btn_ec_low.Name = "btn_ec_low"
        Me.btn_ec_low.Size = New System.Drawing.Size(90, 50)
        Me.btn_ec_low.TabIndex = 26
        Me.btn_ec_low.Text = "보정 low"
        '
        'btn_ec_ok
        '
        Me.btn_ec_ok.Location = New System.Drawing.Point(232, 24)
        Me.btn_ec_ok.Name = "btn_ec_ok"
        Me.btn_ec_ok.Size = New System.Drawing.Size(60, 50)
        Me.btn_ec_ok.TabIndex = 28
        Me.btn_ec_ok.Text = "적용"
        '
        'inner_DeviceTest
        '
        Me.inner_DeviceTest.BackGroundFillStyle = SmartXUIBase.SmartUIControlFormBase.BackGroundFillStyles.SolidColor_BackGroundColor
        Me.inner_DeviceTest.BackImage = CType(resources.GetObject("inner_DeviceTest.BackImage"), System.Drawing.Image)
        Me.inner_DeviceTest.CenterLocation = False
        Me.inner_DeviceTest.Controls.Add(Me.btn_test25)
        Me.inner_DeviceTest.Controls.Add(Me.btn_test24)
        Me.inner_DeviceTest.Controls.Add(Me.btn_test23)
        Me.inner_DeviceTest.Controls.Add(Me.btn_test22)
        Me.inner_DeviceTest.Controls.Add(Me.btn_test21)
        Me.inner_DeviceTest.Controls.Add(Me.btn_test20)
        Me.inner_DeviceTest.Controls.Add(Me.btn_test19)
        Me.inner_DeviceTest.Controls.Add(Me.btn_test18)
        Me.inner_DeviceTest.Controls.Add(Me.btn_test17)
        Me.inner_DeviceTest.Controls.Add(Me.btn_test16)
        Me.inner_DeviceTest.Controls.Add(Me.btn_test15)
        Me.inner_DeviceTest.Controls.Add(Me.btn_test14)
        Me.inner_DeviceTest.Controls.Add(Me.btn_test10)
        Me.inner_DeviceTest.Controls.Add(Me.btn_test9)
        Me.inner_DeviceTest.Controls.Add(Me.btn_test8)
        Me.inner_DeviceTest.Controls.Add(Me.btn_test7)
        Me.inner_DeviceTest.Controls.Add(Me.btn_test6)
        Me.inner_DeviceTest.Controls.Add(Me.btn_test5)
        Me.inner_DeviceTest.Controls.Add(Me.btn_test4)
        Me.inner_DeviceTest.Controls.Add(Me.btn_test2)
        Me.inner_DeviceTest.Controls.Add(Me.btn_test3)
        Me.inner_DeviceTest.Controls.Add(Me.btn_test1)
        Me.inner_DeviceTest.Controls.Add(Me.btn_back7)
        Me.inner_DeviceTest.GradationColorBottom = System.Drawing.Color.Gray
        Me.inner_DeviceTest.GradationColorTop = System.Drawing.Color.White
        Me.inner_DeviceTest.LCDDirection = SmartXUIBase.SmartUIControlFormBase.LCDDIRECTIONS.HORIZONTAL
        Me.inner_DeviceTest.LCDSize = SmartXUIBase.SmartUIControlFormBase.LCDRESOLUTION.LCD800X480
        Me.inner_DeviceTest.Location = New System.Drawing.Point(2460, 500)
        Me.inner_DeviceTest.Mode = SmartXUIBase.SmartUIControlFormBase.RUNMODE.DEVELOPER
        Me.inner_DeviceTest.Name = "inner_DeviceTest"
        Me.inner_DeviceTest.PasswordDialog.AdminPassword = "123"
        Me.inner_DeviceTest.PasswordDialog.Title = "관리자 비밀번호를 입력하세요"
        Me.inner_DeviceTest.Size = New System.Drawing.Size(800, 480)
        Me.inner_DeviceTest.SpecialFunctionClickMode = SmartXUIBase.SmartUIControlFormBase.SpecialFunctionClickModeType.SpecialFunctionClickEvent
        Me.inner_DeviceTest.SpecialFunctionClickPointSize = 100
        '
        'btn_test25
        '
        Me.btn_test25.BackGround = Nothing
        Me.btn_test25.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_test25.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_test25.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_test25.ButtonImageAutoSize = True
        Me.btn_test25.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_test25.ButtonText = ""
        Me.btn_test25.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_test25.Font = New System.Drawing.Font("맑은 고딕", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btn_test25.GroupID = 0
        Me.btn_test25.ImageDisable = Nothing
        Me.btn_test25.ImageDown = CType(resources.GetObject("btn_test25.ImageDown"), System.Drawing.Image)
        Me.btn_test25.ImageUp = CType(resources.GetObject("btn_test25.ImageUp"), System.Drawing.Image)
        Me.btn_test25.Location = New System.Drawing.Point(634, 342)
        Me.btn_test25.Mode = SmartX.SmartButton.BUTTONMODE.PUSH
        Me.btn_test25.Name = "btn_test25"
        Me.btn_test25.NestedClickEventPrevent = False
        Me.btn_test25.OutlinePixel = 2
        Me.btn_test25.OverlapOptimize = True
        Me.btn_test25.RepeatInterval = 200
        Me.btn_test25.RepeatIntervalAccelerate = Nothing
        Me.btn_test25.RoundSize = 10
        Me.btn_test25.SafeInterval = 200
        Me.btn_test25.Size = New System.Drawing.Size(120, 47)
        Me.btn_test25.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_test25.TabIndex = 143
        Me.btn_test25.Text = Nothing
        Me.btn_test25.TextColor = System.Drawing.Color.White
        Me.btn_test25.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_test25.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_test25.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_test25.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_test24
        '
        Me.btn_test24.BackGround = Nothing
        Me.btn_test24.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_test24.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_test24.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_test24.ButtonImageAutoSize = True
        Me.btn_test24.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_test24.ButtonText = ""
        Me.btn_test24.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_test24.Font = New System.Drawing.Font("맑은 고딕", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btn_test24.GroupID = 0
        Me.btn_test24.ImageDisable = Nothing
        Me.btn_test24.ImageDown = CType(resources.GetObject("btn_test24.ImageDown"), System.Drawing.Image)
        Me.btn_test24.ImageUp = CType(resources.GetObject("btn_test24.ImageUp"), System.Drawing.Image)
        Me.btn_test24.Location = New System.Drawing.Point(634, 285)
        Me.btn_test24.Mode = SmartX.SmartButton.BUTTONMODE.PUSH
        Me.btn_test24.Name = "btn_test24"
        Me.btn_test24.NestedClickEventPrevent = False
        Me.btn_test24.OutlinePixel = 2
        Me.btn_test24.OverlapOptimize = True
        Me.btn_test24.RepeatInterval = 200
        Me.btn_test24.RepeatIntervalAccelerate = Nothing
        Me.btn_test24.RoundSize = 10
        Me.btn_test24.SafeInterval = 200
        Me.btn_test24.Size = New System.Drawing.Size(120, 47)
        Me.btn_test24.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_test24.TabIndex = 142
        Me.btn_test24.Text = Nothing
        Me.btn_test24.TextColor = System.Drawing.Color.White
        Me.btn_test24.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_test24.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_test24.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_test24.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_test23
        '
        Me.btn_test23.BackGround = Nothing
        Me.btn_test23.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_test23.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_test23.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_test23.ButtonImageAutoSize = True
        Me.btn_test23.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_test23.ButtonText = ""
        Me.btn_test23.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_test23.Font = New System.Drawing.Font("맑은 고딕", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btn_test23.GroupID = 0
        Me.btn_test23.ImageDisable = Nothing
        Me.btn_test23.ImageDown = CType(resources.GetObject("btn_test23.ImageDown"), System.Drawing.Image)
        Me.btn_test23.ImageUp = CType(resources.GetObject("btn_test23.ImageUp"), System.Drawing.Image)
        Me.btn_test23.Location = New System.Drawing.Point(634, 228)
        Me.btn_test23.Mode = SmartX.SmartButton.BUTTONMODE.PUSH
        Me.btn_test23.Name = "btn_test23"
        Me.btn_test23.NestedClickEventPrevent = False
        Me.btn_test23.OutlinePixel = 2
        Me.btn_test23.OverlapOptimize = True
        Me.btn_test23.RepeatInterval = 200
        Me.btn_test23.RepeatIntervalAccelerate = Nothing
        Me.btn_test23.RoundSize = 10
        Me.btn_test23.SafeInterval = 200
        Me.btn_test23.Size = New System.Drawing.Size(120, 47)
        Me.btn_test23.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_test23.TabIndex = 141
        Me.btn_test23.Text = Nothing
        Me.btn_test23.TextColor = System.Drawing.Color.White
        Me.btn_test23.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_test23.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_test23.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_test23.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_test22
        '
        Me.btn_test22.BackGround = Nothing
        Me.btn_test22.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_test22.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_test22.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_test22.ButtonImageAutoSize = True
        Me.btn_test22.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_test22.ButtonText = ""
        Me.btn_test22.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_test22.Font = New System.Drawing.Font("맑은 고딕", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btn_test22.GroupID = 0
        Me.btn_test22.ImageDisable = Nothing
        Me.btn_test22.ImageDown = CType(resources.GetObject("btn_test22.ImageDown"), System.Drawing.Image)
        Me.btn_test22.ImageUp = CType(resources.GetObject("btn_test22.ImageUp"), System.Drawing.Image)
        Me.btn_test22.Location = New System.Drawing.Point(634, 172)
        Me.btn_test22.Mode = SmartX.SmartButton.BUTTONMODE.PUSH
        Me.btn_test22.Name = "btn_test22"
        Me.btn_test22.NestedClickEventPrevent = False
        Me.btn_test22.OutlinePixel = 2
        Me.btn_test22.OverlapOptimize = True
        Me.btn_test22.RepeatInterval = 200
        Me.btn_test22.RepeatIntervalAccelerate = Nothing
        Me.btn_test22.RoundSize = 10
        Me.btn_test22.SafeInterval = 200
        Me.btn_test22.Size = New System.Drawing.Size(120, 47)
        Me.btn_test22.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_test22.TabIndex = 140
        Me.btn_test22.Text = Nothing
        Me.btn_test22.TextColor = System.Drawing.Color.White
        Me.btn_test22.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_test22.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_test22.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_test22.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_test21
        '
        Me.btn_test21.BackGround = Nothing
        Me.btn_test21.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_test21.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_test21.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_test21.ButtonImageAutoSize = True
        Me.btn_test21.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_test21.ButtonText = ""
        Me.btn_test21.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_test21.Font = New System.Drawing.Font("맑은 고딕", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btn_test21.GroupID = 0
        Me.btn_test21.ImageDisable = Nothing
        Me.btn_test21.ImageDown = CType(resources.GetObject("btn_test21.ImageDown"), System.Drawing.Image)
        Me.btn_test21.ImageUp = CType(resources.GetObject("btn_test21.ImageUp"), System.Drawing.Image)
        Me.btn_test21.Location = New System.Drawing.Point(634, 113)
        Me.btn_test21.Mode = SmartX.SmartButton.BUTTONMODE.PUSH
        Me.btn_test21.Name = "btn_test21"
        Me.btn_test21.NestedClickEventPrevent = False
        Me.btn_test21.OutlinePixel = 2
        Me.btn_test21.OverlapOptimize = True
        Me.btn_test21.RepeatInterval = 200
        Me.btn_test21.RepeatIntervalAccelerate = Nothing
        Me.btn_test21.RoundSize = 10
        Me.btn_test21.SafeInterval = 200
        Me.btn_test21.Size = New System.Drawing.Size(120, 47)
        Me.btn_test21.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_test21.TabIndex = 139
        Me.btn_test21.Text = Nothing
        Me.btn_test21.TextColor = System.Drawing.Color.White
        Me.btn_test21.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_test21.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_test21.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_test21.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_test20
        '
        Me.btn_test20.BackGround = Nothing
        Me.btn_test20.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_test20.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_test20.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_test20.ButtonImageAutoSize = True
        Me.btn_test20.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_test20.ButtonText = ""
        Me.btn_test20.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_test20.Font = New System.Drawing.Font("맑은 고딕", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btn_test20.GroupID = 0
        Me.btn_test20.ImageDisable = Nothing
        Me.btn_test20.ImageDown = CType(resources.GetObject("btn_test20.ImageDown"), System.Drawing.Image)
        Me.btn_test20.ImageUp = CType(resources.GetObject("btn_test20.ImageUp"), System.Drawing.Image)
        Me.btn_test20.Location = New System.Drawing.Point(634, 57)
        Me.btn_test20.Mode = SmartX.SmartButton.BUTTONMODE.PUSH
        Me.btn_test20.Name = "btn_test20"
        Me.btn_test20.NestedClickEventPrevent = False
        Me.btn_test20.OutlinePixel = 2
        Me.btn_test20.OverlapOptimize = True
        Me.btn_test20.RepeatInterval = 200
        Me.btn_test20.RepeatIntervalAccelerate = Nothing
        Me.btn_test20.RoundSize = 10
        Me.btn_test20.SafeInterval = 200
        Me.btn_test20.Size = New System.Drawing.Size(120, 47)
        Me.btn_test20.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_test20.TabIndex = 138
        Me.btn_test20.Text = Nothing
        Me.btn_test20.TextColor = System.Drawing.Color.White
        Me.btn_test20.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_test20.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_test20.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_test20.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_test19
        '
        Me.btn_test19.BackGround = Nothing
        Me.btn_test19.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_test19.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_test19.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_test19.ButtonImageAutoSize = True
        Me.btn_test19.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_test19.ButtonText = ""
        Me.btn_test19.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_test19.Font = New System.Drawing.Font("맑은 고딕", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btn_test19.GroupID = 0
        Me.btn_test19.ImageDisable = Nothing
        Me.btn_test19.ImageDown = CType(resources.GetObject("btn_test19.ImageDown"), System.Drawing.Image)
        Me.btn_test19.ImageUp = CType(resources.GetObject("btn_test19.ImageUp"), System.Drawing.Image)
        Me.btn_test19.Location = New System.Drawing.Point(474, 342)
        Me.btn_test19.Mode = SmartX.SmartButton.BUTTONMODE.PUSH
        Me.btn_test19.Name = "btn_test19"
        Me.btn_test19.NestedClickEventPrevent = False
        Me.btn_test19.OutlinePixel = 2
        Me.btn_test19.OverlapOptimize = True
        Me.btn_test19.RepeatInterval = 200
        Me.btn_test19.RepeatIntervalAccelerate = Nothing
        Me.btn_test19.RoundSize = 10
        Me.btn_test19.SafeInterval = 200
        Me.btn_test19.Size = New System.Drawing.Size(120, 47)
        Me.btn_test19.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_test19.TabIndex = 137
        Me.btn_test19.Text = Nothing
        Me.btn_test19.TextColor = System.Drawing.Color.White
        Me.btn_test19.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_test19.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_test19.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_test19.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_test18
        '
        Me.btn_test18.BackGround = Nothing
        Me.btn_test18.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_test18.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_test18.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_test18.ButtonImageAutoSize = True
        Me.btn_test18.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_test18.ButtonText = ""
        Me.btn_test18.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_test18.Font = New System.Drawing.Font("맑은 고딕", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btn_test18.GroupID = 0
        Me.btn_test18.ImageDisable = Nothing
        Me.btn_test18.ImageDown = CType(resources.GetObject("btn_test18.ImageDown"), System.Drawing.Image)
        Me.btn_test18.ImageUp = CType(resources.GetObject("btn_test18.ImageUp"), System.Drawing.Image)
        Me.btn_test18.Location = New System.Drawing.Point(474, 285)
        Me.btn_test18.Mode = SmartX.SmartButton.BUTTONMODE.PUSH
        Me.btn_test18.Name = "btn_test18"
        Me.btn_test18.NestedClickEventPrevent = False
        Me.btn_test18.OutlinePixel = 2
        Me.btn_test18.OverlapOptimize = True
        Me.btn_test18.RepeatInterval = 200
        Me.btn_test18.RepeatIntervalAccelerate = Nothing
        Me.btn_test18.RoundSize = 10
        Me.btn_test18.SafeInterval = 200
        Me.btn_test18.Size = New System.Drawing.Size(120, 47)
        Me.btn_test18.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_test18.TabIndex = 136
        Me.btn_test18.Text = Nothing
        Me.btn_test18.TextColor = System.Drawing.Color.White
        Me.btn_test18.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_test18.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_test18.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_test18.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_test17
        '
        Me.btn_test17.BackGround = Nothing
        Me.btn_test17.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_test17.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_test17.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_test17.ButtonImageAutoSize = True
        Me.btn_test17.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_test17.ButtonText = ""
        Me.btn_test17.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_test17.Font = New System.Drawing.Font("맑은 고딕", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btn_test17.GroupID = 0
        Me.btn_test17.ImageDisable = Nothing
        Me.btn_test17.ImageDown = CType(resources.GetObject("btn_test17.ImageDown"), System.Drawing.Image)
        Me.btn_test17.ImageUp = CType(resources.GetObject("btn_test17.ImageUp"), System.Drawing.Image)
        Me.btn_test17.Location = New System.Drawing.Point(474, 228)
        Me.btn_test17.Mode = SmartX.SmartButton.BUTTONMODE.PUSH
        Me.btn_test17.Name = "btn_test17"
        Me.btn_test17.NestedClickEventPrevent = False
        Me.btn_test17.OutlinePixel = 2
        Me.btn_test17.OverlapOptimize = True
        Me.btn_test17.RepeatInterval = 200
        Me.btn_test17.RepeatIntervalAccelerate = Nothing
        Me.btn_test17.RoundSize = 10
        Me.btn_test17.SafeInterval = 200
        Me.btn_test17.Size = New System.Drawing.Size(120, 47)
        Me.btn_test17.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_test17.TabIndex = 135
        Me.btn_test17.Text = Nothing
        Me.btn_test17.TextColor = System.Drawing.Color.White
        Me.btn_test17.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_test17.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_test17.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_test17.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_test16
        '
        Me.btn_test16.BackGround = Nothing
        Me.btn_test16.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_test16.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_test16.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_test16.ButtonImageAutoSize = True
        Me.btn_test16.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_test16.ButtonText = ""
        Me.btn_test16.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_test16.Font = New System.Drawing.Font("맑은 고딕", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btn_test16.GroupID = 0
        Me.btn_test16.ImageDisable = Nothing
        Me.btn_test16.ImageDown = CType(resources.GetObject("btn_test16.ImageDown"), System.Drawing.Image)
        Me.btn_test16.ImageUp = CType(resources.GetObject("btn_test16.ImageUp"), System.Drawing.Image)
        Me.btn_test16.Location = New System.Drawing.Point(474, 172)
        Me.btn_test16.Mode = SmartX.SmartButton.BUTTONMODE.PUSH
        Me.btn_test16.Name = "btn_test16"
        Me.btn_test16.NestedClickEventPrevent = False
        Me.btn_test16.OutlinePixel = 2
        Me.btn_test16.OverlapOptimize = True
        Me.btn_test16.RepeatInterval = 200
        Me.btn_test16.RepeatIntervalAccelerate = Nothing
        Me.btn_test16.RoundSize = 10
        Me.btn_test16.SafeInterval = 200
        Me.btn_test16.Size = New System.Drawing.Size(120, 47)
        Me.btn_test16.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_test16.TabIndex = 134
        Me.btn_test16.Text = Nothing
        Me.btn_test16.TextColor = System.Drawing.Color.White
        Me.btn_test16.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_test16.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_test16.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_test16.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_test15
        '
        Me.btn_test15.BackGround = Nothing
        Me.btn_test15.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_test15.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_test15.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_test15.ButtonImageAutoSize = True
        Me.btn_test15.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_test15.ButtonText = ""
        Me.btn_test15.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_test15.Font = New System.Drawing.Font("맑은 고딕", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btn_test15.GroupID = 0
        Me.btn_test15.ImageDisable = Nothing
        Me.btn_test15.ImageDown = CType(resources.GetObject("btn_test15.ImageDown"), System.Drawing.Image)
        Me.btn_test15.ImageUp = CType(resources.GetObject("btn_test15.ImageUp"), System.Drawing.Image)
        Me.btn_test15.Location = New System.Drawing.Point(474, 113)
        Me.btn_test15.Mode = SmartX.SmartButton.BUTTONMODE.PUSH
        Me.btn_test15.Name = "btn_test15"
        Me.btn_test15.NestedClickEventPrevent = False
        Me.btn_test15.OutlinePixel = 2
        Me.btn_test15.OverlapOptimize = True
        Me.btn_test15.RepeatInterval = 200
        Me.btn_test15.RepeatIntervalAccelerate = Nothing
        Me.btn_test15.RoundSize = 10
        Me.btn_test15.SafeInterval = 200
        Me.btn_test15.Size = New System.Drawing.Size(120, 47)
        Me.btn_test15.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_test15.TabIndex = 133
        Me.btn_test15.Text = Nothing
        Me.btn_test15.TextColor = System.Drawing.Color.White
        Me.btn_test15.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_test15.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_test15.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_test15.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_test14
        '
        Me.btn_test14.BackGround = Nothing
        Me.btn_test14.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_test14.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_test14.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_test14.ButtonImageAutoSize = True
        Me.btn_test14.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_test14.ButtonText = ""
        Me.btn_test14.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_test14.Font = New System.Drawing.Font("맑은 고딕", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btn_test14.GroupID = 0
        Me.btn_test14.ImageDisable = Nothing
        Me.btn_test14.ImageDown = CType(resources.GetObject("btn_test14.ImageDown"), System.Drawing.Image)
        Me.btn_test14.ImageUp = CType(resources.GetObject("btn_test14.ImageUp"), System.Drawing.Image)
        Me.btn_test14.Location = New System.Drawing.Point(474, 57)
        Me.btn_test14.Mode = SmartX.SmartButton.BUTTONMODE.PUSH
        Me.btn_test14.Name = "btn_test14"
        Me.btn_test14.NestedClickEventPrevent = False
        Me.btn_test14.OutlinePixel = 2
        Me.btn_test14.OverlapOptimize = True
        Me.btn_test14.RepeatInterval = 200
        Me.btn_test14.RepeatIntervalAccelerate = Nothing
        Me.btn_test14.RoundSize = 10
        Me.btn_test14.SafeInterval = 200
        Me.btn_test14.Size = New System.Drawing.Size(120, 47)
        Me.btn_test14.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_test14.TabIndex = 132
        Me.btn_test14.Text = Nothing
        Me.btn_test14.TextColor = System.Drawing.Color.White
        Me.btn_test14.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_test14.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_test14.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_test14.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_test10
        '
        Me.btn_test10.BackGround = Nothing
        Me.btn_test10.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_test10.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_test10.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_test10.ButtonImageAutoSize = True
        Me.btn_test10.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_test10.ButtonText = ""
        Me.btn_test10.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_test10.Font = New System.Drawing.Font("맑은 고딕", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btn_test10.GroupID = 0
        Me.btn_test10.ImageDisable = Nothing
        Me.btn_test10.ImageDown = CType(resources.GetObject("btn_test10.ImageDown"), System.Drawing.Image)
        Me.btn_test10.ImageUp = CType(resources.GetObject("btn_test10.ImageUp"), System.Drawing.Image)
        Me.btn_test10.Location = New System.Drawing.Point(202, 285)
        Me.btn_test10.Mode = SmartX.SmartButton.BUTTONMODE.PUSH
        Me.btn_test10.Name = "btn_test10"
        Me.btn_test10.NestedClickEventPrevent = False
        Me.btn_test10.OutlinePixel = 2
        Me.btn_test10.OverlapOptimize = True
        Me.btn_test10.RepeatInterval = 200
        Me.btn_test10.RepeatIntervalAccelerate = Nothing
        Me.btn_test10.RoundSize = 10
        Me.btn_test10.SafeInterval = 200
        Me.btn_test10.Size = New System.Drawing.Size(120, 47)
        Me.btn_test10.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_test10.TabIndex = 131
        Me.btn_test10.Text = Nothing
        Me.btn_test10.TextColor = System.Drawing.Color.White
        Me.btn_test10.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_test10.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_test10.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_test10.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_test9
        '
        Me.btn_test9.BackGround = Nothing
        Me.btn_test9.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_test9.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_test9.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_test9.ButtonImageAutoSize = True
        Me.btn_test9.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_test9.ButtonText = ""
        Me.btn_test9.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_test9.Font = New System.Drawing.Font("맑은 고딕", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btn_test9.GroupID = 0
        Me.btn_test9.ImageDisable = Nothing
        Me.btn_test9.ImageDown = CType(resources.GetObject("btn_test9.ImageDown"), System.Drawing.Image)
        Me.btn_test9.ImageUp = CType(resources.GetObject("btn_test9.ImageUp"), System.Drawing.Image)
        Me.btn_test9.Location = New System.Drawing.Point(202, 228)
        Me.btn_test9.Mode = SmartX.SmartButton.BUTTONMODE.PUSH
        Me.btn_test9.Name = "btn_test9"
        Me.btn_test9.NestedClickEventPrevent = False
        Me.btn_test9.OutlinePixel = 2
        Me.btn_test9.OverlapOptimize = True
        Me.btn_test9.RepeatInterval = 200
        Me.btn_test9.RepeatIntervalAccelerate = Nothing
        Me.btn_test9.RoundSize = 10
        Me.btn_test9.SafeInterval = 200
        Me.btn_test9.Size = New System.Drawing.Size(120, 47)
        Me.btn_test9.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_test9.TabIndex = 130
        Me.btn_test9.Text = Nothing
        Me.btn_test9.TextColor = System.Drawing.Color.White
        Me.btn_test9.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_test9.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_test9.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_test9.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_test8
        '
        Me.btn_test8.BackGround = Nothing
        Me.btn_test8.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_test8.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_test8.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_test8.ButtonImageAutoSize = True
        Me.btn_test8.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_test8.ButtonText = ""
        Me.btn_test8.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_test8.Font = New System.Drawing.Font("맑은 고딕", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btn_test8.GroupID = 0
        Me.btn_test8.ImageDisable = Nothing
        Me.btn_test8.ImageDown = CType(resources.GetObject("btn_test8.ImageDown"), System.Drawing.Image)
        Me.btn_test8.ImageUp = CType(resources.GetObject("btn_test8.ImageUp"), System.Drawing.Image)
        Me.btn_test8.Location = New System.Drawing.Point(202, 171)
        Me.btn_test8.Mode = SmartX.SmartButton.BUTTONMODE.PUSH
        Me.btn_test8.Name = "btn_test8"
        Me.btn_test8.NestedClickEventPrevent = False
        Me.btn_test8.OutlinePixel = 2
        Me.btn_test8.OverlapOptimize = True
        Me.btn_test8.RepeatInterval = 200
        Me.btn_test8.RepeatIntervalAccelerate = Nothing
        Me.btn_test8.RoundSize = 10
        Me.btn_test8.SafeInterval = 200
        Me.btn_test8.Size = New System.Drawing.Size(120, 47)
        Me.btn_test8.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_test8.TabIndex = 129
        Me.btn_test8.Text = Nothing
        Me.btn_test8.TextColor = System.Drawing.Color.White
        Me.btn_test8.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_test8.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_test8.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_test8.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_test7
        '
        Me.btn_test7.BackGround = Nothing
        Me.btn_test7.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_test7.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_test7.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_test7.ButtonImageAutoSize = True
        Me.btn_test7.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_test7.ButtonText = ""
        Me.btn_test7.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_test7.Font = New System.Drawing.Font("맑은 고딕", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btn_test7.GroupID = 0
        Me.btn_test7.ImageDisable = Nothing
        Me.btn_test7.ImageDown = CType(resources.GetObject("btn_test7.ImageDown"), System.Drawing.Image)
        Me.btn_test7.ImageUp = CType(resources.GetObject("btn_test7.ImageUp"), System.Drawing.Image)
        Me.btn_test7.Location = New System.Drawing.Point(202, 113)
        Me.btn_test7.Mode = SmartX.SmartButton.BUTTONMODE.PUSH
        Me.btn_test7.Name = "btn_test7"
        Me.btn_test7.NestedClickEventPrevent = False
        Me.btn_test7.OutlinePixel = 2
        Me.btn_test7.OverlapOptimize = True
        Me.btn_test7.RepeatInterval = 200
        Me.btn_test7.RepeatIntervalAccelerate = Nothing
        Me.btn_test7.RoundSize = 10
        Me.btn_test7.SafeInterval = 200
        Me.btn_test7.Size = New System.Drawing.Size(120, 47)
        Me.btn_test7.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_test7.TabIndex = 128
        Me.btn_test7.Text = Nothing
        Me.btn_test7.TextColor = System.Drawing.Color.White
        Me.btn_test7.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_test7.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_test7.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_test7.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_test6
        '
        Me.btn_test6.BackGround = Nothing
        Me.btn_test6.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_test6.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_test6.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_test6.ButtonImageAutoSize = True
        Me.btn_test6.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_test6.ButtonText = ""
        Me.btn_test6.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_test6.Font = New System.Drawing.Font("맑은 고딕", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btn_test6.GroupID = 0
        Me.btn_test6.ImageDisable = Nothing
        Me.btn_test6.ImageDown = CType(resources.GetObject("btn_test6.ImageDown"), System.Drawing.Image)
        Me.btn_test6.ImageUp = CType(resources.GetObject("btn_test6.ImageUp"), System.Drawing.Image)
        Me.btn_test6.Location = New System.Drawing.Point(202, 57)
        Me.btn_test6.Mode = SmartX.SmartButton.BUTTONMODE.PUSH
        Me.btn_test6.Name = "btn_test6"
        Me.btn_test6.NestedClickEventPrevent = False
        Me.btn_test6.OutlinePixel = 2
        Me.btn_test6.OverlapOptimize = True
        Me.btn_test6.RepeatInterval = 200
        Me.btn_test6.RepeatIntervalAccelerate = Nothing
        Me.btn_test6.RoundSize = 10
        Me.btn_test6.SafeInterval = 200
        Me.btn_test6.Size = New System.Drawing.Size(120, 47)
        Me.btn_test6.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_test6.TabIndex = 127
        Me.btn_test6.Text = Nothing
        Me.btn_test6.TextColor = System.Drawing.Color.White
        Me.btn_test6.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_test6.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_test6.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_test6.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_test5
        '
        Me.btn_test5.BackGround = Nothing
        Me.btn_test5.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_test5.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_test5.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_test5.ButtonImageAutoSize = True
        Me.btn_test5.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_test5.ButtonText = ""
        Me.btn_test5.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_test5.Font = New System.Drawing.Font("맑은 고딕", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btn_test5.GroupID = 0
        Me.btn_test5.ImageDisable = Nothing
        Me.btn_test5.ImageDown = CType(resources.GetObject("btn_test5.ImageDown"), System.Drawing.Image)
        Me.btn_test5.ImageUp = CType(resources.GetObject("btn_test5.ImageUp"), System.Drawing.Image)
        Me.btn_test5.Location = New System.Drawing.Point(42, 285)
        Me.btn_test5.Mode = SmartX.SmartButton.BUTTONMODE.PUSH
        Me.btn_test5.Name = "btn_test5"
        Me.btn_test5.NestedClickEventPrevent = False
        Me.btn_test5.OutlinePixel = 2
        Me.btn_test5.OverlapOptimize = True
        Me.btn_test5.RepeatInterval = 200
        Me.btn_test5.RepeatIntervalAccelerate = Nothing
        Me.btn_test5.RoundSize = 10
        Me.btn_test5.SafeInterval = 200
        Me.btn_test5.Size = New System.Drawing.Size(120, 47)
        Me.btn_test5.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_test5.TabIndex = 126
        Me.btn_test5.Text = Nothing
        Me.btn_test5.TextColor = System.Drawing.Color.White
        Me.btn_test5.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_test5.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_test5.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_test5.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_test4
        '
        Me.btn_test4.BackGround = Nothing
        Me.btn_test4.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_test4.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_test4.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_test4.ButtonImageAutoSize = True
        Me.btn_test4.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_test4.ButtonText = ""
        Me.btn_test4.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_test4.Font = New System.Drawing.Font("맑은 고딕", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btn_test4.GroupID = 0
        Me.btn_test4.ImageDisable = Nothing
        Me.btn_test4.ImageDown = CType(resources.GetObject("btn_test4.ImageDown"), System.Drawing.Image)
        Me.btn_test4.ImageUp = CType(resources.GetObject("btn_test4.ImageUp"), System.Drawing.Image)
        Me.btn_test4.Location = New System.Drawing.Point(42, 228)
        Me.btn_test4.Mode = SmartX.SmartButton.BUTTONMODE.PUSH
        Me.btn_test4.Name = "btn_test4"
        Me.btn_test4.NestedClickEventPrevent = False
        Me.btn_test4.OutlinePixel = 2
        Me.btn_test4.OverlapOptimize = True
        Me.btn_test4.RepeatInterval = 200
        Me.btn_test4.RepeatIntervalAccelerate = Nothing
        Me.btn_test4.RoundSize = 10
        Me.btn_test4.SafeInterval = 200
        Me.btn_test4.Size = New System.Drawing.Size(120, 47)
        Me.btn_test4.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_test4.TabIndex = 125
        Me.btn_test4.Text = Nothing
        Me.btn_test4.TextColor = System.Drawing.Color.White
        Me.btn_test4.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_test4.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_test4.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_test4.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_test2
        '
        Me.btn_test2.BackGround = Nothing
        Me.btn_test2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_test2.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_test2.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_test2.ButtonImageAutoSize = True
        Me.btn_test2.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_test2.ButtonText = ""
        Me.btn_test2.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_test2.Font = New System.Drawing.Font("맑은 고딕", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btn_test2.GroupID = 0
        Me.btn_test2.ImageDisable = Nothing
        Me.btn_test2.ImageDown = CType(resources.GetObject("btn_test2.ImageDown"), System.Drawing.Image)
        Me.btn_test2.ImageUp = CType(resources.GetObject("btn_test2.ImageUp"), System.Drawing.Image)
        Me.btn_test2.Location = New System.Drawing.Point(42, 171)
        Me.btn_test2.Mode = SmartX.SmartButton.BUTTONMODE.PUSH
        Me.btn_test2.Name = "btn_test2"
        Me.btn_test2.NestedClickEventPrevent = False
        Me.btn_test2.OutlinePixel = 2
        Me.btn_test2.OverlapOptimize = True
        Me.btn_test2.RepeatInterval = 200
        Me.btn_test2.RepeatIntervalAccelerate = Nothing
        Me.btn_test2.RoundSize = 10
        Me.btn_test2.SafeInterval = 200
        Me.btn_test2.Size = New System.Drawing.Size(120, 47)
        Me.btn_test2.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_test2.TabIndex = 124
        Me.btn_test2.Text = Nothing
        Me.btn_test2.TextColor = System.Drawing.Color.White
        Me.btn_test2.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_test2.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_test2.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_test2.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_test3
        '
        Me.btn_test3.BackGround = Nothing
        Me.btn_test3.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_test3.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_test3.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_test3.ButtonImageAutoSize = True
        Me.btn_test3.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_test3.ButtonText = ""
        Me.btn_test3.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_test3.Font = New System.Drawing.Font("맑은 고딕", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btn_test3.GroupID = 0
        Me.btn_test3.ImageDisable = Nothing
        Me.btn_test3.ImageDown = CType(resources.GetObject("btn_test3.ImageDown"), System.Drawing.Image)
        Me.btn_test3.ImageUp = CType(resources.GetObject("btn_test3.ImageUp"), System.Drawing.Image)
        Me.btn_test3.Location = New System.Drawing.Point(42, 113)
        Me.btn_test3.Mode = SmartX.SmartButton.BUTTONMODE.PUSH
        Me.btn_test3.Name = "btn_test3"
        Me.btn_test3.NestedClickEventPrevent = False
        Me.btn_test3.OutlinePixel = 2
        Me.btn_test3.OverlapOptimize = True
        Me.btn_test3.RepeatInterval = 200
        Me.btn_test3.RepeatIntervalAccelerate = Nothing
        Me.btn_test3.RoundSize = 10
        Me.btn_test3.SafeInterval = 200
        Me.btn_test3.Size = New System.Drawing.Size(120, 47)
        Me.btn_test3.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_test3.TabIndex = 123
        Me.btn_test3.Text = Nothing
        Me.btn_test3.TextColor = System.Drawing.Color.White
        Me.btn_test3.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_test3.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_test3.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_test3.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_test1
        '
        Me.btn_test1.BackGround = Nothing
        Me.btn_test1.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_test1.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_test1.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_test1.ButtonImageAutoSize = True
        Me.btn_test1.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_test1.ButtonText = ""
        Me.btn_test1.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_test1.Font = New System.Drawing.Font("맑은 고딕", 12.0!, System.Drawing.FontStyle.Bold)
        Me.btn_test1.GroupID = 0
        Me.btn_test1.ImageDisable = Nothing
        Me.btn_test1.ImageDown = CType(resources.GetObject("btn_test1.ImageDown"), System.Drawing.Image)
        Me.btn_test1.ImageUp = CType(resources.GetObject("btn_test1.ImageUp"), System.Drawing.Image)
        Me.btn_test1.Location = New System.Drawing.Point(42, 57)
        Me.btn_test1.Mode = SmartX.SmartButton.BUTTONMODE.PUSH
        Me.btn_test1.Name = "btn_test1"
        Me.btn_test1.NestedClickEventPrevent = False
        Me.btn_test1.OutlinePixel = 2
        Me.btn_test1.OverlapOptimize = True
        Me.btn_test1.RepeatInterval = 200
        Me.btn_test1.RepeatIntervalAccelerate = Nothing
        Me.btn_test1.RoundSize = 10
        Me.btn_test1.SafeInterval = 200
        Me.btn_test1.Size = New System.Drawing.Size(120, 47)
        Me.btn_test1.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_test1.TabIndex = 122
        Me.btn_test1.Text = Nothing
        Me.btn_test1.TextColor = System.Drawing.Color.White
        Me.btn_test1.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_test1.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_test1.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_test1.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_back7
        '
        Me.btn_back7.BackGround = Nothing
        Me.btn_back7.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_back7.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_back7.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_back7.ButtonImageAutoSize = True
        Me.btn_back7.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_back7.ButtonText = ""
        Me.btn_back7.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_back7.GroupID = 0
        Me.btn_back7.ImageDisable = Nothing
        Me.btn_back7.ImageDown = CType(resources.GetObject("btn_back7.ImageDown"), System.Drawing.Image)
        Me.btn_back7.ImageUp = CType(resources.GetObject("btn_back7.ImageUp"), System.Drawing.Image)
        Me.btn_back7.Location = New System.Drawing.Point(703, 411)
        Me.btn_back7.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_back7.Name = "btn_back7"
        Me.btn_back7.NestedClickEventPrevent = False
        Me.btn_back7.OutlinePixel = 2
        Me.btn_back7.OverlapOptimize = True
        Me.btn_back7.RepeatInterval = 200
        Me.btn_back7.RepeatIntervalAccelerate = Nothing
        Me.btn_back7.RoundSize = 10
        Me.btn_back7.SafeInterval = 200
        Me.btn_back7.Size = New System.Drawing.Size(93, 65)
        Me.btn_back7.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_back7.TabIndex = 98
        Me.btn_back7.Text = Nothing
        Me.btn_back7.TextColor = System.Drawing.Color.White
        Me.btn_back7.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_back7.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_back7.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_back7.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'inner_SetCom
        '
        Me.inner_SetCom.BackGroundFillStyle = SmartXUIBase.SmartUIControlFormBase.BackGroundFillStyles.SolidColor_BackGroundColor
        Me.inner_SetCom.BackImage = CType(resources.GetObject("inner_SetCom.BackImage"), System.Drawing.Image)
        Me.inner_SetCom.CenterLocation = False
        Me.inner_SetCom.Controls.Add(Me.network_keybord)
        Me.inner_SetCom.Controls.Add(Me.radio_N)
        Me.inner_SetCom.Controls.Add(Me.form_IpSetting)
        Me.inner_SetCom.Controls.Add(Me.radio_MR)
        Me.inner_SetCom.Controls.Add(Me.radio_R)
        Me.inner_SetCom.Controls.Add(Me.radio_serverN)
        Me.inner_SetCom.Controls.Add(Me.radio_etcServer)
        Me.inner_SetCom.Controls.Add(Me.radio_WellsysServerY)
        Me.inner_SetCom.Controls.Add(Me.radio_FarmserverY)
        Me.inner_SetCom.Controls.Add(Me.cb_password)
        Me.inner_SetCom.Controls.Add(Me.btn_num1)
        Me.inner_SetCom.Controls.Add(Me.tb_password)
        Me.inner_SetCom.Controls.Add(Me.btn_networkSetting)
        Me.inner_SetCom.Controls.Add(Me.btn_Load)
        Me.inner_SetCom.Controls.Add(Me.btn_backUp)
        Me.inner_SetCom.Controls.Add(Me.ud_COM)
        Me.inner_SetCom.Controls.Add(Me.btn_comSave)
        Me.inner_SetCom.Controls.Add(Me.btn_sound)
        Me.inner_SetCom.Controls.Add(Me.btn_date)
        Me.inner_SetCom.Controls.Add(Me.btn_calibration)
        Me.inner_SetCom.Controls.Add(Me.btn_save_comset)
        Me.inner_SetCom.Controls.Add(Me.btn_back6)
        Me.inner_SetCom.GradationColorBottom = System.Drawing.Color.Gray
        Me.inner_SetCom.GradationColorTop = System.Drawing.Color.White
        Me.inner_SetCom.LCDDirection = SmartXUIBase.SmartUIControlFormBase.LCDDIRECTIONS.HORIZONTAL
        Me.inner_SetCom.LCDSize = SmartXUIBase.SmartUIControlFormBase.LCDRESOLUTION.LCD800X480
        Me.inner_SetCom.Location = New System.Drawing.Point(1640, 500)
        Me.inner_SetCom.Mode = SmartXUIBase.SmartUIControlFormBase.RUNMODE.DEVELOPER
        Me.inner_SetCom.Name = "inner_SetCom"
        Me.inner_SetCom.PasswordDialog.AdminPassword = "123"
        Me.inner_SetCom.PasswordDialog.Title = "관리자 비밀번호를 입력하세요"
        Me.inner_SetCom.Size = New System.Drawing.Size(800, 480)
        Me.inner_SetCom.SpecialFunctionClickMode = SmartXUIBase.SmartUIControlFormBase.SpecialFunctionClickModeType.SpecialFunctionClickEvent
        Me.inner_SetCom.SpecialFunctionClickPointSize = 100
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
        Me.network_keybord.KeyTextFont = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Bold)
        Me.network_keybord.KeyUpImage1 = Nothing
        Me.network_keybord.KeyUpImage2 = Nothing
        Me.network_keybord.KeyUpImage3 = Nothing
        Me.network_keybord.Location = New System.Drawing.Point(468, 221)
        Me.network_keybord.MarginLeftRight = 7
        Me.network_keybord.MarginTopBottom = 7
        Me.network_keybord.Name = "network_keybord"
        Me.network_keybord.OverlapOptimize = True
        Me.network_keybord.Radius = 5
        Me.network_keybord.RoundedCorners = True
        Me.network_keybord.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.network_keybord.Size = New System.Drawing.Size(168, 168)
        Me.network_keybord.SizeRunTime = New System.Drawing.Size(168, 168)
        Me.network_keybord.TabIndex = 135
        Me.network_keybord.TABKeyDisable = False
        Me.network_keybord.TargetInputObject = Nothing
        Me.network_keybord.TextColor = System.Drawing.Color.Black
        Me.network_keybord.TextColorDisable = System.Drawing.Color.Gray
        Me.network_keybord.ThemeStyle = SmartX.SmartKeyboard.KEYBOARDTHEMESTYLE.CUSTOMIZED_LITE
        Me.network_keybord.Visible = False
        '
        'radio_N
        '
        Me.radio_N.BackGround = Me.inner_SetCom
        Me.radio_N.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_N.Checked = True
        Me.radio_N.GroupID = 19
        Me.radio_N.ImageCheckRadioButton = Nothing
        Me.radio_N.ImageUnCheckRadioButton = Nothing
        Me.radio_N.Location = New System.Drawing.Point(717, 261)
        Me.radio_N.Name = "radio_N"
        Me.radio_N.OutputOnly = False
        Me.radio_N.OverlapOptimize = True
        Me.radio_N.RadioBackColor = System.Drawing.Color.White
        Me.radio_N.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_N.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_N.RadioSymbolSize = 18
        Me.radio_N.Shadow = False
        Me.radio_N.Size = New System.Drawing.Size(35, 23)
        Me.radio_N.TabIndex = 133
        Me.radio_N.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_N.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_N.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'form_IpSetting
        '
        Me.form_IpSetting.BackGround = Nothing
        Me.form_IpSetting.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.form_IpSetting.BackImage = CType(resources.GetObject("form_IpSetting.BackImage"), System.Drawing.Image)
        Me.form_IpSetting.Controls.Add(Me.txt_etcport)
        Me.form_IpSetting.Controls.Add(Me.txt_etcip)
        Me.form_IpSetting.Controls.Add(Me.label_deviceGateWay)
        Me.form_IpSetting.Controls.Add(Me.label_deviceServer)
        Me.form_IpSetting.Controls.Add(Me.label_networkClose)
        Me.form_IpSetting.Controls.Add(Me.label_networkInit)
        Me.form_IpSetting.Controls.Add(Me.label_devicePort)
        Me.form_IpSetting.Controls.Add(Me.label_deviceSerialNumber)
        Me.form_IpSetting.Controls.Add(Me.label_deviceIp)
        Me.form_IpSetting.FrameLineColor1 = System.Drawing.Color.Black
        Me.form_IpSetting.FrameLineColor2 = System.Drawing.Color.Black
        Me.form_IpSetting.FrameLineThickness = 1
        Me.form_IpSetting.FrameStyle = SmartX.SmartGroupBox.FRAMESTYLES.None
        Me.form_IpSetting.HeaderHeightOffset = 5
        Me.form_IpSetting.Location = New System.Drawing.Point(25, 90)
        Me.form_IpSetting.Name = "form_IpSetting"
        Me.form_IpSetting.RoundRadius = 5
        Me.form_IpSetting.Size = New System.Drawing.Size(224, 255)
        Me.form_IpSetting.TabIndex = 134
        Me.form_IpSetting.TextColor = System.Drawing.Color.Black
        Me.form_IpSetting.Visible = False
        '
        'txt_etcport
        '
        Me.txt_etcport.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txt_etcport.Font = New System.Drawing.Font("Arial", 10.5!, System.Drawing.FontStyle.Bold)
        Me.txt_etcport.ForeColor = System.Drawing.Color.Red
        Me.txt_etcport.Location = New System.Drawing.Point(108, 184)
        Me.txt_etcport.MaxLength = 5
        Me.txt_etcport.Name = "txt_etcport"
        Me.txt_etcport.Size = New System.Drawing.Size(104, 23)
        Me.txt_etcport.TabIndex = 8
        Me.txt_etcport.Text = "9990"
        '
        'txt_etcip
        '
        Me.txt_etcip.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txt_etcip.Font = New System.Drawing.Font("Arial", 10.5!, System.Drawing.FontStyle.Bold)
        Me.txt_etcip.ForeColor = System.Drawing.Color.Red
        Me.txt_etcip.Location = New System.Drawing.Point(108, 159)
        Me.txt_etcip.Name = "txt_etcip"
        Me.txt_etcip.Size = New System.Drawing.Size(104, 23)
        Me.txt_etcip.TabIndex = 7
        Me.txt_etcip.Text = "192.168.0.1"
        '
        'label_deviceGateWay
        '
        Me.label_deviceGateWay.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.label_deviceGateWay.Font = New System.Drawing.Font("Arial", 10.5!, System.Drawing.FontStyle.Bold)
        Me.label_deviceGateWay.ForeColor = System.Drawing.Color.Red
        Me.label_deviceGateWay.Location = New System.Drawing.Point(108, 134)
        Me.label_deviceGateWay.Name = "label_deviceGateWay"
        Me.label_deviceGateWay.Size = New System.Drawing.Size(104, 23)
        Me.label_deviceGateWay.TabIndex = 6
        Me.label_deviceGateWay.Text = "192.168.0.1"
        '
        'label_deviceServer
        '
        Me.label_deviceServer.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.label_deviceServer.Font = New System.Drawing.Font("Arial", 10.5!, System.Drawing.FontStyle.Bold)
        Me.label_deviceServer.ForeColor = System.Drawing.Color.Red
        Me.label_deviceServer.Location = New System.Drawing.Point(108, 109)
        Me.label_deviceServer.Name = "label_deviceServer"
        Me.label_deviceServer.Size = New System.Drawing.Size(104, 23)
        Me.label_deviceServer.TabIndex = 5
        Me.label_deviceServer.Text = "192.168.0.170"
        '
        'label_networkClose
        '
        Me.label_networkClose.BackGround = Me.form_IpSetting
        Me.label_networkClose.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_networkClose.BorderColor = System.Drawing.Color.Black
        Me.label_networkClose.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_networkClose.LineSpacing = 0.0!
        Me.label_networkClose.Location = New System.Drawing.Point(186, 8)
        Me.label_networkClose.Name = "label_networkClose"
        Me.label_networkClose.OverlapOptimize = True
        Me.label_networkClose.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_networkClose.Radius = 3
        Me.label_networkClose.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_networkClose.Size = New System.Drawing.Size(25, 20)
        Me.label_networkClose.TabIndex = 4
        Me.label_networkClose.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_networkClose.TextColorDisable = System.Drawing.Color.Gray
        Me.label_networkClose.TextHAlign = SmartX.SmartLabel.TextHorAlign.Left
        Me.label_networkClose.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_networkClose.Wordwrap = False
        '
        'label_networkInit
        '
        Me.label_networkInit.BackGround = Me.form_IpSetting
        Me.label_networkInit.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_networkInit.BorderColor = System.Drawing.Color.Black
        Me.label_networkInit.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_networkInit.LineSpacing = 0.0!
        Me.label_networkInit.Location = New System.Drawing.Point(134, 8)
        Me.label_networkInit.Name = "label_networkInit"
        Me.label_networkInit.OverlapOptimize = True
        Me.label_networkInit.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_networkInit.Radius = 3
        Me.label_networkInit.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_networkInit.Size = New System.Drawing.Size(45, 20)
        Me.label_networkInit.TabIndex = 3
        Me.label_networkInit.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_networkInit.TextColorDisable = System.Drawing.Color.Gray
        Me.label_networkInit.TextHAlign = SmartX.SmartLabel.TextHorAlign.Left
        Me.label_networkInit.TextVAlign = SmartX.SmartLabel.TextVerAlign.Top
        Me.label_networkInit.Wordwrap = False
        '
        'label_devicePort
        '
        Me.label_devicePort.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.label_devicePort.Font = New System.Drawing.Font("Arial", 10.5!, System.Drawing.FontStyle.Bold)
        Me.label_devicePort.ForeColor = System.Drawing.Color.Red
        Me.label_devicePort.Location = New System.Drawing.Point(108, 85)
        Me.label_devicePort.MaxLength = 5
        Me.label_devicePort.Name = "label_devicePort"
        Me.label_devicePort.Size = New System.Drawing.Size(104, 23)
        Me.label_devicePort.TabIndex = 2
        Me.label_devicePort.Text = "9000"
        '
        'label_deviceSerialNumber
        '
        Me.label_deviceSerialNumber.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.label_deviceSerialNumber.Font = New System.Drawing.Font("Arial", 10.5!, System.Drawing.FontStyle.Bold)
        Me.label_deviceSerialNumber.ForeColor = System.Drawing.Color.Red
        Me.label_deviceSerialNumber.Location = New System.Drawing.Point(108, 59)
        Me.label_deviceSerialNumber.Name = "label_deviceSerialNumber"
        Me.label_deviceSerialNumber.Size = New System.Drawing.Size(104, 23)
        Me.label_deviceSerialNumber.TabIndex = 1
        Me.label_deviceSerialNumber.Text = "999998"
        '
        'label_deviceIp
        '
        Me.label_deviceIp.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.label_deviceIp.Font = New System.Drawing.Font("Arial", 10.5!, System.Drawing.FontStyle.Bold)
        Me.label_deviceIp.ForeColor = System.Drawing.Color.Red
        Me.label_deviceIp.Location = New System.Drawing.Point(108, 34)
        Me.label_deviceIp.Name = "label_deviceIp"
        Me.label_deviceIp.Size = New System.Drawing.Size(104, 23)
        Me.label_deviceIp.TabIndex = 0
        Me.label_deviceIp.Text = "192.168.0.77"
        '
        'radio_MR
        '
        Me.radio_MR.BackGround = Me.inner_SetCom
        Me.radio_MR.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_MR.Checked = False
        Me.radio_MR.GroupID = 19
        Me.radio_MR.ImageCheckRadioButton = Nothing
        Me.radio_MR.ImageUnCheckRadioButton = Nothing
        Me.radio_MR.Location = New System.Drawing.Point(598, 261)
        Me.radio_MR.Name = "radio_MR"
        Me.radio_MR.OutputOnly = False
        Me.radio_MR.OverlapOptimize = True
        Me.radio_MR.RadioBackColor = System.Drawing.Color.White
        Me.radio_MR.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_MR.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_MR.RadioSymbolSize = 18
        Me.radio_MR.Shadow = False
        Me.radio_MR.Size = New System.Drawing.Size(52, 23)
        Me.radio_MR.TabIndex = 132
        Me.radio_MR.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_MR.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_MR.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_R
        '
        Me.radio_R.BackGround = Me.inner_SetCom
        Me.radio_R.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_R.Checked = False
        Me.radio_R.GroupID = 19
        Me.radio_R.ImageCheckRadioButton = Nothing
        Me.radio_R.ImageUnCheckRadioButton = Nothing
        Me.radio_R.Location = New System.Drawing.Point(515, 262)
        Me.radio_R.Name = "radio_R"
        Me.radio_R.OutputOnly = False
        Me.radio_R.OverlapOptimize = True
        Me.radio_R.RadioBackColor = System.Drawing.Color.White
        Me.radio_R.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_R.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_R.RadioSymbolSize = 18
        Me.radio_R.Shadow = False
        Me.radio_R.Size = New System.Drawing.Size(52, 23)
        Me.radio_R.TabIndex = 131
        Me.radio_R.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_R.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_R.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_serverN
        '
        Me.radio_serverN.BackGround = Me.inner_SetCom
        Me.radio_serverN.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_serverN.Checked = True
        Me.radio_serverN.GroupID = 18
        Me.radio_serverN.ImageCheckRadioButton = Nothing
        Me.radio_serverN.ImageUnCheckRadioButton = Nothing
        Me.radio_serverN.Location = New System.Drawing.Point(343, 354)
        Me.radio_serverN.Name = "radio_serverN"
        Me.radio_serverN.OutputOnly = False
        Me.radio_serverN.OverlapOptimize = True
        Me.radio_serverN.RadioBackColor = System.Drawing.Color.White
        Me.radio_serverN.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_serverN.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_serverN.RadioSymbolSize = 18
        Me.radio_serverN.Shadow = False
        Me.radio_serverN.Size = New System.Drawing.Size(35, 23)
        Me.radio_serverN.TabIndex = 130
        Me.radio_serverN.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_serverN.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_serverN.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_etcServer
        '
        Me.radio_etcServer.BackGround = Me.inner_SetCom
        Me.radio_etcServer.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_etcServer.Checked = False
        Me.radio_etcServer.GroupID = 18
        Me.radio_etcServer.ImageCheckRadioButton = Nothing
        Me.radio_etcServer.ImageUnCheckRadioButton = Nothing
        Me.radio_etcServer.Location = New System.Drawing.Point(286, 354)
        Me.radio_etcServer.Name = "radio_etcServer"
        Me.radio_etcServer.OutputOnly = False
        Me.radio_etcServer.OverlapOptimize = True
        Me.radio_etcServer.RadioBackColor = System.Drawing.Color.White
        Me.radio_etcServer.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_etcServer.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_etcServer.RadioSymbolSize = 18
        Me.radio_etcServer.Shadow = False
        Me.radio_etcServer.Size = New System.Drawing.Size(35, 23)
        Me.radio_etcServer.TabIndex = 129
        Me.radio_etcServer.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_etcServer.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_etcServer.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_WellsysServerY
        '
        Me.radio_WellsysServerY.BackGround = Me.inner_SetCom
        Me.radio_WellsysServerY.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_WellsysServerY.Checked = False
        Me.radio_WellsysServerY.GroupID = 18
        Me.radio_WellsysServerY.ImageCheckRadioButton = Nothing
        Me.radio_WellsysServerY.ImageUnCheckRadioButton = Nothing
        Me.radio_WellsysServerY.Location = New System.Drawing.Point(186, 354)
        Me.radio_WellsysServerY.Name = "radio_WellsysServerY"
        Me.radio_WellsysServerY.OutputOnly = False
        Me.radio_WellsysServerY.OverlapOptimize = True
        Me.radio_WellsysServerY.RadioBackColor = System.Drawing.Color.White
        Me.radio_WellsysServerY.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_WellsysServerY.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_WellsysServerY.RadioSymbolSize = 18
        Me.radio_WellsysServerY.Shadow = False
        Me.radio_WellsysServerY.Size = New System.Drawing.Size(52, 23)
        Me.radio_WellsysServerY.TabIndex = 128
        Me.radio_WellsysServerY.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_WellsysServerY.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_WellsysServerY.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_FarmserverY
        '
        Me.radio_FarmserverY.BackGround = Me.inner_SetCom
        Me.radio_FarmserverY.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_FarmserverY.Checked = False
        Me.radio_FarmserverY.GroupID = 18
        Me.radio_FarmserverY.ImageCheckRadioButton = Nothing
        Me.radio_FarmserverY.ImageUnCheckRadioButton = Nothing
        Me.radio_FarmserverY.Location = New System.Drawing.Point(119, 354)
        Me.radio_FarmserverY.Name = "radio_FarmserverY"
        Me.radio_FarmserverY.OutputOnly = False
        Me.radio_FarmserverY.OverlapOptimize = True
        Me.radio_FarmserverY.RadioBackColor = System.Drawing.Color.White
        Me.radio_FarmserverY.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_FarmserverY.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_FarmserverY.RadioSymbolSize = 18
        Me.radio_FarmserverY.Shadow = False
        Me.radio_FarmserverY.Size = New System.Drawing.Size(52, 23)
        Me.radio_FarmserverY.TabIndex = 127
        Me.radio_FarmserverY.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_FarmserverY.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_FarmserverY.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'cb_password
        '
        Me.cb_password.BackGround = Me.inner_SetCom
        Me.cb_password.BackGroundColor = System.Drawing.Color.White
        Me.cb_password.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_password.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_password.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_password.CheckBoxSymbolSize = 18
        Me.cb_password.Checked = False
        Me.cb_password.CheckLineWidth = 3
        Me.cb_password.ImageCheckBox = Nothing
        Me.cb_password.ImageUnCheckBox = Nothing
        Me.cb_password.Location = New System.Drawing.Point(438, 353)
        Me.cb_password.Name = "cb_password"
        Me.cb_password.OverlapOptimize = True
        Me.cb_password.Size = New System.Drawing.Size(77, 25)
        Me.cb_password.TabIndex = 111
        Me.cb_password.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_password.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_password.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'btn_num1
        '
        Me.btn_num1.BackGround = Nothing
        Me.btn_num1.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_num1.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_num1.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_num1.ButtonImageAutoSize = True
        Me.btn_num1.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_num1.ButtonText = ""
        Me.btn_num1.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_num1.GroupID = 0
        Me.btn_num1.ImageDisable = Nothing
        Me.btn_num1.ImageDown = CType(resources.GetObject("btn_num1.ImageDown"), System.Drawing.Image)
        Me.btn_num1.ImageUp = CType(resources.GetObject("btn_num1.ImageUp"), System.Drawing.Image)
        Me.btn_num1.Location = New System.Drawing.Point(660, 351)
        Me.btn_num1.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_num1.Name = "btn_num1"
        Me.btn_num1.NestedClickEventPrevent = False
        Me.btn_num1.OutlinePixel = 2
        Me.btn_num1.OverlapOptimize = True
        Me.btn_num1.RepeatInterval = 200
        Me.btn_num1.RepeatIntervalAccelerate = Nothing
        Me.btn_num1.RoundSize = 10
        Me.btn_num1.SafeInterval = 200
        Me.btn_num1.Size = New System.Drawing.Size(48, 27)
        Me.btn_num1.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_num1.TabIndex = 110
        Me.btn_num1.Text = Nothing
        Me.btn_num1.TextColor = System.Drawing.Color.White
        Me.btn_num1.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_num1.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_num1.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_num1.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'tb_password
        '
        Me.tb_password.BackColor = System.Drawing.Color.Silver
        Me.tb_password.Enabled = False
        Me.tb_password.Location = New System.Drawing.Point(580, 353)
        Me.tb_password.MaxLength = 4
        Me.tb_password.Name = "tb_password"
        Me.tb_password.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.tb_password.Size = New System.Drawing.Size(69, 23)
        Me.tb_password.TabIndex = 109
        Me.tb_password.Text = "1111"
        '
        'btn_networkSetting
        '
        Me.btn_networkSetting.BackGround = Nothing
        Me.btn_networkSetting.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_networkSetting.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_networkSetting.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_networkSetting.ButtonImageAutoSize = True
        Me.btn_networkSetting.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_networkSetting.ButtonText = ""
        Me.btn_networkSetting.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_networkSetting.GroupID = 0
        Me.btn_networkSetting.ImageDisable = Nothing
        Me.btn_networkSetting.ImageDown = CType(resources.GetObject("btn_networkSetting.ImageDown"), System.Drawing.Image)
        Me.btn_networkSetting.ImageUp = CType(resources.GetObject("btn_networkSetting.ImageUp"), System.Drawing.Image)
        Me.btn_networkSetting.Location = New System.Drawing.Point(522, 202)
        Me.btn_networkSetting.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_networkSetting.Name = "btn_networkSetting"
        Me.btn_networkSetting.NestedClickEventPrevent = False
        Me.btn_networkSetting.OutlinePixel = 2
        Me.btn_networkSetting.OverlapOptimize = True
        Me.btn_networkSetting.RepeatInterval = 200
        Me.btn_networkSetting.RepeatIntervalAccelerate = Nothing
        Me.btn_networkSetting.RoundSize = 10
        Me.btn_networkSetting.SafeInterval = 200
        Me.btn_networkSetting.Size = New System.Drawing.Size(114, 39)
        Me.btn_networkSetting.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_networkSetting.TabIndex = 107
        Me.btn_networkSetting.Text = Nothing
        Me.btn_networkSetting.TextColor = System.Drawing.Color.White
        Me.btn_networkSetting.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_networkSetting.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_networkSetting.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_networkSetting.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_Load
        '
        Me.btn_Load.BackGround = Nothing
        Me.btn_Load.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_Load.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_Load.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_Load.ButtonImageAutoSize = True
        Me.btn_Load.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_Load.ButtonText = ""
        Me.btn_Load.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_Load.GroupID = 0
        Me.btn_Load.ImageDisable = Nothing
        Me.btn_Load.ImageDown = CType(resources.GetObject("btn_Load.ImageDown"), System.Drawing.Image)
        Me.btn_Load.ImageUp = CType(resources.GetObject("btn_Load.ImageUp"), System.Drawing.Image)
        Me.btn_Load.Location = New System.Drawing.Point(298, 277)
        Me.btn_Load.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_Load.Name = "btn_Load"
        Me.btn_Load.NestedClickEventPrevent = False
        Me.btn_Load.OutlinePixel = 2
        Me.btn_Load.OverlapOptimize = True
        Me.btn_Load.RepeatInterval = 200
        Me.btn_Load.RepeatIntervalAccelerate = Nothing
        Me.btn_Load.RoundSize = 10
        Me.btn_Load.SafeInterval = 200
        Me.btn_Load.Size = New System.Drawing.Size(93, 65)
        Me.btn_Load.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_Load.TabIndex = 106
        Me.btn_Load.Text = Nothing
        Me.btn_Load.TextColor = System.Drawing.Color.White
        Me.btn_Load.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_Load.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_Load.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_Load.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_backUp
        '
        Me.btn_backUp.BackGround = Nothing
        Me.btn_backUp.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_backUp.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_backUp.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_backUp.ButtonImageAutoSize = True
        Me.btn_backUp.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_backUp.ButtonText = ""
        Me.btn_backUp.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_backUp.GroupID = 0
        Me.btn_backUp.ImageDisable = Nothing
        Me.btn_backUp.ImageDown = CType(resources.GetObject("btn_backUp.ImageDown"), System.Drawing.Image)
        Me.btn_backUp.ImageUp = CType(resources.GetObject("btn_backUp.ImageUp"), System.Drawing.Image)
        Me.btn_backUp.Location = New System.Drawing.Point(297, 198)
        Me.btn_backUp.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_backUp.Name = "btn_backUp"
        Me.btn_backUp.NestedClickEventPrevent = False
        Me.btn_backUp.OutlinePixel = 2
        Me.btn_backUp.OverlapOptimize = True
        Me.btn_backUp.RepeatInterval = 200
        Me.btn_backUp.RepeatIntervalAccelerate = Nothing
        Me.btn_backUp.RoundSize = 10
        Me.btn_backUp.SafeInterval = 200
        Me.btn_backUp.Size = New System.Drawing.Size(93, 65)
        Me.btn_backUp.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_backUp.TabIndex = 105
        Me.btn_backUp.Text = Nothing
        Me.btn_backUp.TextColor = System.Drawing.Color.White
        Me.btn_backUp.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_backUp.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_backUp.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_backUp.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'ud_COM
        '
        Me.ud_COM.BackGround = Nothing
        Me.ud_COM.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(174, Byte), Integer))
        Me.ud_COM.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_COM.BorderStyle = SmartX.SmartUpDown.BORDERSTYLES.FixedSingle
        '
        '
        '
        Me.ud_COM.ButtonDown.BackGround = Nothing
        Me.ud_COM.ButtonDown.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_COM.ButtonDown.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_COM.ButtonDown.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_COM.ButtonDown.ButtonImageAutoSize = False
        Me.ud_COM.ButtonDown.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_COM.ButtonDown.ButtonText = ""
        Me.ud_COM.ButtonDown.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_COM.ButtonDown.GroupID = 0
        Me.ud_COM.ButtonDown.ImageDisable = Nothing
        Me.ud_COM.ButtonDown.ImageDown = CType(resources.GetObject("resource.ImageDown"), System.Drawing.Image)
        Me.ud_COM.ButtonDown.ImageUp = CType(resources.GetObject("resource.ImageUp"), System.Drawing.Image)
        Me.ud_COM.ButtonDown.Location = New System.Drawing.Point(57, 31)
        Me.ud_COM.ButtonDown.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_COM.ButtonDown.Name = "SmartUpDown_m_butDown"
        Me.ud_COM.ButtonDown.NestedClickEventPrevent = False
        Me.ud_COM.ButtonDown.OutlinePixel = 1
        Me.ud_COM.ButtonDown.OverlapOptimize = True
        Me.ud_COM.ButtonDown.RepeatInterval = 200
        Me.ud_COM.ButtonDown.RepeatIntervalAccelerate = Nothing
        Me.ud_COM.ButtonDown.RoundSize = 10
        Me.ud_COM.ButtonDown.SafeInterval = 200
        Me.ud_COM.ButtonDown.Size = New System.Drawing.Size(30, 28)
        Me.ud_COM.ButtonDown.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.ud_COM.ButtonDown.TabIndex = 0
        Me.ud_COM.ButtonDown.Text = Nothing
        Me.ud_COM.ButtonDown.TextColor = System.Drawing.Color.White
        Me.ud_COM.ButtonDown.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_COM.ButtonDown.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_COM.ButtonDown.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_COM.ButtonDown.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        '
        '
        Me.ud_COM.ButtonUp.BackGround = Nothing
        Me.ud_COM.ButtonUp.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_COM.ButtonUp.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_COM.ButtonUp.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_COM.ButtonUp.ButtonImageAutoSize = False
        Me.ud_COM.ButtonUp.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_COM.ButtonUp.ButtonText = ""
        Me.ud_COM.ButtonUp.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_COM.ButtonUp.GroupID = 0
        Me.ud_COM.ButtonUp.ImageDisable = Nothing
        Me.ud_COM.ButtonUp.ImageDown = CType(resources.GetObject("resource.ImageDown1"), System.Drawing.Image)
        Me.ud_COM.ButtonUp.ImageUp = CType(resources.GetObject("resource.ImageUp1"), System.Drawing.Image)
        Me.ud_COM.ButtonUp.Location = New System.Drawing.Point(57, 2)
        Me.ud_COM.ButtonUp.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_COM.ButtonUp.Name = "SmartUpDown_m_butUp"
        Me.ud_COM.ButtonUp.NestedClickEventPrevent = False
        Me.ud_COM.ButtonUp.OutlinePixel = 1
        Me.ud_COM.ButtonUp.OverlapOptimize = True
        Me.ud_COM.ButtonUp.RepeatInterval = 200
        Me.ud_COM.ButtonUp.RepeatIntervalAccelerate = Nothing
        Me.ud_COM.ButtonUp.RoundSize = 10
        Me.ud_COM.ButtonUp.SafeInterval = 200
        Me.ud_COM.ButtonUp.Size = New System.Drawing.Size(30, 28)
        Me.ud_COM.ButtonUp.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.ud_COM.ButtonUp.TabIndex = 1
        Me.ud_COM.ButtonUp.Text = Nothing
        Me.ud_COM.ButtonUp.TextColor = System.Drawing.Color.White
        Me.ud_COM.ButtonUp.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_COM.ButtonUp.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_COM.ButtonUp.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_COM.ButtonUp.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        Me.ud_COM.DataSource = Nothing
        Me.ud_COM.Font = New System.Drawing.Font("Arial", 20.0!, System.Drawing.FontStyle.Bold)
        Me.ud_COM.FormatString = ""
        Me.ud_COM.Increment = New Decimal(New Integer() {1, 0, 0, 0})
        Me.ud_COM.LayoutStyle = SmartX.SmartUpDown.LAYOUTSTYPES.RIGHT1
        Me.ud_COM.Location = New System.Drawing.Point(439, 117)
        Me.ud_COM.Maximum = New Decimal(New Integer() {3, 0, 0, 0})
        Me.ud_COM.Minimum = New Decimal(New Integer() {2, 0, 0, 0})
        Me.ud_COM.Name = "ud_COM"
        Me.ud_COM.OverlapOptimize = True
        Me.ud_COM.RepeatInterval = 200
        Me.ud_COM.RepeatIntervalAccelerate = Nothing
        Me.ud_COM.SafeInterval = 200
        Me.ud_COM.SelectItemIndex = 0
        Me.ud_COM.Size = New System.Drawing.Size(89, 61)
        Me.ud_COM.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.ud_COM.TabIndex = 104
        Me.ud_COM.TextColor = System.Drawing.Color.White
        Me.ud_COM.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_COM.TextHAlign = SmartX.SmartUpDown.TextHorAlign.Middle
        Me.ud_COM.TextHeight = 54
        Me.ud_COM.TextLabelBoundaryLine = True
        Me.ud_COM.TextLocation = New System.Drawing.Point(3, 3)
        Me.ud_COM.TextVAlign = SmartX.SmartUpDown.TextVerAlign.Middle
        Me.ud_COM.TextWidth = 51
        Me.ud_COM.Units = ""
        Me.ud_COM.UpDownButtonSize = 30
        Me.ud_COM.Value = New Decimal(New Integer() {2, 0, 0, 0})
        Me.ud_COM.ValueItems = Nothing
        '
        'btn_comSave
        '
        Me.btn_comSave.BackGround = Nothing
        Me.btn_comSave.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_comSave.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_comSave.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_comSave.ButtonImageAutoSize = True
        Me.btn_comSave.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_comSave.ButtonText = ""
        Me.btn_comSave.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_comSave.GroupID = 0
        Me.btn_comSave.ImageDisable = Nothing
        Me.btn_comSave.ImageDown = CType(resources.GetObject("btn_comSave.ImageDown"), System.Drawing.Image)
        Me.btn_comSave.ImageUp = CType(resources.GetObject("btn_comSave.ImageUp"), System.Drawing.Image)
        Me.btn_comSave.Location = New System.Drawing.Point(662, 109)
        Me.btn_comSave.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_comSave.Name = "btn_comSave"
        Me.btn_comSave.NestedClickEventPrevent = False
        Me.btn_comSave.OutlinePixel = 2
        Me.btn_comSave.OverlapOptimize = True
        Me.btn_comSave.RepeatInterval = 200
        Me.btn_comSave.RepeatIntervalAccelerate = Nothing
        Me.btn_comSave.RoundSize = 10
        Me.btn_comSave.SafeInterval = 200
        Me.btn_comSave.Size = New System.Drawing.Size(109, 75)
        Me.btn_comSave.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_comSave.TabIndex = 103
        Me.btn_comSave.Text = Nothing
        Me.btn_comSave.TextColor = System.Drawing.Color.White
        Me.btn_comSave.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_comSave.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_comSave.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_comSave.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_sound
        '
        Me.btn_sound.BackGround = Nothing
        Me.btn_sound.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_sound.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_sound.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_sound.ButtonImageAutoSize = True
        Me.btn_sound.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_sound.ButtonText = ""
        Me.btn_sound.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_sound.GroupID = 0
        Me.btn_sound.ImageDisable = Nothing
        Me.btn_sound.ImageDown = CType(resources.GetObject("btn_sound.ImageDown"), System.Drawing.Image)
        Me.btn_sound.ImageUp = CType(resources.GetObject("btn_sound.ImageUp"), System.Drawing.Image)
        Me.btn_sound.Location = New System.Drawing.Point(300, 109)
        Me.btn_sound.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_sound.Name = "btn_sound"
        Me.btn_sound.NestedClickEventPrevent = False
        Me.btn_sound.OutlinePixel = 2
        Me.btn_sound.OverlapOptimize = True
        Me.btn_sound.RepeatInterval = 200
        Me.btn_sound.RepeatIntervalAccelerate = Nothing
        Me.btn_sound.RoundSize = 10
        Me.btn_sound.SafeInterval = 200
        Me.btn_sound.Size = New System.Drawing.Size(109, 75)
        Me.btn_sound.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_sound.TabIndex = 102
        Me.btn_sound.Text = Nothing
        Me.btn_sound.TextColor = System.Drawing.Color.White
        Me.btn_sound.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_sound.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_sound.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_sound.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_date
        '
        Me.btn_date.BackGround = Nothing
        Me.btn_date.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_date.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_date.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_date.ButtonImageAutoSize = True
        Me.btn_date.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_date.ButtonText = ""
        Me.btn_date.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_date.GroupID = 0
        Me.btn_date.ImageDisable = Nothing
        Me.btn_date.ImageDown = CType(resources.GetObject("btn_date.ImageDown"), System.Drawing.Image)
        Me.btn_date.ImageUp = CType(resources.GetObject("btn_date.ImageUp"), System.Drawing.Image)
        Me.btn_date.Location = New System.Drawing.Point(164, 109)
        Me.btn_date.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_date.Name = "btn_date"
        Me.btn_date.NestedClickEventPrevent = False
        Me.btn_date.OutlinePixel = 2
        Me.btn_date.OverlapOptimize = True
        Me.btn_date.RepeatInterval = 200
        Me.btn_date.RepeatIntervalAccelerate = Nothing
        Me.btn_date.RoundSize = 10
        Me.btn_date.SafeInterval = 200
        Me.btn_date.Size = New System.Drawing.Size(109, 75)
        Me.btn_date.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_date.TabIndex = 101
        Me.btn_date.Text = Nothing
        Me.btn_date.TextColor = System.Drawing.Color.White
        Me.btn_date.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_date.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_date.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_date.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_calibration
        '
        Me.btn_calibration.BackGround = Nothing
        Me.btn_calibration.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_calibration.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_calibration.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_calibration.ButtonImageAutoSize = True
        Me.btn_calibration.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_calibration.ButtonText = ""
        Me.btn_calibration.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_calibration.GroupID = 0
        Me.btn_calibration.ImageDisable = Nothing
        Me.btn_calibration.ImageDown = CType(resources.GetObject("btn_calibration.ImageDown"), System.Drawing.Image)
        Me.btn_calibration.ImageUp = CType(resources.GetObject("btn_calibration.ImageUp"), System.Drawing.Image)
        Me.btn_calibration.Location = New System.Drawing.Point(33, 109)
        Me.btn_calibration.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_calibration.Name = "btn_calibration"
        Me.btn_calibration.NestedClickEventPrevent = False
        Me.btn_calibration.OutlinePixel = 2
        Me.btn_calibration.OverlapOptimize = True
        Me.btn_calibration.RepeatInterval = 200
        Me.btn_calibration.RepeatIntervalAccelerate = Nothing
        Me.btn_calibration.RoundSize = 10
        Me.btn_calibration.SafeInterval = 200
        Me.btn_calibration.Size = New System.Drawing.Size(109, 75)
        Me.btn_calibration.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_calibration.TabIndex = 100
        Me.btn_calibration.Text = Nothing
        Me.btn_calibration.TextColor = System.Drawing.Color.White
        Me.btn_calibration.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_calibration.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_calibration.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_calibration.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_save_comset
        '
        Me.btn_save_comset.BackGround = Nothing
        Me.btn_save_comset.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_save_comset.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_save_comset.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_save_comset.ButtonImageAutoSize = True
        Me.btn_save_comset.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_save_comset.ButtonText = ""
        Me.btn_save_comset.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_save_comset.GroupID = 0
        Me.btn_save_comset.ImageDisable = Nothing
        Me.btn_save_comset.ImageDown = CType(resources.GetObject("btn_save_comset.ImageDown"), System.Drawing.Image)
        Me.btn_save_comset.ImageUp = CType(resources.GetObject("btn_save_comset.ImageUp"), System.Drawing.Image)
        Me.btn_save_comset.Location = New System.Drawing.Point(621, 408)
        Me.btn_save_comset.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_save_comset.Name = "btn_save_comset"
        Me.btn_save_comset.NestedClickEventPrevent = False
        Me.btn_save_comset.OutlinePixel = 2
        Me.btn_save_comset.OverlapOptimize = True
        Me.btn_save_comset.RepeatInterval = 200
        Me.btn_save_comset.RepeatIntervalAccelerate = Nothing
        Me.btn_save_comset.RoundSize = 10
        Me.btn_save_comset.SafeInterval = 200
        Me.btn_save_comset.Size = New System.Drawing.Size(75, 65)
        Me.btn_save_comset.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_save_comset.TabIndex = 99
        Me.btn_save_comset.Text = Nothing
        Me.btn_save_comset.TextColor = System.Drawing.Color.White
        Me.btn_save_comset.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_save_comset.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_save_comset.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_save_comset.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_back6
        '
        Me.btn_back6.BackGround = Nothing
        Me.btn_back6.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_back6.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_back6.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_back6.ButtonImageAutoSize = True
        Me.btn_back6.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_back6.ButtonText = ""
        Me.btn_back6.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_back6.GroupID = 0
        Me.btn_back6.ImageDisable = Nothing
        Me.btn_back6.ImageDown = CType(resources.GetObject("btn_back6.ImageDown"), System.Drawing.Image)
        Me.btn_back6.ImageUp = CType(resources.GetObject("btn_back6.ImageUp"), System.Drawing.Image)
        Me.btn_back6.Location = New System.Drawing.Point(700, 408)
        Me.btn_back6.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_back6.Name = "btn_back6"
        Me.btn_back6.NestedClickEventPrevent = False
        Me.btn_back6.OutlinePixel = 2
        Me.btn_back6.OverlapOptimize = True
        Me.btn_back6.RepeatInterval = 200
        Me.btn_back6.RepeatIntervalAccelerate = Nothing
        Me.btn_back6.RoundSize = 10
        Me.btn_back6.SafeInterval = 200
        Me.btn_back6.Size = New System.Drawing.Size(93, 65)
        Me.btn_back6.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_back6.TabIndex = 98
        Me.btn_back6.Text = Nothing
        Me.btn_back6.TextColor = System.Drawing.Color.White
        Me.btn_back6.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_back6.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_back6.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_back6.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'inner_SetSensorCorrection
        '
        Me.inner_SetSensorCorrection.BackGroundFillStyle = SmartXUIBase.SmartUIControlFormBase.BackGroundFillStyles.SolidColor_BackGroundColor
        Me.inner_SetSensorCorrection.BackImage = CType(resources.GetObject("inner_SetSensorCorrection.BackImage"), System.Drawing.Image)
        Me.inner_SetSensorCorrection.CenterLocation = False
        Me.inner_SetSensorCorrection.Controls.Add(Me.btn_save_correction)
        Me.inner_SetSensorCorrection.Controls.Add(Me.btn_back5)
        Me.inner_SetSensorCorrection.Controls.Add(Me.cb_AutoUpdate)
        Me.inner_SetSensorCorrection.Controls.Add(Me.ud_MinWatherValueSetting)
        Me.inner_SetSensorCorrection.Controls.Add(Me.ud_MaxWatherValueSetting)
        Me.inner_SetSensorCorrection.Controls.Add(Me.label_NowSenSerValue)
        Me.inner_SetSensorCorrection.Controls.Add(Me.label_NowMoistureConTent)
        Me.inner_SetSensorCorrection.Controls.Add(Me.ud_CO2_correctionV_A)
        Me.inner_SetSensorCorrection.Controls.Add(Me.label_CO2_correction_A)
        Me.inner_SetSensorCorrection.Controls.Add(Me.label_CO2_A)
        Me.inner_SetSensorCorrection.Controls.Add(Me.ud_rHumidity_correctionV_A)
        Me.inner_SetSensorCorrection.Controls.Add(Me.label_rHumidity_correction_A)
        Me.inner_SetSensorCorrection.Controls.Add(Me.label_rHumidity_A)
        Me.inner_SetSensorCorrection.Controls.Add(Me.ud_rTemp_correctionV_A)
        Me.inner_SetSensorCorrection.Controls.Add(Me.label_rTemp_correction_A)
        Me.inner_SetSensorCorrection.Controls.Add(Me.label_rTemp_A)
        Me.inner_SetSensorCorrection.Controls.Add(Me.ud_mTemp_correctionV)
        Me.inner_SetSensorCorrection.Controls.Add(Me.label_mTemp_correction)
        Me.inner_SetSensorCorrection.Controls.Add(Me.label_mTemp)
        Me.inner_SetSensorCorrection.Controls.Add(Me.ud_solar_correctionV)
        Me.inner_SetSensorCorrection.Controls.Add(Me.label_solar_correction)
        Me.inner_SetSensorCorrection.Controls.Add(Me.label_solar)
        Me.inner_SetSensorCorrection.Controls.Add(Me.ud_monitorPh_correctionV)
        Me.inner_SetSensorCorrection.Controls.Add(Me.label_monitorPh_correction)
        Me.inner_SetSensorCorrection.Controls.Add(Me.label_monitorPh)
        Me.inner_SetSensorCorrection.Controls.Add(Me.ud_ph_correctionV)
        Me.inner_SetSensorCorrection.Controls.Add(Me.label_ph_correction)
        Me.inner_SetSensorCorrection.Controls.Add(Me.label_ph)
        Me.inner_SetSensorCorrection.Controls.Add(Me.ud_ec_correctionV)
        Me.inner_SetSensorCorrection.Controls.Add(Me.label_ec_correction)
        Me.inner_SetSensorCorrection.Controls.Add(Me.label_ec)
        Me.inner_SetSensorCorrection.GradationColorBottom = System.Drawing.Color.Gray
        Me.inner_SetSensorCorrection.GradationColorTop = System.Drawing.Color.White
        Me.inner_SetSensorCorrection.LCDDirection = SmartXUIBase.SmartUIControlFormBase.LCDDIRECTIONS.HORIZONTAL
        Me.inner_SetSensorCorrection.LCDSize = SmartXUIBase.SmartUIControlFormBase.LCDRESOLUTION.LCD800X480
        Me.inner_SetSensorCorrection.Location = New System.Drawing.Point(820, 500)
        Me.inner_SetSensorCorrection.Mode = SmartXUIBase.SmartUIControlFormBase.RUNMODE.DEVELOPER
        Me.inner_SetSensorCorrection.Name = "inner_SetSensorCorrection"
        Me.inner_SetSensorCorrection.PasswordDialog.AdminPassword = "123"
        Me.inner_SetSensorCorrection.PasswordDialog.Title = "관리자 비밀번호를 입력하세요"
        Me.inner_SetSensorCorrection.Size = New System.Drawing.Size(800, 480)
        Me.inner_SetSensorCorrection.SpecialFunctionClickMode = SmartXUIBase.SmartUIControlFormBase.SpecialFunctionClickModeType.SpecialFunctionClickEvent
        Me.inner_SetSensorCorrection.SpecialFunctionClickPointSize = 100
        '
        'btn_save_correction
        '
        Me.btn_save_correction.BackGround = Nothing
        Me.btn_save_correction.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_save_correction.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_save_correction.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_save_correction.ButtonImageAutoSize = True
        Me.btn_save_correction.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_save_correction.ButtonText = ""
        Me.btn_save_correction.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_save_correction.GroupID = 0
        Me.btn_save_correction.ImageDisable = Nothing
        Me.btn_save_correction.ImageDown = CType(resources.GetObject("btn_save_correction.ImageDown"), System.Drawing.Image)
        Me.btn_save_correction.ImageUp = CType(resources.GetObject("btn_save_correction.ImageUp"), System.Drawing.Image)
        Me.btn_save_correction.Location = New System.Drawing.Point(621, 408)
        Me.btn_save_correction.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_save_correction.Name = "btn_save_correction"
        Me.btn_save_correction.NestedClickEventPrevent = False
        Me.btn_save_correction.OutlinePixel = 2
        Me.btn_save_correction.OverlapOptimize = True
        Me.btn_save_correction.RepeatInterval = 200
        Me.btn_save_correction.RepeatIntervalAccelerate = Nothing
        Me.btn_save_correction.RoundSize = 10
        Me.btn_save_correction.SafeInterval = 200
        Me.btn_save_correction.Size = New System.Drawing.Size(75, 65)
        Me.btn_save_correction.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_save_correction.TabIndex = 157
        Me.btn_save_correction.Text = Nothing
        Me.btn_save_correction.TextColor = System.Drawing.Color.White
        Me.btn_save_correction.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_save_correction.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_save_correction.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_save_correction.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_back5
        '
        Me.btn_back5.BackGround = Nothing
        Me.btn_back5.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_back5.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_back5.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_back5.ButtonImageAutoSize = True
        Me.btn_back5.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_back5.ButtonText = ""
        Me.btn_back5.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_back5.GroupID = 0
        Me.btn_back5.ImageDisable = Nothing
        Me.btn_back5.ImageDown = CType(resources.GetObject("btn_back5.ImageDown"), System.Drawing.Image)
        Me.btn_back5.ImageUp = CType(resources.GetObject("btn_back5.ImageUp"), System.Drawing.Image)
        Me.btn_back5.Location = New System.Drawing.Point(700, 408)
        Me.btn_back5.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_back5.Name = "btn_back5"
        Me.btn_back5.NestedClickEventPrevent = False
        Me.btn_back5.OutlinePixel = 2
        Me.btn_back5.OverlapOptimize = True
        Me.btn_back5.RepeatInterval = 200
        Me.btn_back5.RepeatIntervalAccelerate = Nothing
        Me.btn_back5.RoundSize = 10
        Me.btn_back5.SafeInterval = 200
        Me.btn_back5.Size = New System.Drawing.Size(93, 65)
        Me.btn_back5.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_back5.TabIndex = 156
        Me.btn_back5.Text = Nothing
        Me.btn_back5.TextColor = System.Drawing.Color.White
        Me.btn_back5.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_back5.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_back5.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_back5.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'cb_AutoUpdate
        '
        Me.cb_AutoUpdate.BackGround = Me.inner_SetSensorCorrection
        Me.cb_AutoUpdate.BackGroundColor = System.Drawing.Color.White
        Me.cb_AutoUpdate.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_AutoUpdate.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_AutoUpdate.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_AutoUpdate.CheckBoxSymbolSize = 16
        Me.cb_AutoUpdate.Checked = False
        Me.cb_AutoUpdate.CheckLineWidth = 3
        Me.cb_AutoUpdate.ImageCheckBox = Nothing
        Me.cb_AutoUpdate.ImageUnCheckBox = Nothing
        Me.cb_AutoUpdate.Location = New System.Drawing.Point(591, 267)
        Me.cb_AutoUpdate.Name = "cb_AutoUpdate"
        Me.cb_AutoUpdate.OverlapOptimize = True
        Me.cb_AutoUpdate.Size = New System.Drawing.Size(77, 18)
        Me.cb_AutoUpdate.TabIndex = 155
        Me.cb_AutoUpdate.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_AutoUpdate.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_AutoUpdate.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'ud_MinWatherValueSetting
        '
        Me.ud_MinWatherValueSetting.BackGround = Me.inner_SetSensorCorrection
        Me.ud_MinWatherValueSetting.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.ud_MinWatherValueSetting.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_MinWatherValueSetting.BorderStyle = SmartX.SmartUpDown.BORDERSTYLES.FixedSingle
        '
        '
        '
        Me.ud_MinWatherValueSetting.ButtonDown.BackGround = Nothing
        Me.ud_MinWatherValueSetting.ButtonDown.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_MinWatherValueSetting.ButtonDown.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_MinWatherValueSetting.ButtonDown.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_MinWatherValueSetting.ButtonDown.ButtonImageAutoSize = False
        Me.ud_MinWatherValueSetting.ButtonDown.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_MinWatherValueSetting.ButtonDown.ButtonText = ""
        Me.ud_MinWatherValueSetting.ButtonDown.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_MinWatherValueSetting.ButtonDown.GroupID = 0
        Me.ud_MinWatherValueSetting.ButtonDown.ImageDisable = Nothing
        Me.ud_MinWatherValueSetting.ButtonDown.ImageDown = CType(resources.GetObject("resource.ImageDown2"), System.Drawing.Image)
        Me.ud_MinWatherValueSetting.ButtonDown.ImageUp = CType(resources.GetObject("resource.ImageUp2"), System.Drawing.Image)
        Me.ud_MinWatherValueSetting.ButtonDown.Location = New System.Drawing.Point(109, 1)
        Me.ud_MinWatherValueSetting.ButtonDown.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_MinWatherValueSetting.ButtonDown.Name = "SmartUpDown_m_butDown"
        Me.ud_MinWatherValueSetting.ButtonDown.NestedClickEventPrevent = False
        Me.ud_MinWatherValueSetting.ButtonDown.OutlinePixel = 1
        Me.ud_MinWatherValueSetting.ButtonDown.OverlapOptimize = True
        Me.ud_MinWatherValueSetting.ButtonDown.RepeatInterval = 100
        Me.ud_MinWatherValueSetting.ButtonDown.RepeatIntervalAccelerate = Nothing
        Me.ud_MinWatherValueSetting.ButtonDown.RoundSize = 10
        Me.ud_MinWatherValueSetting.ButtonDown.SafeInterval = 100
        Me.ud_MinWatherValueSetting.ButtonDown.Size = New System.Drawing.Size(30, 27)
        Me.ud_MinWatherValueSetting.ButtonDown.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_MinWatherValueSetting.ButtonDown.TabIndex = 0
        Me.ud_MinWatherValueSetting.ButtonDown.Text = Nothing
        Me.ud_MinWatherValueSetting.ButtonDown.TextColor = System.Drawing.Color.White
        Me.ud_MinWatherValueSetting.ButtonDown.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_MinWatherValueSetting.ButtonDown.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_MinWatherValueSetting.ButtonDown.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_MinWatherValueSetting.ButtonDown.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        '
        '
        Me.ud_MinWatherValueSetting.ButtonUp.BackGround = Nothing
        Me.ud_MinWatherValueSetting.ButtonUp.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_MinWatherValueSetting.ButtonUp.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_MinWatherValueSetting.ButtonUp.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_MinWatherValueSetting.ButtonUp.ButtonImageAutoSize = False
        Me.ud_MinWatherValueSetting.ButtonUp.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_MinWatherValueSetting.ButtonUp.ButtonText = ""
        Me.ud_MinWatherValueSetting.ButtonUp.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_MinWatherValueSetting.ButtonUp.GroupID = 0
        Me.ud_MinWatherValueSetting.ButtonUp.ImageDisable = Nothing
        Me.ud_MinWatherValueSetting.ButtonUp.ImageDown = CType(resources.GetObject("resource.ImageDown3"), System.Drawing.Image)
        Me.ud_MinWatherValueSetting.ButtonUp.ImageUp = CType(resources.GetObject("resource.ImageUp3"), System.Drawing.Image)
        Me.ud_MinWatherValueSetting.ButtonUp.Location = New System.Drawing.Point(78, 1)
        Me.ud_MinWatherValueSetting.ButtonUp.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_MinWatherValueSetting.ButtonUp.Name = "SmartUpDown_m_butUp"
        Me.ud_MinWatherValueSetting.ButtonUp.NestedClickEventPrevent = False
        Me.ud_MinWatherValueSetting.ButtonUp.OutlinePixel = 1
        Me.ud_MinWatherValueSetting.ButtonUp.OverlapOptimize = True
        Me.ud_MinWatherValueSetting.ButtonUp.RepeatInterval = 100
        Me.ud_MinWatherValueSetting.ButtonUp.RepeatIntervalAccelerate = Nothing
        Me.ud_MinWatherValueSetting.ButtonUp.RoundSize = 10
        Me.ud_MinWatherValueSetting.ButtonUp.SafeInterval = 100
        Me.ud_MinWatherValueSetting.ButtonUp.Size = New System.Drawing.Size(30, 27)
        Me.ud_MinWatherValueSetting.ButtonUp.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_MinWatherValueSetting.ButtonUp.TabIndex = 1
        Me.ud_MinWatherValueSetting.ButtonUp.Text = Nothing
        Me.ud_MinWatherValueSetting.ButtonUp.TextColor = System.Drawing.Color.White
        Me.ud_MinWatherValueSetting.ButtonUp.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_MinWatherValueSetting.ButtonUp.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_MinWatherValueSetting.ButtonUp.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_MinWatherValueSetting.ButtonUp.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        Me.ud_MinWatherValueSetting.DataSource = Nothing
        Me.ud_MinWatherValueSetting.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.ud_MinWatherValueSetting.FormatString = "0"
        Me.ud_MinWatherValueSetting.Increment = New Decimal(New Integer() {10, 0, 0, 0})
        Me.ud_MinWatherValueSetting.LayoutStyle = SmartX.SmartUpDown.LAYOUTSTYPES.CUSTOM
        Me.ud_MinWatherValueSetting.Location = New System.Drawing.Point(640, 345)
        Me.ud_MinWatherValueSetting.Maximum = New Decimal(New Integer() {990, 0, 0, 0})
        Me.ud_MinWatherValueSetting.Minimum = New Decimal(New Integer() {0, 0, 0, 0})
        Me.ud_MinWatherValueSetting.Name = "ud_MinWatherValueSetting"
        Me.ud_MinWatherValueSetting.OverlapOptimize = True
        Me.ud_MinWatherValueSetting.RepeatInterval = 100
        Me.ud_MinWatherValueSetting.RepeatIntervalAccelerate = Nothing
        Me.ud_MinWatherValueSetting.SafeInterval = 100
        Me.ud_MinWatherValueSetting.SelectItemIndex = 0
        Me.ud_MinWatherValueSetting.Size = New System.Drawing.Size(140, 27)
        Me.ud_MinWatherValueSetting.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_MinWatherValueSetting.TabIndex = 154
        Me.ud_MinWatherValueSetting.Text = "0"
        Me.ud_MinWatherValueSetting.TextColor = System.Drawing.Color.Red
        Me.ud_MinWatherValueSetting.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_MinWatherValueSetting.TextHAlign = SmartX.SmartUpDown.TextHorAlign.Right
        Me.ud_MinWatherValueSetting.TextHeight = 25
        Me.ud_MinWatherValueSetting.TextLabelBoundaryLine = True
        Me.ud_MinWatherValueSetting.TextLocation = New System.Drawing.Point(0, 0)
        Me.ud_MinWatherValueSetting.TextVAlign = SmartX.SmartUpDown.TextVerAlign.Middle
        Me.ud_MinWatherValueSetting.TextWidth = 62
        Me.ud_MinWatherValueSetting.Units = ""
        Me.ud_MinWatherValueSetting.UpDownButtonSize = 30
        Me.ud_MinWatherValueSetting.Value = New Decimal(New Integer() {0, 0, 0, 0})
        Me.ud_MinWatherValueSetting.ValueItems = Nothing
        '
        'ud_MaxWatherValueSetting
        '
        Me.ud_MaxWatherValueSetting.BackGround = Me.inner_SetSensorCorrection
        Me.ud_MaxWatherValueSetting.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.ud_MaxWatherValueSetting.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_MaxWatherValueSetting.BorderStyle = SmartX.SmartUpDown.BORDERSTYLES.FixedSingle
        '
        '
        '
        Me.ud_MaxWatherValueSetting.ButtonDown.BackGround = Nothing
        Me.ud_MaxWatherValueSetting.ButtonDown.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_MaxWatherValueSetting.ButtonDown.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_MaxWatherValueSetting.ButtonDown.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_MaxWatherValueSetting.ButtonDown.ButtonImageAutoSize = False
        Me.ud_MaxWatherValueSetting.ButtonDown.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_MaxWatherValueSetting.ButtonDown.ButtonText = ""
        Me.ud_MaxWatherValueSetting.ButtonDown.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_MaxWatherValueSetting.ButtonDown.GroupID = 0
        Me.ud_MaxWatherValueSetting.ButtonDown.ImageDisable = Nothing
        Me.ud_MaxWatherValueSetting.ButtonDown.ImageDown = CType(resources.GetObject("resource.ImageDown4"), System.Drawing.Image)
        Me.ud_MaxWatherValueSetting.ButtonDown.ImageUp = CType(resources.GetObject("resource.ImageUp4"), System.Drawing.Image)
        Me.ud_MaxWatherValueSetting.ButtonDown.Location = New System.Drawing.Point(109, 1)
        Me.ud_MaxWatherValueSetting.ButtonDown.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_MaxWatherValueSetting.ButtonDown.Name = "SmartUpDown_m_butDown"
        Me.ud_MaxWatherValueSetting.ButtonDown.NestedClickEventPrevent = False
        Me.ud_MaxWatherValueSetting.ButtonDown.OutlinePixel = 1
        Me.ud_MaxWatherValueSetting.ButtonDown.OverlapOptimize = True
        Me.ud_MaxWatherValueSetting.ButtonDown.RepeatInterval = 100
        Me.ud_MaxWatherValueSetting.ButtonDown.RepeatIntervalAccelerate = Nothing
        Me.ud_MaxWatherValueSetting.ButtonDown.RoundSize = 10
        Me.ud_MaxWatherValueSetting.ButtonDown.SafeInterval = 100
        Me.ud_MaxWatherValueSetting.ButtonDown.Size = New System.Drawing.Size(30, 27)
        Me.ud_MaxWatherValueSetting.ButtonDown.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_MaxWatherValueSetting.ButtonDown.TabIndex = 0
        Me.ud_MaxWatherValueSetting.ButtonDown.Text = Nothing
        Me.ud_MaxWatherValueSetting.ButtonDown.TextColor = System.Drawing.Color.White
        Me.ud_MaxWatherValueSetting.ButtonDown.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_MaxWatherValueSetting.ButtonDown.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_MaxWatherValueSetting.ButtonDown.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_MaxWatherValueSetting.ButtonDown.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        '
        '
        Me.ud_MaxWatherValueSetting.ButtonUp.BackGround = Nothing
        Me.ud_MaxWatherValueSetting.ButtonUp.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_MaxWatherValueSetting.ButtonUp.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_MaxWatherValueSetting.ButtonUp.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_MaxWatherValueSetting.ButtonUp.ButtonImageAutoSize = False
        Me.ud_MaxWatherValueSetting.ButtonUp.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_MaxWatherValueSetting.ButtonUp.ButtonText = ""
        Me.ud_MaxWatherValueSetting.ButtonUp.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_MaxWatherValueSetting.ButtonUp.GroupID = 0
        Me.ud_MaxWatherValueSetting.ButtonUp.ImageDisable = Nothing
        Me.ud_MaxWatherValueSetting.ButtonUp.ImageDown = CType(resources.GetObject("resource.ImageDown5"), System.Drawing.Image)
        Me.ud_MaxWatherValueSetting.ButtonUp.ImageUp = CType(resources.GetObject("resource.ImageUp5"), System.Drawing.Image)
        Me.ud_MaxWatherValueSetting.ButtonUp.Location = New System.Drawing.Point(78, 1)
        Me.ud_MaxWatherValueSetting.ButtonUp.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_MaxWatherValueSetting.ButtonUp.Name = "SmartUpDown_m_butUp"
        Me.ud_MaxWatherValueSetting.ButtonUp.NestedClickEventPrevent = False
        Me.ud_MaxWatherValueSetting.ButtonUp.OutlinePixel = 1
        Me.ud_MaxWatherValueSetting.ButtonUp.OverlapOptimize = True
        Me.ud_MaxWatherValueSetting.ButtonUp.RepeatInterval = 100
        Me.ud_MaxWatherValueSetting.ButtonUp.RepeatIntervalAccelerate = Nothing
        Me.ud_MaxWatherValueSetting.ButtonUp.RoundSize = 10
        Me.ud_MaxWatherValueSetting.ButtonUp.SafeInterval = 100
        Me.ud_MaxWatherValueSetting.ButtonUp.Size = New System.Drawing.Size(30, 27)
        Me.ud_MaxWatherValueSetting.ButtonUp.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_MaxWatherValueSetting.ButtonUp.TabIndex = 1
        Me.ud_MaxWatherValueSetting.ButtonUp.Text = Nothing
        Me.ud_MaxWatherValueSetting.ButtonUp.TextColor = System.Drawing.Color.White
        Me.ud_MaxWatherValueSetting.ButtonUp.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_MaxWatherValueSetting.ButtonUp.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_MaxWatherValueSetting.ButtonUp.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_MaxWatherValueSetting.ButtonUp.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        Me.ud_MaxWatherValueSetting.DataSource = Nothing
        Me.ud_MaxWatherValueSetting.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.ud_MaxWatherValueSetting.FormatString = "0"
        Me.ud_MaxWatherValueSetting.Increment = New Decimal(New Integer() {10, 0, 0, 0})
        Me.ud_MaxWatherValueSetting.LayoutStyle = SmartX.SmartUpDown.LAYOUTSTYPES.CUSTOM
        Me.ud_MaxWatherValueSetting.Location = New System.Drawing.Point(640, 285)
        Me.ud_MaxWatherValueSetting.Maximum = New Decimal(New Integer() {1000, 0, 0, 0})
        Me.ud_MaxWatherValueSetting.Minimum = New Decimal(New Integer() {0, 0, 0, 0})
        Me.ud_MaxWatherValueSetting.Name = "ud_MaxWatherValueSetting"
        Me.ud_MaxWatherValueSetting.OverlapOptimize = True
        Me.ud_MaxWatherValueSetting.RepeatInterval = 100
        Me.ud_MaxWatherValueSetting.RepeatIntervalAccelerate = Nothing
        Me.ud_MaxWatherValueSetting.SafeInterval = 100
        Me.ud_MaxWatherValueSetting.SelectItemIndex = 0
        Me.ud_MaxWatherValueSetting.Size = New System.Drawing.Size(140, 28)
        Me.ud_MaxWatherValueSetting.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_MaxWatherValueSetting.TabIndex = 153
        Me.ud_MaxWatherValueSetting.Text = "0"
        Me.ud_MaxWatherValueSetting.TextColor = System.Drawing.Color.Red
        Me.ud_MaxWatherValueSetting.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_MaxWatherValueSetting.TextHAlign = SmartX.SmartUpDown.TextHorAlign.Right
        Me.ud_MaxWatherValueSetting.TextHeight = 26
        Me.ud_MaxWatherValueSetting.TextLabelBoundaryLine = True
        Me.ud_MaxWatherValueSetting.TextLocation = New System.Drawing.Point(0, 0)
        Me.ud_MaxWatherValueSetting.TextVAlign = SmartX.SmartUpDown.TextVerAlign.Middle
        Me.ud_MaxWatherValueSetting.TextWidth = 62
        Me.ud_MaxWatherValueSetting.Units = ""
        Me.ud_MaxWatherValueSetting.UpDownButtonSize = 30
        Me.ud_MaxWatherValueSetting.Value = New Decimal(New Integer() {100, 0, 0, 0})
        Me.ud_MaxWatherValueSetting.ValueItems = Nothing
        '
        'label_NowSenSerValue
        '
        Me.label_NowSenSerValue.BackGround = Me.inner_SetSensorCorrection
        Me.label_NowSenSerValue.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_NowSenSerValue.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_NowSenSerValue.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_NowSenSerValue.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Bold)
        Me.label_NowSenSerValue.LineSpacing = 0.0!
        Me.label_NowSenSerValue.Location = New System.Drawing.Point(493, 367)
        Me.label_NowSenSerValue.Name = "label_NowSenSerValue"
        Me.label_NowSenSerValue.OverlapOptimize = True
        Me.label_NowSenSerValue.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_NowSenSerValue.Radius = 3
        Me.label_NowSenSerValue.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_NowSenSerValue.Size = New System.Drawing.Size(75, 22)
        Me.label_NowSenSerValue.TabIndex = 152
        Me.label_NowSenSerValue.Text = "100"
        Me.label_NowSenSerValue.TextColor = System.Drawing.Color.Black
        Me.label_NowSenSerValue.TextColorDisable = System.Drawing.Color.Gray
        Me.label_NowSenSerValue.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_NowSenSerValue.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_NowSenSerValue.Wordwrap = False
        '
        'label_NowMoistureConTent
        '
        Me.label_NowMoistureConTent.BackGround = Me.inner_SetSensorCorrection
        Me.label_NowMoistureConTent.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_NowMoistureConTent.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_NowMoistureConTent.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_NowMoistureConTent.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Bold)
        Me.label_NowMoistureConTent.LineSpacing = 0.0!
        Me.label_NowMoistureConTent.Location = New System.Drawing.Point(492, 294)
        Me.label_NowMoistureConTent.Name = "label_NowMoistureConTent"
        Me.label_NowMoistureConTent.OverlapOptimize = True
        Me.label_NowMoistureConTent.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_NowMoistureConTent.Radius = 3
        Me.label_NowMoistureConTent.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_NowMoistureConTent.Size = New System.Drawing.Size(76, 34)
        Me.label_NowMoistureConTent.TabIndex = 151
        Me.label_NowMoistureConTent.Text = "100"
        Me.label_NowMoistureConTent.TextColor = System.Drawing.Color.Red
        Me.label_NowMoistureConTent.TextColorDisable = System.Drawing.Color.Gray
        Me.label_NowMoistureConTent.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_NowMoistureConTent.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_NowMoistureConTent.Wordwrap = False
        '
        'ud_CO2_correctionV_A
        '
        Me.ud_CO2_correctionV_A.BackGround = Me.inner_SetSensorCorrection
        Me.ud_CO2_correctionV_A.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.ud_CO2_correctionV_A.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_CO2_correctionV_A.BorderStyle = SmartX.SmartUpDown.BORDERSTYLES.FixedSingle
        '
        '
        '
        Me.ud_CO2_correctionV_A.ButtonDown.BackGround = Nothing
        Me.ud_CO2_correctionV_A.ButtonDown.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_CO2_correctionV_A.ButtonDown.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_CO2_correctionV_A.ButtonDown.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_CO2_correctionV_A.ButtonDown.ButtonImageAutoSize = False
        Me.ud_CO2_correctionV_A.ButtonDown.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_CO2_correctionV_A.ButtonDown.ButtonText = ""
        Me.ud_CO2_correctionV_A.ButtonDown.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_CO2_correctionV_A.ButtonDown.GroupID = 0
        Me.ud_CO2_correctionV_A.ButtonDown.ImageDisable = Nothing
        Me.ud_CO2_correctionV_A.ButtonDown.ImageDown = CType(resources.GetObject("resource.ImageDown6"), System.Drawing.Image)
        Me.ud_CO2_correctionV_A.ButtonDown.ImageUp = CType(resources.GetObject("resource.ImageUp6"), System.Drawing.Image)
        Me.ud_CO2_correctionV_A.ButtonDown.Location = New System.Drawing.Point(99, 1)
        Me.ud_CO2_correctionV_A.ButtonDown.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_CO2_correctionV_A.ButtonDown.Name = "SmartUpDown_m_butDown"
        Me.ud_CO2_correctionV_A.ButtonDown.NestedClickEventPrevent = False
        Me.ud_CO2_correctionV_A.ButtonDown.OutlinePixel = 1
        Me.ud_CO2_correctionV_A.ButtonDown.OverlapOptimize = True
        Me.ud_CO2_correctionV_A.ButtonDown.RepeatInterval = 100
        Me.ud_CO2_correctionV_A.ButtonDown.RepeatIntervalAccelerate = Nothing
        Me.ud_CO2_correctionV_A.ButtonDown.RoundSize = 10
        Me.ud_CO2_correctionV_A.ButtonDown.SafeInterval = 100
        Me.ud_CO2_correctionV_A.ButtonDown.Size = New System.Drawing.Size(30, 27)
        Me.ud_CO2_correctionV_A.ButtonDown.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_CO2_correctionV_A.ButtonDown.TabIndex = 0
        Me.ud_CO2_correctionV_A.ButtonDown.Text = Nothing
        Me.ud_CO2_correctionV_A.ButtonDown.TextColor = System.Drawing.Color.White
        Me.ud_CO2_correctionV_A.ButtonDown.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_CO2_correctionV_A.ButtonDown.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_CO2_correctionV_A.ButtonDown.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_CO2_correctionV_A.ButtonDown.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        '
        '
        Me.ud_CO2_correctionV_A.ButtonUp.BackGround = Nothing
        Me.ud_CO2_correctionV_A.ButtonUp.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_CO2_correctionV_A.ButtonUp.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_CO2_correctionV_A.ButtonUp.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_CO2_correctionV_A.ButtonUp.ButtonImageAutoSize = False
        Me.ud_CO2_correctionV_A.ButtonUp.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_CO2_correctionV_A.ButtonUp.ButtonText = ""
        Me.ud_CO2_correctionV_A.ButtonUp.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_CO2_correctionV_A.ButtonUp.GroupID = 0
        Me.ud_CO2_correctionV_A.ButtonUp.ImageDisable = Nothing
        Me.ud_CO2_correctionV_A.ButtonUp.ImageDown = CType(resources.GetObject("resource.ImageDown7"), System.Drawing.Image)
        Me.ud_CO2_correctionV_A.ButtonUp.ImageUp = CType(resources.GetObject("resource.ImageUp7"), System.Drawing.Image)
        Me.ud_CO2_correctionV_A.ButtonUp.Location = New System.Drawing.Point(67, 1)
        Me.ud_CO2_correctionV_A.ButtonUp.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_CO2_correctionV_A.ButtonUp.Name = "SmartUpDown_m_butUp"
        Me.ud_CO2_correctionV_A.ButtonUp.NestedClickEventPrevent = False
        Me.ud_CO2_correctionV_A.ButtonUp.OutlinePixel = 1
        Me.ud_CO2_correctionV_A.ButtonUp.OverlapOptimize = True
        Me.ud_CO2_correctionV_A.ButtonUp.RepeatInterval = 100
        Me.ud_CO2_correctionV_A.ButtonUp.RepeatIntervalAccelerate = Nothing
        Me.ud_CO2_correctionV_A.ButtonUp.RoundSize = 10
        Me.ud_CO2_correctionV_A.ButtonUp.SafeInterval = 100
        Me.ud_CO2_correctionV_A.ButtonUp.Size = New System.Drawing.Size(30, 27)
        Me.ud_CO2_correctionV_A.ButtonUp.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_CO2_correctionV_A.ButtonUp.TabIndex = 1
        Me.ud_CO2_correctionV_A.ButtonUp.Text = Nothing
        Me.ud_CO2_correctionV_A.ButtonUp.TextColor = System.Drawing.Color.White
        Me.ud_CO2_correctionV_A.ButtonUp.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_CO2_correctionV_A.ButtonUp.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_CO2_correctionV_A.ButtonUp.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_CO2_correctionV_A.ButtonUp.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        Me.ud_CO2_correctionV_A.DataSource = Nothing
        Me.ud_CO2_correctionV_A.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.ud_CO2_correctionV_A.FormatString = "0"
        Me.ud_CO2_correctionV_A.Increment = New Decimal(New Integer() {1, 0, 0, 0})
        Me.ud_CO2_correctionV_A.LayoutStyle = SmartX.SmartUpDown.LAYOUTSTYPES.CUSTOM
        Me.ud_CO2_correctionV_A.Location = New System.Drawing.Point(337, 362)
        Me.ud_CO2_correctionV_A.Maximum = New Decimal(New Integer() {30, 0, 0, 0})
        Me.ud_CO2_correctionV_A.Minimum = New Decimal(New Integer() {30, 0, 0, -2147483648})
        Me.ud_CO2_correctionV_A.Name = "ud_CO2_correctionV_A"
        Me.ud_CO2_correctionV_A.OverlapOptimize = True
        Me.ud_CO2_correctionV_A.RepeatInterval = 100
        Me.ud_CO2_correctionV_A.RepeatIntervalAccelerate = Nothing
        Me.ud_CO2_correctionV_A.SafeInterval = 100
        Me.ud_CO2_correctionV_A.SelectItemIndex = 0
        Me.ud_CO2_correctionV_A.Size = New System.Drawing.Size(131, 29)
        Me.ud_CO2_correctionV_A.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_CO2_correctionV_A.TabIndex = 141
        Me.ud_CO2_correctionV_A.Text = "0"
        Me.ud_CO2_correctionV_A.TextColor = System.Drawing.Color.Gold
        Me.ud_CO2_correctionV_A.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_CO2_correctionV_A.TextHAlign = SmartX.SmartUpDown.TextHorAlign.Right
        Me.ud_CO2_correctionV_A.TextHeight = 27
        Me.ud_CO2_correctionV_A.TextLabelBoundaryLine = True
        Me.ud_CO2_correctionV_A.TextLocation = New System.Drawing.Point(0, 0)
        Me.ud_CO2_correctionV_A.TextVAlign = SmartX.SmartUpDown.TextVerAlign.Middle
        Me.ud_CO2_correctionV_A.TextWidth = 47
        Me.ud_CO2_correctionV_A.Units = ""
        Me.ud_CO2_correctionV_A.UpDownButtonSize = 30
        Me.ud_CO2_correctionV_A.Value = New Decimal(New Integer() {0, 0, 0, 0})
        Me.ud_CO2_correctionV_A.ValueItems = Nothing
        '
        'label_CO2_correction_A
        '
        Me.label_CO2_correction_A.BackGround = Me.inner_SetSensorCorrection
        Me.label_CO2_correction_A.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_CO2_correction_A.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_CO2_correction_A.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_CO2_correction_A.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Bold)
        Me.label_CO2_correction_A.LineSpacing = 0.0!
        Me.label_CO2_correction_A.Location = New System.Drawing.Point(380, 318)
        Me.label_CO2_correction_A.Name = "label_CO2_correction_A"
        Me.label_CO2_correction_A.OverlapOptimize = True
        Me.label_CO2_correction_A.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_CO2_correction_A.Radius = 3
        Me.label_CO2_correction_A.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_CO2_correction_A.Size = New System.Drawing.Size(60, 28)
        Me.label_CO2_correction_A.TabIndex = 140
        Me.label_CO2_correction_A.Text = "1500"
        Me.label_CO2_correction_A.TextColor = System.Drawing.Color.Red
        Me.label_CO2_correction_A.TextColorDisable = System.Drawing.Color.Gray
        Me.label_CO2_correction_A.TextHAlign = SmartX.SmartLabel.TextHorAlign.Right
        Me.label_CO2_correction_A.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_CO2_correction_A.Wordwrap = False
        '
        'label_CO2_A
        '
        Me.label_CO2_A.BackGround = Me.inner_SetSensorCorrection
        Me.label_CO2_A.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_CO2_A.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_CO2_A.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_CO2_A.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Bold)
        Me.label_CO2_A.LineSpacing = 0.0!
        Me.label_CO2_A.Location = New System.Drawing.Point(380, 282)
        Me.label_CO2_A.Name = "label_CO2_A"
        Me.label_CO2_A.OverlapOptimize = True
        Me.label_CO2_A.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_CO2_A.Radius = 3
        Me.label_CO2_A.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_CO2_A.Size = New System.Drawing.Size(60, 28)
        Me.label_CO2_A.TabIndex = 139
        Me.label_CO2_A.Text = "1500"
        Me.label_CO2_A.TextColor = System.Drawing.Color.Red
        Me.label_CO2_A.TextColorDisable = System.Drawing.Color.Gray
        Me.label_CO2_A.TextHAlign = SmartX.SmartLabel.TextHorAlign.Right
        Me.label_CO2_A.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_CO2_A.Wordwrap = False
        '
        'ud_rHumidity_correctionV_A
        '
        Me.ud_rHumidity_correctionV_A.BackGround = Me.inner_SetSensorCorrection
        Me.ud_rHumidity_correctionV_A.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.ud_rHumidity_correctionV_A.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_rHumidity_correctionV_A.BorderStyle = SmartX.SmartUpDown.BORDERSTYLES.FixedSingle
        '
        '
        '
        Me.ud_rHumidity_correctionV_A.ButtonDown.BackGround = Nothing
        Me.ud_rHumidity_correctionV_A.ButtonDown.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_rHumidity_correctionV_A.ButtonDown.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_rHumidity_correctionV_A.ButtonDown.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_rHumidity_correctionV_A.ButtonDown.ButtonImageAutoSize = False
        Me.ud_rHumidity_correctionV_A.ButtonDown.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_rHumidity_correctionV_A.ButtonDown.ButtonText = ""
        Me.ud_rHumidity_correctionV_A.ButtonDown.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_rHumidity_correctionV_A.ButtonDown.GroupID = 0
        Me.ud_rHumidity_correctionV_A.ButtonDown.ImageDisable = Nothing
        Me.ud_rHumidity_correctionV_A.ButtonDown.ImageDown = CType(resources.GetObject("resource.ImageDown8"), System.Drawing.Image)
        Me.ud_rHumidity_correctionV_A.ButtonDown.ImageUp = CType(resources.GetObject("resource.ImageUp8"), System.Drawing.Image)
        Me.ud_rHumidity_correctionV_A.ButtonDown.Location = New System.Drawing.Point(99, 1)
        Me.ud_rHumidity_correctionV_A.ButtonDown.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_rHumidity_correctionV_A.ButtonDown.Name = "SmartUpDown_m_butDown"
        Me.ud_rHumidity_correctionV_A.ButtonDown.NestedClickEventPrevent = False
        Me.ud_rHumidity_correctionV_A.ButtonDown.OutlinePixel = 1
        Me.ud_rHumidity_correctionV_A.ButtonDown.OverlapOptimize = True
        Me.ud_rHumidity_correctionV_A.ButtonDown.RepeatInterval = 100
        Me.ud_rHumidity_correctionV_A.ButtonDown.RepeatIntervalAccelerate = Nothing
        Me.ud_rHumidity_correctionV_A.ButtonDown.RoundSize = 10
        Me.ud_rHumidity_correctionV_A.ButtonDown.SafeInterval = 100
        Me.ud_rHumidity_correctionV_A.ButtonDown.Size = New System.Drawing.Size(30, 27)
        Me.ud_rHumidity_correctionV_A.ButtonDown.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_rHumidity_correctionV_A.ButtonDown.TabIndex = 0
        Me.ud_rHumidity_correctionV_A.ButtonDown.Text = Nothing
        Me.ud_rHumidity_correctionV_A.ButtonDown.TextColor = System.Drawing.Color.White
        Me.ud_rHumidity_correctionV_A.ButtonDown.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_rHumidity_correctionV_A.ButtonDown.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_rHumidity_correctionV_A.ButtonDown.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_rHumidity_correctionV_A.ButtonDown.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        '
        '
        Me.ud_rHumidity_correctionV_A.ButtonUp.BackGround = Nothing
        Me.ud_rHumidity_correctionV_A.ButtonUp.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_rHumidity_correctionV_A.ButtonUp.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_rHumidity_correctionV_A.ButtonUp.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_rHumidity_correctionV_A.ButtonUp.ButtonImageAutoSize = False
        Me.ud_rHumidity_correctionV_A.ButtonUp.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_rHumidity_correctionV_A.ButtonUp.ButtonText = ""
        Me.ud_rHumidity_correctionV_A.ButtonUp.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_rHumidity_correctionV_A.ButtonUp.GroupID = 0
        Me.ud_rHumidity_correctionV_A.ButtonUp.ImageDisable = Nothing
        Me.ud_rHumidity_correctionV_A.ButtonUp.ImageDown = CType(resources.GetObject("resource.ImageDown9"), System.Drawing.Image)
        Me.ud_rHumidity_correctionV_A.ButtonUp.ImageUp = CType(resources.GetObject("resource.ImageUp9"), System.Drawing.Image)
        Me.ud_rHumidity_correctionV_A.ButtonUp.Location = New System.Drawing.Point(67, 1)
        Me.ud_rHumidity_correctionV_A.ButtonUp.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_rHumidity_correctionV_A.ButtonUp.Name = "SmartUpDown_m_butUp"
        Me.ud_rHumidity_correctionV_A.ButtonUp.NestedClickEventPrevent = False
        Me.ud_rHumidity_correctionV_A.ButtonUp.OutlinePixel = 1
        Me.ud_rHumidity_correctionV_A.ButtonUp.OverlapOptimize = True
        Me.ud_rHumidity_correctionV_A.ButtonUp.RepeatInterval = 100
        Me.ud_rHumidity_correctionV_A.ButtonUp.RepeatIntervalAccelerate = Nothing
        Me.ud_rHumidity_correctionV_A.ButtonUp.RoundSize = 10
        Me.ud_rHumidity_correctionV_A.ButtonUp.SafeInterval = 100
        Me.ud_rHumidity_correctionV_A.ButtonUp.Size = New System.Drawing.Size(30, 27)
        Me.ud_rHumidity_correctionV_A.ButtonUp.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_rHumidity_correctionV_A.ButtonUp.TabIndex = 1
        Me.ud_rHumidity_correctionV_A.ButtonUp.Text = Nothing
        Me.ud_rHumidity_correctionV_A.ButtonUp.TextColor = System.Drawing.Color.White
        Me.ud_rHumidity_correctionV_A.ButtonUp.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_rHumidity_correctionV_A.ButtonUp.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_rHumidity_correctionV_A.ButtonUp.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_rHumidity_correctionV_A.ButtonUp.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        Me.ud_rHumidity_correctionV_A.DataSource = Nothing
        Me.ud_rHumidity_correctionV_A.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.ud_rHumidity_correctionV_A.FormatString = "0"
        Me.ud_rHumidity_correctionV_A.Increment = New Decimal(New Integer() {1, 0, 0, 0})
        Me.ud_rHumidity_correctionV_A.LayoutStyle = SmartX.SmartUpDown.LAYOUTSTYPES.CUSTOM
        Me.ud_rHumidity_correctionV_A.Location = New System.Drawing.Point(179, 362)
        Me.ud_rHumidity_correctionV_A.Maximum = New Decimal(New Integer() {10, 0, 0, 0})
        Me.ud_rHumidity_correctionV_A.Minimum = New Decimal(New Integer() {10, 0, 0, -2147483648})
        Me.ud_rHumidity_correctionV_A.Name = "ud_rHumidity_correctionV_A"
        Me.ud_rHumidity_correctionV_A.OverlapOptimize = True
        Me.ud_rHumidity_correctionV_A.RepeatInterval = 100
        Me.ud_rHumidity_correctionV_A.RepeatIntervalAccelerate = Nothing
        Me.ud_rHumidity_correctionV_A.SafeInterval = 100
        Me.ud_rHumidity_correctionV_A.SelectItemIndex = 0
        Me.ud_rHumidity_correctionV_A.Size = New System.Drawing.Size(131, 29)
        Me.ud_rHumidity_correctionV_A.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_rHumidity_correctionV_A.TabIndex = 138
        Me.ud_rHumidity_correctionV_A.Text = "0"
        Me.ud_rHumidity_correctionV_A.TextColor = System.Drawing.Color.Gold
        Me.ud_rHumidity_correctionV_A.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_rHumidity_correctionV_A.TextHAlign = SmartX.SmartUpDown.TextHorAlign.Right
        Me.ud_rHumidity_correctionV_A.TextHeight = 27
        Me.ud_rHumidity_correctionV_A.TextLabelBoundaryLine = True
        Me.ud_rHumidity_correctionV_A.TextLocation = New System.Drawing.Point(0, 0)
        Me.ud_rHumidity_correctionV_A.TextVAlign = SmartX.SmartUpDown.TextVerAlign.Middle
        Me.ud_rHumidity_correctionV_A.TextWidth = 64
        Me.ud_rHumidity_correctionV_A.Units = ""
        Me.ud_rHumidity_correctionV_A.UpDownButtonSize = 30
        Me.ud_rHumidity_correctionV_A.Value = New Decimal(New Integer() {0, 0, 0, 0})
        Me.ud_rHumidity_correctionV_A.ValueItems = Nothing
        '
        'label_rHumidity_correction_A
        '
        Me.label_rHumidity_correction_A.BackGround = Me.inner_SetSensorCorrection
        Me.label_rHumidity_correction_A.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_rHumidity_correction_A.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_rHumidity_correction_A.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_rHumidity_correction_A.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Bold)
        Me.label_rHumidity_correction_A.LineSpacing = 0.0!
        Me.label_rHumidity_correction_A.Location = New System.Drawing.Point(222, 318)
        Me.label_rHumidity_correction_A.Name = "label_rHumidity_correction_A"
        Me.label_rHumidity_correction_A.OverlapOptimize = True
        Me.label_rHumidity_correction_A.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_rHumidity_correction_A.Radius = 3
        Me.label_rHumidity_correction_A.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_rHumidity_correction_A.Size = New System.Drawing.Size(65, 28)
        Me.label_rHumidity_correction_A.TabIndex = 137
        Me.label_rHumidity_correction_A.Text = "10"
        Me.label_rHumidity_correction_A.TextColor = System.Drawing.Color.Red
        Me.label_rHumidity_correction_A.TextColorDisable = System.Drawing.Color.Gray
        Me.label_rHumidity_correction_A.TextHAlign = SmartX.SmartLabel.TextHorAlign.Right
        Me.label_rHumidity_correction_A.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_rHumidity_correction_A.Wordwrap = False
        '
        'label_rHumidity_A
        '
        Me.label_rHumidity_A.BackGround = Me.inner_SetSensorCorrection
        Me.label_rHumidity_A.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_rHumidity_A.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_rHumidity_A.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_rHumidity_A.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Bold)
        Me.label_rHumidity_A.LineSpacing = 0.0!
        Me.label_rHumidity_A.Location = New System.Drawing.Point(222, 282)
        Me.label_rHumidity_A.Name = "label_rHumidity_A"
        Me.label_rHumidity_A.OverlapOptimize = True
        Me.label_rHumidity_A.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_rHumidity_A.Radius = 3
        Me.label_rHumidity_A.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_rHumidity_A.Size = New System.Drawing.Size(65, 28)
        Me.label_rHumidity_A.TabIndex = 136
        Me.label_rHumidity_A.Text = "10"
        Me.label_rHumidity_A.TextColor = System.Drawing.Color.Red
        Me.label_rHumidity_A.TextColorDisable = System.Drawing.Color.Gray
        Me.label_rHumidity_A.TextHAlign = SmartX.SmartLabel.TextHorAlign.Right
        Me.label_rHumidity_A.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_rHumidity_A.Wordwrap = False
        '
        'ud_rTemp_correctionV_A
        '
        Me.ud_rTemp_correctionV_A.BackGround = Me.inner_SetSensorCorrection
        Me.ud_rTemp_correctionV_A.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.ud_rTemp_correctionV_A.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_rTemp_correctionV_A.BorderStyle = SmartX.SmartUpDown.BORDERSTYLES.FixedSingle
        '
        '
        '
        Me.ud_rTemp_correctionV_A.ButtonDown.BackGround = Nothing
        Me.ud_rTemp_correctionV_A.ButtonDown.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_rTemp_correctionV_A.ButtonDown.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_rTemp_correctionV_A.ButtonDown.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_rTemp_correctionV_A.ButtonDown.ButtonImageAutoSize = False
        Me.ud_rTemp_correctionV_A.ButtonDown.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_rTemp_correctionV_A.ButtonDown.ButtonText = ""
        Me.ud_rTemp_correctionV_A.ButtonDown.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_rTemp_correctionV_A.ButtonDown.GroupID = 0
        Me.ud_rTemp_correctionV_A.ButtonDown.ImageDisable = Nothing
        Me.ud_rTemp_correctionV_A.ButtonDown.ImageDown = CType(resources.GetObject("resource.ImageDown10"), System.Drawing.Image)
        Me.ud_rTemp_correctionV_A.ButtonDown.ImageUp = CType(resources.GetObject("resource.ImageUp10"), System.Drawing.Image)
        Me.ud_rTemp_correctionV_A.ButtonDown.Location = New System.Drawing.Point(99, 1)
        Me.ud_rTemp_correctionV_A.ButtonDown.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_rTemp_correctionV_A.ButtonDown.Name = "SmartUpDown_m_butDown"
        Me.ud_rTemp_correctionV_A.ButtonDown.NestedClickEventPrevent = False
        Me.ud_rTemp_correctionV_A.ButtonDown.OutlinePixel = 1
        Me.ud_rTemp_correctionV_A.ButtonDown.OverlapOptimize = True
        Me.ud_rTemp_correctionV_A.ButtonDown.RepeatInterval = 100
        Me.ud_rTemp_correctionV_A.ButtonDown.RepeatIntervalAccelerate = Nothing
        Me.ud_rTemp_correctionV_A.ButtonDown.RoundSize = 10
        Me.ud_rTemp_correctionV_A.ButtonDown.SafeInterval = 100
        Me.ud_rTemp_correctionV_A.ButtonDown.Size = New System.Drawing.Size(30, 27)
        Me.ud_rTemp_correctionV_A.ButtonDown.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_rTemp_correctionV_A.ButtonDown.TabIndex = 0
        Me.ud_rTemp_correctionV_A.ButtonDown.Text = Nothing
        Me.ud_rTemp_correctionV_A.ButtonDown.TextColor = System.Drawing.Color.White
        Me.ud_rTemp_correctionV_A.ButtonDown.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_rTemp_correctionV_A.ButtonDown.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_rTemp_correctionV_A.ButtonDown.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_rTemp_correctionV_A.ButtonDown.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        '
        '
        Me.ud_rTemp_correctionV_A.ButtonUp.BackGround = Nothing
        Me.ud_rTemp_correctionV_A.ButtonUp.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_rTemp_correctionV_A.ButtonUp.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_rTemp_correctionV_A.ButtonUp.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_rTemp_correctionV_A.ButtonUp.ButtonImageAutoSize = False
        Me.ud_rTemp_correctionV_A.ButtonUp.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_rTemp_correctionV_A.ButtonUp.ButtonText = ""
        Me.ud_rTemp_correctionV_A.ButtonUp.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_rTemp_correctionV_A.ButtonUp.GroupID = 0
        Me.ud_rTemp_correctionV_A.ButtonUp.ImageDisable = Nothing
        Me.ud_rTemp_correctionV_A.ButtonUp.ImageDown = CType(resources.GetObject("resource.ImageDown11"), System.Drawing.Image)
        Me.ud_rTemp_correctionV_A.ButtonUp.ImageUp = CType(resources.GetObject("resource.ImageUp11"), System.Drawing.Image)
        Me.ud_rTemp_correctionV_A.ButtonUp.Location = New System.Drawing.Point(67, 1)
        Me.ud_rTemp_correctionV_A.ButtonUp.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_rTemp_correctionV_A.ButtonUp.Name = "SmartUpDown_m_butUp"
        Me.ud_rTemp_correctionV_A.ButtonUp.NestedClickEventPrevent = False
        Me.ud_rTemp_correctionV_A.ButtonUp.OutlinePixel = 1
        Me.ud_rTemp_correctionV_A.ButtonUp.OverlapOptimize = True
        Me.ud_rTemp_correctionV_A.ButtonUp.RepeatInterval = 100
        Me.ud_rTemp_correctionV_A.ButtonUp.RepeatIntervalAccelerate = Nothing
        Me.ud_rTemp_correctionV_A.ButtonUp.RoundSize = 10
        Me.ud_rTemp_correctionV_A.ButtonUp.SafeInterval = 100
        Me.ud_rTemp_correctionV_A.ButtonUp.Size = New System.Drawing.Size(30, 27)
        Me.ud_rTemp_correctionV_A.ButtonUp.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_rTemp_correctionV_A.ButtonUp.TabIndex = 1
        Me.ud_rTemp_correctionV_A.ButtonUp.Text = Nothing
        Me.ud_rTemp_correctionV_A.ButtonUp.TextColor = System.Drawing.Color.White
        Me.ud_rTemp_correctionV_A.ButtonUp.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_rTemp_correctionV_A.ButtonUp.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_rTemp_correctionV_A.ButtonUp.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_rTemp_correctionV_A.ButtonUp.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        Me.ud_rTemp_correctionV_A.DataSource = Nothing
        Me.ud_rTemp_correctionV_A.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.ud_rTemp_correctionV_A.FormatString = "0.0"
        Me.ud_rTemp_correctionV_A.Increment = New Decimal(New Integer() {1, 0, 0, 65536})
        Me.ud_rTemp_correctionV_A.LayoutStyle = SmartX.SmartUpDown.LAYOUTSTYPES.CUSTOM
        Me.ud_rTemp_correctionV_A.Location = New System.Drawing.Point(21, 362)
        Me.ud_rTemp_correctionV_A.Maximum = New Decimal(New Integer() {5, 0, 0, 0})
        Me.ud_rTemp_correctionV_A.Minimum = New Decimal(New Integer() {5, 0, 0, -2147483648})
        Me.ud_rTemp_correctionV_A.Name = "ud_rTemp_correctionV_A"
        Me.ud_rTemp_correctionV_A.OverlapOptimize = True
        Me.ud_rTemp_correctionV_A.RepeatInterval = 100
        Me.ud_rTemp_correctionV_A.RepeatIntervalAccelerate = Nothing
        Me.ud_rTemp_correctionV_A.SafeInterval = 100
        Me.ud_rTemp_correctionV_A.SelectItemIndex = 0
        Me.ud_rTemp_correctionV_A.Size = New System.Drawing.Size(131, 29)
        Me.ud_rTemp_correctionV_A.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_rTemp_correctionV_A.TabIndex = 135
        Me.ud_rTemp_correctionV_A.Text = "0"
        Me.ud_rTemp_correctionV_A.TextColor = System.Drawing.Color.Gold
        Me.ud_rTemp_correctionV_A.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_rTemp_correctionV_A.TextHAlign = SmartX.SmartUpDown.TextHorAlign.Right
        Me.ud_rTemp_correctionV_A.TextHeight = 27
        Me.ud_rTemp_correctionV_A.TextLabelBoundaryLine = True
        Me.ud_rTemp_correctionV_A.TextLocation = New System.Drawing.Point(0, 0)
        Me.ud_rTemp_correctionV_A.TextVAlign = SmartX.SmartUpDown.TextVerAlign.Middle
        Me.ud_rTemp_correctionV_A.TextWidth = 64
        Me.ud_rTemp_correctionV_A.Units = ""
        Me.ud_rTemp_correctionV_A.UpDownButtonSize = 30
        Me.ud_rTemp_correctionV_A.Value = New Decimal(New Integer() {0, 0, 0, 0})
        Me.ud_rTemp_correctionV_A.ValueItems = Nothing
        '
        'label_rTemp_correction_A
        '
        Me.label_rTemp_correction_A.BackGround = Me.inner_SetSensorCorrection
        Me.label_rTemp_correction_A.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_rTemp_correction_A.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_rTemp_correction_A.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_rTemp_correction_A.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Bold)
        Me.label_rTemp_correction_A.LineSpacing = 0.0!
        Me.label_rTemp_correction_A.Location = New System.Drawing.Point(63, 318)
        Me.label_rTemp_correction_A.Name = "label_rTemp_correction_A"
        Me.label_rTemp_correction_A.OverlapOptimize = True
        Me.label_rTemp_correction_A.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_rTemp_correction_A.Radius = 3
        Me.label_rTemp_correction_A.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_rTemp_correction_A.Size = New System.Drawing.Size(65, 28)
        Me.label_rTemp_correction_A.TabIndex = 134
        Me.label_rTemp_correction_A.Text = "2.7"
        Me.label_rTemp_correction_A.TextColor = System.Drawing.Color.Red
        Me.label_rTemp_correction_A.TextColorDisable = System.Drawing.Color.Gray
        Me.label_rTemp_correction_A.TextHAlign = SmartX.SmartLabel.TextHorAlign.Right
        Me.label_rTemp_correction_A.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_rTemp_correction_A.Wordwrap = False
        '
        'label_rTemp_A
        '
        Me.label_rTemp_A.BackGround = Me.inner_SetSensorCorrection
        Me.label_rTemp_A.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_rTemp_A.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_rTemp_A.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_rTemp_A.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Bold)
        Me.label_rTemp_A.LineSpacing = 0.0!
        Me.label_rTemp_A.Location = New System.Drawing.Point(63, 282)
        Me.label_rTemp_A.Name = "label_rTemp_A"
        Me.label_rTemp_A.OverlapOptimize = True
        Me.label_rTemp_A.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_rTemp_A.Radius = 3
        Me.label_rTemp_A.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_rTemp_A.Size = New System.Drawing.Size(65, 28)
        Me.label_rTemp_A.TabIndex = 133
        Me.label_rTemp_A.Text = "2.7"
        Me.label_rTemp_A.TextColor = System.Drawing.Color.Red
        Me.label_rTemp_A.TextColorDisable = System.Drawing.Color.Gray
        Me.label_rTemp_A.TextHAlign = SmartX.SmartLabel.TextHorAlign.Right
        Me.label_rTemp_A.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_rTemp_A.Wordwrap = False
        '
        'ud_mTemp_correctionV
        '
        Me.ud_mTemp_correctionV.BackGround = Me.inner_SetSensorCorrection
        Me.ud_mTemp_correctionV.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.ud_mTemp_correctionV.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_mTemp_correctionV.BorderStyle = SmartX.SmartUpDown.BORDERSTYLES.FixedSingle
        '
        '
        '
        Me.ud_mTemp_correctionV.ButtonDown.BackGround = Nothing
        Me.ud_mTemp_correctionV.ButtonDown.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_mTemp_correctionV.ButtonDown.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_mTemp_correctionV.ButtonDown.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_mTemp_correctionV.ButtonDown.ButtonImageAutoSize = False
        Me.ud_mTemp_correctionV.ButtonDown.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_mTemp_correctionV.ButtonDown.ButtonText = ""
        Me.ud_mTemp_correctionV.ButtonDown.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_mTemp_correctionV.ButtonDown.GroupID = 0
        Me.ud_mTemp_correctionV.ButtonDown.ImageDisable = Nothing
        Me.ud_mTemp_correctionV.ButtonDown.ImageDown = CType(resources.GetObject("resource.ImageDown12"), System.Drawing.Image)
        Me.ud_mTemp_correctionV.ButtonDown.ImageUp = CType(resources.GetObject("resource.ImageUp12"), System.Drawing.Image)
        Me.ud_mTemp_correctionV.ButtonDown.Location = New System.Drawing.Point(99, 1)
        Me.ud_mTemp_correctionV.ButtonDown.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_mTemp_correctionV.ButtonDown.Name = "SmartUpDown_m_butDown"
        Me.ud_mTemp_correctionV.ButtonDown.NestedClickEventPrevent = False
        Me.ud_mTemp_correctionV.ButtonDown.OutlinePixel = 1
        Me.ud_mTemp_correctionV.ButtonDown.OverlapOptimize = True
        Me.ud_mTemp_correctionV.ButtonDown.RepeatInterval = 100
        Me.ud_mTemp_correctionV.ButtonDown.RepeatIntervalAccelerate = Nothing
        Me.ud_mTemp_correctionV.ButtonDown.RoundSize = 10
        Me.ud_mTemp_correctionV.ButtonDown.SafeInterval = 100
        Me.ud_mTemp_correctionV.ButtonDown.Size = New System.Drawing.Size(30, 27)
        Me.ud_mTemp_correctionV.ButtonDown.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_mTemp_correctionV.ButtonDown.TabIndex = 0
        Me.ud_mTemp_correctionV.ButtonDown.Text = Nothing
        Me.ud_mTemp_correctionV.ButtonDown.TextColor = System.Drawing.Color.White
        Me.ud_mTemp_correctionV.ButtonDown.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_mTemp_correctionV.ButtonDown.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_mTemp_correctionV.ButtonDown.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_mTemp_correctionV.ButtonDown.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        '
        '
        Me.ud_mTemp_correctionV.ButtonUp.BackGround = Nothing
        Me.ud_mTemp_correctionV.ButtonUp.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_mTemp_correctionV.ButtonUp.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_mTemp_correctionV.ButtonUp.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_mTemp_correctionV.ButtonUp.ButtonImageAutoSize = False
        Me.ud_mTemp_correctionV.ButtonUp.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_mTemp_correctionV.ButtonUp.ButtonText = ""
        Me.ud_mTemp_correctionV.ButtonUp.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_mTemp_correctionV.ButtonUp.GroupID = 0
        Me.ud_mTemp_correctionV.ButtonUp.ImageDisable = Nothing
        Me.ud_mTemp_correctionV.ButtonUp.ImageDown = CType(resources.GetObject("resource.ImageDown13"), System.Drawing.Image)
        Me.ud_mTemp_correctionV.ButtonUp.ImageUp = CType(resources.GetObject("resource.ImageUp13"), System.Drawing.Image)
        Me.ud_mTemp_correctionV.ButtonUp.Location = New System.Drawing.Point(67, 1)
        Me.ud_mTemp_correctionV.ButtonUp.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_mTemp_correctionV.ButtonUp.Name = "SmartUpDown_m_butUp"
        Me.ud_mTemp_correctionV.ButtonUp.NestedClickEventPrevent = False
        Me.ud_mTemp_correctionV.ButtonUp.OutlinePixel = 1
        Me.ud_mTemp_correctionV.ButtonUp.OverlapOptimize = True
        Me.ud_mTemp_correctionV.ButtonUp.RepeatInterval = 100
        Me.ud_mTemp_correctionV.ButtonUp.RepeatIntervalAccelerate = Nothing
        Me.ud_mTemp_correctionV.ButtonUp.RoundSize = 10
        Me.ud_mTemp_correctionV.ButtonUp.SafeInterval = 100
        Me.ud_mTemp_correctionV.ButtonUp.Size = New System.Drawing.Size(30, 27)
        Me.ud_mTemp_correctionV.ButtonUp.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_mTemp_correctionV.ButtonUp.TabIndex = 1
        Me.ud_mTemp_correctionV.ButtonUp.Text = Nothing
        Me.ud_mTemp_correctionV.ButtonUp.TextColor = System.Drawing.Color.White
        Me.ud_mTemp_correctionV.ButtonUp.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_mTemp_correctionV.ButtonUp.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_mTemp_correctionV.ButtonUp.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_mTemp_correctionV.ButtonUp.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        Me.ud_mTemp_correctionV.DataSource = Nothing
        Me.ud_mTemp_correctionV.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.ud_mTemp_correctionV.FormatString = "0.0"
        Me.ud_mTemp_correctionV.Increment = New Decimal(New Integer() {1, 0, 0, 65536})
        Me.ud_mTemp_correctionV.LayoutStyle = SmartX.SmartUpDown.LAYOUTSTYPES.CUSTOM
        Me.ud_mTemp_correctionV.Location = New System.Drawing.Point(653, 179)
        Me.ud_mTemp_correctionV.Maximum = New Decimal(New Integer() {5, 0, 0, 0})
        Me.ud_mTemp_correctionV.Minimum = New Decimal(New Integer() {5, 0, 0, -2147483648})
        Me.ud_mTemp_correctionV.Name = "ud_mTemp_correctionV"
        Me.ud_mTemp_correctionV.OverlapOptimize = True
        Me.ud_mTemp_correctionV.RepeatInterval = 100
        Me.ud_mTemp_correctionV.RepeatIntervalAccelerate = Nothing
        Me.ud_mTemp_correctionV.SafeInterval = 100
        Me.ud_mTemp_correctionV.SelectItemIndex = 0
        Me.ud_mTemp_correctionV.Size = New System.Drawing.Size(131, 29)
        Me.ud_mTemp_correctionV.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_mTemp_correctionV.TabIndex = 132
        Me.ud_mTemp_correctionV.Text = "0"
        Me.ud_mTemp_correctionV.TextColor = System.Drawing.Color.Gold
        Me.ud_mTemp_correctionV.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_mTemp_correctionV.TextHAlign = SmartX.SmartUpDown.TextHorAlign.Right
        Me.ud_mTemp_correctionV.TextHeight = 27
        Me.ud_mTemp_correctionV.TextLabelBoundaryLine = True
        Me.ud_mTemp_correctionV.TextLocation = New System.Drawing.Point(0, 0)
        Me.ud_mTemp_correctionV.TextVAlign = SmartX.SmartUpDown.TextVerAlign.Middle
        Me.ud_mTemp_correctionV.TextWidth = 64
        Me.ud_mTemp_correctionV.Units = ""
        Me.ud_mTemp_correctionV.UpDownButtonSize = 30
        Me.ud_mTemp_correctionV.Value = New Decimal(New Integer() {0, 0, 0, 0})
        Me.ud_mTemp_correctionV.ValueItems = Nothing
        '
        'label_mTemp_correction
        '
        Me.label_mTemp_correction.BackGround = Me.inner_SetSensorCorrection
        Me.label_mTemp_correction.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_mTemp_correction.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_mTemp_correction.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_mTemp_correction.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Bold)
        Me.label_mTemp_correction.LineSpacing = 0.0!
        Me.label_mTemp_correction.Location = New System.Drawing.Point(696, 135)
        Me.label_mTemp_correction.Name = "label_mTemp_correction"
        Me.label_mTemp_correction.OverlapOptimize = True
        Me.label_mTemp_correction.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_mTemp_correction.Radius = 3
        Me.label_mTemp_correction.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_mTemp_correction.Size = New System.Drawing.Size(65, 29)
        Me.label_mTemp_correction.TabIndex = 131
        Me.label_mTemp_correction.Text = "2.7"
        Me.label_mTemp_correction.TextColor = System.Drawing.Color.Red
        Me.label_mTemp_correction.TextColorDisable = System.Drawing.Color.Gray
        Me.label_mTemp_correction.TextHAlign = SmartX.SmartLabel.TextHorAlign.Right
        Me.label_mTemp_correction.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_mTemp_correction.Wordwrap = False
        '
        'label_mTemp
        '
        Me.label_mTemp.BackGround = Me.inner_SetSensorCorrection
        Me.label_mTemp.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_mTemp.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_mTemp.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_mTemp.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Bold)
        Me.label_mTemp.LineSpacing = 0.0!
        Me.label_mTemp.Location = New System.Drawing.Point(696, 99)
        Me.label_mTemp.Name = "label_mTemp"
        Me.label_mTemp.OverlapOptimize = True
        Me.label_mTemp.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_mTemp.Radius = 3
        Me.label_mTemp.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_mTemp.Size = New System.Drawing.Size(65, 29)
        Me.label_mTemp.TabIndex = 130
        Me.label_mTemp.Text = "2.7"
        Me.label_mTemp.TextColor = System.Drawing.Color.Red
        Me.label_mTemp.TextColorDisable = System.Drawing.Color.Gray
        Me.label_mTemp.TextHAlign = SmartX.SmartLabel.TextHorAlign.Right
        Me.label_mTemp.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_mTemp.Wordwrap = False
        '
        'ud_solar_correctionV
        '
        Me.ud_solar_correctionV.BackGround = Me.inner_SetSensorCorrection
        Me.ud_solar_correctionV.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.ud_solar_correctionV.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_solar_correctionV.BorderStyle = SmartX.SmartUpDown.BORDERSTYLES.FixedSingle
        '
        '
        '
        Me.ud_solar_correctionV.ButtonDown.BackGround = Nothing
        Me.ud_solar_correctionV.ButtonDown.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_solar_correctionV.ButtonDown.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_solar_correctionV.ButtonDown.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_solar_correctionV.ButtonDown.ButtonImageAutoSize = False
        Me.ud_solar_correctionV.ButtonDown.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_solar_correctionV.ButtonDown.ButtonText = ""
        Me.ud_solar_correctionV.ButtonDown.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_solar_correctionV.ButtonDown.GroupID = 0
        Me.ud_solar_correctionV.ButtonDown.ImageDisable = Nothing
        Me.ud_solar_correctionV.ButtonDown.ImageDown = CType(resources.GetObject("resource.ImageDown14"), System.Drawing.Image)
        Me.ud_solar_correctionV.ButtonDown.ImageUp = CType(resources.GetObject("resource.ImageUp14"), System.Drawing.Image)
        Me.ud_solar_correctionV.ButtonDown.Location = New System.Drawing.Point(99, 1)
        Me.ud_solar_correctionV.ButtonDown.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_solar_correctionV.ButtonDown.Name = "SmartUpDown_m_butDown"
        Me.ud_solar_correctionV.ButtonDown.NestedClickEventPrevent = False
        Me.ud_solar_correctionV.ButtonDown.OutlinePixel = 1
        Me.ud_solar_correctionV.ButtonDown.OverlapOptimize = True
        Me.ud_solar_correctionV.ButtonDown.RepeatInterval = 100
        Me.ud_solar_correctionV.ButtonDown.RepeatIntervalAccelerate = Nothing
        Me.ud_solar_correctionV.ButtonDown.RoundSize = 10
        Me.ud_solar_correctionV.ButtonDown.SafeInterval = 100
        Me.ud_solar_correctionV.ButtonDown.Size = New System.Drawing.Size(30, 27)
        Me.ud_solar_correctionV.ButtonDown.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_solar_correctionV.ButtonDown.TabIndex = 0
        Me.ud_solar_correctionV.ButtonDown.Text = Nothing
        Me.ud_solar_correctionV.ButtonDown.TextColor = System.Drawing.Color.White
        Me.ud_solar_correctionV.ButtonDown.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_solar_correctionV.ButtonDown.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_solar_correctionV.ButtonDown.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_solar_correctionV.ButtonDown.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        '
        '
        Me.ud_solar_correctionV.ButtonUp.BackGround = Nothing
        Me.ud_solar_correctionV.ButtonUp.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_solar_correctionV.ButtonUp.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_solar_correctionV.ButtonUp.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_solar_correctionV.ButtonUp.ButtonImageAutoSize = False
        Me.ud_solar_correctionV.ButtonUp.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_solar_correctionV.ButtonUp.ButtonText = ""
        Me.ud_solar_correctionV.ButtonUp.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_solar_correctionV.ButtonUp.GroupID = 0
        Me.ud_solar_correctionV.ButtonUp.ImageDisable = Nothing
        Me.ud_solar_correctionV.ButtonUp.ImageDown = CType(resources.GetObject("resource.ImageDown15"), System.Drawing.Image)
        Me.ud_solar_correctionV.ButtonUp.ImageUp = CType(resources.GetObject("resource.ImageUp15"), System.Drawing.Image)
        Me.ud_solar_correctionV.ButtonUp.Location = New System.Drawing.Point(67, 1)
        Me.ud_solar_correctionV.ButtonUp.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_solar_correctionV.ButtonUp.Name = "SmartUpDown_m_butUp"
        Me.ud_solar_correctionV.ButtonUp.NestedClickEventPrevent = False
        Me.ud_solar_correctionV.ButtonUp.OutlinePixel = 1
        Me.ud_solar_correctionV.ButtonUp.OverlapOptimize = True
        Me.ud_solar_correctionV.ButtonUp.RepeatInterval = 100
        Me.ud_solar_correctionV.ButtonUp.RepeatIntervalAccelerate = Nothing
        Me.ud_solar_correctionV.ButtonUp.RoundSize = 10
        Me.ud_solar_correctionV.ButtonUp.SafeInterval = 100
        Me.ud_solar_correctionV.ButtonUp.Size = New System.Drawing.Size(30, 27)
        Me.ud_solar_correctionV.ButtonUp.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_solar_correctionV.ButtonUp.TabIndex = 1
        Me.ud_solar_correctionV.ButtonUp.Text = Nothing
        Me.ud_solar_correctionV.ButtonUp.TextColor = System.Drawing.Color.White
        Me.ud_solar_correctionV.ButtonUp.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_solar_correctionV.ButtonUp.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_solar_correctionV.ButtonUp.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_solar_correctionV.ButtonUp.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        Me.ud_solar_correctionV.DataSource = Nothing
        Me.ud_solar_correctionV.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.ud_solar_correctionV.FormatString = "0"
        Me.ud_solar_correctionV.Increment = New Decimal(New Integer() {1, 0, 0, 0})
        Me.ud_solar_correctionV.LayoutStyle = SmartX.SmartUpDown.LAYOUTSTYPES.CUSTOM
        Me.ud_solar_correctionV.Location = New System.Drawing.Point(495, 179)
        Me.ud_solar_correctionV.Maximum = New Decimal(New Integer() {30, 0, 0, 0})
        Me.ud_solar_correctionV.Minimum = New Decimal(New Integer() {30, 0, 0, -2147483648})
        Me.ud_solar_correctionV.Name = "ud_solar_correctionV"
        Me.ud_solar_correctionV.OverlapOptimize = True
        Me.ud_solar_correctionV.RepeatInterval = 100
        Me.ud_solar_correctionV.RepeatIntervalAccelerate = Nothing
        Me.ud_solar_correctionV.SafeInterval = 100
        Me.ud_solar_correctionV.SelectItemIndex = 0
        Me.ud_solar_correctionV.Size = New System.Drawing.Size(131, 29)
        Me.ud_solar_correctionV.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_solar_correctionV.TabIndex = 129
        Me.ud_solar_correctionV.Text = "0"
        Me.ud_solar_correctionV.TextColor = System.Drawing.Color.Gold
        Me.ud_solar_correctionV.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_solar_correctionV.TextHAlign = SmartX.SmartUpDown.TextHorAlign.Right
        Me.ud_solar_correctionV.TextHeight = 27
        Me.ud_solar_correctionV.TextLabelBoundaryLine = True
        Me.ud_solar_correctionV.TextLocation = New System.Drawing.Point(0, 0)
        Me.ud_solar_correctionV.TextVAlign = SmartX.SmartUpDown.TextVerAlign.Middle
        Me.ud_solar_correctionV.TextWidth = 47
        Me.ud_solar_correctionV.Units = ""
        Me.ud_solar_correctionV.UpDownButtonSize = 30
        Me.ud_solar_correctionV.Value = New Decimal(New Integer() {0, 0, 0, 0})
        Me.ud_solar_correctionV.ValueItems = Nothing
        '
        'label_solar_correction
        '
        Me.label_solar_correction.BackGround = Me.inner_SetSensorCorrection
        Me.label_solar_correction.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_solar_correction.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_solar_correction.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_solar_correction.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Bold)
        Me.label_solar_correction.LineSpacing = 0.0!
        Me.label_solar_correction.Location = New System.Drawing.Point(538, 135)
        Me.label_solar_correction.Name = "label_solar_correction"
        Me.label_solar_correction.OverlapOptimize = True
        Me.label_solar_correction.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_solar_correction.Radius = 3
        Me.label_solar_correction.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_solar_correction.Size = New System.Drawing.Size(52, 29)
        Me.label_solar_correction.TabIndex = 128
        Me.label_solar_correction.Text = "9999"
        Me.label_solar_correction.TextColor = System.Drawing.Color.Red
        Me.label_solar_correction.TextColorDisable = System.Drawing.Color.Gray
        Me.label_solar_correction.TextHAlign = SmartX.SmartLabel.TextHorAlign.Right
        Me.label_solar_correction.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_solar_correction.Wordwrap = False
        '
        'label_solar
        '
        Me.label_solar.BackGround = Me.inner_SetSensorCorrection
        Me.label_solar.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_solar.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_solar.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_solar.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Bold)
        Me.label_solar.LineSpacing = 0.0!
        Me.label_solar.Location = New System.Drawing.Point(538, 99)
        Me.label_solar.Name = "label_solar"
        Me.label_solar.OverlapOptimize = True
        Me.label_solar.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_solar.Radius = 3
        Me.label_solar.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_solar.Size = New System.Drawing.Size(52, 29)
        Me.label_solar.TabIndex = 127
        Me.label_solar.Text = "9999"
        Me.label_solar.TextColor = System.Drawing.Color.Red
        Me.label_solar.TextColorDisable = System.Drawing.Color.Gray
        Me.label_solar.TextHAlign = SmartX.SmartLabel.TextHorAlign.Right
        Me.label_solar.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_solar.Wordwrap = False
        '
        'ud_monitorPh_correctionV
        '
        Me.ud_monitorPh_correctionV.BackGround = Me.inner_SetSensorCorrection
        Me.ud_monitorPh_correctionV.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.ud_monitorPh_correctionV.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_monitorPh_correctionV.BorderStyle = SmartX.SmartUpDown.BORDERSTYLES.FixedSingle
        '
        '
        '
        Me.ud_monitorPh_correctionV.ButtonDown.BackGround = Nothing
        Me.ud_monitorPh_correctionV.ButtonDown.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_monitorPh_correctionV.ButtonDown.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_monitorPh_correctionV.ButtonDown.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_monitorPh_correctionV.ButtonDown.ButtonImageAutoSize = False
        Me.ud_monitorPh_correctionV.ButtonDown.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_monitorPh_correctionV.ButtonDown.ButtonText = ""
        Me.ud_monitorPh_correctionV.ButtonDown.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_monitorPh_correctionV.ButtonDown.GroupID = 0
        Me.ud_monitorPh_correctionV.ButtonDown.ImageDisable = Nothing
        Me.ud_monitorPh_correctionV.ButtonDown.ImageDown = CType(resources.GetObject("resource.ImageDown16"), System.Drawing.Image)
        Me.ud_monitorPh_correctionV.ButtonDown.ImageUp = CType(resources.GetObject("resource.ImageUp16"), System.Drawing.Image)
        Me.ud_monitorPh_correctionV.ButtonDown.Location = New System.Drawing.Point(99, 1)
        Me.ud_monitorPh_correctionV.ButtonDown.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_monitorPh_correctionV.ButtonDown.Name = "SmartUpDown_m_butDown"
        Me.ud_monitorPh_correctionV.ButtonDown.NestedClickEventPrevent = False
        Me.ud_monitorPh_correctionV.ButtonDown.OutlinePixel = 1
        Me.ud_monitorPh_correctionV.ButtonDown.OverlapOptimize = True
        Me.ud_monitorPh_correctionV.ButtonDown.RepeatInterval = 100
        Me.ud_monitorPh_correctionV.ButtonDown.RepeatIntervalAccelerate = Nothing
        Me.ud_monitorPh_correctionV.ButtonDown.RoundSize = 10
        Me.ud_monitorPh_correctionV.ButtonDown.SafeInterval = 100
        Me.ud_monitorPh_correctionV.ButtonDown.Size = New System.Drawing.Size(30, 27)
        Me.ud_monitorPh_correctionV.ButtonDown.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_monitorPh_correctionV.ButtonDown.TabIndex = 0
        Me.ud_monitorPh_correctionV.ButtonDown.Text = Nothing
        Me.ud_monitorPh_correctionV.ButtonDown.TextColor = System.Drawing.Color.White
        Me.ud_monitorPh_correctionV.ButtonDown.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_monitorPh_correctionV.ButtonDown.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_monitorPh_correctionV.ButtonDown.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_monitorPh_correctionV.ButtonDown.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        '
        '
        Me.ud_monitorPh_correctionV.ButtonUp.BackGround = Nothing
        Me.ud_monitorPh_correctionV.ButtonUp.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_monitorPh_correctionV.ButtonUp.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_monitorPh_correctionV.ButtonUp.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_monitorPh_correctionV.ButtonUp.ButtonImageAutoSize = False
        Me.ud_monitorPh_correctionV.ButtonUp.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_monitorPh_correctionV.ButtonUp.ButtonText = ""
        Me.ud_monitorPh_correctionV.ButtonUp.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_monitorPh_correctionV.ButtonUp.GroupID = 0
        Me.ud_monitorPh_correctionV.ButtonUp.ImageDisable = Nothing
        Me.ud_monitorPh_correctionV.ButtonUp.ImageDown = CType(resources.GetObject("resource.ImageDown17"), System.Drawing.Image)
        Me.ud_monitorPh_correctionV.ButtonUp.ImageUp = CType(resources.GetObject("resource.ImageUp17"), System.Drawing.Image)
        Me.ud_monitorPh_correctionV.ButtonUp.Location = New System.Drawing.Point(67, 1)
        Me.ud_monitorPh_correctionV.ButtonUp.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_monitorPh_correctionV.ButtonUp.Name = "SmartUpDown_m_butUp"
        Me.ud_monitorPh_correctionV.ButtonUp.NestedClickEventPrevent = False
        Me.ud_monitorPh_correctionV.ButtonUp.OutlinePixel = 1
        Me.ud_monitorPh_correctionV.ButtonUp.OverlapOptimize = True
        Me.ud_monitorPh_correctionV.ButtonUp.RepeatInterval = 100
        Me.ud_monitorPh_correctionV.ButtonUp.RepeatIntervalAccelerate = Nothing
        Me.ud_monitorPh_correctionV.ButtonUp.RoundSize = 10
        Me.ud_monitorPh_correctionV.ButtonUp.SafeInterval = 100
        Me.ud_monitorPh_correctionV.ButtonUp.Size = New System.Drawing.Size(30, 27)
        Me.ud_monitorPh_correctionV.ButtonUp.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_monitorPh_correctionV.ButtonUp.TabIndex = 1
        Me.ud_monitorPh_correctionV.ButtonUp.Text = Nothing
        Me.ud_monitorPh_correctionV.ButtonUp.TextColor = System.Drawing.Color.White
        Me.ud_monitorPh_correctionV.ButtonUp.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_monitorPh_correctionV.ButtonUp.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_monitorPh_correctionV.ButtonUp.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_monitorPh_correctionV.ButtonUp.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        Me.ud_monitorPh_correctionV.DataSource = Nothing
        Me.ud_monitorPh_correctionV.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.ud_monitorPh_correctionV.FormatString = "0.0"
        Me.ud_monitorPh_correctionV.Increment = New Decimal(New Integer() {1, 0, 0, 65536})
        Me.ud_monitorPh_correctionV.LayoutStyle = SmartX.SmartUpDown.LAYOUTSTYPES.CUSTOM
        Me.ud_monitorPh_correctionV.Location = New System.Drawing.Point(337, 179)
        Me.ud_monitorPh_correctionV.Maximum = New Decimal(New Integer() {10, 0, 0, 0})
        Me.ud_monitorPh_correctionV.Minimum = New Decimal(New Integer() {10, 0, 0, -2147483648})
        Me.ud_monitorPh_correctionV.Name = "ud_monitorPh_correctionV"
        Me.ud_monitorPh_correctionV.OverlapOptimize = True
        Me.ud_monitorPh_correctionV.RepeatInterval = 100
        Me.ud_monitorPh_correctionV.RepeatIntervalAccelerate = Nothing
        Me.ud_monitorPh_correctionV.SafeInterval = 100
        Me.ud_monitorPh_correctionV.SelectItemIndex = 0
        Me.ud_monitorPh_correctionV.Size = New System.Drawing.Size(131, 29)
        Me.ud_monitorPh_correctionV.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_monitorPh_correctionV.TabIndex = 126
        Me.ud_monitorPh_correctionV.Text = "0"
        Me.ud_monitorPh_correctionV.TextColor = System.Drawing.Color.Gold
        Me.ud_monitorPh_correctionV.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_monitorPh_correctionV.TextHAlign = SmartX.SmartUpDown.TextHorAlign.Right
        Me.ud_monitorPh_correctionV.TextHeight = 27
        Me.ud_monitorPh_correctionV.TextLabelBoundaryLine = True
        Me.ud_monitorPh_correctionV.TextLocation = New System.Drawing.Point(0, 0)
        Me.ud_monitorPh_correctionV.TextVAlign = SmartX.SmartUpDown.TextVerAlign.Middle
        Me.ud_monitorPh_correctionV.TextWidth = 64
        Me.ud_monitorPh_correctionV.Units = ""
        Me.ud_monitorPh_correctionV.UpDownButtonSize = 30
        Me.ud_monitorPh_correctionV.Value = New Decimal(New Integer() {0, 0, 0, 0})
        Me.ud_monitorPh_correctionV.ValueItems = Nothing
        '
        'label_monitorPh_correction
        '
        Me.label_monitorPh_correction.BackGround = Me.inner_SetSensorCorrection
        Me.label_monitorPh_correction.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_monitorPh_correction.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_monitorPh_correction.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_monitorPh_correction.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Bold)
        Me.label_monitorPh_correction.LineSpacing = 0.0!
        Me.label_monitorPh_correction.Location = New System.Drawing.Point(380, 135)
        Me.label_monitorPh_correction.Name = "label_monitorPh_correction"
        Me.label_monitorPh_correction.OverlapOptimize = True
        Me.label_monitorPh_correction.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_monitorPh_correction.Radius = 3
        Me.label_monitorPh_correction.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_monitorPh_correction.Size = New System.Drawing.Size(65, 29)
        Me.label_monitorPh_correction.TabIndex = 125
        Me.label_monitorPh_correction.Text = "2.7"
        Me.label_monitorPh_correction.TextColor = System.Drawing.Color.Red
        Me.label_monitorPh_correction.TextColorDisable = System.Drawing.Color.Gray
        Me.label_monitorPh_correction.TextHAlign = SmartX.SmartLabel.TextHorAlign.Right
        Me.label_monitorPh_correction.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_monitorPh_correction.Wordwrap = False
        '
        'label_monitorPh
        '
        Me.label_monitorPh.BackGround = Me.inner_SetSensorCorrection
        Me.label_monitorPh.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_monitorPh.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_monitorPh.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_monitorPh.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Bold)
        Me.label_monitorPh.LineSpacing = 0.0!
        Me.label_monitorPh.Location = New System.Drawing.Point(380, 99)
        Me.label_monitorPh.Name = "label_monitorPh"
        Me.label_monitorPh.OverlapOptimize = True
        Me.label_monitorPh.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_monitorPh.Radius = 3
        Me.label_monitorPh.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_monitorPh.Size = New System.Drawing.Size(65, 28)
        Me.label_monitorPh.TabIndex = 124
        Me.label_monitorPh.Text = "2.7"
        Me.label_monitorPh.TextColor = System.Drawing.Color.Red
        Me.label_monitorPh.TextColorDisable = System.Drawing.Color.Gray
        Me.label_monitorPh.TextHAlign = SmartX.SmartLabel.TextHorAlign.Right
        Me.label_monitorPh.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_monitorPh.Wordwrap = False
        '
        'ud_ph_correctionV
        '
        Me.ud_ph_correctionV.BackGround = Me.inner_SetSensorCorrection
        Me.ud_ph_correctionV.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.ud_ph_correctionV.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_ph_correctionV.BorderStyle = SmartX.SmartUpDown.BORDERSTYLES.FixedSingle
        '
        '
        '
        Me.ud_ph_correctionV.ButtonDown.BackGround = Nothing
        Me.ud_ph_correctionV.ButtonDown.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_ph_correctionV.ButtonDown.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_ph_correctionV.ButtonDown.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_ph_correctionV.ButtonDown.ButtonImageAutoSize = False
        Me.ud_ph_correctionV.ButtonDown.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_ph_correctionV.ButtonDown.ButtonText = ""
        Me.ud_ph_correctionV.ButtonDown.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_ph_correctionV.ButtonDown.GroupID = 0
        Me.ud_ph_correctionV.ButtonDown.ImageDisable = Nothing
        Me.ud_ph_correctionV.ButtonDown.ImageDown = CType(resources.GetObject("resource.ImageDown18"), System.Drawing.Image)
        Me.ud_ph_correctionV.ButtonDown.ImageUp = CType(resources.GetObject("resource.ImageUp18"), System.Drawing.Image)
        Me.ud_ph_correctionV.ButtonDown.Location = New System.Drawing.Point(99, 1)
        Me.ud_ph_correctionV.ButtonDown.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_ph_correctionV.ButtonDown.Name = "SmartUpDown_m_butDown"
        Me.ud_ph_correctionV.ButtonDown.NestedClickEventPrevent = False
        Me.ud_ph_correctionV.ButtonDown.OutlinePixel = 1
        Me.ud_ph_correctionV.ButtonDown.OverlapOptimize = True
        Me.ud_ph_correctionV.ButtonDown.RepeatInterval = 100
        Me.ud_ph_correctionV.ButtonDown.RepeatIntervalAccelerate = Nothing
        Me.ud_ph_correctionV.ButtonDown.RoundSize = 10
        Me.ud_ph_correctionV.ButtonDown.SafeInterval = 100
        Me.ud_ph_correctionV.ButtonDown.Size = New System.Drawing.Size(30, 27)
        Me.ud_ph_correctionV.ButtonDown.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_ph_correctionV.ButtonDown.TabIndex = 0
        Me.ud_ph_correctionV.ButtonDown.Text = Nothing
        Me.ud_ph_correctionV.ButtonDown.TextColor = System.Drawing.Color.White
        Me.ud_ph_correctionV.ButtonDown.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_ph_correctionV.ButtonDown.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_ph_correctionV.ButtonDown.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_ph_correctionV.ButtonDown.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        '
        '
        Me.ud_ph_correctionV.ButtonUp.BackGround = Nothing
        Me.ud_ph_correctionV.ButtonUp.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_ph_correctionV.ButtonUp.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_ph_correctionV.ButtonUp.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_ph_correctionV.ButtonUp.ButtonImageAutoSize = False
        Me.ud_ph_correctionV.ButtonUp.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_ph_correctionV.ButtonUp.ButtonText = ""
        Me.ud_ph_correctionV.ButtonUp.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_ph_correctionV.ButtonUp.GroupID = 0
        Me.ud_ph_correctionV.ButtonUp.ImageDisable = Nothing
        Me.ud_ph_correctionV.ButtonUp.ImageDown = CType(resources.GetObject("resource.ImageDown19"), System.Drawing.Image)
        Me.ud_ph_correctionV.ButtonUp.ImageUp = CType(resources.GetObject("resource.ImageUp19"), System.Drawing.Image)
        Me.ud_ph_correctionV.ButtonUp.Location = New System.Drawing.Point(67, 1)
        Me.ud_ph_correctionV.ButtonUp.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_ph_correctionV.ButtonUp.Name = "SmartUpDown_m_butUp"
        Me.ud_ph_correctionV.ButtonUp.NestedClickEventPrevent = False
        Me.ud_ph_correctionV.ButtonUp.OutlinePixel = 1
        Me.ud_ph_correctionV.ButtonUp.OverlapOptimize = True
        Me.ud_ph_correctionV.ButtonUp.RepeatInterval = 100
        Me.ud_ph_correctionV.ButtonUp.RepeatIntervalAccelerate = Nothing
        Me.ud_ph_correctionV.ButtonUp.RoundSize = 10
        Me.ud_ph_correctionV.ButtonUp.SafeInterval = 100
        Me.ud_ph_correctionV.ButtonUp.Size = New System.Drawing.Size(30, 27)
        Me.ud_ph_correctionV.ButtonUp.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_ph_correctionV.ButtonUp.TabIndex = 1
        Me.ud_ph_correctionV.ButtonUp.Text = Nothing
        Me.ud_ph_correctionV.ButtonUp.TextColor = System.Drawing.Color.White
        Me.ud_ph_correctionV.ButtonUp.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_ph_correctionV.ButtonUp.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_ph_correctionV.ButtonUp.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_ph_correctionV.ButtonUp.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        Me.ud_ph_correctionV.DataSource = Nothing
        Me.ud_ph_correctionV.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.ud_ph_correctionV.FormatString = "0.0"
        Me.ud_ph_correctionV.Increment = New Decimal(New Integer() {1, 0, 0, 65536})
        Me.ud_ph_correctionV.LayoutStyle = SmartX.SmartUpDown.LAYOUTSTYPES.CUSTOM
        Me.ud_ph_correctionV.Location = New System.Drawing.Point(179, 179)
        Me.ud_ph_correctionV.Maximum = New Decimal(New Integer() {5, 0, 0, 0})
        Me.ud_ph_correctionV.Minimum = New Decimal(New Integer() {5, 0, 0, -2147483648})
        Me.ud_ph_correctionV.Name = "ud_ph_correctionV"
        Me.ud_ph_correctionV.OverlapOptimize = True
        Me.ud_ph_correctionV.RepeatInterval = 100
        Me.ud_ph_correctionV.RepeatIntervalAccelerate = Nothing
        Me.ud_ph_correctionV.SafeInterval = 100
        Me.ud_ph_correctionV.SelectItemIndex = 0
        Me.ud_ph_correctionV.Size = New System.Drawing.Size(131, 29)
        Me.ud_ph_correctionV.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_ph_correctionV.TabIndex = 123
        Me.ud_ph_correctionV.Text = "0"
        Me.ud_ph_correctionV.TextColor = System.Drawing.Color.Gold
        Me.ud_ph_correctionV.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_ph_correctionV.TextHAlign = SmartX.SmartUpDown.TextHorAlign.Right
        Me.ud_ph_correctionV.TextHeight = 27
        Me.ud_ph_correctionV.TextLabelBoundaryLine = True
        Me.ud_ph_correctionV.TextLocation = New System.Drawing.Point(0, 0)
        Me.ud_ph_correctionV.TextVAlign = SmartX.SmartUpDown.TextVerAlign.Middle
        Me.ud_ph_correctionV.TextWidth = 64
        Me.ud_ph_correctionV.Units = ""
        Me.ud_ph_correctionV.UpDownButtonSize = 30
        Me.ud_ph_correctionV.Value = New Decimal(New Integer() {0, 0, 0, 0})
        Me.ud_ph_correctionV.ValueItems = Nothing
        '
        'label_ph_correction
        '
        Me.label_ph_correction.BackGround = Me.inner_SetSensorCorrection
        Me.label_ph_correction.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_ph_correction.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_ph_correction.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_ph_correction.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Bold)
        Me.label_ph_correction.LineSpacing = 0.0!
        Me.label_ph_correction.Location = New System.Drawing.Point(222, 135)
        Me.label_ph_correction.Name = "label_ph_correction"
        Me.label_ph_correction.OverlapOptimize = True
        Me.label_ph_correction.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_ph_correction.Radius = 3
        Me.label_ph_correction.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_ph_correction.Size = New System.Drawing.Size(65, 29)
        Me.label_ph_correction.TabIndex = 122
        Me.label_ph_correction.Text = "2.7"
        Me.label_ph_correction.TextColor = System.Drawing.Color.Red
        Me.label_ph_correction.TextColorDisable = System.Drawing.Color.Gray
        Me.label_ph_correction.TextHAlign = SmartX.SmartLabel.TextHorAlign.Right
        Me.label_ph_correction.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_ph_correction.Wordwrap = False
        '
        'label_ph
        '
        Me.label_ph.BackGround = Me.inner_SetSensorCorrection
        Me.label_ph.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_ph.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_ph.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_ph.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Bold)
        Me.label_ph.LineSpacing = 0.0!
        Me.label_ph.Location = New System.Drawing.Point(222, 99)
        Me.label_ph.Name = "label_ph"
        Me.label_ph.OverlapOptimize = True
        Me.label_ph.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_ph.Radius = 3
        Me.label_ph.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_ph.Size = New System.Drawing.Size(65, 29)
        Me.label_ph.TabIndex = 121
        Me.label_ph.Text = "2.7"
        Me.label_ph.TextColor = System.Drawing.Color.Red
        Me.label_ph.TextColorDisable = System.Drawing.Color.Gray
        Me.label_ph.TextHAlign = SmartX.SmartLabel.TextHorAlign.Right
        Me.label_ph.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_ph.Wordwrap = False
        '
        'ud_ec_correctionV
        '
        Me.ud_ec_correctionV.BackGround = Me.inner_SetSensorCorrection
        Me.ud_ec_correctionV.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.ud_ec_correctionV.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_ec_correctionV.BorderStyle = SmartX.SmartUpDown.BORDERSTYLES.FixedSingle
        '
        '
        '
        Me.ud_ec_correctionV.ButtonDown.BackGround = Nothing
        Me.ud_ec_correctionV.ButtonDown.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_ec_correctionV.ButtonDown.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_ec_correctionV.ButtonDown.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_ec_correctionV.ButtonDown.ButtonImageAutoSize = False
        Me.ud_ec_correctionV.ButtonDown.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_ec_correctionV.ButtonDown.ButtonText = ""
        Me.ud_ec_correctionV.ButtonDown.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_ec_correctionV.ButtonDown.GroupID = 0
        Me.ud_ec_correctionV.ButtonDown.ImageDisable = Nothing
        Me.ud_ec_correctionV.ButtonDown.ImageDown = CType(resources.GetObject("resource.ImageDown20"), System.Drawing.Image)
        Me.ud_ec_correctionV.ButtonDown.ImageUp = CType(resources.GetObject("resource.ImageUp20"), System.Drawing.Image)
        Me.ud_ec_correctionV.ButtonDown.Location = New System.Drawing.Point(99, 1)
        Me.ud_ec_correctionV.ButtonDown.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_ec_correctionV.ButtonDown.Name = "SmartUpDown_m_butDown"
        Me.ud_ec_correctionV.ButtonDown.NestedClickEventPrevent = False
        Me.ud_ec_correctionV.ButtonDown.OutlinePixel = 1
        Me.ud_ec_correctionV.ButtonDown.OverlapOptimize = True
        Me.ud_ec_correctionV.ButtonDown.RepeatInterval = 100
        Me.ud_ec_correctionV.ButtonDown.RepeatIntervalAccelerate = Nothing
        Me.ud_ec_correctionV.ButtonDown.RoundSize = 10
        Me.ud_ec_correctionV.ButtonDown.SafeInterval = 100
        Me.ud_ec_correctionV.ButtonDown.Size = New System.Drawing.Size(30, 27)
        Me.ud_ec_correctionV.ButtonDown.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_ec_correctionV.ButtonDown.TabIndex = 0
        Me.ud_ec_correctionV.ButtonDown.Text = Nothing
        Me.ud_ec_correctionV.ButtonDown.TextColor = System.Drawing.Color.White
        Me.ud_ec_correctionV.ButtonDown.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_ec_correctionV.ButtonDown.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_ec_correctionV.ButtonDown.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_ec_correctionV.ButtonDown.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        '
        '
        Me.ud_ec_correctionV.ButtonUp.BackGround = Nothing
        Me.ud_ec_correctionV.ButtonUp.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_ec_correctionV.ButtonUp.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_ec_correctionV.ButtonUp.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_ec_correctionV.ButtonUp.ButtonImageAutoSize = False
        Me.ud_ec_correctionV.ButtonUp.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_ec_correctionV.ButtonUp.ButtonText = ""
        Me.ud_ec_correctionV.ButtonUp.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_ec_correctionV.ButtonUp.GroupID = 0
        Me.ud_ec_correctionV.ButtonUp.ImageDisable = Nothing
        Me.ud_ec_correctionV.ButtonUp.ImageDown = CType(resources.GetObject("resource.ImageDown21"), System.Drawing.Image)
        Me.ud_ec_correctionV.ButtonUp.ImageUp = CType(resources.GetObject("resource.ImageUp21"), System.Drawing.Image)
        Me.ud_ec_correctionV.ButtonUp.Location = New System.Drawing.Point(67, 1)
        Me.ud_ec_correctionV.ButtonUp.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_ec_correctionV.ButtonUp.Name = "SmartUpDown_m_butUp"
        Me.ud_ec_correctionV.ButtonUp.NestedClickEventPrevent = False
        Me.ud_ec_correctionV.ButtonUp.OutlinePixel = 1
        Me.ud_ec_correctionV.ButtonUp.OverlapOptimize = True
        Me.ud_ec_correctionV.ButtonUp.RepeatInterval = 100
        Me.ud_ec_correctionV.ButtonUp.RepeatIntervalAccelerate = Nothing
        Me.ud_ec_correctionV.ButtonUp.RoundSize = 10
        Me.ud_ec_correctionV.ButtonUp.SafeInterval = 100
        Me.ud_ec_correctionV.ButtonUp.Size = New System.Drawing.Size(30, 27)
        Me.ud_ec_correctionV.ButtonUp.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_ec_correctionV.ButtonUp.TabIndex = 1
        Me.ud_ec_correctionV.ButtonUp.Text = Nothing
        Me.ud_ec_correctionV.ButtonUp.TextColor = System.Drawing.Color.White
        Me.ud_ec_correctionV.ButtonUp.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_ec_correctionV.ButtonUp.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_ec_correctionV.ButtonUp.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_ec_correctionV.ButtonUp.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        Me.ud_ec_correctionV.DataSource = Nothing
        Me.ud_ec_correctionV.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.ud_ec_correctionV.FormatString = "0.0"
        Me.ud_ec_correctionV.Increment = New Decimal(New Integer() {1, 0, 0, 65536})
        Me.ud_ec_correctionV.LayoutStyle = SmartX.SmartUpDown.LAYOUTSTYPES.CUSTOM
        Me.ud_ec_correctionV.Location = New System.Drawing.Point(21, 179)
        Me.ud_ec_correctionV.Maximum = New Decimal(New Integer() {5, 0, 0, 0})
        Me.ud_ec_correctionV.Minimum = New Decimal(New Integer() {5, 0, 0, -2147483648})
        Me.ud_ec_correctionV.Name = "ud_ec_correctionV"
        Me.ud_ec_correctionV.OverlapOptimize = True
        Me.ud_ec_correctionV.RepeatInterval = 100
        Me.ud_ec_correctionV.RepeatIntervalAccelerate = Nothing
        Me.ud_ec_correctionV.SafeInterval = 100
        Me.ud_ec_correctionV.SelectItemIndex = 0
        Me.ud_ec_correctionV.Size = New System.Drawing.Size(131, 29)
        Me.ud_ec_correctionV.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_ec_correctionV.TabIndex = 120
        Me.ud_ec_correctionV.Text = "0"
        Me.ud_ec_correctionV.TextColor = System.Drawing.Color.Gold
        Me.ud_ec_correctionV.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_ec_correctionV.TextHAlign = SmartX.SmartUpDown.TextHorAlign.Right
        Me.ud_ec_correctionV.TextHeight = 27
        Me.ud_ec_correctionV.TextLabelBoundaryLine = True
        Me.ud_ec_correctionV.TextLocation = New System.Drawing.Point(0, 0)
        Me.ud_ec_correctionV.TextVAlign = SmartX.SmartUpDown.TextVerAlign.Middle
        Me.ud_ec_correctionV.TextWidth = 64
        Me.ud_ec_correctionV.Units = ""
        Me.ud_ec_correctionV.UpDownButtonSize = 30
        Me.ud_ec_correctionV.Value = New Decimal(New Integer() {0, 0, 0, 0})
        Me.ud_ec_correctionV.ValueItems = Nothing
        '
        'label_ec_correction
        '
        Me.label_ec_correction.BackGround = Me.inner_SetSensorCorrection
        Me.label_ec_correction.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_ec_correction.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_ec_correction.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_ec_correction.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Bold)
        Me.label_ec_correction.LineSpacing = 0.0!
        Me.label_ec_correction.Location = New System.Drawing.Point(64, 135)
        Me.label_ec_correction.Name = "label_ec_correction"
        Me.label_ec_correction.OverlapOptimize = True
        Me.label_ec_correction.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_ec_correction.Radius = 3
        Me.label_ec_correction.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_ec_correction.Size = New System.Drawing.Size(52, 29)
        Me.label_ec_correction.TabIndex = 103
        Me.label_ec_correction.Text = "2.7"
        Me.label_ec_correction.TextColor = System.Drawing.Color.Red
        Me.label_ec_correction.TextColorDisable = System.Drawing.Color.Gray
        Me.label_ec_correction.TextHAlign = SmartX.SmartLabel.TextHorAlign.Right
        Me.label_ec_correction.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_ec_correction.Wordwrap = False
        '
        'label_ec
        '
        Me.label_ec.BackGround = Me.inner_SetSensorCorrection
        Me.label_ec.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_ec.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_ec.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_ec.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Bold)
        Me.label_ec.LineSpacing = 0.0!
        Me.label_ec.Location = New System.Drawing.Point(64, 99)
        Me.label_ec.Name = "label_ec"
        Me.label_ec.OverlapOptimize = True
        Me.label_ec.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_ec.Radius = 3
        Me.label_ec.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_ec.Size = New System.Drawing.Size(52, 29)
        Me.label_ec.TabIndex = 102
        Me.label_ec.Text = "2.7"
        Me.label_ec.TextColor = System.Drawing.Color.Red
        Me.label_ec.TextColorDisable = System.Drawing.Color.Gray
        Me.label_ec.TextHAlign = SmartX.SmartLabel.TextHorAlign.Right
        Me.label_ec.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_ec.Wordwrap = False
        '
        'inner_SetAlert
        '
        Me.inner_SetAlert.BackGroundFillStyle = SmartXUIBase.SmartUIControlFormBase.BackGroundFillStyles.SolidColor_BackGroundColor
        Me.inner_SetAlert.BackImage = CType(resources.GetObject("inner_SetAlert.BackImage"), System.Drawing.Image)
        Me.inner_SetAlert.CenterLocation = False
        Me.inner_SetAlert.Controls.Add(Me.btn_alam_Clear)
        Me.inner_SetAlert.Controls.Add(Me.btn_alam_Use)
        Me.inner_SetAlert.Controls.Add(Me.btn_save_alert)
        Me.inner_SetAlert.Controls.Add(Me.btn_back4)
        Me.inner_SetAlert.Controls.Add(Me.radio_ReStart_N)
        Me.inner_SetAlert.Controls.Add(Me.radio_ReStart_Y)
        Me.inner_SetAlert.Controls.Add(Me.radio_FluxWarning_N)
        Me.inner_SetAlert.Controls.Add(Me.radio_FluxWarning_Y)
        Me.inner_SetAlert.Controls.Add(Me.radio_LowWaterWarning_N)
        Me.inner_SetAlert.Controls.Add(Me.radio_LowWaterWarning_Y)
        Me.inner_SetAlert.Controls.Add(Me.radio_phValue_distinction_N)
        Me.inner_SetAlert.Controls.Add(Me.radio_phValue_distinction_Y)
        Me.inner_SetAlert.Controls.Add(Me.radio_pHWarning_N)
        Me.inner_SetAlert.Controls.Add(Me.radio_pHWarning_Y)
        Me.inner_SetAlert.Controls.Add(Me.radio_ECWarning_N)
        Me.inner_SetAlert.Controls.Add(Me.radio_ECWarning_Y)
        Me.inner_SetAlert.Controls.Add(Me.ud_Restart_Count)
        Me.inner_SetAlert.Controls.Add(Me.ud_Restart_Time)
        Me.inner_SetAlert.Controls.Add(Me.ud_discharge_low)
        Me.inner_SetAlert.Controls.Add(Me.ud_discharge_high)
        Me.inner_SetAlert.Controls.Add(Me.ud_phValue_distinction)
        Me.inner_SetAlert.Controls.Add(Me.ud_ph_low)
        Me.inner_SetAlert.Controls.Add(Me.ud_ph_high)
        Me.inner_SetAlert.Controls.Add(Me.ud_ec_low)
        Me.inner_SetAlert.Controls.Add(Me.ud_ec_high)
        Me.inner_SetAlert.Controls.Add(Me.cb_alam_FluxWarning)
        Me.inner_SetAlert.Controls.Add(Me.cb_Stop_FluxWarning)
        Me.inner_SetAlert.Controls.Add(Me.cb_alam_lowWater)
        Me.inner_SetAlert.Controls.Add(Me.cb_Stop_lowWater)
        Me.inner_SetAlert.Controls.Add(Me.cb_alam_phValue_distinction)
        Me.inner_SetAlert.Controls.Add(Me.cb_Stop_phValue_distinction)
        Me.inner_SetAlert.Controls.Add(Me.cb_alam_ph)
        Me.inner_SetAlert.Controls.Add(Me.cb_Stop_ph)
        Me.inner_SetAlert.Controls.Add(Me.cb_alam_ec)
        Me.inner_SetAlert.Controls.Add(Me.cb_Stop_ec)
        Me.inner_SetAlert.GradationColorBottom = System.Drawing.Color.Gray
        Me.inner_SetAlert.GradationColorTop = System.Drawing.Color.White
        Me.inner_SetAlert.LCDDirection = SmartXUIBase.SmartUIControlFormBase.LCDDIRECTIONS.HORIZONTAL
        Me.inner_SetAlert.LCDSize = SmartXUIBase.SmartUIControlFormBase.LCDRESOLUTION.LCD800X480
        Me.inner_SetAlert.Location = New System.Drawing.Point(0, 500)
        Me.inner_SetAlert.Mode = SmartXUIBase.SmartUIControlFormBase.RUNMODE.DEVELOPER
        Me.inner_SetAlert.Name = "inner_SetAlert"
        Me.inner_SetAlert.PasswordDialog.AdminPassword = "123"
        Me.inner_SetAlert.PasswordDialog.Title = "관리자 비밀번호를 입력하세요"
        Me.inner_SetAlert.Size = New System.Drawing.Size(800, 480)
        Me.inner_SetAlert.SpecialFunctionClickMode = SmartXUIBase.SmartUIControlFormBase.SpecialFunctionClickModeType.SpecialFunctionClickEvent
        Me.inner_SetAlert.SpecialFunctionClickPointSize = 100
        '
        'btn_alam_Clear
        '
        Me.btn_alam_Clear.BackGround = Me.inner_SetAlert
        Me.btn_alam_Clear.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_alam_Clear.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_alam_Clear.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_alam_Clear.ButtonImageAutoSize = True
        Me.btn_alam_Clear.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_alam_Clear.ButtonText = ""
        Me.btn_alam_Clear.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_alam_Clear.GroupID = 0
        Me.btn_alam_Clear.ImageDisable = Nothing
        Me.btn_alam_Clear.ImageDown = CType(resources.GetObject("btn_alam_Clear.ImageDown"), System.Drawing.Image)
        Me.btn_alam_Clear.ImageUp = CType(resources.GetObject("btn_alam_Clear.ImageUp"), System.Drawing.Image)
        Me.btn_alam_Clear.Location = New System.Drawing.Point(407, 360)
        Me.btn_alam_Clear.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_alam_Clear.Name = "btn_alam_Clear"
        Me.btn_alam_Clear.NestedClickEventPrevent = False
        Me.btn_alam_Clear.OutlinePixel = 2
        Me.btn_alam_Clear.OverlapOptimize = True
        Me.btn_alam_Clear.RepeatInterval = 200
        Me.btn_alam_Clear.RepeatIntervalAccelerate = Nothing
        Me.btn_alam_Clear.RoundSize = 10
        Me.btn_alam_Clear.SafeInterval = 200
        Me.btn_alam_Clear.Size = New System.Drawing.Size(114, 38)
        Me.btn_alam_Clear.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_alam_Clear.TabIndex = 136
        Me.btn_alam_Clear.Text = Nothing
        Me.btn_alam_Clear.TextColor = System.Drawing.Color.White
        Me.btn_alam_Clear.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_alam_Clear.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_alam_Clear.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_alam_Clear.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_alam_Use
        '
        Me.btn_alam_Use.BackGround = Nothing
        Me.btn_alam_Use.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_alam_Use.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_alam_Use.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_alam_Use.ButtonImageAutoSize = True
        Me.btn_alam_Use.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_alam_Use.ButtonText = ""
        Me.btn_alam_Use.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_alam_Use.GroupID = 0
        Me.btn_alam_Use.ImageDisable = Nothing
        Me.btn_alam_Use.ImageDown = CType(resources.GetObject("btn_alam_Use.ImageDown"), System.Drawing.Image)
        Me.btn_alam_Use.ImageUp = CType(resources.GetObject("btn_alam_Use.ImageUp"), System.Drawing.Image)
        Me.btn_alam_Use.Location = New System.Drawing.Point(285, 360)
        Me.btn_alam_Use.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_alam_Use.Name = "btn_alam_Use"
        Me.btn_alam_Use.NestedClickEventPrevent = False
        Me.btn_alam_Use.OutlinePixel = 2
        Me.btn_alam_Use.OverlapOptimize = True
        Me.btn_alam_Use.RepeatInterval = 200
        Me.btn_alam_Use.RepeatIntervalAccelerate = Nothing
        Me.btn_alam_Use.RoundSize = 10
        Me.btn_alam_Use.SafeInterval = 200
        Me.btn_alam_Use.Size = New System.Drawing.Size(114, 38)
        Me.btn_alam_Use.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_alam_Use.TabIndex = 135
        Me.btn_alam_Use.Text = Nothing
        Me.btn_alam_Use.TextColor = System.Drawing.Color.White
        Me.btn_alam_Use.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_alam_Use.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_alam_Use.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_alam_Use.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_save_alert
        '
        Me.btn_save_alert.BackGround = Nothing
        Me.btn_save_alert.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_save_alert.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_save_alert.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_save_alert.ButtonImageAutoSize = True
        Me.btn_save_alert.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_save_alert.ButtonText = ""
        Me.btn_save_alert.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_save_alert.GroupID = 0
        Me.btn_save_alert.ImageDisable = Nothing
        Me.btn_save_alert.ImageDown = CType(resources.GetObject("btn_save_alert.ImageDown"), System.Drawing.Image)
        Me.btn_save_alert.ImageUp = CType(resources.GetObject("btn_save_alert.ImageUp"), System.Drawing.Image)
        Me.btn_save_alert.Location = New System.Drawing.Point(621, 408)
        Me.btn_save_alert.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_save_alert.Name = "btn_save_alert"
        Me.btn_save_alert.NestedClickEventPrevent = False
        Me.btn_save_alert.OutlinePixel = 2
        Me.btn_save_alert.OverlapOptimize = True
        Me.btn_save_alert.RepeatInterval = 200
        Me.btn_save_alert.RepeatIntervalAccelerate = Nothing
        Me.btn_save_alert.RoundSize = 10
        Me.btn_save_alert.SafeInterval = 200
        Me.btn_save_alert.Size = New System.Drawing.Size(75, 65)
        Me.btn_save_alert.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_save_alert.TabIndex = 134
        Me.btn_save_alert.Text = Nothing
        Me.btn_save_alert.TextColor = System.Drawing.Color.White
        Me.btn_save_alert.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_save_alert.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_save_alert.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_save_alert.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_back4
        '
        Me.btn_back4.BackGround = Nothing
        Me.btn_back4.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_back4.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_back4.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_back4.ButtonImageAutoSize = True
        Me.btn_back4.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_back4.ButtonText = ""
        Me.btn_back4.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_back4.GroupID = 0
        Me.btn_back4.ImageDisable = Nothing
        Me.btn_back4.ImageDown = CType(resources.GetObject("btn_back4.ImageDown"), System.Drawing.Image)
        Me.btn_back4.ImageUp = CType(resources.GetObject("btn_back4.ImageUp"), System.Drawing.Image)
        Me.btn_back4.Location = New System.Drawing.Point(700, 408)
        Me.btn_back4.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_back4.Name = "btn_back4"
        Me.btn_back4.NestedClickEventPrevent = False
        Me.btn_back4.OutlinePixel = 2
        Me.btn_back4.OverlapOptimize = True
        Me.btn_back4.RepeatInterval = 200
        Me.btn_back4.RepeatIntervalAccelerate = Nothing
        Me.btn_back4.RoundSize = 10
        Me.btn_back4.SafeInterval = 200
        Me.btn_back4.Size = New System.Drawing.Size(93, 65)
        Me.btn_back4.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_back4.TabIndex = 133
        Me.btn_back4.Text = Nothing
        Me.btn_back4.TextColor = System.Drawing.Color.White
        Me.btn_back4.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_back4.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_back4.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_back4.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'radio_ReStart_N
        '
        Me.radio_ReStart_N.BackGround = Me.inner_SetAlert
        Me.radio_ReStart_N.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_ReStart_N.Checked = True
        Me.radio_ReStart_N.GroupID = 17
        Me.radio_ReStart_N.ImageCheckRadioButton = Nothing
        Me.radio_ReStart_N.ImageUnCheckRadioButton = Nothing
        Me.radio_ReStart_N.Location = New System.Drawing.Point(736, 211)
        Me.radio_ReStart_N.Name = "radio_ReStart_N"
        Me.radio_ReStart_N.OutputOnly = False
        Me.radio_ReStart_N.OverlapOptimize = True
        Me.radio_ReStart_N.RadioBackColor = System.Drawing.Color.White
        Me.radio_ReStart_N.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_ReStart_N.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_ReStart_N.RadioSymbolSize = 18
        Me.radio_ReStart_N.Shadow = False
        Me.radio_ReStart_N.Size = New System.Drawing.Size(52, 23)
        Me.radio_ReStart_N.TabIndex = 132
        Me.radio_ReStart_N.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_ReStart_N.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_ReStart_N.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_ReStart_Y
        '
        Me.radio_ReStart_Y.BackGround = Me.inner_SetAlert
        Me.radio_ReStart_Y.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_ReStart_Y.Checked = False
        Me.radio_ReStart_Y.GroupID = 17
        Me.radio_ReStart_Y.ImageCheckRadioButton = Nothing
        Me.radio_ReStart_Y.ImageUnCheckRadioButton = Nothing
        Me.radio_ReStart_Y.Location = New System.Drawing.Point(675, 211)
        Me.radio_ReStart_Y.Name = "radio_ReStart_Y"
        Me.radio_ReStart_Y.OutputOnly = False
        Me.radio_ReStart_Y.OverlapOptimize = True
        Me.radio_ReStart_Y.RadioBackColor = System.Drawing.Color.White
        Me.radio_ReStart_Y.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_ReStart_Y.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_ReStart_Y.RadioSymbolSize = 18
        Me.radio_ReStart_Y.Shadow = False
        Me.radio_ReStart_Y.Size = New System.Drawing.Size(52, 23)
        Me.radio_ReStart_Y.TabIndex = 131
        Me.radio_ReStart_Y.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_ReStart_Y.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_ReStart_Y.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_FluxWarning_N
        '
        Me.radio_FluxWarning_N.BackGround = Me.inner_SetAlert
        Me.radio_FluxWarning_N.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_FluxWarning_N.Checked = True
        Me.radio_FluxWarning_N.GroupID = 16
        Me.radio_FluxWarning_N.ImageCheckRadioButton = Nothing
        Me.radio_FluxWarning_N.ImageUnCheckRadioButton = Nothing
        Me.radio_FluxWarning_N.Location = New System.Drawing.Point(474, 211)
        Me.radio_FluxWarning_N.Name = "radio_FluxWarning_N"
        Me.radio_FluxWarning_N.OutputOnly = False
        Me.radio_FluxWarning_N.OverlapOptimize = True
        Me.radio_FluxWarning_N.RadioBackColor = System.Drawing.Color.White
        Me.radio_FluxWarning_N.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_FluxWarning_N.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_FluxWarning_N.RadioSymbolSize = 18
        Me.radio_FluxWarning_N.Shadow = False
        Me.radio_FluxWarning_N.Size = New System.Drawing.Size(52, 23)
        Me.radio_FluxWarning_N.TabIndex = 130
        Me.radio_FluxWarning_N.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_FluxWarning_N.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_FluxWarning_N.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_FluxWarning_Y
        '
        Me.radio_FluxWarning_Y.BackGround = Me.inner_SetAlert
        Me.radio_FluxWarning_Y.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_FluxWarning_Y.Checked = False
        Me.radio_FluxWarning_Y.GroupID = 16
        Me.radio_FluxWarning_Y.ImageCheckRadioButton = Nothing
        Me.radio_FluxWarning_Y.ImageUnCheckRadioButton = Nothing
        Me.radio_FluxWarning_Y.Location = New System.Drawing.Point(413, 211)
        Me.radio_FluxWarning_Y.Name = "radio_FluxWarning_Y"
        Me.radio_FluxWarning_Y.OutputOnly = False
        Me.radio_FluxWarning_Y.OverlapOptimize = True
        Me.radio_FluxWarning_Y.RadioBackColor = System.Drawing.Color.White
        Me.radio_FluxWarning_Y.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_FluxWarning_Y.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_FluxWarning_Y.RadioSymbolSize = 18
        Me.radio_FluxWarning_Y.Shadow = False
        Me.radio_FluxWarning_Y.Size = New System.Drawing.Size(52, 23)
        Me.radio_FluxWarning_Y.TabIndex = 129
        Me.radio_FluxWarning_Y.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_FluxWarning_Y.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_FluxWarning_Y.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_LowWaterWarning_N
        '
        Me.radio_LowWaterWarning_N.BackGround = Me.inner_SetAlert
        Me.radio_LowWaterWarning_N.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_LowWaterWarning_N.Checked = True
        Me.radio_LowWaterWarning_N.GroupID = 15
        Me.radio_LowWaterWarning_N.ImageCheckRadioButton = Nothing
        Me.radio_LowWaterWarning_N.ImageUnCheckRadioButton = Nothing
        Me.radio_LowWaterWarning_N.Location = New System.Drawing.Point(209, 211)
        Me.radio_LowWaterWarning_N.Name = "radio_LowWaterWarning_N"
        Me.radio_LowWaterWarning_N.OutputOnly = False
        Me.radio_LowWaterWarning_N.OverlapOptimize = True
        Me.radio_LowWaterWarning_N.RadioBackColor = System.Drawing.Color.White
        Me.radio_LowWaterWarning_N.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_LowWaterWarning_N.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_LowWaterWarning_N.RadioSymbolSize = 18
        Me.radio_LowWaterWarning_N.Shadow = False
        Me.radio_LowWaterWarning_N.Size = New System.Drawing.Size(52, 23)
        Me.radio_LowWaterWarning_N.TabIndex = 128
        Me.radio_LowWaterWarning_N.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_LowWaterWarning_N.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_LowWaterWarning_N.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_LowWaterWarning_Y
        '
        Me.radio_LowWaterWarning_Y.BackGround = Me.inner_SetAlert
        Me.radio_LowWaterWarning_Y.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_LowWaterWarning_Y.Checked = False
        Me.radio_LowWaterWarning_Y.GroupID = 15
        Me.radio_LowWaterWarning_Y.ImageCheckRadioButton = Nothing
        Me.radio_LowWaterWarning_Y.ImageUnCheckRadioButton = Nothing
        Me.radio_LowWaterWarning_Y.Location = New System.Drawing.Point(148, 211)
        Me.radio_LowWaterWarning_Y.Name = "radio_LowWaterWarning_Y"
        Me.radio_LowWaterWarning_Y.OutputOnly = False
        Me.radio_LowWaterWarning_Y.OverlapOptimize = True
        Me.radio_LowWaterWarning_Y.RadioBackColor = System.Drawing.Color.White
        Me.radio_LowWaterWarning_Y.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_LowWaterWarning_Y.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_LowWaterWarning_Y.RadioSymbolSize = 18
        Me.radio_LowWaterWarning_Y.Shadow = False
        Me.radio_LowWaterWarning_Y.Size = New System.Drawing.Size(52, 23)
        Me.radio_LowWaterWarning_Y.TabIndex = 127
        Me.radio_LowWaterWarning_Y.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_LowWaterWarning_Y.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_LowWaterWarning_Y.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_phValue_distinction_N
        '
        Me.radio_phValue_distinction_N.BackGround = Me.inner_SetAlert
        Me.radio_phValue_distinction_N.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_phValue_distinction_N.Checked = True
        Me.radio_phValue_distinction_N.GroupID = 14
        Me.radio_phValue_distinction_N.ImageCheckRadioButton = Nothing
        Me.radio_phValue_distinction_N.ImageUnCheckRadioButton = Nothing
        Me.radio_phValue_distinction_N.Location = New System.Drawing.Point(736, 47)
        Me.radio_phValue_distinction_N.Name = "radio_phValue_distinction_N"
        Me.radio_phValue_distinction_N.OutputOnly = False
        Me.radio_phValue_distinction_N.OverlapOptimize = True
        Me.radio_phValue_distinction_N.RadioBackColor = System.Drawing.Color.White
        Me.radio_phValue_distinction_N.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_phValue_distinction_N.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_phValue_distinction_N.RadioSymbolSize = 18
        Me.radio_phValue_distinction_N.Shadow = False
        Me.radio_phValue_distinction_N.Size = New System.Drawing.Size(52, 23)
        Me.radio_phValue_distinction_N.TabIndex = 126
        Me.radio_phValue_distinction_N.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_phValue_distinction_N.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_phValue_distinction_N.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_phValue_distinction_Y
        '
        Me.radio_phValue_distinction_Y.BackGround = Me.inner_SetAlert
        Me.radio_phValue_distinction_Y.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_phValue_distinction_Y.Checked = False
        Me.radio_phValue_distinction_Y.GroupID = 14
        Me.radio_phValue_distinction_Y.ImageCheckRadioButton = Nothing
        Me.radio_phValue_distinction_Y.ImageUnCheckRadioButton = Nothing
        Me.radio_phValue_distinction_Y.Location = New System.Drawing.Point(675, 47)
        Me.radio_phValue_distinction_Y.Name = "radio_phValue_distinction_Y"
        Me.radio_phValue_distinction_Y.OutputOnly = False
        Me.radio_phValue_distinction_Y.OverlapOptimize = True
        Me.radio_phValue_distinction_Y.RadioBackColor = System.Drawing.Color.White
        Me.radio_phValue_distinction_Y.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_phValue_distinction_Y.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_phValue_distinction_Y.RadioSymbolSize = 18
        Me.radio_phValue_distinction_Y.Shadow = False
        Me.radio_phValue_distinction_Y.Size = New System.Drawing.Size(52, 23)
        Me.radio_phValue_distinction_Y.TabIndex = 125
        Me.radio_phValue_distinction_Y.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_phValue_distinction_Y.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_phValue_distinction_Y.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_pHWarning_N
        '
        Me.radio_pHWarning_N.BackGround = Me.inner_SetAlert
        Me.radio_pHWarning_N.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_pHWarning_N.Checked = True
        Me.radio_pHWarning_N.GroupID = 13
        Me.radio_pHWarning_N.ImageCheckRadioButton = Nothing
        Me.radio_pHWarning_N.ImageUnCheckRadioButton = Nothing
        Me.radio_pHWarning_N.Location = New System.Drawing.Point(474, 47)
        Me.radio_pHWarning_N.Name = "radio_pHWarning_N"
        Me.radio_pHWarning_N.OutputOnly = False
        Me.radio_pHWarning_N.OverlapOptimize = True
        Me.radio_pHWarning_N.RadioBackColor = System.Drawing.Color.White
        Me.radio_pHWarning_N.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_pHWarning_N.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_pHWarning_N.RadioSymbolSize = 18
        Me.radio_pHWarning_N.Shadow = False
        Me.radio_pHWarning_N.Size = New System.Drawing.Size(52, 23)
        Me.radio_pHWarning_N.TabIndex = 124
        Me.radio_pHWarning_N.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_pHWarning_N.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_pHWarning_N.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_pHWarning_Y
        '
        Me.radio_pHWarning_Y.BackGround = Me.inner_SetAlert
        Me.radio_pHWarning_Y.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_pHWarning_Y.Checked = False
        Me.radio_pHWarning_Y.GroupID = 13
        Me.radio_pHWarning_Y.ImageCheckRadioButton = Nothing
        Me.radio_pHWarning_Y.ImageUnCheckRadioButton = Nothing
        Me.radio_pHWarning_Y.Location = New System.Drawing.Point(413, 47)
        Me.radio_pHWarning_Y.Name = "radio_pHWarning_Y"
        Me.radio_pHWarning_Y.OutputOnly = False
        Me.radio_pHWarning_Y.OverlapOptimize = True
        Me.radio_pHWarning_Y.RadioBackColor = System.Drawing.Color.White
        Me.radio_pHWarning_Y.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_pHWarning_Y.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_pHWarning_Y.RadioSymbolSize = 18
        Me.radio_pHWarning_Y.Shadow = False
        Me.radio_pHWarning_Y.Size = New System.Drawing.Size(52, 23)
        Me.radio_pHWarning_Y.TabIndex = 123
        Me.radio_pHWarning_Y.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_pHWarning_Y.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_pHWarning_Y.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_ECWarning_N
        '
        Me.radio_ECWarning_N.BackGround = Me.inner_SetAlert
        Me.radio_ECWarning_N.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_ECWarning_N.Checked = True
        Me.radio_ECWarning_N.GroupID = 12
        Me.radio_ECWarning_N.ImageCheckRadioButton = Nothing
        Me.radio_ECWarning_N.ImageUnCheckRadioButton = Nothing
        Me.radio_ECWarning_N.Location = New System.Drawing.Point(209, 47)
        Me.radio_ECWarning_N.Name = "radio_ECWarning_N"
        Me.radio_ECWarning_N.OutputOnly = False
        Me.radio_ECWarning_N.OverlapOptimize = True
        Me.radio_ECWarning_N.RadioBackColor = System.Drawing.Color.White
        Me.radio_ECWarning_N.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_ECWarning_N.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_ECWarning_N.RadioSymbolSize = 18
        Me.radio_ECWarning_N.Shadow = False
        Me.radio_ECWarning_N.Size = New System.Drawing.Size(52, 23)
        Me.radio_ECWarning_N.TabIndex = 122
        Me.radio_ECWarning_N.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_ECWarning_N.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_ECWarning_N.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_ECWarning_Y
        '
        Me.radio_ECWarning_Y.BackGround = Me.inner_SetAlert
        Me.radio_ECWarning_Y.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_ECWarning_Y.Checked = False
        Me.radio_ECWarning_Y.GroupID = 12
        Me.radio_ECWarning_Y.ImageCheckRadioButton = Nothing
        Me.radio_ECWarning_Y.ImageUnCheckRadioButton = Nothing
        Me.radio_ECWarning_Y.Location = New System.Drawing.Point(148, 47)
        Me.radio_ECWarning_Y.Name = "radio_ECWarning_Y"
        Me.radio_ECWarning_Y.OutputOnly = False
        Me.radio_ECWarning_Y.OverlapOptimize = True
        Me.radio_ECWarning_Y.RadioBackColor = System.Drawing.Color.White
        Me.radio_ECWarning_Y.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_ECWarning_Y.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_ECWarning_Y.RadioSymbolSize = 18
        Me.radio_ECWarning_Y.Shadow = False
        Me.radio_ECWarning_Y.Size = New System.Drawing.Size(52, 23)
        Me.radio_ECWarning_Y.TabIndex = 121
        Me.radio_ECWarning_Y.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_ECWarning_Y.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_ECWarning_Y.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'ud_Restart_Count
        '
        Me.ud_Restart_Count.BackGround = Nothing
        Me.ud_Restart_Count.BackGroundColor = System.Drawing.Color.Black
        Me.ud_Restart_Count.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_Restart_Count.BorderStyle = SmartX.SmartUpDown.BORDERSTYLES.FixedSingle
        '
        '
        '
        Me.ud_Restart_Count.ButtonDown.BackGround = Nothing
        Me.ud_Restart_Count.ButtonDown.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_Restart_Count.ButtonDown.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_Restart_Count.ButtonDown.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_Restart_Count.ButtonDown.ButtonImageAutoSize = False
        Me.ud_Restart_Count.ButtonDown.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_Restart_Count.ButtonDown.ButtonText = ""
        Me.ud_Restart_Count.ButtonDown.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_Restart_Count.ButtonDown.GroupID = 0
        Me.ud_Restart_Count.ButtonDown.ImageDisable = Nothing
        Me.ud_Restart_Count.ButtonDown.ImageDown = CType(resources.GetObject("resource.ImageDown22"), System.Drawing.Image)
        Me.ud_Restart_Count.ButtonDown.ImageUp = CType(resources.GetObject("resource.ImageUp22"), System.Drawing.Image)
        Me.ud_Restart_Count.ButtonDown.Location = New System.Drawing.Point(78, 2)
        Me.ud_Restart_Count.ButtonDown.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_Restart_Count.ButtonDown.Name = "SmartUpDown_m_butDown"
        Me.ud_Restart_Count.ButtonDown.NestedClickEventPrevent = False
        Me.ud_Restart_Count.ButtonDown.OutlinePixel = 1
        Me.ud_Restart_Count.ButtonDown.OverlapOptimize = True
        Me.ud_Restart_Count.ButtonDown.RepeatInterval = 100
        Me.ud_Restart_Count.ButtonDown.RepeatIntervalAccelerate = Nothing
        Me.ud_Restart_Count.ButtonDown.RoundSize = 10
        Me.ud_Restart_Count.ButtonDown.SafeInterval = 100
        Me.ud_Restart_Count.ButtonDown.Size = New System.Drawing.Size(30, 27)
        Me.ud_Restart_Count.ButtonDown.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_Restart_Count.ButtonDown.TabIndex = 0
        Me.ud_Restart_Count.ButtonDown.Text = Nothing
        Me.ud_Restart_Count.ButtonDown.TextColor = System.Drawing.Color.White
        Me.ud_Restart_Count.ButtonDown.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_Restart_Count.ButtonDown.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_Restart_Count.ButtonDown.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_Restart_Count.ButtonDown.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        '
        '
        Me.ud_Restart_Count.ButtonUp.BackGround = Nothing
        Me.ud_Restart_Count.ButtonUp.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_Restart_Count.ButtonUp.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_Restart_Count.ButtonUp.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_Restart_Count.ButtonUp.ButtonImageAutoSize = False
        Me.ud_Restart_Count.ButtonUp.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_Restart_Count.ButtonUp.ButtonText = ""
        Me.ud_Restart_Count.ButtonUp.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_Restart_Count.ButtonUp.GroupID = 0
        Me.ud_Restart_Count.ButtonUp.ImageDisable = Nothing
        Me.ud_Restart_Count.ButtonUp.ImageDown = CType(resources.GetObject("resource.ImageDown23"), System.Drawing.Image)
        Me.ud_Restart_Count.ButtonUp.ImageUp = CType(resources.GetObject("resource.ImageUp23"), System.Drawing.Image)
        Me.ud_Restart_Count.ButtonUp.Location = New System.Drawing.Point(46, 2)
        Me.ud_Restart_Count.ButtonUp.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_Restart_Count.ButtonUp.Name = "SmartUpDown_m_butUp"
        Me.ud_Restart_Count.ButtonUp.NestedClickEventPrevent = False
        Me.ud_Restart_Count.ButtonUp.OutlinePixel = 1
        Me.ud_Restart_Count.ButtonUp.OverlapOptimize = True
        Me.ud_Restart_Count.ButtonUp.RepeatInterval = 100
        Me.ud_Restart_Count.ButtonUp.RepeatIntervalAccelerate = Nothing
        Me.ud_Restart_Count.ButtonUp.RoundSize = 10
        Me.ud_Restart_Count.ButtonUp.SafeInterval = 100
        Me.ud_Restart_Count.ButtonUp.Size = New System.Drawing.Size(30, 27)
        Me.ud_Restart_Count.ButtonUp.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_Restart_Count.ButtonUp.TabIndex = 1
        Me.ud_Restart_Count.ButtonUp.Text = Nothing
        Me.ud_Restart_Count.ButtonUp.TextColor = System.Drawing.Color.White
        Me.ud_Restart_Count.ButtonUp.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_Restart_Count.ButtonUp.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_Restart_Count.ButtonUp.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_Restart_Count.ButtonUp.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        Me.ud_Restart_Count.DataSource = Nothing
        Me.ud_Restart_Count.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.ud_Restart_Count.FormatString = "0"
        Me.ud_Restart_Count.Increment = New Decimal(New Integer() {1, 0, 0, 0})
        Me.ud_Restart_Count.LayoutStyle = SmartX.SmartUpDown.LAYOUTSTYPES.CUSTOM
        Me.ud_Restart_Count.Location = New System.Drawing.Point(604, 278)
        Me.ud_Restart_Count.Maximum = New Decimal(New Integer() {5, 0, 0, 0})
        Me.ud_Restart_Count.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.ud_Restart_Count.Name = "ud_Restart_Count"
        Me.ud_Restart_Count.OverlapOptimize = True
        Me.ud_Restart_Count.RepeatInterval = 100
        Me.ud_Restart_Count.RepeatIntervalAccelerate = Nothing
        Me.ud_Restart_Count.SafeInterval = 100
        Me.ud_Restart_Count.SelectItemIndex = 0
        Me.ud_Restart_Count.Size = New System.Drawing.Size(110, 29)
        Me.ud_Restart_Count.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_Restart_Count.TabIndex = 120
        Me.ud_Restart_Count.Text = "0"
        Me.ud_Restart_Count.TextColor = System.Drawing.Color.Gold
        Me.ud_Restart_Count.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_Restart_Count.TextHAlign = SmartX.SmartUpDown.TextHorAlign.Right
        Me.ud_Restart_Count.TextHeight = 27
        Me.ud_Restart_Count.TextLabelBoundaryLine = True
        Me.ud_Restart_Count.TextLocation = New System.Drawing.Point(0, 0)
        Me.ud_Restart_Count.TextVAlign = SmartX.SmartUpDown.TextVerAlign.Middle
        Me.ud_Restart_Count.TextWidth = 43
        Me.ud_Restart_Count.Units = ""
        Me.ud_Restart_Count.UpDownButtonSize = 30
        Me.ud_Restart_Count.Value = New Decimal(New Integer() {1, 0, 0, 0})
        Me.ud_Restart_Count.ValueItems = Nothing
        '
        'ud_Restart_Time
        '
        Me.ud_Restart_Time.BackGround = Nothing
        Me.ud_Restart_Time.BackGroundColor = System.Drawing.Color.Black
        Me.ud_Restart_Time.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_Restart_Time.BorderStyle = SmartX.SmartUpDown.BORDERSTYLES.FixedSingle
        '
        '
        '
        Me.ud_Restart_Time.ButtonDown.BackGround = Nothing
        Me.ud_Restart_Time.ButtonDown.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_Restart_Time.ButtonDown.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_Restart_Time.ButtonDown.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_Restart_Time.ButtonDown.ButtonImageAutoSize = False
        Me.ud_Restart_Time.ButtonDown.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_Restart_Time.ButtonDown.ButtonText = ""
        Me.ud_Restart_Time.ButtonDown.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_Restart_Time.ButtonDown.GroupID = 0
        Me.ud_Restart_Time.ButtonDown.ImageDisable = Nothing
        Me.ud_Restart_Time.ButtonDown.ImageDown = CType(resources.GetObject("resource.ImageDown24"), System.Drawing.Image)
        Me.ud_Restart_Time.ButtonDown.ImageUp = CType(resources.GetObject("resource.ImageUp24"), System.Drawing.Image)
        Me.ud_Restart_Time.ButtonDown.Location = New System.Drawing.Point(78, 2)
        Me.ud_Restart_Time.ButtonDown.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_Restart_Time.ButtonDown.Name = "SmartUpDown_m_butDown"
        Me.ud_Restart_Time.ButtonDown.NestedClickEventPrevent = False
        Me.ud_Restart_Time.ButtonDown.OutlinePixel = 1
        Me.ud_Restart_Time.ButtonDown.OverlapOptimize = True
        Me.ud_Restart_Time.ButtonDown.RepeatInterval = 100
        Me.ud_Restart_Time.ButtonDown.RepeatIntervalAccelerate = Nothing
        Me.ud_Restart_Time.ButtonDown.RoundSize = 10
        Me.ud_Restart_Time.ButtonDown.SafeInterval = 100
        Me.ud_Restart_Time.ButtonDown.Size = New System.Drawing.Size(30, 27)
        Me.ud_Restart_Time.ButtonDown.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_Restart_Time.ButtonDown.TabIndex = 0
        Me.ud_Restart_Time.ButtonDown.Text = Nothing
        Me.ud_Restart_Time.ButtonDown.TextColor = System.Drawing.Color.White
        Me.ud_Restart_Time.ButtonDown.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_Restart_Time.ButtonDown.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_Restart_Time.ButtonDown.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_Restart_Time.ButtonDown.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        '
        '
        Me.ud_Restart_Time.ButtonUp.BackGround = Nothing
        Me.ud_Restart_Time.ButtonUp.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_Restart_Time.ButtonUp.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_Restart_Time.ButtonUp.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_Restart_Time.ButtonUp.ButtonImageAutoSize = False
        Me.ud_Restart_Time.ButtonUp.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_Restart_Time.ButtonUp.ButtonText = ""
        Me.ud_Restart_Time.ButtonUp.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_Restart_Time.ButtonUp.GroupID = 0
        Me.ud_Restart_Time.ButtonUp.ImageDisable = Nothing
        Me.ud_Restart_Time.ButtonUp.ImageDown = CType(resources.GetObject("resource.ImageDown25"), System.Drawing.Image)
        Me.ud_Restart_Time.ButtonUp.ImageUp = CType(resources.GetObject("resource.ImageUp25"), System.Drawing.Image)
        Me.ud_Restart_Time.ButtonUp.Location = New System.Drawing.Point(46, 2)
        Me.ud_Restart_Time.ButtonUp.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_Restart_Time.ButtonUp.Name = "SmartUpDown_m_butUp"
        Me.ud_Restart_Time.ButtonUp.NestedClickEventPrevent = False
        Me.ud_Restart_Time.ButtonUp.OutlinePixel = 1
        Me.ud_Restart_Time.ButtonUp.OverlapOptimize = True
        Me.ud_Restart_Time.ButtonUp.RepeatInterval = 100
        Me.ud_Restart_Time.ButtonUp.RepeatIntervalAccelerate = Nothing
        Me.ud_Restart_Time.ButtonUp.RoundSize = 10
        Me.ud_Restart_Time.ButtonUp.SafeInterval = 100
        Me.ud_Restart_Time.ButtonUp.Size = New System.Drawing.Size(30, 27)
        Me.ud_Restart_Time.ButtonUp.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_Restart_Time.ButtonUp.TabIndex = 1
        Me.ud_Restart_Time.ButtonUp.Text = Nothing
        Me.ud_Restart_Time.ButtonUp.TextColor = System.Drawing.Color.White
        Me.ud_Restart_Time.ButtonUp.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_Restart_Time.ButtonUp.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_Restart_Time.ButtonUp.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_Restart_Time.ButtonUp.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        Me.ud_Restart_Time.DataSource = Nothing
        Me.ud_Restart_Time.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.ud_Restart_Time.FormatString = "0"
        Me.ud_Restart_Time.Increment = New Decimal(New Integer() {1, 0, 0, 0})
        Me.ud_Restart_Time.LayoutStyle = SmartX.SmartUpDown.LAYOUTSTYPES.CUSTOM
        Me.ud_Restart_Time.Location = New System.Drawing.Point(604, 240)
        Me.ud_Restart_Time.Maximum = New Decimal(New Integer() {20, 0, 0, 0})
        Me.ud_Restart_Time.Minimum = New Decimal(New Integer() {2, 0, 0, 0})
        Me.ud_Restart_Time.Name = "ud_Restart_Time"
        Me.ud_Restart_Time.OverlapOptimize = True
        Me.ud_Restart_Time.RepeatInterval = 100
        Me.ud_Restart_Time.RepeatIntervalAccelerate = Nothing
        Me.ud_Restart_Time.SafeInterval = 100
        Me.ud_Restart_Time.SelectItemIndex = 0
        Me.ud_Restart_Time.Size = New System.Drawing.Size(110, 29)
        Me.ud_Restart_Time.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_Restart_Time.TabIndex = 119
        Me.ud_Restart_Time.Text = "0"
        Me.ud_Restart_Time.TextColor = System.Drawing.Color.Gold
        Me.ud_Restart_Time.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_Restart_Time.TextHAlign = SmartX.SmartUpDown.TextHorAlign.Right
        Me.ud_Restart_Time.TextHeight = 27
        Me.ud_Restart_Time.TextLabelBoundaryLine = True
        Me.ud_Restart_Time.TextLocation = New System.Drawing.Point(0, 0)
        Me.ud_Restart_Time.TextVAlign = SmartX.SmartUpDown.TextVerAlign.Middle
        Me.ud_Restart_Time.TextWidth = 43
        Me.ud_Restart_Time.Units = ""
        Me.ud_Restart_Time.UpDownButtonSize = 30
        Me.ud_Restart_Time.Value = New Decimal(New Integer() {2, 0, 0, 0})
        Me.ud_Restart_Time.ValueItems = Nothing
        '
        'ud_discharge_low
        '
        Me.ud_discharge_low.BackGround = Nothing
        Me.ud_discharge_low.BackGroundColor = System.Drawing.Color.Black
        Me.ud_discharge_low.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_discharge_low.BorderStyle = SmartX.SmartUpDown.BORDERSTYLES.FixedSingle
        '
        '
        '
        Me.ud_discharge_low.ButtonDown.BackGround = Nothing
        Me.ud_discharge_low.ButtonDown.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_discharge_low.ButtonDown.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_discharge_low.ButtonDown.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_discharge_low.ButtonDown.ButtonImageAutoSize = False
        Me.ud_discharge_low.ButtonDown.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_discharge_low.ButtonDown.ButtonText = ""
        Me.ud_discharge_low.ButtonDown.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_discharge_low.ButtonDown.GroupID = 0
        Me.ud_discharge_low.ButtonDown.ImageDisable = Nothing
        Me.ud_discharge_low.ButtonDown.ImageDown = CType(resources.GetObject("resource.ImageDown26"), System.Drawing.Image)
        Me.ud_discharge_low.ButtonDown.ImageUp = CType(resources.GetObject("resource.ImageUp26"), System.Drawing.Image)
        Me.ud_discharge_low.ButtonDown.Location = New System.Drawing.Point(78, 2)
        Me.ud_discharge_low.ButtonDown.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_discharge_low.ButtonDown.Name = "SmartUpDown_m_butDown"
        Me.ud_discharge_low.ButtonDown.NestedClickEventPrevent = False
        Me.ud_discharge_low.ButtonDown.OutlinePixel = 1
        Me.ud_discharge_low.ButtonDown.OverlapOptimize = True
        Me.ud_discharge_low.ButtonDown.RepeatInterval = 100
        Me.ud_discharge_low.ButtonDown.RepeatIntervalAccelerate = Nothing
        Me.ud_discharge_low.ButtonDown.RoundSize = 10
        Me.ud_discharge_low.ButtonDown.SafeInterval = 100
        Me.ud_discharge_low.ButtonDown.Size = New System.Drawing.Size(30, 27)
        Me.ud_discharge_low.ButtonDown.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_discharge_low.ButtonDown.TabIndex = 0
        Me.ud_discharge_low.ButtonDown.Text = Nothing
        Me.ud_discharge_low.ButtonDown.TextColor = System.Drawing.Color.White
        Me.ud_discharge_low.ButtonDown.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_discharge_low.ButtonDown.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_discharge_low.ButtonDown.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_discharge_low.ButtonDown.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        '
        '
        Me.ud_discharge_low.ButtonUp.BackGround = Nothing
        Me.ud_discharge_low.ButtonUp.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_discharge_low.ButtonUp.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_discharge_low.ButtonUp.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_discharge_low.ButtonUp.ButtonImageAutoSize = False
        Me.ud_discharge_low.ButtonUp.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_discharge_low.ButtonUp.ButtonText = ""
        Me.ud_discharge_low.ButtonUp.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_discharge_low.ButtonUp.GroupID = 0
        Me.ud_discharge_low.ButtonUp.ImageDisable = Nothing
        Me.ud_discharge_low.ButtonUp.ImageDown = CType(resources.GetObject("resource.ImageDown27"), System.Drawing.Image)
        Me.ud_discharge_low.ButtonUp.ImageUp = CType(resources.GetObject("resource.ImageUp27"), System.Drawing.Image)
        Me.ud_discharge_low.ButtonUp.Location = New System.Drawing.Point(46, 2)
        Me.ud_discharge_low.ButtonUp.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_discharge_low.ButtonUp.Name = "SmartUpDown_m_butUp"
        Me.ud_discharge_low.ButtonUp.NestedClickEventPrevent = False
        Me.ud_discharge_low.ButtonUp.OutlinePixel = 1
        Me.ud_discharge_low.ButtonUp.OverlapOptimize = True
        Me.ud_discharge_low.ButtonUp.RepeatInterval = 100
        Me.ud_discharge_low.ButtonUp.RepeatIntervalAccelerate = Nothing
        Me.ud_discharge_low.ButtonUp.RoundSize = 10
        Me.ud_discharge_low.ButtonUp.SafeInterval = 100
        Me.ud_discharge_low.ButtonUp.Size = New System.Drawing.Size(30, 27)
        Me.ud_discharge_low.ButtonUp.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_discharge_low.ButtonUp.TabIndex = 1
        Me.ud_discharge_low.ButtonUp.Text = Nothing
        Me.ud_discharge_low.ButtonUp.TextColor = System.Drawing.Color.White
        Me.ud_discharge_low.ButtonUp.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_discharge_low.ButtonUp.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_discharge_low.ButtonUp.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_discharge_low.ButtonUp.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        Me.ud_discharge_low.DataSource = Nothing
        Me.ud_discharge_low.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.ud_discharge_low.FormatString = "0"
        Me.ud_discharge_low.Increment = New Decimal(New Integer() {10, 0, 0, 0})
        Me.ud_discharge_low.LayoutStyle = SmartX.SmartUpDown.LAYOUTSTYPES.CUSTOM
        Me.ud_discharge_low.Location = New System.Drawing.Point(330, 285)
        Me.ud_discharge_low.Maximum = New Decimal(New Integer() {120, 0, 0, 0})
        Me.ud_discharge_low.Minimum = New Decimal(New Integer() {50, 0, 0, 0})
        Me.ud_discharge_low.Name = "ud_discharge_low"
        Me.ud_discharge_low.OverlapOptimize = True
        Me.ud_discharge_low.RepeatInterval = 100
        Me.ud_discharge_low.RepeatIntervalAccelerate = Nothing
        Me.ud_discharge_low.SafeInterval = 100
        Me.ud_discharge_low.SelectItemIndex = 0
        Me.ud_discharge_low.Size = New System.Drawing.Size(110, 29)
        Me.ud_discharge_low.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_discharge_low.TabIndex = 118
        Me.ud_discharge_low.Text = "0"
        Me.ud_discharge_low.TextColor = System.Drawing.Color.Gold
        Me.ud_discharge_low.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_discharge_low.TextHAlign = SmartX.SmartUpDown.TextHorAlign.Right
        Me.ud_discharge_low.TextHeight = 27
        Me.ud_discharge_low.TextLabelBoundaryLine = True
        Me.ud_discharge_low.TextLocation = New System.Drawing.Point(0, 0)
        Me.ud_discharge_low.TextVAlign = SmartX.SmartUpDown.TextVerAlign.Middle
        Me.ud_discharge_low.TextWidth = 43
        Me.ud_discharge_low.Units = ""
        Me.ud_discharge_low.UpDownButtonSize = 30
        Me.ud_discharge_low.Value = New Decimal(New Integer() {50, 0, 0, 0})
        Me.ud_discharge_low.ValueItems = Nothing
        '
        'ud_discharge_high
        '
        Me.ud_discharge_high.BackGround = Nothing
        Me.ud_discharge_high.BackGroundColor = System.Drawing.Color.Black
        Me.ud_discharge_high.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_discharge_high.BorderStyle = SmartX.SmartUpDown.BORDERSTYLES.FixedSingle
        '
        '
        '
        Me.ud_discharge_high.ButtonDown.BackGround = Nothing
        Me.ud_discharge_high.ButtonDown.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_discharge_high.ButtonDown.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_discharge_high.ButtonDown.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_discharge_high.ButtonDown.ButtonImageAutoSize = False
        Me.ud_discharge_high.ButtonDown.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_discharge_high.ButtonDown.ButtonText = ""
        Me.ud_discharge_high.ButtonDown.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_discharge_high.ButtonDown.GroupID = 0
        Me.ud_discharge_high.ButtonDown.ImageDisable = Nothing
        Me.ud_discharge_high.ButtonDown.ImageDown = CType(resources.GetObject("resource.ImageDown28"), System.Drawing.Image)
        Me.ud_discharge_high.ButtonDown.ImageUp = CType(resources.GetObject("resource.ImageUp28"), System.Drawing.Image)
        Me.ud_discharge_high.ButtonDown.Location = New System.Drawing.Point(78, 2)
        Me.ud_discharge_high.ButtonDown.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_discharge_high.ButtonDown.Name = "SmartUpDown_m_butDown"
        Me.ud_discharge_high.ButtonDown.NestedClickEventPrevent = False
        Me.ud_discharge_high.ButtonDown.OutlinePixel = 1
        Me.ud_discharge_high.ButtonDown.OverlapOptimize = True
        Me.ud_discharge_high.ButtonDown.RepeatInterval = 100
        Me.ud_discharge_high.ButtonDown.RepeatIntervalAccelerate = Nothing
        Me.ud_discharge_high.ButtonDown.RoundSize = 10
        Me.ud_discharge_high.ButtonDown.SafeInterval = 100
        Me.ud_discharge_high.ButtonDown.Size = New System.Drawing.Size(30, 27)
        Me.ud_discharge_high.ButtonDown.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_discharge_high.ButtonDown.TabIndex = 0
        Me.ud_discharge_high.ButtonDown.Text = Nothing
        Me.ud_discharge_high.ButtonDown.TextColor = System.Drawing.Color.White
        Me.ud_discharge_high.ButtonDown.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_discharge_high.ButtonDown.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_discharge_high.ButtonDown.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_discharge_high.ButtonDown.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        '
        '
        Me.ud_discharge_high.ButtonUp.BackGround = Nothing
        Me.ud_discharge_high.ButtonUp.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_discharge_high.ButtonUp.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_discharge_high.ButtonUp.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_discharge_high.ButtonUp.ButtonImageAutoSize = False
        Me.ud_discharge_high.ButtonUp.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_discharge_high.ButtonUp.ButtonText = ""
        Me.ud_discharge_high.ButtonUp.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_discharge_high.ButtonUp.GroupID = 0
        Me.ud_discharge_high.ButtonUp.ImageDisable = Nothing
        Me.ud_discharge_high.ButtonUp.ImageDown = CType(resources.GetObject("resource.ImageDown29"), System.Drawing.Image)
        Me.ud_discharge_high.ButtonUp.ImageUp = CType(resources.GetObject("resource.ImageUp29"), System.Drawing.Image)
        Me.ud_discharge_high.ButtonUp.Location = New System.Drawing.Point(46, 2)
        Me.ud_discharge_high.ButtonUp.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_discharge_high.ButtonUp.Name = "SmartUpDown_m_butUp"
        Me.ud_discharge_high.ButtonUp.NestedClickEventPrevent = False
        Me.ud_discharge_high.ButtonUp.OutlinePixel = 1
        Me.ud_discharge_high.ButtonUp.OverlapOptimize = True
        Me.ud_discharge_high.ButtonUp.RepeatInterval = 100
        Me.ud_discharge_high.ButtonUp.RepeatIntervalAccelerate = Nothing
        Me.ud_discharge_high.ButtonUp.RoundSize = 10
        Me.ud_discharge_high.ButtonUp.SafeInterval = 100
        Me.ud_discharge_high.ButtonUp.Size = New System.Drawing.Size(30, 27)
        Me.ud_discharge_high.ButtonUp.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_discharge_high.ButtonUp.TabIndex = 1
        Me.ud_discharge_high.ButtonUp.Text = Nothing
        Me.ud_discharge_high.ButtonUp.TextColor = System.Drawing.Color.White
        Me.ud_discharge_high.ButtonUp.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_discharge_high.ButtonUp.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_discharge_high.ButtonUp.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_discharge_high.ButtonUp.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        Me.ud_discharge_high.DataSource = Nothing
        Me.ud_discharge_high.Font = New System.Drawing.Font("Arial", 15.0!, System.Drawing.FontStyle.Bold)
        Me.ud_discharge_high.FormatString = "0"
        Me.ud_discharge_high.Increment = New Decimal(New Integer() {10, 0, 0, 0})
        Me.ud_discharge_high.LayoutStyle = SmartX.SmartUpDown.LAYOUTSTYPES.CUSTOM
        Me.ud_discharge_high.Location = New System.Drawing.Point(330, 247)
        Me.ud_discharge_high.Maximum = New Decimal(New Integer() {300, 0, 0, 0})
        Me.ud_discharge_high.Minimum = New Decimal(New Integer() {130, 0, 0, 0})
        Me.ud_discharge_high.Name = "ud_discharge_high"
        Me.ud_discharge_high.OverlapOptimize = True
        Me.ud_discharge_high.RepeatInterval = 100
        Me.ud_discharge_high.RepeatIntervalAccelerate = Nothing
        Me.ud_discharge_high.SafeInterval = 100
        Me.ud_discharge_high.SelectItemIndex = 0
        Me.ud_discharge_high.Size = New System.Drawing.Size(110, 29)
        Me.ud_discharge_high.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_discharge_high.TabIndex = 117
        Me.ud_discharge_high.Text = "0"
        Me.ud_discharge_high.TextColor = System.Drawing.Color.Gold
        Me.ud_discharge_high.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_discharge_high.TextHAlign = SmartX.SmartUpDown.TextHorAlign.Right
        Me.ud_discharge_high.TextHeight = 27
        Me.ud_discharge_high.TextLabelBoundaryLine = True
        Me.ud_discharge_high.TextLocation = New System.Drawing.Point(0, 0)
        Me.ud_discharge_high.TextVAlign = SmartX.SmartUpDown.TextVerAlign.Middle
        Me.ud_discharge_high.TextWidth = 43
        Me.ud_discharge_high.Units = ""
        Me.ud_discharge_high.UpDownButtonSize = 30
        Me.ud_discharge_high.Value = New Decimal(New Integer() {130, 0, 0, 0})
        Me.ud_discharge_high.ValueItems = Nothing
        '
        'ud_phValue_distinction
        '
        Me.ud_phValue_distinction.BackGround = Nothing
        Me.ud_phValue_distinction.BackGroundColor = System.Drawing.Color.Black
        Me.ud_phValue_distinction.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_phValue_distinction.BorderStyle = SmartX.SmartUpDown.BORDERSTYLES.FixedSingle
        '
        '
        '
        Me.ud_phValue_distinction.ButtonDown.BackGround = Nothing
        Me.ud_phValue_distinction.ButtonDown.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_phValue_distinction.ButtonDown.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_phValue_distinction.ButtonDown.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_phValue_distinction.ButtonDown.ButtonImageAutoSize = False
        Me.ud_phValue_distinction.ButtonDown.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_phValue_distinction.ButtonDown.ButtonText = ""
        Me.ud_phValue_distinction.ButtonDown.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_phValue_distinction.ButtonDown.GroupID = 0
        Me.ud_phValue_distinction.ButtonDown.ImageDisable = Nothing
        Me.ud_phValue_distinction.ButtonDown.ImageDown = CType(resources.GetObject("resource.ImageDown30"), System.Drawing.Image)
        Me.ud_phValue_distinction.ButtonDown.ImageUp = CType(resources.GetObject("resource.ImageUp30"), System.Drawing.Image)
        Me.ud_phValue_distinction.ButtonDown.Location = New System.Drawing.Point(78, 2)
        Me.ud_phValue_distinction.ButtonDown.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_phValue_distinction.ButtonDown.Name = "SmartUpDown_m_butDown"
        Me.ud_phValue_distinction.ButtonDown.NestedClickEventPrevent = False
        Me.ud_phValue_distinction.ButtonDown.OutlinePixel = 1
        Me.ud_phValue_distinction.ButtonDown.OverlapOptimize = True
        Me.ud_phValue_distinction.ButtonDown.RepeatInterval = 100
        Me.ud_phValue_distinction.ButtonDown.RepeatIntervalAccelerate = Nothing
        Me.ud_phValue_distinction.ButtonDown.RoundSize = 10
        Me.ud_phValue_distinction.ButtonDown.SafeInterval = 100
        Me.ud_phValue_distinction.ButtonDown.Size = New System.Drawing.Size(30, 27)
        Me.ud_phValue_distinction.ButtonDown.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_phValue_distinction.ButtonDown.TabIndex = 0
        Me.ud_phValue_distinction.ButtonDown.Text = Nothing
        Me.ud_phValue_distinction.ButtonDown.TextColor = System.Drawing.Color.White
        Me.ud_phValue_distinction.ButtonDown.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_phValue_distinction.ButtonDown.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_phValue_distinction.ButtonDown.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_phValue_distinction.ButtonDown.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        '
        '
        Me.ud_phValue_distinction.ButtonUp.BackGround = Nothing
        Me.ud_phValue_distinction.ButtonUp.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_phValue_distinction.ButtonUp.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_phValue_distinction.ButtonUp.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_phValue_distinction.ButtonUp.ButtonImageAutoSize = False
        Me.ud_phValue_distinction.ButtonUp.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_phValue_distinction.ButtonUp.ButtonText = ""
        Me.ud_phValue_distinction.ButtonUp.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_phValue_distinction.ButtonUp.GroupID = 0
        Me.ud_phValue_distinction.ButtonUp.ImageDisable = Nothing
        Me.ud_phValue_distinction.ButtonUp.ImageDown = CType(resources.GetObject("resource.ImageDown31"), System.Drawing.Image)
        Me.ud_phValue_distinction.ButtonUp.ImageUp = CType(resources.GetObject("resource.ImageUp31"), System.Drawing.Image)
        Me.ud_phValue_distinction.ButtonUp.Location = New System.Drawing.Point(46, 2)
        Me.ud_phValue_distinction.ButtonUp.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_phValue_distinction.ButtonUp.Name = "SmartUpDown_m_butUp"
        Me.ud_phValue_distinction.ButtonUp.NestedClickEventPrevent = False
        Me.ud_phValue_distinction.ButtonUp.OutlinePixel = 1
        Me.ud_phValue_distinction.ButtonUp.OverlapOptimize = True
        Me.ud_phValue_distinction.ButtonUp.RepeatInterval = 100
        Me.ud_phValue_distinction.ButtonUp.RepeatIntervalAccelerate = Nothing
        Me.ud_phValue_distinction.ButtonUp.RoundSize = 10
        Me.ud_phValue_distinction.ButtonUp.SafeInterval = 100
        Me.ud_phValue_distinction.ButtonUp.Size = New System.Drawing.Size(30, 27)
        Me.ud_phValue_distinction.ButtonUp.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_phValue_distinction.ButtonUp.TabIndex = 1
        Me.ud_phValue_distinction.ButtonUp.Text = Nothing
        Me.ud_phValue_distinction.ButtonUp.TextColor = System.Drawing.Color.White
        Me.ud_phValue_distinction.ButtonUp.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_phValue_distinction.ButtonUp.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_phValue_distinction.ButtonUp.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_phValue_distinction.ButtonUp.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        Me.ud_phValue_distinction.DataSource = Nothing
        Me.ud_phValue_distinction.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Bold)
        Me.ud_phValue_distinction.FormatString = ""
        Me.ud_phValue_distinction.Increment = New Decimal(New Integer() {1, 0, 0, 65536})
        Me.ud_phValue_distinction.LayoutStyle = SmartX.SmartUpDown.LAYOUTSTYPES.CUSTOM
        Me.ud_phValue_distinction.Location = New System.Drawing.Point(572, 122)
        Me.ud_phValue_distinction.Maximum = New Decimal(New Integer() {20, 0, 0, 65536})
        Me.ud_phValue_distinction.Minimum = New Decimal(New Integer() {5, 0, 0, 65536})
        Me.ud_phValue_distinction.Name = "ud_phValue_distinction"
        Me.ud_phValue_distinction.OverlapOptimize = True
        Me.ud_phValue_distinction.RepeatInterval = 100
        Me.ud_phValue_distinction.RepeatIntervalAccelerate = Nothing
        Me.ud_phValue_distinction.SafeInterval = 100
        Me.ud_phValue_distinction.SelectItemIndex = 0
        Me.ud_phValue_distinction.Size = New System.Drawing.Size(110, 29)
        Me.ud_phValue_distinction.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_phValue_distinction.TabIndex = 116
        Me.ud_phValue_distinction.Text = "0"
        Me.ud_phValue_distinction.TextColor = System.Drawing.Color.Gold
        Me.ud_phValue_distinction.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_phValue_distinction.TextHAlign = SmartX.SmartUpDown.TextHorAlign.Right
        Me.ud_phValue_distinction.TextHeight = 27
        Me.ud_phValue_distinction.TextLabelBoundaryLine = True
        Me.ud_phValue_distinction.TextLocation = New System.Drawing.Point(0, 0)
        Me.ud_phValue_distinction.TextVAlign = SmartX.SmartUpDown.TextVerAlign.Middle
        Me.ud_phValue_distinction.TextWidth = 43
        Me.ud_phValue_distinction.Units = ""
        Me.ud_phValue_distinction.UpDownButtonSize = 30
        Me.ud_phValue_distinction.Value = New Decimal(New Integer() {5, 0, 0, 65536})
        Me.ud_phValue_distinction.ValueItems = Nothing
        '
        'ud_ph_low
        '
        Me.ud_ph_low.BackGround = Nothing
        Me.ud_ph_low.BackGroundColor = System.Drawing.Color.Black
        Me.ud_ph_low.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_ph_low.BorderStyle = SmartX.SmartUpDown.BORDERSTYLES.FixedSingle
        '
        '
        '
        Me.ud_ph_low.ButtonDown.BackGround = Nothing
        Me.ud_ph_low.ButtonDown.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_ph_low.ButtonDown.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_ph_low.ButtonDown.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_ph_low.ButtonDown.ButtonImageAutoSize = False
        Me.ud_ph_low.ButtonDown.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_ph_low.ButtonDown.ButtonText = ""
        Me.ud_ph_low.ButtonDown.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_ph_low.ButtonDown.GroupID = 0
        Me.ud_ph_low.ButtonDown.ImageDisable = Nothing
        Me.ud_ph_low.ButtonDown.ImageDown = CType(resources.GetObject("resource.ImageDown32"), System.Drawing.Image)
        Me.ud_ph_low.ButtonDown.ImageUp = CType(resources.GetObject("resource.ImageUp32"), System.Drawing.Image)
        Me.ud_ph_low.ButtonDown.Location = New System.Drawing.Point(78, 2)
        Me.ud_ph_low.ButtonDown.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_ph_low.ButtonDown.Name = "SmartUpDown_m_butDown"
        Me.ud_ph_low.ButtonDown.NestedClickEventPrevent = False
        Me.ud_ph_low.ButtonDown.OutlinePixel = 1
        Me.ud_ph_low.ButtonDown.OverlapOptimize = True
        Me.ud_ph_low.ButtonDown.RepeatInterval = 100
        Me.ud_ph_low.ButtonDown.RepeatIntervalAccelerate = Nothing
        Me.ud_ph_low.ButtonDown.RoundSize = 10
        Me.ud_ph_low.ButtonDown.SafeInterval = 100
        Me.ud_ph_low.ButtonDown.Size = New System.Drawing.Size(30, 27)
        Me.ud_ph_low.ButtonDown.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_ph_low.ButtonDown.TabIndex = 0
        Me.ud_ph_low.ButtonDown.Text = Nothing
        Me.ud_ph_low.ButtonDown.TextColor = System.Drawing.Color.White
        Me.ud_ph_low.ButtonDown.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_ph_low.ButtonDown.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_ph_low.ButtonDown.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_ph_low.ButtonDown.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        '
        '
        Me.ud_ph_low.ButtonUp.BackGround = Nothing
        Me.ud_ph_low.ButtonUp.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_ph_low.ButtonUp.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_ph_low.ButtonUp.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_ph_low.ButtonUp.ButtonImageAutoSize = False
        Me.ud_ph_low.ButtonUp.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_ph_low.ButtonUp.ButtonText = ""
        Me.ud_ph_low.ButtonUp.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_ph_low.ButtonUp.GroupID = 0
        Me.ud_ph_low.ButtonUp.ImageDisable = Nothing
        Me.ud_ph_low.ButtonUp.ImageDown = CType(resources.GetObject("resource.ImageDown33"), System.Drawing.Image)
        Me.ud_ph_low.ButtonUp.ImageUp = CType(resources.GetObject("resource.ImageUp33"), System.Drawing.Image)
        Me.ud_ph_low.ButtonUp.Location = New System.Drawing.Point(46, 2)
        Me.ud_ph_low.ButtonUp.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_ph_low.ButtonUp.Name = "SmartUpDown_m_butUp"
        Me.ud_ph_low.ButtonUp.NestedClickEventPrevent = False
        Me.ud_ph_low.ButtonUp.OutlinePixel = 1
        Me.ud_ph_low.ButtonUp.OverlapOptimize = True
        Me.ud_ph_low.ButtonUp.RepeatInterval = 100
        Me.ud_ph_low.ButtonUp.RepeatIntervalAccelerate = Nothing
        Me.ud_ph_low.ButtonUp.RoundSize = 10
        Me.ud_ph_low.ButtonUp.SafeInterval = 100
        Me.ud_ph_low.ButtonUp.Size = New System.Drawing.Size(30, 27)
        Me.ud_ph_low.ButtonUp.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_ph_low.ButtonUp.TabIndex = 1
        Me.ud_ph_low.ButtonUp.Text = Nothing
        Me.ud_ph_low.ButtonUp.TextColor = System.Drawing.Color.White
        Me.ud_ph_low.ButtonUp.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_ph_low.ButtonUp.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_ph_low.ButtonUp.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_ph_low.ButtonUp.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        Me.ud_ph_low.DataSource = Nothing
        Me.ud_ph_low.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Bold)
        Me.ud_ph_low.FormatString = ""
        Me.ud_ph_low.Increment = New Decimal(New Integer() {1, 0, 0, 65536})
        Me.ud_ph_low.LayoutStyle = SmartX.SmartUpDown.LAYOUTSTYPES.CUSTOM
        Me.ud_ph_low.Location = New System.Drawing.Point(338, 114)
        Me.ud_ph_low.Maximum = New Decimal(New Integer() {20, 0, 0, 65536})
        Me.ud_ph_low.Minimum = New Decimal(New Integer() {5, 0, 0, 65536})
        Me.ud_ph_low.Name = "ud_ph_low"
        Me.ud_ph_low.OverlapOptimize = True
        Me.ud_ph_low.RepeatInterval = 100
        Me.ud_ph_low.RepeatIntervalAccelerate = Nothing
        Me.ud_ph_low.SafeInterval = 100
        Me.ud_ph_low.SelectItemIndex = 0
        Me.ud_ph_low.Size = New System.Drawing.Size(110, 29)
        Me.ud_ph_low.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_ph_low.TabIndex = 115
        Me.ud_ph_low.Text = "0"
        Me.ud_ph_low.TextColor = System.Drawing.Color.Gold
        Me.ud_ph_low.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_ph_low.TextHAlign = SmartX.SmartUpDown.TextHorAlign.Right
        Me.ud_ph_low.TextHeight = 27
        Me.ud_ph_low.TextLabelBoundaryLine = True
        Me.ud_ph_low.TextLocation = New System.Drawing.Point(0, 0)
        Me.ud_ph_low.TextVAlign = SmartX.SmartUpDown.TextVerAlign.Middle
        Me.ud_ph_low.TextWidth = 43
        Me.ud_ph_low.Units = ""
        Me.ud_ph_low.UpDownButtonSize = 30
        Me.ud_ph_low.Value = New Decimal(New Integer() {5, 0, 0, 65536})
        Me.ud_ph_low.ValueItems = Nothing
        '
        'ud_ph_high
        '
        Me.ud_ph_high.BackGround = Nothing
        Me.ud_ph_high.BackGroundColor = System.Drawing.Color.Black
        Me.ud_ph_high.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_ph_high.BorderStyle = SmartX.SmartUpDown.BORDERSTYLES.FixedSingle
        '
        '
        '
        Me.ud_ph_high.ButtonDown.BackGround = Nothing
        Me.ud_ph_high.ButtonDown.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_ph_high.ButtonDown.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_ph_high.ButtonDown.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_ph_high.ButtonDown.ButtonImageAutoSize = False
        Me.ud_ph_high.ButtonDown.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_ph_high.ButtonDown.ButtonText = ""
        Me.ud_ph_high.ButtonDown.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_ph_high.ButtonDown.GroupID = 0
        Me.ud_ph_high.ButtonDown.ImageDisable = Nothing
        Me.ud_ph_high.ButtonDown.ImageDown = CType(resources.GetObject("resource.ImageDown34"), System.Drawing.Image)
        Me.ud_ph_high.ButtonDown.ImageUp = CType(resources.GetObject("resource.ImageUp34"), System.Drawing.Image)
        Me.ud_ph_high.ButtonDown.Location = New System.Drawing.Point(78, 2)
        Me.ud_ph_high.ButtonDown.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_ph_high.ButtonDown.Name = "SmartUpDown_m_butDown"
        Me.ud_ph_high.ButtonDown.NestedClickEventPrevent = False
        Me.ud_ph_high.ButtonDown.OutlinePixel = 1
        Me.ud_ph_high.ButtonDown.OverlapOptimize = True
        Me.ud_ph_high.ButtonDown.RepeatInterval = 100
        Me.ud_ph_high.ButtonDown.RepeatIntervalAccelerate = Nothing
        Me.ud_ph_high.ButtonDown.RoundSize = 10
        Me.ud_ph_high.ButtonDown.SafeInterval = 100
        Me.ud_ph_high.ButtonDown.Size = New System.Drawing.Size(30, 27)
        Me.ud_ph_high.ButtonDown.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_ph_high.ButtonDown.TabIndex = 0
        Me.ud_ph_high.ButtonDown.Text = Nothing
        Me.ud_ph_high.ButtonDown.TextColor = System.Drawing.Color.White
        Me.ud_ph_high.ButtonDown.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_ph_high.ButtonDown.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_ph_high.ButtonDown.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_ph_high.ButtonDown.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        '
        '
        Me.ud_ph_high.ButtonUp.BackGround = Nothing
        Me.ud_ph_high.ButtonUp.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_ph_high.ButtonUp.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_ph_high.ButtonUp.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_ph_high.ButtonUp.ButtonImageAutoSize = False
        Me.ud_ph_high.ButtonUp.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_ph_high.ButtonUp.ButtonText = ""
        Me.ud_ph_high.ButtonUp.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_ph_high.ButtonUp.GroupID = 0
        Me.ud_ph_high.ButtonUp.ImageDisable = Nothing
        Me.ud_ph_high.ButtonUp.ImageDown = CType(resources.GetObject("resource.ImageDown35"), System.Drawing.Image)
        Me.ud_ph_high.ButtonUp.ImageUp = CType(resources.GetObject("resource.ImageUp35"), System.Drawing.Image)
        Me.ud_ph_high.ButtonUp.Location = New System.Drawing.Point(46, 2)
        Me.ud_ph_high.ButtonUp.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_ph_high.ButtonUp.Name = "SmartUpDown_m_butUp"
        Me.ud_ph_high.ButtonUp.NestedClickEventPrevent = False
        Me.ud_ph_high.ButtonUp.OutlinePixel = 1
        Me.ud_ph_high.ButtonUp.OverlapOptimize = True
        Me.ud_ph_high.ButtonUp.RepeatInterval = 100
        Me.ud_ph_high.ButtonUp.RepeatIntervalAccelerate = Nothing
        Me.ud_ph_high.ButtonUp.RoundSize = 10
        Me.ud_ph_high.ButtonUp.SafeInterval = 100
        Me.ud_ph_high.ButtonUp.Size = New System.Drawing.Size(30, 27)
        Me.ud_ph_high.ButtonUp.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_ph_high.ButtonUp.TabIndex = 1
        Me.ud_ph_high.ButtonUp.Text = Nothing
        Me.ud_ph_high.ButtonUp.TextColor = System.Drawing.Color.White
        Me.ud_ph_high.ButtonUp.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_ph_high.ButtonUp.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_ph_high.ButtonUp.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_ph_high.ButtonUp.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        Me.ud_ph_high.DataSource = Nothing
        Me.ud_ph_high.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Bold)
        Me.ud_ph_high.FormatString = "0.0"
        Me.ud_ph_high.Increment = New Decimal(New Integer() {1, 0, 0, 65536})
        Me.ud_ph_high.LayoutStyle = SmartX.SmartUpDown.LAYOUTSTYPES.CUSTOM
        Me.ud_ph_high.Location = New System.Drawing.Point(338, 78)
        Me.ud_ph_high.Maximum = New Decimal(New Integer() {20, 0, 0, 65536})
        Me.ud_ph_high.Minimum = New Decimal(New Integer() {5, 0, 0, 65536})
        Me.ud_ph_high.Name = "ud_ph_high"
        Me.ud_ph_high.OverlapOptimize = True
        Me.ud_ph_high.RepeatInterval = 100
        Me.ud_ph_high.RepeatIntervalAccelerate = Nothing
        Me.ud_ph_high.SafeInterval = 100
        Me.ud_ph_high.SelectItemIndex = 0
        Me.ud_ph_high.Size = New System.Drawing.Size(110, 29)
        Me.ud_ph_high.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_ph_high.TabIndex = 114
        Me.ud_ph_high.Text = "0"
        Me.ud_ph_high.TextColor = System.Drawing.Color.Gold
        Me.ud_ph_high.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_ph_high.TextHAlign = SmartX.SmartUpDown.TextHorAlign.Right
        Me.ud_ph_high.TextHeight = 27
        Me.ud_ph_high.TextLabelBoundaryLine = True
        Me.ud_ph_high.TextLocation = New System.Drawing.Point(0, 0)
        Me.ud_ph_high.TextVAlign = SmartX.SmartUpDown.TextVerAlign.Middle
        Me.ud_ph_high.TextWidth = 43
        Me.ud_ph_high.Units = ""
        Me.ud_ph_high.UpDownButtonSize = 30
        Me.ud_ph_high.Value = New Decimal(New Integer() {5, 0, 0, 65536})
        Me.ud_ph_high.ValueItems = Nothing
        '
        'ud_ec_low
        '
        Me.ud_ec_low.BackGround = Nothing
        Me.ud_ec_low.BackGroundColor = System.Drawing.Color.Black
        Me.ud_ec_low.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_ec_low.BorderStyle = SmartX.SmartUpDown.BORDERSTYLES.FixedSingle
        '
        '
        '
        Me.ud_ec_low.ButtonDown.BackGround = Nothing
        Me.ud_ec_low.ButtonDown.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_ec_low.ButtonDown.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_ec_low.ButtonDown.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_ec_low.ButtonDown.ButtonImageAutoSize = False
        Me.ud_ec_low.ButtonDown.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_ec_low.ButtonDown.ButtonText = ""
        Me.ud_ec_low.ButtonDown.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_ec_low.ButtonDown.GroupID = 0
        Me.ud_ec_low.ButtonDown.ImageDisable = Nothing
        Me.ud_ec_low.ButtonDown.ImageDown = CType(resources.GetObject("resource.ImageDown36"), System.Drawing.Image)
        Me.ud_ec_low.ButtonDown.ImageUp = CType(resources.GetObject("resource.ImageUp36"), System.Drawing.Image)
        Me.ud_ec_low.ButtonDown.Location = New System.Drawing.Point(78, 2)
        Me.ud_ec_low.ButtonDown.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_ec_low.ButtonDown.Name = "SmartUpDown_m_butDown"
        Me.ud_ec_low.ButtonDown.NestedClickEventPrevent = False
        Me.ud_ec_low.ButtonDown.OutlinePixel = 1
        Me.ud_ec_low.ButtonDown.OverlapOptimize = True
        Me.ud_ec_low.ButtonDown.RepeatInterval = 100
        Me.ud_ec_low.ButtonDown.RepeatIntervalAccelerate = Nothing
        Me.ud_ec_low.ButtonDown.RoundSize = 10
        Me.ud_ec_low.ButtonDown.SafeInterval = 100
        Me.ud_ec_low.ButtonDown.Size = New System.Drawing.Size(30, 27)
        Me.ud_ec_low.ButtonDown.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_ec_low.ButtonDown.TabIndex = 0
        Me.ud_ec_low.ButtonDown.Text = Nothing
        Me.ud_ec_low.ButtonDown.TextColor = System.Drawing.Color.White
        Me.ud_ec_low.ButtonDown.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_ec_low.ButtonDown.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_ec_low.ButtonDown.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_ec_low.ButtonDown.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        '
        '
        Me.ud_ec_low.ButtonUp.BackGround = Nothing
        Me.ud_ec_low.ButtonUp.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_ec_low.ButtonUp.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_ec_low.ButtonUp.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_ec_low.ButtonUp.ButtonImageAutoSize = False
        Me.ud_ec_low.ButtonUp.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_ec_low.ButtonUp.ButtonText = ""
        Me.ud_ec_low.ButtonUp.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_ec_low.ButtonUp.GroupID = 0
        Me.ud_ec_low.ButtonUp.ImageDisable = Nothing
        Me.ud_ec_low.ButtonUp.ImageDown = CType(resources.GetObject("resource.ImageDown37"), System.Drawing.Image)
        Me.ud_ec_low.ButtonUp.ImageUp = CType(resources.GetObject("resource.ImageUp37"), System.Drawing.Image)
        Me.ud_ec_low.ButtonUp.Location = New System.Drawing.Point(46, 2)
        Me.ud_ec_low.ButtonUp.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_ec_low.ButtonUp.Name = "SmartUpDown_m_butUp"
        Me.ud_ec_low.ButtonUp.NestedClickEventPrevent = False
        Me.ud_ec_low.ButtonUp.OutlinePixel = 1
        Me.ud_ec_low.ButtonUp.OverlapOptimize = True
        Me.ud_ec_low.ButtonUp.RepeatInterval = 100
        Me.ud_ec_low.ButtonUp.RepeatIntervalAccelerate = Nothing
        Me.ud_ec_low.ButtonUp.RoundSize = 10
        Me.ud_ec_low.ButtonUp.SafeInterval = 100
        Me.ud_ec_low.ButtonUp.Size = New System.Drawing.Size(30, 27)
        Me.ud_ec_low.ButtonUp.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_ec_low.ButtonUp.TabIndex = 1
        Me.ud_ec_low.ButtonUp.Text = Nothing
        Me.ud_ec_low.ButtonUp.TextColor = System.Drawing.Color.White
        Me.ud_ec_low.ButtonUp.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_ec_low.ButtonUp.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_ec_low.ButtonUp.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_ec_low.ButtonUp.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        Me.ud_ec_low.DataSource = Nothing
        Me.ud_ec_low.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Bold)
        Me.ud_ec_low.FormatString = ""
        Me.ud_ec_low.Increment = New Decimal(New Integer() {1, 0, 0, 65536})
        Me.ud_ec_low.LayoutStyle = SmartX.SmartUpDown.LAYOUTSTYPES.CUSTOM
        Me.ud_ec_low.Location = New System.Drawing.Point(74, 114)
        Me.ud_ec_low.Maximum = New Decimal(New Integer() {20, 0, 0, 65536})
        Me.ud_ec_low.Minimum = New Decimal(New Integer() {5, 0, 0, 65536})
        Me.ud_ec_low.Name = "ud_ec_low"
        Me.ud_ec_low.OverlapOptimize = True
        Me.ud_ec_low.RepeatInterval = 100
        Me.ud_ec_low.RepeatIntervalAccelerate = Nothing
        Me.ud_ec_low.SafeInterval = 100
        Me.ud_ec_low.SelectItemIndex = 0
        Me.ud_ec_low.Size = New System.Drawing.Size(110, 29)
        Me.ud_ec_low.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_ec_low.TabIndex = 113
        Me.ud_ec_low.Text = "0"
        Me.ud_ec_low.TextColor = System.Drawing.Color.Gold
        Me.ud_ec_low.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_ec_low.TextHAlign = SmartX.SmartUpDown.TextHorAlign.Right
        Me.ud_ec_low.TextHeight = 27
        Me.ud_ec_low.TextLabelBoundaryLine = True
        Me.ud_ec_low.TextLocation = New System.Drawing.Point(0, 0)
        Me.ud_ec_low.TextVAlign = SmartX.SmartUpDown.TextVerAlign.Middle
        Me.ud_ec_low.TextWidth = 43
        Me.ud_ec_low.Units = ""
        Me.ud_ec_low.UpDownButtonSize = 30
        Me.ud_ec_low.Value = New Decimal(New Integer() {5, 0, 0, 65536})
        Me.ud_ec_low.ValueItems = Nothing
        '
        'ud_ec_high
        '
        Me.ud_ec_high.BackGround = Nothing
        Me.ud_ec_high.BackGroundColor = System.Drawing.Color.Black
        Me.ud_ec_high.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_ec_high.BorderStyle = SmartX.SmartUpDown.BORDERSTYLES.FixedSingle
        '
        '
        '
        Me.ud_ec_high.ButtonDown.BackGround = Nothing
        Me.ud_ec_high.ButtonDown.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_ec_high.ButtonDown.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_ec_high.ButtonDown.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_ec_high.ButtonDown.ButtonImageAutoSize = False
        Me.ud_ec_high.ButtonDown.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_ec_high.ButtonDown.ButtonText = ""
        Me.ud_ec_high.ButtonDown.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_ec_high.ButtonDown.GroupID = 0
        Me.ud_ec_high.ButtonDown.ImageDisable = Nothing
        Me.ud_ec_high.ButtonDown.ImageDown = CType(resources.GetObject("resource.ImageDown38"), System.Drawing.Image)
        Me.ud_ec_high.ButtonDown.ImageUp = CType(resources.GetObject("resource.ImageUp38"), System.Drawing.Image)
        Me.ud_ec_high.ButtonDown.Location = New System.Drawing.Point(78, 2)
        Me.ud_ec_high.ButtonDown.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_ec_high.ButtonDown.Name = "SmartUpDown_m_butDown"
        Me.ud_ec_high.ButtonDown.NestedClickEventPrevent = False
        Me.ud_ec_high.ButtonDown.OutlinePixel = 1
        Me.ud_ec_high.ButtonDown.OverlapOptimize = True
        Me.ud_ec_high.ButtonDown.RepeatInterval = 100
        Me.ud_ec_high.ButtonDown.RepeatIntervalAccelerate = Nothing
        Me.ud_ec_high.ButtonDown.RoundSize = 10
        Me.ud_ec_high.ButtonDown.SafeInterval = 100
        Me.ud_ec_high.ButtonDown.Size = New System.Drawing.Size(30, 27)
        Me.ud_ec_high.ButtonDown.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_ec_high.ButtonDown.TabIndex = 0
        Me.ud_ec_high.ButtonDown.Text = Nothing
        Me.ud_ec_high.ButtonDown.TextColor = System.Drawing.Color.White
        Me.ud_ec_high.ButtonDown.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_ec_high.ButtonDown.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_ec_high.ButtonDown.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_ec_high.ButtonDown.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        '
        '
        Me.ud_ec_high.ButtonUp.BackGround = Nothing
        Me.ud_ec_high.ButtonUp.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_ec_high.ButtonUp.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_ec_high.ButtonUp.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_ec_high.ButtonUp.ButtonImageAutoSize = False
        Me.ud_ec_high.ButtonUp.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_ec_high.ButtonUp.ButtonText = ""
        Me.ud_ec_high.ButtonUp.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_ec_high.ButtonUp.GroupID = 0
        Me.ud_ec_high.ButtonUp.ImageDisable = Nothing
        Me.ud_ec_high.ButtonUp.ImageDown = CType(resources.GetObject("resource.ImageDown39"), System.Drawing.Image)
        Me.ud_ec_high.ButtonUp.ImageUp = CType(resources.GetObject("resource.ImageUp39"), System.Drawing.Image)
        Me.ud_ec_high.ButtonUp.Location = New System.Drawing.Point(46, 2)
        Me.ud_ec_high.ButtonUp.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_ec_high.ButtonUp.Name = "SmartUpDown_m_butUp"
        Me.ud_ec_high.ButtonUp.NestedClickEventPrevent = False
        Me.ud_ec_high.ButtonUp.OutlinePixel = 1
        Me.ud_ec_high.ButtonUp.OverlapOptimize = True
        Me.ud_ec_high.ButtonUp.RepeatInterval = 100
        Me.ud_ec_high.ButtonUp.RepeatIntervalAccelerate = Nothing
        Me.ud_ec_high.ButtonUp.RoundSize = 10
        Me.ud_ec_high.ButtonUp.SafeInterval = 100
        Me.ud_ec_high.ButtonUp.Size = New System.Drawing.Size(30, 27)
        Me.ud_ec_high.ButtonUp.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_ec_high.ButtonUp.TabIndex = 1
        Me.ud_ec_high.ButtonUp.Text = Nothing
        Me.ud_ec_high.ButtonUp.TextColor = System.Drawing.Color.White
        Me.ud_ec_high.ButtonUp.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_ec_high.ButtonUp.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_ec_high.ButtonUp.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_ec_high.ButtonUp.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        Me.ud_ec_high.DataSource = Nothing
        Me.ud_ec_high.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Bold)
        Me.ud_ec_high.FormatString = "0.0"
        Me.ud_ec_high.Increment = New Decimal(New Integer() {1, 0, 0, 65536})
        Me.ud_ec_high.LayoutStyle = SmartX.SmartUpDown.LAYOUTSTYPES.CUSTOM
        Me.ud_ec_high.Location = New System.Drawing.Point(74, 78)
        Me.ud_ec_high.Maximum = New Decimal(New Integer() {20, 0, 0, 65536})
        Me.ud_ec_high.Minimum = New Decimal(New Integer() {5, 0, 0, 65536})
        Me.ud_ec_high.Name = "ud_ec_high"
        Me.ud_ec_high.OverlapOptimize = True
        Me.ud_ec_high.RepeatInterval = 100
        Me.ud_ec_high.RepeatIntervalAccelerate = Nothing
        Me.ud_ec_high.SafeInterval = 100
        Me.ud_ec_high.SelectItemIndex = 0
        Me.ud_ec_high.Size = New System.Drawing.Size(110, 29)
        Me.ud_ec_high.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_ec_high.TabIndex = 112
        Me.ud_ec_high.Text = "0"
        Me.ud_ec_high.TextColor = System.Drawing.Color.Gold
        Me.ud_ec_high.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_ec_high.TextHAlign = SmartX.SmartUpDown.TextHorAlign.Right
        Me.ud_ec_high.TextHeight = 27
        Me.ud_ec_high.TextLabelBoundaryLine = True
        Me.ud_ec_high.TextLocation = New System.Drawing.Point(0, 0)
        Me.ud_ec_high.TextVAlign = SmartX.SmartUpDown.TextVerAlign.Middle
        Me.ud_ec_high.TextWidth = 43
        Me.ud_ec_high.Units = ""
        Me.ud_ec_high.UpDownButtonSize = 30
        Me.ud_ec_high.Value = New Decimal(New Integer() {5, 0, 0, 65536})
        Me.ud_ec_high.ValueItems = Nothing
        '
        'cb_alam_FluxWarning
        '
        Me.cb_alam_FluxWarning.BackGround = Me.inner_SetAlert
        Me.cb_alam_FluxWarning.BackGroundColor = System.Drawing.Color.White
        Me.cb_alam_FluxWarning.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_alam_FluxWarning.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_alam_FluxWarning.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_alam_FluxWarning.CheckBoxSymbolSize = 18
        Me.cb_alam_FluxWarning.Checked = False
        Me.cb_alam_FluxWarning.CheckLineWidth = 3
        Me.cb_alam_FluxWarning.ImageCheckBox = Nothing
        Me.cb_alam_FluxWarning.ImageUnCheckBox = Nothing
        Me.cb_alam_FluxWarning.Location = New System.Drawing.Point(424, 324)
        Me.cb_alam_FluxWarning.Name = "cb_alam_FluxWarning"
        Me.cb_alam_FluxWarning.OverlapOptimize = True
        Me.cb_alam_FluxWarning.Size = New System.Drawing.Size(77, 25)
        Me.cb_alam_FluxWarning.TabIndex = 111
        Me.cb_alam_FluxWarning.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_alam_FluxWarning.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_alam_FluxWarning.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_Stop_FluxWarning
        '
        Me.cb_Stop_FluxWarning.BackGround = Me.inner_SetAlert
        Me.cb_Stop_FluxWarning.BackGroundColor = System.Drawing.Color.White
        Me.cb_Stop_FluxWarning.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_Stop_FluxWarning.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_Stop_FluxWarning.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_Stop_FluxWarning.CheckBoxSymbolSize = 18
        Me.cb_Stop_FluxWarning.Checked = False
        Me.cb_Stop_FluxWarning.CheckLineWidth = 3
        Me.cb_Stop_FluxWarning.ImageCheckBox = Nothing
        Me.cb_Stop_FluxWarning.ImageUnCheckBox = Nothing
        Me.cb_Stop_FluxWarning.Location = New System.Drawing.Point(304, 324)
        Me.cb_Stop_FluxWarning.Name = "cb_Stop_FluxWarning"
        Me.cb_Stop_FluxWarning.OverlapOptimize = True
        Me.cb_Stop_FluxWarning.Size = New System.Drawing.Size(77, 25)
        Me.cb_Stop_FluxWarning.TabIndex = 110
        Me.cb_Stop_FluxWarning.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_Stop_FluxWarning.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_Stop_FluxWarning.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_alam_lowWater
        '
        Me.cb_alam_lowWater.BackGround = Me.inner_SetAlert
        Me.cb_alam_lowWater.BackGroundColor = System.Drawing.Color.White
        Me.cb_alam_lowWater.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_alam_lowWater.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_alam_lowWater.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_alam_lowWater.CheckBoxSymbolSize = 18
        Me.cb_alam_lowWater.Checked = False
        Me.cb_alam_lowWater.CheckLineWidth = 3
        Me.cb_alam_lowWater.ImageCheckBox = Nothing
        Me.cb_alam_lowWater.ImageUnCheckBox = Nothing
        Me.cb_alam_lowWater.Location = New System.Drawing.Point(160, 324)
        Me.cb_alam_lowWater.Name = "cb_alam_lowWater"
        Me.cb_alam_lowWater.OverlapOptimize = True
        Me.cb_alam_lowWater.Size = New System.Drawing.Size(77, 25)
        Me.cb_alam_lowWater.TabIndex = 109
        Me.cb_alam_lowWater.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_alam_lowWater.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_alam_lowWater.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_Stop_lowWater
        '
        Me.cb_Stop_lowWater.BackGround = Me.inner_SetAlert
        Me.cb_Stop_lowWater.BackGroundColor = System.Drawing.Color.White
        Me.cb_Stop_lowWater.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_Stop_lowWater.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_Stop_lowWater.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_Stop_lowWater.CheckBoxSymbolSize = 18
        Me.cb_Stop_lowWater.Checked = False
        Me.cb_Stop_lowWater.CheckLineWidth = 3
        Me.cb_Stop_lowWater.ImageCheckBox = Nothing
        Me.cb_Stop_lowWater.ImageUnCheckBox = Nothing
        Me.cb_Stop_lowWater.Location = New System.Drawing.Point(40, 324)
        Me.cb_Stop_lowWater.Name = "cb_Stop_lowWater"
        Me.cb_Stop_lowWater.OverlapOptimize = True
        Me.cb_Stop_lowWater.Size = New System.Drawing.Size(77, 25)
        Me.cb_Stop_lowWater.TabIndex = 108
        Me.cb_Stop_lowWater.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_Stop_lowWater.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_Stop_lowWater.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_alam_phValue_distinction
        '
        Me.cb_alam_phValue_distinction.BackGround = Me.inner_SetAlert
        Me.cb_alam_phValue_distinction.BackGroundColor = System.Drawing.Color.White
        Me.cb_alam_phValue_distinction.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_alam_phValue_distinction.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_alam_phValue_distinction.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_alam_phValue_distinction.CheckBoxSymbolSize = 18
        Me.cb_alam_phValue_distinction.Checked = False
        Me.cb_alam_phValue_distinction.CheckLineWidth = 3
        Me.cb_alam_phValue_distinction.ImageCheckBox = Nothing
        Me.cb_alam_phValue_distinction.ImageUnCheckBox = Nothing
        Me.cb_alam_phValue_distinction.Location = New System.Drawing.Point(688, 167)
        Me.cb_alam_phValue_distinction.Name = "cb_alam_phValue_distinction"
        Me.cb_alam_phValue_distinction.OverlapOptimize = True
        Me.cb_alam_phValue_distinction.Size = New System.Drawing.Size(77, 25)
        Me.cb_alam_phValue_distinction.TabIndex = 107
        Me.cb_alam_phValue_distinction.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_alam_phValue_distinction.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_alam_phValue_distinction.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_Stop_phValue_distinction
        '
        Me.cb_Stop_phValue_distinction.BackGround = Me.inner_SetAlert
        Me.cb_Stop_phValue_distinction.BackGroundColor = System.Drawing.Color.White
        Me.cb_Stop_phValue_distinction.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_Stop_phValue_distinction.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_Stop_phValue_distinction.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_Stop_phValue_distinction.CheckBoxSymbolSize = 18
        Me.cb_Stop_phValue_distinction.Checked = False
        Me.cb_Stop_phValue_distinction.CheckLineWidth = 3
        Me.cb_Stop_phValue_distinction.ImageCheckBox = Nothing
        Me.cb_Stop_phValue_distinction.ImageUnCheckBox = Nothing
        Me.cb_Stop_phValue_distinction.Location = New System.Drawing.Point(568, 167)
        Me.cb_Stop_phValue_distinction.Name = "cb_Stop_phValue_distinction"
        Me.cb_Stop_phValue_distinction.OverlapOptimize = True
        Me.cb_Stop_phValue_distinction.Size = New System.Drawing.Size(77, 25)
        Me.cb_Stop_phValue_distinction.TabIndex = 106
        Me.cb_Stop_phValue_distinction.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_Stop_phValue_distinction.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_Stop_phValue_distinction.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_alam_ph
        '
        Me.cb_alam_ph.BackGround = Me.inner_SetAlert
        Me.cb_alam_ph.BackGroundColor = System.Drawing.Color.White
        Me.cb_alam_ph.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_alam_ph.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_alam_ph.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_alam_ph.CheckBoxSymbolSize = 18
        Me.cb_alam_ph.Checked = False
        Me.cb_alam_ph.CheckLineWidth = 3
        Me.cb_alam_ph.ImageCheckBox = Nothing
        Me.cb_alam_ph.ImageUnCheckBox = Nothing
        Me.cb_alam_ph.Location = New System.Drawing.Point(424, 167)
        Me.cb_alam_ph.Name = "cb_alam_ph"
        Me.cb_alam_ph.OverlapOptimize = True
        Me.cb_alam_ph.Size = New System.Drawing.Size(77, 25)
        Me.cb_alam_ph.TabIndex = 105
        Me.cb_alam_ph.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_alam_ph.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_alam_ph.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_Stop_ph
        '
        Me.cb_Stop_ph.BackGround = Me.inner_SetAlert
        Me.cb_Stop_ph.BackGroundColor = System.Drawing.Color.White
        Me.cb_Stop_ph.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_Stop_ph.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_Stop_ph.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_Stop_ph.CheckBoxSymbolSize = 18
        Me.cb_Stop_ph.Checked = False
        Me.cb_Stop_ph.CheckLineWidth = 3
        Me.cb_Stop_ph.ImageCheckBox = Nothing
        Me.cb_Stop_ph.ImageUnCheckBox = Nothing
        Me.cb_Stop_ph.Location = New System.Drawing.Point(304, 167)
        Me.cb_Stop_ph.Name = "cb_Stop_ph"
        Me.cb_Stop_ph.OverlapOptimize = True
        Me.cb_Stop_ph.Size = New System.Drawing.Size(77, 25)
        Me.cb_Stop_ph.TabIndex = 104
        Me.cb_Stop_ph.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_Stop_ph.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_Stop_ph.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_alam_ec
        '
        Me.cb_alam_ec.BackGround = Me.inner_SetAlert
        Me.cb_alam_ec.BackGroundColor = System.Drawing.Color.White
        Me.cb_alam_ec.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_alam_ec.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_alam_ec.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_alam_ec.CheckBoxSymbolSize = 18
        Me.cb_alam_ec.Checked = False
        Me.cb_alam_ec.CheckLineWidth = 3
        Me.cb_alam_ec.ImageCheckBox = Nothing
        Me.cb_alam_ec.ImageUnCheckBox = Nothing
        Me.cb_alam_ec.Location = New System.Drawing.Point(160, 167)
        Me.cb_alam_ec.Name = "cb_alam_ec"
        Me.cb_alam_ec.OverlapOptimize = True
        Me.cb_alam_ec.Size = New System.Drawing.Size(77, 25)
        Me.cb_alam_ec.TabIndex = 103
        Me.cb_alam_ec.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_alam_ec.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_alam_ec.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_Stop_ec
        '
        Me.cb_Stop_ec.BackGround = Me.inner_SetAlert
        Me.cb_Stop_ec.BackGroundColor = System.Drawing.Color.White
        Me.cb_Stop_ec.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_Stop_ec.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_Stop_ec.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_Stop_ec.CheckBoxSymbolSize = 18
        Me.cb_Stop_ec.Checked = False
        Me.cb_Stop_ec.CheckLineWidth = 3
        Me.cb_Stop_ec.ImageCheckBox = Nothing
        Me.cb_Stop_ec.ImageUnCheckBox = Nothing
        Me.cb_Stop_ec.Location = New System.Drawing.Point(40, 167)
        Me.cb_Stop_ec.Name = "cb_Stop_ec"
        Me.cb_Stop_ec.OverlapOptimize = True
        Me.cb_Stop_ec.Size = New System.Drawing.Size(77, 25)
        Me.cb_Stop_ec.TabIndex = 102
        Me.cb_Stop_ec.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_Stop_ec.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_Stop_ec.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'inner_SetValve
        '
        Me.inner_SetValve.BackGroundFillStyle = SmartXUIBase.SmartUIControlFormBase.BackGroundFillStyles.SolidColor_BackGroundColor
        Me.inner_SetValve.BackImage = CType(resources.GetObject("inner_SetValve.BackImage"), System.Drawing.Image)
        Me.inner_SetValve.CenterLocation = False
        Me.inner_SetValve.Controls.Add(Me.cb_agitator_User)
        Me.inner_SetValve.Controls.Add(Me.ud_agitator_StopTime)
        Me.inner_SetValve.Controls.Add(Me.ud_agitator_PlayTime)
        Me.inner_SetValve.Controls.Add(Me.ud_agitator_EndTime)
        Me.inner_SetValve.Controls.Add(Me.btn_save_valve)
        Me.inner_SetValve.Controls.Add(Me.btn_back3)
        Me.inner_SetValve.Controls.Add(Me.ud_agitator_StartTime)
        Me.inner_SetValve.GradationColorBottom = System.Drawing.Color.Gray
        Me.inner_SetValve.GradationColorTop = System.Drawing.Color.White
        Me.inner_SetValve.LCDDirection = SmartXUIBase.SmartUIControlFormBase.LCDDIRECTIONS.HORIZONTAL
        Me.inner_SetValve.LCDSize = SmartXUIBase.SmartUIControlFormBase.LCDRESOLUTION.LCD800X480
        Me.inner_SetValve.Location = New System.Drawing.Point(1640, 0)
        Me.inner_SetValve.Mode = SmartXUIBase.SmartUIControlFormBase.RUNMODE.DEVELOPER
        Me.inner_SetValve.Name = "inner_SetValve"
        Me.inner_SetValve.PasswordDialog.AdminPassword = "123"
        Me.inner_SetValve.PasswordDialog.Title = "관리자 비밀번호를 입력하세요"
        Me.inner_SetValve.Size = New System.Drawing.Size(800, 480)
        Me.inner_SetValve.SpecialFunctionClickMode = SmartXUIBase.SmartUIControlFormBase.SpecialFunctionClickModeType.SpecialFunctionClickEvent
        Me.inner_SetValve.SpecialFunctionClickPointSize = 100
        '
        'cb_agitator_User
        '
        Me.cb_agitator_User.BackGround = Me.inner_SetValve
        Me.cb_agitator_User.BackGroundColor = System.Drawing.Color.White
        Me.cb_agitator_User.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_agitator_User.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_agitator_User.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_agitator_User.CheckBoxSymbolSize = 18
        Me.cb_agitator_User.Checked = False
        Me.cb_agitator_User.CheckLineWidth = 3
        Me.cb_agitator_User.ImageCheckBox = Nothing
        Me.cb_agitator_User.ImageUnCheckBox = Nothing
        Me.cb_agitator_User.Location = New System.Drawing.Point(136, 343)
        Me.cb_agitator_User.Name = "cb_agitator_User"
        Me.cb_agitator_User.OverlapOptimize = True
        Me.cb_agitator_User.Size = New System.Drawing.Size(116, 25)
        Me.cb_agitator_User.TabIndex = 100
        Me.cb_agitator_User.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_agitator_User.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_agitator_User.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'ud_agitator_StopTime
        '
        Me.ud_agitator_StopTime.BackGround = Me.inner_SetValve
        Me.ud_agitator_StopTime.BackGroundColor = System.Drawing.Color.White
        Me.ud_agitator_StopTime.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_agitator_StopTime.BorderStyle = SmartX.SmartUpDown.BORDERSTYLES.FixedSingle
        '
        '
        '
        Me.ud_agitator_StopTime.ButtonDown.BackGround = Nothing
        Me.ud_agitator_StopTime.ButtonDown.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_agitator_StopTime.ButtonDown.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_agitator_StopTime.ButtonDown.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_agitator_StopTime.ButtonDown.ButtonImageAutoSize = False
        Me.ud_agitator_StopTime.ButtonDown.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_agitator_StopTime.ButtonDown.ButtonText = ""
        Me.ud_agitator_StopTime.ButtonDown.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_agitator_StopTime.ButtonDown.GroupID = 0
        Me.ud_agitator_StopTime.ButtonDown.ImageDisable = Nothing
        Me.ud_agitator_StopTime.ButtonDown.ImageDown = CType(resources.GetObject("resource.ImageDown40"), System.Drawing.Image)
        Me.ud_agitator_StopTime.ButtonDown.ImageUp = CType(resources.GetObject("resource.ImageUp40"), System.Drawing.Image)
        Me.ud_agitator_StopTime.ButtonDown.Location = New System.Drawing.Point(129, 0)
        Me.ud_agitator_StopTime.ButtonDown.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_agitator_StopTime.ButtonDown.Name = "SmartUpDown_m_butDown"
        Me.ud_agitator_StopTime.ButtonDown.NestedClickEventPrevent = False
        Me.ud_agitator_StopTime.ButtonDown.OutlinePixel = 1
        Me.ud_agitator_StopTime.ButtonDown.OverlapOptimize = True
        Me.ud_agitator_StopTime.ButtonDown.RepeatInterval = 100
        Me.ud_agitator_StopTime.ButtonDown.RepeatIntervalAccelerate = Nothing
        Me.ud_agitator_StopTime.ButtonDown.RoundSize = 10
        Me.ud_agitator_StopTime.ButtonDown.SafeInterval = 100
        Me.ud_agitator_StopTime.ButtonDown.Size = New System.Drawing.Size(30, 27)
        Me.ud_agitator_StopTime.ButtonDown.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_agitator_StopTime.ButtonDown.TabIndex = 0
        Me.ud_agitator_StopTime.ButtonDown.Text = Nothing
        Me.ud_agitator_StopTime.ButtonDown.TextColor = System.Drawing.Color.White
        Me.ud_agitator_StopTime.ButtonDown.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_agitator_StopTime.ButtonDown.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_agitator_StopTime.ButtonDown.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_agitator_StopTime.ButtonDown.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        '
        '
        Me.ud_agitator_StopTime.ButtonUp.BackGround = Nothing
        Me.ud_agitator_StopTime.ButtonUp.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_agitator_StopTime.ButtonUp.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_agitator_StopTime.ButtonUp.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_agitator_StopTime.ButtonUp.ButtonImageAutoSize = False
        Me.ud_agitator_StopTime.ButtonUp.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_agitator_StopTime.ButtonUp.ButtonText = ""
        Me.ud_agitator_StopTime.ButtonUp.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_agitator_StopTime.ButtonUp.GroupID = 0
        Me.ud_agitator_StopTime.ButtonUp.ImageDisable = Nothing
        Me.ud_agitator_StopTime.ButtonUp.ImageDown = CType(resources.GetObject("resource.ImageDown41"), System.Drawing.Image)
        Me.ud_agitator_StopTime.ButtonUp.ImageUp = CType(resources.GetObject("resource.ImageUp41"), System.Drawing.Image)
        Me.ud_agitator_StopTime.ButtonUp.Location = New System.Drawing.Point(97, 0)
        Me.ud_agitator_StopTime.ButtonUp.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_agitator_StopTime.ButtonUp.Name = "SmartUpDown_m_butUp"
        Me.ud_agitator_StopTime.ButtonUp.NestedClickEventPrevent = False
        Me.ud_agitator_StopTime.ButtonUp.OutlinePixel = 1
        Me.ud_agitator_StopTime.ButtonUp.OverlapOptimize = True
        Me.ud_agitator_StopTime.ButtonUp.RepeatInterval = 100
        Me.ud_agitator_StopTime.ButtonUp.RepeatIntervalAccelerate = Nothing
        Me.ud_agitator_StopTime.ButtonUp.RoundSize = 10
        Me.ud_agitator_StopTime.ButtonUp.SafeInterval = 100
        Me.ud_agitator_StopTime.ButtonUp.Size = New System.Drawing.Size(30, 27)
        Me.ud_agitator_StopTime.ButtonUp.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_agitator_StopTime.ButtonUp.TabIndex = 1
        Me.ud_agitator_StopTime.ButtonUp.Text = Nothing
        Me.ud_agitator_StopTime.ButtonUp.TextColor = System.Drawing.Color.White
        Me.ud_agitator_StopTime.ButtonUp.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_agitator_StopTime.ButtonUp.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_agitator_StopTime.ButtonUp.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_agitator_StopTime.ButtonUp.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        Me.ud_agitator_StopTime.DataSource = Nothing
        Me.ud_agitator_StopTime.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Bold)
        Me.ud_agitator_StopTime.FormatString = ""
        Me.ud_agitator_StopTime.Increment = New Decimal(New Integer() {1, 0, 0, 0})
        Me.ud_agitator_StopTime.LayoutStyle = SmartX.SmartUpDown.LAYOUTSTYPES.CUSTOM
        Me.ud_agitator_StopTime.Location = New System.Drawing.Point(159, 286)
        Me.ud_agitator_StopTime.Maximum = New Decimal(New Integer() {180, 0, 0, 0})
        Me.ud_agitator_StopTime.Minimum = New Decimal(New Integer() {5, 0, 0, 0})
        Me.ud_agitator_StopTime.Name = "ud_agitator_StopTime"
        Me.ud_agitator_StopTime.OverlapOptimize = True
        Me.ud_agitator_StopTime.RepeatInterval = 100
        Me.ud_agitator_StopTime.RepeatIntervalAccelerate = Nothing
        Me.ud_agitator_StopTime.SafeInterval = 100
        Me.ud_agitator_StopTime.SelectItemIndex = 0
        Me.ud_agitator_StopTime.Size = New System.Drawing.Size(158, 27)
        Me.ud_agitator_StopTime.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_agitator_StopTime.TabIndex = 102
        Me.ud_agitator_StopTime.Text = "0"
        Me.ud_agitator_StopTime.TextColor = System.Drawing.Color.Gold
        Me.ud_agitator_StopTime.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_agitator_StopTime.TextHAlign = SmartX.SmartUpDown.TextHorAlign.Right
        Me.ud_agitator_StopTime.TextHeight = 25
        Me.ud_agitator_StopTime.TextLabelBoundaryLine = True
        Me.ud_agitator_StopTime.TextLocation = New System.Drawing.Point(0, 0)
        Me.ud_agitator_StopTime.TextVAlign = SmartX.SmartUpDown.TextVerAlign.Middle
        Me.ud_agitator_StopTime.TextWidth = 60
        Me.ud_agitator_StopTime.Units = ""
        Me.ud_agitator_StopTime.UpDownButtonSize = 30
        Me.ud_agitator_StopTime.Value = New Decimal(New Integer() {5, 0, 0, 0})
        Me.ud_agitator_StopTime.ValueItems = Nothing
        '
        'ud_agitator_PlayTime
        '
        Me.ud_agitator_PlayTime.BackGround = Me.inner_SetValve
        Me.ud_agitator_PlayTime.BackGroundColor = System.Drawing.Color.White
        Me.ud_agitator_PlayTime.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_agitator_PlayTime.BorderStyle = SmartX.SmartUpDown.BORDERSTYLES.FixedSingle
        '
        '
        '
        Me.ud_agitator_PlayTime.ButtonDown.BackGround = Nothing
        Me.ud_agitator_PlayTime.ButtonDown.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_agitator_PlayTime.ButtonDown.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_agitator_PlayTime.ButtonDown.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_agitator_PlayTime.ButtonDown.ButtonImageAutoSize = False
        Me.ud_agitator_PlayTime.ButtonDown.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_agitator_PlayTime.ButtonDown.ButtonText = ""
        Me.ud_agitator_PlayTime.ButtonDown.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_agitator_PlayTime.ButtonDown.GroupID = 0
        Me.ud_agitator_PlayTime.ButtonDown.ImageDisable = Nothing
        Me.ud_agitator_PlayTime.ButtonDown.ImageDown = CType(resources.GetObject("resource.ImageDown42"), System.Drawing.Image)
        Me.ud_agitator_PlayTime.ButtonDown.ImageUp = CType(resources.GetObject("resource.ImageUp42"), System.Drawing.Image)
        Me.ud_agitator_PlayTime.ButtonDown.Location = New System.Drawing.Point(129, 0)
        Me.ud_agitator_PlayTime.ButtonDown.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_agitator_PlayTime.ButtonDown.Name = "SmartUpDown_m_butDown"
        Me.ud_agitator_PlayTime.ButtonDown.NestedClickEventPrevent = False
        Me.ud_agitator_PlayTime.ButtonDown.OutlinePixel = 1
        Me.ud_agitator_PlayTime.ButtonDown.OverlapOptimize = True
        Me.ud_agitator_PlayTime.ButtonDown.RepeatInterval = 100
        Me.ud_agitator_PlayTime.ButtonDown.RepeatIntervalAccelerate = Nothing
        Me.ud_agitator_PlayTime.ButtonDown.RoundSize = 10
        Me.ud_agitator_PlayTime.ButtonDown.SafeInterval = 100
        Me.ud_agitator_PlayTime.ButtonDown.Size = New System.Drawing.Size(30, 27)
        Me.ud_agitator_PlayTime.ButtonDown.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_agitator_PlayTime.ButtonDown.TabIndex = 0
        Me.ud_agitator_PlayTime.ButtonDown.Text = Nothing
        Me.ud_agitator_PlayTime.ButtonDown.TextColor = System.Drawing.Color.White
        Me.ud_agitator_PlayTime.ButtonDown.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_agitator_PlayTime.ButtonDown.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_agitator_PlayTime.ButtonDown.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_agitator_PlayTime.ButtonDown.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        '
        '
        Me.ud_agitator_PlayTime.ButtonUp.BackGround = Nothing
        Me.ud_agitator_PlayTime.ButtonUp.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_agitator_PlayTime.ButtonUp.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_agitator_PlayTime.ButtonUp.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_agitator_PlayTime.ButtonUp.ButtonImageAutoSize = False
        Me.ud_agitator_PlayTime.ButtonUp.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_agitator_PlayTime.ButtonUp.ButtonText = ""
        Me.ud_agitator_PlayTime.ButtonUp.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_agitator_PlayTime.ButtonUp.GroupID = 0
        Me.ud_agitator_PlayTime.ButtonUp.ImageDisable = Nothing
        Me.ud_agitator_PlayTime.ButtonUp.ImageDown = CType(resources.GetObject("resource.ImageDown43"), System.Drawing.Image)
        Me.ud_agitator_PlayTime.ButtonUp.ImageUp = CType(resources.GetObject("resource.ImageUp43"), System.Drawing.Image)
        Me.ud_agitator_PlayTime.ButtonUp.Location = New System.Drawing.Point(97, 0)
        Me.ud_agitator_PlayTime.ButtonUp.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_agitator_PlayTime.ButtonUp.Name = "SmartUpDown_m_butUp"
        Me.ud_agitator_PlayTime.ButtonUp.NestedClickEventPrevent = False
        Me.ud_agitator_PlayTime.ButtonUp.OutlinePixel = 1
        Me.ud_agitator_PlayTime.ButtonUp.OverlapOptimize = True
        Me.ud_agitator_PlayTime.ButtonUp.RepeatInterval = 100
        Me.ud_agitator_PlayTime.ButtonUp.RepeatIntervalAccelerate = Nothing
        Me.ud_agitator_PlayTime.ButtonUp.RoundSize = 10
        Me.ud_agitator_PlayTime.ButtonUp.SafeInterval = 100
        Me.ud_agitator_PlayTime.ButtonUp.Size = New System.Drawing.Size(30, 27)
        Me.ud_agitator_PlayTime.ButtonUp.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_agitator_PlayTime.ButtonUp.TabIndex = 1
        Me.ud_agitator_PlayTime.ButtonUp.Text = Nothing
        Me.ud_agitator_PlayTime.ButtonUp.TextColor = System.Drawing.Color.White
        Me.ud_agitator_PlayTime.ButtonUp.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_agitator_PlayTime.ButtonUp.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_agitator_PlayTime.ButtonUp.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_agitator_PlayTime.ButtonUp.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        Me.ud_agitator_PlayTime.DataSource = Nothing
        Me.ud_agitator_PlayTime.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Bold)
        Me.ud_agitator_PlayTime.FormatString = ""
        Me.ud_agitator_PlayTime.Increment = New Decimal(New Integer() {1, 0, 0, 0})
        Me.ud_agitator_PlayTime.LayoutStyle = SmartX.SmartUpDown.LAYOUTSTYPES.CUSTOM
        Me.ud_agitator_PlayTime.Location = New System.Drawing.Point(159, 253)
        Me.ud_agitator_PlayTime.Maximum = New Decimal(New Integer() {60, 0, 0, 0})
        Me.ud_agitator_PlayTime.Minimum = New Decimal(New Integer() {5, 0, 0, 0})
        Me.ud_agitator_PlayTime.Name = "ud_agitator_PlayTime"
        Me.ud_agitator_PlayTime.OverlapOptimize = True
        Me.ud_agitator_PlayTime.RepeatInterval = 100
        Me.ud_agitator_PlayTime.RepeatIntervalAccelerate = Nothing
        Me.ud_agitator_PlayTime.SafeInterval = 100
        Me.ud_agitator_PlayTime.SelectItemIndex = 0
        Me.ud_agitator_PlayTime.Size = New System.Drawing.Size(158, 27)
        Me.ud_agitator_PlayTime.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_agitator_PlayTime.TabIndex = 101
        Me.ud_agitator_PlayTime.Text = "0"
        Me.ud_agitator_PlayTime.TextColor = System.Drawing.Color.Gold
        Me.ud_agitator_PlayTime.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_agitator_PlayTime.TextHAlign = SmartX.SmartUpDown.TextHorAlign.Right
        Me.ud_agitator_PlayTime.TextHeight = 25
        Me.ud_agitator_PlayTime.TextLabelBoundaryLine = True
        Me.ud_agitator_PlayTime.TextLocation = New System.Drawing.Point(0, 0)
        Me.ud_agitator_PlayTime.TextVAlign = SmartX.SmartUpDown.TextVerAlign.Middle
        Me.ud_agitator_PlayTime.TextWidth = 60
        Me.ud_agitator_PlayTime.Units = ""
        Me.ud_agitator_PlayTime.UpDownButtonSize = 30
        Me.ud_agitator_PlayTime.Value = New Decimal(New Integer() {5, 0, 0, 0})
        Me.ud_agitator_PlayTime.ValueItems = Nothing
        '
        'ud_agitator_EndTime
        '
        Me.ud_agitator_EndTime.BackGround = Me.inner_SetValve
        Me.ud_agitator_EndTime.BackGroundColor = System.Drawing.Color.White
        Me.ud_agitator_EndTime.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_agitator_EndTime.BorderStyle = SmartX.SmartUpDown.BORDERSTYLES.FixedSingle
        '
        '
        '
        Me.ud_agitator_EndTime.ButtonDown.BackGround = Nothing
        Me.ud_agitator_EndTime.ButtonDown.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_agitator_EndTime.ButtonDown.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_agitator_EndTime.ButtonDown.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_agitator_EndTime.ButtonDown.ButtonImageAutoSize = False
        Me.ud_agitator_EndTime.ButtonDown.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_agitator_EndTime.ButtonDown.ButtonText = ""
        Me.ud_agitator_EndTime.ButtonDown.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_agitator_EndTime.ButtonDown.GroupID = 0
        Me.ud_agitator_EndTime.ButtonDown.ImageDisable = Nothing
        Me.ud_agitator_EndTime.ButtonDown.ImageDown = CType(resources.GetObject("resource.ImageDown44"), System.Drawing.Image)
        Me.ud_agitator_EndTime.ButtonDown.ImageUp = CType(resources.GetObject("resource.ImageUp44"), System.Drawing.Image)
        Me.ud_agitator_EndTime.ButtonDown.Location = New System.Drawing.Point(129, 0)
        Me.ud_agitator_EndTime.ButtonDown.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_agitator_EndTime.ButtonDown.Name = "SmartUpDown_m_butDown"
        Me.ud_agitator_EndTime.ButtonDown.NestedClickEventPrevent = False
        Me.ud_agitator_EndTime.ButtonDown.OutlinePixel = 1
        Me.ud_agitator_EndTime.ButtonDown.OverlapOptimize = True
        Me.ud_agitator_EndTime.ButtonDown.RepeatInterval = 100
        Me.ud_agitator_EndTime.ButtonDown.RepeatIntervalAccelerate = Nothing
        Me.ud_agitator_EndTime.ButtonDown.RoundSize = 10
        Me.ud_agitator_EndTime.ButtonDown.SafeInterval = 100
        Me.ud_agitator_EndTime.ButtonDown.Size = New System.Drawing.Size(30, 27)
        Me.ud_agitator_EndTime.ButtonDown.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_agitator_EndTime.ButtonDown.TabIndex = 0
        Me.ud_agitator_EndTime.ButtonDown.Text = Nothing
        Me.ud_agitator_EndTime.ButtonDown.TextColor = System.Drawing.Color.White
        Me.ud_agitator_EndTime.ButtonDown.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_agitator_EndTime.ButtonDown.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_agitator_EndTime.ButtonDown.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_agitator_EndTime.ButtonDown.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        '
        '
        Me.ud_agitator_EndTime.ButtonUp.BackGround = Nothing
        Me.ud_agitator_EndTime.ButtonUp.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_agitator_EndTime.ButtonUp.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_agitator_EndTime.ButtonUp.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_agitator_EndTime.ButtonUp.ButtonImageAutoSize = False
        Me.ud_agitator_EndTime.ButtonUp.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_agitator_EndTime.ButtonUp.ButtonText = ""
        Me.ud_agitator_EndTime.ButtonUp.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_agitator_EndTime.ButtonUp.GroupID = 0
        Me.ud_agitator_EndTime.ButtonUp.ImageDisable = Nothing
        Me.ud_agitator_EndTime.ButtonUp.ImageDown = CType(resources.GetObject("resource.ImageDown45"), System.Drawing.Image)
        Me.ud_agitator_EndTime.ButtonUp.ImageUp = CType(resources.GetObject("resource.ImageUp45"), System.Drawing.Image)
        Me.ud_agitator_EndTime.ButtonUp.Location = New System.Drawing.Point(97, 0)
        Me.ud_agitator_EndTime.ButtonUp.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_agitator_EndTime.ButtonUp.Name = "SmartUpDown_m_butUp"
        Me.ud_agitator_EndTime.ButtonUp.NestedClickEventPrevent = False
        Me.ud_agitator_EndTime.ButtonUp.OutlinePixel = 1
        Me.ud_agitator_EndTime.ButtonUp.OverlapOptimize = True
        Me.ud_agitator_EndTime.ButtonUp.RepeatInterval = 100
        Me.ud_agitator_EndTime.ButtonUp.RepeatIntervalAccelerate = Nothing
        Me.ud_agitator_EndTime.ButtonUp.RoundSize = 10
        Me.ud_agitator_EndTime.ButtonUp.SafeInterval = 100
        Me.ud_agitator_EndTime.ButtonUp.Size = New System.Drawing.Size(30, 27)
        Me.ud_agitator_EndTime.ButtonUp.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_agitator_EndTime.ButtonUp.TabIndex = 1
        Me.ud_agitator_EndTime.ButtonUp.Text = Nothing
        Me.ud_agitator_EndTime.ButtonUp.TextColor = System.Drawing.Color.White
        Me.ud_agitator_EndTime.ButtonUp.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_agitator_EndTime.ButtonUp.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_agitator_EndTime.ButtonUp.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_agitator_EndTime.ButtonUp.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        Me.ud_agitator_EndTime.DataSource = Nothing
        Me.ud_agitator_EndTime.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Bold)
        Me.ud_agitator_EndTime.FormatString = ""
        Me.ud_agitator_EndTime.Increment = New Decimal(New Integer() {1, 0, 0, 0})
        Me.ud_agitator_EndTime.LayoutStyle = SmartX.SmartUpDown.LAYOUTSTYPES.CUSTOM
        Me.ud_agitator_EndTime.Location = New System.Drawing.Point(159, 147)
        Me.ud_agitator_EndTime.Maximum = New Decimal(New Integer() {24, 0, 0, 0})
        Me.ud_agitator_EndTime.Minimum = New Decimal(New Integer() {0, 0, 0, 0})
        Me.ud_agitator_EndTime.Name = "ud_agitator_EndTime"
        Me.ud_agitator_EndTime.OverlapOptimize = True
        Me.ud_agitator_EndTime.RepeatInterval = 100
        Me.ud_agitator_EndTime.RepeatIntervalAccelerate = Nothing
        Me.ud_agitator_EndTime.SafeInterval = 100
        Me.ud_agitator_EndTime.SelectItemIndex = 0
        Me.ud_agitator_EndTime.Size = New System.Drawing.Size(158, 27)
        Me.ud_agitator_EndTime.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_agitator_EndTime.TabIndex = 100
        Me.ud_agitator_EndTime.Text = "0"
        Me.ud_agitator_EndTime.TextColor = System.Drawing.Color.Gold
        Me.ud_agitator_EndTime.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_agitator_EndTime.TextHAlign = SmartX.SmartUpDown.TextHorAlign.Right
        Me.ud_agitator_EndTime.TextHeight = 25
        Me.ud_agitator_EndTime.TextLabelBoundaryLine = True
        Me.ud_agitator_EndTime.TextLocation = New System.Drawing.Point(0, 0)
        Me.ud_agitator_EndTime.TextVAlign = SmartX.SmartUpDown.TextVerAlign.Middle
        Me.ud_agitator_EndTime.TextWidth = 41
        Me.ud_agitator_EndTime.Units = ""
        Me.ud_agitator_EndTime.UpDownButtonSize = 30
        Me.ud_agitator_EndTime.Value = New Decimal(New Integer() {18, 0, 0, 0})
        Me.ud_agitator_EndTime.ValueItems = Nothing
        '
        'btn_save_valve
        '
        Me.btn_save_valve.BackGround = Nothing
        Me.btn_save_valve.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_save_valve.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_save_valve.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_save_valve.ButtonImageAutoSize = True
        Me.btn_save_valve.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_save_valve.ButtonText = ""
        Me.btn_save_valve.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_save_valve.GroupID = 0
        Me.btn_save_valve.ImageDisable = Nothing
        Me.btn_save_valve.ImageDown = CType(resources.GetObject("btn_save_valve.ImageDown"), System.Drawing.Image)
        Me.btn_save_valve.ImageUp = CType(resources.GetObject("btn_save_valve.ImageUp"), System.Drawing.Image)
        Me.btn_save_valve.Location = New System.Drawing.Point(621, 408)
        Me.btn_save_valve.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_save_valve.Name = "btn_save_valve"
        Me.btn_save_valve.NestedClickEventPrevent = False
        Me.btn_save_valve.OutlinePixel = 2
        Me.btn_save_valve.OverlapOptimize = True
        Me.btn_save_valve.RepeatInterval = 200
        Me.btn_save_valve.RepeatIntervalAccelerate = Nothing
        Me.btn_save_valve.RoundSize = 10
        Me.btn_save_valve.SafeInterval = 200
        Me.btn_save_valve.Size = New System.Drawing.Size(75, 65)
        Me.btn_save_valve.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_save_valve.TabIndex = 99
        Me.btn_save_valve.Text = Nothing
        Me.btn_save_valve.TextColor = System.Drawing.Color.White
        Me.btn_save_valve.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_save_valve.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_save_valve.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_save_valve.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_back3
        '
        Me.btn_back3.BackGround = Nothing
        Me.btn_back3.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_back3.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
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
        Me.btn_back3.OutlinePixel = 2
        Me.btn_back3.OverlapOptimize = True
        Me.btn_back3.RepeatInterval = 200
        Me.btn_back3.RepeatIntervalAccelerate = Nothing
        Me.btn_back3.RoundSize = 10
        Me.btn_back3.SafeInterval = 200
        Me.btn_back3.Size = New System.Drawing.Size(93, 65)
        Me.btn_back3.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_back3.TabIndex = 98
        Me.btn_back3.Text = Nothing
        Me.btn_back3.TextColor = System.Drawing.Color.White
        Me.btn_back3.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_back3.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_back3.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_back3.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'ud_agitator_StartTime
        '
        Me.ud_agitator_StartTime.BackGround = Me.inner_SetValve
        Me.ud_agitator_StartTime.BackGroundColor = System.Drawing.Color.White
        Me.ud_agitator_StartTime.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_agitator_StartTime.BorderStyle = SmartX.SmartUpDown.BORDERSTYLES.FixedSingle
        '
        '
        '
        Me.ud_agitator_StartTime.ButtonDown.BackGround = Nothing
        Me.ud_agitator_StartTime.ButtonDown.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_agitator_StartTime.ButtonDown.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_agitator_StartTime.ButtonDown.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_agitator_StartTime.ButtonDown.ButtonImageAutoSize = False
        Me.ud_agitator_StartTime.ButtonDown.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_agitator_StartTime.ButtonDown.ButtonText = ""
        Me.ud_agitator_StartTime.ButtonDown.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_agitator_StartTime.ButtonDown.GroupID = 0
        Me.ud_agitator_StartTime.ButtonDown.ImageDisable = Nothing
        Me.ud_agitator_StartTime.ButtonDown.ImageDown = CType(resources.GetObject("resource.ImageDown46"), System.Drawing.Image)
        Me.ud_agitator_StartTime.ButtonDown.ImageUp = CType(resources.GetObject("resource.ImageUp46"), System.Drawing.Image)
        Me.ud_agitator_StartTime.ButtonDown.Location = New System.Drawing.Point(129, 0)
        Me.ud_agitator_StartTime.ButtonDown.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_agitator_StartTime.ButtonDown.Name = "SmartUpDown_m_butDown"
        Me.ud_agitator_StartTime.ButtonDown.NestedClickEventPrevent = False
        Me.ud_agitator_StartTime.ButtonDown.OutlinePixel = 1
        Me.ud_agitator_StartTime.ButtonDown.OverlapOptimize = True
        Me.ud_agitator_StartTime.ButtonDown.RepeatInterval = 100
        Me.ud_agitator_StartTime.ButtonDown.RepeatIntervalAccelerate = Nothing
        Me.ud_agitator_StartTime.ButtonDown.RoundSize = 10
        Me.ud_agitator_StartTime.ButtonDown.SafeInterval = 100
        Me.ud_agitator_StartTime.ButtonDown.Size = New System.Drawing.Size(30, 27)
        Me.ud_agitator_StartTime.ButtonDown.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_agitator_StartTime.ButtonDown.TabIndex = 0
        Me.ud_agitator_StartTime.ButtonDown.Text = Nothing
        Me.ud_agitator_StartTime.ButtonDown.TextColor = System.Drawing.Color.White
        Me.ud_agitator_StartTime.ButtonDown.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_agitator_StartTime.ButtonDown.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_agitator_StartTime.ButtonDown.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_agitator_StartTime.ButtonDown.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        '
        '
        Me.ud_agitator_StartTime.ButtonUp.BackGround = Nothing
        Me.ud_agitator_StartTime.ButtonUp.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_agitator_StartTime.ButtonUp.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_agitator_StartTime.ButtonUp.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_agitator_StartTime.ButtonUp.ButtonImageAutoSize = False
        Me.ud_agitator_StartTime.ButtonUp.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_agitator_StartTime.ButtonUp.ButtonText = ""
        Me.ud_agitator_StartTime.ButtonUp.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_agitator_StartTime.ButtonUp.GroupID = 0
        Me.ud_agitator_StartTime.ButtonUp.ImageDisable = Nothing
        Me.ud_agitator_StartTime.ButtonUp.ImageDown = CType(resources.GetObject("resource.ImageDown47"), System.Drawing.Image)
        Me.ud_agitator_StartTime.ButtonUp.ImageUp = CType(resources.GetObject("resource.ImageUp47"), System.Drawing.Image)
        Me.ud_agitator_StartTime.ButtonUp.Location = New System.Drawing.Point(97, 0)
        Me.ud_agitator_StartTime.ButtonUp.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_agitator_StartTime.ButtonUp.Name = "SmartUpDown_m_butUp"
        Me.ud_agitator_StartTime.ButtonUp.NestedClickEventPrevent = False
        Me.ud_agitator_StartTime.ButtonUp.OutlinePixel = 1
        Me.ud_agitator_StartTime.ButtonUp.OverlapOptimize = True
        Me.ud_agitator_StartTime.ButtonUp.RepeatInterval = 100
        Me.ud_agitator_StartTime.ButtonUp.RepeatIntervalAccelerate = Nothing
        Me.ud_agitator_StartTime.ButtonUp.RoundSize = 10
        Me.ud_agitator_StartTime.ButtonUp.SafeInterval = 100
        Me.ud_agitator_StartTime.ButtonUp.Size = New System.Drawing.Size(30, 27)
        Me.ud_agitator_StartTime.ButtonUp.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_agitator_StartTime.ButtonUp.TabIndex = 1
        Me.ud_agitator_StartTime.ButtonUp.Text = Nothing
        Me.ud_agitator_StartTime.ButtonUp.TextColor = System.Drawing.Color.White
        Me.ud_agitator_StartTime.ButtonUp.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_agitator_StartTime.ButtonUp.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_agitator_StartTime.ButtonUp.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_agitator_StartTime.ButtonUp.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        Me.ud_agitator_StartTime.DataSource = Nothing
        Me.ud_agitator_StartTime.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Bold)
        Me.ud_agitator_StartTime.FormatString = ""
        Me.ud_agitator_StartTime.Increment = New Decimal(New Integer() {1, 0, 0, 0})
        Me.ud_agitator_StartTime.LayoutStyle = SmartX.SmartUpDown.LAYOUTSTYPES.CUSTOM
        Me.ud_agitator_StartTime.Location = New System.Drawing.Point(159, 114)
        Me.ud_agitator_StartTime.Maximum = New Decimal(New Integer() {24, 0, 0, 0})
        Me.ud_agitator_StartTime.Minimum = New Decimal(New Integer() {0, 0, 0, 0})
        Me.ud_agitator_StartTime.Name = "ud_agitator_StartTime"
        Me.ud_agitator_StartTime.OverlapOptimize = True
        Me.ud_agitator_StartTime.RepeatInterval = 100
        Me.ud_agitator_StartTime.RepeatIntervalAccelerate = Nothing
        Me.ud_agitator_StartTime.SafeInterval = 100
        Me.ud_agitator_StartTime.SelectItemIndex = 0
        Me.ud_agitator_StartTime.Size = New System.Drawing.Size(158, 27)
        Me.ud_agitator_StartTime.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_agitator_StartTime.TabIndex = 59
        Me.ud_agitator_StartTime.Text = "0"
        Me.ud_agitator_StartTime.TextColor = System.Drawing.Color.Gold
        Me.ud_agitator_StartTime.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_agitator_StartTime.TextHAlign = SmartX.SmartUpDown.TextHorAlign.Right
        Me.ud_agitator_StartTime.TextHeight = 25
        Me.ud_agitator_StartTime.TextLabelBoundaryLine = True
        Me.ud_agitator_StartTime.TextLocation = New System.Drawing.Point(0, 0)
        Me.ud_agitator_StartTime.TextVAlign = SmartX.SmartUpDown.TextVerAlign.Middle
        Me.ud_agitator_StartTime.TextWidth = 41
        Me.ud_agitator_StartTime.Units = ""
        Me.ud_agitator_StartTime.UpDownButtonSize = 30
        Me.ud_agitator_StartTime.Value = New Decimal(New Integer() {8, 0, 0, 0})
        Me.ud_agitator_StartTime.ValueItems = Nothing
        '
        'innerForm_SetBase
        '
        Me.innerForm_SetBase.BackGroundFillStyle = SmartXUIBase.SmartUIControlFormBase.BackGroundFillStyles.SolidColor_BackGroundColor
        Me.innerForm_SetBase.BackImage = CType(resources.GetObject("innerForm_SetBase.BackImage"), System.Drawing.Image)
        Me.innerForm_SetBase.CenterLocation = False
        Me.innerForm_SetBase.Controls.Add(Me.radio_sensor_1)
        Me.innerForm_SetBase.Controls.Add(Me.radio_sensor_2)
        Me.innerForm_SetBase.Controls.Add(Me.btn_save_base)
        Me.innerForm_SetBase.Controls.Add(Me.btn_back1)
        Me.innerForm_SetBase.Controls.Add(Me.cb_sensor_3)
        Me.innerForm_SetBase.Controls.Add(Me.cb_sensor_2)
        Me.innerForm_SetBase.Controls.Add(Me.cb_sensor_1)
        Me.innerForm_SetBase.Controls.Add(Me.ud_supplyInterval)
        Me.innerForm_SetBase.Controls.Add(Me.radio_monitorPhSensor_N)
        Me.innerForm_SetBase.Controls.Add(Me.radio_monitorPhSensor_Y)
        Me.innerForm_SetBase.Controls.Add(Me.radio_SupplyCycle_2)
        Me.innerForm_SetBase.Controls.Add(Me.radio_SupplyCycle_1)
        Me.innerForm_SetBase.Controls.Add(Me.radio_supply_sec)
        Me.innerForm_SetBase.Controls.Add(Me.radio_supply_min)
        Me.innerForm_SetBase.Controls.Add(Me.radio_decimapoint_2)
        Me.innerForm_SetBase.Controls.Add(Me.radio_decimapoint_1)
        Me.innerForm_SetBase.Controls.Add(Me.radio_Insolation_N)
        Me.innerForm_SetBase.Controls.Add(Me.radio_Insolation_Y)
        Me.innerForm_SetBase.Controls.Add(Me.radio_FlowMeter_N)
        Me.innerForm_SetBase.Controls.Add(Me.radio_FlowMeter_Y)
        Me.innerForm_SetBase.Controls.Add(Me.datepicker_harvestDate)
        Me.innerForm_SetBase.Controls.Add(Me.datepicker_plantDate)
        Me.innerForm_SetBase.Controls.Add(Me.ud_Line_1_cnt)
        Me.innerForm_SetBase.Controls.Add(Me.radio_Eline_3)
        Me.innerForm_SetBase.Controls.Add(Me.radio_Eline_2)
        Me.innerForm_SetBase.Controls.Add(Me.radio_Dline_4)
        Me.innerForm_SetBase.Controls.Add(Me.radio_Dline_3)
        Me.innerForm_SetBase.Controls.Add(Me.radio_Dline_2)
        Me.innerForm_SetBase.Controls.Add(Me.radio_Eline_1)
        Me.innerForm_SetBase.Controls.Add(Me.radio_Dline_1)
        Me.innerForm_SetBase.Controls.Add(Me.radio_Cline_2)
        Me.innerForm_SetBase.Controls.Add(Me.radio_Cline_1)
        Me.innerForm_SetBase.Controls.Add(Me.radio_Bline_1)
        Me.innerForm_SetBase.Controls.Add(Me.radio_Aline_1)
        Me.innerForm_SetBase.Controls.Add(Me.radio_200)
        Me.innerForm_SetBase.Controls.Add(Me.radio_150)
        Me.innerForm_SetBase.Controls.Add(Me.radio_100)
        Me.innerForm_SetBase.Controls.Add(Me.ud_Area2_2_cnt)
        Me.innerForm_SetBase.Controls.Add(Me.ud_Area2_1_cnt)
        Me.innerForm_SetBase.Controls.Add(Me.cb_AreaControl)
        Me.innerForm_SetBase.Controls.Add(Me.SmartLabel7)
        Me.innerForm_SetBase.GradationColorBottom = System.Drawing.Color.Gray
        Me.innerForm_SetBase.GradationColorTop = System.Drawing.Color.White
        Me.innerForm_SetBase.LCDDirection = SmartXUIBase.SmartUIControlFormBase.LCDDIRECTIONS.HORIZONTAL
        Me.innerForm_SetBase.LCDSize = SmartXUIBase.SmartUIControlFormBase.LCDRESOLUTION.LCD800X480
        Me.innerForm_SetBase.Location = New System.Drawing.Point(820, 0)
        Me.innerForm_SetBase.Mode = SmartXUIBase.SmartUIControlFormBase.RUNMODE.DEVELOPER
        Me.innerForm_SetBase.Name = "innerForm_SetBase"
        Me.innerForm_SetBase.PasswordDialog.AdminPassword = "123"
        Me.innerForm_SetBase.PasswordDialog.Title = "관리자 비밀번호를 입력하세요"
        Me.innerForm_SetBase.Size = New System.Drawing.Size(800, 480)
        Me.innerForm_SetBase.SpecialFunctionClickMode = SmartXUIBase.SmartUIControlFormBase.SpecialFunctionClickModeType.SpecialFunctionClickEvent
        Me.innerForm_SetBase.SpecialFunctionClickPointSize = 100
        '
        'radio_sensor_1
        '
        Me.radio_sensor_1.BackGround = Me.innerForm_SetBase
        Me.radio_sensor_1.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_sensor_1.Checked = False
        Me.radio_sensor_1.GroupID = 22
        Me.radio_sensor_1.ImageCheckRadioButton = Nothing
        Me.radio_sensor_1.ImageUnCheckRadioButton = Nothing
        Me.radio_sensor_1.Location = New System.Drawing.Point(640, 319)
        Me.radio_sensor_1.Name = "radio_sensor_1"
        Me.radio_sensor_1.OutputOnly = False
        Me.radio_sensor_1.OverlapOptimize = True
        Me.radio_sensor_1.RadioBackColor = System.Drawing.Color.White
        Me.radio_sensor_1.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_sensor_1.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_sensor_1.RadioSymbolSize = 16
        Me.radio_sensor_1.Shadow = False
        Me.radio_sensor_1.Size = New System.Drawing.Size(116, 19)
        Me.radio_sensor_1.TabIndex = 101
        Me.radio_sensor_1.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_sensor_1.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_sensor_1.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_sensor_2
        '
        Me.radio_sensor_2.BackGround = Me.innerForm_SetBase
        Me.radio_sensor_2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_sensor_2.Checked = False
        Me.radio_sensor_2.GroupID = 22
        Me.radio_sensor_2.ImageCheckRadioButton = Nothing
        Me.radio_sensor_2.ImageUnCheckRadioButton = Nothing
        Me.radio_sensor_2.Location = New System.Drawing.Point(638, 373)
        Me.radio_sensor_2.Name = "radio_sensor_2"
        Me.radio_sensor_2.OutputOnly = False
        Me.radio_sensor_2.OverlapOptimize = True
        Me.radio_sensor_2.RadioBackColor = System.Drawing.Color.White
        Me.radio_sensor_2.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_sensor_2.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_sensor_2.RadioSymbolSize = 16
        Me.radio_sensor_2.Shadow = False
        Me.radio_sensor_2.Size = New System.Drawing.Size(93, 19)
        Me.radio_sensor_2.TabIndex = 100
        Me.radio_sensor_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_sensor_2.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_sensor_2.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'btn_save_base
        '
        Me.btn_save_base.BackGround = Nothing
        Me.btn_save_base.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_save_base.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_save_base.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_save_base.ButtonImageAutoSize = True
        Me.btn_save_base.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_save_base.ButtonText = ""
        Me.btn_save_base.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_save_base.GroupID = 0
        Me.btn_save_base.ImageDisable = Nothing
        Me.btn_save_base.ImageDown = CType(resources.GetObject("btn_save_base.ImageDown"), System.Drawing.Image)
        Me.btn_save_base.ImageUp = CType(resources.GetObject("btn_save_base.ImageUp"), System.Drawing.Image)
        Me.btn_save_base.Location = New System.Drawing.Point(621, 408)
        Me.btn_save_base.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.btn_save_base.Name = "btn_save_base"
        Me.btn_save_base.NestedClickEventPrevent = False
        Me.btn_save_base.OutlinePixel = 2
        Me.btn_save_base.OverlapOptimize = True
        Me.btn_save_base.RepeatInterval = 200
        Me.btn_save_base.RepeatIntervalAccelerate = Nothing
        Me.btn_save_base.RoundSize = 10
        Me.btn_save_base.SafeInterval = 200
        Me.btn_save_base.Size = New System.Drawing.Size(75, 65)
        Me.btn_save_base.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_save_base.TabIndex = 99
        Me.btn_save_base.Text = Nothing
        Me.btn_save_base.TextColor = System.Drawing.Color.White
        Me.btn_save_base.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_save_base.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_save_base.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_save_base.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_back1
        '
        Me.btn_back1.BackGround = Nothing
        Me.btn_back1.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_back1.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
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
        Me.btn_back1.OutlinePixel = 2
        Me.btn_back1.OverlapOptimize = True
        Me.btn_back1.RepeatInterval = 200
        Me.btn_back1.RepeatIntervalAccelerate = Nothing
        Me.btn_back1.RoundSize = 10
        Me.btn_back1.SafeInterval = 200
        Me.btn_back1.Size = New System.Drawing.Size(93, 65)
        Me.btn_back1.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_back1.TabIndex = 98
        Me.btn_back1.Text = Nothing
        Me.btn_back1.TextColor = System.Drawing.Color.White
        Me.btn_back1.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_back1.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_back1.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_back1.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'cb_sensor_3
        '
        Me.cb_sensor_3.BackGround = Me.innerForm_SetBase
        Me.cb_sensor_3.BackGroundColor = System.Drawing.Color.White
        Me.cb_sensor_3.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_sensor_3.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_sensor_3.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_sensor_3.CheckBoxSymbolSize = 18
        Me.cb_sensor_3.Checked = False
        Me.cb_sensor_3.CheckLineWidth = 3
        Me.cb_sensor_3.ImageCheckBox = Nothing
        Me.cb_sensor_3.ImageUnCheckBox = Nothing
        Me.cb_sensor_3.Location = New System.Drawing.Point(638, 285)
        Me.cb_sensor_3.Name = "cb_sensor_3"
        Me.cb_sensor_3.OverlapOptimize = True
        Me.cb_sensor_3.Size = New System.Drawing.Size(79, 22)
        Me.cb_sensor_3.TabIndex = 94
        Me.cb_sensor_3.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_sensor_3.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_sensor_3.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_sensor_2
        '
        Me.cb_sensor_2.BackGround = Me.innerForm_SetBase
        Me.cb_sensor_2.BackGroundColor = System.Drawing.Color.White
        Me.cb_sensor_2.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_sensor_2.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_sensor_2.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_sensor_2.CheckBoxSymbolSize = 18
        Me.cb_sensor_2.Checked = False
        Me.cb_sensor_2.CheckLineWidth = 3
        Me.cb_sensor_2.ImageCheckBox = Nothing
        Me.cb_sensor_2.ImageUnCheckBox = Nothing
        Me.cb_sensor_2.Location = New System.Drawing.Point(483, 346)
        Me.cb_sensor_2.Name = "cb_sensor_2"
        Me.cb_sensor_2.OverlapOptimize = True
        Me.cb_sensor_2.Size = New System.Drawing.Size(79, 34)
        Me.cb_sensor_2.TabIndex = 93
        Me.cb_sensor_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_sensor_2.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_sensor_2.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'cb_sensor_1
        '
        Me.cb_sensor_1.BackGround = Me.innerForm_SetBase
        Me.cb_sensor_1.BackGroundColor = System.Drawing.Color.White
        Me.cb_sensor_1.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_sensor_1.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_sensor_1.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_sensor_1.CheckBoxSymbolSize = 18
        Me.cb_sensor_1.Checked = False
        Me.cb_sensor_1.CheckLineWidth = 3
        Me.cb_sensor_1.ImageCheckBox = Nothing
        Me.cb_sensor_1.ImageUnCheckBox = Nothing
        Me.cb_sensor_1.Location = New System.Drawing.Point(483, 285)
        Me.cb_sensor_1.Name = "cb_sensor_1"
        Me.cb_sensor_1.OverlapOptimize = True
        Me.cb_sensor_1.Size = New System.Drawing.Size(79, 34)
        Me.cb_sensor_1.TabIndex = 91
        Me.cb_sensor_1.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_sensor_1.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_sensor_1.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'ud_supplyInterval
        '
        Me.ud_supplyInterval.BackGround = Me.innerForm_SetBase
        Me.ud_supplyInterval.BackGroundColor = System.Drawing.Color.White
        Me.ud_supplyInterval.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_supplyInterval.BorderStyle = SmartX.SmartUpDown.BORDERSTYLES.FixedSingle
        '
        '
        '
        Me.ud_supplyInterval.ButtonDown.BackGround = Nothing
        Me.ud_supplyInterval.ButtonDown.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_supplyInterval.ButtonDown.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_supplyInterval.ButtonDown.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_supplyInterval.ButtonDown.ButtonImageAutoSize = False
        Me.ud_supplyInterval.ButtonDown.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_supplyInterval.ButtonDown.ButtonText = ""
        Me.ud_supplyInterval.ButtonDown.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_supplyInterval.ButtonDown.GroupID = 0
        Me.ud_supplyInterval.ButtonDown.ImageDisable = Nothing
        Me.ud_supplyInterval.ButtonDown.ImageDown = CType(resources.GetObject("resource.ImageDown48"), System.Drawing.Image)
        Me.ud_supplyInterval.ButtonDown.ImageUp = CType(resources.GetObject("resource.ImageUp48"), System.Drawing.Image)
        Me.ud_supplyInterval.ButtonDown.Location = New System.Drawing.Point(83, 0)
        Me.ud_supplyInterval.ButtonDown.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_supplyInterval.ButtonDown.Name = "SmartUpDown_m_butDown"
        Me.ud_supplyInterval.ButtonDown.NestedClickEventPrevent = False
        Me.ud_supplyInterval.ButtonDown.OutlinePixel = 1
        Me.ud_supplyInterval.ButtonDown.OverlapOptimize = True
        Me.ud_supplyInterval.ButtonDown.RepeatInterval = 100
        Me.ud_supplyInterval.ButtonDown.RepeatIntervalAccelerate = Nothing
        Me.ud_supplyInterval.ButtonDown.RoundSize = 10
        Me.ud_supplyInterval.ButtonDown.SafeInterval = 100
        Me.ud_supplyInterval.ButtonDown.Size = New System.Drawing.Size(30, 27)
        Me.ud_supplyInterval.ButtonDown.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_supplyInterval.ButtonDown.TabIndex = 0
        Me.ud_supplyInterval.ButtonDown.Text = Nothing
        Me.ud_supplyInterval.ButtonDown.TextColor = System.Drawing.Color.White
        Me.ud_supplyInterval.ButtonDown.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_supplyInterval.ButtonDown.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_supplyInterval.ButtonDown.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_supplyInterval.ButtonDown.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        '
        '
        Me.ud_supplyInterval.ButtonUp.BackGround = Nothing
        Me.ud_supplyInterval.ButtonUp.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_supplyInterval.ButtonUp.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_supplyInterval.ButtonUp.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_supplyInterval.ButtonUp.ButtonImageAutoSize = False
        Me.ud_supplyInterval.ButtonUp.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_supplyInterval.ButtonUp.ButtonText = ""
        Me.ud_supplyInterval.ButtonUp.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_supplyInterval.ButtonUp.GroupID = 0
        Me.ud_supplyInterval.ButtonUp.ImageDisable = Nothing
        Me.ud_supplyInterval.ButtonUp.ImageDown = CType(resources.GetObject("resource.ImageDown49"), System.Drawing.Image)
        Me.ud_supplyInterval.ButtonUp.ImageUp = CType(resources.GetObject("resource.ImageUp49"), System.Drawing.Image)
        Me.ud_supplyInterval.ButtonUp.Location = New System.Drawing.Point(51, 0)
        Me.ud_supplyInterval.ButtonUp.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_supplyInterval.ButtonUp.Name = "SmartUpDown_m_butUp"
        Me.ud_supplyInterval.ButtonUp.NestedClickEventPrevent = False
        Me.ud_supplyInterval.ButtonUp.OutlinePixel = 1
        Me.ud_supplyInterval.ButtonUp.OverlapOptimize = True
        Me.ud_supplyInterval.ButtonUp.RepeatInterval = 100
        Me.ud_supplyInterval.ButtonUp.RepeatIntervalAccelerate = Nothing
        Me.ud_supplyInterval.ButtonUp.RoundSize = 10
        Me.ud_supplyInterval.ButtonUp.SafeInterval = 100
        Me.ud_supplyInterval.ButtonUp.Size = New System.Drawing.Size(30, 27)
        Me.ud_supplyInterval.ButtonUp.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_supplyInterval.ButtonUp.TabIndex = 1
        Me.ud_supplyInterval.ButtonUp.Text = Nothing
        Me.ud_supplyInterval.ButtonUp.TextColor = System.Drawing.Color.White
        Me.ud_supplyInterval.ButtonUp.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_supplyInterval.ButtonUp.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_supplyInterval.ButtonUp.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_supplyInterval.ButtonUp.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        Me.ud_supplyInterval.DataSource = Nothing
        Me.ud_supplyInterval.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Bold)
        Me.ud_supplyInterval.FormatString = ""
        Me.ud_supplyInterval.Increment = New Decimal(New Integer() {1, 0, 0, 0})
        Me.ud_supplyInterval.LayoutStyle = SmartX.SmartUpDown.LAYOUTSTYPES.CUSTOM
        Me.ud_supplyInterval.Location = New System.Drawing.Point(678, 219)
        Me.ud_supplyInterval.Maximum = New Decimal(New Integer() {15, 0, 0, 0})
        Me.ud_supplyInterval.Minimum = New Decimal(New Integer() {2, 0, 0, 0})
        Me.ud_supplyInterval.Name = "ud_supplyInterval"
        Me.ud_supplyInterval.OverlapOptimize = True
        Me.ud_supplyInterval.RepeatInterval = 100
        Me.ud_supplyInterval.RepeatIntervalAccelerate = Nothing
        Me.ud_supplyInterval.SafeInterval = 100
        Me.ud_supplyInterval.SelectItemIndex = 0
        Me.ud_supplyInterval.Size = New System.Drawing.Size(115, 27)
        Me.ud_supplyInterval.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_supplyInterval.TabIndex = 90
        Me.ud_supplyInterval.Text = "0"
        Me.ud_supplyInterval.TextColor = System.Drawing.Color.Gold
        Me.ud_supplyInterval.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_supplyInterval.TextHAlign = SmartX.SmartUpDown.TextHorAlign.Right
        Me.ud_supplyInterval.TextHeight = 25
        Me.ud_supplyInterval.TextLabelBoundaryLine = True
        Me.ud_supplyInterval.TextLocation = New System.Drawing.Point(0, 0)
        Me.ud_supplyInterval.TextVAlign = SmartX.SmartUpDown.TextVerAlign.Middle
        Me.ud_supplyInterval.TextWidth = 36
        Me.ud_supplyInterval.Units = ""
        Me.ud_supplyInterval.UpDownButtonSize = 30
        Me.ud_supplyInterval.Value = New Decimal(New Integer() {2, 0, 0, 0})
        Me.ud_supplyInterval.ValueItems = Nothing
        '
        'radio_monitorPhSensor_N
        '
        Me.radio_monitorPhSensor_N.BackGround = Me.innerForm_SetBase
        Me.radio_monitorPhSensor_N.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_monitorPhSensor_N.Checked = True
        Me.radio_monitorPhSensor_N.GroupID = 11
        Me.radio_monitorPhSensor_N.ImageCheckRadioButton = Nothing
        Me.radio_monitorPhSensor_N.ImageUnCheckRadioButton = Nothing
        Me.radio_monitorPhSensor_N.Location = New System.Drawing.Point(595, 250)
        Me.radio_monitorPhSensor_N.Name = "radio_monitorPhSensor_N"
        Me.radio_monitorPhSensor_N.OutputOnly = False
        Me.radio_monitorPhSensor_N.OverlapOptimize = True
        Me.radio_monitorPhSensor_N.RadioBackColor = System.Drawing.Color.White
        Me.radio_monitorPhSensor_N.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_monitorPhSensor_N.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_monitorPhSensor_N.RadioSymbolSize = 18
        Me.radio_monitorPhSensor_N.Shadow = False
        Me.radio_monitorPhSensor_N.Size = New System.Drawing.Size(52, 23)
        Me.radio_monitorPhSensor_N.TabIndex = 89
        Me.radio_monitorPhSensor_N.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_monitorPhSensor_N.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_monitorPhSensor_N.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_monitorPhSensor_Y
        '
        Me.radio_monitorPhSensor_Y.BackGround = Me.innerForm_SetBase
        Me.radio_monitorPhSensor_Y.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_monitorPhSensor_Y.Checked = False
        Me.radio_monitorPhSensor_Y.GroupID = 11
        Me.radio_monitorPhSensor_Y.ImageCheckRadioButton = Nothing
        Me.radio_monitorPhSensor_Y.ImageUnCheckRadioButton = Nothing
        Me.radio_monitorPhSensor_Y.Location = New System.Drawing.Point(528, 250)
        Me.radio_monitorPhSensor_Y.Name = "radio_monitorPhSensor_Y"
        Me.radio_monitorPhSensor_Y.OutputOnly = False
        Me.radio_monitorPhSensor_Y.OverlapOptimize = True
        Me.radio_monitorPhSensor_Y.RadioBackColor = System.Drawing.Color.White
        Me.radio_monitorPhSensor_Y.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_monitorPhSensor_Y.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_monitorPhSensor_Y.RadioSymbolSize = 18
        Me.radio_monitorPhSensor_Y.Shadow = False
        Me.radio_monitorPhSensor_Y.Size = New System.Drawing.Size(52, 23)
        Me.radio_monitorPhSensor_Y.TabIndex = 88
        Me.radio_monitorPhSensor_Y.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_monitorPhSensor_Y.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_monitorPhSensor_Y.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_SupplyCycle_2
        '
        Me.radio_SupplyCycle_2.BackGround = Me.innerForm_SetBase
        Me.radio_SupplyCycle_2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_SupplyCycle_2.Checked = False
        Me.radio_SupplyCycle_2.GroupID = 10
        Me.radio_SupplyCycle_2.ImageCheckRadioButton = Nothing
        Me.radio_SupplyCycle_2.ImageUnCheckRadioButton = Nothing
        Me.radio_SupplyCycle_2.Location = New System.Drawing.Point(595, 221)
        Me.radio_SupplyCycle_2.Name = "radio_SupplyCycle_2"
        Me.radio_SupplyCycle_2.OutputOnly = False
        Me.radio_SupplyCycle_2.OverlapOptimize = True
        Me.radio_SupplyCycle_2.RadioBackColor = System.Drawing.Color.White
        Me.radio_SupplyCycle_2.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_SupplyCycle_2.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_SupplyCycle_2.RadioSymbolSize = 18
        Me.radio_SupplyCycle_2.Shadow = False
        Me.radio_SupplyCycle_2.Size = New System.Drawing.Size(52, 23)
        Me.radio_SupplyCycle_2.TabIndex = 87
        Me.radio_SupplyCycle_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_SupplyCycle_2.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_SupplyCycle_2.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_SupplyCycle_1
        '
        Me.radio_SupplyCycle_1.BackGround = Me.innerForm_SetBase
        Me.radio_SupplyCycle_1.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_SupplyCycle_1.Checked = True
        Me.radio_SupplyCycle_1.GroupID = 10
        Me.radio_SupplyCycle_1.ImageCheckRadioButton = Nothing
        Me.radio_SupplyCycle_1.ImageUnCheckRadioButton = Nothing
        Me.radio_SupplyCycle_1.Location = New System.Drawing.Point(528, 221)
        Me.radio_SupplyCycle_1.Name = "radio_SupplyCycle_1"
        Me.radio_SupplyCycle_1.OutputOnly = False
        Me.radio_SupplyCycle_1.OverlapOptimize = True
        Me.radio_SupplyCycle_1.RadioBackColor = System.Drawing.Color.White
        Me.radio_SupplyCycle_1.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_SupplyCycle_1.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_SupplyCycle_1.RadioSymbolSize = 18
        Me.radio_SupplyCycle_1.Shadow = False
        Me.radio_SupplyCycle_1.Size = New System.Drawing.Size(52, 23)
        Me.radio_SupplyCycle_1.TabIndex = 86
        Me.radio_SupplyCycle_1.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_SupplyCycle_1.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_SupplyCycle_1.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_supply_sec
        '
        Me.radio_supply_sec.BackGround = Me.innerForm_SetBase
        Me.radio_supply_sec.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_supply_sec.Checked = True
        Me.radio_supply_sec.GroupID = 9
        Me.radio_supply_sec.ImageCheckRadioButton = Nothing
        Me.radio_supply_sec.ImageUnCheckRadioButton = Nothing
        Me.radio_supply_sec.Location = New System.Drawing.Point(595, 192)
        Me.radio_supply_sec.Name = "radio_supply_sec"
        Me.radio_supply_sec.OutputOnly = False
        Me.radio_supply_sec.OverlapOptimize = True
        Me.radio_supply_sec.RadioBackColor = System.Drawing.Color.White
        Me.radio_supply_sec.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_supply_sec.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_supply_sec.RadioSymbolSize = 18
        Me.radio_supply_sec.Shadow = False
        Me.radio_supply_sec.Size = New System.Drawing.Size(52, 23)
        Me.radio_supply_sec.TabIndex = 85
        Me.radio_supply_sec.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_supply_sec.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_supply_sec.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_supply_min
        '
        Me.radio_supply_min.BackGround = Me.innerForm_SetBase
        Me.radio_supply_min.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_supply_min.Checked = False
        Me.radio_supply_min.GroupID = 9
        Me.radio_supply_min.ImageCheckRadioButton = Nothing
        Me.radio_supply_min.ImageUnCheckRadioButton = Nothing
        Me.radio_supply_min.Location = New System.Drawing.Point(528, 192)
        Me.radio_supply_min.Name = "radio_supply_min"
        Me.radio_supply_min.OutputOnly = False
        Me.radio_supply_min.OverlapOptimize = True
        Me.radio_supply_min.RadioBackColor = System.Drawing.Color.White
        Me.radio_supply_min.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_supply_min.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_supply_min.RadioSymbolSize = 18
        Me.radio_supply_min.Shadow = False
        Me.radio_supply_min.Size = New System.Drawing.Size(52, 23)
        Me.radio_supply_min.TabIndex = 84
        Me.radio_supply_min.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_supply_min.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_supply_min.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_decimapoint_2
        '
        Me.radio_decimapoint_2.BackGround = Me.innerForm_SetBase
        Me.radio_decimapoint_2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_decimapoint_2.Checked = False
        Me.radio_decimapoint_2.GroupID = 8
        Me.radio_decimapoint_2.ImageCheckRadioButton = Nothing
        Me.radio_decimapoint_2.ImageUnCheckRadioButton = Nothing
        Me.radio_decimapoint_2.Location = New System.Drawing.Point(595, 163)
        Me.radio_decimapoint_2.Name = "radio_decimapoint_2"
        Me.radio_decimapoint_2.OutputOnly = False
        Me.radio_decimapoint_2.OverlapOptimize = True
        Me.radio_decimapoint_2.RadioBackColor = System.Drawing.Color.White
        Me.radio_decimapoint_2.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_decimapoint_2.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_decimapoint_2.RadioSymbolSize = 18
        Me.radio_decimapoint_2.Shadow = False
        Me.radio_decimapoint_2.Size = New System.Drawing.Size(52, 23)
        Me.radio_decimapoint_2.TabIndex = 83
        Me.radio_decimapoint_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_decimapoint_2.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_decimapoint_2.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_decimapoint_1
        '
        Me.radio_decimapoint_1.BackGround = Me.innerForm_SetBase
        Me.radio_decimapoint_1.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_decimapoint_1.Checked = True
        Me.radio_decimapoint_1.GroupID = 8
        Me.radio_decimapoint_1.ImageCheckRadioButton = Nothing
        Me.radio_decimapoint_1.ImageUnCheckRadioButton = Nothing
        Me.radio_decimapoint_1.Location = New System.Drawing.Point(528, 163)
        Me.radio_decimapoint_1.Name = "radio_decimapoint_1"
        Me.radio_decimapoint_1.OutputOnly = False
        Me.radio_decimapoint_1.OverlapOptimize = True
        Me.radio_decimapoint_1.RadioBackColor = System.Drawing.Color.White
        Me.radio_decimapoint_1.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_decimapoint_1.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_decimapoint_1.RadioSymbolSize = 18
        Me.radio_decimapoint_1.Shadow = False
        Me.radio_decimapoint_1.Size = New System.Drawing.Size(52, 23)
        Me.radio_decimapoint_1.TabIndex = 82
        Me.radio_decimapoint_1.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_decimapoint_1.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_decimapoint_1.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_Insolation_N
        '
        Me.radio_Insolation_N.BackGround = Me.innerForm_SetBase
        Me.radio_Insolation_N.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_Insolation_N.Checked = True
        Me.radio_Insolation_N.GroupID = 7
        Me.radio_Insolation_N.ImageCheckRadioButton = Nothing
        Me.radio_Insolation_N.ImageUnCheckRadioButton = Nothing
        Me.radio_Insolation_N.Location = New System.Drawing.Point(595, 134)
        Me.radio_Insolation_N.Name = "radio_Insolation_N"
        Me.radio_Insolation_N.OutputOnly = False
        Me.radio_Insolation_N.OverlapOptimize = True
        Me.radio_Insolation_N.RadioBackColor = System.Drawing.Color.White
        Me.radio_Insolation_N.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_Insolation_N.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_Insolation_N.RadioSymbolSize = 18
        Me.radio_Insolation_N.Shadow = False
        Me.radio_Insolation_N.Size = New System.Drawing.Size(52, 23)
        Me.radio_Insolation_N.TabIndex = 81
        Me.radio_Insolation_N.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_Insolation_N.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_Insolation_N.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_Insolation_Y
        '
        Me.radio_Insolation_Y.BackGround = Me.innerForm_SetBase
        Me.radio_Insolation_Y.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_Insolation_Y.Checked = False
        Me.radio_Insolation_Y.GroupID = 7
        Me.radio_Insolation_Y.ImageCheckRadioButton = Nothing
        Me.radio_Insolation_Y.ImageUnCheckRadioButton = Nothing
        Me.radio_Insolation_Y.Location = New System.Drawing.Point(528, 134)
        Me.radio_Insolation_Y.Name = "radio_Insolation_Y"
        Me.radio_Insolation_Y.OutputOnly = False
        Me.radio_Insolation_Y.OverlapOptimize = True
        Me.radio_Insolation_Y.RadioBackColor = System.Drawing.Color.White
        Me.radio_Insolation_Y.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_Insolation_Y.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_Insolation_Y.RadioSymbolSize = 18
        Me.radio_Insolation_Y.Shadow = False
        Me.radio_Insolation_Y.Size = New System.Drawing.Size(52, 23)
        Me.radio_Insolation_Y.TabIndex = 80
        Me.radio_Insolation_Y.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_Insolation_Y.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_Insolation_Y.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_FlowMeter_N
        '
        Me.radio_FlowMeter_N.BackGround = Me.innerForm_SetBase
        Me.radio_FlowMeter_N.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_FlowMeter_N.Checked = True
        Me.radio_FlowMeter_N.GroupID = 6
        Me.radio_FlowMeter_N.ImageCheckRadioButton = Nothing
        Me.radio_FlowMeter_N.ImageUnCheckRadioButton = Nothing
        Me.radio_FlowMeter_N.Location = New System.Drawing.Point(595, 105)
        Me.radio_FlowMeter_N.Name = "radio_FlowMeter_N"
        Me.radio_FlowMeter_N.OutputOnly = False
        Me.radio_FlowMeter_N.OverlapOptimize = True
        Me.radio_FlowMeter_N.RadioBackColor = System.Drawing.Color.White
        Me.radio_FlowMeter_N.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_FlowMeter_N.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_FlowMeter_N.RadioSymbolSize = 18
        Me.radio_FlowMeter_N.Shadow = False
        Me.radio_FlowMeter_N.Size = New System.Drawing.Size(52, 23)
        Me.radio_FlowMeter_N.TabIndex = 79
        Me.radio_FlowMeter_N.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_FlowMeter_N.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_FlowMeter_N.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_FlowMeter_Y
        '
        Me.radio_FlowMeter_Y.BackGround = Me.innerForm_SetBase
        Me.radio_FlowMeter_Y.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_FlowMeter_Y.Checked = False
        Me.radio_FlowMeter_Y.GroupID = 6
        Me.radio_FlowMeter_Y.ImageCheckRadioButton = Nothing
        Me.radio_FlowMeter_Y.ImageUnCheckRadioButton = Nothing
        Me.radio_FlowMeter_Y.Location = New System.Drawing.Point(528, 105)
        Me.radio_FlowMeter_Y.Name = "radio_FlowMeter_Y"
        Me.radio_FlowMeter_Y.OutputOnly = False
        Me.radio_FlowMeter_Y.OverlapOptimize = True
        Me.radio_FlowMeter_Y.RadioBackColor = System.Drawing.Color.White
        Me.radio_FlowMeter_Y.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_FlowMeter_Y.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_FlowMeter_Y.RadioSymbolSize = 18
        Me.radio_FlowMeter_Y.Shadow = False
        Me.radio_FlowMeter_Y.Size = New System.Drawing.Size(52, 23)
        Me.radio_FlowMeter_Y.TabIndex = 78
        Me.radio_FlowMeter_Y.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_FlowMeter_Y.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_FlowMeter_Y.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'datepicker_harvestDate
        '
        Me.datepicker_harvestDate.CalendarFont = New System.Drawing.Font("Tahoma", 11.0!, System.Drawing.FontStyle.Regular)
        Me.datepicker_harvestDate.Font = New System.Drawing.Font("Tahoma", 11.0!, System.Drawing.FontStyle.Regular)
        Me.datepicker_harvestDate.Location = New System.Drawing.Point(531, 75)
        Me.datepicker_harvestDate.Name = "datepicker_harvestDate"
        Me.datepicker_harvestDate.Size = New System.Drawing.Size(144, 25)
        Me.datepicker_harvestDate.TabIndex = 77
        Me.datepicker_harvestDate.Value = New Date(2021, 3, 11, 0, 0, 0, 0)
        '
        'datepicker_plantDate
        '
        Me.datepicker_plantDate.CalendarFont = New System.Drawing.Font("Tahoma", 11.0!, System.Drawing.FontStyle.Regular)
        Me.datepicker_plantDate.Font = New System.Drawing.Font("Tahoma", 11.0!, System.Drawing.FontStyle.Regular)
        Me.datepicker_plantDate.Location = New System.Drawing.Point(531, 46)
        Me.datepicker_plantDate.Name = "datepicker_plantDate"
        Me.datepicker_plantDate.Size = New System.Drawing.Size(144, 25)
        Me.datepicker_plantDate.TabIndex = 76
        Me.datepicker_plantDate.Value = New Date(2021, 3, 11, 0, 0, 0, 0)
        '
        'ud_Line_1_cnt
        '
        Me.ud_Line_1_cnt.BackGround = Me.innerForm_SetBase
        Me.ud_Line_1_cnt.BackGroundColor = System.Drawing.Color.White
        Me.ud_Line_1_cnt.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_Line_1_cnt.BorderStyle = SmartX.SmartUpDown.BORDERSTYLES.FixedSingle
        '
        '
        '
        Me.ud_Line_1_cnt.ButtonDown.BackGround = Nothing
        Me.ud_Line_1_cnt.ButtonDown.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_Line_1_cnt.ButtonDown.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_Line_1_cnt.ButtonDown.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_Line_1_cnt.ButtonDown.ButtonImageAutoSize = False
        Me.ud_Line_1_cnt.ButtonDown.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_Line_1_cnt.ButtonDown.ButtonText = ""
        Me.ud_Line_1_cnt.ButtonDown.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_Line_1_cnt.ButtonDown.GroupID = 0
        Me.ud_Line_1_cnt.ButtonDown.ImageDisable = Nothing
        Me.ud_Line_1_cnt.ButtonDown.ImageDown = CType(resources.GetObject("resource.ImageDown50"), System.Drawing.Image)
        Me.ud_Line_1_cnt.ButtonDown.ImageUp = CType(resources.GetObject("resource.ImageUp50"), System.Drawing.Image)
        Me.ud_Line_1_cnt.ButtonDown.Location = New System.Drawing.Point(69, 1)
        Me.ud_Line_1_cnt.ButtonDown.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_Line_1_cnt.ButtonDown.Name = "SmartUpDown_m_butDown"
        Me.ud_Line_1_cnt.ButtonDown.NestedClickEventPrevent = False
        Me.ud_Line_1_cnt.ButtonDown.OutlinePixel = 1
        Me.ud_Line_1_cnt.ButtonDown.OverlapOptimize = True
        Me.ud_Line_1_cnt.ButtonDown.RepeatInterval = 100
        Me.ud_Line_1_cnt.ButtonDown.RepeatIntervalAccelerate = Nothing
        Me.ud_Line_1_cnt.ButtonDown.RoundSize = 10
        Me.ud_Line_1_cnt.ButtonDown.SafeInterval = 100
        Me.ud_Line_1_cnt.ButtonDown.Size = New System.Drawing.Size(30, 27)
        Me.ud_Line_1_cnt.ButtonDown.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_Line_1_cnt.ButtonDown.TabIndex = 0
        Me.ud_Line_1_cnt.ButtonDown.Text = Nothing
        Me.ud_Line_1_cnt.ButtonDown.TextColor = System.Drawing.Color.White
        Me.ud_Line_1_cnt.ButtonDown.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_Line_1_cnt.ButtonDown.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_Line_1_cnt.ButtonDown.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_Line_1_cnt.ButtonDown.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        '
        '
        Me.ud_Line_1_cnt.ButtonUp.BackGround = Nothing
        Me.ud_Line_1_cnt.ButtonUp.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_Line_1_cnt.ButtonUp.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_Line_1_cnt.ButtonUp.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_Line_1_cnt.ButtonUp.ButtonImageAutoSize = False
        Me.ud_Line_1_cnt.ButtonUp.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_Line_1_cnt.ButtonUp.ButtonText = ""
        Me.ud_Line_1_cnt.ButtonUp.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_Line_1_cnt.ButtonUp.GroupID = 0
        Me.ud_Line_1_cnt.ButtonUp.ImageDisable = Nothing
        Me.ud_Line_1_cnt.ButtonUp.ImageDown = CType(resources.GetObject("resource.ImageDown51"), System.Drawing.Image)
        Me.ud_Line_1_cnt.ButtonUp.ImageUp = CType(resources.GetObject("resource.ImageUp51"), System.Drawing.Image)
        Me.ud_Line_1_cnt.ButtonUp.Location = New System.Drawing.Point(38, 1)
        Me.ud_Line_1_cnt.ButtonUp.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_Line_1_cnt.ButtonUp.Name = "SmartUpDown_m_butUp"
        Me.ud_Line_1_cnt.ButtonUp.NestedClickEventPrevent = False
        Me.ud_Line_1_cnt.ButtonUp.OutlinePixel = 1
        Me.ud_Line_1_cnt.ButtonUp.OverlapOptimize = True
        Me.ud_Line_1_cnt.ButtonUp.RepeatInterval = 100
        Me.ud_Line_1_cnt.ButtonUp.RepeatIntervalAccelerate = Nothing
        Me.ud_Line_1_cnt.ButtonUp.RoundSize = 10
        Me.ud_Line_1_cnt.ButtonUp.SafeInterval = 100
        Me.ud_Line_1_cnt.ButtonUp.Size = New System.Drawing.Size(30, 27)
        Me.ud_Line_1_cnt.ButtonUp.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_Line_1_cnt.ButtonUp.TabIndex = 1
        Me.ud_Line_1_cnt.ButtonUp.Text = Nothing
        Me.ud_Line_1_cnt.ButtonUp.TextColor = System.Drawing.Color.White
        Me.ud_Line_1_cnt.ButtonUp.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_Line_1_cnt.ButtonUp.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_Line_1_cnt.ButtonUp.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_Line_1_cnt.ButtonUp.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        Me.ud_Line_1_cnt.DataSource = Nothing
        Me.ud_Line_1_cnt.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Bold)
        Me.ud_Line_1_cnt.FormatString = ""
        Me.ud_Line_1_cnt.Increment = New Decimal(New Integer() {1, 0, 0, 0})
        Me.ud_Line_1_cnt.LayoutStyle = SmartX.SmartUpDown.LAYOUTSTYPES.CUSTOM
        Me.ud_Line_1_cnt.Location = New System.Drawing.Point(289, 240)
        Me.ud_Line_1_cnt.Maximum = New Decimal(New Integer() {5, 0, 0, 0})
        Me.ud_Line_1_cnt.Minimum = New Decimal(New Integer() {2, 0, 0, 0})
        Me.ud_Line_1_cnt.Name = "ud_Line_1_cnt"
        Me.ud_Line_1_cnt.OverlapOptimize = True
        Me.ud_Line_1_cnt.RepeatInterval = 100
        Me.ud_Line_1_cnt.RepeatIntervalAccelerate = Nothing
        Me.ud_Line_1_cnt.SafeInterval = 100
        Me.ud_Line_1_cnt.SelectItemIndex = 0
        Me.ud_Line_1_cnt.Size = New System.Drawing.Size(100, 27)
        Me.ud_Line_1_cnt.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_Line_1_cnt.TabIndex = 75
        Me.ud_Line_1_cnt.TextColor = System.Drawing.Color.Gold
        Me.ud_Line_1_cnt.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_Line_1_cnt.TextHAlign = SmartX.SmartUpDown.TextHorAlign.Right
        Me.ud_Line_1_cnt.TextHeight = 26
        Me.ud_Line_1_cnt.TextLabelBoundaryLine = True
        Me.ud_Line_1_cnt.TextLocation = New System.Drawing.Point(0, 0)
        Me.ud_Line_1_cnt.TextVAlign = SmartX.SmartUpDown.TextVerAlign.Middle
        Me.ud_Line_1_cnt.TextWidth = 35
        Me.ud_Line_1_cnt.Units = ""
        Me.ud_Line_1_cnt.UpDownButtonSize = 30
        Me.ud_Line_1_cnt.Value = New Decimal(New Integer() {2, 0, 0, 0})
        Me.ud_Line_1_cnt.ValueItems = Nothing
        '
        'radio_Eline_3
        '
        Me.radio_Eline_3.BackGround = Me.innerForm_SetBase
        Me.radio_Eline_3.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_Eline_3.Checked = False
        Me.radio_Eline_3.Enabled = False
        Me.radio_Eline_3.GroupID = 5
        Me.radio_Eline_3.ImageCheckRadioButton = Nothing
        Me.radio_Eline_3.ImageUnCheckRadioButton = Nothing
        Me.radio_Eline_3.Location = New System.Drawing.Point(307, 374)
        Me.radio_Eline_3.Name = "radio_Eline_3"
        Me.radio_Eline_3.OutputOnly = False
        Me.radio_Eline_3.OverlapOptimize = True
        Me.radio_Eline_3.RadioBackColor = System.Drawing.Color.Gray
        Me.radio_Eline_3.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_Eline_3.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_Eline_3.RadioSymbolSize = 18
        Me.radio_Eline_3.Shadow = False
        Me.radio_Eline_3.Size = New System.Drawing.Size(52, 22)
        Me.radio_Eline_3.TabIndex = 74
        Me.radio_Eline_3.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_Eline_3.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_Eline_3.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_Eline_2
        '
        Me.radio_Eline_2.BackGround = Me.innerForm_SetBase
        Me.radio_Eline_2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_Eline_2.Checked = False
        Me.radio_Eline_2.Enabled = False
        Me.radio_Eline_2.GroupID = 5
        Me.radio_Eline_2.ImageCheckRadioButton = Nothing
        Me.radio_Eline_2.ImageUnCheckRadioButton = Nothing
        Me.radio_Eline_2.Location = New System.Drawing.Point(235, 374)
        Me.radio_Eline_2.Name = "radio_Eline_2"
        Me.radio_Eline_2.OutputOnly = False
        Me.radio_Eline_2.OverlapOptimize = True
        Me.radio_Eline_2.RadioBackColor = System.Drawing.Color.Gray
        Me.radio_Eline_2.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_Eline_2.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_Eline_2.RadioSymbolSize = 18
        Me.radio_Eline_2.Shadow = False
        Me.radio_Eline_2.Size = New System.Drawing.Size(52, 22)
        Me.radio_Eline_2.TabIndex = 73
        Me.radio_Eline_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_Eline_2.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_Eline_2.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_Dline_4
        '
        Me.radio_Dline_4.BackGround = Me.innerForm_SetBase
        Me.radio_Dline_4.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_Dline_4.Checked = False
        Me.radio_Dline_4.Enabled = False
        Me.radio_Dline_4.GroupID = 4
        Me.radio_Dline_4.ImageCheckRadioButton = Nothing
        Me.radio_Dline_4.ImageUnCheckRadioButton = Nothing
        Me.radio_Dline_4.Location = New System.Drawing.Point(307, 348)
        Me.radio_Dline_4.Name = "radio_Dline_4"
        Me.radio_Dline_4.OutputOnly = False
        Me.radio_Dline_4.OverlapOptimize = True
        Me.radio_Dline_4.RadioBackColor = System.Drawing.Color.Gray
        Me.radio_Dline_4.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_Dline_4.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_Dline_4.RadioSymbolSize = 18
        Me.radio_Dline_4.Shadow = False
        Me.radio_Dline_4.Size = New System.Drawing.Size(52, 22)
        Me.radio_Dline_4.TabIndex = 72
        Me.radio_Dline_4.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_Dline_4.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_Dline_4.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_Dline_3
        '
        Me.radio_Dline_3.BackGround = Me.innerForm_SetBase
        Me.radio_Dline_3.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_Dline_3.Checked = False
        Me.radio_Dline_3.Enabled = False
        Me.radio_Dline_3.GroupID = 4
        Me.radio_Dline_3.ImageCheckRadioButton = Nothing
        Me.radio_Dline_3.ImageUnCheckRadioButton = Nothing
        Me.radio_Dline_3.Location = New System.Drawing.Point(235, 348)
        Me.radio_Dline_3.Name = "radio_Dline_3"
        Me.radio_Dline_3.OutputOnly = False
        Me.radio_Dline_3.OverlapOptimize = True
        Me.radio_Dline_3.RadioBackColor = System.Drawing.Color.Gray
        Me.radio_Dline_3.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_Dline_3.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_Dline_3.RadioSymbolSize = 18
        Me.radio_Dline_3.Shadow = False
        Me.radio_Dline_3.Size = New System.Drawing.Size(52, 22)
        Me.radio_Dline_3.TabIndex = 71
        Me.radio_Dline_3.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_Dline_3.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_Dline_3.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_Dline_2
        '
        Me.radio_Dline_2.BackGround = Me.innerForm_SetBase
        Me.radio_Dline_2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_Dline_2.Checked = False
        Me.radio_Dline_2.Enabled = False
        Me.radio_Dline_2.GroupID = 4
        Me.radio_Dline_2.ImageCheckRadioButton = Nothing
        Me.radio_Dline_2.ImageUnCheckRadioButton = Nothing
        Me.radio_Dline_2.Location = New System.Drawing.Point(149, 348)
        Me.radio_Dline_2.Name = "radio_Dline_2"
        Me.radio_Dline_2.OutputOnly = False
        Me.radio_Dline_2.OverlapOptimize = True
        Me.radio_Dline_2.RadioBackColor = System.Drawing.Color.Gray
        Me.radio_Dline_2.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_Dline_2.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_Dline_2.RadioSymbolSize = 18
        Me.radio_Dline_2.Shadow = False
        Me.radio_Dline_2.Size = New System.Drawing.Size(52, 22)
        Me.radio_Dline_2.TabIndex = 70
        Me.radio_Dline_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_Dline_2.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_Dline_2.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_Eline_1
        '
        Me.radio_Eline_1.BackGround = Me.innerForm_SetBase
        Me.radio_Eline_1.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_Eline_1.Checked = False
        Me.radio_Eline_1.Enabled = False
        Me.radio_Eline_1.GroupID = 5
        Me.radio_Eline_1.ImageCheckRadioButton = Nothing
        Me.radio_Eline_1.ImageUnCheckRadioButton = Nothing
        Me.radio_Eline_1.Location = New System.Drawing.Point(69, 374)
        Me.radio_Eline_1.Name = "radio_Eline_1"
        Me.radio_Eline_1.OutputOnly = False
        Me.radio_Eline_1.OverlapOptimize = True
        Me.radio_Eline_1.RadioBackColor = System.Drawing.Color.Gray
        Me.radio_Eline_1.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_Eline_1.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_Eline_1.RadioSymbolSize = 18
        Me.radio_Eline_1.Shadow = False
        Me.radio_Eline_1.Size = New System.Drawing.Size(52, 22)
        Me.radio_Eline_1.TabIndex = 69
        Me.radio_Eline_1.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_Eline_1.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_Eline_1.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_Dline_1
        '
        Me.radio_Dline_1.BackGround = Me.innerForm_SetBase
        Me.radio_Dline_1.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_Dline_1.Checked = False
        Me.radio_Dline_1.Enabled = False
        Me.radio_Dline_1.GroupID = 4
        Me.radio_Dline_1.ImageCheckRadioButton = Nothing
        Me.radio_Dline_1.ImageUnCheckRadioButton = Nothing
        Me.radio_Dline_1.Location = New System.Drawing.Point(69, 348)
        Me.radio_Dline_1.Name = "radio_Dline_1"
        Me.radio_Dline_1.OutputOnly = False
        Me.radio_Dline_1.OverlapOptimize = True
        Me.radio_Dline_1.RadioBackColor = System.Drawing.Color.Gray
        Me.radio_Dline_1.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_Dline_1.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_Dline_1.RadioSymbolSize = 18
        Me.radio_Dline_1.Shadow = False
        Me.radio_Dline_1.Size = New System.Drawing.Size(52, 22)
        Me.radio_Dline_1.TabIndex = 68
        Me.radio_Dline_1.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_Dline_1.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_Dline_1.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_Cline_2
        '
        Me.radio_Cline_2.BackGround = Me.innerForm_SetBase
        Me.radio_Cline_2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_Cline_2.Checked = False
        Me.radio_Cline_2.Enabled = False
        Me.radio_Cline_2.GroupID = 3
        Me.radio_Cline_2.ImageCheckRadioButton = Nothing
        Me.radio_Cline_2.ImageUnCheckRadioButton = Nothing
        Me.radio_Cline_2.Location = New System.Drawing.Point(307, 322)
        Me.radio_Cline_2.Name = "radio_Cline_2"
        Me.radio_Cline_2.OutputOnly = False
        Me.radio_Cline_2.OverlapOptimize = True
        Me.radio_Cline_2.RadioBackColor = System.Drawing.Color.Gray
        Me.radio_Cline_2.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_Cline_2.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_Cline_2.RadioSymbolSize = 18
        Me.radio_Cline_2.Shadow = False
        Me.radio_Cline_2.Size = New System.Drawing.Size(52, 22)
        Me.radio_Cline_2.TabIndex = 67
        Me.radio_Cline_2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_Cline_2.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_Cline_2.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_Cline_1
        '
        Me.radio_Cline_1.BackGround = Me.innerForm_SetBase
        Me.radio_Cline_1.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_Cline_1.Checked = False
        Me.radio_Cline_1.Enabled = False
        Me.radio_Cline_1.GroupID = 3
        Me.radio_Cline_1.ImageCheckRadioButton = Nothing
        Me.radio_Cline_1.ImageUnCheckRadioButton = Nothing
        Me.radio_Cline_1.Location = New System.Drawing.Point(69, 322)
        Me.radio_Cline_1.Name = "radio_Cline_1"
        Me.radio_Cline_1.OutputOnly = False
        Me.radio_Cline_1.OverlapOptimize = True
        Me.radio_Cline_1.RadioBackColor = System.Drawing.Color.Gray
        Me.radio_Cline_1.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_Cline_1.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_Cline_1.RadioSymbolSize = 18
        Me.radio_Cline_1.Shadow = False
        Me.radio_Cline_1.Size = New System.Drawing.Size(52, 22)
        Me.radio_Cline_1.TabIndex = 66
        Me.radio_Cline_1.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_Cline_1.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_Cline_1.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_Bline_1
        '
        Me.radio_Bline_1.BackGround = Me.innerForm_SetBase
        Me.radio_Bline_1.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_Bline_1.Checked = True
        Me.radio_Bline_1.GroupID = 2
        Me.radio_Bline_1.ImageCheckRadioButton = Nothing
        Me.radio_Bline_1.ImageUnCheckRadioButton = Nothing
        Me.radio_Bline_1.Location = New System.Drawing.Point(69, 296)
        Me.radio_Bline_1.Name = "radio_Bline_1"
        Me.radio_Bline_1.OutputOnly = False
        Me.radio_Bline_1.OverlapOptimize = True
        Me.radio_Bline_1.RadioBackColor = System.Drawing.Color.White
        Me.radio_Bline_1.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_Bline_1.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_Bline_1.RadioSymbolSize = 18
        Me.radio_Bline_1.Shadow = False
        Me.radio_Bline_1.Size = New System.Drawing.Size(52, 22)
        Me.radio_Bline_1.TabIndex = 65
        Me.radio_Bline_1.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_Bline_1.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_Bline_1.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_Aline_1
        '
        Me.radio_Aline_1.BackGround = Me.innerForm_SetBase
        Me.radio_Aline_1.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_Aline_1.Checked = True
        Me.radio_Aline_1.GroupID = 1
        Me.radio_Aline_1.ImageCheckRadioButton = Nothing
        Me.radio_Aline_1.ImageUnCheckRadioButton = Nothing
        Me.radio_Aline_1.Location = New System.Drawing.Point(69, 270)
        Me.radio_Aline_1.Name = "radio_Aline_1"
        Me.radio_Aline_1.OutputOnly = False
        Me.radio_Aline_1.OverlapOptimize = True
        Me.radio_Aline_1.RadioBackColor = System.Drawing.Color.White
        Me.radio_Aline_1.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_Aline_1.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_Aline_1.RadioSymbolSize = 18
        Me.radio_Aline_1.Shadow = False
        Me.radio_Aline_1.Size = New System.Drawing.Size(52, 22)
        Me.radio_Aline_1.TabIndex = 64
        Me.radio_Aline_1.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_Aline_1.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_Aline_1.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_200
        '
        Me.radio_200.BackGround = Me.innerForm_SetBase
        Me.radio_200.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_200.Checked = False
        Me.radio_200.GroupID = 0
        Me.radio_200.ImageCheckRadioButton = Nothing
        Me.radio_200.ImageUnCheckRadioButton = Nothing
        Me.radio_200.Location = New System.Drawing.Point(137, 204)
        Me.radio_200.Name = "radio_200"
        Me.radio_200.OutputOnly = False
        Me.radio_200.OverlapOptimize = True
        Me.radio_200.RadioBackColor = System.Drawing.Color.White
        Me.radio_200.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_200.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_200.RadioSymbolSize = 14
        Me.radio_200.Shadow = False
        Me.radio_200.Size = New System.Drawing.Size(50, 25)
        Me.radio_200.TabIndex = 63
        Me.radio_200.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_200.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_200.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_150
        '
        Me.radio_150.BackGround = Me.innerForm_SetBase
        Me.radio_150.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_150.Checked = False
        Me.radio_150.GroupID = 0
        Me.radio_150.ImageCheckRadioButton = Nothing
        Me.radio_150.ImageUnCheckRadioButton = Nothing
        Me.radio_150.Location = New System.Drawing.Point(137, 173)
        Me.radio_150.Name = "radio_150"
        Me.radio_150.OutputOnly = False
        Me.radio_150.OverlapOptimize = True
        Me.radio_150.RadioBackColor = System.Drawing.Color.White
        Me.radio_150.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_150.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_150.RadioSymbolSize = 14
        Me.radio_150.Shadow = False
        Me.radio_150.Size = New System.Drawing.Size(50, 25)
        Me.radio_150.TabIndex = 62
        Me.radio_150.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_150.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_150.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'radio_100
        '
        Me.radio_100.BackGround = Me.innerForm_SetBase
        Me.radio_100.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.radio_100.Checked = True
        Me.radio_100.GroupID = 0
        Me.radio_100.ImageCheckRadioButton = Nothing
        Me.radio_100.ImageUnCheckRadioButton = Nothing
        Me.radio_100.Location = New System.Drawing.Point(137, 142)
        Me.radio_100.Name = "radio_100"
        Me.radio_100.OutputOnly = False
        Me.radio_100.OverlapOptimize = True
        Me.radio_100.RadioBackColor = System.Drawing.Color.White
        Me.radio_100.RadioCheckColor = System.Drawing.Color.Red
        Me.radio_100.RadioOutlineColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_100.RadioSymbolSize = 14
        Me.radio_100.Shadow = False
        Me.radio_100.Size = New System.Drawing.Size(50, 25)
        Me.radio_100.TabIndex = 61
        Me.radio_100.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.radio_100.TextColorDisable = System.Drawing.Color.Gray
        Me.radio_100.TextVAlign = SmartX.SmartRadioButton.TextVerAlign.Middle
        '
        'ud_Area2_2_cnt
        '
        Me.ud_Area2_2_cnt.BackGround = Me.innerForm_SetBase
        Me.ud_Area2_2_cnt.BackGroundColor = System.Drawing.Color.White
        Me.ud_Area2_2_cnt.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_Area2_2_cnt.BorderStyle = SmartX.SmartUpDown.BORDERSTYLES.FixedSingle
        '
        '
        '
        Me.ud_Area2_2_cnt.ButtonDown.BackGround = Nothing
        Me.ud_Area2_2_cnt.ButtonDown.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_Area2_2_cnt.ButtonDown.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_Area2_2_cnt.ButtonDown.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_Area2_2_cnt.ButtonDown.ButtonImageAutoSize = False
        Me.ud_Area2_2_cnt.ButtonDown.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_Area2_2_cnt.ButtonDown.ButtonText = ""
        Me.ud_Area2_2_cnt.ButtonDown.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_Area2_2_cnt.ButtonDown.GroupID = 0
        Me.ud_Area2_2_cnt.ButtonDown.ImageDisable = Nothing
        Me.ud_Area2_2_cnt.ButtonDown.ImageDown = CType(resources.GetObject("resource.ImageDown52"), System.Drawing.Image)
        Me.ud_Area2_2_cnt.ButtonDown.ImageUp = CType(resources.GetObject("resource.ImageUp52"), System.Drawing.Image)
        Me.ud_Area2_2_cnt.ButtonDown.Location = New System.Drawing.Point(101, 0)
        Me.ud_Area2_2_cnt.ButtonDown.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_Area2_2_cnt.ButtonDown.Name = "SmartUpDown_m_butDown"
        Me.ud_Area2_2_cnt.ButtonDown.NestedClickEventPrevent = False
        Me.ud_Area2_2_cnt.ButtonDown.OutlinePixel = 1
        Me.ud_Area2_2_cnt.ButtonDown.OverlapOptimize = True
        Me.ud_Area2_2_cnt.ButtonDown.RepeatInterval = 100
        Me.ud_Area2_2_cnt.ButtonDown.RepeatIntervalAccelerate = Nothing
        Me.ud_Area2_2_cnt.ButtonDown.RoundSize = 10
        Me.ud_Area2_2_cnt.ButtonDown.SafeInterval = 100
        Me.ud_Area2_2_cnt.ButtonDown.Size = New System.Drawing.Size(30, 27)
        Me.ud_Area2_2_cnt.ButtonDown.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_Area2_2_cnt.ButtonDown.TabIndex = 0
        Me.ud_Area2_2_cnt.ButtonDown.Text = Nothing
        Me.ud_Area2_2_cnt.ButtonDown.TextColor = System.Drawing.Color.White
        Me.ud_Area2_2_cnt.ButtonDown.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_Area2_2_cnt.ButtonDown.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_Area2_2_cnt.ButtonDown.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_Area2_2_cnt.ButtonDown.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        '
        '
        Me.ud_Area2_2_cnt.ButtonUp.BackGround = Nothing
        Me.ud_Area2_2_cnt.ButtonUp.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_Area2_2_cnt.ButtonUp.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_Area2_2_cnt.ButtonUp.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_Area2_2_cnt.ButtonUp.ButtonImageAutoSize = False
        Me.ud_Area2_2_cnt.ButtonUp.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_Area2_2_cnt.ButtonUp.ButtonText = ""
        Me.ud_Area2_2_cnt.ButtonUp.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_Area2_2_cnt.ButtonUp.GroupID = 0
        Me.ud_Area2_2_cnt.ButtonUp.ImageDisable = Nothing
        Me.ud_Area2_2_cnt.ButtonUp.ImageDown = CType(resources.GetObject("resource.ImageDown53"), System.Drawing.Image)
        Me.ud_Area2_2_cnt.ButtonUp.ImageUp = CType(resources.GetObject("resource.ImageUp53"), System.Drawing.Image)
        Me.ud_Area2_2_cnt.ButtonUp.Location = New System.Drawing.Point(70, 0)
        Me.ud_Area2_2_cnt.ButtonUp.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_Area2_2_cnt.ButtonUp.Name = "SmartUpDown_m_butUp"
        Me.ud_Area2_2_cnt.ButtonUp.NestedClickEventPrevent = False
        Me.ud_Area2_2_cnt.ButtonUp.OutlinePixel = 1
        Me.ud_Area2_2_cnt.ButtonUp.OverlapOptimize = True
        Me.ud_Area2_2_cnt.ButtonUp.RepeatInterval = 100
        Me.ud_Area2_2_cnt.ButtonUp.RepeatIntervalAccelerate = Nothing
        Me.ud_Area2_2_cnt.ButtonUp.RoundSize = 10
        Me.ud_Area2_2_cnt.ButtonUp.SafeInterval = 100
        Me.ud_Area2_2_cnt.ButtonUp.Size = New System.Drawing.Size(30, 27)
        Me.ud_Area2_2_cnt.ButtonUp.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_Area2_2_cnt.ButtonUp.TabIndex = 1
        Me.ud_Area2_2_cnt.ButtonUp.Text = Nothing
        Me.ud_Area2_2_cnt.ButtonUp.TextColor = System.Drawing.Color.White
        Me.ud_Area2_2_cnt.ButtonUp.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_Area2_2_cnt.ButtonUp.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_Area2_2_cnt.ButtonUp.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_Area2_2_cnt.ButtonUp.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        Me.ud_Area2_2_cnt.DataSource = Nothing
        Me.ud_Area2_2_cnt.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Bold)
        Me.ud_Area2_2_cnt.FormatString = ""
        Me.ud_Area2_2_cnt.Increment = New Decimal(New Integer() {1, 0, 0, 0})
        Me.ud_Area2_2_cnt.LayoutStyle = SmartX.SmartUpDown.LAYOUTSTYPES.CUSTOM
        Me.ud_Area2_2_cnt.Location = New System.Drawing.Point(254, 87)
        Me.ud_Area2_2_cnt.Maximum = New Decimal(New Integer() {12, 0, 0, 0})
        Me.ud_Area2_2_cnt.Minimum = New Decimal(New Integer() {0, 0, 0, 0})
        Me.ud_Area2_2_cnt.Name = "ud_Area2_2_cnt"
        Me.ud_Area2_2_cnt.OverlapOptimize = True
        Me.ud_Area2_2_cnt.RepeatInterval = 100
        Me.ud_Area2_2_cnt.RepeatIntervalAccelerate = Nothing
        Me.ud_Area2_2_cnt.SafeInterval = 100
        Me.ud_Area2_2_cnt.SelectItemIndex = 0
        Me.ud_Area2_2_cnt.Size = New System.Drawing.Size(130, 27)
        Me.ud_Area2_2_cnt.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_Area2_2_cnt.TabIndex = 60
        Me.ud_Area2_2_cnt.Text = "0"
        Me.ud_Area2_2_cnt.TextColor = System.Drawing.Color.Gold
        Me.ud_Area2_2_cnt.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_Area2_2_cnt.TextHAlign = SmartX.SmartUpDown.TextHorAlign.Right
        Me.ud_Area2_2_cnt.TextHeight = 26
        Me.ud_Area2_2_cnt.TextLabelBoundaryLine = True
        Me.ud_Area2_2_cnt.TextLocation = New System.Drawing.Point(0, 0)
        Me.ud_Area2_2_cnt.TextVAlign = SmartX.SmartUpDown.TextVerAlign.Middle
        Me.ud_Area2_2_cnt.TextWidth = 35
        Me.ud_Area2_2_cnt.Units = ""
        Me.ud_Area2_2_cnt.UpDownButtonSize = 30
        Me.ud_Area2_2_cnt.Value = New Decimal(New Integer() {0, 0, 0, 0})
        Me.ud_Area2_2_cnt.ValueItems = Nothing
        '
        'ud_Area2_1_cnt
        '
        Me.ud_Area2_1_cnt.BackGround = Me.innerForm_SetBase
        Me.ud_Area2_1_cnt.BackGroundColor = System.Drawing.Color.White
        Me.ud_Area2_1_cnt.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_Area2_1_cnt.BorderStyle = SmartX.SmartUpDown.BORDERSTYLES.FixedSingle
        '
        '
        '
        Me.ud_Area2_1_cnt.ButtonDown.BackGround = Nothing
        Me.ud_Area2_1_cnt.ButtonDown.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_Area2_1_cnt.ButtonDown.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_Area2_1_cnt.ButtonDown.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_Area2_1_cnt.ButtonDown.ButtonImageAutoSize = False
        Me.ud_Area2_1_cnt.ButtonDown.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_Area2_1_cnt.ButtonDown.ButtonText = ""
        Me.ud_Area2_1_cnt.ButtonDown.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_Area2_1_cnt.ButtonDown.GroupID = 0
        Me.ud_Area2_1_cnt.ButtonDown.ImageDisable = Nothing
        Me.ud_Area2_1_cnt.ButtonDown.ImageDown = CType(resources.GetObject("resource.ImageDown54"), System.Drawing.Image)
        Me.ud_Area2_1_cnt.ButtonDown.ImageUp = CType(resources.GetObject("resource.ImageUp54"), System.Drawing.Image)
        Me.ud_Area2_1_cnt.ButtonDown.Location = New System.Drawing.Point(101, 0)
        Me.ud_Area2_1_cnt.ButtonDown.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_Area2_1_cnt.ButtonDown.Name = "SmartUpDown_m_butDown"
        Me.ud_Area2_1_cnt.ButtonDown.NestedClickEventPrevent = False
        Me.ud_Area2_1_cnt.ButtonDown.OutlinePixel = 1
        Me.ud_Area2_1_cnt.ButtonDown.OverlapOptimize = True
        Me.ud_Area2_1_cnt.ButtonDown.RepeatInterval = 100
        Me.ud_Area2_1_cnt.ButtonDown.RepeatIntervalAccelerate = Nothing
        Me.ud_Area2_1_cnt.ButtonDown.RoundSize = 10
        Me.ud_Area2_1_cnt.ButtonDown.SafeInterval = 100
        Me.ud_Area2_1_cnt.ButtonDown.Size = New System.Drawing.Size(30, 27)
        Me.ud_Area2_1_cnt.ButtonDown.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_Area2_1_cnt.ButtonDown.TabIndex = 0
        Me.ud_Area2_1_cnt.ButtonDown.Text = Nothing
        Me.ud_Area2_1_cnt.ButtonDown.TextColor = System.Drawing.Color.White
        Me.ud_Area2_1_cnt.ButtonDown.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_Area2_1_cnt.ButtonDown.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_Area2_1_cnt.ButtonDown.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_Area2_1_cnt.ButtonDown.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        '
        '
        Me.ud_Area2_1_cnt.ButtonUp.BackGround = Nothing
        Me.ud_Area2_1_cnt.ButtonUp.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ud_Area2_1_cnt.ButtonUp.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.ud_Area2_1_cnt.ButtonUp.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.ud_Area2_1_cnt.ButtonUp.ButtonImageAutoSize = False
        Me.ud_Area2_1_cnt.ButtonUp.ButtonStyle = SmartX.SmartButton.ButtonStyles.Classic
        Me.ud_Area2_1_cnt.ButtonUp.ButtonText = ""
        Me.ud_Area2_1_cnt.ButtonUp.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.ud_Area2_1_cnt.ButtonUp.GroupID = 0
        Me.ud_Area2_1_cnt.ButtonUp.ImageDisable = Nothing
        Me.ud_Area2_1_cnt.ButtonUp.ImageDown = CType(resources.GetObject("resource.ImageDown55"), System.Drawing.Image)
        Me.ud_Area2_1_cnt.ButtonUp.ImageUp = CType(resources.GetObject("resource.ImageUp55"), System.Drawing.Image)
        Me.ud_Area2_1_cnt.ButtonUp.Location = New System.Drawing.Point(70, 0)
        Me.ud_Area2_1_cnt.ButtonUp.Mode = SmartX.SmartButton.BUTTONMODE.NORMAL
        Me.ud_Area2_1_cnt.ButtonUp.Name = "SmartUpDown_m_butUp"
        Me.ud_Area2_1_cnt.ButtonUp.NestedClickEventPrevent = False
        Me.ud_Area2_1_cnt.ButtonUp.OutlinePixel = 1
        Me.ud_Area2_1_cnt.ButtonUp.OverlapOptimize = True
        Me.ud_Area2_1_cnt.ButtonUp.RepeatInterval = 100
        Me.ud_Area2_1_cnt.ButtonUp.RepeatIntervalAccelerate = Nothing
        Me.ud_Area2_1_cnt.ButtonUp.RoundSize = 10
        Me.ud_Area2_1_cnt.ButtonUp.SafeInterval = 100
        Me.ud_Area2_1_cnt.ButtonUp.Size = New System.Drawing.Size(30, 27)
        Me.ud_Area2_1_cnt.ButtonUp.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_Area2_1_cnt.ButtonUp.TabIndex = 1
        Me.ud_Area2_1_cnt.ButtonUp.Text = Nothing
        Me.ud_Area2_1_cnt.ButtonUp.TextColor = System.Drawing.Color.White
        Me.ud_Area2_1_cnt.ButtonUp.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_Area2_1_cnt.ButtonUp.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ud_Area2_1_cnt.ButtonUp.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.ud_Area2_1_cnt.ButtonUp.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        Me.ud_Area2_1_cnt.DataSource = Nothing
        Me.ud_Area2_1_cnt.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Bold)
        Me.ud_Area2_1_cnt.FormatString = ""
        Me.ud_Area2_1_cnt.Increment = New Decimal(New Integer() {1, 0, 0, 0})
        Me.ud_Area2_1_cnt.LayoutStyle = SmartX.SmartUpDown.LAYOUTSTYPES.CUSTOM
        Me.ud_Area2_1_cnt.Location = New System.Drawing.Point(254, 57)
        Me.ud_Area2_1_cnt.Maximum = New Decimal(New Integer() {12, 0, 0, 0})
        Me.ud_Area2_1_cnt.Minimum = New Decimal(New Integer() {0, 0, 0, 0})
        Me.ud_Area2_1_cnt.Name = "ud_Area2_1_cnt"
        Me.ud_Area2_1_cnt.OverlapOptimize = True
        Me.ud_Area2_1_cnt.RepeatInterval = 100
        Me.ud_Area2_1_cnt.RepeatIntervalAccelerate = Nothing
        Me.ud_Area2_1_cnt.SafeInterval = 100
        Me.ud_Area2_1_cnt.SelectItemIndex = 0
        Me.ud_Area2_1_cnt.Size = New System.Drawing.Size(130, 27)
        Me.ud_Area2_1_cnt.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.SAFE_REPT
        Me.ud_Area2_1_cnt.TabIndex = 59
        Me.ud_Area2_1_cnt.Text = "0"
        Me.ud_Area2_1_cnt.TextColor = System.Drawing.Color.Gold
        Me.ud_Area2_1_cnt.TextColorDisable = System.Drawing.Color.Gray
        Me.ud_Area2_1_cnt.TextHAlign = SmartX.SmartUpDown.TextHorAlign.Right
        Me.ud_Area2_1_cnt.TextHeight = 26
        Me.ud_Area2_1_cnt.TextLabelBoundaryLine = True
        Me.ud_Area2_1_cnt.TextLocation = New System.Drawing.Point(0, 0)
        Me.ud_Area2_1_cnt.TextVAlign = SmartX.SmartUpDown.TextVerAlign.Middle
        Me.ud_Area2_1_cnt.TextWidth = 35
        Me.ud_Area2_1_cnt.Units = ""
        Me.ud_Area2_1_cnt.UpDownButtonSize = 30
        Me.ud_Area2_1_cnt.Value = New Decimal(New Integer() {4, 0, 0, 0})
        Me.ud_Area2_1_cnt.ValueItems = Nothing
        '
        'cb_AreaControl
        '
        Me.cb_AreaControl.BackGround = Me.innerForm_SetBase
        Me.cb_AreaControl.BackGroundColor = System.Drawing.Color.White
        Me.cb_AreaControl.CheckBoxBackColor = System.Drawing.Color.White
        Me.cb_AreaControl.CheckBoxCheckColor = System.Drawing.Color.Red
        Me.cb_AreaControl.CheckBoxOutlineColor = System.Drawing.Color.Black
        Me.cb_AreaControl.CheckBoxSymbolSize = 18
        Me.cb_AreaControl.Checked = False
        Me.cb_AreaControl.CheckLineWidth = 3
        Me.cb_AreaControl.ImageCheckBox = Nothing
        Me.cb_AreaControl.ImageUnCheckBox = Nothing
        Me.cb_AreaControl.Location = New System.Drawing.Point(140, 61)
        Me.cb_AreaControl.Name = "cb_AreaControl"
        Me.cb_AreaControl.OverlapOptimize = True
        Me.cb_AreaControl.Size = New System.Drawing.Size(35, 30)
        Me.cb_AreaControl.TabIndex = 58
        Me.cb_AreaControl.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.cb_AreaControl.TextColorDisable = System.Drawing.Color.Gray
        Me.cb_AreaControl.TextVAlign = SmartX.SmartCheckBox.TextVerAlign.Middle
        '
        'SmartLabel7
        '
        Me.SmartLabel7.BackGround = Me.innerForm_SetBase
        Me.SmartLabel7.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.SmartLabel7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.SmartLabel7.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.SmartLabel7.Font = New System.Drawing.Font("Arial", 13.0!, System.Drawing.FontStyle.Bold)
        Me.SmartLabel7.LineSpacing = 0.0!
        Me.SmartLabel7.Location = New System.Drawing.Point(438, 14)
        Me.SmartLabel7.Name = "SmartLabel7"
        Me.SmartLabel7.OverlapOptimize = True
        Me.SmartLabel7.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.SmartLabel7.Radius = 3
        Me.SmartLabel7.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.SmartLabel7.Size = New System.Drawing.Size(166, 24)
        Me.SmartLabel7.TabIndex = 57
        Me.SmartLabel7.TextColor = System.Drawing.Color.DarkOrange
        Me.SmartLabel7.TextColorDisable = System.Drawing.Color.Gray
        Me.SmartLabel7.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.SmartLabel7.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.SmartLabel7.Wordwrap = False
        '
        'innerForm_SetMenu
        '
        Me.innerForm_SetMenu.BackGroundFillStyle = SmartXUIBase.SmartUIControlFormBase.BackGroundFillStyles.SolidColor_BackGroundColor
        Me.innerForm_SetMenu.BackImage = CType(resources.GetObject("innerForm_SetMenu.BackImage"), System.Drawing.Image)
        Me.innerForm_SetMenu.CenterLocation = False
        Me.innerForm_SetMenu.Controls.Add(Me.btn_test)
        Me.innerForm_SetMenu.Controls.Add(Me.btn_comset)
        Me.innerForm_SetMenu.Controls.Add(Me.btn_correction)
        Me.innerForm_SetMenu.Controls.Add(Me.btn_alert)
        Me.innerForm_SetMenu.Controls.Add(Me.btn_valve)
        Me.innerForm_SetMenu.Controls.Add(Me.btn_base)
        Me.innerForm_SetMenu.Controls.Add(Me.btn_SettingInfomation)
        Me.innerForm_SetMenu.Controls.Add(Me.btn_back0)
        Me.innerForm_SetMenu.Controls.Add(Me.btn_DrivingMonitor)
        Me.innerForm_SetMenu.Controls.Add(Me.btn_DrivingSetting)
        Me.innerForm_SetMenu.Controls.Add(Me.btn_SensorInfo)
        Me.innerForm_SetMenu.Controls.Add(Me.btn_ViewData)
        Me.innerForm_SetMenu.GradationColorBottom = System.Drawing.Color.Gray
        Me.innerForm_SetMenu.GradationColorTop = System.Drawing.Color.White
        Me.innerForm_SetMenu.LCDDirection = SmartXUIBase.SmartUIControlFormBase.LCDDIRECTIONS.HORIZONTAL
        Me.innerForm_SetMenu.LCDSize = SmartXUIBase.SmartUIControlFormBase.LCDRESOLUTION.LCD800X480
        Me.innerForm_SetMenu.Location = New System.Drawing.Point(0, 0)
        Me.innerForm_SetMenu.Mode = SmartXUIBase.SmartUIControlFormBase.RUNMODE.DEVELOPER
        Me.innerForm_SetMenu.Name = "innerForm_SetMenu"
        Me.innerForm_SetMenu.PasswordDialog.AdminPassword = "123"
        Me.innerForm_SetMenu.PasswordDialog.Title = "관리자 비밀번호를 입력하세요"
        Me.innerForm_SetMenu.Size = New System.Drawing.Size(800, 480)
        Me.innerForm_SetMenu.SpecialFunctionClickMode = SmartXUIBase.SmartUIControlFormBase.SpecialFunctionClickModeType.SpecialFunctionClickEvent
        Me.innerForm_SetMenu.SpecialFunctionClickPointSize = 100
        '
        'btn_test
        '
        Me.btn_test.BackGround = Me.innerForm_SetMenu
        Me.btn_test.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_test.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_test.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.btn_test.Font = New System.Drawing.Font("Arial", 13.0!, System.Drawing.FontStyle.Bold)
        Me.btn_test.LineSpacing = 0.0!
        Me.btn_test.Location = New System.Drawing.Point(526, 248)
        Me.btn_test.Name = "btn_test"
        Me.btn_test.OverlapOptimize = True
        Me.btn_test.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.btn_test.Radius = 3
        Me.btn_test.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_test.Size = New System.Drawing.Size(166, 154)
        Me.btn_test.TabIndex = 63
        Me.btn_test.TextColor = System.Drawing.Color.DarkOrange
        Me.btn_test.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_test.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.btn_test.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.btn_test.Wordwrap = False
        '
        'btn_comset
        '
        Me.btn_comset.BackGround = Me.innerForm_SetMenu
        Me.btn_comset.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_comset.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_comset.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.btn_comset.Font = New System.Drawing.Font("Arial", 13.0!, System.Drawing.FontStyle.Bold)
        Me.btn_comset.LineSpacing = 0.0!
        Me.btn_comset.Location = New System.Drawing.Point(354, 248)
        Me.btn_comset.Name = "btn_comset"
        Me.btn_comset.OverlapOptimize = True
        Me.btn_comset.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.btn_comset.Radius = 3
        Me.btn_comset.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_comset.Size = New System.Drawing.Size(166, 154)
        Me.btn_comset.TabIndex = 62
        Me.btn_comset.TextColor = System.Drawing.Color.DarkOrange
        Me.btn_comset.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_comset.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.btn_comset.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.btn_comset.Wordwrap = False
        '
        'btn_correction
        '
        Me.btn_correction.BackGround = Me.innerForm_SetMenu
        Me.btn_correction.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_correction.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_correction.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.btn_correction.Font = New System.Drawing.Font("Arial", 13.0!, System.Drawing.FontStyle.Bold)
        Me.btn_correction.LineSpacing = 0.0!
        Me.btn_correction.Location = New System.Drawing.Point(182, 248)
        Me.btn_correction.Name = "btn_correction"
        Me.btn_correction.OverlapOptimize = True
        Me.btn_correction.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.btn_correction.Radius = 3
        Me.btn_correction.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_correction.Size = New System.Drawing.Size(166, 154)
        Me.btn_correction.TabIndex = 61
        Me.btn_correction.TextColor = System.Drawing.Color.DarkOrange
        Me.btn_correction.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_correction.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.btn_correction.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.btn_correction.Wordwrap = False
        '
        'btn_alert
        '
        Me.btn_alert.BackGround = Me.innerForm_SetMenu
        Me.btn_alert.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_alert.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_alert.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.btn_alert.Font = New System.Drawing.Font("Arial", 13.0!, System.Drawing.FontStyle.Bold)
        Me.btn_alert.LineSpacing = 0.0!
        Me.btn_alert.Location = New System.Drawing.Point(9, 248)
        Me.btn_alert.Name = "btn_alert"
        Me.btn_alert.OverlapOptimize = True
        Me.btn_alert.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.btn_alert.Radius = 3
        Me.btn_alert.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_alert.Size = New System.Drawing.Size(166, 154)
        Me.btn_alert.TabIndex = 60
        Me.btn_alert.TextColor = System.Drawing.Color.DarkOrange
        Me.btn_alert.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_alert.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.btn_alert.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.btn_alert.Wordwrap = False
        '
        'btn_valve
        '
        Me.btn_valve.BackGround = Me.innerForm_SetMenu
        Me.btn_valve.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_valve.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_valve.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.btn_valve.Font = New System.Drawing.Font("Arial", 13.0!, System.Drawing.FontStyle.Bold)
        Me.btn_valve.LineSpacing = 0.0!
        Me.btn_valve.Location = New System.Drawing.Point(526, 83)
        Me.btn_valve.Name = "btn_valve"
        Me.btn_valve.OverlapOptimize = True
        Me.btn_valve.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.btn_valve.Radius = 3
        Me.btn_valve.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_valve.Size = New System.Drawing.Size(166, 122)
        Me.btn_valve.TabIndex = 59
        Me.btn_valve.TextColor = System.Drawing.Color.DarkOrange
        Me.btn_valve.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_valve.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.btn_valve.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.btn_valve.Wordwrap = False
        '
        'btn_base
        '
        Me.btn_base.BackGround = Me.innerForm_SetMenu
        Me.btn_base.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_base.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_base.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.btn_base.Font = New System.Drawing.Font("Arial", 13.0!, System.Drawing.FontStyle.Bold)
        Me.btn_base.LineSpacing = 0.0!
        Me.btn_base.Location = New System.Drawing.Point(182, 83)
        Me.btn_base.Name = "btn_base"
        Me.btn_base.OverlapOptimize = True
        Me.btn_base.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.btn_base.Radius = 3
        Me.btn_base.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_base.Size = New System.Drawing.Size(337, 122)
        Me.btn_base.TabIndex = 58
        Me.btn_base.TextColor = System.Drawing.Color.DarkOrange
        Me.btn_base.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_base.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.btn_base.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.btn_base.Wordwrap = False
        '
        'btn_SettingInfomation
        '
        Me.btn_SettingInfomation.BackGround = Me.innerForm_SetMenu
        Me.btn_SettingInfomation.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_SettingInfomation.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_SettingInfomation.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.btn_SettingInfomation.Font = New System.Drawing.Font("Arial", 13.0!, System.Drawing.FontStyle.Bold)
        Me.btn_SettingInfomation.LineSpacing = 0.0!
        Me.btn_SettingInfomation.Location = New System.Drawing.Point(10, 83)
        Me.btn_SettingInfomation.Name = "btn_SettingInfomation"
        Me.btn_SettingInfomation.OverlapOptimize = True
        Me.btn_SettingInfomation.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.btn_SettingInfomation.Radius = 3
        Me.btn_SettingInfomation.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_SettingInfomation.Size = New System.Drawing.Size(166, 122)
        Me.btn_SettingInfomation.TabIndex = 57
        Me.btn_SettingInfomation.TextColor = System.Drawing.Color.DarkOrange
        Me.btn_SettingInfomation.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_SettingInfomation.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.btn_SettingInfomation.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.btn_SettingInfomation.Wordwrap = False
        '
        'btn_back0
        '
        Me.btn_back0.BackGround = Me.innerForm_SetMenu
        Me.btn_back0.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_back0.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_back0.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.btn_back0.Font = New System.Drawing.Font("Arial", 13.0!, System.Drawing.FontStyle.Bold)
        Me.btn_back0.LineSpacing = 0.0!
        Me.btn_back0.Location = New System.Drawing.Point(700, 409)
        Me.btn_back0.Name = "btn_back0"
        Me.btn_back0.OverlapOptimize = True
        Me.btn_back0.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.btn_back0.Radius = 3
        Me.btn_back0.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_back0.Size = New System.Drawing.Size(90, 63)
        Me.btn_back0.TabIndex = 56
        Me.btn_back0.TextColor = System.Drawing.Color.DarkOrange
        Me.btn_back0.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_back0.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.btn_back0.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.btn_back0.Wordwrap = False
        '
        'btn_DrivingMonitor
        '
        Me.btn_DrivingMonitor.BackGround = Me.innerForm_SetMenu
        Me.btn_DrivingMonitor.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_DrivingMonitor.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_DrivingMonitor.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.btn_DrivingMonitor.Font = New System.Drawing.Font("Arial", 13.0!, System.Drawing.FontStyle.Bold)
        Me.btn_DrivingMonitor.LineSpacing = 0.0!
        Me.btn_DrivingMonitor.Location = New System.Drawing.Point(701, 269)
        Me.btn_DrivingMonitor.Name = "btn_DrivingMonitor"
        Me.btn_DrivingMonitor.OverlapOptimize = True
        Me.btn_DrivingMonitor.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.btn_DrivingMonitor.Radius = 3
        Me.btn_DrivingMonitor.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_DrivingMonitor.Size = New System.Drawing.Size(90, 63)
        Me.btn_DrivingMonitor.TabIndex = 55
        Me.btn_DrivingMonitor.TextColor = System.Drawing.Color.DarkOrange
        Me.btn_DrivingMonitor.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_DrivingMonitor.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.btn_DrivingMonitor.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.btn_DrivingMonitor.Wordwrap = False
        '
        'btn_DrivingSetting
        '
        Me.btn_DrivingSetting.BackGround = Me.innerForm_SetMenu
        Me.btn_DrivingSetting.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_DrivingSetting.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_DrivingSetting.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.btn_DrivingSetting.Font = New System.Drawing.Font("Arial", 13.0!, System.Drawing.FontStyle.Bold)
        Me.btn_DrivingSetting.LineSpacing = 0.0!
        Me.btn_DrivingSetting.Location = New System.Drawing.Point(700, 199)
        Me.btn_DrivingSetting.Name = "btn_DrivingSetting"
        Me.btn_DrivingSetting.OverlapOptimize = True
        Me.btn_DrivingSetting.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.btn_DrivingSetting.Radius = 3
        Me.btn_DrivingSetting.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_DrivingSetting.Size = New System.Drawing.Size(90, 63)
        Me.btn_DrivingSetting.TabIndex = 54
        Me.btn_DrivingSetting.TextColor = System.Drawing.Color.DarkOrange
        Me.btn_DrivingSetting.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_DrivingSetting.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.btn_DrivingSetting.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.btn_DrivingSetting.Wordwrap = False
        '
        'btn_SensorInfo
        '
        Me.btn_SensorInfo.BackGround = Me.innerForm_SetMenu
        Me.btn_SensorInfo.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_SensorInfo.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_SensorInfo.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.btn_SensorInfo.Font = New System.Drawing.Font("Arial", 13.0!, System.Drawing.FontStyle.Bold)
        Me.btn_SensorInfo.LineSpacing = 0.0!
        Me.btn_SensorInfo.Location = New System.Drawing.Point(701, 339)
        Me.btn_SensorInfo.Name = "btn_SensorInfo"
        Me.btn_SensorInfo.OverlapOptimize = True
        Me.btn_SensorInfo.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.btn_SensorInfo.Radius = 3
        Me.btn_SensorInfo.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_SensorInfo.Size = New System.Drawing.Size(90, 63)
        Me.btn_SensorInfo.TabIndex = 53
        Me.btn_SensorInfo.TextColor = System.Drawing.Color.DarkOrange
        Me.btn_SensorInfo.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_SensorInfo.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.btn_SensorInfo.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.btn_SensorInfo.Wordwrap = False
        '
        'btn_ViewData
        '
        Me.btn_ViewData.BackGround = Me.innerForm_SetMenu
        Me.btn_ViewData.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_ViewData.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_ViewData.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.btn_ViewData.Font = New System.Drawing.Font("Arial", 13.0!, System.Drawing.FontStyle.Bold)
        Me.btn_ViewData.LineSpacing = 0.0!
        Me.btn_ViewData.Location = New System.Drawing.Point(700, 59)
        Me.btn_ViewData.Name = "btn_ViewData"
        Me.btn_ViewData.OverlapOptimize = True
        Me.btn_ViewData.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.btn_ViewData.Radius = 3
        Me.btn_ViewData.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_ViewData.Size = New System.Drawing.Size(90, 63)
        Me.btn_ViewData.TabIndex = 52
        Me.btn_ViewData.TextColor = System.Drawing.Color.DarkOrange
        Me.btn_ViewData.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_ViewData.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.btn_ViewData.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.btn_ViewData.Wordwrap = False
        '
        'Set_Config
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.AutoScroll = True
        Me.ClientSize = New System.Drawing.Size(3432, 1092)
        Me.ControlBox = False
        Me.Controls.Add(Me.gb_pHSetting)
        Me.Controls.Add(Me.inner_DeviceTest)
        Me.Controls.Add(Me.inner_SetCom)
        Me.Controls.Add(Me.gb_ECSetting)
        Me.Controls.Add(Me.inner_SetSensorCorrection)
        Me.Controls.Add(Me.inner_SetAlert)
        Me.Controls.Add(Me.inner_SetValve)
        Me.Controls.Add(Me.innerForm_SetBase)
        Me.Controls.Add(Me.innerForm_SetMenu)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Name = "Set_Config"
        Me.Text = "Set_Config"
        Me.gb_pHSetting.ResumeLayout(False)
        Me.gb_ECSetting.ResumeLayout(False)
        Me.inner_DeviceTest.ResumeLayout(False)
        Me.inner_SetCom.ResumeLayout(False)
        Me.form_IpSetting.ResumeLayout(False)
        Me.inner_SetSensorCorrection.ResumeLayout(False)
        Me.inner_SetAlert.ResumeLayout(False)
        Me.inner_SetValve.ResumeLayout(False)
        Me.innerForm_SetBase.ResumeLayout(False)
        Me.innerForm_SetMenu.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents innerForm_SetMenu As SmartX.SmartInnerForm
    Friend WithEvents btn_back0 As SmartX.SmartLabel
    Friend WithEvents btn_DrivingMonitor As SmartX.SmartLabel
    Friend WithEvents btn_DrivingSetting As SmartX.SmartLabel
    Friend WithEvents btn_SensorInfo As SmartX.SmartLabel
    Friend WithEvents btn_ViewData As SmartX.SmartLabel
    Friend WithEvents btn_test As SmartX.SmartLabel
    Friend WithEvents btn_comset As SmartX.SmartLabel
    Friend WithEvents btn_correction As SmartX.SmartLabel
    Friend WithEvents btn_alert As SmartX.SmartLabel
    Friend WithEvents btn_valve As SmartX.SmartLabel
    Friend WithEvents btn_base As SmartX.SmartLabel
    Friend WithEvents btn_SettingInfomation As SmartX.SmartLabel
    Friend WithEvents innerForm_SetBase As SmartX.SmartInnerForm
    Friend WithEvents SmartLabel7 As SmartX.SmartLabel
    Friend WithEvents cb_AreaControl As SmartX.SmartCheckBox
    Friend WithEvents ud_Area2_1_cnt As SmartX.SmartUpDown
    Friend WithEvents ud_Area2_2_cnt As SmartX.SmartUpDown
    Friend WithEvents radio_100 As SmartX.SmartRadioButton
    Friend WithEvents radio_200 As SmartX.SmartRadioButton
    Friend WithEvents radio_150 As SmartX.SmartRadioButton
    Friend WithEvents radio_Eline_3 As SmartX.SmartRadioButton
    Friend WithEvents radio_Eline_2 As SmartX.SmartRadioButton
    Friend WithEvents radio_Dline_4 As SmartX.SmartRadioButton
    Friend WithEvents radio_Dline_3 As SmartX.SmartRadioButton
    Friend WithEvents radio_Dline_2 As SmartX.SmartRadioButton
    Friend WithEvents radio_Eline_1 As SmartX.SmartRadioButton
    Friend WithEvents radio_Dline_1 As SmartX.SmartRadioButton
    Friend WithEvents radio_Cline_2 As SmartX.SmartRadioButton
    Friend WithEvents radio_Cline_1 As SmartX.SmartRadioButton
    Friend WithEvents radio_Bline_1 As SmartX.SmartRadioButton
    Friend WithEvents radio_Aline_1 As SmartX.SmartRadioButton
    Friend WithEvents ud_Line_1_cnt As SmartX.SmartUpDown
    Friend WithEvents radio_monitorPhSensor_N As SmartX.SmartRadioButton
    Friend WithEvents radio_monitorPhSensor_Y As SmartX.SmartRadioButton
    Friend WithEvents radio_SupplyCycle_2 As SmartX.SmartRadioButton
    Friend WithEvents radio_SupplyCycle_1 As SmartX.SmartRadioButton
    Friend WithEvents radio_supply_sec As SmartX.SmartRadioButton
    Friend WithEvents radio_supply_min As SmartX.SmartRadioButton
    Friend WithEvents radio_decimapoint_2 As SmartX.SmartRadioButton
    Friend WithEvents radio_decimapoint_1 As SmartX.SmartRadioButton
    Friend WithEvents radio_Insolation_N As SmartX.SmartRadioButton
    Friend WithEvents radio_Insolation_Y As SmartX.SmartRadioButton
    Friend WithEvents radio_FlowMeter_N As SmartX.SmartRadioButton
    Friend WithEvents radio_FlowMeter_Y As SmartX.SmartRadioButton
    Friend WithEvents datepicker_harvestDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents datepicker_plantDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents cb_sensor_1 As SmartX.SmartCheckBox
    Friend WithEvents ud_supplyInterval As SmartX.SmartUpDown
    Friend WithEvents cb_sensor_2 As SmartX.SmartCheckBox
    Friend WithEvents btn_save_base As SmartX.SmartButton
    Friend WithEvents btn_back1 As SmartX.SmartButton
    Friend WithEvents inner_SetValve As SmartX.SmartInnerForm
    Friend WithEvents btn_save_valve As SmartX.SmartButton
    Friend WithEvents btn_back3 As SmartX.SmartButton
    Friend WithEvents ud_agitator_StartTime As SmartX.SmartUpDown
    Friend WithEvents cb_agitator_User As SmartX.SmartCheckBox
    Friend WithEvents ud_agitator_StopTime As SmartX.SmartUpDown
    Friend WithEvents ud_agitator_PlayTime As SmartX.SmartUpDown
    Friend WithEvents ud_agitator_EndTime As SmartX.SmartUpDown
    Friend WithEvents inner_SetAlert As SmartX.SmartInnerForm
    Friend WithEvents cb_Stop_ec As SmartX.SmartCheckBox
    Friend WithEvents cb_alam_ec As SmartX.SmartCheckBox
    Friend WithEvents ud_ec_high As SmartX.SmartUpDown
    Friend WithEvents cb_alam_FluxWarning As SmartX.SmartCheckBox
    Friend WithEvents cb_Stop_FluxWarning As SmartX.SmartCheckBox
    Friend WithEvents cb_alam_lowWater As SmartX.SmartCheckBox
    Friend WithEvents cb_Stop_lowWater As SmartX.SmartCheckBox
    Friend WithEvents cb_alam_phValue_distinction As SmartX.SmartCheckBox
    Friend WithEvents cb_Stop_phValue_distinction As SmartX.SmartCheckBox
    Friend WithEvents cb_alam_ph As SmartX.SmartCheckBox
    Friend WithEvents cb_Stop_ph As SmartX.SmartCheckBox
    Friend WithEvents ud_ec_low As SmartX.SmartUpDown
    Friend WithEvents ud_ph_low As SmartX.SmartUpDown
    Friend WithEvents ud_ph_high As SmartX.SmartUpDown
    Friend WithEvents ud_phValue_distinction As SmartX.SmartUpDown
    Friend WithEvents ud_discharge_low As SmartX.SmartUpDown
    Friend WithEvents ud_discharge_high As SmartX.SmartUpDown
    Friend WithEvents ud_Restart_Count As SmartX.SmartUpDown
    Friend WithEvents ud_Restart_Time As SmartX.SmartUpDown
    Friend WithEvents radio_ECWarning_N As SmartX.SmartRadioButton
    Friend WithEvents radio_ECWarning_Y As SmartX.SmartRadioButton
    Friend WithEvents radio_phValue_distinction_N As SmartX.SmartRadioButton
    Friend WithEvents radio_phValue_distinction_Y As SmartX.SmartRadioButton
    Friend WithEvents radio_pHWarning_N As SmartX.SmartRadioButton
    Friend WithEvents radio_pHWarning_Y As SmartX.SmartRadioButton
    Friend WithEvents radio_LowWaterWarning_N As SmartX.SmartRadioButton
    Friend WithEvents radio_LowWaterWarning_Y As SmartX.SmartRadioButton
    Friend WithEvents radio_ReStart_N As SmartX.SmartRadioButton
    Friend WithEvents radio_ReStart_Y As SmartX.SmartRadioButton
    Friend WithEvents radio_FluxWarning_N As SmartX.SmartRadioButton
    Friend WithEvents radio_FluxWarning_Y As SmartX.SmartRadioButton
    Friend WithEvents inner_SetSensorCorrection As SmartX.SmartInnerForm
    Friend WithEvents btn_save_alert As SmartX.SmartButton
    Friend WithEvents btn_back4 As SmartX.SmartButton
    Friend WithEvents btn_alam_Use As SmartX.SmartButton
    Friend WithEvents btn_alam_Clear As SmartX.SmartButton
    Friend WithEvents label_ec As SmartX.SmartLabel
    Friend WithEvents ud_ec_correctionV As SmartX.SmartUpDown
    Friend WithEvents label_ec_correction As SmartX.SmartLabel
    Friend WithEvents ud_mTemp_correctionV As SmartX.SmartUpDown
    Friend WithEvents label_mTemp_correction As SmartX.SmartLabel
    Friend WithEvents label_mTemp As SmartX.SmartLabel
    Friend WithEvents ud_solar_correctionV As SmartX.SmartUpDown
    Friend WithEvents label_solar_correction As SmartX.SmartLabel
    Friend WithEvents label_solar As SmartX.SmartLabel
    Friend WithEvents ud_monitorPh_correctionV As SmartX.SmartUpDown
    Friend WithEvents label_monitorPh_correction As SmartX.SmartLabel
    Friend WithEvents label_monitorPh As SmartX.SmartLabel
    Friend WithEvents ud_ph_correctionV As SmartX.SmartUpDown
    Friend WithEvents label_ph_correction As SmartX.SmartLabel
    Friend WithEvents label_ph As SmartX.SmartLabel
    Friend WithEvents ud_CO2_correctionV_A As SmartX.SmartUpDown
    Friend WithEvents label_CO2_correction_A As SmartX.SmartLabel
    Friend WithEvents label_CO2_A As SmartX.SmartLabel
    Friend WithEvents ud_rHumidity_correctionV_A As SmartX.SmartUpDown
    Friend WithEvents label_rHumidity_correction_A As SmartX.SmartLabel
    Friend WithEvents label_rHumidity_A As SmartX.SmartLabel
    Friend WithEvents ud_rTemp_correctionV_A As SmartX.SmartUpDown
    Friend WithEvents label_rTemp_correction_A As SmartX.SmartLabel
    Friend WithEvents label_rTemp_A As SmartX.SmartLabel
    Friend WithEvents label_NowSenSerValue As SmartX.SmartLabel
    Friend WithEvents label_NowMoistureConTent As SmartX.SmartLabel
    Friend WithEvents ud_MinWatherValueSetting As SmartX.SmartUpDown
    Friend WithEvents ud_MaxWatherValueSetting As SmartX.SmartUpDown
    Friend WithEvents btn_save_correction As SmartX.SmartButton
    Friend WithEvents btn_back5 As SmartX.SmartButton
    Friend WithEvents cb_AutoUpdate As SmartX.SmartCheckBox
    Friend WithEvents inner_SetCom As SmartX.SmartInnerForm
    Friend WithEvents btn_save_comset As SmartX.SmartButton
    Friend WithEvents btn_back6 As SmartX.SmartButton
    Friend WithEvents btn_calibration As SmartX.SmartButton
    Friend WithEvents ud_COM As SmartX.SmartUpDown
    Friend WithEvents btn_comSave As SmartX.SmartButton
    Friend WithEvents btn_sound As SmartX.SmartButton
    Friend WithEvents btn_date As SmartX.SmartButton
    Friend WithEvents btn_backUp As SmartX.SmartButton
    Friend WithEvents btn_num1 As SmartX.SmartButton
    Friend WithEvents tb_password As System.Windows.Forms.TextBox
    Friend WithEvents btn_networkSetting As SmartX.SmartButton
    Friend WithEvents btn_Load As SmartX.SmartButton
    Friend WithEvents cb_password As SmartX.SmartCheckBox
    Friend WithEvents radio_serverN As SmartX.SmartRadioButton
    Friend WithEvents radio_etcServer As SmartX.SmartRadioButton
    Friend WithEvents radio_WellsysServerY As SmartX.SmartRadioButton
    Friend WithEvents radio_FarmserverY As SmartX.SmartRadioButton
    Friend WithEvents radio_N As SmartX.SmartRadioButton
    Friend WithEvents radio_MR As SmartX.SmartRadioButton
    Friend WithEvents radio_R As SmartX.SmartRadioButton
    Friend WithEvents inner_DeviceTest As SmartX.SmartInnerForm
    Friend WithEvents btn_back7 As SmartX.SmartButton
    Friend WithEvents SmartConfigs1 As SmartX.SmartConfigs
    Friend WithEvents SmartFile1 As SmartX.SmartFile
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents form_IpSetting As SmartX.SmartGroupBox
    Friend WithEvents txt_etcport As System.Windows.Forms.TextBox
    Friend WithEvents txt_etcip As System.Windows.Forms.TextBox
    Friend WithEvents label_deviceGateWay As System.Windows.Forms.TextBox
    Friend WithEvents label_deviceServer As System.Windows.Forms.TextBox
    Friend WithEvents label_networkClose As SmartX.SmartLabel
    Friend WithEvents label_networkInit As SmartX.SmartLabel
    Friend WithEvents label_devicePort As System.Windows.Forms.TextBox
    Friend WithEvents label_deviceSerialNumber As System.Windows.Forms.TextBox
    Friend WithEvents label_deviceIp As System.Windows.Forms.TextBox
    Friend WithEvents gb_pHSetting As SmartX.SmartGroupBox
    Friend WithEvents btn_ph_init As System.Windows.Forms.Button
    Friend WithEvents lb_ph_highSetting As SmartX.SmartLabel
    Friend WithEvents lb_ph_lowSetting As SmartX.SmartLabel
    Friend WithEvents SmartLabel5 As SmartX.SmartLabel
    Friend WithEvents SmartLabel6 As SmartX.SmartLabel
    Friend WithEvents btn_ph_high As System.Windows.Forms.Button
    Friend WithEvents btn_ph_low As System.Windows.Forms.Button
    Friend WithEvents btn_ph_ok As System.Windows.Forms.Button
    Friend WithEvents gb_ECSetting As SmartX.SmartGroupBox
    Friend WithEvents btn_ec_init As System.Windows.Forms.Button
    Friend WithEvents lb_ec_highSetting As SmartX.SmartLabel
    Friend WithEvents lb_ec_lowSetting As SmartX.SmartLabel
    Friend WithEvents SmartLabel2 As SmartX.SmartLabel
    Friend WithEvents SmartLabel1 As SmartX.SmartLabel
    Friend WithEvents btn_ec_high As System.Windows.Forms.Button
    Friend WithEvents btn_ec_low As System.Windows.Forms.Button
    Friend WithEvents btn_ec_ok As System.Windows.Forms.Button
    Friend WithEvents network_keybord As SmartX.SmartKeyboard
    Friend WithEvents radio_sensor_1 As SmartX.SmartRadioButton
    Friend WithEvents radio_sensor_2 As SmartX.SmartRadioButton
    Friend WithEvents cb_sensor_3 As SmartX.SmartCheckBox
    Friend WithEvents btn_test1 As SmartX.SmartButton
    Friend WithEvents btn_test3 As SmartX.SmartButton
    Friend WithEvents btn_test5 As SmartX.SmartButton
    Friend WithEvents btn_test4 As SmartX.SmartButton
    Friend WithEvents btn_test2 As SmartX.SmartButton
    Friend WithEvents btn_test10 As SmartX.SmartButton
    Friend WithEvents btn_test9 As SmartX.SmartButton
    Friend WithEvents btn_test8 As SmartX.SmartButton
    Friend WithEvents btn_test7 As SmartX.SmartButton
    Friend WithEvents btn_test6 As SmartX.SmartButton
    Friend WithEvents btn_test25 As SmartX.SmartButton
    Friend WithEvents btn_test24 As SmartX.SmartButton
    Friend WithEvents btn_test23 As SmartX.SmartButton
    Friend WithEvents btn_test22 As SmartX.SmartButton
    Friend WithEvents btn_test21 As SmartX.SmartButton
    Friend WithEvents btn_test20 As SmartX.SmartButton
    Friend WithEvents btn_test19 As SmartX.SmartButton
    Friend WithEvents btn_test18 As SmartX.SmartButton
    Friend WithEvents btn_test17 As SmartX.SmartButton
    Friend WithEvents btn_test16 As SmartX.SmartButton
    Friend WithEvents btn_test15 As SmartX.SmartButton
    Friend WithEvents btn_test14 As SmartX.SmartButton
End Class
