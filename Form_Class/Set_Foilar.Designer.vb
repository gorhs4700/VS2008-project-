<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Public Class Set_Foilar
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Set_Foilar))
        Me.SmartForm1 = New SmartX.SmartForm
        Me.Timer1_1 = New System.Windows.Forms.Timer
        Me.SmartConfigs1 = New SmartX.SmartConfigs
        Me.SGBox1 = New SmartX.SmartGroupBox
        Me.SmartLabel2 = New SmartX.SmartLabel
        Me.SmartLabel1 = New SmartX.SmartLabel
        Me.SmartLabel30 = New SmartX.SmartLabel
        Me.SLR1_01 = New SmartX.SmartLabel
        Me.SLR1_02 = New SmartX.SmartLabel
        Me.SLR1_05 = New SmartX.SmartLabel
        Me.SLR1_03 = New SmartX.SmartLabel
        Me.SmartForm1.SuspendLayout()
        Me.SGBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'SmartForm1
        '
        Me.SmartForm1.BackColor = System.Drawing.Color.Black
        Me.SmartForm1.BackGroundFillStyle = SmartXUIBase.SmartUIControlFormBase.BackGroundFillStyles.SolidColor_BackGroundColor
        Me.SmartForm1.BackImage = Nothing
        Me.SmartForm1.CenterLocation = False
        Me.SmartForm1.Controls.Add(Me.SGBox1)
        Me.SmartForm1.GradationColorBottom = System.Drawing.Color.Gray
        Me.SmartForm1.GradationColorTop = System.Drawing.Color.White
        Me.SmartForm1.LCDDirection = SmartXUIBase.SmartUIControlFormBase.LCDDIRECTIONS.HORIZONTAL
        Me.SmartForm1.LCDSize = SmartXUIBase.SmartUIControlFormBase.LCDRESOLUTION.LCD800X480
        Me.SmartForm1.Location = New System.Drawing.Point(0, 0)
        Me.SmartForm1.MainForm = Nothing
        Me.SmartForm1.Mode = SmartXUIBase.SmartUIControlFormBase.RUNMODE.RUNTIME
        Me.SmartForm1.MouseCursor = SmartX.SmartForm.OnOff.[ON]
        Me.SmartForm1.Name = "SmartForm1"
        Me.SmartForm1.PasswordDialog.AdminPassword = "123"
        Me.SmartForm1.PasswordDialog.Title = "관리자 비밀번호를 입력하세요"
        Me.SmartForm1.Size = New System.Drawing.Size(800, 480)
        Me.SmartForm1.SpecialFunctionClickMode = SmartXUIBase.SmartUIControlFormBase.SpecialFunctionClickModeType.SpecialFunctionClickEvent
        Me.SmartForm1.SpecialFunctionClickPointSize = 100
        Me.SmartForm1.UseMainMenu = False
        '
        'Timer1_1
        '
        Me.Timer1_1.Enabled = True
        Me.Timer1_1.Interval = 1000
        '
        'SGBox1
        '
        Me.SGBox1.BackGround = Nothing
        Me.SGBox1.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.SGBox1.BackImage = CType(resources.GetObject("SGBox1.BackImage"), System.Drawing.Image)
        Me.SGBox1.Controls.Add(Me.SmartLabel2)
        Me.SGBox1.Controls.Add(Me.SmartLabel1)
        Me.SGBox1.Controls.Add(Me.SmartLabel30)
        Me.SGBox1.Controls.Add(Me.SLR1_01)
        Me.SGBox1.Controls.Add(Me.SLR1_02)
        Me.SGBox1.Controls.Add(Me.SLR1_05)
        Me.SGBox1.Controls.Add(Me.SLR1_03)
        Me.SGBox1.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Bold)
        Me.SGBox1.ForeColor = System.Drawing.Color.Transparent
        Me.SGBox1.FrameLineColor1 = System.Drawing.Color.Transparent
        Me.SGBox1.FrameLineColor2 = System.Drawing.Color.Transparent
        Me.SGBox1.FrameLineThickness = 0
        Me.SGBox1.FrameStyle = SmartX.SmartGroupBox.FRAMESTYLES.None
        Me.SGBox1.HeaderHeightOffset = 5
        Me.SGBox1.Location = New System.Drawing.Point(0, 152)
        Me.SGBox1.Name = "SGBox1"
        Me.SGBox1.RoundRadius = 5
        Me.SGBox1.Size = New System.Drawing.Size(800, 176)
        Me.SGBox1.TabIndex = 5
        Me.SGBox1.TextColor = System.Drawing.Color.Yellow
        '
        'SmartLabel2
        '
        Me.SmartLabel2.BackGround = Nothing
        Me.SmartLabel2.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.SmartLabel2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.SmartLabel2.BorderStyle = SmartX.SmartLabel.BorderStyles.Fixed3D
        Me.SmartLabel2.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold)
        Me.SmartLabel2.ForeColor = System.Drawing.Color.White
        Me.SmartLabel2.LineSpacing = 0.0!
        Me.SmartLabel2.Location = New System.Drawing.Point(625, 114)
        Me.SmartLabel2.Name = "SmartLabel2"
        Me.SmartLabel2.OverlapOptimize = True
        Me.SmartLabel2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.SmartLabel2.Radius = 3
        Me.SmartLabel2.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.SmartLabel2.Size = New System.Drawing.Size(160, 15)
        Me.SmartLabel2.TabIndex = 224
        Me.SmartLabel2.Text = "2그룹 공급횟수 100회"
        Me.SmartLabel2.TextColor = System.Drawing.Color.White
        Me.SmartLabel2.TextColorDisable = System.Drawing.Color.Gray
        Me.SmartLabel2.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.SmartLabel2.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.SmartLabel2.Wordwrap = True
        '
        'SmartLabel1
        '
        Me.SmartLabel1.BackGround = Me.SGBox1
        Me.SmartLabel1.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.SmartLabel1.BorderColor = System.Drawing.Color.Black
        Me.SmartLabel1.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.SmartLabel1.Font = New System.Drawing.Font("Arial", 25.0!, System.Drawing.FontStyle.Bold)
        Me.SmartLabel1.ForeColor = System.Drawing.Color.GreenYellow
        Me.SmartLabel1.LineSpacing = 0.0!
        Me.SmartLabel1.Location = New System.Drawing.Point(305, 42)
        Me.SmartLabel1.Name = "SmartLabel1"
        Me.SmartLabel1.OverlapOptimize = True
        Me.SmartLabel1.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.SmartLabel1.Radius = 3
        Me.SmartLabel1.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.SmartLabel1.Size = New System.Drawing.Size(285, 40)
        Me.SmartLabel1.TabIndex = 223
        Me.SmartLabel1.Text = "16:20:25"
        Me.SmartLabel1.TextColor = System.Drawing.Color.GreenYellow
        Me.SmartLabel1.TextColorDisable = System.Drawing.Color.Gray
        Me.SmartLabel1.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.SmartLabel1.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.SmartLabel1.Wordwrap = False
        '
        'SmartLabel30
        '
        Me.SmartLabel30.BackGround = Me.SGBox1
        Me.SmartLabel30.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.SmartLabel30.BorderColor = System.Drawing.Color.Black
        Me.SmartLabel30.BorderStyle = SmartX.SmartLabel.BorderStyles.None
        Me.SmartLabel30.Font = New System.Drawing.Font("Arial", 50.0!, System.Drawing.FontStyle.Bold)
        Me.SmartLabel30.ForeColor = System.Drawing.Color.GreenYellow
        Me.SmartLabel30.LineSpacing = 0.0!
        Me.SmartLabel30.Location = New System.Drawing.Point(305, 86)
        Me.SmartLabel30.Name = "SmartLabel30"
        Me.SmartLabel30.OverlapOptimize = True
        Me.SmartLabel30.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.SmartLabel30.Radius = 3
        Me.SmartLabel30.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.SmartLabel30.Size = New System.Drawing.Size(285, 59)
        Me.SmartLabel30.TabIndex = 174
        Me.SmartLabel30.Text = "16:20:25"
        Me.SmartLabel30.TextColor = System.Drawing.Color.GreenYellow
        Me.SmartLabel30.TextColorDisable = System.Drawing.Color.Gray
        Me.SmartLabel30.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.SmartLabel30.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.SmartLabel30.Wordwrap = False
        '
        'SLR1_01
        '
        Me.SLR1_01.BackGround = Nothing
        Me.SLR1_01.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.SLR1_01.BorderColor = System.Drawing.Color.Fuchsia
        Me.SLR1_01.BorderStyle = SmartX.SmartLabel.BorderStyles.Fixed3D
        Me.SLR1_01.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold)
        Me.SLR1_01.ForeColor = System.Drawing.Color.White
        Me.SLR1_01.LineSpacing = 0.0!
        Me.SLR1_01.Location = New System.Drawing.Point(625, 52)
        Me.SLR1_01.Name = "SLR1_01"
        Me.SLR1_01.OverlapOptimize = True
        Me.SLR1_01.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.SLR1_01.Radius = 3
        Me.SLR1_01.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.SLR1_01.Size = New System.Drawing.Size(160, 15)
        Me.SLR1_01.TabIndex = 222
        Me.SLR1_01.Text = "통신경보발생"
        Me.SLR1_01.TextColor = System.Drawing.Color.White
        Me.SLR1_01.TextColorDisable = System.Drawing.Color.Gray
        Me.SLR1_01.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.SLR1_01.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.SLR1_01.Visible = False
        Me.SLR1_01.Wordwrap = True
        '
        'SLR1_02
        '
        Me.SLR1_02.BackGround = Nothing
        Me.SLR1_02.BackGroundColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.SLR1_02.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.SLR1_02.BorderStyle = SmartX.SmartLabel.BorderStyles.Fixed3D
        Me.SLR1_02.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold)
        Me.SLR1_02.ForeColor = System.Drawing.Color.White
        Me.SLR1_02.LineSpacing = 0.0!
        Me.SLR1_02.Location = New System.Drawing.Point(625, 93)
        Me.SLR1_02.Name = "SLR1_02"
        Me.SLR1_02.OverlapOptimize = True
        Me.SLR1_02.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.SLR1_02.Radius = 3
        Me.SLR1_02.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.SLR1_02.Size = New System.Drawing.Size(160, 15)
        Me.SLR1_02.TabIndex = 217
        Me.SLR1_02.Text = "1그룹 공급횟수 100회"
        Me.SLR1_02.TextColor = System.Drawing.Color.White
        Me.SLR1_02.TextColorDisable = System.Drawing.Color.Gray
        Me.SLR1_02.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.SLR1_02.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.SLR1_02.Wordwrap = True
        '
        'SLR1_05
        '
        Me.SLR1_05.BackGround = Nothing
        Me.SLR1_05.BackGroundColor = System.Drawing.Color.Red
        Me.SLR1_05.BorderColor = System.Drawing.Color.Red
        Me.SLR1_05.BorderStyle = SmartX.SmartLabel.BorderStyles.Fixed3D
        Me.SLR1_05.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold)
        Me.SLR1_05.ForeColor = System.Drawing.Color.White
        Me.SLR1_05.LineSpacing = 0.0!
        Me.SLR1_05.Location = New System.Drawing.Point(625, 72)
        Me.SLR1_05.Name = "SLR1_05"
        Me.SLR1_05.OverlapOptimize = True
        Me.SLR1_05.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.SLR1_05.Radius = 3
        Me.SLR1_05.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.SLR1_05.Size = New System.Drawing.Size(160, 15)
        Me.SLR1_05.TabIndex = 215
        Me.SLR1_05.Text = "센서경보"
        Me.SLR1_05.TextColor = System.Drawing.Color.White
        Me.SLR1_05.TextColorDisable = System.Drawing.Color.Gray
        Me.SLR1_05.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.SLR1_05.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.SLR1_05.Visible = False
        Me.SLR1_05.Wordwrap = True
        '
        'SLR1_03
        '
        Me.SLR1_03.BackGround = Nothing
        Me.SLR1_03.BackGroundColor = System.Drawing.Color.Lime
        Me.SLR1_03.BorderColor = System.Drawing.Color.Lime
        Me.SLR1_03.BorderStyle = SmartX.SmartLabel.BorderStyles.Fixed3D
        Me.SLR1_03.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold)
        Me.SLR1_03.ForeColor = System.Drawing.Color.White
        Me.SLR1_03.LineSpacing = 0.0!
        Me.SLR1_03.Location = New System.Drawing.Point(625, 134)
        Me.SLR1_03.Name = "SLR1_03"
        Me.SLR1_03.OverlapOptimize = True
        Me.SLR1_03.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.SLR1_03.Radius = 3
        Me.SLR1_03.RoundRectFillColor = System.Drawing.Color.FromArgb(CType(CType(201, Byte), Integer), CType(CType(210, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.SLR1_03.Size = New System.Drawing.Size(160, 15)
        Me.SLR1_03.TabIndex = 181
        Me.SLR1_03.Text = "교반기 ON"
        Me.SLR1_03.TextColor = System.Drawing.Color.White
        Me.SLR1_03.TextColorDisable = System.Drawing.Color.Gray
        Me.SLR1_03.TextHAlign = SmartX.SmartLabel.TextHorAlign.Middle
        Me.SLR1_03.TextVAlign = SmartX.SmartLabel.TextVerAlign.Middle
        Me.SLR1_03.Wordwrap = True
        '
        'Set_Foilar
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.AutoScroll = True
        Me.ClientSize = New System.Drawing.Size(800, 480)
        Me.ControlBox = False
        Me.Controls.Add(Me.SmartForm1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Name = "Set_Foilar"
        Me.Text = "Set_Foilar"
        Me.SmartForm1.ResumeLayout(False)
        Me.SGBox1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents SmartForm1 As SmartX.SmartForm
    Friend WithEvents SGBox1 As SmartX.SmartGroupBox
    Friend WithEvents SmartLabel2 As SmartX.SmartLabel
    Friend WithEvents SmartLabel1 As SmartX.SmartLabel
    Friend WithEvents SmartLabel30 As SmartX.SmartLabel
    Friend WithEvents SLR1_01 As SmartX.SmartLabel
    Friend WithEvents SLR1_02 As SmartX.SmartLabel
    Friend WithEvents SLR1_05 As SmartX.SmartLabel
    Friend WithEvents SLR1_03 As SmartX.SmartLabel
    Friend WithEvents Timer1_1 As System.Windows.Forms.Timer
    Friend WithEvents SmartConfigs1 As SmartX.SmartConfigs
End Class
