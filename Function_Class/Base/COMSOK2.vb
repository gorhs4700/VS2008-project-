Module COMSOK2
    Public Sub mu_start2()     '수동1회작동버튼
        Dim n As Integer


        Try
            If main_st = 0 Then Exit Sub '#############

            If Arl_on(0) Or Arl_on(1) Or Arl_on(2) Or Arl_on(3) = 1 Or Arl_on(6) = 1 Then Return

            If S0ST_BT1 = 1 Then Return '|||
            S0ST_BT1 = 1

            If MODULE1.cb_SetBaseAreaControl = False Then
                S0ST_BT2 = 0
            Else
                S0ST_BT2 = 3
            End If
            gu_no = 0

            '   ControlMode_Setting.dataSave(Me)


            Dim count_min As Integer
            Dim count_max As Integer

            If tms_on2 = 4 Then n = 0
            If Not tms_on2 = 0 Then n = tms_on2 - 1

            Select Case radio_ControlMode(0)            '운전방식
                Case 0  '"  복합제어"
                    If tms_on2 >= 26 Then tms_on2 = 0

                    If n = 0 Then
                        count_min = label_SetComplex1_time1(3)
                        count_max = label_SetComplex1_time1(4)
                    ElseIf n = 1 Then
                        count_min = label_SetComplex1_time2(3)
                        count_max = label_SetComplex1_time2(4)
                    Else
                        count_min = label_SetComplex2_time1(3)
                        count_max = label_SetComplex2_time1(4)

                    End If

                    guon2_cnt = count_min ' [phg] 복합제어 최소 기본대기
                    guon3_cnt = count_max
                    guon2_1_cnt = label_SetComplex2_time1(3) ' 최소시간
                    guon3_1_cnt = label_SetComplex2_time1(4) '최대시간

                Case 1  '"  시간제어"

                    If tms_on >= 26 Then tms_on = 0
                    If radio_ControlMode(1) = 1 Then                    '일정간격 공급

                        guon5_cnt = label_Set_Time_SupplyMeter_SupplyTime     ')))) 공급간격
                        guon5_1_cnt = label_Set_Time_SupplyMeter_SupplyTime     ')))) 공급간격
                    Else
                        guon5_cnt = 5
                        guon5_1_cnt = 5
                    End If
                Case 2
                    If Global_value.Set_Drive_Form.cb_supply_mix.Checked = True Then
                        If MODULE1.cb_SetBaseAreaControl = False Then
                            guon2_cnt = label_SetComplex1_time1(3)
                            guon3_cnt = label_SetComplex1_time1(4)
                            guon2_1_cnt = 0
                            guon3_1_cnt = 0
                        Else
                            guon2_cnt = label_SetComplex1_time1(3)
                            guon2_1_cnt = label_SetComplex2_time1(3)
                            guon3_cnt = label_SetComplex1_time1(4)
                            guon3_1_cnt = label_SetComplex2_time1(4)
                        End If
                    End If

                    If Not tms_on2 = 0 Then n = tms_on2 - 1
                    If tms_on2 = 4 Then n = 0
                    PageMove(PageView.MainDrive)
                    If radio_SetCom(0) = 1 Then
                        Page_Event.DataSave(PageView.MainDrive)
                    End If
                    Main.Timer2.Enabled = True

            End Select







            ilsa1_temp = 0
            ilsa2_1_temp = 0
            ET_da(0) = 0
            tms_per = 100
            'tms_per1 = 100
            'tms_per2 = 100

            selfSupply = 1


            PageMove(PageView.MainDrive)
            If radio_SetCom(0) = 1 Then
                Page_Event.DataSave(PageView.MainDrive)
            End If
            Main.Timer2.Enabled = True
        Catch exp As Exception
            MsgBox(exp.ToString())

        End Try

    End Sub


    Public Sub mu_stop()     '수동1회작동버튼
        Try
            Dim k As Integer
            'textTset5 = "들어옴/" + main_st.ToString

            If main_st = 0 Then Exit Sub '#############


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
            ' Arl_on(4) = 0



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
            Main.img_AreaPort.Visible = False                '~~~~~~
            'If Arl_on(0) Or Arl_on(1) Or Arl_on(2) Or Arl_on(3) = 1 Or Arl_on(6) = 1 Or Arl_on(12) = 1 Then
            '    ' If Arl_on(0) Or Arl_on(1) Or Arl_on(2) Or Arl_on(3) = 1 Or Arl_on(12) = 1 Then
            '    Arl_Count(6) = 0
            '    Arl_Count(5) = 0
            '    Arl_on(0) = 0
            '    Arl_on(1) = 0
            '    Arl_on(2) = 0
            '    Arl_on(3) = 0
            '    Arl_on(12) = 0
            '    Arl_on(5) = 0
            '    Arl_on(6) = 0
            '    ST4_PT(25) = 0
            'End If
            Arl_on(4) = 0
            'er_bit = 4
            'sev_arm(Me)         '~~~~
            er_bit = 0

            
            S0ST_BT = 0
            
        Catch ex As Exception

        End Try
    End Sub


    Sub Viewer_Connect2()
        Try
            Dim pingResultInfo As SmartX.CIPSetting.PINGRESULTINFO
            pingResultInfo = New SmartX.CIPSetting.PINGRESULTINFO()

            If radio_SetCom(0) = 1 Or radio_SetCom(0) = 2 Then


                If (Main.SmartConfigs1.IPSettings.PingIP(deviceServerIP, pingResultInfo) = True) Then

                    Main.SmartTCPClient1.SetBlocking(SmartX.SmartTCPClient.CALLBACKTYPE.Async, SmartX.SmartTCPClient.CALLBACKTYPE.Async, SmartX.SmartTCPClient.CALLBACKTYPE.Sync)
                    Main.SmartTCPClient1.ServerIPAddress = deviceServerIP
                    Main.SmartTCPClient1.MaxReceiveBufferSize = 1024
                    Main.SmartTCPClient1.Port = 9000
                    Main.SmartTCPClient1.ReceiveTimeout = 2000

                    '  If Main.SmartTCPClient1.IsConnect = False Then

                    Main.SmartTCPClient1.Connect(1000)
                    ' End If


                    ' s_data = "양호"
                    'sok_err2 = 0

                    'Else
                    '    s_data = "불량"
                    '    sok_err2 = 1

                    'End If
                Else
                    s_data = "불량2"
                End If


            End If
        Catch ex As Exception
            s_data = "불량2"

        End Try


    End Sub



    Public Sub Viewer_Receive(ByVal sMsg As String)
        '  textTset5 = "테스트3"
        Dim x(2) As String
        Application.DoEvents()
        ' 메시지 변환용
        '   textTset4 = sMsg

        'Viewer_send(sMsg)
        'Return
        Dim args() As String = sMsg.Split(",")


        'textTset5 = "들어옴/" + testCount11.ToString()
        'textTset5 = sMsg

        Try
            '    textTset5 = "테스트4#" + sMsg


            code = args(0)
            x(2) = args(1)
            x(0) = args(2)
            'If args.Length > 3 Then
            '    SVC_ID = args(3)
            'Else
            '    SVC_ID = ""
            'End If


            '  testCount11 = testCount11 + 1



            sok_err_cnt = 0
            ' If x(0) = "X" + my_id Then
            Select Case code

                Case "#SS"
                    viewerBit = True
                    Main.SmartTimer3.Start()
                Case "#SQ"           '조회

                    code = "SR"
                    '  sok_err_cnt = 0
                    sok_ok_cnt = sok_ok_cnt + 1
                    If ct_ch = 12 Then
                        wda_rx(0) = 0
                    End If


                    'If SVC_ID = "" Then
                    '    Return
                    'End If

                    Viewer_send("#99")

                Case "#QQ"
                    StopBtnEvent(x(2))
                Case "#Q1"
                    PausetnEvent(x(2))
                Case "#B1"
                    If x(2) = "0" Then
                        Set_ConfigEvent.DataLoad(Global_value.Set_Config_Form, args)
                    ElseIf x(2) = "1" Then
                        Set_ConfigEvent.DataSave(Global_value.Set_Config_Form, "#SR")
                    End If
                Case "#B2"
                    If x(2) = "0" Then
                        Set_Value_Event.DataLoad(Global_value.Set_Config_Form, args)
                    ElseIf x(2) = "1" Then
                        Set_Value_Event.DataSave(Global_value.Set_Config_Form, "#SR")
                    End If
                Case "#B3"
                    If x(2) = "0" Then
                        Set_Alert_Event.DataLoad(Global_value.Set_Config_Form, args)
                    ElseIf x(2) = "1" Then
                        Set_Alert_Event.DataSave(Global_value.Set_Config_Form, "#SR")
                    End If
                Case "#B4"
                    If x(2) = "0" Then
                        Set_SensorCorrection_Event.DataLoad(Global_value.Set_Config_Form, args)
                    ElseIf x(2) = "1" Then
                        Set_SensorCorrection_Event.DataSave(Global_value.Set_Config_Form, "#SR")
                    End If
                Case "#B5"
                    If x(2) = "0" Then
                        Set_Com_Event.DataLoad(Global_value.Set_Config_Form, args)
                    ElseIf x(2) = "1" Then
                        Set_Com_Event.DataSave(Global_value.Set_Config_Form, "#SR")
                    End If
                Case "#D0"
                    If x(2) = "0" Then
                        Set_Drive_Event.DataLoad(Global_value.Set_Drive_Form, args)
                    ElseIf x(2) = "1" Then
                        Set_Drive_Event.DataSave(Global_value.Set_Drive_Form, "#SR")
                    End If
                Case "#D1"
                    If x(2) = "0" Then
                        AreaSet_Event.DataLoad(Global_value.Set_Drive_Form, args)
                    ElseIf x(2) = "1" Then
                        AreaSet_Event.DataSave(Global_value.Set_Drive_Form, "#SR")
                    End If
                Case "#D2"
                    If x(2) = "0" Then
                        ControlMode_Event.DataLoad(Global_value.Set_Drive_Form, args)
                    ElseIf x(2) = "1" Then

                        ControlMode_Event.DataSave(Global_value.Set_Drive_Form, "#SR")
                    ElseIf x(2) = "2" Then
                        ControlMode_Event.DataLoad(Global_value.Set_Drive_Form, args)
                        ControlMode_Event.Supply_Count1_Mix(Global_value.Set_Drive_Form)
                    ElseIf x(2) = "3" Then
                        ControlMode_Event.DataLoad(Global_value.Set_Drive_Form, args)
                        ControlMode_Event.Supply_Count1_Self(Global_value.Set_Drive_Form)
                    End If
                Case "#D3"
                    If x(2) = "0" Then
                        Set_EtcLine_Event.DataLoad(Global_value.Set_Drive_Form, args)
                    ElseIf x(2) = "1" Then
                        Set_EtcLine_Event.DataSave(Global_value.Set_Drive_Form, "#SR")
                    End If
                Case "#M1"
                    If x(2) = "0" Then
                        SetComplex1_Event.DataLoad(Global_value.Set_Control_Mix_Form, args)
                    ElseIf x(2) = "1" Then
                        SetComplex1_Event.DataSave(Global_value.Set_Control_Mix_Form, "#SR")
                    End If
                Case "#M2"
                    If x(2) = "0" Then
                        SetComplex2_Event.DataLoad(Global_value.Set_Control_Mix_Form, args)
                    ElseIf x(2) = "1" Then
                        SetComplex2_Event.DataSave(Global_value.Set_Control_Mix_Form, "#SR")
                    End If
                Case "#M3"
                    If x(2) = "0" Then
                        SetComplex3_Event.DataLoad(Global_value.Set_Control_Mix_Form, args)
                    ElseIf x(2) = "1" Then
                        SetComplex3_Event.DataSave(Global_value.Set_Control_Mix_Form, "#SR")
                    End If
                Case "#T1"
                    If x(2) = "0" Then
                        Set_Time1_Event.DataLoad(Global_value.Set_Control_Time_Form, args)
                    ElseIf x(2) = "1" Then
                        Set_Time1_Event.DataSave(Global_value.Set_Control_Time_Form, "#SR")
                    End If
                Case "#T2"
                    If x(2) = "0" Then
                        Set_Time2_Event.DataLoad(Global_value.Set_Control_Time_Form, args)
                    ElseIf x(2) = "1" Then
                        Set_Time2_Event.DataSave(Global_value.Set_Control_Time_Form, "#SR")
                    End If
                Case "#All"
                    'If x(2) = "1" Then
                    Main.Timer4.Enabled = True
                    'End If
                    ' Case "#Page"
                    ' Dim k As Integer, n As Integer

                    ' Page_Event.DataLoad(args)
                    'If main_st = 0 Then Exit Sub '#############
                Case "#RO"
                    sok_err_cnt = 0
                    sok_ok_cnt = sok_ok_cnt + 1
                Case "#WR"
                    wda_rx(0) = 0
                Case "#WB"
                    If x(2) = "0" Then
                        WB_Event.DataLoad(args)
                    End If
                Case "#WM1"
                    WM_A_Event.DataLoad(Global_value.Set_Control_Mix_Form, args)
                Case "#WM2"
                    WM_B_Event.DataLoad(Global_value.Set_Control_Mix_Form, args)
                Case "#WT"
                    WT_Event.DataLoad(Global_value.Set_Control_Time_Form, args)
                Case "#SUN"

                    sunRize = args(4)
                    sunSet = args(5)

                    Main.label_Sunrise_D.Text = sunRize
                    Main.label_Sunset_D.Text = sunSet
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
                Case "#PM1"
                    Dim timeZoneA As Integer = Convert.ToInt32(args(4))
                    Dim timeZoneB As Integer = Convert.ToInt32(args(5))
                    Dim playBit As Integer = Convert.ToInt32(args(6))
                    Global_value.Set_Drive_Form.OutSingle_Play(timeZoneA, timeZoneB, playBit)
            End Select
            '  End If

        Catch exp As Exception
            exp.ToString()
            textTset5 = "버그발생"

        End Try

    End Sub


    Public Sub Viewer_send(ByVal sMsg As String)

        Dim s_msg As String

        Main.SmartTimer3.Stop()

        Try
            'Main.SmartTCPClient1.SetBlocking(False)
            If sMsg = "#99" Then
                tx_set()
                s_msg = stx_Data

                Viewer_SendToServer2(s_msg)

            Else
                s_msg = sMsg

                Viewer_SendToServer2(s_msg)

            End If






        Catch exp As Exception
            exp.ToString()
            MsgBox(exp.ToString)
        End Try

    End Sub



    Public Sub Viewer_SendToServer2(ByVal Data As String)

        ' Try

        If Main.SmartTCPClient1.IsConnect = False Then
            'SmartX.SmartMessageBox.Show("서버와 연결이 되지 않았습니다!")
            'labelClientStatus.Text = "Wait For Connect"
            viewerBit = False
            Main.SmartTCPClient1.Close()
            Return
        End If

        Main.SmartTCPClient1.SetBlocking(SmartX.SmartTCPClient.CALLBACKTYPE.Async, SmartX.SmartTCPClient.CALLBACKTYPE.Async, SmartX.SmartTCPClient.CALLBACKTYPE.Sync)
        ' 입력한 데이터가 없는 경우 실행 취소


        ' 데이터 전송 메서드 성공 여부를 저장할 변수
        Dim bIsSent As Boolean = False


        bIsSent = Main.SmartTCPClient1.SendStringASCII(Data)



        If bIsSent = False Then
            Main.SmartTCPClient1.Close()
            viewerBit = False
            Return
        End If

        sok_err_cnt = 0
        sok_ok_cnt = sok_ok_cnt + 1
        ' viewerBit가 True인  경우 재전송
        If viewerBit = True Then
            Main.SmartTimer3.Start()
        End If






        'Catch ex As Exception

        'End Try

    End Sub


End Module
