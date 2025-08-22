<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Public Class Main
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
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Main))
        Me.smart_form = New SmartX.SmartForm
        Me.img_AreaPort = New SmartX.SmartPictureBox
        Me.img_agitator = New SmartX.SmartPictureBox
        Me.img_E_area = New SmartX.SmartPictureBox
        Me.img_D_area = New SmartX.SmartPictureBox
        Me.img_C_area = New SmartX.SmartPictureBox
        Me.img_B_area = New SmartX.SmartPictureBox
        Me.img_A_area = New SmartX.SmartPictureBox
        Me.label_exPH = New SmartX.SmartLabel
        Me.img_exPH = New SmartX.SmartPictureBox
        Me.img_LowWaterWarning = New SmartX.SmartPictureBox
        Me.img_SupplyPump = New SmartX.SmartPictureBox
        Me.img_CyclePump = New SmartX.SmartPictureBox
        Me.SmartPictureBox1 = New SmartX.SmartPictureBox
        Me.txt_disp = New System.Windows.Forms.TextBox
        Me.label_exEC = New SmartX.SmartLabel
        Me.label_Control_Mode1 = New SmartX.SmartLabel
        Me.label_Version_D = New SmartX.SmartLabel
        Me.btn_Off = New SmartX.SmartLabel
        Me.btn_SensorInfo = New SmartX.SmartLabel
        Me.btn_DrivingSetting = New SmartX.SmartLabel
        Me.btn_Setting = New SmartX.SmartLabel
        Me.btn_ViewData = New SmartX.SmartLabel
        Me.SBar = New SmartX.SmartProgressBar
        Me.label_info = New SmartX.SmartLabel
        Me.img_PhWarning = New SmartX.SmartPictureBox
        Me.img_ECWarning = New SmartX.SmartPictureBox
        Me.label_PH = New SmartX.SmartLabel
        Me.label_setPH = New SmartX.SmartLabel
        Me.label_EC = New SmartX.SmartLabel
        Me.label_setEC = New SmartX.SmartLabel
        Me.label_Sunset_D = New SmartX.SmartLabel
        Me.label_Sunrise_D = New SmartX.SmartLabel
        Me.label_Time_D = New SmartX.SmartLabel
        Me.pH_Gage = New SmartX.SmartPictureBox
        Me.EC_Gage = New SmartX.SmartPictureBox
        Me.btn_Pause = New SmartX.SmartButton
        Me.btn_Emergency = New SmartX.SmartButton
        Me.label_supplyCnt2 = New SmartX.SmartLabel
        Me.label_supplyCnt = New SmartX.SmartLabel
        Me.label_agitator = New SmartX.SmartLabel
        Me.label_minPerQuantity = New SmartX.SmartLabel
        Me.label_supply = New SmartX.SmartLabel
        Me.label_Solar_1 = New SmartX.SmartLabel
        Me.label_Control_Info = New SmartX.SmartLabel
        Me.label_Driving_Mode1 = New SmartX.SmartLabel
        Me.SmartLabel7 = New SmartX.SmartLabel
        Me.SmartLabel5 = New SmartX.SmartLabel
        Me.SmartLabel1 = New SmartX.SmartLabel
        Me.SmartLabel3 = New SmartX.SmartLabel
        Me.SmartLabel4 = New SmartX.SmartLabel
        Me.SmartLabel2 = New SmartX.SmartLabel
        Me.SmartLabel6 = New SmartX.SmartLabel
        Me.S_GPIO_B = New SmartX.SmartGPIO(Me.components)
        Me.SmartTimer1 = New SmartX.SmartTimer
        Me.Timer1 = New System.Windows.Forms.Timer
        Me.Timer2 = New System.Windows.Forms.Timer
        Me.Timer3 = New System.Windows.Forms.Timer
        Me.Timer4 = New System.Windows.Forms.Timer
        Me.mscom0 = New System.IO.Ports.SerialPort(Me.components)
        Me.mscom3 = New System.IO.Ports.SerialPort(Me.components)
        Me.SmartWatchDog1 = New SmartX.SmartWatchDog(Me.components)
        Me.SmartTimer2 = New SmartX.SmartTimer
        Me.SmartPWM1 = New SmartX.SmartPWM(Me.components)
        Me.SmartSerialPort1 = New SmartX.SmartSerialPort(Me.components)
        Me.Stsd1 = New SmartX.SmartSound(Me.components)
        Me.S_GPIO_C = New SmartX.SmartGPIO(Me.components)
        Me.S_GPIO_D = New SmartX.SmartGPIO(Me.components)
        Me.S_GPIO_E = New SmartX.SmartGPIO(Me.components)
        Me.S_GPIO_F = New SmartX.SmartGPIO(Me.components)
        Me.S_GPIO_G = New SmartX.SmartGPIO(Me.components)
        Me.S_GPIO_H = New SmartX.SmartGPIO(Me.components)
        Me.SmartADC1 = New SmartX.SmartADC
        Me.SmartConfigs1 = New SmartX.SmartConfigs
        Me.SmartMemory1 = New SmartX.SmartMemory(Me.components)
        Me.SmartRemote1 = New SmartX.SmartRemote(Me.components)
        Me.filesave = New SmartX.SmartFile
        Me.filesave2 = New SmartX.SmartFile
        Me.filesave3 = New SmartX.SmartFile
        Me.SmartFile1 = New SmartX.SmartFile
        Me.SmartTCPClient1 = New SmartX.SmartTCPClient(Me.components)
        Me.SmartTimer3 = New SmartX.SmartTimer
        Me.mqtt_display = New System.Windows.Forms.Timer
        Me.fileSave4 = New SmartX.SmartFile
        Me.smart_form.SuspendLayout()
        Me.SuspendLayout()
        '
        'smart_form
        '
        Me.smart_form.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.smart_form.BackGroundFillStyle = SmartXUIBase.SmartUIControlFormBase.BackGroundFillStyles.UseBackImage
        Me.smart_form.BackImage = CType(resources.GetObject("smart_form.BackImage"), System.Drawing.Image)
        Me.smart_form.CenterLocation = False
        Me.smart_form.Controls.Add(Me.img_AreaPort)
        Me.smart_form.Controls.Add(Me.img_agitator)
        Me.smart_form.Controls.Add(Me.img_E_area)
        Me.smart_form.Controls.Add(Me.img_D_area)
        Me.smart_form.Controls.Add(Me.img_C_area)
        Me.smart_form.Controls.Add(Me.img_B_area)
        Me.smart_form.Controls.Add(Me.img_A_area)
        Me.smart_form.Controls.Add(Me.label_exPH)
        Me.smart_form.Controls.Add(Me.img_exPH)
        Me.smart_form.Controls.Add(Me.img_LowWaterWarning)
        Me.smart_form.Controls.Add(Me.img_SupplyPump)
        Me.smart_form.Controls.Add(Me.img_CyclePump)
        Me.smart_form.Controls.Add(Me.SmartPictureBox1)
        Me.smart_form.Controls.Add(Me.txt_disp)
        Me.smart_form.Controls.Add(Me.label_exEC)
        Me.smart_form.Controls.Add(Me.label_Control_Mode1)
        Me.smart_form.Controls.Add(Me.label_Version_D)
        Me.smart_form.Controls.Add(Me.btn_Off)
        Me.smart_form.Controls.Add(Me.btn_SensorInfo)
        Me.smart_form.Controls.Add(Me.btn_DrivingSetting)
        Me.smart_form.Controls.Add(Me.btn_Setting)
        Me.smart_form.Controls.Add(Me.btn_ViewData)
        Me.smart_form.Controls.Add(Me.SBar)
        Me.smart_form.Controls.Add(Me.label_info)
        Me.smart_form.Controls.Add(Me.img_PhWarning)
        Me.smart_form.Controls.Add(Me.img_ECWarning)
        Me.smart_form.Controls.Add(Me.label_PH)
        Me.smart_form.Controls.Add(Me.label_setPH)
        Me.smart_form.Controls.Add(Me.label_EC)
        Me.smart_form.Controls.Add(Me.label_setEC)
        Me.smart_form.Controls.Add(Me.label_Sunset_D)
        Me.smart_form.Controls.Add(Me.label_Sunrise_D)
        Me.smart_form.Controls.Add(Me.label_Time_D)
        Me.smart_form.Controls.Add(Me.pH_Gage)
        Me.smart_form.Controls.Add(Me.EC_Gage)
        Me.smart_form.Controls.Add(Me.btn_Pause)
        Me.smart_form.Controls.Add(Me.btn_Emergency)
        Me.smart_form.Controls.Add(Me.label_supplyCnt2)
        Me.smart_form.Controls.Add(Me.label_supplyCnt)
        Me.smart_form.Controls.Add(Me.label_agitator)
        Me.smart_form.Controls.Add(Me.label_minPerQuantity)
        Me.smart_form.Controls.Add(Me.label_supply)
        Me.smart_form.Controls.Add(Me.label_Solar_1)
        Me.smart_form.Controls.Add(Me.label_Control_Info)
        Me.smart_form.Controls.Add(Me.label_Driving_Mode1)
        Me.smart_form.Controls.Add(Me.SmartLabel7)
        Me.smart_form.Controls.Add(Me.SmartLabel5)
        Me.smart_form.Controls.Add(Me.SmartLabel1)
        Me.smart_form.Controls.Add(Me.SmartLabel3)
        Me.smart_form.Controls.Add(Me.SmartLabel4)
        Me.smart_form.Controls.Add(Me.SmartLabel2)
        Me.smart_form.Controls.Add(Me.SmartLabel6)
        Me.smart_form.GradationColorBottom = System.Drawing.Color.Gray
        Me.smart_form.GradationColorTop = System.Drawing.Color.White
        Me.smart_form.LCDDirection = SmartXUIBase.SmartUIControlFormBase.LCDDIRECTIONS.HORIZONTAL
        Me.smart_form.LCDSize = SmartXUIBase.SmartUIControlFormBase.LCDRESOLUTION.LCD800X480
        Me.smart_form.Location = New System.Drawing.Point(0, 0)
        Me.smart_form.MainForm = Nothing
        Me.smart_form.Mode = SmartXUIBase.SmartUIControlFormBase.RUNMODE.RUNTIME
        Me.smart_form.MouseCursor = SmartX.SmartForm.OnOff.OFF
        Me.smart_form.Name = "smart_form"
        Me.smart_form.PasswordDialog.AdminPassword = "123"
        Me.smart_form.PasswordDialog.Title = "관리자 비밀번호를 입력하세요"
        Me.smart_form.Size = New System.Drawing.Size(800, 480)
        Me.smart_form.SpecialFunctionClickMode = SmartXUIBase.SmartUIControlFormBase.SpecialFunctionClickModeType.SpecialFunctionClickEvent
        Me.smart_form.SpecialFunctionClickPointSize = 100
        Me.smart_form.UseMainMenu = False
        '
        'img_AreaPort
        '
        Me.img_AreaPort.AnimationGIF = Nothing
        Me.img_AreaPort.BackGround = Nothing
        Me.img_AreaPort.BackGroundColor = System.Drawing.Color.White
        Me.img_AreaPort.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.img_AreaPort.Image = CType(resources.GetObject("img_AreaPort.Image"), System.Drawing.Image)
        Me.img_AreaPort.ImageType = SmartX.SmartPictureBox.ImageTypes.Normal
        Me.img_AreaPort.IncrementType = SmartX.SmartPictureBox.IncrementTypes.RingCount
        Me.img_AreaPort.Interval = 100
        Me.img_AreaPort.Location = New System.Drawing.Point(97, 409)
        Me.img_AreaPort.Name = "img_AreaPort"
        Me.img_AreaPort.OverlapOptimize = True
        Me.img_AreaPort.Size = New System.Drawing.Size(32, 59)
        Me.img_AreaPort.SizeMode = SmartX.SmartPictureBox.PictureBoxSizeMode.ResizeControl
        Me.img_AreaPort.TabIndex = 780
        Me.img_AreaPort.TextColor = System.Drawing.Color.Black
        Me.img_AreaPort.TextColorDisable = System.Drawing.Color.Gray
        Me.img_AreaPort.Visible = False
        '
        'img_agitator
        '
        Me.img_agitator.AnimationGIF = Nothing
        Me.img_agitator.BackGround = Me.smart_form
        Me.img_agitator.BackGroundColor = System.Drawing.Color.Transparent
        Me.img_agitator.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.img_agitator.Image = CType(resources.GetObject("img_agitator.Image"), System.Drawing.Image)
        Me.img_agitator.ImageType = SmartX.SmartPictureBox.ImageTypes.Normal
        Me.img_agitator.IncrementType = SmartX.SmartPictureBox.IncrementTypes.RingCount
        Me.img_agitator.Interval = 100
        Me.img_agitator.Location = New System.Drawing.Point(512, 253)
        Me.img_agitator.Name = "img_agitator"
        Me.img_agitator.OverlapOptimize = True
        Me.img_agitator.Size = New System.Drawing.Size(41, 56)
        Me.img_agitator.SizeMode = SmartX.SmartPictureBox.PictureBoxSizeMode.ResizeControl
        Me.img_agitator.TabIndex = 779
        Me.img_agitator.TextColor = System.Drawing.Color.Black
        Me.img_agitator.TextColorDisable = System.Drawing.Color.Gray
        '
        'img_E_area
        '
        Me.img_E_area.AnimationGIF = Nothing
        Me.img_E_area.BackGround = Me.smart_form
        Me.img_E_area.BackGroundColor = System.Drawing.Color.Transparent
        Me.img_E_area.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.img_E_area.Image = CType(resources.GetObject("img_E_area.Image"), System.Drawing.Image)
        Me.img_E_area.ImageType = SmartX.SmartPictureBox.ImageTypes.Normal
        Me.img_E_area.IncrementType = SmartX.SmartPictureBox.IncrementTypes.RingCount
        Me.img_E_area.Interval = 100
        Me.img_E_area.Location = New System.Drawing.Point(490, 301)
        Me.img_E_area.Name = "img_E_area"
        Me.img_E_area.OverlapOptimize = True
        Me.img_E_area.Size = New System.Drawing.Size(28, 84)
        Me.img_E_area.SizeMode = SmartX.SmartPictureBox.PictureBoxSizeMode.ResizeControl
        Me.img_E_area.TabIndex = 778
        Me.img_E_area.TextColor = System.Drawing.Color.Black
        Me.img_E_area.TextColorDisable = System.Drawing.Color.Gray
        Me.img_E_area.Visible = False
        '
        'img_D_area
        '
        Me.img_D_area.AnimationGIF = Nothing
        Me.img_D_area.BackGround = Me.smart_form
        Me.img_D_area.BackGroundColor = System.Drawing.Color.Transparent
        Me.img_D_area.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.img_D_area.Image = CType(resources.GetObject("img_D_area.Image"), System.Drawing.Image)
        Me.img_D_area.ImageType = SmartX.SmartPictureBox.ImageTypes.Normal
        Me.img_D_area.IncrementType = SmartX.SmartPictureBox.IncrementTypes.RingCount
        Me.img_D_area.Interval = 100
        Me.img_D_area.Location = New System.Drawing.Point(453, 301)
        Me.img_D_area.Name = "img_D_area"
        Me.img_D_area.OverlapOptimize = True
        Me.img_D_area.Size = New System.Drawing.Size(28, 84)
        Me.img_D_area.SizeMode = SmartX.SmartPictureBox.PictureBoxSizeMode.ResizeControl
        Me.img_D_area.TabIndex = 777
        Me.img_D_area.TextColor = System.Drawing.Color.Black
        Me.img_D_area.TextColorDisable = System.Drawing.Color.Gray
        Me.img_D_area.Visible = False
        '
        'img_C_area
        '
        Me.img_C_area.AnimationGIF = Nothing
        Me.img_C_area.BackGround = Me.smart_form
        Me.img_C_area.BackGroundColor = System.Drawing.Color.Transparent
        Me.img_C_area.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.img_C_area.Image = CType(resources.GetObject("img_C_area.Image"), System.Drawing.Image)
        Me.img_C_area.ImageType = SmartX.SmartPictureBox.ImageTypes.Normal
        Me.img_C_area.IncrementType = SmartX.SmartPictureBox.IncrementTypes.RingCount
        Me.img_C_area.Interval = 100
        Me.img_C_area.Location = New System.Drawing.Point(417, 301)
        Me.img_C_area.Name = "img_C_area"
        Me.img_C_area.OverlapOptimize = True
        Me.img_C_area.Size = New System.Drawing.Size(28, 84)
        Me.img_C_area.SizeMode = SmartX.SmartPictureBox.PictureBoxSizeMode.ResizeControl
        Me.img_C_area.TabIndex = 776
        Me.img_C_area.TextColor = System.Drawing.Color.Black
        Me.img_C_area.TextColorDisable = System.Drawing.Color.Gray
        Me.img_C_area.Visible = False
        '
        'img_B_area
        '
        Me.img_B_area.AnimationGIF = Nothing
        Me.img_B_area.BackGround = Me.smart_form
        Me.img_B_area.BackGroundColor = System.Drawing.Color.Transparent
        Me.img_B_area.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.img_B_area.Image = CType(resources.GetObject("img_B_area.Image"), System.Drawing.Image)
        Me.img_B_area.ImageType = SmartX.SmartPictureBox.ImageTypes.Normal
        Me.img_B_area.IncrementType = SmartX.SmartPictureBox.IncrementTypes.RingCount
        Me.img_B_area.Interval = 100
        Me.img_B_area.Location = New System.Drawing.Point(380, 301)
        Me.img_B_area.Name = "img_B_area"
        Me.img_B_area.OverlapOptimize = True
        Me.img_B_area.Size = New System.Drawing.Size(28, 84)
        Me.img_B_area.SizeMode = SmartX.SmartPictureBox.PictureBoxSizeMode.ResizeControl
        Me.img_B_area.TabIndex = 775
        Me.img_B_area.TextColor = System.Drawing.Color.Black
        Me.img_B_area.TextColorDisable = System.Drawing.Color.Gray
        Me.img_B_area.Visible = False
        '
        'img_A_area
        '
        Me.img_A_area.AnimationGIF = Nothing
        Me.img_A_area.BackGround = Me.smart_form
        Me.img_A_area.BackGroundColor = System.Drawing.Color.Transparent
        Me.img_A_area.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.img_A_area.Image = CType(resources.GetObject("img_A_area.Image"), System.Drawing.Image)
        Me.img_A_area.ImageType = SmartX.SmartPictureBox.ImageTypes.Normal
        Me.img_A_area.IncrementType = SmartX.SmartPictureBox.IncrementTypes.RingCount
        Me.img_A_area.Interval = 100
        Me.img_A_area.Location = New System.Drawing.Point(343, 301)
        Me.img_A_area.Name = "img_A_area"
        Me.img_A_area.OverlapOptimize = True
        Me.img_A_area.Size = New System.Drawing.Size(28, 84)
        Me.img_A_area.SizeMode = SmartX.SmartPictureBox.PictureBoxSizeMode.ResizeControl
        Me.img_A_area.TabIndex = 774
        Me.img_A_area.TextColor = System.Drawing.Color.Black
        Me.img_A_area.TextColorDisable = System.Drawing.Color.Gray
        Me.img_A_area.Visible = False
        '
        'label_exPH
        '
        Me.label_exPH.BackGround = Me.smart_form
        Me.label_exPH.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_exPH.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_exPH.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_exPH.Font = New System.Drawing.Font("Arial", 18.0!, System.Drawing.FontStyle.Bold)
        Me.label_exPH.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.label_exPH.LineSpacing = 0.0!
        Me.label_exPH.Location = New System.Drawing.Point(614, 120)
        Me.label_exPH.Name = "label_exPH"
        Me.label_exPH.OverlapOptimize = True
        Me.label_exPH.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_exPH.Radius = 3
        Me.label_exPH.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_exPH.Size = New System.Drawing.Size(78, 25)
        Me.label_exPH.TabIndex = 773
        Me.label_exPH.Text = "1.95"
        Me.label_exPH.TextColor = System.Drawing.Color.DeepSkyBlue
        Me.label_exPH.TextColorDisable = System.Drawing.Color.Gray
        Me.label_exPH.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_exPH.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_exPH.Visible = False
        Me.label_exPH.Wordwrap = False
        '
        'img_exPH
        '
        Me.img_exPH.AnimationGIF = Nothing
        Me.img_exPH.BackGround = Nothing
        Me.img_exPH.BackGroundColor = System.Drawing.Color.White
        Me.img_exPH.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.img_exPH.Image = CType(resources.GetObject("img_exPH.Image"), System.Drawing.Image)
        Me.img_exPH.ImageType = SmartX.SmartPictureBox.ImageTypes.Normal
        Me.img_exPH.IncrementType = SmartX.SmartPictureBox.IncrementTypes.RingCount
        Me.img_exPH.Interval = 100
        Me.img_exPH.Location = New System.Drawing.Point(553, 122)
        Me.img_exPH.Name = "img_exPH"
        Me.img_exPH.OverlapOptimize = True
        Me.img_exPH.Size = New System.Drawing.Size(57, 19)
        Me.img_exPH.SizeMode = SmartX.SmartPictureBox.PictureBoxSizeMode.ResizeControl
        Me.img_exPH.TabIndex = 772
        Me.img_exPH.Text = "SmartPictureBox2"
        Me.img_exPH.TextColor = System.Drawing.Color.Black
        Me.img_exPH.TextColorDisable = System.Drawing.Color.Gray
        Me.img_exPH.Visible = False
        '
        'img_LowWaterWarning
        '
        Me.img_LowWaterWarning.AnimationGIF = Nothing
        Me.img_LowWaterWarning.BackGround = Me.smart_form
        Me.img_LowWaterWarning.BackGroundColor = System.Drawing.Color.Transparent
        Me.img_LowWaterWarning.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.img_LowWaterWarning.Image = CType(resources.GetObject("img_LowWaterWarning.Image"), System.Drawing.Image)
        Me.img_LowWaterWarning.ImageType = SmartX.SmartPictureBox.ImageTypes.Normal
        Me.img_LowWaterWarning.IncrementType = SmartX.SmartPictureBox.IncrementTypes.RingCount
        Me.img_LowWaterWarning.Interval = 100
        Me.img_LowWaterWarning.Location = New System.Drawing.Point(145, 344)
        Me.img_LowWaterWarning.Name = "img_LowWaterWarning"
        Me.img_LowWaterWarning.OverlapOptimize = True
        Me.img_LowWaterWarning.Size = New System.Drawing.Size(76, 53)
        Me.img_LowWaterWarning.SizeMode = SmartX.SmartPictureBox.PictureBoxSizeMode.ResizeControl
        Me.img_LowWaterWarning.TabIndex = 771
        Me.img_LowWaterWarning.TextColor = System.Drawing.Color.Black
        Me.img_LowWaterWarning.TextColorDisable = System.Drawing.Color.Gray
        Me.img_LowWaterWarning.Visible = False
        '
        'img_SupplyPump
        '
        Me.img_SupplyPump.AnimationGIF = Nothing
        Me.img_SupplyPump.BackGround = Me.smart_form
        Me.img_SupplyPump.BackGroundColor = System.Drawing.Color.Transparent
        Me.img_SupplyPump.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.img_SupplyPump.Image = CType(resources.GetObject("img_SupplyPump.Image"), System.Drawing.Image)
        Me.img_SupplyPump.ImageType = SmartX.SmartPictureBox.ImageTypes.Normal
        Me.img_SupplyPump.IncrementType = SmartX.SmartPictureBox.IncrementTypes.RingCount
        Me.img_SupplyPump.Interval = 100
        Me.img_SupplyPump.Location = New System.Drawing.Point(223, 348)
        Me.img_SupplyPump.Name = "img_SupplyPump"
        Me.img_SupplyPump.OverlapOptimize = True
        Me.img_SupplyPump.Size = New System.Drawing.Size(66, 26)
        Me.img_SupplyPump.SizeMode = SmartX.SmartPictureBox.PictureBoxSizeMode.ResizeControl
        Me.img_SupplyPump.TabIndex = 770
        Me.img_SupplyPump.TextColor = System.Drawing.Color.Black
        Me.img_SupplyPump.TextColorDisable = System.Drawing.Color.Gray
        Me.img_SupplyPump.Visible = False
        '
        'img_CyclePump
        '
        Me.img_CyclePump.AnimationGIF = Nothing
        Me.img_CyclePump.BackGround = Me.smart_form
        Me.img_CyclePump.BackGroundColor = System.Drawing.Color.Transparent
        Me.img_CyclePump.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.img_CyclePump.Image = CType(resources.GetObject("img_CyclePump.Image"), System.Drawing.Image)
        Me.img_CyclePump.ImageType = SmartX.SmartPictureBox.ImageTypes.Normal
        Me.img_CyclePump.IncrementType = SmartX.SmartPictureBox.IncrementTypes.RingCount
        Me.img_CyclePump.Interval = 100
        Me.img_CyclePump.Location = New System.Drawing.Point(296, 301)
        Me.img_CyclePump.Name = "img_CyclePump"
        Me.img_CyclePump.OverlapOptimize = True
        Me.img_CyclePump.Size = New System.Drawing.Size(41, 41)
        Me.img_CyclePump.SizeMode = SmartX.SmartPictureBox.PictureBoxSizeMode.ResizeControl
        Me.img_CyclePump.TabIndex = 769
        Me.img_CyclePump.TextColor = System.Drawing.Color.Black
        Me.img_CyclePump.TextColorDisable = System.Drawing.Color.Gray
        Me.img_CyclePump.Visible = False
        '
        'SmartPictureBox1
        '
        Me.SmartPictureBox1.AnimationGIF = Nothing
        Me.SmartPictureBox1.BackGround = Me.smart_form
        Me.SmartPictureBox1.BackGroundColor = System.Drawing.Color.Transparent
        Me.SmartPictureBox1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.SmartPictureBox1.Image = CType(resources.GetObject("SmartPictureBox1.Image"), System.Drawing.Image)
        Me.SmartPictureBox1.ImageType = SmartX.SmartPictureBox.ImageTypes.Normal
        Me.SmartPictureBox1.IncrementType = SmartX.SmartPictureBox.IncrementTypes.RingCount
        Me.SmartPictureBox1.Interval = 100
        Me.SmartPictureBox1.Location = New System.Drawing.Point(177, 301)
        Me.SmartPictureBox1.Name = "SmartPictureBox1"
        Me.SmartPictureBox1.OverlapOptimize = True
        Me.SmartPictureBox1.Size = New System.Drawing.Size(41, 41)
        Me.SmartPictureBox1.SizeMode = SmartX.SmartPictureBox.PictureBoxSizeMode.ResizeControl
        Me.SmartPictureBox1.TabIndex = 768
        Me.SmartPictureBox1.TextColor = System.Drawing.Color.Black
        Me.SmartPictureBox1.TextColorDisable = System.Drawing.Color.Gray
        Me.SmartPictureBox1.Visible = False
        '
        'txt_disp
        '
        Me.txt_disp.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txt_disp.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.txt_disp.Location = New System.Drawing.Point(476, 434)
        Me.txt_disp.Name = "txt_disp"
        Me.txt_disp.Size = New System.Drawing.Size(55, 23)
        Me.txt_disp.TabIndex = 765
        Me.txt_disp.Visible = False
        '
        'label_exEC
        '
        Me.label_exEC.BackGround = Me.smart_form
        Me.label_exEC.BackGroundColor = System.Drawing.Color.Silver
        Me.label_exEC.BorderColor = System.Drawing.Color.Black
        Me.label_exEC.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_exEC.Font = New System.Drawing.Font("Arial", 10.0!, System.Drawing.FontStyle.Bold)
        Me.label_exEC.ForeColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.label_exEC.LineSpacing = 0.0!
        Me.label_exEC.Location = New System.Drawing.Point(263, 120)
        Me.label_exEC.Name = "label_exEC"
        Me.label_exEC.OverlapOptimize = True
        Me.label_exEC.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_exEC.Radius = 3
        Me.label_exEC.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_exEC.Size = New System.Drawing.Size(78, 25)
        Me.label_exEC.TabIndex = 748
        Me.label_exEC.Text = "1.21"
        Me.label_exEC.TextColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.label_exEC.TextColorDisable = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.label_exEC.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_exEC.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_exEC.Visible = False
        Me.label_exEC.Wordwrap = False
        '
        'label_Control_Mode1
        '
        Me.label_Control_Mode1.BackGround = Me.smart_form
        Me.label_Control_Mode1.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Control_Mode1.BorderColor = System.Drawing.Color.Black
        Me.label_Control_Mode1.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_Control_Mode1.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.label_Control_Mode1.ForeColor = System.Drawing.Color.Gold
        Me.label_Control_Mode1.LineSpacing = 0.0!
        Me.label_Control_Mode1.Location = New System.Drawing.Point(621, 302)
        Me.label_Control_Mode1.Name = "label_Control_Mode1"
        Me.label_Control_Mode1.OverlapOptimize = True
        Me.label_Control_Mode1.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_Control_Mode1.Radius = 3
        Me.label_Control_Mode1.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Control_Mode1.Size = New System.Drawing.Size(70, 22)
        Me.label_Control_Mode1.TabIndex = 747
        Me.label_Control_Mode1.Text = "-"
        Me.label_Control_Mode1.TextColor = System.Drawing.Color.Gold
        Me.label_Control_Mode1.TextColorDisable = System.Drawing.Color.Gray
        Me.label_Control_Mode1.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_Control_Mode1.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_Control_Mode1.Wordwrap = False
        '
        'label_Version_D
        '
        Me.label_Version_D.BackGround = Me.smart_form
        Me.label_Version_D.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Version_D.BorderColor = System.Drawing.Color.Black
        Me.label_Version_D.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_Version_D.Font = New System.Drawing.Font("Arial", 13.5!, System.Drawing.FontStyle.Bold)
        Me.label_Version_D.ForeColor = System.Drawing.Color.White
        Me.label_Version_D.LineSpacing = 0.0!
        Me.label_Version_D.Location = New System.Drawing.Point(609, 6)
        Me.label_Version_D.Name = "label_Version_D"
        Me.label_Version_D.OverlapOptimize = True
        Me.label_Version_D.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_Version_D.Radius = 3
        Me.label_Version_D.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Version_D.Size = New System.Drawing.Size(83, 31)
        Me.label_Version_D.TabIndex = 746
        Me.label_Version_D.Text = "IM-1.1S"
        Me.label_Version_D.TextColor = System.Drawing.Color.White
        Me.label_Version_D.TextColorDisable = System.Drawing.Color.Gray
        Me.label_Version_D.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_Version_D.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_Version_D.Wordwrap = False
        '
        'btn_Off
        '
        Me.btn_Off.BackGround = Me.smart_form
        Me.btn_Off.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_Off.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_Off.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.btn_Off.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btn_Off.LineSpacing = 0.0!
        Me.btn_Off.Location = New System.Drawing.Point(700, 409)
        Me.btn_Off.Name = "btn_Off"
        Me.btn_Off.OverlapOptimize = True
        Me.btn_Off.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.btn_Off.Radius = 3
        Me.btn_Off.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_Off.Size = New System.Drawing.Size(90, 63)
        Me.btn_Off.TabIndex = 52
        Me.btn_Off.TextColor = System.Drawing.Color.DarkOrange
        Me.btn_Off.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_Off.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.btn_Off.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.btn_Off.Wordwrap = False
        '
        'btn_SensorInfo
        '
        Me.btn_SensorInfo.BackGround = Me.smart_form
        Me.btn_SensorInfo.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_SensorInfo.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_SensorInfo.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.btn_SensorInfo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btn_SensorInfo.LineSpacing = 0.0!
        Me.btn_SensorInfo.Location = New System.Drawing.Point(700, 339)
        Me.btn_SensorInfo.Name = "btn_SensorInfo"
        Me.btn_SensorInfo.OverlapOptimize = True
        Me.btn_SensorInfo.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.btn_SensorInfo.Radius = 3
        Me.btn_SensorInfo.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_SensorInfo.Size = New System.Drawing.Size(90, 63)
        Me.btn_SensorInfo.TabIndex = 51
        Me.btn_SensorInfo.TextColor = System.Drawing.Color.DarkOrange
        Me.btn_SensorInfo.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_SensorInfo.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.btn_SensorInfo.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.btn_SensorInfo.Wordwrap = False
        '
        'btn_DrivingSetting
        '
        Me.btn_DrivingSetting.BackGround = Me.smart_form
        Me.btn_DrivingSetting.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_DrivingSetting.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_DrivingSetting.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.btn_DrivingSetting.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btn_DrivingSetting.LineSpacing = 0.0!
        Me.btn_DrivingSetting.Location = New System.Drawing.Point(700, 199)
        Me.btn_DrivingSetting.Name = "btn_DrivingSetting"
        Me.btn_DrivingSetting.OverlapOptimize = True
        Me.btn_DrivingSetting.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.btn_DrivingSetting.Radius = 3
        Me.btn_DrivingSetting.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_DrivingSetting.Size = New System.Drawing.Size(90, 63)
        Me.btn_DrivingSetting.TabIndex = 50
        Me.btn_DrivingSetting.TextColor = System.Drawing.Color.DarkOrange
        Me.btn_DrivingSetting.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_DrivingSetting.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.btn_DrivingSetting.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.btn_DrivingSetting.Wordwrap = False
        '
        'btn_Setting
        '
        Me.btn_Setting.BackGround = Me.smart_form
        Me.btn_Setting.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_Setting.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_Setting.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.btn_Setting.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btn_Setting.LineSpacing = 0.0!
        Me.btn_Setting.Location = New System.Drawing.Point(700, 129)
        Me.btn_Setting.Name = "btn_Setting"
        Me.btn_Setting.OverlapOptimize = True
        Me.btn_Setting.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.btn_Setting.Radius = 3
        Me.btn_Setting.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_Setting.Size = New System.Drawing.Size(90, 63)
        Me.btn_Setting.TabIndex = 49
        Me.btn_Setting.TextColor = System.Drawing.Color.DarkOrange
        Me.btn_Setting.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_Setting.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.btn_Setting.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.btn_Setting.Wordwrap = False
        '
        'btn_ViewData
        '
        Me.btn_ViewData.BackGround = Me.smart_form
        Me.btn_ViewData.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_ViewData.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_ViewData.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.btn_ViewData.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btn_ViewData.LineSpacing = 0.0!
        Me.btn_ViewData.Location = New System.Drawing.Point(700, 59)
        Me.btn_ViewData.Name = "btn_ViewData"
        Me.btn_ViewData.OverlapOptimize = True
        Me.btn_ViewData.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.btn_ViewData.Radius = 3
        Me.btn_ViewData.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_ViewData.Size = New System.Drawing.Size(90, 63)
        Me.btn_ViewData.TabIndex = 48
        Me.btn_ViewData.TextColor = System.Drawing.Color.DarkOrange
        Me.btn_ViewData.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_ViewData.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.btn_ViewData.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.btn_ViewData.Wordwrap = False
        '
        'SBar
        '
        Me.SBar.AutoColorSet = True
        Me.SBar.BackGround = Me.smart_form
        Me.SBar.BackGroundColor = System.Drawing.Color.White
        Me.SBar.BarBackColor1 = System.Drawing.Color.White
        Me.SBar.BarBackColor2 = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.SBar.BarColor1 = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.SBar.BarColor2 = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.SBar.BarStyle = SmartX.SmartProgressBar.BARTYPE.Tube
        Me.SBar.Direction = SmartX.SmartProgressBar.DIR.Horizontal
        Me.SBar.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.SBar.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.SBar.FormatString = ""
        Me.SBar.Location = New System.Drawing.Point(277, 222)
        Me.SBar.Maximum = New Decimal(New Integer() {100, 0, 0, 0})
        Me.SBar.Minimum = New Decimal(New Integer() {0, 0, 0, 0})
        Me.SBar.Name = "SBar"
        Me.SBar.OutlineColor = System.Drawing.Color.Black
        Me.SBar.OverlapOptimize = True
        Me.SBar.RoundedCorners = True
        Me.SBar.Size = New System.Drawing.Size(414, 25)
        Me.SBar.TabIndex = 28
        Me.SBar.Text = "SmartProgressBar1"
        Me.SBar.TextAutoRotation = True
        Me.SBar.TextColor = System.Drawing.Color.Black
        Me.SBar.TextColorDisable = System.Drawing.Color.Gray
        Me.SBar.TextHAlign = SmartX.SmartProgressBar.TextHorAlign.Middle
        Me.SBar.TextVAlign = SmartX.SmartProgressBar.TextVerAlign.Middle
        Me.SBar.Units = ""
        Me.SBar.Value = New Decimal(New Integer() {10, 0, 0, 0})
        Me.SBar.ValueTextType = SmartX.SmartProgressBar.TextValueOutputType.Percentage
        '
        'label_info
        '
        Me.label_info.BackGround = Me.smart_form
        Me.label_info.BackGroundColor = System.Drawing.Color.Black
        Me.label_info.BorderColor = System.Drawing.Color.Black
        Me.label_info.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_info.Font = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.label_info.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.label_info.LineSpacing = 0.0!
        Me.label_info.Location = New System.Drawing.Point(9, 221)
        Me.label_info.Name = "label_info"
        Me.label_info.OverlapOptimize = True
        Me.label_info.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_info.Radius = 3
        Me.label_info.RoundRectFillColor = System.Drawing.Color.Black
        Me.label_info.Size = New System.Drawing.Size(266, 27)
        Me.label_info.TabIndex = 27
        Me.label_info.Text = "12 구역 원수유입중지 200L 남음"
        Me.label_info.TextColor = System.Drawing.Color.White
        Me.label_info.TextColorDisable = System.Drawing.Color.Gray
        Me.label_info.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_info.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_info.Wordwrap = False
        '
        'img_PhWarning
        '
        Me.img_PhWarning.AnimationGIF = Nothing
        Me.img_PhWarning.BackGround = Nothing
        Me.img_PhWarning.BackGroundColor = System.Drawing.Color.White
        Me.img_PhWarning.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.img_PhWarning.Image = CType(resources.GetObject("img_PhWarning.Image"), System.Drawing.Image)
        Me.img_PhWarning.ImageType = SmartX.SmartPictureBox.ImageTypes.Normal
        Me.img_PhWarning.IncrementType = SmartX.SmartPictureBox.IncrementTypes.RingCount
        Me.img_PhWarning.Interval = 100
        Me.img_PhWarning.Location = New System.Drawing.Point(582, 150)
        Me.img_PhWarning.Name = "img_PhWarning"
        Me.img_PhWarning.OverlapOptimize = True
        Me.img_PhWarning.Size = New System.Drawing.Size(82, 59)
        Me.img_PhWarning.SizeMode = SmartX.SmartPictureBox.PictureBoxSizeMode.ResizeControl
        Me.img_PhWarning.TabIndex = 26
        Me.img_PhWarning.TextColor = System.Drawing.Color.Black
        Me.img_PhWarning.TextColorDisable = System.Drawing.Color.Gray
        Me.img_PhWarning.Visible = False
        '
        'img_ECWarning
        '
        Me.img_ECWarning.AnimationGIF = Nothing
        Me.img_ECWarning.BackGround = Nothing
        Me.img_ECWarning.BackGroundColor = System.Drawing.Color.White
        Me.img_ECWarning.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.img_ECWarning.Image = CType(resources.GetObject("img_ECWarning.Image"), System.Drawing.Image)
        Me.img_ECWarning.ImageType = SmartX.SmartPictureBox.ImageTypes.Normal
        Me.img_ECWarning.IncrementType = SmartX.SmartPictureBox.IncrementTypes.RingCount
        Me.img_ECWarning.Interval = 100
        Me.img_ECWarning.Location = New System.Drawing.Point(228, 150)
        Me.img_ECWarning.Name = "img_ECWarning"
        Me.img_ECWarning.OverlapOptimize = True
        Me.img_ECWarning.Size = New System.Drawing.Size(82, 59)
        Me.img_ECWarning.SizeMode = SmartX.SmartPictureBox.PictureBoxSizeMode.ResizeControl
        Me.img_ECWarning.TabIndex = 25
        Me.img_ECWarning.TextColor = System.Drawing.Color.Black
        Me.img_ECWarning.TextColorDisable = System.Drawing.Color.Gray
        Me.img_ECWarning.Visible = False
        '
        'label_PH
        '
        Me.label_PH.BackGround = Me.smart_form
        Me.label_PH.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_PH.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_PH.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_PH.Font = New System.Drawing.Font("Arial", 18.0!, System.Drawing.FontStyle.Bold)
        Me.label_PH.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.label_PH.LineSpacing = 0.0!
        Me.label_PH.Location = New System.Drawing.Point(613, 78)
        Me.label_PH.Name = "label_PH"
        Me.label_PH.OverlapOptimize = True
        Me.label_PH.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_PH.Radius = 3
        Me.label_PH.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_PH.Size = New System.Drawing.Size(78, 25)
        Me.label_PH.TabIndex = 22
        Me.label_PH.Text = "1.95"
        Me.label_PH.TextColor = System.Drawing.Color.Lime
        Me.label_PH.TextColorDisable = System.Drawing.Color.Gray
        Me.label_PH.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_PH.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_PH.Wordwrap = False
        '
        'label_setPH
        '
        Me.label_setPH.BackGround = Me.smart_form
        Me.label_setPH.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_setPH.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_setPH.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_setPH.Font = New System.Drawing.Font("Arial", 18.0!, System.Drawing.FontStyle.Bold)
        Me.label_setPH.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.label_setPH.LineSpacing = 0.0!
        Me.label_setPH.Location = New System.Drawing.Point(613, 49)
        Me.label_setPH.Name = "label_setPH"
        Me.label_setPH.OverlapOptimize = True
        Me.label_setPH.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_setPH.Radius = 3
        Me.label_setPH.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_setPH.Size = New System.Drawing.Size(78, 25)
        Me.label_setPH.TabIndex = 21
        Me.label_setPH.Text = "1.95"
        Me.label_setPH.TextColor = System.Drawing.Color.Red
        Me.label_setPH.TextColorDisable = System.Drawing.Color.Gray
        Me.label_setPH.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_setPH.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_setPH.Wordwrap = False
        '
        'label_EC
        '
        Me.label_EC.BackGround = Me.smart_form
        Me.label_EC.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_EC.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_EC.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_EC.Font = New System.Drawing.Font("Arial", 18.0!, System.Drawing.FontStyle.Bold)
        Me.label_EC.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.label_EC.LineSpacing = 0.0!
        Me.label_EC.Location = New System.Drawing.Point(263, 78)
        Me.label_EC.Name = "label_EC"
        Me.label_EC.OverlapOptimize = True
        Me.label_EC.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_EC.Radius = 3
        Me.label_EC.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_EC.Size = New System.Drawing.Size(78, 25)
        Me.label_EC.TabIndex = 20
        Me.label_EC.Text = "1.95"
        Me.label_EC.TextColor = System.Drawing.Color.Lime
        Me.label_EC.TextColorDisable = System.Drawing.Color.Gray
        Me.label_EC.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_EC.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_EC.Wordwrap = False
        '
        'label_setEC
        '
        Me.label_setEC.BackGround = Me.smart_form
        Me.label_setEC.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_setEC.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_setEC.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_setEC.Font = New System.Drawing.Font("Arial", 18.0!, System.Drawing.FontStyle.Bold)
        Me.label_setEC.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.label_setEC.LineSpacing = 0.0!
        Me.label_setEC.Location = New System.Drawing.Point(263, 49)
        Me.label_setEC.Name = "label_setEC"
        Me.label_setEC.OverlapOptimize = True
        Me.label_setEC.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_setEC.Radius = 3
        Me.label_setEC.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_setEC.Size = New System.Drawing.Size(78, 25)
        Me.label_setEC.TabIndex = 19
        Me.label_setEC.Text = "1.95"
        Me.label_setEC.TextColor = System.Drawing.Color.Red
        Me.label_setEC.TextColorDisable = System.Drawing.Color.Gray
        Me.label_setEC.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_setEC.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_setEC.Wordwrap = False
        '
        'label_Sunset_D
        '
        Me.label_Sunset_D.BackGround = Me.smart_form
        Me.label_Sunset_D.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Sunset_D.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_Sunset_D.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_Sunset_D.Font = New System.Drawing.Font("Arial", 13.5!, System.Drawing.FontStyle.Bold)
        Me.label_Sunset_D.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.label_Sunset_D.LineSpacing = 0.0!
        Me.label_Sunset_D.Location = New System.Drawing.Point(498, 9)
        Me.label_Sunset_D.Name = "label_Sunset_D"
        Me.label_Sunset_D.OverlapOptimize = True
        Me.label_Sunset_D.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_Sunset_D.Radius = 3
        Me.label_Sunset_D.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Sunset_D.Size = New System.Drawing.Size(64, 23)
        Me.label_Sunset_D.TabIndex = 17
        Me.label_Sunset_D.Text = "13:35"
        Me.label_Sunset_D.TextColor = System.Drawing.Color.White
        Me.label_Sunset_D.TextColorDisable = System.Drawing.Color.Gray
        Me.label_Sunset_D.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_Sunset_D.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_Sunset_D.Wordwrap = False
        '
        'label_Sunrise_D
        '
        Me.label_Sunrise_D.BackGround = Me.smart_form
        Me.label_Sunrise_D.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Sunrise_D.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_Sunrise_D.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_Sunrise_D.Font = New System.Drawing.Font("Arial", 13.5!, System.Drawing.FontStyle.Bold)
        Me.label_Sunrise_D.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.label_Sunrise_D.LineSpacing = 0.0!
        Me.label_Sunrise_D.Location = New System.Drawing.Point(361, 9)
        Me.label_Sunrise_D.Name = "label_Sunrise_D"
        Me.label_Sunrise_D.OverlapOptimize = True
        Me.label_Sunrise_D.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_Sunrise_D.Radius = 3
        Me.label_Sunrise_D.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Sunrise_D.Size = New System.Drawing.Size(64, 23)
        Me.label_Sunrise_D.TabIndex = 16
        Me.label_Sunrise_D.Text = "13:35"
        Me.label_Sunrise_D.TextColor = System.Drawing.Color.White
        Me.label_Sunrise_D.TextColorDisable = System.Drawing.Color.Gray
        Me.label_Sunrise_D.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_Sunrise_D.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_Sunrise_D.Wordwrap = False
        '
        'label_Time_D
        '
        Me.label_Time_D.BackGround = Me.smart_form
        Me.label_Time_D.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Time_D.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_Time_D.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_Time_D.Font = New System.Drawing.Font("Arial", 13.5!, System.Drawing.FontStyle.Bold)
        Me.label_Time_D.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.label_Time_D.LineSpacing = 0.0!
        Me.label_Time_D.Location = New System.Drawing.Point(78, 9)
        Me.label_Time_D.Name = "label_Time_D"
        Me.label_Time_D.OverlapOptimize = True
        Me.label_Time_D.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_Time_D.Radius = 3
        Me.label_Time_D.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Time_D.Size = New System.Drawing.Size(211, 23)
        Me.label_Time_D.TabIndex = 15
        Me.label_Time_D.Text = "2017. 11. 07 08:35:35"
        Me.label_Time_D.TextColor = System.Drawing.Color.Black
        Me.label_Time_D.TextColorDisable = System.Drawing.Color.Gray
        Me.label_Time_D.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_Time_D.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_Time_D.Wordwrap = False
        '
        'pH_Gage
        '
        Me.pH_Gage.AnimationGIF = Nothing
        Me.pH_Gage.BackGround = Nothing
        Me.pH_Gage.BackGroundColor = System.Drawing.Color.White
        Me.pH_Gage.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pH_Gage.Image = CType(resources.GetObject("pH_Gage.Image"), System.Drawing.Image)
        Me.pH_Gage.ImageType = SmartX.SmartPictureBox.ImageTypes.Normal
        Me.pH_Gage.IncrementType = SmartX.SmartPictureBox.IncrementTypes.RingCount
        Me.pH_Gage.Interval = 100
        Me.pH_Gage.Location = New System.Drawing.Point(361, 43)
        Me.pH_Gage.Name = "pH_Gage"
        Me.pH_Gage.OverlapOptimize = True
        Me.pH_Gage.Size = New System.Drawing.Size(170, 170)
        Me.pH_Gage.SizeMode = SmartX.SmartPictureBox.PictureBoxSizeMode.ResizeControl
        Me.pH_Gage.TabIndex = 14
        Me.pH_Gage.Text = "SmartPictureBox2"
        Me.pH_Gage.TextColor = System.Drawing.Color.Black
        Me.pH_Gage.TextColorDisable = System.Drawing.Color.Gray
        '
        'EC_Gage
        '
        Me.EC_Gage.AnimationGIF = Nothing
        Me.EC_Gage.BackGround = Nothing
        Me.EC_Gage.BackGroundColor = System.Drawing.Color.White
        Me.EC_Gage.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.EC_Gage.Image = CType(resources.GetObject("EC_Gage.Image"), System.Drawing.Image)
        Me.EC_Gage.ImageType = SmartX.SmartPictureBox.ImageTypes.Normal
        Me.EC_Gage.IncrementType = SmartX.SmartPictureBox.IncrementTypes.RingCount
        Me.EC_Gage.Interval = 100
        Me.EC_Gage.Location = New System.Drawing.Point(17, 42)
        Me.EC_Gage.Name = "EC_Gage"
        Me.EC_Gage.OverlapOptimize = True
        Me.EC_Gage.Size = New System.Drawing.Size(170, 170)
        Me.EC_Gage.SizeMode = SmartX.SmartPictureBox.PictureBoxSizeMode.ResizeControl
        Me.EC_Gage.TabIndex = 13
        Me.EC_Gage.Text = "SmartPictureBox1"
        Me.EC_Gage.TextColor = System.Drawing.Color.Black
        Me.EC_Gage.TextColorDisable = System.Drawing.Color.Gray
        '
        'btn_Pause
        '
        Me.btn_Pause.BackGround = Nothing
        Me.btn_Pause.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_Pause.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_Pause.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_Pause.ButtonImageAutoSize = True
        Me.btn_Pause.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_Pause.ButtonText = ""
        Me.btn_Pause.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_Pause.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btn_Pause.GroupID = 0
        Me.btn_Pause.ImageDisable = Nothing
        Me.btn_Pause.ImageDown = CType(resources.GetObject("btn_Pause.ImageDown"), System.Drawing.Image)
        Me.btn_Pause.ImageUp = CType(resources.GetObject("btn_Pause.ImageUp"), System.Drawing.Image)
        Me.btn_Pause.Location = New System.Drawing.Point(8, 366)
        Me.btn_Pause.Mode = SmartX.SmartButton.BUTTONMODE.PUSH
        Me.btn_Pause.Name = "btn_Pause"
        Me.btn_Pause.NestedClickEventPrevent = False
        Me.btn_Pause.OutlinePixel = 2
        Me.btn_Pause.OverlapOptimize = True
        Me.btn_Pause.RepeatInterval = 200
        Me.btn_Pause.RepeatIntervalAccelerate = Nothing
        Me.btn_Pause.RoundSize = 10
        Me.btn_Pause.SafeInterval = 200
        Me.btn_Pause.Size = New System.Drawing.Size(79, 108)
        Me.btn_Pause.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_Pause.TabIndex = 12
        Me.btn_Pause.Text = Nothing
        Me.btn_Pause.TextColor = System.Drawing.Color.White
        Me.btn_Pause.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_Pause.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_Pause.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_Pause.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'btn_Emergency
        '
        Me.btn_Emergency.BackGround = Nothing
        Me.btn_Emergency.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_Emergency.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btn_Emergency.ButtonDownColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(129, Byte), Integer))
        Me.btn_Emergency.ButtonImageAutoSize = True
        Me.btn_Emergency.ButtonStyle = SmartX.SmartButton.ButtonStyles.Round3D
        Me.btn_Emergency.ButtonText = ""
        Me.btn_Emergency.ColorKeySamplePosition = New System.Drawing.Point(0, 0)
        Me.btn_Emergency.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btn_Emergency.GroupID = 0
        Me.btn_Emergency.ImageDisable = Nothing
        Me.btn_Emergency.ImageDown = CType(resources.GetObject("btn_Emergency.ImageDown"), System.Drawing.Image)
        Me.btn_Emergency.ImageUp = CType(resources.GetObject("btn_Emergency.ImageUp"), System.Drawing.Image)
        Me.btn_Emergency.Location = New System.Drawing.Point(8, 252)
        Me.btn_Emergency.Mode = SmartX.SmartButton.BUTTONMODE.PUSH
        Me.btn_Emergency.Name = "btn_Emergency"
        Me.btn_Emergency.NestedClickEventPrevent = False
        Me.btn_Emergency.OutlinePixel = 2
        Me.btn_Emergency.OverlapOptimize = True
        Me.btn_Emergency.RepeatInterval = 200
        Me.btn_Emergency.RepeatIntervalAccelerate = Nothing
        Me.btn_Emergency.RoundSize = 10
        Me.btn_Emergency.SafeInterval = 200
        Me.btn_Emergency.Size = New System.Drawing.Size(79, 108)
        Me.btn_Emergency.SpecialFunction = SmartX.SmartButton.SPECIALFUNC.NONE
        Me.btn_Emergency.TabIndex = 11
        Me.btn_Emergency.Text = Nothing
        Me.btn_Emergency.TextColor = System.Drawing.Color.White
        Me.btn_Emergency.TextColorDisable = System.Drawing.Color.Gray
        Me.btn_Emergency.TextDownColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btn_Emergency.TextHAlign = SmartX.SmartButton.TextHorAlign.Middle
        Me.btn_Emergency.TextVAlign = SmartX.SmartButton.TextVerAlign.Middle
        '
        'label_supplyCnt2
        '
        Me.label_supplyCnt2.BackGround = Me.smart_form
        Me.label_supplyCnt2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supplyCnt2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_supplyCnt2.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supplyCnt2.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.label_supplyCnt2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.label_supplyCnt2.LineSpacing = 0.0!
        Me.label_supplyCnt2.Location = New System.Drawing.Point(632, 448)
        Me.label_supplyCnt2.Name = "label_supplyCnt2"
        Me.label_supplyCnt2.OverlapOptimize = True
        Me.label_supplyCnt2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supplyCnt2.Radius = 3
        Me.label_supplyCnt2.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supplyCnt2.Size = New System.Drawing.Size(45, 23)
        Me.label_supplyCnt2.TabIndex = 8
        Me.label_supplyCnt2.Text = "0"
        Me.label_supplyCnt2.TextColor = System.Drawing.Color.Gold
        Me.label_supplyCnt2.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supplyCnt2.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supplyCnt2.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supplyCnt2.Wordwrap = False
        '
        'label_supplyCnt
        '
        Me.label_supplyCnt.BackGround = Me.smart_form
        Me.label_supplyCnt.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supplyCnt.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_supplyCnt.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supplyCnt.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.label_supplyCnt.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.label_supplyCnt.LineSpacing = 0.0!
        Me.label_supplyCnt.Location = New System.Drawing.Point(632, 422)
        Me.label_supplyCnt.Name = "label_supplyCnt"
        Me.label_supplyCnt.OverlapOptimize = True
        Me.label_supplyCnt.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supplyCnt.Radius = 3
        Me.label_supplyCnt.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supplyCnt.Size = New System.Drawing.Size(45, 21)
        Me.label_supplyCnt.TabIndex = 7
        Me.label_supplyCnt.Text = "0"
        Me.label_supplyCnt.TextColor = System.Drawing.Color.Gold
        Me.label_supplyCnt.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supplyCnt.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supplyCnt.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supplyCnt.Wordwrap = False
        '
        'label_agitator
        '
        Me.label_agitator.BackGround = Me.smart_form
        Me.label_agitator.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_agitator.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_agitator.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_agitator.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.label_agitator.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.label_agitator.LineSpacing = 0.0!
        Me.label_agitator.Location = New System.Drawing.Point(620, 398)
        Me.label_agitator.Name = "label_agitator"
        Me.label_agitator.OverlapOptimize = True
        Me.label_agitator.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_agitator.Radius = 3
        Me.label_agitator.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_agitator.Size = New System.Drawing.Size(50, 19)
        Me.label_agitator.TabIndex = 6
        Me.label_agitator.Text = "-"
        Me.label_agitator.TextColor = System.Drawing.Color.Gold
        Me.label_agitator.TextColorDisable = System.Drawing.Color.Gray
        Me.label_agitator.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_agitator.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_agitator.Wordwrap = False
        '
        'label_minPerQuantity
        '
        Me.label_minPerQuantity.BackGround = Me.smart_form
        Me.label_minPerQuantity.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_minPerQuantity.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_minPerQuantity.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_minPerQuantity.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.label_minPerQuantity.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.label_minPerQuantity.LineSpacing = 0.0!
        Me.label_minPerQuantity.Location = New System.Drawing.Point(620, 374)
        Me.label_minPerQuantity.Name = "label_minPerQuantity"
        Me.label_minPerQuantity.OverlapOptimize = True
        Me.label_minPerQuantity.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_minPerQuantity.Radius = 3
        Me.label_minPerQuantity.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_minPerQuantity.Size = New System.Drawing.Size(50, 19)
        Me.label_minPerQuantity.TabIndex = 5
        Me.label_minPerQuantity.Text = "-"
        Me.label_minPerQuantity.TextColor = System.Drawing.Color.Gold
        Me.label_minPerQuantity.TextColorDisable = System.Drawing.Color.Gray
        Me.label_minPerQuantity.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_minPerQuantity.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_minPerQuantity.Wordwrap = False
        '
        'label_supply
        '
        Me.label_supply.BackGround = Me.smart_form
        Me.label_supply.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_supply.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_supply.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.label_supply.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.label_supply.LineSpacing = 0.0!
        Me.label_supply.Location = New System.Drawing.Point(620, 350)
        Me.label_supply.Name = "label_supply"
        Me.label_supply.OverlapOptimize = True
        Me.label_supply.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_supply.Radius = 3
        Me.label_supply.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_supply.Size = New System.Drawing.Size(50, 19)
        Me.label_supply.TabIndex = 4
        Me.label_supply.Text = "-"
        Me.label_supply.TextColor = System.Drawing.Color.Gold
        Me.label_supply.TextColorDisable = System.Drawing.Color.Gray
        Me.label_supply.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_supply.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_supply.Wordwrap = False
        '
        'label_Solar_1
        '
        Me.label_Solar_1.BackGround = Me.smart_form
        Me.label_Solar_1.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Solar_1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_Solar_1.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_Solar_1.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.label_Solar_1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.label_Solar_1.LineSpacing = 0.0!
        Me.label_Solar_1.Location = New System.Drawing.Point(620, 326)
        Me.label_Solar_1.Name = "label_Solar_1"
        Me.label_Solar_1.OverlapOptimize = True
        Me.label_Solar_1.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_Solar_1.Radius = 3
        Me.label_Solar_1.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Solar_1.Size = New System.Drawing.Size(50, 19)
        Me.label_Solar_1.TabIndex = 3
        Me.label_Solar_1.Text = "-"
        Me.label_Solar_1.TextColor = System.Drawing.Color.Gold
        Me.label_Solar_1.TextColorDisable = System.Drawing.Color.Gray
        Me.label_Solar_1.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_Solar_1.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_Solar_1.Wordwrap = False
        '
        'label_Control_Info
        '
        Me.label_Control_Info.BackGround = Me.smart_form
        Me.label_Control_Info.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Control_Info.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_Control_Info.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_Control_Info.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.label_Control_Info.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.label_Control_Info.LineSpacing = 0.0!
        Me.label_Control_Info.Location = New System.Drawing.Point(620, 278)
        Me.label_Control_Info.Name = "label_Control_Info"
        Me.label_Control_Info.OverlapOptimize = True
        Me.label_Control_Info.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_Control_Info.Radius = 3
        Me.label_Control_Info.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Control_Info.Size = New System.Drawing.Size(70, 19)
        Me.label_Control_Info.TabIndex = 1
        Me.label_Control_Info.Text = "-"
        Me.label_Control_Info.TextColor = System.Drawing.Color.Gold
        Me.label_Control_Info.TextColorDisable = System.Drawing.Color.Gray
        Me.label_Control_Info.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_Control_Info.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_Control_Info.Wordwrap = False
        '
        'label_Driving_Mode1
        '
        Me.label_Driving_Mode1.BackGround = Me.smart_form
        Me.label_Driving_Mode1.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Driving_Mode1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.label_Driving_Mode1.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.label_Driving_Mode1.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.label_Driving_Mode1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.label_Driving_Mode1.LineSpacing = 0.0!
        Me.label_Driving_Mode1.Location = New System.Drawing.Point(620, 254)
        Me.label_Driving_Mode1.Name = "label_Driving_Mode1"
        Me.label_Driving_Mode1.OverlapOptimize = True
        Me.label_Driving_Mode1.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.label_Driving_Mode1.Radius = 3
        Me.label_Driving_Mode1.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.label_Driving_Mode1.Size = New System.Drawing.Size(70, 19)
        Me.label_Driving_Mode1.TabIndex = 0
        Me.label_Driving_Mode1.Text = "수동운전"
        Me.label_Driving_Mode1.TextColor = System.Drawing.Color.Gold
        Me.label_Driving_Mode1.TextColorDisable = System.Drawing.Color.Gray
        Me.label_Driving_Mode1.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.label_Driving_Mode1.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.label_Driving_Mode1.Wordwrap = False
        '
        'SmartLabel7
        '
        Me.SmartLabel7.BackGround = Nothing
        Me.SmartLabel7.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.SmartLabel7.BorderColor = System.Drawing.Color.Black
        Me.SmartLabel7.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.SmartLabel7.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Regular)
        Me.SmartLabel7.ForeColor = System.Drawing.Color.Black
        Me.SmartLabel7.LineSpacing = 0.0!
        Me.SmartLabel7.Location = New System.Drawing.Point(100, 414)
        Me.SmartLabel7.Name = "SmartLabel7"
        Me.SmartLabel7.OverlapOptimize = True
        Me.SmartLabel7.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.SmartLabel7.Radius = 3
        Me.SmartLabel7.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.SmartLabel7.Size = New System.Drawing.Size(431, 20)
        Me.SmartLabel7.TabIndex = 767
        Me.SmartLabel7.Text = "-"
        Me.SmartLabel7.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.SmartLabel7.TextColorDisable = System.Drawing.Color.Gray
        Me.SmartLabel7.TextHAlign = SmartX.SmartLabel.TextHorAlign.Left
        Me.SmartLabel7.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.SmartLabel7.Visible = False
        Me.SmartLabel7.Wordwrap = False
        '
        'SmartLabel5
        '
        Me.SmartLabel5.BackGround = Nothing
        Me.SmartLabel5.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.SmartLabel5.BorderColor = System.Drawing.Color.Black
        Me.SmartLabel5.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.SmartLabel5.ForeColor = System.Drawing.Color.Black
        Me.SmartLabel5.LineSpacing = 0.0!
        Me.SmartLabel5.Location = New System.Drawing.Point(100, 441)
        Me.SmartLabel5.Name = "SmartLabel5"
        Me.SmartLabel5.OverlapOptimize = True
        Me.SmartLabel5.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.SmartLabel5.Radius = 3
        Me.SmartLabel5.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.SmartLabel5.Size = New System.Drawing.Size(431, 20)
        Me.SmartLabel5.TabIndex = 766
        Me.SmartLabel5.Text = "-"
        Me.SmartLabel5.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.SmartLabel5.TextColorDisable = System.Drawing.Color.Gray
        Me.SmartLabel5.TextHAlign = SmartX.SmartLabel.TextHorAlign.Left
        Me.SmartLabel5.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.SmartLabel5.Visible = False
        Me.SmartLabel5.Wordwrap = False
        '
        'SmartLabel1
        '
        Me.SmartLabel1.BackGround = Nothing
        Me.SmartLabel1.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.SmartLabel1.BorderColor = System.Drawing.Color.Black
        Me.SmartLabel1.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.SmartLabel1.ForeColor = System.Drawing.Color.Black
        Me.SmartLabel1.LineSpacing = 0.0!
        Me.SmartLabel1.Location = New System.Drawing.Point(100, 386)
        Me.SmartLabel1.Name = "SmartLabel1"
        Me.SmartLabel1.OverlapOptimize = True
        Me.SmartLabel1.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.SmartLabel1.Radius = 3
        Me.SmartLabel1.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.SmartLabel1.Size = New System.Drawing.Size(431, 20)
        Me.SmartLabel1.TabIndex = 764
        Me.SmartLabel1.Text = "-"
        Me.SmartLabel1.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.SmartLabel1.TextColorDisable = System.Drawing.Color.Gray
        Me.SmartLabel1.TextHAlign = SmartX.SmartLabel.TextHorAlign.Left
        Me.SmartLabel1.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.SmartLabel1.Visible = False
        Me.SmartLabel1.Wordwrap = False
        '
        'SmartLabel3
        '
        Me.SmartLabel3.BackGround = Nothing
        Me.SmartLabel3.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.SmartLabel3.BorderColor = System.Drawing.Color.Black
        Me.SmartLabel3.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.SmartLabel3.ForeColor = System.Drawing.Color.Black
        Me.SmartLabel3.LineSpacing = 0.0!
        Me.SmartLabel3.Location = New System.Drawing.Point(100, 288)
        Me.SmartLabel3.Name = "SmartLabel3"
        Me.SmartLabel3.OverlapOptimize = True
        Me.SmartLabel3.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.SmartLabel3.Radius = 3
        Me.SmartLabel3.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.SmartLabel3.Size = New System.Drawing.Size(431, 20)
        Me.SmartLabel3.TabIndex = 760
        Me.SmartLabel3.Text = "-"
        Me.SmartLabel3.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.SmartLabel3.TextColorDisable = System.Drawing.Color.Gray
        Me.SmartLabel3.TextHAlign = SmartX.SmartLabel.TextHorAlign.Left
        Me.SmartLabel3.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.SmartLabel3.Visible = False
        Me.SmartLabel3.Wordwrap = False
        '
        'SmartLabel4
        '
        Me.SmartLabel4.BackGround = Nothing
        Me.SmartLabel4.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.SmartLabel4.BorderColor = System.Drawing.Color.Black
        Me.SmartLabel4.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.SmartLabel4.ForeColor = System.Drawing.Color.Black
        Me.SmartLabel4.LineSpacing = 0.0!
        Me.SmartLabel4.Location = New System.Drawing.Point(100, 319)
        Me.SmartLabel4.Name = "SmartLabel4"
        Me.SmartLabel4.OverlapOptimize = True
        Me.SmartLabel4.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.SmartLabel4.Radius = 3
        Me.SmartLabel4.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.SmartLabel4.Size = New System.Drawing.Size(431, 20)
        Me.SmartLabel4.TabIndex = 761
        Me.SmartLabel4.Text = "-"
        Me.SmartLabel4.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.SmartLabel4.TextColorDisable = System.Drawing.Color.Gray
        Me.SmartLabel4.TextHAlign = SmartX.SmartLabel.TextHorAlign.Left
        Me.SmartLabel4.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.SmartLabel4.Visible = False
        Me.SmartLabel4.Wordwrap = False
        '
        'SmartLabel2
        '
        Me.SmartLabel2.BackGround = Nothing
        Me.SmartLabel2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.SmartLabel2.BorderColor = System.Drawing.Color.Black
        Me.SmartLabel2.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.SmartLabel2.ForeColor = System.Drawing.Color.Black
        Me.SmartLabel2.LineSpacing = 0.0!
        Me.SmartLabel2.Location = New System.Drawing.Point(100, 356)
        Me.SmartLabel2.Name = "SmartLabel2"
        Me.SmartLabel2.OverlapOptimize = True
        Me.SmartLabel2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.SmartLabel2.Radius = 3
        Me.SmartLabel2.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.SmartLabel2.Size = New System.Drawing.Size(431, 20)
        Me.SmartLabel2.TabIndex = 763
        Me.SmartLabel2.Text = "-"
        Me.SmartLabel2.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.SmartLabel2.TextColorDisable = System.Drawing.Color.Gray
        Me.SmartLabel2.TextHAlign = SmartX.SmartLabel.TextHorAlign.Left
        Me.SmartLabel2.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.SmartLabel2.Visible = False
        Me.SmartLabel2.Wordwrap = False
        '
        'SmartLabel6
        '
        Me.SmartLabel6.BackGround = Nothing
        Me.SmartLabel6.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.SmartLabel6.BorderColor = System.Drawing.Color.Black
        Me.SmartLabel6.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.SmartLabel6.ForeColor = System.Drawing.Color.Black
        Me.SmartLabel6.LineSpacing = 0.0!
        Me.SmartLabel6.Location = New System.Drawing.Point(100, 263)
        Me.SmartLabel6.Name = "SmartLabel6"
        Me.SmartLabel6.OverlapOptimize = True
        Me.SmartLabel6.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.SmartLabel6.Radius = 3
        Me.SmartLabel6.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.SmartLabel6.Size = New System.Drawing.Size(431, 20)
        Me.SmartLabel6.TabIndex = 762
        Me.SmartLabel6.Text = "-"
        Me.SmartLabel6.TextColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(42, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.SmartLabel6.TextColorDisable = System.Drawing.Color.Gray
        Me.SmartLabel6.TextHAlign = SmartX.SmartLabel.TextHorAlign.Left
        Me.SmartLabel6.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.SmartLabel6.Visible = False
        Me.SmartLabel6.Wordwrap = False
        '
        'S_GPIO_B
        '
        Me.S_GPIO_B.Data0 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_B.Data1 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_B.Data2 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_B.Data3 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_B.Data4 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_B.Data5 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_B.Data6 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_B.Data7 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_B.DirPin0 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_B.DirPin1 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_B.DirPin2 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_B.DirPin3 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_B.DirPin4 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_B.DirPin5 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_B.DirPin6 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_B.DirPin7 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_B.PortDatas = 0
        Me.S_GPIO_B.PortDirs = 0
        Me.S_GPIO_B.PortSelect = SmartX.SmartGPIO.PORTID.PORTB
        '
        'SmartTimer1
        '
        Me.SmartTimer1.CounterMode = SmartX.SmartTimer.CounterModes.Up_Counter
        Me.SmartTimer1.Interval = 100
        Me.SmartTimer1.IntervalSeries = Nothing
        Me.SmartTimer1.TimeCount = CType(60000, Long)
        Me.SmartTimer1.TimeFormStringSeparator = ":"
        '
        'Timer1
        '
        Me.Timer1.Interval = 200
        '
        'Timer2
        '
        '
        'Timer3
        '
        Me.Timer3.Enabled = True
        '
        'Timer4
        '
        Me.Timer4.Interval = 600
        '
        'mscom0
        '
        Me.mscom0.BaudRate = 19200
        Me.mscom0.PortName = "COM4"
        Me.mscom0.ReadBufferSize = 100
        Me.mscom0.WriteBufferSize = 100
        '
        'mscom3
        '
        Me.mscom3.ReadBufferSize = 1024
        Me.mscom3.ReceivedBytesThreshold = 52
        '
        'SmartWatchDog1
        '
        Me.SmartWatchDog1.DebugMode = False
        Me.SmartWatchDog1.TimeOutInterval = CType(20, Long)
        '
        'SmartTimer2
        '
        Me.SmartTimer2.CounterMode = SmartX.SmartTimer.CounterModes.Down_Counter
        Me.SmartTimer2.Interval = 100
        Me.SmartTimer2.IntervalSeries = Nothing
        Me.SmartTimer2.TimeCount = CType(60000, Long)
        Me.SmartTimer2.TimeFormStringSeparator = ":"
        '
        'SmartPWM1
        '
        Me.SmartPWM1.ClockDivider1 = SmartX.SmartPWM.CLOCKDIVIDER.DIVIDE2
        Me.SmartPWM1.ClockDivider2 = SmartX.SmartPWM.CLOCKDIVIDER.DIVIDE2
        Me.SmartPWM1.DeadTime = CType(0, Byte)
        Me.SmartPWM1.DutyRate1 = 50
        Me.SmartPWM1.DutyRate2 = 50
        Me.SmartPWM1.Polarity1 = SmartX.SmartPWM.POLARITY.HIGHACTIVE
        Me.SmartPWM1.Polarity2 = SmartX.SmartPWM.POLARITY.HIGHACTIVE
        Me.SmartPWM1.PreScaler = CType(33, Byte)
        Me.SmartPWM1.PWMCounter1 = CType(100UI, UInteger)
        Me.SmartPWM1.PWMCounter2 = CType(100UI, UInteger)
        '
        'SmartSerialPort1
        '
        Me.SmartSerialPort1.Baud_Rate = SmartX.SmartSerialPort.BAUDRATE._38400bps
        Me.SmartSerialPort1.ErrorCheckCodeType = SmartX.SmartSerialPort.ERRORCHECKCODETYPES.ASCIICODE
        Me.SmartSerialPort1.ErrorCheckMode = SmartX.SmartSerialPort.ERRORCHECK.NONE
        Me.SmartSerialPort1.ErrorCode_Location = SmartX.SmartSerialPort.ERRORCODELOCATION.HEADER
        Me.SmartSerialPort1.ETXCode = CType(13, Byte)
        Me.SmartSerialPort1.ETXCodes = Nothing
        Me.SmartSerialPort1.FrameBufferSize = CType(1024UI, UInteger)
        Me.SmartSerialPort1.FrameSeparationType = SmartX.SmartSerialPort.FRAMESEPARATIONTYPES.STXANDETX
        Me.SmartSerialPort1.HeadErrorCodeOffset = 0
        Me.SmartSerialPort1.PortNo = SmartX.SmartSerialPort.COMPORTNO.COM2
        Me.SmartSerialPort1.ReadTimeout = -1
        Me.SmartSerialPort1.ReceiveDetect = SmartX.SmartSerialPort.RECEIVEDETECTTYPE.EVENT_QUEUE
        Me.SmartSerialPort1.ReceiveFrameDebugMode = False
        Me.SmartSerialPort1.RS485SoftwareDetection = False
        Me.SmartSerialPort1.STXCode = CType(2, Byte)
        Me.SmartSerialPort1.STXCodes = Nothing
        Me.SmartSerialPort1.TailErrorCodeOffset = 0
        '
        'Stsd1
        '
        Me.Stsd1.PlayFilePath = ""
        Me.Stsd1.UpDownVolumeStep = CType(2500UI, UInteger)
        Me.Stsd1.Volume = CType(65500UL, ULong)
        '
        'S_GPIO_C
        '
        Me.S_GPIO_C.Data0 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_C.Data1 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_C.Data2 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_C.Data3 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_C.Data4 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_C.Data5 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_C.Data6 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_C.Data7 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_C.DirPin0 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_C.DirPin1 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_C.DirPin2 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_C.DirPin3 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_C.DirPin4 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_C.DirPin5 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_C.DirPin6 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_C.DirPin7 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_C.PortDatas = 0
        Me.S_GPIO_C.PortDirs = 0
        Me.S_GPIO_C.PortSelect = SmartX.SmartGPIO.PORTID.PORTC
        '
        'S_GPIO_D
        '
        Me.S_GPIO_D.Data0 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_D.Data1 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_D.Data2 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_D.Data3 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_D.Data4 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_D.Data5 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_D.Data6 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_D.Data7 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_D.DirPin0 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_D.DirPin1 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_D.DirPin2 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_D.DirPin3 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_D.DirPin4 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_D.DirPin5 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_D.DirPin6 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_D.DirPin7 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_D.PortDatas = 0
        Me.S_GPIO_D.PortDirs = 0
        Me.S_GPIO_D.PortSelect = SmartX.SmartGPIO.PORTID.PORTD
        '
        'S_GPIO_E
        '
        Me.S_GPIO_E.Data0 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_E.Data1 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_E.Data2 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_E.Data3 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_E.Data4 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_E.Data5 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_E.Data6 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_E.Data7 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_E.DirPin0 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_E.DirPin1 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_E.DirPin2 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_E.DirPin3 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_E.DirPin4 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_E.DirPin5 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_E.DirPin6 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_E.DirPin7 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_E.PortDatas = 0
        Me.S_GPIO_E.PortDirs = 0
        Me.S_GPIO_E.PortSelect = SmartX.SmartGPIO.PORTID.PORTE
        '
        'S_GPIO_F
        '
        Me.S_GPIO_F.Data0 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_F.Data1 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_F.Data2 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_F.Data3 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_F.Data4 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_F.Data5 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_F.Data6 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_F.Data7 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_F.DirPin0 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_F.DirPin1 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_F.DirPin2 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_F.DirPin3 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_F.DirPin4 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_F.DirPin5 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_F.DirPin6 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_F.DirPin7 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_F.PortDatas = 0
        Me.S_GPIO_F.PortDirs = 0
        Me.S_GPIO_F.PortSelect = SmartX.SmartGPIO.PORTID.PORTF
        '
        'S_GPIO_G
        '
        Me.S_GPIO_G.Data0 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_G.Data1 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_G.Data2 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_G.Data3 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_G.Data4 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_G.Data5 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_G.Data6 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_G.Data7 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_G.DirPin0 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_G.DirPin1 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_G.DirPin2 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_G.DirPin3 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_G.DirPin4 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_G.DirPin5 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_G.DirPin6 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_G.DirPin7 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_G.PortDatas = 0
        Me.S_GPIO_G.PortDirs = 0
        Me.S_GPIO_G.PortSelect = SmartX.SmartGPIO.PORTID.PORTG
        '
        'S_GPIO_H
        '
        Me.S_GPIO_H.Data0 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_H.Data1 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_H.Data2 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_H.Data3 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_H.Data4 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_H.Data5 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_H.Data6 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_H.Data7 = SmartX.SmartGPIO.PinStatus.Low
        Me.S_GPIO_H.DirPin0 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_H.DirPin1 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_H.DirPin2 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_H.DirPin3 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_H.DirPin4 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_H.DirPin5 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_H.DirPin6 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_H.DirPin7 = SmartX.SmartGPIO.PINDIR.INPUT
        Me.S_GPIO_H.PortDatas = 0
        Me.S_GPIO_H.PortDirs = 0
        Me.S_GPIO_H.PortSelect = SmartX.SmartGPIO.PORTID.PORTH
        '
        'SmartMemory1
        '
        Me.SmartMemory1.ProgramMemoryAlarmPercent = 0
        '
        'SmartRemote1
        '
        Me.SmartRemote1.AdminPassword = ""
        Me.SmartRemote1.ErrorMsgBoxShow = False
        Me.SmartRemote1.GuestPassword = ""
        Me.SmartRemote1.RefreshIntervalTime = 1000
        Me.SmartRemote1.TCPPortNo = 7070
        '
        'filesave
        '
        Me.filesave.FilePathName = ""
        '
        'filesave2
        '
        Me.filesave2.FilePathName = ""
        '
        'filesave3
        '
        Me.filesave3.FilePathName = ""
        '
        'SmartFile1
        '
        Me.SmartFile1.FilePathName = ""
        '
        'SmartTCPClient1
        '
        Me.SmartTCPClient1.ConnectCallBackType = SmartX.SmartTCPClient.CALLBACKTYPE.Async
        Me.SmartTCPClient1.MaxReceiveBufferSize = 100000
        Me.SmartTCPClient1.Port = 0
        Me.SmartTCPClient1.ReceiveCallBackType = SmartX.SmartTCPClient.CALLBACKTYPE.Async
        Me.SmartTCPClient1.ReceiveTimeout = 3000
        Me.SmartTCPClient1.SendCallBackType = SmartX.SmartTCPClient.CALLBACKTYPE.Sync
        Me.SmartTCPClient1.ServerIPAddress = Nothing
        '
        'SmartTimer3
        '
        Me.SmartTimer3.CounterMode = SmartX.SmartTimer.CounterModes.Up_Counter
        Me.SmartTimer3.Interval = 500
        Me.SmartTimer3.IntervalSeries = Nothing
        Me.SmartTimer3.TimeCount = CType(100000000000, Long)
        Me.SmartTimer3.TimeFormStringSeparator = ":"
        '
        'mqtt_display
        '
        '
        'fileSave4
        '
        Me.fileSave4.FilePathName = ""
        '
        'Main
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.AutoScroll = True
        Me.ClientSize = New System.Drawing.Size(800, 480)
        Me.ControlBox = False
        Me.Controls.Add(Me.smart_form)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Name = "Main"
        Me.Text = "SA"
        Me.smart_form.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents S_GPIO_B As SmartX.SmartGPIO
    Friend WithEvents SmartTimer1 As SmartX.SmartTimer
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents Timer2 As System.Windows.Forms.Timer
    Friend WithEvents Timer3 As System.Windows.Forms.Timer
    Friend WithEvents Timer4 As System.Windows.Forms.Timer
    Friend WithEvents mscom0 As System.IO.Ports.SerialPort
    Friend WithEvents mscom3 As System.IO.Ports.SerialPort
    Friend WithEvents SmartWatchDog1 As SmartX.SmartWatchDog
    Friend WithEvents SmartTimer2 As SmartX.SmartTimer
    Friend WithEvents SmartPWM1 As SmartX.SmartPWM
    Friend WithEvents SmartSerialPort1 As SmartX.SmartSerialPort
    Friend WithEvents Stsd1 As SmartX.SmartSound
    Friend WithEvents S_GPIO_C As SmartX.SmartGPIO
    Friend WithEvents S_GPIO_D As SmartX.SmartGPIO
    Friend WithEvents S_GPIO_E As SmartX.SmartGPIO
    Friend WithEvents S_GPIO_F As SmartX.SmartGPIO
    Friend WithEvents S_GPIO_G As SmartX.SmartGPIO
    Friend WithEvents S_GPIO_H As SmartX.SmartGPIO
    Friend WithEvents SmartADC1 As SmartX.SmartADC
    Friend WithEvents img_agitator As SmartX.SmartPictureBox
    Friend WithEvents label_Driving_Mode1 As SmartX.SmartLabel
    Friend WithEvents label_supplyCnt2 As SmartX.SmartLabel
    Friend WithEvents label_supplyCnt As SmartX.SmartLabel
    Friend WithEvents label_agitator As SmartX.SmartLabel
    Friend WithEvents label_minPerQuantity As SmartX.SmartLabel
    Friend WithEvents label_supply As SmartX.SmartLabel
    Friend WithEvents label_Solar_1 As SmartX.SmartLabel
    Friend WithEvents label_Control_Info As SmartX.SmartLabel
    Friend WithEvents btn_Emergency As SmartX.SmartButton
    Friend WithEvents btn_Pause As SmartX.SmartButton
    Friend WithEvents EC_Gage As SmartX.SmartPictureBox
    Friend WithEvents pH_Gage As SmartX.SmartPictureBox
    Friend WithEvents label_Sunset_D As SmartX.SmartLabel
    Friend WithEvents label_Sunrise_D As SmartX.SmartLabel
    Friend WithEvents label_Time_D As SmartX.SmartLabel
    Friend WithEvents label_EC As SmartX.SmartLabel
    Friend WithEvents label_setEC As SmartX.SmartLabel
    Friend WithEvents label_PH As SmartX.SmartLabel
    Friend WithEvents label_setPH As SmartX.SmartLabel
    Friend WithEvents img_ECWarning As SmartX.SmartPictureBox
    Friend WithEvents img_PhWarning As SmartX.SmartPictureBox
    Friend WithEvents label_info As SmartX.SmartLabel
    Friend WithEvents SBar As SmartX.SmartProgressBar
    Friend WithEvents btn_DrivingSetting As SmartX.SmartLabel
    Friend WithEvents btn_Setting As SmartX.SmartLabel
    Friend WithEvents btn_ViewData As SmartX.SmartLabel
    Friend WithEvents btn_Off As SmartX.SmartLabel
    Friend WithEvents btn_SensorInfo As SmartX.SmartLabel
    Friend WithEvents label_Version_D As SmartX.SmartLabel
    Friend WithEvents label_Control_Mode1 As SmartX.SmartLabel
    Friend WithEvents label_exEC As SmartX.SmartLabel
    Friend WithEvents SmartLabel1 As SmartX.SmartLabel
    Friend WithEvents SmartLabel3 As SmartX.SmartLabel
    Friend WithEvents SmartLabel4 As SmartX.SmartLabel
    Friend WithEvents SmartLabel2 As SmartX.SmartLabel
    Friend WithEvents SmartLabel6 As SmartX.SmartLabel
    Friend WithEvents txt_disp As System.Windows.Forms.TextBox
    Friend WithEvents SmartLabel7 As SmartX.SmartLabel
    Friend WithEvents SmartLabel5 As SmartX.SmartLabel
    Friend WithEvents img_LowWaterWarning As SmartX.SmartPictureBox
    Friend WithEvents img_SupplyPump As SmartX.SmartPictureBox
    Friend WithEvents img_CyclePump As SmartX.SmartPictureBox
    Friend WithEvents SmartPictureBox1 As SmartX.SmartPictureBox
    Friend WithEvents img_AreaPort As SmartX.SmartPictureBox
    Friend WithEvents img_E_area As SmartX.SmartPictureBox
    Friend WithEvents img_D_area As SmartX.SmartPictureBox
    Friend WithEvents img_C_area As SmartX.SmartPictureBox
    Friend WithEvents img_B_area As SmartX.SmartPictureBox
    Friend WithEvents img_A_area As SmartX.SmartPictureBox
    Friend WithEvents label_exPH As SmartX.SmartLabel
    Friend WithEvents img_exPH As SmartX.SmartPictureBox
    Friend WithEvents smart_form As SmartX.SmartForm
    Friend WithEvents SmartConfigs1 As SmartX.SmartConfigs
    Friend WithEvents SmartMemory1 As SmartX.SmartMemory
    Friend WithEvents SmartRemote1 As SmartX.SmartRemote
    Friend WithEvents filesave As SmartX.SmartFile
    Friend WithEvents filesave2 As SmartX.SmartFile
    Friend WithEvents filesave3 As SmartX.SmartFile
    Friend WithEvents SmartFile1 As SmartX.SmartFile
    Friend WithEvents SmartTCPClient1 As SmartX.SmartTCPClient
    Friend WithEvents SmartTimer3 As SmartX.SmartTimer
    Friend WithEvents mqtt_display As System.Windows.Forms.Timer
    Friend WithEvents fileSave4 As SmartX.SmartFile

End Class
