Imports System.IO
Imports DataComm
Imports System.Text
Imports System.Diagnostics

Public Class Main

    '  Private smartSplash1 As SmartX.SmartSplash
    Delegate Sub SetTextCallback(ByVal sMsg As String)
    Delegate Sub DispTextCallback(ByVal sMsg As String)


    Public WithEvents evtRecv As AsyncSocketClient
    Public WithEvents evtConnect As AsyncSocketClient
    Public WithEvents evtSend As AsyncSocketClient
    Public WithEvents evtClose As AsyncSocketClient
    Public WithEvents evtErr As AsyncSocketClient


    Public count1 As Integer = 0


    Public Sub New()
        Try
            ' smartSplash1 = New SmartX.SmartSplash()    ' smartSplash 객체 생성
            'smartSplash1.AnimationInterval = 300       ' 애니메이션 Gif의 프레임 간격을 설정 합니다.
            'smartSplash1.CenterPosition = True         ' 스플래쉬 애니메이션 이미지의 출력을 화면 중앙에 출력 
            'smartSplash1.LoadingImagePathname = "SmartLoading2" ' 내부에 포함된 스플레쉬-2 이미지를 사용

            SmartX.SmartSplash.Start(SmartX.SmartSplash.BuiltInLoadingImages.LOADING2_MEDIUM, 200)

            InitializeComponent()


            ' smartSplash1.Start()
        Catch ex As Exception
            MsgBox("123")
        End Try






    End Sub



    '메인폼 로드
    Private Sub Main_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        'testtest = testtest + 1

        'init_Gage(Me)

        ' init_Gage(Me)
        Dim s As Integer = 0
        Try

            'Mainform = Me
            smart_form.MainForm = Me

            'smart_form.AddChildForm(Global_value.Set_Config_Form)

            'smart_form.AddChildForm(Global_value.Set_Drive_Form)

            'smart_form.AddChildForm(Global_value.Set_Control_Mix_Form)

            'smart_form.AddChildForm(Global_value.Set_Control_Time_Form)

            'smart_form.AddChildForm(Global_value.Set_Foilar_Form)

            'smart_form.AddChildForm(Global_value.Explanation_Form)

            'smart_form.AddChildForm(Data_Search)


            'passwordForm = New PassWord
            'passwordForm2 = New PassWord2
            'msgForm = New Msg
            '////////////////////////////////////////////////////////////////////////////

            int_port(Me)
            sys_ini(Me)



            For i As Integer = 0 To 22
                Arl_buff(i) = "0"    '경보데이터
            Next i
            For i As Integer = 0 To 7
                day_uw(i) = 0     '일간양액선택
                wk_uw(i) = 0     '주간양액선택
            Next i

            For i As Integer = 0 To 5
                vb_con(i) = 0      '양액 밸브작동 량
                humi(i) = 0
                temp(i) = 0
                old_set(i) = 0      '이전설정값
                oldv_bit(i) = 0      '지연처음
            Next i

            For i As Integer = 0 To 6
                temp_a(i) = 0      '실제값
                temp_b(i) = 0     '누적값
                temp_c(i) = 0     '보정값
                temp_d(i) = 0     '10번누적보정값
                temp_cnt(i) = 0
                old_th(i) = 0      '이전값
            Next i

            For i As Integer = 0 To 5
                on_cnt(i) = 0     '양액밸브
                off_cnt(i) = 0     '양액
                ts(5) = 0     '일사#####################################
            Next i

            For i As Integer = 0 To 10
                ok(i) = 0
                Arl_Count(i) = 0   '경보카운터
                Arl_on(i) = 0   '경보
            Next i

            For i As Integer = 0 To 12

                wat_mo(i) = 0     '구역관수량
                wat_time(i) = 0     '구역시간
                old_sv(i) = 0      'ec기억값
                old_sph(i) = 0      'ph기억값
            Next i

            old_vell(0) = 0
            old_vell2(0) = 0
            vel_cnt2(0) = 0
            S0CK1(2) = 0
            er_bit = 0
            zone_bit(0) = 1
            zone_bit(1) = 1
            zone_bit(2) = 1
            zone_bit(3) = 1
            humi_buf(0) = 0
            humi_buf(1) = 0
            ex_rxd_bit_A(0) = 0       '확장통신
            ex_rxd_bit_A(1) = 0
            ex_cnt_A(0) = 0       '확장통신카운터
            ex_cnt_A(1) = 0
            old_on(0) = 0
            old_on(3) = 0
            ZB_BUF(0) = "0"




            test_up_bit_Count = 0  '삭제예정



            '일출일몰
            Init_Dispay()

            CRC_Hi_Input()
            CRC_Low_Input()


            curTime()


            init_Gage(Me)
            sun()
            Init_Setting.Area_Init()
            Global_value.Set_Control_Time_Form.SunTimeInitSetting()
            Set_Time2_Setting.dataSave(Global_value.Set_Control_Time_Form)

            'DSP_CH = 0
            'Select Case ud_SetCom(0)
            '    Case 0
            '        If Me.mscom0.IsOpen = True Then Me.mscom0.Close()
            '    Case 1

            '        Me.mscom0.BaudRate = "19200"
            '        Me.mscom0.PortName = "COM1"
            '        If Me.mscom0.IsOpen = False Then Me.mscom0.Open()
            '        Me.mscom0.ReceivedBytesThreshold = 100
            '        Me.mscom0.Write(s, 0, 1)

            'End Select

            If cb_SetBase(0) = True Or cb_SetBase(1) = True Or cb_SetBase(2) = True And radio_SetBase(12) = 0 Then ' [phg] 기초사항설정 주변장치
                If SmartSerialPort1.IsOpen = False Then
                    If ud_SetCom(0) = 3 Then
                        SmartSerialPort1.PortNo = SmartX.SmartSerialPort.COMPORTNO.COM3                  '포트 설정
                    Else
                        SmartSerialPort1.PortNo = SmartX.SmartSerialPort.COMPORTNO.COM2                  '포트 설정
                    End If
                    SmartSerialPort1.Baud_Rate = SmartX.SmartSerialPort.BAUDRATE._38400bps     '보드레이트 설정
                    SmartSerialPort1.FrameBufferSize = 40000                                     '버퍼사이즈 설정
                    SmartSerialPort1.ReadTimeout = 20                                            'ReadTimeout 설정

                    SmartSerialPort1.ErrorCode_Location = SmartX.SmartSerialPort.ERRORCODELOCATION.HEADER    'Error 위치 설정
                    SmartSerialPort1.FrameSeparationType = SmartX.SmartSerialPort.FRAMESEPARATIONTYPES.STXANDETX 'NONEFRAME_READTIMEOUT 'FrameType 설정
                    SmartSerialPort1.RS485SoftwareDetection = False                                 '485 Software 설정
                    SmartSerialPort1.ReceiveFrameDebugMode = False                                  'Debug모드 설정
                    SmartSerialPort1.ErrorCheckMode = SmartX.SmartSerialPort.ERRORCHECK.NONE        'Error 모드 설정
                    SmartSerialPort1.ErrorCheckCodeType = SmartX.SmartSerialPort.ERRORCHECKCODETYPES.BINARY 'ErrorCode의 타입을 설정
                    SmartSerialPort1.ReceiveDetect = SmartX.SmartSerialPort.RECEIVEDETECTTYPE.EVENT_QUEUE    'Event, Polling 선택

                    Try
                        If Me.SmartSerialPort1.IsOpen = False Then SmartSerialPort1.Open()

                    Catch __unusedIOException1__ As System.IO.IOException
                        '  SmartX.SmartMessageBox.Show("포트가 존재하지 않습니다.")
                        SmartSerialPort1.Close()
                    End Try

                End If
            Else
                If SmartSerialPort1.IsOpen = True Then SmartSerialPort1.Close()
            End If


            AsyncSocket = New AsyncSocketClient(0)
            AsyncSocket.AsyncSocket()

            AddHandler AsyncSocket.OnReceive, AddressOf sRecv
            AddHandler AsyncSocket.OnClose, AddressOf sClose
            AddHandler AsyncSocket.OnSend, AddressOf sSend
            AddHandler AsyncSocket.OnError, AddressOf sErr
            AddHandler AsyncSocket.OnConnect, AddressOf sConnect

            main_ebt = " 공급 대기중"
            soket_main_ebt = 0
            er_bit = 3


            sev_arm(Me)         '~~~~
            er_bit = 0

            If radio_SetCom(0) = 0 Or radio_SetCom(0) = 2 Then
                bb()
            End If

            If radio_SetCom(0) = 1 Or radio_SetCom(0) = 2 Then
                Viewer_Connect2()
            End If


            Me.Timer1.Enabled = True
            Me.Timer1.Interval = 1000

            SmartTimer1.Start()
            SmartTimer1.Interval = 1000


            SmartMemory1.ProgramMemoryAlarmPercent = 20
            SmartMemory1.StartProgramMemoryAlarm()
            SmartWatchDog1.Start()

            smart_sys()     '리모트뷰시작

            SmartX.SmartSplash.Finish()

            PageMove(PageView.MainDrive)

            PassWord_Read(Me)

            Such_Grow()
            Such_Water()
            Explanation_Form.date_Such.Value = date_SetBase(0)

            If Me.mscom3.IsOpen = False Then
                Me.mscom3.BaudRate = "9600"
                Me.mscom3.PortName = "COM1"
                Me.mscom3.ReceivedBytesThreshold = 8
                Me.mscom3.Open()
            End If

            ErrorTest()

            '//////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        Catch ex As Exception
            MsgBox(ex.ToString)
        End Try

    End Sub



    Public Sub ErrorTest()
        If loadError.Length > 1 Then
            btn_Emergency.ButtonDown()

            If S0ST_BT1 = 1 Then
                wt_end()            '====저장     
                S0ST_BT1 = 0
                S0ST_BT2 = 0
                ilsa1_temp = 0
                ilsa2_1_temp = 0
                ET_da(0) = 0 '제어용 누적 증산량
            End If
            zone = 0
            er_bit = 1
            gu_no = 0
            gu_cnt = 0
            guon1_cnt = 0
            guon4_cnt = 0
            S0ST_BT = 0
            For k = 0 To 24             '구역밸브
                ST4_PT(k) = 0
            Next k
            ST4_PT(26) = 0
            gu_vbit = 0
            Arl_on(4) = 0
            sev_arm(Me)         '~~~


            selectMsgBox = MsgBoxMenu.InitSettingError
            showForm = ShowMenu.msg

            Dim form As Msg = New Msg
            msgForm = form
            msgForm.ShowDialog()
        End If





    End Sub


    Private Sub sRecv(ByVal sender As System.Object, ByVal e As AsyncSocketReceiveEventArgs) Handles evtRecv.OnReceive

        If (e.ReceiveBytes > 0) Then
            Dim sRecvMsg As String = New String(Encoding.ASCII.GetChars(e.ReceiveData)).Substring(0, e.ReceiveBytes)



            Dim sendCrc(4) As Byte

            sendCrc(0) = e.ReceiveData(e.ReceiveBytes - 5)
            sendCrc(1) = e.ReceiveData(e.ReceiveBytes - 4)
            sendCrc(2) = e.ReceiveData(e.ReceiveBytes - 3)
            sendCrc(3) = e.ReceiveData(e.ReceiveBytes - 2)

            Dim sMsg As String = sRecvMsg
            sRecvMsg = String.Empty

            Crc = New CRC16()

            'Dim byteArr() As Byte = Crc.ComputeHash(e.ReceiveData, 0, e.ReceiveBytes - 6)
            'Dim byteArr() As Byte = Crc.ComputeHash(e.ReceiveData, 0, e.ReceiveBytes - 5)
            Dim byteArr() As Byte
            If radio_SetCom(0) = 0 Then
                byteArr = Crc.ComputeHash(e.ReceiveData, 0, e.ReceiveBytes - 5)
            ElseIf radio_SetCom(0) = 1 Then
                byteArr = Crc.ComputeHash(e.ReceiveData, 0, e.ReceiveBytes - 6)
            Else
                byteArr = Crc.ComputeHash(e.ReceiveData, 0, e.ReceiveBytes - 5)
            End If

            Dim sDisp = New String(sMsg, 0, sMsg.Length - 6)


            Dim sRecvCrc As String = BitConverter.ToString(byteArr).Replace("-", String.Empty)
            byteArr = Encoding.ASCII.GetBytes(sRecvCrc)

            If ((byteArr(0) = sendCrc(0)) And (byteArr(1) = sendCrc(1)) And (byteArr(2) = sendCrc(2)) And (byteArr(3) = sendCrc(3))) Then
                If Me.txt_disp.InvokeRequired Then

                    Dim d As New SetTextCallback(AddressOf setText)
                    Me.Invoke(d, New Object() {sDisp})
                Else
                    setText(sDisp)

                End If

            End If
        End If

    End Sub

    Private Sub setText(ByVal s_Msg As String)

        If Me.txt_disp.InvokeRequired Then
            ' listbox 를 초기화한다.
            Dim d As New SetTextCallback(AddressOf setText)
            Me.Invoke(d, New Object() {s_Msg})
            'textTset5 = "테스트1"
        Else
            'textTset5 = "테스트2"
            sRecvt(s_Msg)
        End If
    End Sub

    Private Sub setDispText(ByVal s_Msg As String)

        If Me.txt_disp.InvokeRequired Then
            ' listbox 를 초기화한다.
            Dim d As New DispTextCallback(AddressOf setDispText)
            Me.Invoke(d, New Object() {s_Msg})
        Else

        End If
    End Sub


    Private Sub sConnect(ByVal sender As System.Object, ByVal e As AsyncSocketConnectionEventArgs) Handles evtConnect.OnConnect
        setDispText("ok-con")
        sok_err = 0
        If radio_SetCom(0) = 0 Then
            code = "UR"

        ElseIf radio_SetCom(0) = 1 Then
            code = "SR"
        End If
        ' code = "SR"
        'code = "UR"
        cc_send("#99")

    End Sub

    Private Sub sClose(ByVal sender As System.Object, ByVal e As AsyncSocketDisConnectionEventArgs) Handles evtClose.OnClose

    End Sub

    Private Sub sSend(ByVal sender As System.Object, ByVal e As AsyncSocketSendEventArgs) Handles evtSend.OnSend
        sok_err = 0
        rxd_led = 2
    End Sub

    Private Sub sErr(ByVal sender As System.Object, ByVal e As AsyncSocketErrorEventArgs) Handles evtErr.OnError
        sok_err = 1

    End Sub
    '화면초기화
    Private Sub Init_Dispay()
        Try

            'smart_form.MainForm = Me

            'smart_form.AddChildForm(Global_value.Set_Config_Form)

            'smart_form.AddChildForm(Global_value.Set_Drive_Form)

            'smart_form.AddChildForm(Global_value.Set_Control_Mix_Form)

            'smart_form.AddChildForm(Global_value.Set_Control_Time_Form)

            'smart_form.AddChildForm(Global_value.Set_Foilar_Form)

            'smart_form.AddChildForm(Global_value.Explanation_Form)

            'smart_form.AddChildForm(Data_Search)


            label_Sunrise_D.Text = CommonFuntion.SunrizeTime
            label_Sunset_D.Text = CommonFuntion.SunsetTime
            Global_value.Explanation_Form.label_Sunrise_M.Text = CommonFuntion.SunrizeTime
            Global_value.Explanation_Form.label_Sunset_M.Text = CommonFuntion.SunsetTime


            Global_value.Set_Control_Mix_Form.label_Sunrise_D.Text = CommonFuntion.SunrizeTime
            Global_value.Set_Control_Mix_Form.label_Sunset_D.Text = CommonFuntion.SunsetTime
            'Global_value.Set_Control_Mix_Form.label_Sunrise_D_2.Text = CommonFuntion.SunriseTime
            'Global_value.Set_Control_Mix_Form.label_Sunset_D_2.Text = CommonFuntion.SunsetTime
            Global_value.Set_Control_Mix_Form.label_Sunrise_D_3.Text = CommonFuntion.SunrizeTime
            Global_value.Set_Control_Mix_Form.label_Sunset_D_3.Text = CommonFuntion.SunsetTime
            Global_value.Set_Control_Mix_Form.label_Sunrise_D_3_B.Text = CommonFuntion.SunrizeTime
            Global_value.Set_Control_Mix_Form.label_Sunset_D_3_B.Text = CommonFuntion.SunsetTime

            Global_value.Set_Control_Time_Form.label_Sunrise_D_2.Text = CommonFuntion.SunrizeTime
            Global_value.Set_Control_Time_Form.label_Sunset_D_2.Text = CommonFuntion.SunsetTime
            Global_value.Set_Control_Time_Form.label_Sunrise_D_4.Text = CommonFuntion.SunrizeTime
            Global_value.Set_Control_Time_Form.label_Sunset_D_4.Text = CommonFuntion.SunsetTime


            AreaSet_Funtion.Init(Global_value.Set_Drive_Form)

            Set_Config1_Reder.DataLoad(Global_value.Set_Config_Form, "Set_Config1.ini")

            Set_Alert_Reder.DataLoad(Global_value.Set_Config_Form, "Set_Alert.ini")

            Set_SensorCorrection_Reder.DataLoad(Global_value.Set_Config_Form, "Set_SensorCorrection.ini")

            Set_Value_Reder.DataLoad(Global_value.Set_Config_Form, "Set_Value.ini")

            Set_Com_Reder.DataLoad(Global_value.Set_Config_Form, "Set_Com.ini")

            SetComplex1_Reder.DataLoad(Global_value.Set_Control_Mix_Form, "SetComplex1.ini")

            SetComplex2_Reder.DataLoad(Global_value.Set_Control_Mix_Form, "SetComplex2.ini")

            SetComplex3_Reder.DataLoad(Global_value.Set_Control_Mix_Form, "SetComplex3.ini")

            SetComplex4_Reder.DataLoad(Global_value.Set_Control_Mix_Form, "SetComplex4.ini")

            Set_Time1_Reder.DataLoad(Global_value.Set_Control_Time_Form, "Set_Time1.ini")

            Set_Time2_Reder.DataLoad(Global_value.Set_Control_Time_Form, "Set_Time2.ini")

            AreaSet_Reder.DataLoad(Global_value.Set_Drive_Form, "AreaSet.ini")

            SetEtcLine_Reder.DataLoad(Global_value.Set_Drive_Form, "SetEtcLine.ini")

            ControlMode_Reder.DataLoad(Global_value.Set_Drive_Form, "ControlMode.ini")

            SenserSetting.File_Load()







            SmartPictureBox1.AddImageList(My.Resources.WaterPump_1)
            SmartPictureBox1.AddImageList(My.Resources.WaterPump_2)
            img_CyclePump.AddImageList(My.Resources.CyclePump_1)
            img_CyclePump.AddImageList(My.Resources.CyclePump_2)
            img_SupplyPump.AddImageList(My.Resources.SupplyPump_1)
            img_SupplyPump.AddImageList(My.Resources.SupplyPump_2)

            img_agitator.AddImageList(My.Resources.img_agitator_off)
            img_agitator.AddImageList(My.Resources.img_agitator_on1)
            img_agitator.AddImageList(My.Resources.img_agitator_on2)
            img_agitator.AddImageList(My.Resources.img_agitator_on3)
            img_agitator.AddImageList(My.Resources.img_agitator_on4)
        Catch ex As Exception

        End Try







    End Sub






    '데이터보기 화면 전환버튼 클릭
    Private Sub btn_ViewData_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_ViewData.Click
        PageMove(PageView.SensorGrapfView)
    End Sub

    '기본설정 화면 전환버튼 클릭
    Private Sub btn_Setting_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Setting.Click
        PageMove(PageView.SetMenu)
        'If radio_SetCom(0) = 1 Then
        '    Page_Event.DataSave(PageView.SetMenu)
        'End If
    End Sub

    '운전설정 화면 전환버튼 클릭
    Private Sub btn_DrivingSetting_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_DrivingSetting.Click
        PageMove(PageView.DriveMenu)
        'If radio_SetCom(0) = 1 Then
        '    Page_Event.DataSave(PageView.DriveMenu)
        'End If
    End Sub



    '센서정보화면 전환버튼 클릭
    Private Sub btn_SensorInfo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_SensorInfo.Click
        PageMove(PageView.MainMonitor)
    End Sub


    '화면끄기화면 전환버튼 클릭
    Private Sub btn_Off_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Off.Click

        If Me.SmartTimer2.IsStart = True Then Me.SmartTimer2.Stop()
        Me.SmartTimer2.TimeCount = 600
        Me.SmartTimer2.Start()
        Me.Timer2.Enabled = True
        pay_cont = 0

        passwordClickCheck = True

        'Application.Exit()
    End Sub


    Private Sub SmartMemory1_OnProgramMemoryAlarmEvent(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SmartMemory1.OnProgramMemoryAlarmEvent


        MsgBox("프로그램 메모리가 부족합니다")
        SmartX.SmartConfigs.ReBoot()

        'Me.SmartConfigs1.ReBoot()

    End Sub

    Private Sub frmmain_Closing(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles MyBase.Closing

        If Me.mscom0.IsOpen = True Then Me.mscom0.Close()
        If Me.mscom3.IsOpen = True Then Me.mscom3.Close()
        If SmartSerialPort1.IsOpen = True Then SmartSerialPort1.Close()
        '   Me.SmartPWM1.ReleasePWM()
        int_port(Me)
        SmartMemory1.StopProgramMemoryAlarm()
        Application.Exit()
    End Sub
    Private Sub frmMain_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Click
        PageMove(PageView.MainDrive)
        pay_cont = 0
    End Sub



    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick         '메인타이머
        Dim n As Integer = S0RB5


        curTime() '아님
        chk_adc() '아님
        chk_timer() '아님
        arm_v1(Me) ' 아님
        test_CHK() '아님
        dsp_main(Me) ' 아님
        chk_sw(Me)   '아님
        ' vpd_call(Me) '아님
        MoistureCalc() ' 아님


        Me.Timer1.Interval = 200

        GageMove(Me) ' 아님



        If DSP_CH = PageView.MainDrive Then
            Me.label_Time_D.Text = RealTime().ToString
        ElseIf DSP_CH = PageView.MainMonitor Then
            Global_value.Explanation_Form.label_Time_M.Text = RealTime().ToString
        ElseIf DSP_CH = PageView.SetComplex1 Then
            Global_value.Set_Control_Mix_Form.label_Time_D.Text = RealTime().ToString
        ElseIf DSP_CH = PageView.SetComplex2 Then
            '    Global_value.Set_Control_Mix_Form.label_Time_D_2.Text = RealTime().ToString
        ElseIf DSP_CH = PageView.SetComplex3 Then
            Global_value.Set_Control_Mix_Form.label_Time_D_4.Text = RealTime().ToString
        ElseIf DSP_CH = PageView.SetComplex4 Then
            Global_value.Set_Control_Mix_Form.label_Time_D_4_B.Text = RealTime().ToString
        ElseIf DSP_CH = PageView.SetTime1 Then
            Global_value.Set_Control_Time_Form.label_Time_D_2.Text = RealTime().ToString
        ElseIf DSP_CH = PageView.SetTime2 Then
            Global_value.Set_Control_Time_Form.label_Time_D_4.Text = RealTime().ToString
        ElseIf DSP_CH = PageView.SetSensorCorrection Then
            Global_value.Set_Config_Form.Senser_SensorCorrection_Setting()
        End If









    End Sub
    Sub test_CHK()  '
        If S0ST_BT1 = 1 Then
            test_bit1 = 0
            test_bit2 = 0
            test_bit3 = 0
        End If
    End Sub
    Private Sub Timer3_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer3.Tick
        Me.Timer3.Interval = 100
        chk_cont(Me)                        '##############################################################
        ' fuse_mu1()
    End Sub
    Private Sub SmartTimer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SmartTimer1.Tick
        wat_old = wat_old + 1
    End Sub
    Private Sub SmartTimer2_OnFinishTick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SmartTimer2.OnFinishTick
        Dim k As Integer


        If DSP_CH = PageView.MainDrive Or DSP_CH = PageView.MainMonitor Or DSP_CH = PageView.SetMenu Or DSP_CH = PageView.DriveMenu Then

            If S0ST_BT1 = 0 Then
                PageMove(PageView.SetFoilar)

            End If
        Else
            If S0ST_BT1 = 1 Then        '관수시작
                If Not DSP_CH = PageView.SetFoilar Then
                    PageMove(PageView.MainDrive)
                    'If cb_SetCom(0) = True And passwordClickCheck = True Then
                    '    Dim form As PassWord2 = New PassWord2
                    '    passwordForm2 = form
                    '    showForm = ShowMenu.password2
                    '    passwordForm2.ShowDialog()
                    '    passwordForm2.text_nowPassword.Text = ""
                    'End If
                End If

            End If
        End If
        If S0ST_BT1 = 0 Then        '관수시작
            '
            ST4_PT(1) = 0
        End If
        zone_bit(0) = 1
    End Sub




    'Private Sub mscom0_DataReceived(ByVal sender As System.Object, ByVal e As System.IO.Ports.SerialDataReceivedEventArgs) Handles mscom0.DataReceived
    '    ' mscom0_recv(Me)
    'End Sub

    'Private Sub mscom0_ErrorReceived(ByVal sender As System.Object, ByVal e As System.IO.Ports.SerialErrorReceivedEventArgs) Handles mscom0.ErrorReceived
    '    If Me.mscom0.IsOpen = True Then Me.mscom0.DiscardInBuffer()
    '    Me.mscom0.ReceivedBytesThreshold = 100
    'End Sub




    '' 예외 발생후 Time Out 발생 하고 발생 되는 이벤트
    Private Sub smartWatchDog1_OnTimeOutEvent(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SmartWatchDog1.OnTimeOutEvent
        '' 시스템을 다시 시작하기 전에 로그파일에 정보를 기록합니다.

        Try
            Dim LogStr As String = ""
            '' 기록할 로그내용.
            LogStr = "[" + DateTime.Now.ToString() + "]" + "처리 되지 않은 예외로 시스템 다시 시작함."
            '' 파일에 데이터 기록 합니다.
            ' int_port(Me)
        Catch exp As Exception
            exp.ToString()
        End Try
    End Sub


   

    Sub curTime()
        Dim i As Integer, ttr As Integer
        Dim w1() As String = {"요일", "월요일", "화요일", "수요일", "목요일", "금요일", "토요일", "일요일"}
        Dim h As String, wS As Integer = label_SetComplex1_Sun(1)

        Format(Now(), "M/d/yy")
        cur.year = String.Format("{0:D4}", Now.Year)
        cur.month = String.Format("{0:D2}", Now.Month)
        cur.day = String.Format("{0:D2}", Now.Day)
        cur.hour = String.Format("{0:D2}", Now.Hour)
        cur.min = String.Format("{0:D2}", Now.Minute)
        cur.sec = String.Format("{0:d2}", Now.Second)
        cur.yu = Now.DayOfWeek
        h = Format(Now(), "MMdd")

        i = Val(cur.yu)
        cur.yu1 = w1(i)
        yi_day = i

        hor1 = cur.hour & ":" & cur.min
        hor2 = Format(Val(cur.hour & cur.min), "0000")
        ttr = Val(Format(Val(cur.hour), "00"))


        If main_st = 0 Then Exit Sub '#############

        '   Try
        sun_1st = Format(DateAdd("n", 0, sunRize), "HHmm")
        sun_1ss = Format(DateAdd("n", -wS, sunSet), "HHmm")


        If ud_SetValve_agitator(0) <= ttr And ud_SetValve_agitator(1) > ttr And cb_SetValve(0) = False And Me.btn_Emergency.ButtonStatus = SmartX.SmartButton.BUTSTATUS.UP Then     '교반기작동시간조건
            mix_bit = 1
        Else
            mix_bit = 0
        End If



        If cur.min = "00" Or cur.min = "10" Or cur.min = "20" Or cur.min = "30" Or cur.min = "40" Or cur.min = "50" Then
            If sev_bit = 0 Then
                data_sev(Me)                '10분마다 자료저장
                sev_bit = 1
                If cur.min = "10" Then
                    sev_power(Me)
                End If
            End If
        Else
            sev_bit = 0
        End If


        If cur.min = "47" Then
            If sok_tcp_bit = 0 And sok_tcp_err = True Then
                Viewer_Connect2()
                sok_tcp_bit = 1
            End If

        Else
            sok_tcp_bit = 0
        End If

        If cur.hour = "00" And cur.min = "14" Then
            If radio_SetCom(0) = 1 And sok_tcp_err = True Then
                SmartX.SmartConfigs.ReBoot()
            End If
        End If


        If h = to_day Then

        Else

            If radio_SetCom(0) <> 1 Or SmartTCPClient1.IsConnect = False Then   '웰시스와 통신안할때
                sun()
            End If

            to_day = h
            label_Sunrise_D.Text = sunRize
            label_Sunset_D.Text = sunSet
            Global_value.Explanation_Form.label_Sunrise_M.Text = sunRize
            Global_value.Explanation_Form.label_Sunset_M.Text = sunSet

            Global_value.Set_Control_Mix_Form.label_Sunrise_D.Text = sunRize
            Global_value.Set_Control_Mix_Form.label_Sunset_D.Text = sunSet
            Global_value.Set_Control_Mix_Form.label_Sunrise_D_3.Text = sunRize
            Global_value.Set_Control_Mix_Form.label_Sunset_D_3.Text = sunSet

            Global_value.Set_Control_Time_Form.label_Sunrise_D_2.Text = sunRize
            Global_value.Set_Control_Time_Form.label_Sunset_D_2.Text = sunSet
            Global_value.Set_Control_Time_Form.label_Sunrise_D_4.Text = sunRize
            Global_value.Set_Control_Time_Form.label_Sunset_D_4.Text = sunSet

            If Global_value.Set_Control_Mix_Form.cb_sunStandard.Checked = True Then
                Global_value.Set_Control_Mix_Form.Area1_SunRise_ApplySetting(cb_SetComplex1_Sunrize_L, cb_SetComplex1_Sunset_L)
            End If
            Global_value.Set_Control_Time_Form.SunTimeInitSetting()
            Set_Time2_Setting.dataSave(Global_value.Set_Control_Time_Form)


            If cb_todayWatherStop = 1 Then
                cb_todayWatherStop = 0
                today_watherStopBit = 6
                sev_arm2(Me)
                today_watherStopBit = 0

            End If

            If radio_SetBase(10) = 1 Then
                If supplyInterval <> 0 Then

                    supplyInterval = supplyInterval - 1
                    supplyInterval_End = supplyInterval_End + 1
                    If supplyInterval = 0 Then
                        fewday_stop = False
                        supplyInterval_End = 0
                    Else
                        fewday_stop = True
                    End If

                    sev_arm2(Me)
                Else
                    fewday_stop = True
                    supplyInterval_End = supplyInterval_End + 1
                    supplyInterval = ud_SetBase(4) - 1
                    sev_arm2(Me)
                End If
            Else
                fewday_stop = False
                supplyInterval_End = 0
                supplyInterval = 0
            End If

            day_cnt = day_cnt + 1       '일간운전시 1일증가
            Explanation_Data_Change()
            If bootCheck = True Then
                SolarDataSave()
                Such_Grow()
            End If
            tms_ch1 = 0                 '1일 -1그룹진행횟수 초기화 
            tms_ch2 = 0                 '1일 -2그릅진행횟수 초기화 
            wat_all1 = 0
            wat_bs = 0              '일퇴수량리셋
            ilsa_day = 0            '일누적일사량리셋
            ilsa1_temp = 0          '복합누적일사리셋
            ilsa2_1_temp = 0
            ET_da(0) = 0 '제어용 누적 증산량
            S0CK1(3) = 0            '오늘운전중지
            rxdata_chk(1) = 1
            main_ebt = " 공급 대기중"
            soket_main_ebt = 0
            tms_on = 26      '시간제어 시간대
            Me.Stsd1.Stop()
            sev_power(Me)
            Arl_Count(6) = 0
            sok_ok_cnt = 0
            'dateCheck = Now.Date
            WatherTotalCount = 0


          
            bootCheck = True

        End If


        If dateCheck <> Now.Date And hor2 >= sun_1st Then
            ET_da(1) = 0
            TestCount = TestCount + 1
            dateCheck = Now.Date
        End If





        If S0ST_BT1 = 1 Then Return '관수시작

        If hor2 < 500 Or hor2 > 2200 Then     '야간에 백라이트오프
            If cur.sec = "02" Then
                If bak_bit = 1 Then
                    Me.SmartConfigs1.Display.BacklightControl(SmartX.CDisplay.OnOff.OFF)
                    bak_bit = 0
                End If
            End If
        Else
            If cur.sec = "03" Then
                If bak_bit = 0 Then
                    Me.SmartConfigs1.Display.BacklightControl(SmartX.CDisplay.OnOff.ON)
                    bak_bit = 1
                End If
            End If
        End If

        '   Catch ex As Exception

        '  End Try


    End Sub
    Sub fuse_mu1() '유량제어- 펄스  작동 정지작동


        Dim n As Integer

        n = gu_no

        If main_st = 0 Then Exit Sub

        If Me.S_GPIO_B.Data4 = False Then        ' 초기치 보다 작으면
            If up_bit = 0 Then

                SmartX.SmartTimer.StopWatch()
                u_cnt = SmartX.SmartTimer.StopWatchElapsedSecond '  SmartTimer1.StopWatchElapsedMicrosecond()
                SmartX.SmartTimer.StartWatch()
                u_cnt = 600 / Val(u_cnt)
                wat_old2 = Format(Val(u_cnt), "##0")

                up_bit = 1

                If radio_AreaSet_SupplyType = 1 Then       '시간공급
                    guon4_cnt = 0
                Else                    '유량공급
                    If Not guon4_cnt = 0 Then guon4_cnt = guon4_cnt - 10
                    If guon4_cnt < 10 Then guon4_cnt = 0 '
                End If

                Arl_Count(10) = 0
                If S0ST_BT1 = 0 Then Exit Sub
                wat_all = wat_all + 10
                wat_all1 = wat_all1 + 0.01        '일관수
                wat_all2 = wat_all2 + 0.01     '누적관수

                If gu_cnt = 2 Then          '공급중인가?
                    If radio_SetBase(5) = 0 Then
                        wat_mo(n) = wat_mo(n) + 1  '구역관수량
                    End If


                    wat_so = wat_so + 1                '회차당관수량
                    Arl_Count(7) = Arl_Count(7) + 1         '유량경보

                Else
                    If gu_cnt = 3 Then          '세척중중인가?
                        wat_bs = wat_bs + 1
                    End If

                End If
            End If
        Else
            up_bit = 0
        End If



    End Sub

    Sub fuse_mu2()                      '유량제어- 펄스  작동 정지작동
        Dim n As Integer

        n = gu_no

        If main_st = 0 Then Exit Sub





        test_up_bit_Count = test_up_bit_Count + 1


        If radio_AreaSet_SupplyType = 1 Then       '시간공급
            guon4_cnt = 0
        Else                    '유량공급
            If Not guon4_cnt = 0 Then guon4_cnt = guon4_cnt - 3.68
            If guon4_cnt < 2 Then guon4_cnt = 0 '
        End If

        Arl_Count(10) = 0
        If S0ST_BT1 = 0 Then Exit Sub
        wat_all = wat_all + 3.68


        If gu_cnt = 2 Then          '공급중인가?
            If radio_SetBase(5) = 0 Then
                wat_mo(n) = wat_mo(n) + 0.368  '구역관수량
            End If
            wat_so = wat_so + 0.368              '회차당관수량
            Arl_Count(7) = Arl_Count(7) + 0.368         '유량경보

        Else
            If gu_cnt = 3 Then          '세척중중인가?
                wat_bs = wat_bs + 1
            End If

        End If


        wat_all1 = wat_all1 + 0.00368        '일관수
        wat_all2 = wat_all2 + 0.00368     '누적관수

        If fu_cnt >= 5 Then '유량측정

            fu_cnt = 0
            SmartX.SmartTimer.StopWatch()
            u_cnt = SmartX.SmartTimer.StopWatchElapsedSecond()
            SmartX.SmartTimer.StartWatch()
            u_cnt = 1320 / Val(u_cnt)
            wat_old2 = Format(Val(u_cnt), "##0")

        Else
            fu_cnt = fu_cnt + 1
        End If





    End Sub

    Sub fuse_mu3()


        Dim n As Integer

        n = gu_no

        If main_st = 0 Then Exit Sub

        If Me.S_GPIO_F.Data6 = False Then        ' 초기치 보다 작으면

            If test_up_bit = 0 Then

                test_up_bit = 1

                test_up_bit_Count = test_up_bit_Count + 1

                'If fu_cnt >= 5 Then '유량측정
                '    fu_cnt = 0
                '    Me.SmartTimer1.StopWatch()
                '    u_cnt = SmartTimer1.StopWatchElapsedMicrosecond()
                '    Me.SmartTimer1.StartWatch()
                '    u_cnt = 1200 / Val(u_cnt)
                '    wat_old2 = Format(Val(u_cnt), "##0")
                'Else
                '    fu_cnt = fu_cnt + 1
                'End If

                If radio_AreaSet_SupplyType = 1 Then       '시간공급
                    guon4_cnt = 0
                Else                    '유량공급

                    If Not guon4_cnt = 0 Then guon4_cnt = guon4_cnt - 3.7 '3.68
                    If guon4_cnt < 2 Then guon4_cnt = 0 '
                End If

                Arl_Count(10) = 0
                If S0ST_BT1 = 0 Then Exit Sub

                wat_all = wat_all + 3.7  '3.68
                fluxCount += 1

                If gu_cnt = 2 Then          '공급중인가?
                    If radio_SetBase(5) = 0 Then
                        wat_mo(n) = wat_mo(n) + (3.7 * 0.1)  '0.368  '구역관수량
                    End If
                    ' wat_so = wat_so + 0.333 '0.368              '회차당관수량
                    '  Arl_Count(7) = Arl_Count(7) + 0.333 '0.368         '유량경보

                    wat_so = wat_so + (3.7 * 0.1)  '0.368 
                    Arl_Count(7) = Arl_Count(7) + (3.7 * 0.1) '0.368         '유량경보
                Else
                    If gu_cnt = 3 Then          '세척중중인가?
                        '   wat_bs = wat_bs + 0.333 ' 1
                        wat_bs = wat_bs + (3.7 * 0.1) ' 1
                    End If

                End If




                wat_all1 = wat_all1 + (3.7 * 0.001) '0.00368        '일관수
                wat_all2 = wat_all2 + (3.7 * 0.001) '0.00368     '누적관수


                If fu_cnt >= 5 Then '유량측정
                    fu_cnt = 0
                    SmartX.SmartTimer.StopWatch()
                    u_cnt = SmartX.SmartTimer.StopWatchElapsedSecond()
                    SmartX.SmartTimer.StartWatch()
                    u_cnt = 1200 / Val(u_cnt) '1320 / Val(u_cnt)
                    wat_old2 = Format(Val(u_cnt), "##0")
                Else
                    fu_cnt = fu_cnt + 1
                End If

            End If

        Else
            test_up_bit = 0
        End If




    End Sub





    '' SmartSound에 선택된 사운드 파일을 지정합니다.
    Sub sory_1()
        Try
            Me.Stsd1.PlayFilePath = "SD Card\\YWSH\\hy.wav"
            If Me.Stsd1.IsPlay = True Then Me.Stsd1.Stop()
            Me.Stsd1.Play()
        Catch exp As Exception
            exp.ToString()
        End Try
    End Sub

    '' SmartSound에 선택된 사운드 파일을 지정합니다.
    Sub sory_4()
        Try
            If Me.Stsd1.IsPlay = True Then Me.Stsd1.Stop()
        Catch exp As Exception
            exp.ToString()
        End Try
    End Sub




    Sub chk_timer() '시간체크
        Dim sunTime As Date = Convert.ToDateTime(SunsetTime)


        If Not Val(cur.sec) = tm_250ms Then '1초?
            tm_250ms = Val(cur.sec)
            If tms_on2 <> 4 Or tms_on_bit = 0 Then
                ilsa1_temp = ilsa1_temp + (temp_c(1) / 10000) '제어용누적일사량
            End If
            ilsa_day = ilsa_day + (temp_c(1) / 1000000)
            ET_da(0) = ET_da(0) + (vpd_da(1) / 600) '제어용누적증발량

            day_ET_da = (vpd_da(1) / 600)
            ET_da(1) = ET_da(1) + day_ET_da  '일누적증발량

            If tms_on2_1 <> 4 Or tms_on2_bit = 0 Then
                ilsa2_1_temp = ilsa2_1_temp + (temp_c(1) / 10000) '2지역제어용누적일사량
            End If

            'If radio_SetComplex1 = "0" Then  '일사량
            '    ilsa1_temp = ilsa1_temp + (temp_c(1) / 10000) '제어용누적일사량
            'Else
            '    ilsa1_temp = ET_da(0)
            'End If

            '   



            If timeCount <> 0 Then
                timeCount = timeCount - 1
            End If


            If cur.sec = "10" Or cur.sec = "40" Then '1초?
                wat_old3 = wat_all * 2
                wat_all = 0
            End If

            temer_1s(Me)
            temer_mu1(Me)                   '수동1회작동
            chk_cnv(Me)                       '제어시간대구하기



            If cb_SetBase(0) = True Or cb_SetBase(1) = True Or cb_SetBase(2) = True And radio_SetBase(12) = 0 Then
                tx_out()                      '외부센서송신
            End If




            If Me.S_GPIO_E.Data7 = False Then
                Me.S_GPIO_E.Data7 = True
            Else
                Me.S_GPIO_E.Data7 = False
            End If

            If Not Arl_Count(5) = 0 Then Arl_Count(5) = Arl_Count(5) - 1 '경보초기화카운터
            If rx_ert >= 40 Then             '수신없음
                temer_2m()
                rx_ert = 0
            Else
                rx_ert = rx_ert + 1
            End If

            If radio_SetCom(0) = 1 Then
                'If sok_err_cnt > 20 And sok_reconnectCheck = False Then 'And S0ST_BT1 = 0 
                If sok_err_cnt > 20 Then
                    'AsyncSocket.Close()
                    'bb()
                    'If Client_V.Client.Connected = True Then
                    '    Client_V.Close()
                    'End If

                    If SmartTCPClient1.IsConnect = True Then
                        SmartTCPClient1.Close()
                    End If


                    Viewer_Connect2()
                    sok_err_cnt = 0
                Else
                    If sok_err_cnt > 3600 Then
                        sok_err_cnt = 1
                    Else
                        sok_err_cnt = sok_err_cnt + 1
                    End If
                End If
            End If
        End If

        If cur.sec = "00" Then
            CheckData_Save(Me)  '[phg] 180126  추가 확인필요
            If radio_SetCom(0) = 0 Or radio_SetCom(0) = 2 Then         '서버사용
                If sok_err = 1 Then
                    AsyncSocket.Close()
                    bb()
                    sok_err = 0
                Else
                    code = "UR"
                    cc_send("#99")
                End If
                'ElseIf radio_SetCom(0) = 1 Then
                '    If sok_err2 = 1 Then
                '        If AsyncSocket.isConnected = True Then AsyncSocket.Close()
                '        bb()
                '        sok_err2 = 0
                '    Else
                '        code = "UR"
                '        cc_send()
                '    End If
                'End If
            End If
        End If

    End Sub





    Private Sub btn_Emergency_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Emergency.Click
        Dim k As Integer, n As Integer

        If main_st = 0 Then Exit Sub '#############

        If Me.btn_Emergency.ButtonStatus = SmartX.SmartButton.BUTSTATUS.DOWN Then
            If S0ST_BT1 = 1 Then
                wt_end()            '====저장     
                S0ST_BT1 = 0
                S0ST_BT2 = 0
                ilsa1_temp = 0
                ilsa2_1_temp = 0
                ET_da(0) = 0
            End If
            zone = 0

            er_bit = 1
            gu_no = 0
            gu_cnt = 0
            guon1_cnt = 0
            guon4_cnt = 0
            S0ST_BT = 0
            For k = 0 To 24             '구역밸브
                ST4_PT(k) = 0
            Next k
            ST4_PT(26) = 0
            gu_vbit = 0
            Arl_on(4) = 0
            sev_arm(Me)

        Else
            main_ebt = " 공급 대기중"
            soket_main_ebt = 0
            guon2_cnt = 2 ' [phg] 복합제어 최소 기본대기
            guon3_cnt = 120
            guon2_1_cnt = 2
            guon3_1_cnt = 120
            ST4_PT(2) = 0
            vb_bit = 1
            onlyWather1 = False
            onlyWather2 = False
            gu_no = 0
            Me.img_AreaPort.Visible = False                '~~~~~~
            If Arl_on(0) Or Arl_on(1) Or Arl_on(2) Or Arl_on(3) = 1 Or Arl_on(6) = 1 Or Arl_on(12) = 1 Then
                ' If Arl_on(0) Or Arl_on(1) Or Arl_on(2) Or Arl_on(3) = 1 Or Arl_on(12) = 1 Then
                Arl_Count(6) = 0
                Arl_Count(5) = 0
                Arl_on(0) = 0
                Arl_on(1) = 0
                Arl_on(2) = 0
                Arl_on(3) = 0
                Arl_on(12) = 0
                Arl_on(5) = 0
                Arl_on(6) = 0
                ST4_PT(25) = 0
            End If
            Arl_on(4) = 0
            er_bit = 4
            sev_arm(Me)         '~~~~
            er_bit = 0

            If Me.btn_Pause.ButtonStatus = SmartX.SmartButton.BUTSTATUS.DOWN Then
                Me.btn_Pause.ButtonUp()
                S0ST_BT = 0
            End If
        End If

    End Sub


    Private Sub btn_Pause_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Pause.Click
        If S0ST_BT1 = 1 Then
            If Me.btn_Pause.ButtonStatus = SmartX.SmartButton.BUTSTATUS.DOWN Then
                S0ST_BT = 1
                er_bit = 2
                sev_arm(Me)
                er_bit = 0
                ' S0SB3_0.Text = "정지 해제"
            Else
                S0ST_BT = 0
                er_bit = 7
                sev_arm(Me)
                er_bit = 0

                '  S0SB3_0.Text = "일시정지/해제"
            End If
        Else
            If Me.btn_Pause.ButtonStatus = SmartX.SmartButton.BUTSTATUS.DOWN Then
                Me.btn_Pause.ButtonUp()
                S0ST_BT = 0
            End If
        End If
        rx_on = 0   '통신작동
    End Sub

    Private Sub label_Time_D_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_Time_D.Click
        SmartConfigs1.ControlPanel.DateTimeSettings()          '날자시간조정
    End Sub

    Private Sub label_Version_D_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SmartLabel1.Click
        SmartMemory1.MemoryStatusInformationShow(SmartX.SmartMemory.VIEWPOSITION.BOTTOMRIGHT) 'MemoryStatusInfomationShow(SmartX.SmartMemory.VIEWPOSITION.BOTTOMRIGHT)
    End Sub








    Private Sub label_Sunrise_D_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_Sunrise_D.Click
        If SmartLabel3.Visible = False Then
            SmartLabel1.Visible = True
            SmartLabel2.Visible = True
            SmartLabel3.Visible = True
            SmartLabel4.Visible = True
            SmartLabel4.Visible = True
            SmartLabel5.Visible = True
            SmartLabel6.Visible = True
            SmartLabel7.Visible = True
            label_exEC.Visible = True
        Else
            SmartLabel1.Visible = False
            SmartLabel2.Visible = False
            SmartLabel3.Visible = False
            SmartLabel4.Visible = False
            SmartLabel4.Visible = False
            SmartLabel5.Visible = False
            SmartLabel6.Visible = False
            SmartLabel7.Visible = False
            label_exEC.Visible = False
        End If

    End Sub


    Private Sub Timer2_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer2.Tick

        fuse_mu1()

        fuse_mu3()



        ' Timer2.Enabled
        'If gu_cnt = 2 Then          '공급중인가?
        '    fuse_mu2()
        'Else
        'End If

    End Sub

    Private Sub mscom3_DataReceived(ByVal sender As System.Object, ByVal e As System.IO.Ports.SerialDataReceivedEventArgs) Handles mscom3.DataReceived

        rs485_recv(Me)

    End Sub

    Private Sub mscom3_ErrorReceived(ByVal sender As System.Object, ByVal e As System.IO.Ports.SerialErrorReceivedEventArgs) Handles mscom3.ErrorReceived
        If Me.mscom3.IsOpen = True Then Me.mscom3.DiscardInBuffer()
    End Sub



    Private Sub Timer4_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer4.Tick

        If firstCount = 0 Then
            Set_ConfigEvent.DataSave(Global_value.Set_Config_Form, "#ALL")
        ElseIf firstCount = 1 Then
            Set_Value_Event.DataSave(Global_value.Set_Config_Form, "#ALL")
        ElseIf firstCount = 2 Then
            Set_Alert_Event.DataSave(Global_value.Set_Config_Form, "#ALL")
        ElseIf firstCount = 3 Then
            Set_SensorCorrection_Event.DataSave(Global_value.Set_Config_Form, "#ALL")
        ElseIf firstCount = 4 Then
            Set_Com_Event.DataSave(Global_value.Set_Config_Form, "#ALL")
        ElseIf firstCount = 5 Then
            Set_Drive_Event.DataSave(Global_value.Set_Drive_Form, "#ALL")
        ElseIf firstCount = 6 Then
            AreaSet_Event.DataSave(Global_value.Set_Drive_Form, "#ALL")
        ElseIf firstCount = 7 Then
            ControlMode_Event.DataSave(Global_value.Set_Drive_Form, "#ALL")
        ElseIf firstCount = 8 Then
            Set_EtcLine_Event.DataSave(Global_value.Set_Drive_Form, "#ALL")
        ElseIf firstCount = 9 Then
            SetComplex1_Event.DataSave(Global_value.Set_Control_Mix_Form, "#ALL")
        ElseIf firstCount = 10 Then
            SetComplex2_Event.DataSave(Global_value.Set_Control_Mix_Form, "#ALL")
        ElseIf firstCount = 11 Then
            SetComplex3_Event.DataSave(Global_value.Set_Control_Mix_Form, "#ALL")
        ElseIf firstCount = 12 Then
            SetComplex4_Event.DataSave(Global_value.Set_Control_Mix_Form, "#ALL")
        ElseIf firstCount = 13 Then
            Set_Time1_Event.DataSave(Global_value.Set_Control_Time_Form, "#ALL")
        ElseIf firstCount = 14 Then
            Set_Time2_Event.DataSave(Global_value.Set_Control_Time_Form, "#ALL")
        ElseIf firstCount = 15 Then
            Timer4.Enabled = False
            firstCount = -1
        End If




        firstCount = firstCount + 1









    End Sub

 

    Private Sub SmartSerialPort1_OnPortError_1(ByVal eErrorState As System.IO.Ports.SerialError) Handles SmartSerialPort1.OnPortError

    End Sub

    Private Sub SmartSerialPort1_OnReadQueueEvent_1() Handles SmartSerialPort1.OnReadQueueEvent
        '초기값을 Empty로 설정

        Dim eStatus As SmartX.SmartSerialPort.FRAMEDATAREADSTATUS = SmartX.SmartSerialPort.FRAMEDATAREADSTATUS.EMPTY
        Dim bReadByte As Byte() '수신데이터를 저장할 바이트배열

        '수신데이터를 바이트배열에 저장하고 상태를 체크
        eStatus = SmartSerialPort1.ReadQueue(bReadByte)

        '수신받은 데이터를 메서드에서 처리
        RecvData3(eStatus, bReadByte, False)
    End Sub

    Private Sub RecvData3(ByVal eStatus As SmartX.SmartSerialPort.FRAMEDATAREADSTATUS, ByVal bReadData As Byte(), ByVal bRecvDebug As Boolean)

        '정상인 경우
        Dim strRead As String = ""  'ListBox에 항목을 추가하기 위한 String 변수

        Try


            RcvData = System.Text.Encoding.ASCII.GetString(bReadData, 0, bReadData.Length).Replace(vbCrLf.ToString(), "")
            RcvData = RcvData.Replace(vbLf.ToString(), "")
            Receive_Data2(RcvData)

        Catch __unusedException1__ As Exception
            '수신받은 데이터가 잘못된 경우를 체크
            SmartX.SmartMessageBox.Show("수신받은 데이터가 올바르지 않습니다!!!")
            Return
        End Try


        'ListBox에 항목 추가
        'Receive_Data2(strRead)
    End Sub


    Private Sub label_Version_D_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_Version_D.Click
        SmartMemory1.MemoryStatusInformationShow(SmartX.SmartMemory.VIEWPOSITION.BOTTOMLEFT)
    End Sub

    Private Sub SmartTimer3_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SmartTimer3.Tick, SmartTimer3.OnFinishTick
        '    Dim t As String = my_id
        Try
            'If SmartTCPClient1.IsConnect = True Then
            code = "SQ"
            Viewer_send("#99")
            '   End If
        Catch ex As Exception
            ' textTset8 = ex.ToString
        End Try
    End Sub


    Private Sub SmartTCPClient1_OnConnected(ByVal bConnected As System.Boolean) Handles SmartTCPClient1.OnConnected
        'sok_reconnectCheck = True


        If bConnected = False Then
            If sok_err_cnt2 > 20 Then
                sok_tcp_err = True
                Return
            End If

            Viewer_Connect2()
            s_data = "불량"
            ' testtest = testtest + 1
            sun()

            label_Sunrise_D.Text = sunRize
            label_Sunset_D.Text = sunSet
            Global_value.Explanation_Form.label_Sunrise_M.Text = sunRize
            Global_value.Explanation_Form.label_Sunset_M.Text = sunSet


            Global_value.Set_Control_Mix_Form.label_Sunrise_D.Text = sunRize
            Global_value.Set_Control_Mix_Form.label_Sunset_D.Text = sunSet
            Global_value.Set_Control_Mix_Form.label_Sunrise_D_3.Text = sunRize
            Global_value.Set_Control_Mix_Form.label_Sunset_D_3.Text = sunSet
            Global_value.Set_Control_Mix_Form.label_Sunrise_D_3_B.Text = sunRize
            Global_value.Set_Control_Mix_Form.label_Sunset_D_3_B.Text = sunSet

            Global_value.Set_Control_Time_Form.label_Sunrise_D_2.Text = sunRize
            Global_value.Set_Control_Time_Form.label_Sunset_D_2.Text = sunSet
            Global_value.Set_Control_Time_Form.label_Sunrise_D_4.Text = sunRize
            Global_value.Set_Control_Time_Form.label_Sunset_D_4.Text = sunSet

         


            sok_err_cnt2 = sok_err_cnt2 + 1

        Else
            s_data = "양호"
            sok_err_cnt = 0
            sok_err_cnt2 = 0
            sok_reconnectCheck = False
            sok_tcp_err = False
            ' testtest = 99
        End If
    End Sub

    Private Sub SmartTCPClient1_OnReceiveHandler(ByVal datas() As System.Byte) Handles SmartTCPClient1.OnReceiveHandler
        If datas.Length <> 0 Then
            Dim strReceiveData As String = SmartX.SmartTCPClient.ConvertAsciiByteToString(datas)

            Viewer_Receive(strReceiveData)
        End If
    End Sub

    Private Sub mqtt_display_Tick_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mqtt_display.Tick
        If sendData = 48 Then  '정지
            StopEvent(Me)

        ElseIf sendData = 49 Then '1회수동공급
            If radio_ControlMode(0) = 2 Then
                Supply_manual()
            Else
                Supply_Auto()
            End If
        ElseIf sendData = 51 Then '오늘공급중지

            Set_Drive_Form.cb_todayWatherStopSetting.Checked = True
            cb_todayWatherStop = 1
            sev_power(Me)
            today_watherStopBit = 5
            sev_arm2(Me)

        ElseIf sendData = 52 Then '오늘공급중지 해제
            Set_Drive_Form.cb_todayWatherStopSetting.Checked = False
            cb_todayWatherStop = 0
            sev_power(Me)
            main_ebt = "공급 대기중"
            soket_main_ebt = 0
            today_watherStopBit = 6
            sev_arm2(Me)
            today_watherStopBit = 0

        ElseIf sendData = 29 Then '리셋
            SmartX.SmartConfigs.ReBoot()

        End If

        slaveUIBit = False
        mqtt_display.Enabled = False
    End Sub


End Class

