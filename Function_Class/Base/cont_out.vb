
Module cont_out         '제어부



    Public Sub chk_cont(ByVal from As Main)   ' 콘트롤구분$$
        Dim n As Integer

        If main_st = 1 Then 'Exit Sub '#############

            mu_cont(from)
            ry_set2(from)
            port_out(from)
            wat_cnv()
        Else
            guon2_cnt = 1 ' [phg] 복합제어 최소 기본대기
            guon3_cnt = 120
            guon2_1_cnt = 1
            guon3_1_cnt = 120
            guon5_cnt = 1 ' [phg] 복합제어 최소 기본대기
            guon5_1_cnt = 1
        End If
    End Sub


    Sub mu_cont(ByVal from As Main)      '운전

        If er_bit = 0 Then

            If S0ST_BT1 = 1 Then        '관수시작
                If S0ST_BT = 0 Then     '일시정지

                    If radio_ControlMode(0) = 1 And onlyWather1 = True Or onlyWather2 Then
                        OnlyWatherCheck(gu_no)
                        If vb_bit = 0 And main_ebt = "공급중" Then
                            main_ebt = "원수만 공급중"
                        End If

                    End If

                    vb_out()             '밸브제어
                    gu_chk(from)
                    If sts_bit = 1 Then vss_out()
                Else
                    off_sled()
                    off_led2()
                    off_vled()
                    main_ebt = "일시 정지"
                    soket_main_ebt = 1
                    sts_bit = 1
                    ST4_PT(0) = 0
                    ST4_PT(1) = 0
                End If
            End If
        Else
            If er_bit = 1 Then
                main_ebt = "비상 정지중"
                soket_main_ebt = 2
                'ElseIf er_bit = 2 Then
                '    main_ebt = "일시 정지중"
            End If

            ST4_PT(2) = 1
        End If
    End Sub
    Sub gu_chk(ByVal from As Main)                  '구역체크
        Dim n As Integer, i As Integer

        If Not guon1_cnt = 0 Then GoTo chk_cont1 '"  1단계구간지연"
        If Not guon4_cnt = 0 Then GoTo chk_cont1 '"  유량체크"

        off_led()


        Select Case gu_cnt                          '3단계구분
            Case 0                               '"  1단계구간지연"
                p_cnt = 0
                If gu_no = 0 Then
                    If bak_bit = 0 Then
                        from.SmartConfigs1.Display.BacklightControl(SmartX.CDisplay.OnOff.ON)
                        bak_bit = 1
                    End If

                    If from.SmartTimer2.IsStart = True Then from.SmartTimer2.Stop()
                    from.SmartTimer2.TimeCount = 600
                    from.SmartTimer2.Start()
                    Main.Timer2.Enabled = True
                    test_up_bit_Count = 0
                    'up_bit = 0
                    'count2 = 0
                    st_time = hor1 '관수시작시간
                    If selfSupply = 0 Then '수동으로 물 주는지 체크
                        per_vn()
                    Else
                        tms_per6_A = 0
                        tms_per4_A = 0
                        '  tms_per6_B = 0
                        '  tms_per4_B = 0
                        '    selfSupply = 0
                    End If
                    wat_old2 = 0
                    If S0ST_BT2 = 2 Then
                        gu_no = MODULE1.ud_SetBase(1) '2그룹제어 구역 부터시작
                        vnt_cp_A(2) = 0
                        ilsa_q_cnt_B(0) = 0
                        ilsa_q_cnt_B(1) = 0
                    ElseIf S0ST_BT2 = 3 Then
                        'vnt_cp_A(2) = 0
                        ilsa_q_cnt_B(0) = 0
                        ilsa_q_cnt_B(1) = 0
                        'vnt_cp_B(2) = 0
                        ilsa_q_cnt_A(0) = 0
                        ilsa_q_cnt_A(1) = 0
                    Else
                        ET_da(0) = 0
                        vnt_cp_B(2) = 0
                        ilsa_q_cnt_A(0) = 0
                        ilsa_q_cnt_A(1) = 0
                    End If
                End If

                gu_no = gu_no + 1 '

                oldfluxCount = fluxCount
                fluxCount = 0

                n = gu_no
                wat_gu = radio_ControlMode(0)                    '운전방식
                Select Case radio_ControlMode(0)                    '운전방식
                    Case 0
                        tu_cont(from, n)         '"  복합제어"
                        GoTo bbb
                    Case 1                      '"  시간제어"
                        ti_cont(from, n)
                        GoTo bbb
                    Case 2                      '"  수동운전"

                        If zone = 0 Then
                            i = 0
                        Else
                            i = zone - 1
                        End If
                        If s0_jhw = 0 Then
                            i = 0
                        End If

                        tms_per = 100


                        'MsgBox(Base_SettingValue.areaCount.ToString + "/" + gu_no.ToString)

                        If Base_SettingValue.areaCount < gu_no Then GoTo aaa


                        Dim key As String = "Area" + n.ToString


                        If cb_ControlMode(n - 1) = True Then        '1구역사용체크박스?  '[phg] 수동제어 사용
                            If areaSetDataList(key).IsReady = False Then   '[phg] 구역별 준비시간 체크 및 시간 확인
                                guon1_cnt = 0
                            Else
                                Main.SBar.Maximum = areaSetDataList(key).ReadyTime
                                guon1_cnt = areaSetDataList(key).ReadyTime
                                sbar_max = areaSetDataList(key).ReadyTime
                            End If

                            gu_cnt = gu_cnt + 1
                            main_ebt = "공급준비중"
                            soket_main_ebt = 3
                            st1_led()
                        Else
                            GoTo aaa
                        End If
                End Select
                '  ---------------

            Case 1                      '"  2단계 관수시간"

                If s0_jhw = 0 Then
                    i = 0
                End If



                Dim key As String = "Area" + gu_no.ToString

             
                If radio_AreaSet_SupplyType = 1 Then       '시간공급
                    If radio_SetBase(9) = 0 Then       '초/분  [phg] 초일때
                        guon1_cnt = ((areaSetDataList(key).SupplyTime * 60) * tms_per) / 100 '시간 '[phg] 기존꺼와 다름
                        from.SBar.Maximum = ((areaSetDataList(key).SupplyTime * 60) * tms_per) / 100 '시간 '[phg] 기존꺼와 다름

                        sbar_max = ((areaSetDataList(key).SupplyTime * 60) * tms_per) / 100 '시간 '[phg] 기존꺼와 다름
                        'If radio_AreaSet_SupplyType = 1 Then
                        '    wat_mo(gu_no) = guon1_cnt
                        'End If
                        wat_time(gu_no) = guon1_cnt



                    Else
                        guon1_cnt = ((areaSetDataList(key).SupplyTime) * tms_per) / 100 '시간 '[phg] 기존꺼와 다름
                        from.SBar.Maximum = ((areaSetDataList(key).SupplyTime) * tms_per) / 100 '시간 '[phg] 기존꺼와 다름
                        sbar_max = ((areaSetDataList(key).SupplyTime) * tms_per) / 100 '시간 '[phg] 기존꺼와 다름
                        'If radio_AreaSet_SupplyType = 1 Then
                        '    wat_mo(gu_no) = guon1_cnt
                        'End If
                        wat_time(gu_no) = guon1_cnt

                    End If

                Else                    '유량공급
                    Dim flux As Integer = (areaSetDataList(key).SupplyAmount * tms_per) / 100

                    guon4_cnt = (flux \ 10) * 10 + IIf((flux Mod 10) >= 5, 10, 0) '(areaSetDataList(key).SupplyAmount * tms_per) / 100 ' '[phg] 기존꺼와 다름
                    from.SBar.Maximum = (flux \ 10) * 10 + IIf((flux Mod 10) >= 5, 10, 0) '(areaSetDataList(key).SupplyAmount * tms_per) / 100 '[phg] 기존꺼와 다름
                    sbar_max = (flux \ 10) * 10 + IIf((flux Mod 10) >= 5, 10, 0)
                End If


                gu_cnt = gu_cnt + 1
                main_ebt = "공급중"
                soket_main_ebt = 4
                st2_led()
                Arl_Count(2) = 0        '유량경보 리셋

            Case 2                          '"  3단계 구간세척"

            

                vb_bit = 0
                main_ebt = "공급 완료"
                soket_main_ebt = 5

                GoTo aaa
                ' End If

            Case 3                          '"  1구역종료"

aaa:

                gu_cnt = 0
                If radio_ControlMode(0) = 2 Then
                    If gu_no >= 12 Then
                        zone = 0
                        If S0ST_BT2 = 3 Then
                            tms_ch1 = tms_ch1 + 1
                            tms_ch2 = tms_ch2 + 1
                        ElseIf S0ST_BT2 = 2 Then
                            tms_ch2 = tms_ch2 + 1
                        Else
                            tms_ch1 = tms_ch1 + 1
                        End If
                        zone_gu = S0ST_BT2
                        gu_no = 0
                        main_ebt = "공급 대기중"                   '  If fromMain.S0SB3_2.ButtonStatus = SmartX.SmartButton.BUTSTATUS.DOWN Then Set_Config.S0SB3_2.ButtonUp()
                        soket_main_ebt = 0
                        off_led2()
                        off_vled()
                        wt_end()
                        rx_on = 1
                        S0ST_BT1 = 0
                        S0ST_BT2 = 0
                        If Global_value.Set_Drive_Form.cb_supply_mix.Checked = True Then
                            Global_value.Set_Drive_Form.radio_Control_Mix.Checked = True
                            Global_value.Set_Drive_Form.Control_Mix_Setting()
                            ControlMode_Setting.dataSave(Global_value.Set_Drive_Form)
                        ElseIf Global_value.Set_Drive_Form.cb_supply_time.Checked = True Then
                            Global_value.Set_Drive_Form.radio_Control_Time.Checked = True
                            Global_value.Set_Drive_Form.Control_Time_Setting()
                            If radio_ControlMode(1) = 0 Then
                                Global_value.Set_Drive_Form.radio_supply_Time.Checked = True

                                ControlMode_Setting.dataSave(Global_value.Set_Drive_Form)
                            Else
                                Global_value.Set_Drive_Form.radio_supply_meter.Checked = True
                                ControlMode_Setting.dataSave(Global_value.Set_Drive_Form)

                                If MODULE1.cb_SetBaseAreaControl = False Then
                                    guon5_cnt = label_Set_Time_SupplyMeter_SupplyTime     ')))) 공급간격
                                    guon5_1_cnt = label_Set_Time_SupplyMeter_SupplyTime     ')))) 공급간격
                                Else
                                    guon5_cnt = label_Set_Time_SupplyMeter_SupplyTime     ')))) 공급간격
                                    guon5_1_cnt = label_Set_Time_SupplyMeter_SupplyTime     ')))) 공급간격
                                End If
                            End If

                        End If
                        Exit Sub
                    End If
                Else
                    If radio_ControlMode(0) = 1 And radio_ControlMode(1) = 1 Then
                        ' If S0ST_BT2 = 3 Then
                        guon5_cnt = label_Set_Time_SupplyMeter_SupplyTime     ')))) 공급간격
                        guon5_1_cnt = label_Set_Time_SupplyMeter_SupplyTime     ')))) 공급간격
                        'ElseIf S0ST_BT2 = 2 Then
                        '    guon5_1_cnt = label_Set_Time_SupplyMeter_SupplyTime     ')))) 공급간격
                        'Else
                        '    guon5_cnt = label_Set_Time_SupplyMeter_SupplyTime     ')))) 공급간격
                        'End If

                    End If
                    Exit Sub
                End If
        End Select

bbb:
        off_vled()
        ry_set()
        Exit Sub


chk_cont1:  '시간공급

        Dim j1 As Boolean, j2 As Integer
        j1 = areaSetDataList("Area" + gu_no.ToString).IsWash        '사용여부
        If radio_AreaSet_SupplyType = 0 Then
            j2 = areaSetDataList("Area" + gu_no.ToString).WashAmount       '정지시간
        Else
            j2 = areaSetDataList("Area" + gu_no.ToString).WashTime      '정지시간
        End If


        ST4_PT(1) = 1       '공급모터

        If Arl_on(2) = 1 Or Arl_on(6) = 1 Then
            'If Arl_on(2) = 1 Then
            ST4_PT(1) = 0
        End If

        If Not gu_cnt = 2 Then Exit Sub





        If gu_no = 0 Then gu_no = 1

        ry_set()
        st4_led()

        If from.S_GPIO_H.Data1 = False Then '수위이상이면원수모터정지 
            ST4_PT(0) = 0      '원수모터
        Else
            ST4_PT(0) = 1      '원수모터
        End If

        If j1 = True Then

            If radio_AreaSet_SupplyType = 1 Then   ' [171219phg  수정중]
                If guon1_cnt > j2 Then Exit Sub
                ST4_PT(0) = 0       '원수모터
                vb_bit = 0          '양액정지
                main_ebt = "공급중 원수중단"
                soket_main_ebt = 6
            Else
                If guon4_cnt > j2 Then Exit Sub
                ST4_PT(0) = 0       '원수모터
                vb_bit = 0          '양액정지
                main_ebt = "공급중 원수중단"
                soket_main_ebt = 6
            End If

        End If


        'If radio_ControlMode(0) = 1 And onlyWather1 = True Or onlyWather2 Then
        '    OnlyWatherCheck(gu_no)
        '    If vb_bit = 0 Then
        '        main_ebt = "원수만 공급중"
        '    End If

        'End If


        'If radio_ControlMode(0) = 1 And radio_ControlMode(1) = 0 Then

        '    If cb_Set_time_onlyWater(tms_on) = True Then
        '        vb_bit = 0
        '        main_ebt = "원수만 공급중"
        '    End If



        'End If



    End Sub

    Sub ti_cont(ByVal from As Main, ByVal n As Integer)       '시간제어구간지연
        Dim i As Integer, s As Integer

        If n = 0 Then
            n = 0
        Else
            n = n - 1
        End If


        Dim key As String = "Area" + gu_no.ToString

        If Base_SettingValue.areaCount >= gu_no Then                         '[phg](없음)최대지역수
            If cb_SetBaseAreaControl = False Then       '1지역제어
                If MODULE1.radio_ControlMode(1) = 0 Then                    '지정()
                    If cb_Set_Time_Supply_Area(n) = True Then
                        'textTset8 = "0"
                        'If onlyWather1 = True Then
                        '    vb_bit = 0
                        'Else
                        '    vb_bit = 1
                        'End If
                        GoTo ti_01
                    End If


                ElseIf MODULE1.radio_ControlMode(1) = 1 Then                '간격제어
                    If cb_Set_Time_Supply_Area(n) = True Then
                        GoTo ti_01
                    End If
                End If

            Else
                If S0ST_BT2 = 1 Then                            '1지역제어 공급중인가  
                    If MODULE1.radio_ControlMode(1) = 0 Then                       '
                        If MODULE1.ud_SetBase(1) < gu_no Then
                            GoTo ti_00 '    1구역 공급체크인가?area2_1Value
                        End If

                        If cb_Set_Time_Supply_Area(n) = True Then
                            'textTset8 = "1"
                            'If onlyWather1 = True Then
                            '    vb_bit = 0
                            'Else
                            '    vb_bit = 1
                            'End If
                            GoTo ti_01
                        End If



                    ElseIf MODULE1.radio_ControlMode(1) = 1 Then    '간격제어
                        If MODULE1.ud_SetBase(1) < gu_no Then
                            GoTo ti_00 '                         1구역 공급체크인가?area2_1Value
                        End If
                        If cb_Set_Time_Supply_Area(n) = True Then GoTo ti_01

                    End If

                ElseIf S0ST_BT2 = 2 Then                                                 '2지역공급중
                    If MODULE1.radio_ControlMode(1) = 0 Then                    '

                        If Base_SettingValue.areaCount < gu_no Then GoTo ti_00 '        2구역 공급체크인가?area2_2Value
                        If cb_Set_Time_Supply_Area(n) = True Then
                            ' textTset8 = "2"
                            'If onlyWather2 = True Then
                            '    vb_bit = 0
                            'Else
                            '    vb_bit = 1
                            'End If

                            GoTo ti_01

                        End If



                    ElseIf MODULE1.radio_ControlMode(1) = 1 Then                '간격제어
                        If Base_SettingValue.areaCount < gu_no Then GoTo ti_00 '        2구역 공급체크인가?area2_2Value
                        If cb_Set_Time_Supply_Area(n) = True Then GoTo ti_01

                    End If
                ElseIf S0ST_BT2 = 3 Then
                    If MODULE1.radio_ControlMode(1) = 0 Then                       '

                        If Base_SettingValue.areaCount < gu_no Then GoTo ti_00 '    1구역 공급체크인가?area2_1Value
                        If cb_Set_Time_Supply_Area(n) = True Then

                            'If Base_SettingValue.Area2 >= gu_no And gu_no < Base_SettingValue.areaCount Then
                            '    textTset8 = "3"
                            '    If onlyWather1 = True Then
                            '        vb_bit = 0
                            '    Else
                            '        vb_bit = 1
                            '    End If
                            'ElseIf Base_SettingValue.Area2 < gu_no And gu_no <= Base_SettingValue.areaCount Then
                            '    textTset8 = "4"
                            '    If onlyWather2 = True Then
                            '        vb_bit = 0
                            '    Else
                            '        vb_bit = 1
                            '    End If
                            'End If

                            GoTo ti_01


                        End If

                    ElseIf MODULE1.radio_ControlMode(1) = 1 Then    '간격제어
                        If Base_SettingValue.areaCount < gu_no Then GoTo ti_00 '    1구역 공급체크인가?area2_1Value
                        If cb_Set_Time_Supply_Area(n) = True Then GoTo ti_01

                    End If


                End If
            End If
        Else
            gu_no = 13
        End If
        gu_cnt = 0

        If gu_no < 12 Then Return
ti_00:
        If S0ST_BT2 = 3 Then
            tms_ch1 = tms_ch1 + 1
            tms_ch2 = tms_ch2 + 1
        ElseIf S0ST_BT2 = 2 Then
            tms_ch2 = tms_ch2 + 1
        Else
            tms_ch1 = tms_ch1 + 1
        End If
        zone_gu = S0ST_BT2
        gu_cnt = 0
        S0ST_BT1 = 0
        gu_no = 0
        main_ebt = "공급 대기중"                               '  If fromMain.S0SB3_2.ButtonStatus = SmartX.SmartButton.BUTSTATUS.DOWN Then Set_Config.S0SB3_2.ButtonUp()
        soket_main_ebt = 0
        off_led2()
        off_vled()
        wt_end()
        S0ST_BT2 = 0
        Exit Sub


ti_01:

        If MODULE1.areaSetDataList(key).IsReady = True Then
            Main.SBar.Maximum = MODULE1.areaSetDataList(key).ReadyTime
            sbar_max = MODULE1.areaSetDataList(key).ReadyTime
            guon1_cnt = MODULE1.areaSetDataList(key).ReadyTime
        Else
            guon1_cnt = 0
        End If

        
        gu_cnt = gu_cnt + 1
        main_ebt = "공급준비중"
        soket_main_ebt = 3
        st1_led()
        'OnlyWatherCheck(gu_no)





    End Sub


    Sub tu_cont(ByVal from As Main, ByVal n As Integer)       '복합제어 구간지연
        ' Dim i As Integer
        Dim j As Integer = tms_on2
        Dim j2 As Integer = tms_on2_1
        Dim key As String = "Area" + gu_no.ToString

        If n = 0 Then
            n = 0
        Else
            n = n - 1
        End If


        If Base_SettingValue.areaCount >= gu_no Then                         '[phg](없음)최대지역수

            If cb_SetBaseAreaControl = False Then       '1지역제어
                Select Case j       '시간대
                    Case 0, 1
                        If cb_SetComplex1_time1(n) = True Then GoTo ti_01 '1시간대사용체크박스? '[phg] 기존꺼 사용 방식이 틀림   
                    Case 2                  '"  B"
                        If cb_SetComplex1_time2(n) = True Then GoTo ti_01 '2시간대구역사용체크박스?    '[phg] 기존꺼 사용 방식이 틀림  
                    Case 3                  '"  C"
                        If cb_SetComplex1_time3(n) = True Then GoTo ti_01 '3시간대구역사용체크박스?   '[phg] 기존꺼 사용 방식이 틀림   
                    Case 4
                        If cb_SetComplex1_time3(n) = True Then GoTo ti_01 '3시간대구역사용체크박스?  '[phg] 기존꺼 사용 방식이 틀림    
                End Select
            Else
                If S0ST_BT2 = 1 Then                            '1지역제어 공급중인가  
                    If MODULE1.ud_SetBase(1) < gu_no Then GoTo ti_00
                    Select Case j       '시간대
                        Case 0, 1
                            If cb_SetComplex1_time1(n) = True Then GoTo ti_01 '1시간대사용체크박스? '[phg] 기존꺼 사용 방식이 틀림   
                        Case 2                  '"  B"
                            If cb_SetComplex1_time2(n) = True Then GoTo ti_01 '2시간대구역사용체크박스?    '[phg] 기존꺼 사용 방식이 틀림  
                        Case 3                  '"  C"
                            If cb_SetComplex1_time3(n) = True Then GoTo ti_01 '3시간대구역사용체크박스?   '[phg] 기존꺼 사용 방식이 틀림   
                        Case 4
                            If cb_SetComplex1_time3(n) = True Then GoTo ti_01 '3시간대구역사용체크박스?  '[phg] 기존꺼 사용 방식이 틀림    
                    End Select


                ElseIf S0ST_BT2 = 2 Then                                                 '2지역공급중
                    If Base_SettingValue.areaCount < gu_no Then GoTo ti_00 '        2구역 공급체크인가?area2_2Value
                    Select Case j2       '시간대
                        Case 0, 1
                            If cb_SetComplex2_time1(n) = True Then GoTo ti_01 '1시간대사용체크박스? '[phg] 기존꺼 사용 방식이 틀림   
                        Case 2                  '"  B"
                            If cb_SetComplex2_time2(n) = True Then GoTo ti_01 '2시간대구역사용체크박스?    '[phg] 기존꺼 사용 방식이 틀림  
                        Case 3                  '"  C"
                            If cb_SetComplex2_time3(n) = True Then GoTo ti_01 '3시간대구역사용체크박스?   '[phg] 기존꺼 사용 방식이 틀림   
                        Case 4
                            If cb_SetComplex2_time3(n) = True Then GoTo ti_01 '3시간대구역사용체크박스?  '[phg] 기존꺼 사용 방식이 틀림    
                    End Select


                    ' If cb_SetComplex2_time1(n) = True Then GoTo ti_01 '3시간대구역사용체크박스?  '[phg] 기존꺼 사용 방식이 틀림    

                ElseIf S0ST_BT2 = 3 Then

                    If Base_SettingValue.areaCount < gu_no Then GoTo ti_00 '    1구역 공급체크인가?area2_1Value

                    If MODULE1.ud_SetBase(1) >= gu_no Then
                        Select Case j       '시간대
                            Case 0, 1
                                If cb_SetComplex1_time1(n) = True Then GoTo ti_01 '1시간대사용체크박스? '[phg] 기존꺼 사용 방식이 틀림   
                            Case 2                  '"  B"
                                If cb_SetComplex1_time2(n) = True Then GoTo ti_01 '2시간대구역사용체크박스?    '[phg] 기존꺼 사용 방식이 틀림  
                            Case 3                  '"  C"
                                If cb_SetComplex1_time3(n) = True Then GoTo ti_01 '3시간대구역사용체크박스?   '[phg] 기존꺼 사용 방식이 틀림   
                            Case 4
                                If cb_SetComplex1_time3(n) = True Then GoTo ti_01 '3시간대구역사용체크박스?  '[phg] 기존꺼 사용 방식이 틀림    
                        End Select
                    Else
                        Select Case j2       '시간대
                            Case 0, 1
                                If cb_SetComplex2_time1(n) = True Then GoTo ti_01 '1시간대사용체크박스? '[phg] 기존꺼 사용 방식이 틀림   
                            Case 2                  '"  B"
                                If cb_SetComplex2_time2(n) = True Then GoTo ti_01 '2시간대구역사용체크박스?    '[phg] 기존꺼 사용 방식이 틀림  
                            Case 3                  '"  C"
                                If cb_SetComplex2_time3(n) = True Then GoTo ti_01 '3시간대구역사용체크박스?   '[phg] 기존꺼 사용 방식이 틀림   
                            Case 4
                                If cb_SetComplex2_time3(n) = True Then GoTo ti_01 '3시간대구역사용체크박스?  '[phg] 기존꺼 사용 방식이 틀림    
                        End Select
                        ' If cb_SetComplex2_time1(n) = True Then GoTo ti_01 '3시간대구역사용체크박스?  '[phg] 기존꺼 사용 방식이 틀림    
                    End If

                End If


            End If
        Else
            gu_no = 13
        End If
        gu_cnt = 0
        If gu_no >= 12 Then
ti_00:

            If S0ST_BT2 = 3 Then
                tms_ch1 = tms_ch1 + 1
                tms_ch2 = tms_ch2 + 1
            ElseIf S0ST_BT2 = 2 Then
                tms_ch2 = tms_ch2 + 1
            Else
                tms_ch1 = tms_ch1 + 1
            End If
            zone_gu = S0ST_BT2
            S0ST_BT1 = 0
            gu_no = 0
            main_ebt = "공급 대기중"                   '  If fromMain.S0SB3_2.ButtonStatus = SmartX.SmartButton.BUTSTATUS.DOWN Then Set_Config.S0SB3_2.ButtonUp()
            soket_main_ebt = 0
            off_led2()
            off_vled()
            wt_end()
            humi_bit = 0
            humi_buf(0) = 0
            humi_buf(1) = 0
            S0ST_BT2 = 0
            Exit Sub

        End If
        Exit Sub
ti_01:
        If MODULE1.areaSetDataList(key).IsReady = True Then
            Main.SBar.Maximum = MODULE1.areaSetDataList(key).ReadyTime
            sbar_max = MODULE1.areaSetDataList(key).ReadyTime
            guon1_cnt = MODULE1.areaSetDataList(key).ReadyTime
        Else
            guon1_cnt = 0
        End If

        gu_cnt = gu_cnt + 1
        main_ebt = "공급준비중"
        soket_main_ebt = 3
        st1_led()
        'If gu_no = 1 Then
        '    per_vn()                    '배지함수에따라 관수제한
        'End If
    End Sub  '' 

    Sub ry_set2(ByVal from As Main)

        If ox_cnt >= 5 Then
            ox_cnt = 0
            If ox_bit = 1 Then
                ox_bit = 0
            Else
                ox_bit = 1
            End If

            If S0ST_BT = 1 Then
                If ox_bit = 0 Then
                    from.label_info.Text = "일시 정지 " ' [phg] 없음
                Else
                    from.label_info.Text = "" '[phg] 없음
                End If
            End If
            If er_bit = 1 Then
                If ox_bit = 0 Then
                    from.label_info.Text = "비상 정지중  "  '[phg] 없음
                Else
                    from.label_info.Text = ""   '[phg] 없음
                End If
            End If
            If Arl_ph = 0 Then
                If ST4_PT(2) = 1 Then       '경보1
                    If ox_bit = 0 Then
                        ' from.SLB_05.BackColor = Color.Red  '[phg] 없음
                    Else
                        '  from.SLB_05.BackColor = Color.Gray ' [phg] 없음
                    End If
                Else
                    ' from.SLB_05.BackColor = Color.Gray  '[phg] 없음
                End If
            End If


            If S0ST_BT1 = 1 Then
                If ox_bit = 0 Then Return
                If gu_no = 0 Then Return
            ElseIf S0ST_BT1 = 0 And test_bit2 = 0 Then

                Main.img_AreaPort.Visible = False
            End If
        Else
            ox_cnt = ox_cnt + 1
        End If
    End Sub

    Sub port_out(ByVal from As Main)   ' '포트출력

        cnv_port()

        mix_port()
        Try
            '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
         



            If ST4_PT(0) = 1 Then                   '원수모터


                If waterPumpCount < 5 Then
                    ' from.SmartPictureBox1.Image = My.Resources.WaterPump_1
                    from.SmartPictureBox1.IncrementType = SmartX.SmartPictureBox.IncrementTypes.Decrement
                    from.SmartPictureBox1.DrawNext()
                    waterPumpCount = waterPumpCount + 1
                Else
                    'from.SmartPictureBox1.Image = My.Resources.WaterPump_2
                    from.SmartPictureBox1.IncrementType = SmartX.SmartPictureBox.IncrementTypes.Increment
                    from.SmartPictureBox1.DrawNext()
                    waterPumpCount = waterPumpCount + 1
                    If waterPumpCount = 10 Then
                        waterPumpCount = 0
                    End If

                End If
                from.S_GPIO_C.Data4 = SmartX.SmartGPIO.PinStatus.High
                from.SmartPictureBox1.Visible = True    '원수모터 작동 [phg] 없음

            Else
                from.S_GPIO_C.Data4 = SmartX.SmartGPIO.PinStatus.Low
                from.SmartPictureBox1.Visible = False       '원수모터 작동[phg] 없음
                waterPumpCount = 0
            End If

            'End If
            If test_bit1 = 0 Then
                If ST4_PT(3) = 1 Then       '교반기 
                    from.S_GPIO_B.Data6 = SmartX.SmartGPIO.PinStatus.High
                Else
                    from.S_GPIO_B.Data6 = SmartX.SmartGPIO.PinStatus.Low
                End If
            Else
                from.S_GPIO_B.Data6 = SmartX.SmartGPIO.PinStatus.High
            End If


            If test_bit3 = 0 Then
                If ST4_PT(1) = 1 Then       '공급모터
                   

                    If cyclePumpCount < 5 Then
                        from.img_CyclePump.IncrementType = SmartX.SmartPictureBox.IncrementTypes.Decrement
                        from.img_CyclePump.DrawNext()
                        from.img_SupplyPump.IncrementType = SmartX.SmartPictureBox.IncrementTypes.Decrement
                        from.img_SupplyPump.DrawNext()
                        'from.img_CyclePump.Image = My.Resources.CyclePump_1
                        'from.img_SupplyPump.Image = My.Resources.SupplyPump_1
                        cyclePumpCount = cyclePumpCount + 1
                    Else
                        from.img_CyclePump.IncrementType = SmartX.SmartPictureBox.IncrementTypes.Increment
                        from.img_CyclePump.DrawNext()
                        from.img_SupplyPump.IncrementType = SmartX.SmartPictureBox.IncrementTypes.Increment
                        from.img_SupplyPump.DrawNext()
                        'from.img_CyclePump.Image = My.Resources.CyclePump_2
                        'from.img_SupplyPump.Image = My.Resources.SupplyPump_2
                        cyclePumpCount = cyclePumpCount + 1
                        If cyclePumpCount = 10 Then
                            cyclePumpCount = 0
                        End If
                    End If
                   

                    from.S_GPIO_B.Data1 = SmartX.SmartGPIO.PinStatus.High
                    from.img_SupplyPump.Visible = True     '공급모터 작동[phg] 없음

                    from.S_GPIO_B.Data7 = SmartX.SmartGPIO.PinStatus.High                '/순환모터
                    from.img_CyclePump.Visible = True '[phg] 없음


                Else
                    from.S_GPIO_B.Data1 = SmartX.SmartGPIO.PinStatus.Low
                    from.img_SupplyPump.Visible = False       '공급모터 작동[phg] 없음

                    from.S_GPIO_B.Data7 = SmartX.SmartGPIO.PinStatus.Low
                    from.img_CyclePump.Visible = False            ' 작동[phg] 없음
                    cyclePumpCount = 0
                End If
            End If



            If ST4_PT(2) = 1 Then       '경보1
                from.S_GPIO_F.Data4 = SmartX.SmartGPIO.PinStatus.High
                ' from.SLB_05.BackColor = Color.Red ' [phg] 없음
            Else
                from.S_GPIO_F.Data4 = SmartX.SmartGPIO.PinStatus.Low
                '  from.SLB_05.BackColor = Color.Gray ' [phg] 없음

            End If
            'If pv_no = 0 Then                            '타이렉트방식/혼합통방식구분

            If ST4_PT(0) = 1 Then      '원수전자밸브
                from.S_GPIO_F.Data5 = SmartX.SmartGPIO.PinStatus.High
                ' Me.SLB_05.BackColor = Color.Red
            Else
                from.S_GPIO_F.Data5 = SmartX.SmartGPIO.PinStatus.Low
            End If



            'If from.S_GPIO_H.Data1 = False Then '수위이상이면전자밸브 동작 wp
            '    from.S_GPIO_F.Data5 = SmartX.SmartGPIO.PinStatus.High
            '    timeCount = 3
            'Else
            '    If timeCount = 0 Then
            '        from.S_GPIO_F.Data5 = SmartX.SmartGPIO.PinStatus.Low
            '    End If

            'End If



            If ST4_PT(4) = 1 Then                               ' 지역-1
                from.S_GPIO_F.Data0 = SmartX.SmartGPIO.PinStatus.High

            Else
                from.S_GPIO_F.Data0 = SmartX.SmartGPIO.PinStatus.Low

            End If

            If ST4_PT(5) = 1 Then                           ' 지역-2
                from.S_GPIO_F.Data1 = SmartX.SmartGPIO.PinStatus.High

            Else
                from.S_GPIO_F.Data1 = SmartX.SmartGPIO.PinStatus.Low

            End If

            If ST4_PT(24) = 1 Then                              ' 지역-3
                from.S_GPIO_F.Data2 = SmartX.SmartGPIO.PinStatus.High

            Else
                from.S_GPIO_F.Data2 = SmartX.SmartGPIO.PinStatus.Low

            End If


            If ST4_PT(6) = 1 Then       '퇴수밸브 
                from.S_GPIO_F.Data3 = SmartX.SmartGPIO.PinStatus.High
                '  from.MDLE1_05.Image = pbTest1(2).Image       '퇴스밸브밸브 작동[phg] 없음
            Else
                from.S_GPIO_F.Data3 = SmartX.SmartGPIO.PinStatus.Low
                ' from.MDLE1_05.Image = pbTest1(0).Image        '퇴스밸브밸브 작동[phg] 없음
            End If

            If ST4_PT(7) = 1 Then       '산소밸브
                from.S_GPIO_B.Data2 = SmartX.SmartGPIO.PinStatus.High
                from.img_E_area.Visible = True
            Else
                from.S_GPIO_B.Data2 = SmartX.SmartGPIO.PinStatus.Low
                from.img_E_area.Visible = False
            End If

            If ST4_PT(8) = 1 Then       '양액밸브1
                from.S_GPIO_G.Data4 = SmartX.SmartGPIO.PinStatus.High
                from.img_A_area.Visible = True
            Else
                from.S_GPIO_G.Data4 = SmartX.SmartGPIO.PinStatus.Low
                from.img_A_area.Visible = False
            End If
            If ST4_PT(9) = 1 Then       '양액밸브2
                from.S_GPIO_G.Data5 = SmartX.SmartGPIO.PinStatus.High
                from.img_B_area.Visible = True
            Else
                from.S_GPIO_G.Data5 = SmartX.SmartGPIO.PinStatus.Low
                from.img_B_area.Visible = False
            End If
            If ST4_PT(10) = 1 Then       '양액밸브3
                from.S_GPIO_G.Data6 = SmartX.SmartGPIO.PinStatus.High
                from.img_C_area.Visible = True
            Else
                from.S_GPIO_G.Data6 = SmartX.SmartGPIO.PinStatus.Low
                from.img_C_area.Visible = False
            End If
            If ST4_PT(11) = 1 Then       '양액밸브4
                from.S_GPIO_G.Data7 = SmartX.SmartGPIO.PinStatus.High
                from.img_D_area.Visible = True
            Else
                from.S_GPIO_G.Data7 = SmartX.SmartGPIO.PinStatus.Low
                from.img_D_area.Visible = False
            End If

            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            If gu_vbit = 1 And test_bit2 = 0 Then       '구역출력
                If ST4_PT(12) = 1 Then       '구역밸브1
                    from.S_GPIO_C.Data0 = SmartX.SmartGPIO.PinStatus.High

                    from.img_AreaPort.Image = My.Resources.img_Area1
                    from.img_AreaPort.Location = New Point(97, 409)
                    from.img_AreaPort.Visible = True

                Else

                    from.S_GPIO_C.Data0 = SmartX.SmartGPIO.PinStatus.Low
                    '  from.img_AreaPort.Visible = False
                End If

                If ST4_PT(13) = 1 Then       '구역밸브2
                    from.S_GPIO_C.Data1 = SmartX.SmartGPIO.PinStatus.High
                    from.img_AreaPort.Image = My.Resources.img_Area2
                    from.img_AreaPort.Location = New Point(135, 409)
                    from.img_AreaPort.Visible = True
                Else
                    from.S_GPIO_C.Data1 = SmartX.SmartGPIO.PinStatus.Low
                End If

                If ST4_PT(14) = 1 Then       '구역밸브3
                    from.S_GPIO_C.Data2 = SmartX.SmartGPIO.PinStatus.High
                    from.img_AreaPort.Image = My.Resources.img_Area3
                    from.img_AreaPort.Location = New Point(173, 409)
                    from.img_AreaPort.Visible = True
                Else
                    from.S_GPIO_C.Data2 = SmartX.SmartGPIO.PinStatus.Low
                End If
                If ST4_PT(15) = 1 Then       '구역밸브4
                    from.S_GPIO_C.Data3 = SmartX.SmartGPIO.PinStatus.High
                    from.img_AreaPort.Image = My.Resources.img_Area4
                    from.img_AreaPort.Location = New Point(211, 409)
                    from.img_AreaPort.Visible = True
                Else
                    from.S_GPIO_C.Data3 = SmartX.SmartGPIO.PinStatus.Low
                End If

                If ST4_PT(16) = 1 Then       '구역밸브5
                    from.S_GPIO_E.Data0 = SmartX.SmartGPIO.PinStatus.High
                    from.img_AreaPort.Image = My.Resources.img_Area5
                    from.img_AreaPort.Location = New Point(249, 409)
                    from.img_AreaPort.Visible = True
                Else
                    from.S_GPIO_E.Data0 = SmartX.SmartGPIO.PinStatus.Low
                End If
                If ST4_PT(17) = 1 Then       '구역밸브6
                    from.S_GPIO_E.Data1 = SmartX.SmartGPIO.PinStatus.High
                    from.img_AreaPort.Image = My.Resources.img_Area6
                    from.img_AreaPort.Location = New Point(287, 409)
                    from.img_AreaPort.Visible = True
                Else
                    from.S_GPIO_E.Data1 = SmartX.SmartGPIO.PinStatus.Low
                End If
                If ST4_PT(18) = 1 Then       '구역밸브7
                    from.S_GPIO_E.Data2 = SmartX.SmartGPIO.PinStatus.High
                    from.img_AreaPort.Image = My.Resources.img_Area7
                    from.img_AreaPort.Location = New Point(326, 409)
                    from.img_AreaPort.Visible = True
                Else
                    from.S_GPIO_E.Data2 = SmartX.SmartGPIO.PinStatus.Low
                End If
                If ST4_PT(19) = 1 Then       '구역밸브8
                    from.S_GPIO_E.Data3 = SmartX.SmartGPIO.PinStatus.High
                    from.img_AreaPort.Image = My.Resources.img_Area8
                    from.img_AreaPort.Location = New Point(364, 409)
                    from.img_AreaPort.Visible = True
                Else
                    from.S_GPIO_E.Data3 = SmartX.SmartGPIO.PinStatus.Low
                End If

                If ST4_PT(20) = 1 Then       '구역밸브9
                    from.S_GPIO_G.Data0 = SmartX.SmartGPIO.PinStatus.High
                    from.img_AreaPort.Image = My.Resources.img_Area9
                    from.img_AreaPort.Location = New Point(402, 409)
                    from.img_AreaPort.Visible = True
                Else
                    from.S_GPIO_G.Data0 = SmartX.SmartGPIO.PinStatus.Low
                End If
                If ST4_PT(21) = 1 Then       '구역밸브10
                    from.S_GPIO_G.Data1 = SmartX.SmartGPIO.PinStatus.High
                    from.img_AreaPort.Image = My.Resources.img_Area10
                    from.img_AreaPort.Location = New Point(440, 409)
                    from.img_AreaPort.Visible = True
                Else
                    from.S_GPIO_G.Data1 = SmartX.SmartGPIO.PinStatus.Low
                End If
                If ST4_PT(22) = 1 Then       '구역밸브11
                    from.S_GPIO_G.Data2 = SmartX.SmartGPIO.PinStatus.High
                    from.img_AreaPort.Image = My.Resources.img_Area11
                    from.img_AreaPort.Location = New Point(478, 409)
                    from.img_AreaPort.Visible = True
                Else
                    from.S_GPIO_G.Data2 = SmartX.SmartGPIO.PinStatus.Low
                End If
                If ST4_PT(23) = 1 Then       '구역밸브12
                    from.S_GPIO_G.Data3 = SmartX.SmartGPIO.PinStatus.High
                    from.img_AreaPort.Image = My.Resources.img_Area12
                    from.img_AreaPort.Location = New Point(516, 409)
                    from.img_AreaPort.Visible = True
                Else
                    from.S_GPIO_G.Data3 = SmartX.SmartGPIO.PinStatus.Low
                End If
            Else
                If test_bit2 = 0 Then
                    'from.MDLE2_00.Visible = False '[phg] 이미 사용 방법  ..?

                    from.S_GPIO_C.Data0 = SmartX.SmartGPIO.PinStatus.Low
                    from.S_GPIO_C.Data1 = SmartX.SmartGPIO.PinStatus.Low
                    from.S_GPIO_C.Data2 = SmartX.SmartGPIO.PinStatus.Low
                    from.S_GPIO_C.Data3 = SmartX.SmartGPIO.PinStatus.Low

                    from.S_GPIO_E.Data0 = SmartX.SmartGPIO.PinStatus.Low
                    from.S_GPIO_E.Data1 = SmartX.SmartGPIO.PinStatus.Low
                    from.S_GPIO_E.Data2 = SmartX.SmartGPIO.PinStatus.Low
                    from.S_GPIO_E.Data3 = SmartX.SmartGPIO.PinStatus.Low

                    from.S_GPIO_G.Data0 = SmartX.SmartGPIO.PinStatus.Low
                    from.S_GPIO_G.Data1 = SmartX.SmartGPIO.PinStatus.Low
                    from.S_GPIO_G.Data2 = SmartX.SmartGPIO.PinStatus.Low
                    from.S_GPIO_G.Data3 = SmartX.SmartGPIO.PinStatus.Low
                End If
            End If
        Catch exp As Exception

        End Try
    End Sub
    Sub cnv_port()   ' '포트


        port_da(0) = &H0
        port_da(1) = &H0
        port_da(2) = &H0

        Select Case ST4_PT(0)               ''원수모터
            Case 0 : port_da(0) = port_da(0) And &HFC           '정지
            Case 1 : port_da(0) = &H1                           '작동                                                                                                  '                                           
        End Select
        Select Case ST4_PT(1)               ''공급모터
            Case 0 : port_da(0) = port_da(0) And &HFD           '정지
            Case 1 : port_da(0) = port_da(0) Or &H2                            '작동                                                                                                  '                                           
        End Select
        Select Case ST4_PT(3)               '교반기
            Case 0 : port_da(0) = port_da(0) And &HFB           '정지
            Case 1 : port_da(0) = port_da(0) Or &H4                           '작동                                                                                                  '                                           
            Case 2 : port_da(0) = port_da(0) Or &H4                           '작동   
        End Select
        Select Case ST4_PT(24)               ''자화기   지역-3         
            Case 0 : port_da(0) = port_da(0) And &HF7           '정지
            Case 1 : port_da(0) = port_da(0) Or &H8                           '작동                                                                                                  '                                           
        End Select
        Select Case ST4_PT(4)               ''순환밸브  지역-1
            Case 0 : port_da(0) = port_da(0) And &HEF           '정지
            Case 1 : port_da(0) = port_da(0) Or &H10                           '작동                                                                                                  '                                           
        End Select
        Select Case ST4_PT(5)               ''공급밸브  지역-2
            Case 0 : port_da(0) = port_da(0) And &HDF           '정지
            Case 1 : port_da(0) = port_da(0) Or &H20                           '작동                                                                                                  '                                           
        End Select
        Select Case ST4_PT(6)               ''퇴수밸브
            Case 0 : port_da(0) = port_da(0) And &HBF           '정지
            Case 1 : port_da(0) = port_da(0) Or &H40                           '작동                                                                                                  '                                           
        End Select
        Select Case ST4_PT(7)               ''산소밸브
            Case 0 : port_da(0) = port_da(0) And &H7F           '정지
            Case 1 : port_da(0) = port_da(0) Or &H80                           '작동                                                                                                  '                                           
        End Select

        Select Case ST4_PT(8)               ''양액밸브1
            Case 0 : port_da(1) = port_da(1) And &HFC           '정지
            Case 1 : port_da(1) = &H1                           '작동                                                                                                  '                                           
        End Select
        Select Case ST4_PT(9)               ''양액밸브2
            Case 0 : port_da(1) = port_da(1) And &HFD           '정지
            Case 1 : port_da(1) = port_da(1) Or &H2                           '작동                                                                                                  '                                           
        End Select
        Select Case ST4_PT(10)               ''양액밸브3
            Case 0 : port_da(1) = port_da(1) And &HFB           '정지
            Case 1 : port_da(1) = port_da(1) Or &H4                           '작동                                                                                                  '                                           
        End Select
        Select Case ST4_PT(11)               '양액밸브4
            Case 0 : port_da(1) = port_da(1) And &HF7           '정지
            Case 1 : port_da(1) = port_da(1) Or &H8                           '작동                                                                                                  '                                           
        End Select

        Select Case ST4_PT(12)               ''구역밸브1
            Case 0 : port_da(1) = port_da(1) And &HEF           '정지
            Case 1 : port_da(1) = port_da(1) Or &H10                           '작동                                                                                                  '                                           
        End Select
        Select Case ST4_PT(13)               ''구역밸브2
            Case 0 : port_da(1) = port_da(1) And &HDF           '정지
            Case 1 : port_da(1) = port_da(1) Or &H20                           '작동                                                                                                  '                                           
        End Select
        Select Case ST4_PT(14)               '구역밸브3
            Case 0 : port_da(1) = port_da(1) And &HBF           '정지
            Case 1 : port_da(1) = port_da(1) Or &H40                           '작동                                                                                                  '                                           
        End Select
        Select Case ST4_PT(15)               ''구역밸브4
            Case 0 : port_da(1) = port_da(1) And &H7F           '정지
            Case 1 : port_da(1) = port_da(1) Or &H80                           '작동                                                                                                  '                                           
        End Select

        Select Case ST4_PT(16)               ''구역밸브5
            Case 0 : port_da(2) = port_da(2) And &HFC           '정지
            Case 1 : port_da(2) = &H1                           '작동                                                                                                  '                                           
        End Select
        Select Case ST4_PT(17)               '구역밸브6
            Case 0 : port_da(2) = port_da(2) And &HFD           '정지
            Case 1 : port_da(2) = port_da(2) Or &H2                           '작동                                                                                                  '                                           
        End Select
        Select Case ST4_PT(18)               ''구역밸브7
            Case 0 : port_da(2) = port_da(2) And &HFB           '정지
            Case 1 : port_da(2) = port_da(2) Or &H4                           '작동                                                                                                  '                                           
        End Select
        Select Case ST4_PT(19)               ''구역밸브8
            Case 0 : port_da(2) = port_da(2) And &HF7           '정지
            Case 1 : port_da(2) = port_da(2) Or &H8                           '작동                                                                                                  '                                           
        End Select
        Select Case ST4_PT(20)               ''구역밸브9
            Case 0 : port_da(2) = port_da(2) And &HEF           '정지
            Case 1 : port_da(2) = port_da(2) Or &H10                           '작동                                                                                                  '                                           
        End Select
        Select Case ST4_PT(21)               ''10
            Case 0 : port_da(2) = port_da(2) And &HDF           '정지
            Case 1 : port_da(2) = port_da(2) Or &H20                           '작동                                                                                                  '                                           
        End Select
        Select Case ST4_PT(22)               ''11
            Case 0 : port_da(2) = port_da(2) And &HBF           '정지
            Case 1 : port_da(2) = port_da(2) Or &H40                           '작동                                                                                                  '                                           
        End Select
        Select Case ST4_PT(23)               ''12
            Case 0 : port_da(2) = port_da(2) And &H7F           '정지
            Case 1 : port_da(2) = port_da(2) Or &H80                           '작동                                                                                                  '                                           
        End Select

    End Sub
    Sub mix_port()   ' '교반기포트

        Try
            If mix_bit = 0 Then

                ST4_PT(3) = 0

            Else
                If S0ST_BT1 = 1 Then GoTo aas
                If Not mix_off = 0 Then Return
                If ST4_PT(3) = 0 Then       '교반기
                    mix_on = ud_SetValve_agitator(2)
                    ST4_PT(3) = 1
                Else
                    If mix_on = 0 Then
                        ST4_PT(3) = 0
                        mix_off = ud_SetValve_agitator(3)

                    End If
                End If
            End If
            Return

aas:
            ST4_PT(3) = 0

        Catch exp As Exception
            ST4_PT(3) = 0
            exp.ToString()
        End Try
    End Sub
    Sub wat_cnv()
        Dim i1 As Integer

        wat_tim(0) = 0
        Try
            i1 = wat_old2         '
            'If i1 < 50 Then
            '    wat_tim(0) = 0
            '    ST1LT1(3) = 0
            'Else
            If i1 > 220 Then
                ST1LT1(3) = wat_old2
                wat_tim(0) = -2
            Else
                If i1 > 160 Then
                    ST1LT1(3) = wat_old2
                    wat_tim(0) = -1
                Else
                    If i1 > 120 Then
                        ST1LT1(3) = wat_old2
                        wat_tim(0) = 0
                    Else
                        If i1 > 80 Then
                            ST1LT1(3) = wat_old2
                            wat_tim(0) = +1
                        Else
                            wat_tim(0) = +2
                            ST1LT1(3) = wat_old2
                        End If
                    End If
                End If
            End If
            'End If

        Catch exp As Exception
            wat_tim(0) = 0
            ST1LT1(3) = 0
            exp.ToString()
        End Try
    End Sub
    Sub vb_out()
        Dim k As Integer, i As Integer, keyValue As Integer
        Dim z As Integer = 0

        If vb_bit = 1 Then  '원수/양액구분
           
            If gu_no = 0 Then
                i = 0
                keyValue = 1
            Else
                i = gu_no - 1
                keyValue = gu_no
            End If

            vb_cnv1()



            Dim key As String = "Area" + keyValue.ToString


            If areaSetDataList(key).ECAline = True Then      'EC-A 구역설정 ec a라인 체크 
                vb_out1()
            Else
                ST4_PT(8) = 0
            End If

            If areaSetDataList(key).ECBline = True Then      'EC-b '[phg]   ec b라인 체크 
                vb_out2()
            Else
                ST4_PT(9) = 0
            End If

            If areaSetDataList(key).PhCline = True Then      'PH-C '[phg]  ph c라인 체크
                vb_cnv3()
                vb_out3()
            Else
                ST4_PT(10) = 0
            End If

            If etc_SetBase = False Then               '양액복수선택
                vb_cnv5()
                If MODULE1.radio_SetBase(3) = 1 Then               '앑카리사용 '[phg] 기존꺼와 다름
                    If areaSetDataList(key).PhDline = True Then      'PH-D
                        vb_cnv4()
                        If vb_con(4) = 0 Then
                            ST4_PT(11) = 0
                        Else
                            vb_out4()
                        End If
                    Else
                        ST4_PT(11) = 0
                    End If

                ElseIf MODULE1.radio_SetBase(3) = 2 Then  '별도 사용

                    If cb_SetBaseAreaControl = False Then
                        If radio_Set_EtcLine_D = 0 Then                 ' 1지역
                            vb_out4_2()
                        Else
                            ST4_PT(11) = 0
                        End If
                    Else
                        If radio_Set_EtcLine_D = 0 Then                 ' 1지역

                            If gu_no <= Base_SettingValue.Area2 Then
                                vb_out4_2()
                            Else
                                ST4_PT(11) = 0
                            End If

                        ElseIf radio_Set_EtcLine_D = 1 Then             '2지역

                            If gu_no > Base_SettingValue.Area2 And gu_no <= Base_SettingValue.Area2 + Base_SettingValue.Area3 Then
                                vb_out4_2()
                            Else
                                ST4_PT(11) = 0
                            End If

                        ElseIf radio_Set_EtcLine_D = 2 Then             '1~2지역

                            If gu_no <= Base_SettingValue.Area2 + Base_SettingValue.Area3 Then
                                vb_out4_2()
                            Else
                                ST4_PT(11) = 0
                            End If

                        ElseIf radio_Set_EtcLine_D = 3 Then             '1~2지역 사용안함
                            ST4_PT(11) = 0
                        End If
                    End If

                Else                                            ' d라인 사용안함
                    ST4_PT(11) = 0
                End If


                If MODULE1.radio_SetBase(4) = 1 Then

                    If cb_SetBaseAreaControl = False Then

                        If radio_Set_EtcLine_E = 0 Then
                            vb_out5()
                        Else
                            ST4_PT(7) = 0
                        End If
                    Else

                        If radio_Set_EtcLine_E = 0 Then         ' 1지역
                            If gu_no <= Base_SettingValue.Area2 Then
                                vb_out5()
                            Else
                                ST4_PT(7) = 0
                            End If
                        ElseIf radio_Set_EtcLine_E = 1 Then     '2지역
                            If gu_no > Base_SettingValue.Area2 And gu_no <= Base_SettingValue.Area2 + Base_SettingValue.Area3 Then
                                vb_out5()
                            Else
                                ST4_PT(7) = 0
                            End If
                        ElseIf radio_Set_EtcLine_E = 2 Then     '1~2지역
                            If gu_no <= Base_SettingValue.Area2 + Base_SettingValue.Area3 Then
                                vb_out5()
                            Else
                                ST4_PT(7) = 0
                            End If
                        ElseIf radio_Set_EtcLine_E = 3 Then     '1~2지역 사용안함
                            ST4_PT(7) = 0
                        End If
                    End If

                Else
                    ST4_PT(7) = 0
                End If


            Else
                If areaSetDataList(key).ECDline = True Then      'D-A2 '[phg] 변수 통합 ....
                    vb_out4_1()
                Else
                    ST4_PT(11) = 0
                End If

                If areaSetDataList(key).ECEline = True Then      'E-B2
                    vb_out5_1()
                Else
                    ST4_PT(7) = 0
                End If
            End If


        Else                    '원수로 지연
            For k = 7 To 11             '
                ST4_PT(k) = 0
            Next k

            For k = 0 To 5             '
                on_cnt(k) = 0
                off_cnt(k) = 0
            Next k
        End If
        Exit Sub
      
    End Sub
    Sub vb_cnv1() '1번-(ec)      다이렉트방식

        Dim j1 As Single, j2 As Single, i2 As Single, k As Integer, keyValue As Integer
        Dim K1 As Single, K5 As Integer                   '
        Dim K4 As Integer, z As Integer, x1 As Single


        If gu_no = 0 Then
            k = 0
            keyValue = 1
        Else
            k = gu_no - 1
            keyValue = gu_no
        End If
        z = 0

        Try
            sec_cnv(z, k)

            i2 = Val(Format(temp_a(3), "#0.00"))                 '현재ec###########

            Dim key As String = "Area" + keyValue.ToString

            If keyValue <= ud_SetBase(1) Then
                K1 = Val(Format(((areaSetDataList(key).ECValue + vnt_cp_A(2))), "#0.00"))      '설정EC '
            Else
                K1 = Val(Format(((areaSetDataList(key).ECValue + vnt_cp_B(2))), "#0.00"))      '설정EC '
            End If


            j1 = Val(Format(K1 - 0.15, "0.00"))     '설정EC
            j2 = Val(Format(K1 + 0.15, "0.00"))     '설정EC
            K5 = 0   '[phg] 모르겟음
            x1 = K1 / 10
            If x1 > 0.2 Then x1 = 0.2


            If pv_no = 0 Then           '타이렉트방식/혼합통방식구분
                K4 = 120    '대기시간 기본값  
                If (K1 + 0.2) <= i2 Then                       '매우높다       '
                    K4 = 30    '갱신시간 기본값 
                Else
                    If (K1 + 0.15) <= i2 Then                       '매우높다       '
                        K4 = 60    '갱신시간 기본값 
                    End If
                End If
            Else
                K4 = 50     '대기시간 기본값  
                If (K1 + 0.5) <= i2 Then                       '매우높다       '
                    K4 = 15    '갱신시간 기본값 
                Else
                    If (K1 + 0.15) <= i2 Then                       '매우높다       '
                        K4 = 30    '갱신시간 기본값 
                    End If
                End If
            End If



            If gu_cnt = 1 Then '지연중인가?
                '--------------------------------------------------------
                If oldv_bit(0) = 0 Then      '지연처음인가?
                    oldv_bit(0) = 1
                    old_th(3) = K1
                    If old_sv(k) = 0 Then old_sv(k) = vel_cnt2(0)
                    If old_sv(k) >= 1 And old_sv(k) < 30 Then vb_con0(1) = old_sv(k)
                Else

                    vb_con(1) = 4 - (K5 / 2) '- wat_tim(0)     '대기시간 기본값  

                    If i2 >= (K1 - 0.1) Then     '현재값이설정값보다크면 밸브작동정지   
                        vb_con0(1) = -1
                    End If
                End If

            Else
                If oldv_bit(0) = 1 Then      '지연끝인가?
                    oldv_bit(0) = 0
                    If old_sv(k) >= 1 And old_sv(k) < 30 Then vb_con0(1) = old_sv(k)
                End If
                '__________________
                If old_th(3) >= j1 And old_th(3) <= j2 Then     '표시값이설정값과비슷하면 이전값갱신
                Else
                    If i2 >= (j1 + 0.1) And i2 <= (j2 - 0.1) Then     '현재값이설정값과비슷하면 이전값갱신
                        old_th(3) = i2
                    End If
                End If
                '___________________201604
                j1 = Val(Format(K1 - 0.1, "0.00"))     '설정EC
                j2 = Val(Format(K1 + 0.05, "0.00"))     '설정EC

                If i2 >= j1 And i2 <= j2 Then     '현재값이설정값과비슷하면 이전값갱신

                    If old_tm(0) > 4 Then
                        If vb_con0(1) >= 1 And vb_con0(1) < 30 Then old_sv(k) = vb_con0(1)
                        old_tm(0) = 0
                    Else
                        old_tm(0) = old_tm(0) + 1
                    End If
                Else
                    old_tm(0) = 0
                End If

                j1 = Val(Format(K1 - 0.06, "0.00"))     '설정EC
                j2 = Val(Format(K1 + 0.03, "0.00"))     '설정EC

                vb_con(1) = (4 - (K5 / 2)) + wat_tim(0)   '대기시간 기본값  

                If vb_con(1) < 1 Then vb_con(1) = 1
                If vb_con(1) > 10 Then vb_con(1) = 10

                If vb_con0(1) < 1 Then vb_con0(1) = old_sv(k)
                If vb_con0(1) > 20 Then vb_con0(1) = 20
                If i2 >= j1 And i2 <= j2 Then     '현재값이설정값과비슷하면 이전값갱신   
                    old_set(0) = 0
                Else
                    If i2 > K1 Then     '현재값이설정값보다크다   
                        old_set(0) = ((i2 * 10) - (K1 * 10))     '현재-설정값=
                    Else
                        old_set(0) = ((K1 * 10) - (i2 * 10))     '현재-설정값=
                    End If
                    If old_set(0) > 6 Then
                        old_set(0) = 6
                    End If


                    If vel_cnt(0) >= K4 Then
                        vel_cnt(0) = 0

                        If i2 > K1 Then     '현재값이설정값보다크다   
                            vb_con0(1) = vb_con0(1) - 1
                        Else
                            vb_con0(1) = vb_con0(1) + 1
                        End If

                        If vb_con0(1) >= vb_f(0) Then  '40 Then
                            vb_con0(1) = vb_f(0) '39
                        Else
                            If vb_con0(1) < vb_r(0) Then      '1 Then
                                vb_con0(1) = vb_r(0)              '1
                            End If
                        End If

                        If pv_no = 0 Then           '타이렉트방식/혼합통방식구분
                            If (K1 + 0.2) <= i2 Then                       '매우높다       '
                                If old_sv(k) > 2 Then old_sv(k) = old_sv(k) - 1
                            End If
                        Else
                            If (K1 + 0.3) <= i2 Then                       '매우높다       '
                                If old_sv(k) > 2 Then old_sv(k) = old_sv(k) - 1
                            End If
                        End If

                    Else
                        vel_cnt(0) = vel_cnt(0) + ((0.5 + old_set(0)) / 2)
                    End If

                End If

                If pv_no = 0 Then           '타이렉트방식/혼합통방식구분

                    If (K1 + x1) <= i2 Then vb_con0(1) = -1
                Else

                    If (K1 + x1 + 0.1) <= i2 Then vb_con0(1) = -1
                End If
            End If

        Catch exp As Exception
            vb_con(1) = 5
            vb_con0(1) = 1
            exp.ToString()
        End Try
    End Sub
    Sub sec_cnv(ByVal z As Integer, ByVal k As Integer)
        Dim i5 As Integer, i As Integer
        '                                                 10            1.5                      '20                                     30                                      40
        ' Dim w1() As Integer = {1, 1, 2, 2, 3, 3, 4, 4, 5, 5, 6, 6, 7, 7, 8, 8, 9, 9, 10, 10, 11, 11, 12, 12, 13, 13, 14, 14, 15, 15, 16, 16, 17, 17, 18, 18, 19, 19, 20, 20, 20, 20}
        i = (radio_SetValve(1) + 1) * 4
        vel_cnt2(0) = 0

        Dim key As String = "Area" + (k + 1).ToString


        i5 = (areaSetDataList(key).ECValue * 10) / 3            '설정EC '[phg] 기존꺼와 다름  ec 밸브 속도

        If i5 < 20 Then
            vel_cnt2(0) = i5
        Else
            vel_cnt2(0) = 20
        End If
        vb_f(0) = vel_cnt2(0) + i
        vb_r(0) = vel_cnt2(0) - i
        If vb_r(0) < 1 Then vb_r(0) = 1
    End Sub
    Sub sec_cnv1(ByVal z As Integer, ByVal k As Integer)
        Dim i1 As Integer, i As Integer   '30  31  32  33  34   35  36 37  38  39  40  41  42  43  44  45  46  47  48  49  50  51  52  53  54  55  56  57  58  59  60  61 62 63 64 65 66 67 68
        ' Dim w1() As Integer = {20, 20, 20, 20, 20, 20, 20, 20, 20, 20, 20, 19, 19, 18, 18, 17, 17, 16, 16, 15, 15, 14, 14, 13, 13, 12, 12, 11, 11, 10, 10, 9, 8, 7, 6, 5, 4, 3, 2, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1}
        i = 5
        Dim key As String = "Area" + (k + 1).ToString


        i1 = 25 - (areaSetDataList(key).PhValue * 10) / 3 '[phg] 기존꺼와 다름 ph 밸브 속도
        If i1 < 1 Then i1 = 1
        vel_cnt2(3) = 0
        If i1 < 15 Then
            vel_cnt2(3) = i1
        Else
            vel_cnt2(3) = 15
        End If
        vb_f(1) = vel_cnt2(3) + i
        vb_r(1) = vel_cnt2(3) - i
        If vb_r(1) < 1 Then vb_r(1) = 1
    End Sub

    Sub vb_out1()        'a번양액
        If Not off_cnt(0) = 0 Then GoTo as_q
        If ST4_PT(8) = 0 Then
            If vb_con0(1) >= 0 And vb_con0(1) < 40 Then
                ST4_PT(8) = 1
                on_cnt(0) = vb_con0(1)          '작동시간
            End If

        Else
            If on_cnt(0) = 0 Then
                ST4_PT(8) = 0
                off_cnt(0) = vb_con(1)      '대기시간
            Else
                If on_cnt(0) > 0 Then on_cnt(0) = on_cnt(0) - 1
            End If
        End If
        Exit Sub
as_q:
        If off_cnt(0) > 0 Then off_cnt(0) = off_cnt(0) - 1
        ST4_PT(8) = 0
    End Sub
    Sub vb_out2()        'b번양액
        If Not off_cnt(1) = 0 Then GoTo as_q
        If ST4_PT(9) = 0 Then
            If vb_con0(1) >= 0 And vb_con0(1) < 40 Then
                ST4_PT(9) = 1
                on_cnt(1) = vb_con0(1)          '작동시간

            End If
        Else
            If on_cnt(1) = 0 Then
                ST4_PT(9) = 0
                off_cnt(1) = vb_con(1)      '대기시간
            Else
                If on_cnt(1) > 0 Then on_cnt(1) = on_cnt(1) - 1
            End If
        End If
        Exit Sub
as_q:
        If off_cnt(1) > 0 Then off_cnt(1) = off_cnt(1) - 1
        ST4_PT(9) = 0
    End Sub

    Sub vb_cnv3() '3번-산(ph)
        Dim j1 As Single, j2 As Single, i2 As Single, k As Integer
        Dim K1 As Single, K5 As Integer                       '
        Dim K4 As Integer
        Dim z As Integer = 0
        Dim keyValue As Integer

        If gu_no = 0 Then
            k = 0
            keyValue = 1
        Else
            k = gu_no - 1
            keyValue = gu_no
        End If
      
        Try
            sec_cnv1(z, k)

            Dim key As String = "Area" + keyValue.ToString

            i2 = Val(Format(temp_a(4), "#0.00"))                 '현재ph###########
            K1 = (areaSetDataList(key).PhValue * 100) / 100      '설정ph '[phg] 기존꺼와 다름
            j1 = Val(Format(K1 - 0.15, "0.00"))     '설정ph
            j2 = Val(Format(K1 + 0.15, "0.00"))     '설정ph


            If pv_no = 0 Then           '타이렉트방식/혼합통방식구분
                K4 = 120    '갱신시간 기본값  
                If (K1 - 0.2) >= i2 Then                       '매우높다    
                    K4 = 30    '갱신시간 기본값 
                Else
                    If (K1 - 0.15) >= i2 Then                       '매우높다    
                        K4 = 60    '갱신시간 기본값 
                    End If
                End If
            Else
                K4 = 50     '갱신시간 기본값  
                If (K1 - 0.8) >= i2 Then                       '매우높다    
                    K4 = 20    '갱신시간 기본값 
                Else
                    If (K1 - 0.15) >= i2 Then                       '매우높다    
                        K4 = 30    '갱신시간 기본값 
                    End If
                End If
            End If

            K5 = 0 '[phg] 잘모르겟음



            If gu_cnt = 1 Then '지연중인가?
                '--------------------------------------------------------
                If oldv_bit(3) = 0 Then      '지연처음인가?
                    oldv_bit(3) = 1

                    old_th(4) = K1
                    If old_sph(k) = 0 Then old_sph(k) = vel_cnt2(3)
                    If old_sph(k) >= 1 And old_sph(k) < 20 Then vb_con0(3) = old_sph(k)

                Else
                    vb_con(3) = 4 + (K5 / 2) '- wat_tim(0)     '대기시간 기본값  
                    If i2 <= (K1 + 0.1) Then     '현재값이설정값보다크면 밸브작동정지   
                        vb_con0(3) = -1
                    End If
                End If

            Else
                If oldv_bit(3) = 1 Then      '지연끝인가?
                    oldv_bit(3) = 0
                    If old_sph(k) >= 1 And old_sph(k) < 20 Then vb_con0(3) = old_sph(k)
                End If

                '____________________________________
                If old_th(4) >= j1 And old_th(4) <= j2 Then     '표시값이설정값과비슷하면 이전값갱신*******
                Else
                    If i2 >= (j1 + 0.1) And i2 <= (j2 - 0.1) Then     '현재값이설정값과비슷하면 이전값갱신

                        old_th(4) = i2
                    End If
                End If
                '_________________________________

                j1 = Val(Format(K1 - 0.03, "0.00"))     '설정ph
                j2 = Val(Format(K1 + 0.1, "0.00"))     '설정ph

                If i2 >= j1 And i2 <= j2 Then     '현재값이설정값과비슷하면 이전값갱신

                    If old_tm(1) > 5 Then
                        If vb_con0(3) >= 1 And vb_con0(3) < 20 Then old_sph(k) = vb_con0(3)
                        old_tm(1) = 0
                    Else
                        old_tm(1) = old_tm(1) + 1
                    End If
                Else
                    old_tm(1) = 0
                End If

                j1 = Val(Format(K1 - 0.02, "0.00"))     '설정ph
                j2 = Val(Format(K1 + 0.06, "0.00"))     '설정ph
                vb_con(3) = (4 + (K5 / 2)) + wat_tim(0)    '대기시간 기본값  
                If vb_con(3) < 1 Then vb_con(3) = 1
                If vb_con(3) > 10 Then vb_con(3) = 10

                If vb_con0(3) < 1 Then vb_con0(3) = old_sph(k)
                If vb_con0(3) > 20 Then vb_con0(3) = 20
                If i2 >= j1 And i2 <= j2 Then     '현재값이설정값과비슷하면 이전값갱신   
                    old_set(3) = 0
                Else
                    If i2 > K1 Then     '현재값이설정값보다크다   
                        old_set(3) = ((i2 * 10) - (K1 * 10))     '현재-설정값=
                    Else
                        old_set(3) = ((K1 * 10) - (i2 * 10))     '현재-설정값=
                    End If
                    If old_set(3) > 6 Then
                        old_set(3) = 6
                    End If

                    If vel_cnt(1) >= K4 Then
                        vel_cnt(1) = 0

                        If i2 > K1 Then     '현재값이설정값보다크다   
                            vb_con0(3) = vb_con0(3) + 1
                        Else
                            vb_con0(3) = vb_con0(3) - 1
                        End If

                        If vb_con0(3) >= vb_f(1) Then  '40 Then
                            vb_con0(3) = vb_f(1) '39
                        Else
                            If vb_con0(3) < vb_r(1) Then      '1 Then
                                vb_con0(3) = vb_r(1)              '1
                            End If
                        End If
                        If pv_no = 0 Then           '타이렉트방식/혼합통방식구분
                            If (K1 - 0.2) >= i2 Then                       '매우높다    
                                If old_sph(k) > 2 Then old_sph(k) = old_sph(k) - 1
                            End If
                        Else
                            If (K1 - 0.3) >= i2 Then                       '매우높다    
                                If old_sph(k) > 2 Then old_sph(k) = old_sph(k) - 1
                            End If
                        End If
                    Else
                        vel_cnt(1) = vel_cnt(1) + ((0.5 + old_set(3)) / 2)
                    End If

                    ''''''''''''''''''''''''''''''''
                End If  '
                If pv_no = 0 Then           '타이렉트방식/혼합통방식구분
                    If (K1 - 0.15) >= i2 Then                       '매우높다    
                        vb_con0(3) = -1
                    Else
                        If (K1 - 0.1) >= i2 Then                       '매우높다    
                            vb_con0(3) = 0
                            vb_con(3) = 6
                        End If
                    End If
                Else
                    If (K1 - 0.2) >= i2 Then                       '매우높다    
                        vb_con0(3) = -1
                    Else
                        If (K1 - 0.15) >= i2 Then                       '매우높다    
                            vb_con0(3) = 0
                            vb_con(3) = 6
                        End If
                    End If
                End If
            End If
            If Arl_ph = 1 Then vb_con0(3) = -1

        Catch exp As Exception
            vb_con(3) = 10
            vb_con0(3) = 1
            exp.ToString()
        End Try
    End Sub
    Sub vb_out3() '3번양액

        If Not off_cnt(2) = 0 Then GoTo as_q
        If ST4_PT(10) = 0 Then
            If vb_con0(3) >= 0 And vb_con0(3) < 40 Then
                ST4_PT(10) = 1
                on_cnt(2) = vb_con0(3)          '작동시간
            End If
        Else
            If on_cnt(2) = 0 Then
                ST4_PT(10) = 0
                off_cnt(2) = vb_con(3)      '대기시간
            Else
                If on_cnt(2) > 0 Then on_cnt(2) = on_cnt(2) - 1
            End If
        End If
        Exit Sub
as_q:
        If off_cnt(2) > 0 Then off_cnt(2) = off_cnt(2) - 1
        ST4_PT(10) = 0
    End Sub
    Sub vb_cnv4() '4번-알카리(ph)


        'Dim j1 As Single, j2 As Single, i2 As Single, k As Integer
        'Dim K1 As Single, K5 As Integer                       '
        'Dim K4 As Integer
        'Dim z As Integer = 0
        'Dim keyValue As Integer

        'If gu_no = 0 Then
        '    k = 0
        '    keyValue = 1
        'Else
        '    k = gu_no - 1
        '    keyValue = gu_no
        'End If

        'Try
        '    sec_cnv1(z, k)

        '    Dim key As String = "Area" + keyValue.ToString

        '    i2 = Val(Format(temp_a(4), "#0.00"))                 '현재ph###########
        '    K1 = (areaSetDataList(key).PhValue * 100) / 100      '설정ph '[phg] 기존꺼와 다름
        '    j1 = Val(Format(K1 - 0.15, "0.00"))     '설정ph
        '    j2 = Val(Format(K1 + 0.15, "0.00"))     '설정ph


        '    If pv_no = 0 Then           '타이렉트방식/혼합통방식구분
        '        K4 = 120    '갱신시간 기본값  
        '        If (K1 - 0.2) <= i2 Then                       '매우높다    
        '            K4 = 30    '갱신시간 기본값 
        '        Else
        '            If (K1 - 0.15) <= i2 Then                       '매우높다    
        '                K4 = 60    '갱신시간 기본값 
        '            End If
        '        End If
        '    Else
        '        K4 = 50     '갱신시간 기본값  
        '        If (K1 - 0.8) <= i2 Then                       '매우높다    
        '            K4 = 20    '갱신시간 기본값 
        '        Else
        '            If (K1 - 0.15) <= i2 Then                       '매우높다    
        '                K4 = 30    '갱신시간 기본값 
        '            End If
        '        End If
        '    End If

        '    K5 = 0 '[phg] 잘모르겟음



        '    If gu_cnt = 1 Then '지연중인가?
        '        '--------------------------------------------------------
        '        If Testoldv_bit(3) = 0 Then      '지연처음인가?
        '            Testoldv_bit(3) = 1

        '            Testold_th(4) = K1
        '            If old_sph(k) = 0 Then old_sph(k) = vel_cnt2(3)
        '            If old_sph(k) >= 1 And old_sph(k) < 20 Then vb_con0(4) = old_sph(k)

        '        Else
        '            vb_con(4) = 4 + (K5 / 2) '- wat_tim(0)     '대기시간 기본값  
        '            If i2 >= (K1 + 0.1) Then     '현재값이설정값보다크면 밸브작동정지   
        '                vb_con0(4) = -1
        '            End If

        '        End If

        '    Else
        '        If Testoldv_bit(3) = 1 Then      '지연끝인가?
        '            Testoldv_bit(3) = 0
        '            If old_sph(k) >= 1 And old_sph(k) < 20 Then vb_con0(4) = old_sph(k)

        '        End If

        '        '____________________________________
        '        If Testold_th(4) >= j1 And Testold_th(4) <= j2 Then     '표시값이설정값과비슷하면 이전값갱신*******
        '        Else
        '            If i2 >= (j1 + 0.1) And i2 <= (j2 - 0.1) Then     '현재값이설정값과비슷하면 이전값갱신

        '                Testold_th(4) = i2
        '            End If
        '        End If
        '        '_________________________________

        '        j1 = Val(Format(K1 - 0.03, "0.00"))     '설정ph
        '        j2 = Val(Format(K1 + 0.1, "0.00"))     '설정ph

        '        If i2 >= j1 And i2 <= j2 Then     '현재값이설정값과비슷하면 이전값갱신

        '            If Testold_tm(1) > 5 Then
        '                If vb_con0(4) >= 1 And vb_con0(4) < 20 Then old_sph(k) = vb_con0(4)
        '                Testold_tm(1) = 0

        '            Else
        '                Testold_tm(1) = Testold_tm(1) + 1
        '            End If
        '        Else
        '            Testold_tm(1) = 0
        '        End If

        '        j1 = Val(Format(K1 - 0.02, "0.00"))     '설정ph
        '        j2 = Val(Format(K1 + 0.06, "0.00"))     '설정ph
        '        vb_con(4) = (4 + (K5 / 2)) + wat_tim(0)    '대기시간 기본값  

        '        If vb_con(4) < 1 Then vb_con(4) = 1
        '        If vb_con(4) > 10 Then vb_con(4) = 10

        '        If vb_con0(4) < 1 Then vb_con0(4) = old_sph(k)
        '        If vb_con0(4) > 20 Then vb_con0(4) = 20

        '        If i2 >= j1 And i2 <= j2 Then     '현재값이설정값과비슷하면 이전값갱신   
        '            Testold_set(3) = 0
        '        Else
        '            If i2 > K1 Then     '현재값이설정값보다크다   
        '                Testold_set(3) = ((i2 * 10) - (K1 * 10))     '현재-설정값=
        '            Else
        '                Testold_set(3) = ((K1 * 10) - (i2 * 10))     '현재-설정값=
        '            End If
        '            If Testold_set(3) > 6 Then
        '                Testold_set(3) = 6
        '            End If

        '            If Testvel_cnt(1) >= K4 Then
        '                Testvel_cnt(1) = 0

        '                If i2 < K1 Then     '현재값이설정값보다크다   
        '                    vb_con0(4) = vb_con0(4) + 1
        '                    textTset6 = "///1/" + "/" + vb_con0(4).ToString
        '                Else
        '                    vb_con0(4) = vb_con0(4) - 1
        '                    textTset6 = "///2/" + "/" + vb_con0(4).ToString
        '                End If

        '                If vb_con0(4) >= vb_f(1) Then  '40 Then
        '                    vb_con0(4) = vb_f(1) '39
        '                    textTset6 = "///3/" + "/" + vb_con0(4).ToString
        '                Else
        '                    If vb_con0(4) < vb_r(1) Then      '1 Then
        '                        vb_con0(4) = vb_r(1)              '1
        '                        textTset6 = "///4/" + "/" + vb_con0(4).ToString
        '                    End If
        '                End If
        '                If pv_no = 0 Then           '타이렉트방식/혼합통방식구분
        '                    If (K1 - 0.2) <= i2 Then                       '매우높다    
        '                        If old_sph(k) > 2 Then old_sph(k) = old_sph(k) - 1
        '                    End If
        '                Else
        '                    If (K1 - 0.3) <= i2 Then                       '매우높다    
        '                        If old_sph(k) > 2 Then old_sph(k) = old_sph(k) - 1
        '                    End If
        '                End If
        '            Else
        '                Testvel_cnt(1) = Testvel_cnt(1) + ((0.5 + Testold_set(3)) / 2)
        '            End If

        '            ''''''''''''''''''''''''''''''''
        '        End If  '
        '        If pv_no = 0 Then           '타이렉트방식/혼합통방식구분
        '            If (K1 - 0.15) <= i2 Then                       '매우높다    
        '                vb_con0(4) = -1
        '            Else
        '                If (K1 - 0.1) <= i2 Then                       '매우높다    
        '                    vb_con0(4) = 0
        '                    vb_con(4) = 6

        '                End If
        '            End If
        '        Else
        '            If (K1 - 0.2) <= i2 Then                       '매우높다    
        '                vb_con0(4) = -1
        '            Else
        '                If (K1 - 0.15) <= i2 Then                       '매우높다    
        '                    vb_con0(4) = 0
        '                    vb_con(4) = 6

        '                End If
        '            End If
        '        End If
        '    End If

        '    If Arl_ph = 1 Then vb_con0(4) = -1

        'Catch exp As Exception
        '    vb_con(4) = 10
        '    vb_con0(4) = 1
        '    MsgBox(exp.ToString())

        '    textTset6 = exp.ToString()
        'End Try

        Dim i1 As Single, i2 As Single, k As Integer, z As Integer
        Dim K1 As Single                     '
        Dim K2 As Integer = 0 ' ST6CB(1) - 5           '최소대기시간  잘모르겟음
        Dim K4 As Integer = 20 + K2          '최저/10
        Dim keyValue As Integer
        If gu_no = 0 Then
            k = 0
            keyValue = 1
        Else
            k = gu_no - 1
            keyValue = gu_no
        End If


        z = 0


        Dim key As String = "Area" + keyValue.ToString


        Try
            i1 = Val(Format(areaSetDataList(key).PhValue, "#0.00"))  '+ 0.2         'PH설정값 '[phg] 기존꺼와 다름
            i2 = Val(Format(temp_c(4), "#0.00"))   '현재ph########### - 0.2                    '현재 ph
            i2 = i2 - 0.2
            If i2 < i1 Then
                K1 = (i1 - i2)
                vb_con(4) = (10 + K2) + (K1 * 10)
                If vb_con(4) > 30 Then vb_con(4) = 30 '최고보다크다
                If vb_con(4) <= 0 Then vb_con(4) = 0 '최저보다작다       
            Else
                vb_con(4) = 0
            End If

        Catch exp As Exception
            vb_con(4) = 5
            vb_con0(4) = 1
            exp.ToString()
        End Try
    End Sub

    Sub vb_out4() '4번양액



        '        If Not off_cnt(3) = 0 Then GoTo as_q
        '        If ST4_PT(11) = 0 Then
        '            If vb_con0(4) >= 0 And vb_con0(4) < 40 Then
        '                ST4_PT(11) = 1
        '                on_cnt(3) = vb_con0(4)          '작동시간
        '            End If
        '        Else
        '            If on_cnt(3) = 0 Then
        '                ST4_PT(11) = 0
        '                off_cnt(3) = vb_con(4)      '대기시간
        '            Else
        '                If on_cnt(3) > 0 Then on_cnt(3) = on_cnt(3) - 1
        '            End If
        '        End If
        '        Exit Sub
        'as_q:
        '        If off_cnt(3) > 0 Then off_cnt(3) = off_cnt(3) - 1
        '        ST4_PT(11) = 0


        Dim K2 As Integer = vb_con(4)        '알카리사용

        If Not off_cnt(3) = 0 Then GoTo as_q
        If ST4_PT(11) = 0 Then
            ST4_PT(11) = 1
            on_cnt(3) = vb_con(4) '[phg]  
        Else

            If on_cnt(3) = 0 Then
                ST4_PT(11) = 0
                off_cnt(3) = K2
            Else
                If on_cnt(3) > 0 Then on_cnt(3) = on_cnt(3) - 1
            End If
        End If
        Exit Sub
as_q:
        If off_cnt(3) > 0 Then off_cnt(3) = off_cnt(3) - 1


    End Sub
    Sub vb_cnv5() '5번-산소수(do)

        ' Try
        vb_con(5) = ud_Set_EtcLine_E(1) '[phg] 별도 양액 e라인 정지시간

        'Catch exp As Exception
        '    vb_con(5) = 10
        '    exp.ToString()
        'End Try

    End Sub
    Sub vb_out4_2()        'D-4번양액 미생물
        '
        Try
            If Not off_cnt(3) = 0 Then GoTo as_q
            If ST4_PT(11) = 0 Then
                ST4_PT(11) = 1
                on_cnt(3) = ud_Set_EtcLine_D(0) * 7 '[phg] d라인 흡입시간
            Else
                If on_cnt(3) = 0 Then
                    ST4_PT(11) = 0
                    off_cnt(3) = ud_Set_EtcLine_D(1) * 7 ' [phg] d라인 정지시간
                Else
                    If on_cnt(3) > 0 Then on_cnt(3) = on_cnt(3) - 1
                End If
            End If
            Exit Sub
as_q:
            If off_cnt(3) > 0 Then off_cnt(3) = off_cnt(3) - 1
        Catch exp As Exception

        End Try
    End Sub

    Sub vb_out5() '5번양액

        ' Try
        If Not off_cnt(4) = 0 Then GoTo as_q
        If ST4_PT(7) = 0 Then
            ST4_PT(7) = 1
            on_cnt(4) = ud_Set_EtcLine_E(0) * 7 'vb_con(5) 흡입시간
        Else
            If on_cnt(4) = 0 Then
                ST4_PT(7) = 0
                off_cnt(4) = ud_Set_EtcLine_E(1) * 7 '12 - ((ST6CB(2) - 5) * 2) 정지시간
            Else
                If on_cnt(4) > 0 Then on_cnt(4) = on_cnt(4) - 1
            End If
        End If
        Exit Sub
as_q:
        If off_cnt(4) > 0 Then off_cnt(4) = off_cnt(4) - 1
      
    End Sub
    Sub vb_out4_1()        'a-2번양액

        If Not off_cnt(3) = 0 Then GoTo as_q
        If ST4_PT(11) = 0 Then
            If vb_con0(1) >= 0 And vb_con0(1) < 40 Then
                ST4_PT(11) = 1
                on_cnt(3) = vb_con0(1)          '작동시간
            End If
        Else
            If on_cnt(3) = 0 Then
                ST4_PT(11) = 0
                off_cnt(3) = vb_con(1)      '대기시간
            Else
                If on_cnt(3) > 0 Then on_cnt(3) = on_cnt(3) - 1
            End If
        End If
        Exit Sub
as_q:
        If off_cnt(3) > 0 Then off_cnt(3) = off_cnt(3) - 1
    End Sub
    Sub vb_out5_1()        'b-2번양액

        If Not off_cnt(4) = 0 Then GoTo as_q
        If ST4_PT(7) = 0 Then
            If vb_con0(1) >= 0 And vb_con0(1) < 40 Then
                ST4_PT(7) = 1
                on_cnt(4) = vb_con0(1)          '작동시간
            End If
        Else
            If on_cnt(4) = 0 Then
                ST4_PT(7) = 0
                off_cnt(4) = vb_con(1)      '대기시간
            Else
                If on_cnt(4) > 0 Then on_cnt(4) = on_cnt(4) - 1
            End If
        End If
        Exit Sub
as_q:
        If off_cnt(4) > 0 Then off_cnt(4) = off_cnt(4) - 1
    End Sub
   

    Sub vss_out()

        sts_bit = 0
        ST4_PT(1) = 0
        Select Case gu_cnt                          '3단계구분
            Case 0                               '"  1단계구간지연"
                main_ebt = " 공급 대기중"
                soket_main_ebt = 0
            Case 1
                main_ebt = "공급준비중"
                soket_main_ebt = 3
                st1_led()

            Case 2                      '"  2단계 관수시간"
                main_ebt = "공급중"
                soket_main_ebt = 4
                st2_led()
                Arl_Count(2) = 0        '유량경보 리셋
            Case 3                         '"  3단계 구간세척"
                vb_bit = 0
                main_ebt = "공급중 원수중단"
                soket_main_ebt = 6
                st3_led()                           ' 
        End Select

        off_vled()

        Select Case gu_no                   '구역구분
            Case 0 : ST4_PT(12) = 0                             '"  1구역"
            Case 1 : ST4_PT(12) = 1            '"  1구역"
            Case 2 : ST4_PT(13) = 1            '"  2구역"
            Case 3 : ST4_PT(14) = 1            '"  3구역"
            Case 4 : ST4_PT(15) = 1          '"  4구역"
            Case 5 : ST4_PT(16) = 1           '"  5구역"
            Case 6 : ST4_PT(17) = 1           '"  6구역"
            Case 7 : ST4_PT(18) = 1            '"  7구역"           
            Case 8 : ST4_PT(19) = 1            '"  8구역"          
            Case 9 : ST4_PT(20) = 1          '"  9구역"         
            Case 10 : ST4_PT(21) = 1            '"10구역"       
            Case 11 : ST4_PT(22) = 1            '"11구역"       
            Case 12 : ST4_PT(23) = 1            '"12구역"       
        End Select

    End Sub

   

    Sub ry_set()
        Select Case gu_no                   '구역구분
            Case 0 : ST4_PT(12) = 0                             '"  1구역"
            Case 1 : ST4_PT(12) = 1            '"  1구역"
            Case 2 : ST4_PT(13) = 1            '"  2구역"
            Case 3 : ST4_PT(14) = 1            '"  3구역"
            Case 4 : ST4_PT(15) = 1          '"  4구역"
            Case 5 : ST4_PT(16) = 1           '"  5구역"
            Case 6 : ST4_PT(17) = 1           '"  6구역"
            Case 7 : ST4_PT(18) = 1            '"  7구역"           
            Case 8 : ST4_PT(19) = 1            '"  8구역"          
            Case 9 : ST4_PT(20) = 1          '"  9구역"         
            Case 10 : ST4_PT(21) = 1            '"10구역"       
            Case 11 : ST4_PT(22) = 1            '"11구역"       
            Case 12 : ST4_PT(23) = 1            '"12구역"       
                ST4_PT(12) = 0
        End Select
    End Sub


    Sub off_sled()
        Dim k As Integer
        For k = 7 To 11             '
            ST4_PT(k) = 0
        Next k
    End Sub
    Sub off_vled()
        Dim k As Integer
        For k = 12 To 23             '구역밸브
            ST4_PT(k) = 0
        Next k
    End Sub
    Sub off_led()
        gu_vbit = 0        '
        ST4_PT(6) = 0
    End Sub
    Sub off_led2()
        Dim k As Integer
        'For k = 0 To 1            '
        ST4_PT(0) = 0
        'Next k
        For k = 3 To 11             '
            ST4_PT(k) = 0
        Next k
        ST4_PT(24) = 0       '
        ST4_PT(26) = 0       '자화기
    End Sub

    Sub st1_led()       '구간지연
        ST4_PT(0) = 1       '원수모터
        '  ST4_PT(3) = 1
        Main.Timer3.Interval = 1000
        vb_bit = 1

        ST4_PT(4) = 0
        ST4_PT(5) = 0
        ST4_PT(24) = 0



        ' Dim key As String = "Area" + gu_no.ToString


        'If areaSetDataList(key).IsOnlyWather = True Then            '혼합통에 원수만 공급.
        'vb_bit = 0
        ' gu_vbit = 1
        ' ry_set()
        '  End If
    End Sub
    Sub st2_led()       '관수공급
        ST4_PT(0) = 1       '원수모터
        Main.Timer3.Interval = 1000
        gu_vbit = 1       '구역 밸브
        vb_bit = 1
        ST4_PT(4) = 0
        ST4_PT(5) = 0
        ST4_PT(24) = 0

    End Sub
    Sub st3_led()       '구간세척

        ST4_PT(0) = 1       '원수모터
        ST4_PT(6) = 1       '퇴스밸브 작동
        Main.Timer3.Interval = 1000
        ST4_PT(4) = 0
        ST4_PT(5) = 0
        ST4_PT(24) = 0

        Select Case zone                   '운전주기
            Case 0
            Case 1
                ST4_PT(4) = 1
            Case 2
                ST4_PT(5) = 1
            Case 3
                ST4_PT(24) = 1
        End Select
        If S0CK1(2) = 1 Then                '원수로 세척    
            ry_set()
            ST4_PT(6) = 0       '퇴스밸브 정지
            gu_vbit = 1
        End If
    End Sub
    Sub st4_led()               '관수공급
        ST4_PT(0) = 1       '원수모터
        ST4_PT(1) = 1       '공급모터
        gu_vbit = 1       '구역 밸브
        vb_bit = 1
        ST4_PT(4) = 0
        ST4_PT(5) = 0
        ST4_PT(24) = 0
      
    End Sub

   

    Sub wt_end()
        Main.Timer2.Enabled = False
        gu_vbit = 0
        stop_time = hor1 '관수종료시간
        sev_wat(Main)
        sev_power(Main)          '정전대비 저장

        If Main.SmartTimer2.IsStart = True Then Main.SmartTimer2.Stop()
        Main.SmartTimer2.TimeCount = 3000
        Main.SmartTimer2.Start()
        mix_off = ud_SetValve_agitator(3) '* 10
        vnt_cp_A(0) = 0     '
        vnt_cp_A(1) = 0
        vnt_cp_A(2) = 0
        vnt_cp_B(0) = 0     '
        vnt_cp_B(1) = 0
        vnt_cp_B(2) = 0
        Arl_Count(6) = 0  '경고시 재작동 횟수
        onlyWather1 = False
        onlyWather2 = False
        'ET_da(0) = 0
        pp_1()

    End Sub
    Sub pp_1()
        Dim t As Integer, n As Integer

        Try
            For t = 0 To 11
                For n = 0 To 39
                    ec_ds(t) = ec_ds(t) + pp(t).ec_qp(n) '/ 200
                    ph_ds(t) = ph_ds(t) + pp(t).ph_qp(n) '/ 200
                Next n
                ec_ds(t) = ec_ds(t) / 40
                ph_ds(t) = ph_ds(t) / 40
            Next t

        Catch exp As Exception
            exp.ToString()
        End Try
    End Sub

    Sub OnlyWatherCheck(ByRef no As Integer)

        If cb_SetBaseAreaControl = False Then       '1지역제어
            If onlyWather1 = True Then
                vb_bit = 0

            Else
                vb_bit = 1
            End If
        Else
            If S0ST_BT2 = 1 Then                            '1지역제어 공급중인가  
                If onlyWather1 = True Then
                    vb_bit = 0
                Else
                    vb_bit = 1
                End If
            ElseIf S0ST_BT2 = 2 Then                                                 '2지역공급중

                If onlyWather2 = True Then
                    vb_bit = 0
                Else
                    vb_bit = 1
                End If

            ElseIf S0ST_BT2 = 3 Then

                If Base_SettingValue.Area2 >= gu_no And gu_no < Base_SettingValue.areaCount Then

                    If onlyWather1 = True Then
                        vb_bit = 0
                    Else
                        vb_bit = 1
                    End If
                ElseIf Base_SettingValue.Area2 < gu_no And gu_no <= Base_SettingValue.areaCount Then

                    If onlyWather2 = True Then
                        vb_bit = 0
                    Else
                        vb_bit = 1
                    End If
                End If
            End If
        End If

    End Sub

End Module
