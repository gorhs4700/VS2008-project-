Module code_chk

    Public Sub chk_cnv(ByVal frm As Main)   ' 시간대


        Dim n As Integer = 0

        If main_st = 0 Then Return ' ###################
        If er_bit = 1 Then Return
        jg_gb = 0
        If radio_ControlMode(0) = 2 Then             '운전방식(수동운전)
            
            vnt_cp_A(2) = 0
            vnt_cp_B(2) = 0
            ilsa2_1_temp = 0
            ilsa1_temp = 0
            ET_da(0) = 0
        Else
            If cb_todayWatherStop = 0 And radio_SetCom(1) <> 0 And fewday_stop = False Then
                on_set(frm)
            End If

        End If

    End Sub

    Sub on_set(ByVal frm As Main)

        If Arl_on(5) = 0 And Arl_on(2) = 0 And Arl_on(6) = 0 Then                           '[phg191205]  수정햇음. 유량경보시 ..;;Exit Sub ''''경보발생
            'If Arl_on(5) = 0 And Arl_on(2) = 0 Then                           '[phg191205]  수정햇음. 유량경보시 ..;;Exit Sub ''''경보발생
            Select Case radio_ControlMode(0)            '운전방식
                Case 0 : auto_start()               '"  복합제어"
                Case 1
                    ilsa2_1_temp = 0
                    ilsa1_temp = 0
                    ET_da(0) = 0
                    If cb_SetBaseAreaControl = True Then
                        time_int2()                           '"  2지역시간제어"

                    Else
                        time_int()                           '"  1지역시간제어"
                    End If
                Case 2                                  '수동운전
            End Select

            wt_cont()

        End If
    End Sub
    Sub wt_cont()

        Select Case radio_ControlMode(0)                    '운전방식
            Case 0
                If S0ST_BT2 = 3 Then
                    If ud_SetBase(1) < gu_no Then
                        tms_per = tms_per2 ' - tms_per6_B + (tms_per3_B + tms_per5_B) + tms_per4_B        '  메인+(함수+베액+배지온도_-함수율
                    Else
                        tms_per = tms_per1 - tms_per6_A + (tms_per3_A + tms_per5_A) + tms_per4_A         '  메인+(함수+베액+배지온도_-함수율 + 증산량
                    End If
                ElseIf S0ST_BT2 = 2 Then

                    tms_per = tms_per2 '- tms_per6_B + (tms_per3_B + tms_per5_B) + tms_per4_B           '  메인+(함수+베액+배지온도_-함수율
                Else
                    tms_per = tms_per1 - tms_per6_A + (tms_per3_A + tms_per5_A) + tms_per4_A           '  메인+(함수+베액+배지온도_-함수율 + 증산량
                End If

            Case 1                      '"  시간제어"
                If S0ST_BT2 = 3 Then
                    If ud_SetBase(1) < gu_no Then
                        tms_per = tms_per2
                    Else
                        tms_per = tms_per1
                    End If
                ElseIf S0ST_BT2 = 2 Then
                    tms_per = tms_per2
                Else
                    tms_per = tms_per1
                End If
            Case 2                      '"  수동운전"
                tms_per = 100
        End Select

    End Sub


    Sub time_int2()                                      '시간제어 시간대 기2지역제어   구하기     '																						

        Dim i1(30) As Integer
        Dim i2(30) As Integer
        Dim j1(30) As Integer
        Dim j2(30) As Integer

        Dim startTime As Integer
        Dim endTime As Integer
        Dim k As Integer
        '

        If S0ST_BT1 = 0 Then

            If radio_ControlMode(1) = 0 Then            '시간지정 공급
                If Not guon5_cnt = 0 Then Exit Sub '"       ;딜레이시간

                If Val(hor2) > 20 Then hour3 = Val(Format(DateAdd("n", -9, hor1), "HHmm")) '이후시간-

                For k = 0 To 19                                         ' 시작시간 배열
                    i1(k) = label_Set_Time_SupplyTime_TimeSetting(k)     '
                Next k

                For k = 0 To 19                                         '시작시간 사용 체크 배열
                    j1(k) = Convert.ToInt32(cb_Set_Time_SupplyTime_CheckSetting(k))
                Next k


                For k = 0 To 19
                    If j1(k) = 1 Then
                        If hor2 >= i1(k) Then
                            If Val(hour3) < i1(k) Then
                                onlyWather1 = cb_Set_time_onlyWater(k)
                                S0ST_BT2 = 1
                                k_cnt = k
                                GoTo as_a
                            End If
                        End If
                    End If
                Next k


as_a:

                '"       ;딜레이시간
                If Val(hor2) > 20 Then hour3 = Val(Format(DateAdd("n", -9, hor1), "HHmm")) '이후시간-

                For k = 0 To 19                                         ' 시작시간 배열
                    i2(k) = label_Set_Time_SupplyTime_TimeSetting(k)     '
                Next k

                For k = 0 To 19                                         '시작시간 사용 체크 배열
                    j2(k) = Convert.ToInt32(cb_Set_Time_SupplyTime_CheckSetting_2(k))
                Next k

                For k = 0 To 19
                    If j2(k) = 1 Then
                        If hor2 >= i2(k) Then
                            If Val(hour3) < i2(k) Then
                                If S0ST_BT2 = 1 Then
                                    S0ST_BT2 = 3
                                Else
                                    S0ST_BT2 = 2
                                    k_cnt = k
                                End If
                                onlyWather2 = cb_Set_time_onlyWater_2(k)
                                GoTo as_01
                            End If
                        End If
                    End If
                Next k


                If S0ST_BT2 = 1 Then GoTo as_01

            ElseIf radio_ControlMode(1) = 1 Then                    '일정간격 공급

                If Not guon5_cnt = 0 Then GoTo as_1 '"       ;딜레이시간

                ' For i As Integer = 0 To 2
                startTime = label_Set_Time_SupplyMeter_StartTime
                endTime = label_Set_Time_SupplyMeter_EndTime
                'Next

                'textTset8 = hor2.ToString + "/" + startTime.ToString + "/" + endTime.ToString
                'For k = 0 To 2
                If hor2 >= startTime And hor2 <= endTime Then
                    S0ST_BT2 = 1
                    k_cnt = k

                    GoTo as_1
                Else
                    Exit Sub
                End If
                'Next
as_1:

                If guon5_1_cnt = 0 Then

                    'If S0ST_BT2 = 1 Then
                    If cb_set_Time_SupplyMeter_Supply_A = True And cb_set_Time_SupplyMeter_Supply_B = False Then
                        S0ST_BT2 = 1
                        onlyWather1 = cb_set_Time_SupplyMeter_water_A
                        GoTo as_02
                    ElseIf cb_set_Time_SupplyMeter_Supply_A = False And cb_set_Time_SupplyMeter_Supply_B = True Then
                        S0ST_BT2 = 2
                        onlyWather2 = cb_set_Time_SupplyMeter_water_B
                        k_cnt = 3
                        GoTo as_02
                    ElseIf cb_set_Time_SupplyMeter_Supply_A = True And cb_set_Time_SupplyMeter_Supply_B = True Then
                        S0ST_BT2 = 3
                        onlyWather1 = cb_set_Time_SupplyMeter_water_A
                        onlyWather2 = cb_set_Time_SupplyMeter_water_B
                        GoTo as_02
                    End If
                    '  End If


            Else
                If S0ST_BT2 = 1 And cb_set_Time_SupplyMeter_Supply_A = True Then

                    GoTo as_02
                End If
            End If
             


            End If
        End If
        Exit Sub






as_01:

        If S0ST_BT1 = 1 Then Return
     
        If S0ST_BT2 = 3 Then
            guon5_cnt = 10      '))))  ''[phg]기본값 11 분 
            guon5_1_cnt = 10      '))))
            If cb_Set_Time_Supply_SupplySettingCheck = True Then        '1시간지정 공급관수제한적용
                tms_per1 = label_Set_Time_SupplyTime_AmonutSetting(k_cnt)
                tms_per2 = label_Set_Time_SupplyTime_AmonutSetting_2(k)
            Else
                tms_per1 = 100
                tms_per2 = 100
            End If
        ElseIf S0ST_BT2 = 2 Then
            guon5_cnt = 10
            guon5_1_cnt = 10      '))))
            k = k_cnt
            If cb_Set_Time_Supply_SupplySettingCheck = True Then        '1시간지정 공급관수제한적용
                tms_per2 = label_Set_Time_SupplyTime_AmonutSetting_2(k)
            Else
                tms_per2 = 100
            End If
        Else
            guon5_cnt = 10      '))))  ''[phg]기본값 11 분 
            If cb_Set_Time_Supply_SupplySettingCheck = True Then        '1시간지정 공급관수제한적용
                tms_per1 = label_Set_Time_SupplyTime_AmonutSetting(k_cnt)
            Else
                tms_per1 = 100
            End If
        End If

        tms_on = k
        S0ST_BT1 = 1
        gu_cnt = 0          '3단계구분

        Exit Sub



        '-------------------------------------------------간격제어
as_02:
        If S0ST_BT1 = 1 Then Return

        If S0ST_BT2 = 3 Then
            guon5_cnt = label_Set_Time_SupplyMeter_SupplyTime     ')))) 공급간격
            guon5_1_cnt = label_Set_Time_SupplyMeter_SupplyTime     ')))) 공급간격

            If cb_Set_Time_Supply_SupplySettingCheck = True Then        '1시간지정 공급관수제한적용
                tms_per1 = label_Set_Time_SupplyMeter_SupplyAmount_A
                tms_per2 = label_Set_Time_SupplyMeter_SupplyAmount_B

            Else
                tms_per1 = 100
                tms_per2 = 100
            End If
        ElseIf S0ST_BT2 = 2 Then
            k = k_cnt
            guon5_cnt = label_Set_Time_SupplyMeter_SupplyTime     ')))) 공급간격
            guon5_1_cnt = label_Set_Time_SupplyMeter_SupplyTime     ')))) 공급간격

            If cb_Set_Time_Supply_SupplySettingCheck = True Then        '1시간지정 공급관수제한적용
                tms_per2 = label_Set_Time_SupplyMeter_SupplyAmount_B
            Else
                tms_per2 = 100
            End If
        Else
            guon5_cnt = label_Set_Time_SupplyMeter_SupplyTime     ')))) 공급간격
            guon5_1_cnt = label_Set_Time_SupplyMeter_SupplyTime     ')))) 공급간격
            If cb_Set_Time_Supply_SupplySettingCheck = True Then        '1시간지정 공급관수제한적용
                tms_per1 = label_Set_Time_SupplyMeter_SupplyAmount_A
            Else
                tms_per1 = 100
            End If
        End If
        tms_on = k
        S0ST_BT1 = 1
        gu_cnt = 0

    
    End Sub
    Sub time_int()                                      '1시간제어 시간대 구하  '																						

        Dim i1(30) As Integer
        Dim i2(30) As Integer
        Dim j1(30) As Integer
        Dim j2(30) As Integer

        Dim startTime As Integer
        Dim endTime As Integer
        Dim k As Integer
        '   Try


        If S0ST_BT1 = 0 Then
            If Not guon5_cnt = 0 Then Exit Sub '"       ;딜레이시간

            If radio_ControlMode(1) = 0 Then            '시간지정 공급

                If Val(hor2) > 20 Then hour3 = Val(Format(DateAdd("n", -9, hor1), "HHmm")) '이후시간-

                For k = 0 To 26                                         ' 시작시간 배열
                    i1(k) = label_Set_Time_SupplyTime_TimeSetting(k)     '
                Next k

                For k = 0 To 26                                         '시작시간 사용 체크 배열
                    j1(k) = Convert.ToInt32(cb_Set_Time_SupplyTime_CheckSetting(k))
                Next k


                For k = 0 To 26
                    If j1(k) = 1 Then
                        If hor2 >= i1(k) Then
                            If Val(hour3) < i1(k) Then
                                onlyWather1 = cb_Set_time_onlyWater(k)
                                GoTo as_01
                            End If
                        End If
                    End If
                Next k



            ElseIf radio_ControlMode(1) = 1 Then                    '일정간격 공급


                startTime = label_Set_Time_SupplyMeter_StartTime
                endTime = label_Set_Time_SupplyMeter_EndTime




                If hor2 >= startTime And hor2 <= endTime Then
                    onlyWather1 = cb_set_Time_SupplyMeter_water_A
                    GoTo as_02
                End If

            End If
        End If
        Exit Sub

as_01:
       
        If cb_Set_Time_Supply_SupplySettingCheck = True Then        '시간지정 공급관수제한적용
            tms_per1 = label_Set_Time_SupplyTime_AmonutSetting(k)
        Else
            tms_per1 = 100
        End If

        
        If S0ST_BT1 = 1 Then Return

        If k = tms_on Then Return

        tms_on = k
        S0ST_BT1 = 1
        gu_cnt = 0

        guon5_cnt = 10      '))))
        guon5_1_cnt = 10      '))))

        Exit Sub
        '-------------------------------------------------
as_02:

        If cb_Set_Time_Supply_SupplySettingCheck = True Then        '일정간격관수제한적용
            tms_per1 = label_Set_Time_SupplyMeter_SupplyAmount_A   ' 공급량 ㅗ절
        Else
            tms_per1 = 100
        End If

        If S0ST_BT1 = 1 Then Return
        tms_on = k
        S0ST_BT1 = 1
        gu_cnt = 0

        guon5_cnt = label_Set_Time_SupplyMeter_SupplyTime     ')))) 공급간격
        guon5_1_cnt = 10     '))))

    End Sub


   

End Module
