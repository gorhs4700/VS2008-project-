Public Module arm
    Public Sub arm_v1(ByVal from As Main)  '
        Dim k(3) As Single

        If main_st = 0 Then Exit Sub

        k(0) = Format(Val(temp_a(3)), "#0.0")   '현재ec###########
        k(1) = Format(Val(temp_a(4)), "#0.0")   '현재ec###########



        If isAlamClearCheck = False Then       '전체경보해제       [phg]지금 버전에는 없음
            '-------------------------------------------------------------------------------------------------------
            If S0ST_BT1 = 1 Then        '시작중
                If S0ST_BT = 0 Then
                    If gu_cnt = 2 Then          '공급중인가?
                        ecp_ar(from)
                    Else
                        Arl_Count(2) = 0
                        Arl_Count(7) = 0
                    End If '공급중인가? 

                End If
            End If


            '-------------------------------------------------------------------------------------------------------
            If Arl_on(0) Or Arl_on(1) Or Arl_on(2) Or Arl_on(3) = 1 Or Arl_on(12) = 1 Or Arl_on(6) = 1 Then
                'If Arl_on(0) Or Arl_on(1) Or Arl_on(2) Or Arl_on(3) = 1 Or Arl_on(12) = 1 Then
                'sev_arm(from) '[phg] 지금 저장 안함

                If Arl_Count(4) > 0 Then Arl_Count(4) = Arl_Count(4) - 1

                If Arl_on(3) = 1 Then       '저수위알람발생
                    If cb_SetAlert_LowWaterWarning(0) = True Then    ' 공급중지
                        of_cut()
                    Else
                        sev_arm(Main)
                    End If
                    If cb_SetAlert_LowWaterWarning(1) = True Then    '  원격지 알람시
                        If Arl_Count(4) <= 0 Then       ' 알람 발생 10초 지나면 4(1초)*5
                            sory_3()
                            textTset3 = "저수위"
                            ST4_PT(25) = 0
                            If Arl_on(5) = 1 Then
                                ST4_PT(25) = 1
                            Else
                                ST4_PT(25) = 0
                            End If
                        End If
                    End If
                End If

                If Arl_Count(4) <= 0 Then       ' 알람 발생 10초 지나면 4(1초)*5
                    Arl_Count(4) = 15
                    If ST4_PT(2) = 1 Then
                        ST4_PT(2) = 0
                    Else
                        ST4_PT(2) = 1
                    End If

                    If Arl_on(0) = 1 Then       'ec알람발생
                        If cb_SetAlert_ECWarning(0) = True Then    ' EC 관수 중지시
                            of_cut()
                        Else
                            sev_arm(Main)
                        End If
                        If cb_SetAlert_ECWarning(1) = True Then    ' EC 원격지 알람시
                            sory_3()
                            textTset3 = "ec"
                            If Arl_on(5) = 1 Then
                                ST4_PT(25) = 1
                            Else
                                ST4_PT(25) = 0
                            End If
                        End If
                    End If
                    '------------------------------------------------------------------------------------------------------
                    If Arl_on(1) = 1 Then       '알람발생
                        If cb_SetAlert_pHWarning(0) = True Then    '  관수 중지시
                            of_cut()
                        Else
                            sev_arm(Main)
                        End If
                        If cb_SetAlert_pHWarning(1) = True Then    ' ph 원격지 알람시
                            sory_3()
                            textTset3 = "ph"
                            If Arl_on(5) = 1 Then
                                ST4_PT(25) = 1
                            Else
                                ST4_PT(25) = 0
                            End If
                        End If
                    End If

                    '------------------------------------------------------------------------------------------------------
                    If Arl_on(12) = 1 Then       '알람발생
                        If cb_SetAlert_pHValueWarning(0) = True Then    '  관수 중지시
                            of_cut()
                        Else
                            sev_arm(Main)
                        End If
                        If cb_SetAlert_pHValueWarning(1) = True Then    ' ph 원격지 알람시
                            sory_3()
                            textTset3 = "ph2"
                            If Arl_on(5) = 1 Then
                                ST4_PT(25) = 1
                            Else
                                ST4_PT(25) = 0
                            End If
                        End If
                    End If

                    '-------------------------------------------------------------------------------------------------------
                    If Arl_on(2) = 1 Then       '알람발생
                        If cb_SetAlert_fluxWarning(0) = True Then    ' 관수 중지시
                            of_cut()
                        Else
                            sev_arm(Main)
                        End If
                        If cb_SetAlert_fluxWarning(1) = True Then    '  원격지 알람시
                            sory_3()
                            textTset3 = "관수중지"
                            If Arl_on(5) = 1 Then
                                ST4_PT(25) = 1
                            Else
                                ST4_PT(25) = 0
                            End If
                        End If
                    End If
                End If

            Else
                Arl_on(4) = 0
                Arl_on(5) = 0
                ST4_PT(2) = 0       '경보릴레이off [phg]지금 저장 안함 . 신 
                ST4_PT(25) = 0
                Arl_Count(4) = 15
            End If
        Else
            Arl_on(4) = 0
            Arl_on(5) = 0
            ST4_PT(2) = 0       '경보릴레이off [phg]지금 저장 안함 . 신 
            ST4_PT(25) = 0
            Arl_Count(4) = 15
        End If


            If radio_AreaSet_SupplyType = 0 Then       ' '유량공급시 유량계고장경보발생
                If S0ST_BT1 = 1 Then        '시작중
                    If S0ST_BT = 0 Then         '정지중?
                        If gu_cnt = 2 Then          '공급중인가?
                            If Arl_Count(10) >= 400 Then
                                Arl_Count(10) = 0

                            Arl_on(6) = 1
                            'Arl_on(2) = 1
                                Arl_on(5) = 1
                                ST4_PT(25) = 1
                                off_aled()          '######
                                ' er_bit = 8
                                ' sev_arm(from)
                            Else
                                Arl_Count(10) = Arl_Count(10) + 1
                            End If
                        End If
                    End If
                End If
            End If



    End Sub
    Sub ecp_ar(ByVal from As Main)
        Dim k(4) As Single, s(1) As Single
        Dim i2 As Integer, z As Integer, keyValue As Integer

        ' Try
    
        If gu_no = 0 Then
            i2 = 0
            keyValue = 1
        Else
            i2 = gu_no - 1
            keyValue = gu_no
        End If

        k(0) = Format(Val(temp_c(3)), "#0.0")   '현재ec###########

        Dim key As String = "Area" + keyValue.ToString

        If keyValue <= ud_SetBase(1) Then
            s(0) = Format(Val(areaSetDataList(key).ECValue + vnt_cp_A(2)), "#0.0")    'ec설정   [phg]171110 
        Else
            s(0) = Format(Val(areaSetDataList(key).ECValue + vnt_cp_B(2)), "#0.0")    'ec설정   [phg]171110 
        End If




        If vb_bit = 1 Then       ' 양액공급  
            If radio_SetAlert(0) = 0 Then               ' EC 경보 사용시
                If Arl_on(0) = 0 Then       'ec알람발생
                    If k(0) < (s(0) - ud_SetAlert_ECWarning(1)) Or (s(0) + ud_SetAlert_ECWarning(0)) <= k(0) Then        ' 초기치 보다 작으면
                        Arl_Count(0) = Arl_Count(0) + 1
                        If Arl_Count(0) > 80 Then       ' 알람 발생 5초 지나면 4(1초)*5
                            Arl_on(0) = 1
                            Arl_Count(0) = 0
                        End If
                    Else
                        Arl_Count(0) = 0
                    End If
                Else
                    If k(0) >= (s(0) - (ud_SetAlert_ECWarning(1)) - 0.2) And (s(0) + ud_SetAlert_ECWarning(0)) - 0.2 > k(0) Then
                        Arl_Count(0) = 0
                        Arl_on(0) = 0
                    End If
                End If
            Else
                Arl_on(0) = 0
            End If

            '-------------------------------------------------------------------------------------------------------
            k(1) = Format(Val(temp_c(4)), "#0.0")   '현재pH-1   ###########
            k(4) = Format(Val(temp_c(5)), "#0.0")   '현재ph-2   ###########
            s(1) = Format(Val(areaSetDataList(key).PhValue), "#0.0")   'ph설정   '   [phg]설정 방법 변경


            If radio_SetAlert(1) = 0 Then    ' PH /경보 사용시    ' [phg] ph센서 선택
                '    If radio_SetBase(11) = 0 Then   'PH/2개/차이값구함
                '        If k(1) >= k(4) Then
                '            PS = k(1) - k(4)
                '        Else
                '            PS = k(4) - k(1)
                '        End If
                '    End If
                '    textTset8 = PS.ToString + "/" + ud_SetAlert_pHValueWarning(0).ToString



                '    If Arl_on(12) = 0 Then
                '        If radio_SetBase(11) = 0 And radio_SetAlert(2) = 0 Then   'PH/2개
                '            If PS >= ud_SetAlert_pHValueWarning(0) Then
                '                If Arl_Count(12) >= 100 Then       ' 알람 발생 
                '                    Arl_on(1) = 1
                '                    Arl_Count(12) = 0
                '                Else
                '                    Arl_Count(12) = Arl_Count(12) + 1
                '                End If
                '            Else
                '                Arl_Count(12) = 0
                '            End If
                '        End If
                '    Else
                '        If radio_SetBase(11) = 0 Then   'PH/2개
                '            If k(1) >= (s(1) - ud_SetAlert_pHWarning(1)) + 0.2 And (s(1) + ud_SetAlert_pHWarning(0)) - 0.2 > k(1) Then
                '                If PS < (ud_SetAlert_pHValueWarning(0) - 0.3) Then
                '                    'Arl_Count(1) = 0
                '                    ' Arl_on(1) = 0
                '                    Arl_on(12) = 0
                '                    Arl_Count(12) = 0
                '                End If
                '            End If
                '        End If
                '    End If





                If Arl_on(1) = 0 Then       'PH/알람발생
                    'If radio_SetBase(11) = 0 Then   'PH/2개
                    '    If radio_SetAlert(2) = 0 Then
                    '        If PS >= ud_SetAlert_pHValueWarning(0) Then
                    '            If Arl_Count(12) >= 100 Then       ' 알람 발생 
                    '                Arl_on(1) = 1
                    '                Arl_Count(12) = 0
                    '            Else
                    '                Arl_Count(12) = Arl_Count(12) + 1
                    '            End If
                    '        Else
                    '            Arl_Count(12) = 0
                    '        End If

                    '    End If
                    'End If

                    If k(1) < (s(1) - ud_SetAlert_pHWarning(1)) Or (s(1) + ud_SetAlert_pHWarning(0)) <= k(1) Then        ' 초기치 보다 작으면
                        Arl_Count(1) = Arl_Count(1) + 1
                        If Arl_Count(1) > 100 Then       ' 알람 발생 5초 지나면 4(1초)*5
                            Arl_on(1) = 1
                            Arl_Count(1) = 0
                        End If
                    Else
                        Arl_Count(1) = 0
                    End If
                Else
                    'If radio_SetBase(11) = 0 Then   'PH/2개
                    '    If k(1) >= (s(1) - ud_SetAlert_pHWarning(1)) + 0.2 And (s(1) + ud_SetAlert_pHWarning(0)) - 0.2 > k(1) Then
                    '        If PS < (ud_SetAlert_pHValueWarning(0) - 0.3) Then
                    '            'Arl_Count(1) = 0
                    '            ' Arl_on(1) = 0
                    '            Arl_on(12) = 0
                    '            Arl_Count(12) = 0
                    '        End If
                    '    End If

                    'Else
                    If k(1) >= (s(1) - ud_SetAlert_pHWarning(1)) + 0.2 And (s(1) + ud_SetAlert_pHWarning(0)) - 0.2 > k(1) Then
                        Arl_Count(1) = 0
                        Arl_on(1) = 0
                    End If

                    'End If
                End If
            Else
                Arl_on(1) = 0
                Arl_Count(1) = 0
            End If
        Else
            Arl_on(0) = 0
            Arl_Count(1) = 0
        End If
        '--------------------------------------------------------------------------------------------------- ph경보차이
        Dim PS As Single = 0

        If radio_SetAlert(2) = 0 Then    ' PH /경보 사용시    ' [phg] ph센서 선택
            If radio_SetBase(11) = 0 Then   'PH/2개/차이값구함
                If k(1) >= k(4) Then
                    PS = k(1) - k(4)
                Else
                    PS = k(4) - k(1)
                End If
            End If
            'textTset8 = PS.ToString + "/" + ud_SetAlert_pHValueWarning(0).ToString



            If Arl_on(12) = 0 Then
                If radio_SetBase(11) = 0 Then   'PH/2개
                    If PS >= ud_SetAlert_pHValueWarning(0) Then
                        If Arl_Count(12) >= 100 Then       ' 알람 발생 
                            Arl_on(12) = 1
                            Arl_Count(12) = 0
                        Else
                            Arl_Count(12) = Arl_Count(12) + 1
                        End If
                    Else
                        Arl_Count(12) = 0
                    End If
                End If
            Else
                If radio_SetBase(11) = 0 Then   'PH/2개
                    If k(1) >= (s(1) - ud_SetAlert_pHWarning(1)) + 0.2 And (s(1) + ud_SetAlert_pHWarning(0)) - 0.2 > k(1) Then
                        If PS < (ud_SetAlert_pHValueWarning(0) - 0.3) Then
                            'Arl_Count(1) = 0
                            ' Arl_on(1) = 0
                            Arl_on(12) = 0
                            Arl_Count(12) = 0
                        End If
                    End If
                End If
            End If

        Else
            Arl_on(12) = 0
            Arl_Count(12) = 0
        End If




        '-------------------------------------------------------------------------------------------------------
        k(2) = wat_old2        '유량경보      ' 유량 테스트 값

        If radio_SetAlert(4) = 0 Then    ' 유량 경보 사용시

            If Arl_on(2) = 0 Then       '알람발
                If k(2) < (ud_SetAlert_fluxWarning(1)) Or (ud_SetAlert_fluxWarning(0)) <= k(2) Then        ' 초기치 보다 작으면
                    If Arl_Count(2) >= 120 Then       ' 알람 발생 1분초 지나면 4(1초)*240
                        Arl_on(2) = 1
                        Arl_Count(2) = 0
                    Else
                        Arl_Count(2) = Arl_Count(2) + 1
                    End If
                Else
                    Arl_Count(2) = 0
                End If
            Else
                If k(2) >= (ud_SetAlert_fluxWarning(1) + 10) And (ud_SetAlert_fluxWarning(0) - 10) > k(2) Then
                    If Arl_Count(2) >= 40 Then
                        Arl_on(2) = 0
                        Arl_Count(2) = 0
                    Else
                        Arl_Count(2) = Arl_Count(2) + 1
                    End If
                Else
                    Arl_Count(2) = 0
                End If
                Arl_Count(7) = 0
            End If
        Else
            Arl_on(2) = 0
            Arl_Count(7) = 0

        End If
        '-------------------------------------------------------------------------------
        If radio_SetAlert(3) = 0 Then    ' 저수위 경보 사용시
            If Arl_on(3) = 0 Then       '알람발생
                If from.S_GPIO_H.Data0 = True Then        ' 초기치 보다 작으면
                    Arl_Count(3) = Arl_Count(3) + 1
                    If Arl_Count(3) > 30 Then       ' 알람 발생 5초 지나면 4(1초)*5
                        Arl_on(3) = 1
                        Arl_Count(3) = 0
                    End If
                Else
                    Arl_on(3) = 0
                    Arl_Count(3) = 0
                End If
            End If
        Else
            Arl_on(3) = 0
            Arl_Count(3) = 0
        End If
    End Sub

    Sub of_cut()
        Dim n As Integer
        Try
            If radio_SetAlert(5) = 0 Then       '다음시간이후 경보초기화
                If Arl_Count(6) <= Val(Format(Val(ud_SetAlert_ReStart(1)), "#0")) Then
                    If Arl_Count(5) = 0 Then
                        Arl_Count(5) = ud_SetAlert_ReStart(0) * 60
                        Arl_Count(6) = Arl_Count(6) + 1
                        S0ST_BT1 = 0

                        off_aled()
                    Else
                        If Arl_Count(5) <= 8 Then
                            'st_time = hor1 '관수시작시간====
                            S0ST_BT1 = 1
                            Arl_Count(4) = 60
                            If Not gu_no = 0 Then gu_no = gu_no - 1 '
                            If tms_on2 = 4 Then n = 2
                            If Not tms_on2 = 0 Then n = tms_on2 - 1

                            Dim count_min As Integer
                            Dim count_max As Integer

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
                            guon1_cnt = 0
                            guon4_cnt = 0
                            gu_cnt = 0
                            Arl_Count(0) = 0
                            Arl_Count(1) = 0
                            Arl_Count(2) = 0
                            Arl_Count(3) = 0
                            If Arl_on(0) Or Arl_on(1) Or Arl_on(2) Or Arl_on(3) = 1 Or Arl_on(12) = 1 Then
                                Arl_on(4) = 0
                                S0ST_BT = 0
                                Arl_on(0) = 0
                                Arl_on(1) = 0
                                Arl_on(2) = 0
                                Arl_on(3) = 0
                                Arl_on(12) = 0
                                ST4_PT(2) = 0       '경보릴레이off
                                Arl_on(5) = 0
                                ST4_PT(25) = 0
                            End If
                        End If
                    End If
                Else

                    If Arl_Count(4) > 0 Then Arl_Count(4) = Arl_Count(4) - 2
                    If Arl_on(5) = 0 Then
                        wt_end4()            '====저장
                        Arl_on(5) = 1
                    End If

                    off_aled()          '######
                End If
            Else

                If Arl_Count(4) > 0 Then Arl_Count(4) = Arl_Count(4) - 2
                If Arl_on(5) = 0 Then
                    wt_end4()            '====저장
                    Arl_on(5) = 1
                End If
                S0ST_BT2 = 0
                off_aled()          '######
            End If
        Catch exp As Exception
            exp.ToString()
        End Try
    End Sub
    Sub off_aled()
        Dim k As Integer

        For k = 3 To 24            '구역밸브
            ST4_PT(k) = 0                      ' 하드웨어 출력 포트 변수
        Next k

        For k = 0 To 1             '
            ST4_PT(k) = 0
        Next k

        S0ST_BT1 = 0
        gu_cnt = 0

        er_bit = 8
        sev_arm(Main)
        er_bit = 0

    End Sub
    Public Sub sory_3()
        If Main.Stsd1.IsPlay = True Then Main.Stsd1.Stop()
        Main.Stsd1.PlayFilePath = "SD Card\\YWSH\\arm.wav"
        Main.Stsd1.Play()
    End Sub

    Public Sub wt_end4()
        gu_vbit = 0
        stop_time = hor1 '관수종료시간=====
        sev_wat(Main)                              '[phg] 저장 ..;;
        sev_power(Main)          '정전대비 저장       [phg] 저장

    End Sub
End Module
