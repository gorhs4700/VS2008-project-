Module timer_chk

    Sub temer_1s(ByVal from As Main)      '1분타이머

        Try
            If S0ST_BT1 = 1 Then
                If p_cnt > 40 Then p_cnt = 0
                p_cnt = p_cnt + 1
            End If

            Dim K2_A As Integer = MODULE1.label_solar_ECControl_C_A(1)              '일사량적용 ec 조절 일사값(흐린날) 
            Dim K3_A As Integer = (MODULE1.label_solar_ECControl_C_A(0)) * 60         '일사량적용 ec 조절 누적시간(흐린날) 
            Dim M2_A As Integer = MODULE1.label_solar_ECControl_S_A(1)                '일사량적용 ec 조절 일사값(맑은날) 
            Dim M3_A As Integer = (MODULE1.label_solar_ECControl_S_A(0)) * 60               ''일사량적용 ec 조절 누적시간(맑은날) 

            Dim K2_B As Integer = MODULE1.label_solar_ECControl_C_B(1)              '일사량적용 ec 조절 일사값(흐린날) 
            Dim K3_B As Integer = (MODULE1.label_solar_ECControl_C_B(0)) * 60         '일사량적용 ec 조절 누적시간(흐린날) 
            Dim M2_B As Integer = MODULE1.label_solar_ECControl_S_B(1)                '일사량적용 ec 조절 일사값(맑은날) 
            Dim M3_B As Integer = (MODULE1.label_solar_ECControl_S_B(0)) * 60               ''일사량적용 ec 조절 누적시간(맑은날) 


            If MODULE1.radio_ControlMode(0) = 0 Then              '복합 ,시간 ,수동 제어방식
                If temp_c(1) >= M2_A Then
                    If ilsa_q_cnt_A(1) < M3_A Then
                        ilsa_q_cnt_A(1) = ilsa_q_cnt_A(1) + 1
                    End If
                End If

                If temp_c(1) < K2_A Then
                    If ilsa_q_cnt_A(0) < K3_A Then
                        ilsa_q_cnt_A(0) = ilsa_q_cnt_A(0) + 1
                    End If
                End If

                If temp_c(1) >= M2_B Then
                    If ilsa_q_cnt_B(1) < M3_B Then
                        ilsa_q_cnt_B(1) = ilsa_q_cnt_B(1) + 1
                    End If
                End If

                If temp_c(1) < K2_B Then
                    If ilsa_q_cnt_B(0) < K3_B Then
                        ilsa_q_cnt_B(0) = ilsa_q_cnt_B(0) + 1
                    End If
                End If

            Else
                ilsa_q_cnt_A(1) = 0
                vnt_cp_A(1) = 0
                ilsa_q_cnt_A(0) = 0
                vnt_cp_A(0) = 0
                vnt_cp_A(2) = 0

                ilsa_q_cnt_B(1) = 0
                vnt_cp_B(1) = 0
                ilsa_q_cnt_B(0) = 0
                vnt_cp_B(0) = 0
                vnt_cp_B(2) = 0

            End If

          

            If hor2 >= 400 And hor2 < 402 Then
                ul_cnt_A(1) = 0
                ul_cnt_A(0) = 0
            End If

            'If tm_1m >= 5 Then
            '    If smt_on = 1 Then
            '        smart_sys()
            '        smt_on = 0
            '    End If
            'End If

            If tm_1m = 59 Then
                from.SmartPWM1.StopPWM1()
                mix_ch = 1
                tm_1m = 0
                temer_1m(from)
                temer_mu2(from)                  '복합제어
                rx_chk = 0          '통신구분리셋
                rest_bit = 0            '리부팅비트

                If (from.SmartRemote1.IsConnect() = True) Then
                    smt_on = 11
                Else
                    '  If smt_on = 0 Then
                    '  from.SmartRemote1.Stop()
                    smt_on = 1
                    'End If
                End If

               
            Else
                tm_1m = tm_1m + 1
                If tm_1m = 10 Then main_st = 1
            End If

        Catch exp As Exception
            exp.ToString()
        End Try
    End Sub
    Sub temer_1m(ByVal from As Main)      '10분타이머
        Dim s(1) As Byte
        s(0) = 0
        Try
            If tm_10m >= 10 Then

                tm_10m = 0

                If from.SmartTimer2.IsStart = True Then from.SmartTimer2.Stop()
                from.SmartTimer2.TimeCount = 600
                from.SmartTimer2.Start()

                If cb_SetBase(0) = False And cb_SetBase(1) = False And cb_SetBase(2) = False Then                    ' '무선센서전체에러
                    If from.SmartSerialPort1.IsOpen = True Then from.SmartSerialPort1.Close() '사용안함
                Else
                    If ex_rxd_bit_A(0) = 1 Then           '
                        '코디 초기화이벤트 넣어야됨 [phg] 210304
                        '--------------


                        '--------------

                        If from.SmartSerialPort1.IsOpen = True Then from.SmartSerialPort1.Close() '
                        If ud_SetCom(0) = 3 Then
                            from.SmartSerialPort1.PortNo = SmartX.SmartSerialPort.COMPORTNO.COM3                  '포트 설정
                        Else
                            from.SmartSerialPort1.PortNo = SmartX.SmartSerialPort.COMPORTNO.COM2                  '포트 설정
                        End If

                        from.SmartSerialPort1.Baud_Rate = SmartX.SmartSerialPort.BAUDRATE._38400bps     '보드레이트 설정
                        from.SmartSerialPort1.FrameBufferSize = 40000                                     '버퍼사이즈 설정
                        from.SmartSerialPort1.ReadTimeout = 20                                            'ReadTimeout 설정

                        from.SmartSerialPort1.ErrorCode_Location = SmartX.SmartSerialPort.ERRORCODELOCATION.HEADER    'Error 위치 설정
                        from.SmartSerialPort1.FrameSeparationType = SmartX.SmartSerialPort.FRAMESEPARATIONTYPES.STXANDETX 'NONEFRAME_READTIMEOUT 'FrameType 설정
                        from.SmartSerialPort1.RS485SoftwareDetection = False                                 '485 Software 설정
                        from.SmartSerialPort1.ReceiveFrameDebugMode = False                                  'Debug모드 설정
                        from.SmartSerialPort1.ErrorCheckMode = SmartX.SmartSerialPort.ERRORCHECK.NONE        'Error 모드 설정
                        from.SmartSerialPort1.ErrorCheckCodeType = SmartX.SmartSerialPort.ERRORCHECKCODETYPES.BINARY 'ErrorCode의 타입을 설정
                        from.SmartSerialPort1.ReceiveDetect = SmartX.SmartSerialPort.RECEIVEDETECTTYPE.EVENT_QUEUE    'Event, Polling 선택
                        If from.SmartSerialPort1.IsOpen = False Then from.SmartSerialPort1.Open()






                    End If
                End If
            Else
                tm_10m = tm_10m + 1
            End If
            If Not mix_on = 0 Then mix_on = mix_on - 1
            If Not mix_off = 0 Then mix_off = mix_off - 1
        Catch exp As Exception
            exp.ToString()
        End Try
    End Sub

    Sub temer_2m()      '수신없음
        Dim s(1) As Byte

        s(0) = 0

        If main_st = 0 Then Return
        If ud_SetCom(0) = 0 Then Return ' 통신 포트

        If hor2 >= 354 And hor2 < 356 Then
            SmartX.SmartConfigs.ReBoot()
            'Main.SmartConfigs1.ReBoot()
        End If

    End Sub

    Sub temer_mu1(ByVal form As Main)      '시간제어- 1초  수동1회작동 정지작동

        If S0ST_BT1 = 1 Then
            If S0ST_BT = 0 Then     '일시정지
                If Not guon1_cnt = 0 Then guon1_cnt = guon1_cnt - 1
            End If
        Else
            guon1_cnt = 0
        End If

    End Sub
    Sub tx_out()      '외부센서체크
        Dim i As Integer

        If ex_cnt_A(0) >= 70 Then             '무선에러 전체
            ex_rxd_bit_A(0) = 1
            ex_cnt_A(0) = 0
        Else
            ex_cnt_A(0) = ex_cnt_A(0) + 1       '
        End If

        If cb_SetBase(0) = True Then
            If ex_cnt_A(1) >= 50 Then             '실내센서_A
                ex_rxd_bit_A(1) = 1
                ex_cnt_A(1) = 0
                '  ZB_BUF(0) = 0
                '  MsgBox("들어옴")
            Else
                ex_cnt_A(1) = ex_cnt_A(1) + 1       '
            End If
        Else
            ex_rxd_bit_A(1) = 1
        End If


        'If cb_SetBase(0) = True Then
        '    If ex_cnt_B(1) >= 50 Then             '실내센서_B
        '        ex_rxd_bit_B(1) = 1
        '        ex_cnt_B(1) = 0
        '        '  ZB_BUF(0) = 0
        '        '  MsgBox("들어옴")
        '    Else
        '        ex_cnt_B(1) = ex_cnt_B(1) + 1       '
        '    End If
        'Else
        '    ex_rxd_bit_B(1) = 1
        'End If


        If cb_SetBase(1) = True Then
            If ex_cnt_A(2) >= 50 Then             '배액센서_A
                ex_rxd_bit_A(2) = 1
                ex_cnt_A(2) = 0
            Else
                ex_cnt_A(2) = ex_cnt_A(2) + 1       '
            End If
        Else
            ex_rxd_bit_A(2) = 1
        End If

        'If cb_SetBase_B(1) = True Then
        '    If ex_cnt_B(2) >= 50 Then             '배액센서_B
        '        ex_rxd_bit_B(2) = 1
        '        ex_cnt_B(2) = 0
        '    Else
        '        ex_cnt_B(2) = ex_cnt_B(2) + 1       '
        '    End If
        'Else
        '    ex_rxd_bit_B(2) = 1
        'End If


        If cb_SetBase(2) = True Then
            If ex_cnt_A(3) >= 50 Then             '함수율센서_A
                ex_rxd_bit_A(3) = 1
                ex_cnt_A(3) = 0
                ZB_BUF(0) = 0
            Else
                ex_cnt_A(3) = ex_cnt_A(3) + 1
            End If
        Else
            ex_rxd_bit_A(3) = 1
        End If


        'If cb_SetBase_B(2) = True Then
        '    If ex_cnt_B(3) >= 50 Then             '함수율센서_B
        '        ex_rxd_bit_B(3) = 1
        '        ex_cnt_B(3) = 0
        '        ZB_BUF(0) = 0
        '    Else
        '        ex_cnt_B(3) = ex_cnt_B(3) + 1
        '    End If
        'Else
        '    ex_rxd_bit_B(3) = 1
        'End If


        'If ex_cnt(1) >= 50 Then             '수신없음
        '    ex_rxd_bit(1) = 1
        '    ex_cnt(1) = 0
        'Else
        '    ex_cnt(1) = ex_cnt(1) + 1       '
        'End If                  '배액센서

    End Sub
    Sub temer_mu2(ByVal frm As Main)      '복합제어

        If S0ST_BT = 0 Then                 '일시정지
            If Not guon2_cnt = 0 Then guon2_cnt = guon2_cnt - 1
            If Not guon3_cnt = 0 Then guon3_cnt = guon3_cnt - 1
            If Not guon2_1_cnt = 0 Then guon2_1_cnt = guon2_1_cnt - 1
            If Not guon3_1_cnt = 0 Then guon3_1_cnt = guon3_1_cnt - 1
            If Not guon5_cnt = 0 Then guon5_cnt = guon5_cnt - 1
            If Not guon5_1_cnt = 0 Then guon5_1_cnt = guon5_1_cnt - 1
            '  wat_old3 = wat_all - wat_old
            '  wat_old = wat_all
        End If
    End Sub
    Sub chk_sw(ByVal from As Main)             '외부작동신호수동1회
        Dim n As Integer
        Try
            If main_st = 0 Then Exit Sub '#############

            If Arl_on(0) Or Arl_on(1) Or Arl_on(2) Or Arl_on(3) = 1 Or Arl_on(12) = 1 Or Arl_on(6) = 1 Then Return
            'If Arl_on(0) Or Arl_on(1) Or Arl_on(2) Or Arl_on(3) = 1 Or Arl_on(12) = 1 Then Return
            If S0ST_BT1 = 1 Then Return '|||

            Select Case radio_SetCom(1)           '사용안함,연동,외부입력
                Case 2  '"  

                Case 1  '"  
                    GoTo sw_chk
                Case 0  '"  
                    GoTo sw_chk
            End Select
            Return
sw_chk:
            If from.S_GPIO_F.Data7 = False Then
                If out_cnt > 6 Then
                    out_cnt = 0
                    If out_bit = 1 Then Return
                    out_bit = 1
                    Select Case radio_ControlMode(0)            '운전방식
                        Case 0  '"  복합제어"
                            If Not guon2_cnt = 0 Then Exit Sub '"  최소시간이후?"
                            If tms_on2 >= 26 Then tms_on2 = 0
                            S0ST_BT1 = 1
                            gu_no = 0
                            If Not tms_on2 = 0 Then n = tms_on2 - 1
                            If tms_on2 = 4 Then n = 0



                            guon2_cnt = 2        '  여기를 어떻게 처리 ..   label_SetComplex1_time1(10)  4번째 최소 171109
                            guon3_cnt = 180       '))))                    label_SetComplex1_time2(10)  5번째 최대

                            If cb_SetBaseAreaControl = True Then '2제어?
                                S0ST_BT2 = 3
                            Else
                                S0ST_BT2 = 0
                            End If

                            ilsa1_temp = 0
                            ET_da(0) = 0 ' label_SetComplex1_time3(10)
                            PageMove(PageView.MainDrive)
                            selfSupply = 2
                        Case 1  '"  시간제어"
                            If Not guon5_cnt = 0 Then Exit Sub '"  작동지연시간?"
                            If tms_on2 >= 26 Then tms_on2 = 0
                            S0ST_BT1 = 1
                            gu_no = 0
                            If Not tms_on2 = 0 Then n = tms_on2 - 1
                            If tms_on2 = 4 Then n = 0



                            guon5_cnt = 2        '  여기를 어떻게 처리 ..   label_SetComplex1_time1(10)  4번째 최소 171109


                            If cb_SetBaseAreaControl = True Then '2제어?
                                S0ST_BT2 = 3
                                guon5_1_cnt = 2
                            Else
                                S0ST_BT2 = 0
                            End If



                            selfSupply = 2
                            PageMove(PageView.MainDrive)

                        Case 2 '"  수동제어"

                            If Not guon5_cnt = 0 Then Exit Sub '"  최소시간이후?"

                            If S0ST_BT1 = 1 Then Return '|||
                            S0ST_BT1 = 1


                            guon5_cnt = 2        '  여기를 어떻게 처리 ..   label_SetComplex1_time1(10)  4번째 최소 171109


                            If cb_SetBaseAreaControl = True Then

                                S0ST_BT2 = 3
                                guon5_1_cnt = 2

                            Else
                                S0ST_BT2 = 0
                            End If


                            'MsgBox("수동 제어 1회 공급")
                            gu_no = 0

                            If Not tms_on2 = 0 Then n = tms_on2 - 1
                            If tms_on2 = 4 Then n = 0
                            selfSupply = 2
                            PageMove(PageView.MainDrive)


                    End Select
                Else
                    out_cnt = out_cnt + 1
                End If
            Else
                If from.S_GPIO_F.Data7 = True Then
                    If out_bit = 0 Then Return
                    out_bit = 0
                    out_cnt = 0
                End If
            End If

        Catch exp As Exception
            exp.ToString()
        End Try


    End Sub


End Module
