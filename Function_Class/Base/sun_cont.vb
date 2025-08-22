Module sun_cont

    Public Sub auto_start()     '복합제어 시간대 

        auto_int()

        If cb_SetComplex1_Sun = True Or cb_SetBaseAreaControl = False Then

        End If

        If cb_SetBaseAreaControl = True Then '2제어?
          
        End If



    End Sub



    Sub auto_int()                      '복합제어제어 1지역및 일사   '																						


        Dim i1(6) As Integer
        Dim j2(5) As Single
        Dim n As Integer = 0
        Dim n2 As Integer = 0
        Dim k2_A As Integer, k3_A As Integer, k4_A As Integer
        '  Dim k2_B As Integer, k3_B As Integer, k4_B As Integer
        Dim y As Integer = label_SetComplex1_Sun(0)
        i1(6) = Format(DateAdd("n", +y, sunRize), "HHmm")
        k2_A = label_Badge_low_A(0)    '함수추가시작시간
        k3_A = label_Badge_low_A(1)      '종료시간
        k4_A = label_Badge_low_A(2)        '추가공급설정값

        'k2_B = label_Badge_low_B(0)    '함수추가시작시간
        'k3_B = label_Badge_low_B(1)      '종료시간
        'k4_B = label_Badge_low_B(2)        '추가공급설정값
        Dim sunTime As Date = Convert.ToDateTime(SunsetTime)
        Try
            auto_vn2()                  '복합제어제어 EC,PH조절 구하기 

            hu_cnv()
            If S0ST_BT1 = 0 Then

                If Not guon5_cnt = 0 Then GoTo as_00 ''"     최소시간이 0 이면 
                auto_vn()                                    '제어시간대구하기
                If Not tms_on2 = 0 Then n = tms_on2 - 1
                If tms_on2 = 4 Then                         '시작조건
                    If sunTime < Date.Now Then tms_on_bit = 1

                    If cb_SetComplex3_A(4) = True Then            '"  함수량 추가공급? 예"
                        If Not guon2_cnt = 0 Then GoTo as_00 'Exit Sub '"  최소시간이후?"
                        If hor2 >= k2_A And hor2 < k3_A Then        '현재시간이3시간보다같거나크고 3종료보다 작다
                            If 20 < wt_sv_A Then
                                If k4_A > wt_sv_A Then            '현재함수량이크다?
                                    n = 2
                                    S0ST_BT2 = 1
                                    GoTo as_00
                                End If
                            End If
                        End If
                    End If
                Else
                    tms_on_bit = 0
                    If Not guon2_cnt = 0 Then GoTo as_00 'Exit Sub '"  최소시간이후?"
                    If tms_on2 = 0 Then                  '시간대시작조건
                        If cb_mix_start = False Then  ' 일출일몰 적용시

                            GoTo as_04
                        Else
                            If tms_ch1 = 0 Then                'Exit Sub '1회관수완료?    
                                S0ST_BT2 = 1
                                GoTo as_00
                            End If
                        End If
                    Else
                        If cb_SetComplex3_A(3) = True Then          '"  최대관수횟수? 예"
                            If tms_ch1 >= label_OneDay_MAX_Supply_A(0) Then GoTo as_00 'Exit Sub
                        End If

                        If ilsa_set1 <= ilsa1_temp Then        '누적일사량이크다?
                            S0ST_BT2 = 1
                            GoTo as_00
                        Else

                            Dim cb_SetComplex1() As Boolean = {cb_SetComplex1_1(0), cb_SetComplex1_2(1), cb_SetComplex1_3(1)}

                            If cb_SetComplex1(n) = True Then          '"  최대시간이후관수? 예"
                                If Not guon3_cnt = 0 Then GoTo as_00 'Exit Sub '"  최대시간이후관수"
                                S0ST_BT2 = 1
                                GoTo as_00
                            End If
                        End If
                    End If
                End If
as_00:          '복합제어 1지역 조건 활성화 

                If cb_SetBaseAreaControl = False Then GoTo as_01 '2제어?

                ''''2지역
                If guon5_1_cnt = 0 Then

                    auto_vn_2_2()               '2제어시간대구하기

                    If tms_on2_1 = 4 Then          '시작조건
                        If sunTime < Date.Now Then tms_on2_bit = 1
                        'ilsa2_1_temp = 0            '2-지역 누적일사       
                        'If cb_SetComplex3_B(4) = True Then            '"  함수량 추가공급? 예"
                        '    If Not guon2_1_cnt = 0 Then GoTo as_01 'Exit Sub '"  최소시간이후?"
                        '    If hor2 >= k2_B And hor2 < k3_B Then        '현재시간이3시간보다같거나크고 3종료보다 작다
                        '        If 20 < wt_sv_B Then
                        '            If k4_B > wt_sv_B Then            '현재함수량이크다?
                        '                n2 = 2
                        '                If S0ST_BT2 = 1 Then
                        '                    S0ST_BT2 = 3
                        '                Else
                        '                    S0ST_BT2 = 2
                        '                End If
                        '                GoTo as_02
                        '            End If
                        '        End If
                        '    End If
                        'End If
                    Else
                        tms_on2_bit = 0
                        If Not guon2_1_cnt = 0 Then GoTo as_01 '"  최소시간이후?"
                        If Not tms_on2_1 = 0 Then n2 = tms_on2_1 - 1
                        If tms_on2_1 = 0 Then                  '시간대시작조건
                            If cb_mix_start_2 = False Then  ' 일출일몰 적용시
                                GoTo as_05
                            Else
                                If tms_ch2 = 0 Then
                                    If S0ST_BT2 = 1 Then
                                        S0ST_BT2 = 3
                                    Else
                                        S0ST_BT2 = 2
                                    End If
                                    GoTo as_02
                                End If

                            End If
                        Else
                            If cb_SetComplex3_B(3) = True Then          '"  최대관수횟수? 예"
                                If tms_ch2 >= label_OneDay_MAX_Supply_B(0) Then GoTo as_01
                            End If
                            If ilsa_set2_1 <= ilsa2_1_temp Then        '누적일사량이크다?
                                If S0ST_BT2 = 1 Then
                                    S0ST_BT2 = 3
                                Else
                                    S0ST_BT2 = 2
                                End If
                                GoTo as_02
                            Else

                                Dim cb_SetComplex2() As Boolean = {cb_SetComplex2_1(0), cb_SetComplex2_2(1), cb_SetComplex2_3(1)}

                                If cb_SetComplex2(n2) = True Then          '"  최대시간이후관수? 예"cb_SetComplex2_1(0)
                                    If Not guon3_1_cnt = 0 Then GoTo as_01 '"  최대시간이후관수"
                                    If S0ST_BT2 = 1 Then
                                        S0ST_BT2 = 3
                                    Else
                                        S0ST_BT2 = 2
                                    End If
                                    GoTo as_02
                                End If
                            End If
                        End If
                    End If
                End If
as_01:
                If S0ST_BT2 = 1 Then GoTo as_02
            End If
            Exit Sub


as_02:


            If radio_SetCom(1) = 0 Then Exit Sub '원격 , 복합, 해제

            If S0ST_BT1 = 1 Then Exit Sub
            S0ST_BT1 = 1
            gu_cnt = 0
as_03:

            Dim count_min As Integer
            Dim count_max As Integer

            Dim count_min2 As Integer
            Dim count_max2 As Integer

            If n = 0 Then
                count_min = label_SetComplex1_time1(3)
                count_max = label_SetComplex1_time1(4)
            ElseIf n = 1 Then
                count_min = label_SetComplex1_time2(3)
                count_max = label_SetComplex1_time2(4)
            ElseIf n = 2 Then
                count_min = label_SetComplex1_time3(3)
                count_max = label_SetComplex1_time3(4)
            ElseIf n = 3 Then
                count_min = label_SetComplex1_time3(3)
                count_max = label_SetComplex1_time3(4)
            End If

            If n2 = 0 Then
                count_min2 = label_SetComplex2_time1(3)
                count_max2 = label_SetComplex2_time1(4)
            ElseIf n2 = 1 Then
                count_min2 = label_SetComplex2_time2(3)
                count_max2 = label_SetComplex2_time2(4)
            ElseIf n2 = 2 Then
                count_min2 = label_SetComplex2_time3(3)
                count_max2 = label_SetComplex2_time3(4)
            ElseIf n2 = 3 Then
                count_min2 = label_SetComplex2_time3(3)
                count_max2 = label_SetComplex2_time3(4)

            End If


            If cb_SetBaseAreaControl = False Then S0ST_BT2 = 0 '2제어?


            If S0ST_BT2 = 0 Then
                guon2_cnt = count_min ' [phg] 복합제어 최소 기본대기
                guon3_cnt = count_max
                ilsa1_temp = 0
                ET_da(0) = 0
                guon5_cnt = 5
            ElseIf S0ST_BT2 = 1 Then
                guon2_cnt = count_min ' [phg] 복합제어 최소 기본대기
                guon3_cnt = count_max
                ilsa1_temp = 0
                ET_da(0) = 0
                guon5_cnt = 5
            ElseIf S0ST_BT2 = 2 Then
                guon2_1_cnt = count_min2 ' 최소시간
                guon3_1_cnt = count_max2 '최대시간
                ilsa2_1_temp = 0
                guon5_1_cnt = 5
            ElseIf S0ST_BT2 = 3 Then
                guon2_cnt = count_min ' [phg] 복합제어 최소 기본대기
                guon3_cnt = count_max
                ilsa1_temp = 0
                ET_da(0) = 0
                guon2_1_cnt = count_min2 ' 최소시간
                guon3_1_cnt = count_max2 '최대시간
                ilsa2_1_temp = 0
                guon5_cnt = 5
                guon5_1_cnt = 5
            End If
            Return
as_04:
            guon2_cnt = label_SetComplex1_time1(3) ' 최소시간
            guon3_cnt = label_SetComplex1_time1(4) '최대시간
            ilsa1_temp = 0
            ET_da(0) = 0
            guon5_cnt = 5
            Return

as_05:
            guon2_1_cnt = label_SetComplex2_time1(3) ' 최소시간
            guon3_1_cnt = label_SetComplex2_time1(4) '최대시간
            ilsa2_1_temp = 0
            guon5_1_cnt = 5


        Catch exp As Exception

            exp.ToString()
        End Try


    End Sub

    Sub auto_vn()                      '복합제어 시간대 구하기     '																						

        Dim i1(3) As Integer
        Dim j2(2) As Single
        Dim k As Integer

        Dim y As Integer = label_SetComplex1_Sun(0)
        Dim x As Integer = label_SetComplex1_Sun(1)

        Try

            Dim label_SetComplex1_solar() As Single = {label_SetComplex1_time1(2), label_SetComplex1_time2(2), label_SetComplex1_time3(2)}
            Dim label_SetComplex1_time() As Integer = {label_SetComplex1_time1(0), label_SetComplex1_time2(0), label_SetComplex1_time3(0), label_SetComplex1_time3(1)}

            For k = 0 To 2             '설정일사
                j2(k) = label_SetComplex1_solar(k)
            Next k

            For k = 0 To 3            '시간대
                i1(k) = label_SetComplex1_time(k)      '1시간  gg(i).
            Next k

            tms_on2 = 4
            tms_per1 = 100
            If cb_SetComplex1_Sun = True Then            '일출일몰제어
                If cb_SetComplex1_Sunrize = False Then
                    i1(0) = Format(DateAdd("n", -y, sunRize), "hhmm")
                Else
                    i1(0) = Format(DateAdd("n", +y, sunRize), "hhmm")
                End If

                If cb_SetComplex1_Sunset = False Then
                    i1(3) = Format(DateAdd("n", -x, sunSet), "HHmm") 'sun_1s
                Else
                    i1(3) = Format(DateAdd("n", +x, sunSet), "HHmm") 'sun_1s
                End If


            End If

            If hor2 = i1(0) Then        '현재시간이시작시간보다같거나크고 1시간보다같거나작다
                tms_on2 = 0
                ilsa_set1 = j2(0)      ' 
                If cb_SetComplex1_1(1) = True Then
                    tms_per1 = label_SetComplex1_time1(5)

                End If

            Else
                If hor2 >= i1(0) And hor2 < i1(1) Then       '현재시간이1시간보다크고 1종료보다 작다  [phg]  복합요기 인듯
                    tms_on2 = 1
                    ilsa_set1 = j2(0)
                    If cb_SetComplex1_1(1) = True Then
                        tms_per1 = label_SetComplex1_time1(5)

                    End If
                Else
                    If hor2 >= i1(1) And hor2 < i1(2) Then  '현재시간이2시간보다같거나크고 2종료보다 작다
                        tms_on2 = 2
                        ilsa_set1 = j2(1)
                        If cb_SetComplex1_2(2) = True Then
                            tms_per1 = label_SetComplex1_time2(5)

                        End If
                    Else
                        If hor2 >= i1(2) And hor2 < i1(3) Then  '현재시간이3시간보다같거나크고 3종료보다 작다
                            tms_on2 = 3
                            ilsa_set1 = j2(2)
                            If cb_SetComplex1_3(2) = True Then
                                tms_per1 = label_SetComplex1_time3(5)

                            End If
                        Else
                            tms_on2 = 4
                            ilsa_set1 = 0
                            If cb_SetComplex1_3(2) = True Then
                                tms_per1 = label_SetComplex1_time3(5)

                            End If

                            vnt_cp_A(2) = 0
                            ilsa_q_cnt_A(0) = 0
                            ilsa_q_cnt_A(1) = 0
                        End If
                    End If
                End If
            End If


        Catch exp As Exception
            exp.ToString()
        End Try
    End Sub

    Sub auto_vn_2_2()                      '복합제어 2-지역-시간대 구하기     '																						

        Dim i1(3) As Integer        '^^^^^^^^
        Dim j2(2) As Single
        Dim k As Integer

        Dim y As Integer = label_SetComplex2_Sun(0)
        Dim x As Integer = label_SetComplex2_Sun(1)

        Try

            Dim label_SetComplex2_solar() As Single = {label_SetComplex2_time1(2), label_SetComplex2_time2(2), label_SetComplex2_time3(2)}
            Dim label_SetComplex2_time() As Integer = {label_SetComplex2_time1(0), label_SetComplex2_time2(0), label_SetComplex2_time3(0), label_SetComplex2_time3(1)}

            For k = 0 To 2             '설정일사
                j2(k) = label_SetComplex2_solar(k)

            Next k

            For k = 0 To 3            '시간대
                i1(k) = label_SetComplex2_time(k)      '1시간  gg(i).
            Next k

            tms_on2_1 = 4
            tms_per2 = 100
            If cb_SetComplex2_Sun = True Then            '일출일몰제어
                If cb_SetComplex2_Sunrize = 0 Then
                    i1(0) = Format(DateAdd("n", -y, sunRize), "hhmm")
                Else
                    i1(0) = Format(DateAdd("n", +y, sunRize), "hhmm")
                End If

                If cb_SetComplex2_Sunset = 0 Then
                    i1(3) = Format(DateAdd("n", -x, sunSet), "HHmm") 'sun_1s
                Else
                    i1(3) = Format(DateAdd("n", +x, sunSet), "HHmm") 'sun_1s
                End If


            End If

            If hor2 = i1(0) Then        '현재시간이시작시간보다같거나크고 1시간보다같거나작다
                tms_on2_1 = 0
                ilsa_set2_1 = j2(0)      ' 
                If cb_SetComplex2_1(1) = True Then
                    tms_per2 = label_SetComplex2_time1(5)

                End If

            Else
                If hor2 >= i1(0) And hor2 < i1(1) Then       '현재시간이1시간보다크고 1종료보다 작다  [phg]  복합요기 인듯
                    tms_on2_1 = 1
                    ilsa_set2_1 = j2(0)
                    If cb_SetComplex1_1(1) = True Then
                        tms_per2 = label_SetComplex2_time1(5)

                    End If
                Else
                    If hor2 >= i1(1) And hor2 < i1(2) Then  '현재시간이2시간보다같거나크고 2종료보다 작다
                        tms_on2_1 = 2
                        ilsa_set2_1 = j2(1)
                        If cb_SetComplex2_2(2) = True Then
                            tms_per2 = label_SetComplex2_time2(5)

                        End If
                    Else
                        If hor2 >= i1(2) And hor2 < i1(3) Then  '현재시간이3시간보다같거나크고 3종료보다 작다
                            tms_on2_1 = 3
                            ilsa_set2_1 = j2(2)
                            If cb_SetComplex2_3(2) = True Then
                                tms_per2 = label_SetComplex2_time3(5)

                            End If
                        Else
                            tms_on2_1 = 4
                            ilsa_set2_1 = 0
                            If cb_SetComplex2_3(2) = True Then
                                tms_per2 = label_SetComplex2_time3(5)

                            End If

                            vnt_cp_B(2) = 0
                            ilsa_q_cnt_B(0) = 0
                            ilsa_q_cnt_B(1) = 0
                        End If
                    End If
                End If
            End If


        Catch exp As Exception
            exp.ToString()
        End Try
    End Sub

    'Sub auto_vn_2_2()  '임시                    '복합제어 2-지역-시간대 구하기     '																						

    '    Dim i1(6) As Integer        '^^^^^^^^
    '    Dim j2(5) As Single
    '    Dim j3(5) As Boolean


    '    j2(0) = label_SetComplex2_time1(2) '누적일사
    '    j2(1) = label_SetComplex2_time1(5)  '공급량조절

    '    j3(0) = cb_SetComplex2_1(0) ' 최대시간 강제공급 체크박스
    '    j3(1) = cb_SetComplex2_1(1) '공급량 조절 체크박스

    '    'Try

    '    Dim y As Integer = label_SetComplex2_Sun(0) ' 일출 시작label_SetComplex2_time1
    '    Dim x As Integer = label_SetComplex2_Sun(1) '일몰후 종료

    '    If cb_SetComplex2_Sun = True Then            '일출일몰제어 체크박스
    '        i1(0) = Format(DateAdd("n", +y, sun_st), "HHmm")
    '        i1(1) = Format(DateAdd("n", -x, sun_ss), "HHmm") 'sun_1s
    '    Else
    '        i1(0) = label_SetComplex2_time1(0)
    '        i1(1) = label_SetComplex2_time1(1)

    '    End If


    '    tms_on2_1 = 4
    '    If hor2 = i1(0) Then        '시간제어/현재시간이시작시간보다같거나크고 1시간보다같거나작다
    '        tms_on2_1 = 0
    '        ilsa_set2_1 = j2(0)      ' 
    '    Else
    '        If hor2 >= i1(0) And hor2 < i1(1) Then       '현재시간이1시간보다크고 1종료보다 작다
    '            tms_on2_1 = 1
    '            ilsa_set2_1 = j2(0)

    '        Else
    '            tms_on2_1 = 4
    '            ilsa_set2_1 = 0
    '        End If
    '    End If

    '    If cb_SetComplex2_1(1) = True Then            '공급조절 체크박스
    '        tms_per2 = label_SetComplex2_time1(5)
    '    Else
    '        tms_per2 = 100
    '    End If


    '    'Catch exp As Exception
    '    '    exp.ToString()
    '    'End Try
    'End Sub




    Sub hu_cnv() '토양온도
        Dim i1(4) As Integer ', j As Integer
        Dim k1_A As Single = 0, M1_A As Single = 0
        'Dim k1_B As Single = 0, M1_B As Single = 0
        Dim m2_A As Integer, m3_A As Integer, m4_A As Integer, m5_A As Integer
        '  Dim m2_B As Integer, m3_B As Integer, m4_B As Integer, m5_B As Integer


        tms_per5_A = 0
        ' tms_per5_B = 0
        Try

            k1_A = wt_sv_A                   '현재지습######################
            '  k1_B = wt_sv_B                   '현재지습######################
            M1_A = 20 'temp_a(0)                    '현재지온###################### 
            '  M1_B = 20 'temp_a(0)                    '현재지온###################### 

            m2_A = label_Badge_Temperature_A(1)         '최저지온   [phg] 타입들이 변경
            m3_A = label_Badge_Temperature_A(0)         '최고지온[phg] 타입들이 변경
            m4_A = label_Badge_Temperature_A(3)         '최저제한[phg] 타입들이 변경
            m5_A = label_Badge_Temperature_A(2)         '최고제한[phg] 타입들이 변경


            If cb_SetComplex3_A(6) = True Then          '"  지온센서 제한? 예"
                If M1_A < m2_A Then M1_A = m2_A '최저보다작다
                If M1_A > m3_A Then M1_A = m3_A '최고보다크다
                tms_per5_A = m4_A + ((M1_A - m2_A) * ((m5_A - m4_A) / (m3_A - m2_A)))
            Else
                tms_per5_A = 0
            End If

            'If cb_SetComplex3_B(6) = True Then          '"  지온센서 제한? 예"
            '    If M1_B < m2_B Then M1_B = m2_B '최저보다작다
            '    If M1_B > m3_B Then M1_B = m3_B '최고보다크다
            '    tms_per5_B = m4_B + ((M1_B - m2_B) * ((m5_B - m4_B) / (m3_B - m2_B)))
            'Else
            '    tms_per5_B = 0
            'End If



        Catch exp As Exception
            exp.ToString()
        End Try

    End Sub


    Sub auto_vn2()                      '복합제어제어 EC,PH조절 구하기     '																						
        Dim j2(5) As Single

        Try
            'vnt_cp(0) = 0     '
            'vnt_cp(1) = 0
            '' vnt_cp(2) = 0               'EC_HIGH_CONT
            'tms_per3 = 0

            Dim K1 As Integer = temp_c(1) / 10              '현재일사량###########

            Dim K2_A As Integer = label_solar_ECControl_C_A(1)              '설정일사 '흐린날
            Dim K3_A As Integer = label_solar_ECControl_C_A(0) * 60        '누적시간
            Dim K4_A As Single = label_solar_ECControl_C_A(2)        '제한값


            Dim M2_A As Integer = label_solar_ECControl_S_A(1)      '설정일사  ' 맑은날
            Dim M3_A As Integer = label_solar_ECControl_S_A(0) * 60   '누적시간
            Dim M4_A As Single = label_solar_ECControl_S_A(2)                '제한값

            Dim K2_B As Integer = label_solar_ECControl_C_B(1)              '설정일사 '흐린날
            Dim K3_B As Integer = label_solar_ECControl_C_B(0) * 60        '누적시간
            Dim K4_B As Single = label_solar_ECControl_C_B(2)        '제한값


            Dim M2_B As Integer = label_solar_ECControl_S_B(1)      '설정일사  ' 맑은날
            Dim M3_B As Integer = label_solar_ECControl_S_B(0) * 60   '누적시간
            Dim M4_B As Single = label_solar_ECControl_S_B(2)                '제한값



            If cb_SetComplex3_A(0) = True Then          '"  ec센서 제한? 흐린날"
                If S0ST_BT1 = 0 Then
                    If ilsa_q_cnt_A(0) >= K3_A Then
                        vnt_cp_A(0) = K4_A
                    End If
                End If
            Else
                ilsa_q_cnt_A(0) = 0
                vnt_cp_A(0) = 0
            End If

            If cb_SetComplex3_A(1) = True Then          '"  센서 맑은날제한? 예"
                If S0ST_BT1 = 0 Then
                    If ilsa_q_cnt_A(1) >= M3_A Then
                        vnt_cp_A(1) = M4_A
                    End If
                End If
            Else
                ilsa_q_cnt_A(1) = 0
                vnt_cp_A(1) = 0
            End If

            '/////////////////////////////////////////////////////////////////////////////////
            If cb_SetComplex3_B(0) = True Then          '"  ec센서 제한? 흐린날"
                If S0ST_BT1 = 0 Then
                    If ilsa_q_cnt_B(0) >= K3_B Then
                        vnt_cp_B(0) = K4_B
                    End If
                End If
            Else
                ilsa_q_cnt_B(0) = 0
                vnt_cp_B(0) = 0
            End If

            If cb_SetComplex3_B(1) = True Then          '"  센서 맑은날제한? 예"
                If S0ST_BT1 = 0 Then
                    If ilsa_q_cnt_B(1) >= M3_B Then
                        vnt_cp_B(1) = M4_B
                    End If
                End If
            Else
                ilsa_q_cnt_B(1) = 0
                vnt_cp_B(1) = 0
            End If
            '/////////////////////////////////////////////////////////////////////////////////

            Dim E1_A As Single = MODULE1.label_WatherBase_ECSetting_A(0)       '설정1
            Dim E2_A As Single = MODULE1.label_WatherBase_ECSetting_A(1)      '설정2
            Dim E3_A As Single = MODULE1.label_WatherBase_ECSetting_A(2)       'EC조절1
            Dim E4_A As Single = MODULE1.label_WatherBase_ECSetting_A(3)         'EC조절2
            Dim E5_A As Integer = MODULE1.label_WatherBase_ECSetting_A(4)        '공급조절1
            Dim E6_A As Integer = MODULE1.label_WatherBase_ECSetting_A(5)         '공급조절2

            Dim E7_A As Single = 0            '현재배액EC측정량  - ec설정값


            If out_ec_A > 90 Then
                E7_A = areaSetDataList("Area1").ECValue * -1
            Else
                E7_A = out_ec_A - areaSetDataList("Area1").ECValue
            End If

            'Dim E1_B As Single = MODULE1.label_WatherBase_ECSetting_B(0)       '설정1
            'Dim E2_B As Single = MODULE1.label_WatherBase_ECSetting_B(1)      '설정2
            'Dim E3_B As Single = MODULE1.label_WatherBase_ECSetting_B(2)       'EC조절1
            'Dim E4_B As Single = MODULE1.label_WatherBase_ECSetting_B(3)         'EC조절2
            'Dim E5_B As Integer = MODULE1.label_WatherBase_ECSetting_B(4)        '공급조절1
            'Dim E6_B As Integer = MODULE1.label_WatherBase_ECSetting_B(5)         '공급조절2
            'Dim E7_B As Single = out_ec_A - areaSetDataList("Area" + (MODULE1.ud_SetBase(1) + 1).ToString).ECValue            '현재배액EC측정량  - ec설정값

            If cb_SetComplex3_A(2) = True Then          '"  배액EC 기준 EC,공급량조절? 예"
                If S0ST_BT1 = 0 Then
                    vnt_cp_A(2) = E3_A + (E7_A - E1_A) * (E4_A - E3_A) / (E2_A - E1_A)
                    tms_per3_A = E5_A + (E7_A - E1_A) * (E6_A - E5_A) / (E2_A - E1_A)
                End If
            Else
                vnt_cp_A(2) = 0
                tms_per3_A = 0
            End If

            'If cb_SetComplex3_B(2) = True Then          '"  배액EC 기준 EC,공급량조절? 예"
            '    If S0ST_BT1 = 0 Then
            '        vnt_cp_B(2) = E3_B + (E7_B - E1_B) * (E4_B - E3_B) / (E2_B - E1_B)
            '        tms_per3_B = E5_B + (E7_B - E1_B) * (E6_B - E5_B) / (E2_B - E1_B)
            '    End If
            'Else
            '    vnt_cp_B(2) = 0
            '    tms_per3_B = 0
            'End If



            If S0ST_BT2 = 2 Then
                vnt_cp_B(2) = vnt_cp_B(0) - vnt_cp_B(1)
                vnt_cp_A(2) = 0
                'ElseIf S0ST_BT2 = 3 Then
                '    vnt_cp_A(2) = (vnt_cp_A(2) + vnt_cp_A(0)) - vnt_cp_A(1)
                '    vnt_cp_B(2) = (vnt_cp_B(2) + vnt_cp_B(0)) - vnt_cp_B(1)
            ElseIf S0ST_BT2 = 3 Then
                vnt_cp_A(2) = (vnt_cp_A(2) + vnt_cp_A(0)) - vnt_cp_A(1)
                vnt_cp_B(2) = vnt_cp_B(0) - vnt_cp_B(1)
            Else

                vnt_cp_A(2) = (vnt_cp_A(2) + vnt_cp_A(0)) - vnt_cp_A(1)
                vnt_cp_B(2) = 0
            End If




        Catch exp As Exception

            exp.ToString()
        End Try

    End Sub
    Sub per_vn()                      '배지함수에 따라 관수제한구하기     '																						

        Dim i1_A(1) As Single
        ' Dim i1_B(1) As Single
        Dim sw_A As Integer
        ' Dim sw_B As Integer
        Try


            sw_A = label_Badge_high_A(0)      '설정함수
            i1_A(0) = wt_sv_A
            i1_A(1) = label_Badge_high_A(1)         '제한관수%
            tms_per6_A = 0

            'sw_B = label_Badge_high_B(0)      '설정함수
            'i1_B(0) = wt_sv_B
            'i1_B(1) = label_Badge_high_B(1)         '제한관수%
            'tms_per6_B = 0

            If cb_SetComplex3_A(5) = True Then                  '사용제어
                If sw_A < i1_A(0) Then
                    tms_per6_A = i1_A(1)
                End If
            End If

            'If cb_SetComplex3_B(5) = True Then                  '사용제어
            '    If sw_B < i1_B(0) Then
            '        tms_per6_B = i1_B(1)
            '    End If
            'End If



            'Dim E1 As Single = MODULE1.label_ET(0)       '증산1
            'Dim E2 As Single = MODULE1.label_ET(1)      '증산 2
            'Dim E3 As Integer = MODULE1.label_ET(2)        '비례공급 1
            'Dim E4 As Integer = MODULE1.label_ET(3)         '비례공급 2
            'Dim E5 As Single = Math.Round(ET_da(0), 1) / Math.Round(ilsa1_temp, 1) * 100        '제어 증산량 / 제어 일사 * 100  
            'Dim E6 As Integer = MODULE1.label_ET(4)


            Dim test As String = ""
            tms_per4_A = 0
            '  tms_per4_B = 0

            'If cb_SetComplex3(7) = True And E6 <= tms_ch1 + 1 Then

            '    If E5 <= E1 Then
            '        tms_per4 = E3
            '    ElseIf E5 >= E2 Then
            '        tms_per4 = E4
            '    Else
            '        tms_per4 = E3 + (E5 - E1) * (E4 - E3) / (E2 - E1)
            '    End If

            '  End If





        Catch exp As Exception

            exp.ToString()
        End Try
    End Sub




   

    

  





End Module
