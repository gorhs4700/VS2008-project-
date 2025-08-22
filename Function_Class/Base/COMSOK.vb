Imports DataComm
Imports System.Net
Imports System.Text



Public Module COMSOK
    Public AsyncSocket As AsyncSocketClient
    Public Crc As CRC16

    Public Sub bb()
        Try

            '' 끊고


            '' ip 찾고

            Dim pingResultInfo As SmartX.CIPSetting.PINGRESULTINFO
            pingResultInfo = New SmartX.CIPSetting.PINGRESULTINFO()
            s_data = "불량"

            If radio_SetCom(0) = 0 Then         ' 팜시스연결하기
                If (Main.SmartConfigs1.IPSettings.PingIP("222.231.10.77", pingResultInfo) = True) Then
                    'If (Main.SmartConfigs1.IPSettings.PingIP("183.98.12.201", pingResultInfo) = True) Then
                    Dim bRet As Boolean = False
                    bRet = AsyncSocket.Connect("farmsys.kr", "9000")
                    'bRet = AsyncSocket.Connect("183.98.12.201", 9000)
                    If bRet = True Then
                        s_data = "양호"
                    Else
                        s_data = "불량"
                    End If
                Else
                    s_data = "불량2"
                End If

                'If (Main.SmartConfigs1.IPSettings.PingIP("183.98.12.201", pingResultInfo) = True) Then

                '    Dim bRet As Boolean = False
                '    bRet = AsyncSocket.Connect("183.98.12.201", "9000")
                '    If bRet = True Then
                '        s_data = "양호"

                '    Else
                '        s_data = "불량"
                '    End If
                'Else
                '    s_data = "불량2"
                'End If
                'If (Main.SmartConfigs1.IPSettings.PingIP("192.168.0.2", pingResultInfo) = True) Then

                '    Dim bRet As Boolean = False
                '    bRet = AsyncSocket.Connect("192.168.0.2", "9900")
                '    If bRet = True Then
                '        s_data = "양호"

                '    Else
                '        s_data = "불량"
                '    End If
                'Else

                'End If

                'ElseIf radio_SetCom(0) = 1 Then

                '    If (Main.SmartConfigs1.IPSettings.PingIP(deviceServerIP, pingResultInfo) = True) Then
                '        'If (Main.SmartConfigs1.IPSettings.PingIP("183.98.12.20", pingResultInfo) = True) Then
                '        Dim bRet As Boolean = False
                '        bRet = AsyncSocket.Connect(deviceServerIP, 9000)
                '        ' bRet = AsyncSocket.Connect("183.98.12.20", 3100)
                '        If AsyncSocket.isConnected = True Then
                '            s_data = "양호"
                '            sok_err2 = 0

                '        Else
                '            s_data = "불량"
                '            sok_err2 = 1

                '        End If
                '    Else
                '        sok_err2 = 1
                '    End If
            ElseIf radio_SetCom(0) = 2 Then
                If (Main.SmartConfigs1.IPSettings.PingIP(MODULE1.deviceEtcIP, pingResultInfo) = True) Then

                    Dim bRet As Boolean = False
                    bRet = AsyncSocket.Connect(MODULE1.deviceEtcIP, MODULE1.deviceEtcPort)
                    If bRet = True Then
                        s_data = "양호"

                    Else
                        s_data = "불량"
                    End If
                Else
                    s_data = "불량4"
                End If

            End If


        Catch exp As Exception

            'If Main.SmartConfigs2.IPSettings.DHCPEnable = True Then

            '    ' // 레지스트리에 저장하기. 시스템을 다시시작 할 경우 설정된 IP관련 주소 유지됨
            '    Main.SmartConfigs2.IPSettings.Save()

            '    ' // 변경된 IP주소값을 적용하기 위해 Network Driver를 Rebind 처리 합니다.
            '    Main.SmartConfigs2.IPSettings.SetApply()

            'End If
        End Try
    End Sub

    Public Sub cc_send(ByVal sMsg As String)

        Dim s_msg As String
        Dim bRet As Boolean
        Dim q As Integer


        Try

            If gu_no = 0 Then
                q = 0
            Else
                q = gu_no - 1
            End If


            If radio_SetCom(0) = 0 Or radio_SetCom(0) = 2 Then         ' 팜시스연결하기
                Dim PH As Single = Format(Val(areaSetDataList("Area1").PhValue * 100 / 100), "#0.0")   'ph설정  
                Dim EC As Single = Format(Val((areaSetDataList("Area1").ECValue + vnt_cp_A(2))), "#0.0")  'ec설정

                'SVC_ID = MODULE1.deviceIp
                ' SVC_ID = "VLRR3NS6R1"
                '  MessageBox.Show(code) '#,코드, 현재시간,아이피, 아이디, EC, PH, 토양온도, 토양습도,일사, 설정EC, 설정PH, 11, 운전방식, 공급횟수, 작동여부, 15, 16, EC경보,PH경보, 유량경보,저수위경보,21,22,23,24,CRC 'Format(wat_all1, "#0.00") & "," & Format(Val(ilsa_day), "#0.0") & "," _
                s_msg = "#" & code & "," & Format(Now(), "yyyyMMddHHmmss") & "," & SVC_ID & "," & "X" & my_id & "," & Format(Val(temp_c(3)), "#0.00") & "," & Format(Val(temp_c(4)), "#0.00") & "," & Format(Val(temp_c(0)), "##0.0") & "," & Format(Val(temp_c(2)), "##0") & "," _
                & Format(Val(temp_c(1)), "###0") & "," & Format(Val(out_ec_A), "#0.0") & "," & Format(Val(out_ph_A), "#0.0") & "," & Format(Val(WatherTotalCount), "#0") & "," & MODULE1.radio_ControlMode(0) & "," & tms_ch1 & "," & S0ST_BT1 & "," & Format(wat_all1, "#0.00") & "," & Format(Val(ilsa_day), "#0.0") & "," _
                & Arl_on(0) & "," & Arl_on(1) & "," & Arl_on(2) & "," & Arl_on(3) & "," & Arl_on(6) & "," & tms_ch2 & "," & Format(Val(ul_cnt_A(0)), "#0.0") & "," & Format(ZB_BUF_EX_A(1), "#0.0") & "," & "25" 'Arl_on(6) & "," & "22" & "," & "23" & "," & "24" & "," & "25"
                textTset8 = s_msg

            Else
                If sMsg = "#99" Then
                    tx_set()
                    s_msg = stx_Data
                Else

                    s_msg = sMsg

                End If


            End If

            Dim byteArr() As Byte = Encoding.ASCII.GetBytes(s_msg.Trim())

            Crc = New CRC16()
            Dim byteCrc() As Byte = Crc.ComputeHash(byteArr, 0, byteArr.Length)

            Dim sSendCrc As String = BitConverter.ToString(byteCrc).Replace("-", String.Empty)

            Trace.WriteLine(s_msg + sSendCrc)

            byteCrc = Encoding.ASCII.GetBytes(sSendCrc)

            Dim iCrcData As Integer = byteArr.Length
            Dim byteEtx(1) As Byte

            Dim sEtx As String = "$"
            byteEtx = Encoding.ASCII.GetBytes(sEtx)

            ReDim Preserve byteArr(iCrcData + 5)

            byteArr(iCrcData) = byteCrc(0)
            iCrcData += 1
            byteArr(iCrcData) = byteCrc(1)
            iCrcData += 1
            byteArr(iCrcData) = byteCrc(2)
            iCrcData += 1
            byteArr(iCrcData) = byteCrc(3)
            iCrcData += 1
            byteArr(iCrcData) = byteEtx(0)

            bRet = AsyncSocket.Send(byteArr, iCrcData + 1)

            If bRet = True Then
                sok_err2 = 0
                ' s_data = "양호" '"ok " '& "#" & code & "," & Format(Now(), "yyyyMMddHHmmss") & "," & SVC_ID & "," & "X" & my_id
                '  textTset7 = s_msg
            Else
                sok_err2 = 1
                '  s_data = "불량" 'bRet ' & sok_err '& "," & stx_Data
                '    textTset7 = "통신 불량"
            End If

        Catch exp As Exception
            exp.ToString()
            MsgBox("error2")
        End Try

    End Sub



    Public Sub sRecvt(ByVal sMsg As String)
        'textTset5 = "테스트3"
        Dim x(2) As String
        Application.DoEvents()
        ' 메시지 변환용
        '  textTset4 = sMsg
        Dim args() As String = sMsg.Split(",")

        'testCount11 = testCount11 + 1
        'textTset5 = "들어옴/" + testCount11.ToString()
        ' textTset5 = sMsg

        Try
            '    textTset5 = "테스트4#" + sMsg


            code = args(0)
            x(2) = args(1)
            x(0) = args(2)
            If args.Length > 3 Then
                SVC_ID = args(3)
            Else
                SVC_ID = ""
            End If


            'testCount11 = testCount11 + 1
            If code = "#CQ" Then
                ct_ch = Convert.ToInt32(args(4))
                ch_da = Convert.ToInt32(args(5))
                ' textTset5 = "re/" + ct_ch.ToString + "/" + ch_da.ToString
            End If



            If x(0) = "X" + my_id Then

                Select Case code

                    Case "#CQ"           '제어수신

                        'If ct_ch > 0 Then
                        '    code = "CR"
                        '    cc_send("#99")
                        'Else
                        If ch_da = 900 Then
                            If ct_ch = 0 Then
                                mu_start2()     '수동작동
                            ElseIf ct_ch = 1 Then
                                mu_stop()
                            End If
                        End If
                        code = "CR"
                        cc_send("#99")
                        ' End If

                    Case "#SQ"           '조회

                        code = "SR"
                        sok_err_cnt = 0
                        sok_ok_cnt = sok_ok_cnt + 1
                        If ct_ch = 12 Then
                            wda_rx(0) = 0
                        End If
                        If ch_da = 900 Then
                            If ct_ch = 0 Then
                                mu_start2()     '수동작동
                            Else
                                mu_stop()
                            End If


                        End If

                        If SVC_ID = "" Then
                            Return
                        End If

                        cc_send("#99")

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
                    Case "#M4"
                        If x(2) = "0" Then
                            SetComplex4_Event.DataLoad(Global_value.Set_Control_Mix_Form, args)
                        ElseIf x(2) = "1" Then
                            SetComplex4_Event.DataSave(Global_value.Set_Control_Mix_Form, "#SR")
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
                        If x(2) = "1" Then
                            Main.Timer4.Enabled = True
                        End If
                  
                    Case "#Page"
                        ' Dim k As Integer, n As Integer
                        Page_Event.DataLoad(args)
                        'If main_st = 0 Then Exit Sub '#############
                End Select
            End If
            ch_da = 0
            ct_ch = -1
        Catch exp As Exception
            exp.ToString()
            textTset5 = "버그발생"
        End Try

    End Sub

    Public Sub smart_sys()
        'my_id = my_id
        Main.SmartRemote1.GuestPassword = "99999"
        Main.SmartConfigs1.IPSettings.DeviceIP = MODULE1.deviceIp
        ' Guest 계정 Password 설정(반드시 5자리 숫자)
        Main.SmartRemote1.AdminPassword = MODULE1.deviceSerialNumber  ' 

        ' TCP 통신 Port 설정
        Main.SmartRemote1.TCPPortNo = Val(devicePort)   'Val(sub_txt(2)) '7070 'Convert.ToInt32(txtPortNo.Text)

        ' 화면 갱신 지연시간 설정 (1/1000초 단위)
        Main.SmartRemote1.RefreshIntervalTime = 1000

        Main.SmartRemote1.Start()
    End Sub
    Private Sub mu_start()     '수동1회작동버튼
        Dim n As Integer

        Try
            If main_st = 0 Then Exit Sub '#############

            If Arl_on(0) Or Arl_on(1) Or Arl_on(2) Or Arl_on(3) = 1 Or Arl_on(12) = 1 Or Arl_on(6) = 1 Then Return
            'If Arl_on(0) Or Arl_on(1) Or Arl_on(2) Or Arl_on(3) = 1 Or Arl_on(12) = 1 Then Return
            If S0ST_BT1 = 1 Then Return '|||
            S0ST_BT1 = 1

            gu_no = 0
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
            End Select


            If cb_SetBaseAreaControl = True Then '2제어?

                S0ST_BT2 = 3

            Else
                S0ST_BT2 = 0
            End If

            ilsa1_temp = 0
            ET_da(0) = 0
            ilsa2_1_temp = 0
            tms_per = 100
            ' Set_Config.Timer_1.Interval = 2000  페이지 화면 틀림 확인 해야할것같음.
        Catch exp As Exception
            exp.ToString()
        End Try

    End Sub

    Sub tx_set()
        Dim i2 As Integer = 0


        If gu_no = 0 Then
            i2 = 0
        Else
            i2 = (gu_no - 1)
        End If

        If i2 > 11 Then i2 = 11
        Dim key As String = "Area" + (i2 + 1).ToString
        Dim watData As String = ""
        Dim gropSelet As String = ""
        If MODULE1.radio_AreaSet_SupplyType = 0 Then
            watData = wat_all1                       '일관수량22
        Else
            watData = WatherTotalCount                      '일관수량(시간)   22
        End If

        If cb_SetBaseAreaControl = True Then
            gropSelet = "1"          '=           '2그룹제어?cb_SetBaseAreaControl  ' 66
        Else
            gropSelet = "0"                       ' 
        End If



        Try
            'stx_Data = ""
            'stx_Data = "#" & code & "," & _
            'deviceIp & "," & "X" + my_id & "," & _
            'wda_rx(0) & "," & Math.Round(temp_c(1), 1) & "," & Math.Round(ilsa1_temp, 1) & "," & Format(Val(temp_c(0)), "##0.0") & "," & Format(wt_sv, " #0.0") & "," & _
            'ST1LT1(3) & "," & er_bit & "," & cb_todayWatherStop & "," & rest_bit & "," & guon1_cnt & "," & _
            'guon4_cnt & "," & guon5_cnt & "," & guon5_1_cnt & "," & tms_per & "," & _
            'Math.Round(ilsa_set1, 1) & "," & Math.Round(ilsa_set2_1, 1) & "," & Math.Round(ilsa2_1_temp, 1) & "," & tms_ch1 & "," & tms_ch2 & "," & _
            'watData & "," & Format(Val(wat_all2), "######0") & "," & ts_day & "," & tms_on2 & "," & tms_on2_1 & "," & _
            'ZB_BUF(0) & "," & radio_ControlMode(0) & "," & S0ST_BT1 & "," & S0ST_BT & "," & S0ST_BT2 & "," & _
            'gu_cnt & "," & gu_no & "," & wat_gu & "," & tms_on & "," & Math.Round(ilsa_day, 1) & "," & _
            'Arl_on(0) & "," & Arl_on(1) & "," & Arl_on(2) & "," & Arl_on(3) & "," & Arl_on(5) & "," & _
            'Format(Val(areaSetDataList(key).PhValue * 100 / 100), "#0.0") & "," & Format(Val((areaSetDataList(key).ECValue + vnt_cp(2))), "#0.0") & "," & wda_rx(1) & "," & temp_c(3) & "," & temp_c(4) & "," & _
            'temp_c(5) & "," & ZB_temp1(1) + MODULE1.ud_SensorCorrenction(7) & "," & ZB_temp1(0) & "," & ZB_temp1(2) + ((ZB_temp1(2) * MODULE1.ud_SensorCorrenction(9)) * 0.01) & "," & out_ec & "," & _
            'out_ph & "," & ul_cnt(0) & "," & zone_gu & "," & wt_int & "," & port_da(0) & "," & _
            'port_da(1) & "," & port_da(2) & "," & my_id & "," & Mid(cur.year, 2, 3) & "," & cur.month & "," & _
            'cur.day & "," & cur.hour & "," & cur.min & "," & cur.sec & "," & gropSelet & "," & _
            'MODULE1.radio_AreaSet_SupplyType & "," & oneSupplyAmount & "," & st_time & "," & Format(vpd_da(1), "#0.0") & "," & Format(ET_da(0), "#0") & "," & _
            'Format(ET_da(1), "#0.0") & "," & cb_todayWatherStop & "," & ST4_PT(3) & "," & radio_SetBase(12) & "," & MoistureConTent_SenSer & "," & _
            'MoistureConTent_Max & "," & MoistureConTent_Min & "," & Format(vpd_da(2), "#0.0") & "," & supplyTypeCode & "," & deviceVersion & "," & _
            'severCheck & "," & senserCheck & "," & supplyUnit & "," & soket_main_ebt & "," & sbar_max & "," & _
            'sbar_value & ","


            stx_Data = ""
            stx_Data = "#" & code & ","
            stx_Data += deviceIp & ","
            stx_Data += "X" + my_id & ","
            stx_Data += wda_rx(0) & ","                                                               'ST0LT(2)   3
            stx_Data += Math.Round(temp_c(1), 1) & ","                                                '일사량      4
            stx_Data += Math.Round(ilsa1_temp, 1) & ","                                               '누적일사량ilsa1_temp  5
            stx_Data += Format(Val(temp_c(0)), "##0.0") & ","                                         '토양온도'배지온도노드 label_Medium_Te 6
            stx_Data += Format(wt_sv_A, " #0.0") & ","                                                  '토양수분     7
            stx_Data += ST1LT1(3) & ","                                                               '분당유량     8
            stx_Data += er_bit & ","                                                                  '관수중지       9

            stx_Data += cb_todayWatherStop & ","                                                      '오늘운전중지10
            stx_Data += rest_bit & ","                                                                '리부팅11
            stx_Data += guon1_cnt & ","                                                               '시간공급시12
            stx_Data += guon4_cnt & ","                                                               '유량공급시13
            stx_Data += guon5_cnt & ","                                                               '14
            stx_Data += guon5_1_cnt & ","                                                             '15
            stx_Data += tms_per & ","                                                                 '관수제한16
            stx_Data += Math.Round(ilsa_set1, 1) & ","                                                '설정이사17
            stx_Data += Math.Round(ilsa_set2_1, 1) & ","                                              '2-설정18
            stx_Data += Math.Round(ilsa2_1_temp, 1) & ","                                             '2-누적일사19

            stx_Data += tms_ch1 & ","                                                                 '진행횟수20
            stx_Data += tms_ch2 & ","                                                                 '2-공급횟수21
            If MODULE1.radio_AreaSet_SupplyType = 0 Then
                stx_Data += wat_all1 & ","                                                            '일관수량22
            Else
                stx_Data += WatherTotalCount & ","                                                    '일관수량(시간)   22
            End If




            stx_Data += Format(Val(wat_all2), "#0.00") & ","                                        '총관수량tms_on2 23
            stx_Data += ts_day & ","                                                                  '경과일--24
            stx_Data += tms_on2 & ","                                                                 '1-시간대-25
            stx_Data += tms_on2_1 & ","                                                               '2-시간대-26
            stx_Data += ZB_BUF(0) & ","                                                               '수분량-27
            stx_Data += radio_ControlMode(0) & ","                                                    '운전방식-28
            stx_Data += S0ST_BT1 & ","                                                                '관수시작29

            stx_Data += S0ST_BT & ","                                                                 '일시정지30
            stx_Data += S0ST_BT2 & ","                                                                '그룹구분/1-2-3/31
            stx_Data += gu_cnt & ","                                                                  '3단계구분32
            stx_Data += gu_no & ","                                                                   '관수구역33
            stx_Data += wat_gu & ","                                                                  '관수구분/복합/시간34
            stx_Data += tms_on & ","                                                                  '시간제어 시간대35
            stx_Data += Math.Round(ilsa_day, 1) & ","                                                                '36 일누적
            stx_Data += Arl_on(0) & ","                                                               '37
            stx_Data += Arl_on(1) & ","                                                               '38
            stx_Data += Arl_on(2) & ","                                                               '39

            stx_Data += Arl_on(3) & ","                                                               '40
            stx_Data += Arl_on(5) & ","                                                               '41
            stx_Data += Format(Val(areaSetDataList(key).PhValue * 100 / 100), "#0.0") & ","           '설정PH42
            stx_Data += Format(Val((areaSetDataList(key).ECValue + vnt_cp_A(2))), "#0.0") & ","         '설정EC43

            stx_Data += Format(temp_c(3), "#0.00") & ","                                                               '현재ec44
            stx_Data += Format(temp_c(4), "#0.00") & ","                                                               '현재ph45
            stx_Data += Format(temp_c(5), "#0.00") & ","                                                               'PH2  46
            stx_Data += Format(ZB_temp1_A(1) + MODULE1.ud_SensorCorrenction(7), "#0.0") & ","                           '실내환경센서 온도 47
            stx_Data += Format(ZB_temp1_A(0), "#0.0") & ","                                                             '  습도48

            stx_Data += Format(ZB_temp1_A(2) + ((ZB_temp1_A(2) * MODULE1.ud_SensorCorrenction(9)) * 0.01), "#0.0") & ","  ' co2   49
            stx_Data += Format(out_ec_A, "#0.00") & ","                                                                  '배액측정노드  label_Out_EC,ph,수량 50
            stx_Data += Format(out_ph_A, "#0.00") & ","                                                                  ' 51
            stx_Data += Format(ul_cnt_A(0), "#0.0") & ","                                                               ' 배액량 52
            stx_Data += zone_gu & ","                                                                 '관수구분1-2-3 '53
            stx_Data += wt_int & ","                                                                  '최대수분 ' 54
            stx_Data += port_da(0) & ","                                                              '포트상태1 ' 55
            stx_Data += port_da(1) & ","                                                              '포트상태2 ' 56
            stx_Data += port_da(2) & ","                                                              '포트상태3 '57
            stx_Data += my_id & ","                                                                   ' 58
            stx_Data += Mid(cur.year, 2, 3) & ","                                                     '59
            stx_Data += cur.month & ","                                                               '60
            stx_Data += cur.day & ","                                                                 ' 61
            stx_Data += cur.hour & ","                                                                '62
            stx_Data += cur.min & ","                                                                 ' 63
            stx_Data += cur.sec & ","                                                                 ' 64
            If cb_SetBaseAreaControl = True Then
                stx_Data += "1" & ","          '=                                                     '2그룹제어?cb_SetBaseAreaControl  ' 65
            Else
                stx_Data += "0" & ","                                                                 ' 
            End If
            stx_Data += MODULE1.radio_AreaSet_SupplyType & ","                    '                   ' 66
            stx_Data += oneSupplyAmount & ","                    '                                    '67
            stx_Data += st_time & ","                                                                 '68
            stx_Data += Format(ZB_BUF_EX_A(1), "#0.0") & ","                                               '증산량 지수 >> 무게 센서로 변경 69

            stx_Data += Format(ET_da(0), "#0") & ","                                                  ' 제어용 증산량 70
            stx_Data += Format(ET_da(1), "#0.0") & ","                                                '누적 증산량 71
            stx_Data += cb_todayWatherStop & ","                                                      '일일관수제한 72
            stx_Data += ST4_PT(3) & ","                                                               '교반기  73
            stx_Data += radio_SetBase(12) & ","                                                       '무게센서/tdr센서 유무  74
            stx_Data += MoistureConTent_SenSer & ","                                                  '현재 수분 또는 무게 값 75
            stx_Data += MoistureConTent_Max & ","                                                     '최대 수분 또는 무게 값 76
            stx_Data += MoistureConTent_Min & ","                                                     '최소 수분 또는 무게 값 77
            stx_Data += Format(vpd_da(2), "#0.0") & ","                                               '최소 수분 또는 무게 값 78
            stx_Data += supplyTypeCode & ","                                                          '제어코드 79
            stx_Data += deviceVersion & ","                                                           '버전정보 80
            stx_Data += severCheck & ","                                                              '서버상태 81
            stx_Data += senserCheck_A & ","                                                             '센서상태 82
            stx_Data += supplyUnit & ","                                                              '공급량단위 83
            stx_Data += soket_main_ebt & ","                                                          '공급정보 84
            stx_Data += sbar_max & ","                                                                '바 맥스값 85
            stx_Data += sbar_value & ","                                                              '바 값 86
            stx_Data += radio_SetBase(9) & ","                                                        '분,초값 87
            stx_Data += cb_SetBaseAreaControl & ","                                                   '그룹분리 제어 체크 88
            stx_Data += ud_SetBase(1) & ","                                                           '그룹분리 1그룹 89
            stx_Data += ud_SetBase(2) & ","                                                           '그룹분리 2그룹 90
            stx_Data += Format(psd_ec_o, "#0.00") & ","                                                               'ec센서에서 들어오는 값 
            stx_Data += Format(psd_ph_o, "#0.00") & ","                                                               'ph센서에서 들어오는 값 
            stx_Data += Format(temp_a(5), "#0.0") & ","                                                               '측정용ph센서에서 들어오는 값 
            stx_Data += Format(Val(temp_a(1)), "#0") & ","                                                               '일사센서에서 들어오는 값 
            stx_Data += Format(Val(temp_a(0)), "#0.0") & ","                                                               '배지온도센서에서 들어오는 값 
            stx_Data += Format(ZB_temp1_A(1), "#0.0") & ","                                                               '실내 온도센서에서 들어오는 값 
            stx_Data += Format(ZB_temp1_A(0), "#0") & ","                                                               '습도센서에서 들어오는 값 
            stx_Data += Format(ZB_temp1_A(3), "#0") & ","                                                               'co2센서에서 들어오는 값 
            stx_Data += ST4_PT(0) & ","                                                                '원수펌프
            stx_Data += ST4_PT(1) & ","                                                                '공급,순환펌프
            stx_Data += ST4_PT(8) & ","                                                                'a양액밸브
            stx_Data += ST4_PT(9) & ","                                                                'b양액밸브
            stx_Data += ST4_PT(10) & ","                                                                'c양액밸브
            stx_Data += ST4_PT(11) & ","                                                                'd양액밸브
            stx_Data += ST4_PT(7) & ","                                                                'e양액밸브
            stx_Data += ST4_PT(12) & ","                                                                '1구역 전자밸브
            stx_Data += ST4_PT(13) & ","                                                                '2구역 전자밸브
            stx_Data += ST4_PT(14) & ","                                                                '3구역 전자밸브
            stx_Data += ST4_PT(15) & ","                                                                '4구역 전자밸브
            stx_Data += ST4_PT(16) & ","                                                                '5구역 전자밸브
            stx_Data += ST4_PT(17) & ","                                                                '6구역 전자밸브
            stx_Data += ST4_PT(18) & ","                                                                '7구역 전자밸브
            stx_Data += ST4_PT(19) & ","                                                                '8구역 전자밸브
            stx_Data += ST4_PT(20) & ","                                                                '9구역 전자밸브
            stx_Data += ST4_PT(21) & ","                                                                '10구역 전자밸브
            stx_Data += ST4_PT(22) & ","                                                                '11구역 전자밸브
            stx_Data += ST4_PT(23) & ","                                                                '12구역 전자밸브
            stx_Data += wda_rx(1) & ","                                                               '구역별 관수량 데이터 91 요건 무조건 마지막에 들어가야할듯 구분, 요게 에러 발생시킴.

        Catch exp As Exception
            exp.ToString()
            MsgBox("error")
        End Try
    End Sub

End Module
