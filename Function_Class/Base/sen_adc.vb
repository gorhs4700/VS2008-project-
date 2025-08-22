Module sen_adc

    Public Sub chk_adc() '온도adc

        If temp_cnt(0) >= 20 Then
            temp_cnt(0) = 0
            temp_a(0) = 0
            temp_a(0) = temp_b(0) / 20                  '배지온도
            temp_a(1) = temp_d(1) / 20                  ' frm.SmartADC1.ReadData(1)       '일사
            temp_a(2) = temp_d(2) / 20                  'frm.SmartADC1.ReadData(2)       '배지수분
            temp_b(0) = 0
            temp_d(1) = 0
            temp_d(2) = 0

            If radio_SetBase(12) = 0 Then        '배지온도노드 (무게방식)
                'val_temp2(ZB_BUF(1), 0)     '배지온도(무선)       
                'val_humi()                  '배지수분

                '  val_temp3(ZB_BUF(1), 0)   <<< 181213 주석처리


                temp_c(0) = Val(ZB_BUF_EX_A(0) + ud_SensorCorrenction(5))   '온도보정값
            Else
                val_temp2(temp_a(0), 0)     '배지온도(tdr)

                ZB_BUF(0) = Val(temp_a(2))
                ex_cnt_A(3) = 0
                ex_rxd_bit_A(3) = 0
            End If

            'If cb_SetBase_B(0) = True Then
            '    temp_c_B = Val(ZB_BUF_EX_B(0))
            'End If


            val_ilsa()                  '일사센서

        Else
            temp_cnt(0) = temp_cnt(0) + 1
            temp_b(0) = temp_b(0) + Main.SmartADC1.ReadData(0)
            temp_d(1) = temp_d(1) + Main.SmartADC1.ReadData(1)
            temp_d(2) = temp_d(2) + Main.SmartADC1.ReadData(2)
        End If

        '    ex_rxd_bit_A(0) = 0   '통신에러카운터 초기화
        '    ex_cnt_A(0) = 0
        adc_a3()
        pp_temp()
    End Sub

    Public Sub adc_a3()                     'ec,ph,do-adc혼합통방식
        Dim tss(3) As Single, i As Integer



        If temp_cnt(7) >= 21 Then temp_cnt(7) = 0
        ec_q(temp_cnt(7)) = Main.SmartADC1.ReadData(3)
        For i = 0 To 20
            tss(0) = tss(0) + ec_q(i)
        Next i
        tss(0) = tss(0) / 21

        EC_ADC_Value = tss(0)
        If EC_modOn = True Then
            val_ec2(tss(0))
        Else
            val_ec(tss(0))
        End If

        ph_q(temp_cnt(7)) = Main.SmartADC1.ReadData(4)
        For i = 0 To 20
            tss(1) = tss(1) + ph_q(i)
        Next i
        tss(1) = tss(1) / 21

        pH_ADC_Value = tss(1)
        If pH_modOn = True Then
            val_ph2(tss(1))
        Else
            val_ph(tss(1))
        End If

        do_q(temp_cnt(7)) = Main.SmartADC1.ReadData(5) ' t  
        For i = 0 To 20
            tss(2) = tss(2) + do_q(i)
        Next i
        tss(2) = tss(2) / 21
        val_do(tss(2))
        temp_cnt(7) = temp_cnt(7) + 1


    End Sub

    Public Sub pp_temp()
        Dim ssa(3) As Single, x2 As Integer

        If main_st = 0 Then Return
        If S0ST_BT1 = 0 Then        '관수시작
            x2 = 20
        Else
            x2 = 100
        End If
        If old_th(3) = 0 Then old_th(3) = temp_a(3)
        If old_th(3) >= (temp_a(3) + 1) Or old_th(3) < (temp_a(3) - 1) Then old_th(3) = temp_a(3)
        If temp_a(3) = Format(old_th(3), "#0.00") Then
        Else
            If temp_a(3) > Format(old_th(3), "#0.00") Then
                ssa(0) = (temp_a(3) - old_th(3)) / x2     '200
                old_th(3) = old_th(3) + ssa(0)
            Else
                ssa(0) = (old_th(3) - temp_a(3)) / x2
                old_th(3) = old_th(3) - ssa(0)
            End If
        End If
        temp_c(3) = old_th(3) ' + ud_SensorCorrenction(0))   'ec보정값


        If old_th(4) = 0 Then old_th(4) = temp_a(4)
        If old_th(4) >= (temp_a(4) + 1) Or old_th(4) < (temp_a(4) - 1) Then old_th(4) = temp_a(4)
        If temp_a(4) = Format(old_th(4), "#0.00") Then

        Else
            If temp_a(4) > Format(old_th(4), "#0.00") Then
                ssa(0) = (temp_a(4) - old_th(4)) / x2
                old_th(4) = old_th(4) + ssa(0)
            Else
                ssa(0) = (old_th(4) - temp_a(4)) / x2
                old_th(4) = old_th(4) - ssa(0)
            End If
        End If

        temp_c(4) = old_th(4) '   'ph
        'textTset5 = temp_c(3) & "/" & temp_c(4)

        If old_th(5) = 0 Then old_th(5) = temp_a(5)
        If old_th(5) >= (temp_a(5) + 1) Or old_th(5) < (temp_a(5) - 1) Then old_th(5) = temp_a(5)
        If temp_a(5) = Format(old_th(5), "#0.00") Then
        Else
            If temp_a(5) > Format(old_th(5), "#0.00") Then
                ssa(0) = (temp_a(5) - old_th(5)) / x2
                old_th(5) = old_th(5) + ssa(0)
            Else
                ssa(0) = (old_th(5) - temp_a(5)) / x2
                old_th(5) = old_th(5) - ssa(0)
            End If
        End If
        temp_c(5) = old_th(5) + ud_SensorCorrenction(3) '   'do보


    End Sub

    'Sub val_temp(ByVal tss As Single, ByVal i As Integer)                              '유선온도
    '    Dim real_temp As Single
    '    Dim ssa As Single

    '    temp_x(0) = temp_a(0)
    '    If temp_a(0) <= 1390 Then
    '        real_temp = 800
    '    End If
    '    If 1390 <= temp_a(0) And temp_a(0) < 2287 Then
    '        '1995 - 1718 = 297
    '        real_temp = (temp_a(0) - 1390) / 3
    '        real_temp = 800 - real_temp
    '    End If

    '    ' 30~20
    '    If 2287 <= temp_a(0) And temp_a(0) < 2540 Then
    '        ' 235
    '        real_temp = (temp_a(0) - 2287) / 2.53
    '        real_temp = 500 - real_temp
    '    End If

    '    ' 20~10
    '    If 2540 <= temp_a(0) And temp_a(0) < 2744 Then
    '        '195
    '        real_temp = (temp_a(0) - 2540) / 2.04
    '        real_temp = 400 - real_temp
    '    End If

    '    ' 10~0
    '    If 2744 <= temp_a(0) And temp_a(0) < 2899 Then
    '        ' 159
    '        real_temp = (temp_a(0) - 2744) / 1.55
    '        real_temp = 300 - real_temp
    '    End If

    '    ' 0~-10
    '    If 2899 <= temp_a(0) And temp_a(0) < 3005 Then
    '        ' 115
    '        real_temp = (temp_a(0) - 2899) / 1.06
    '        real_temp = 200 - real_temp
    '    End If

    '    ' -10~-20
    '    If 3005 <= temp_a(0) And temp_a(0) < 3079 Then
    '        ' 79
    '        real_temp = (temp_a(0) - 3005) / 0.74
    '        real_temp = 100 - real_temp
    '    End If

    '    If 3131 < temp_a(0) Then
    '        real_temp = -20
    '    End If

    '    real_temp = (real_temp / 10) - 20
    '    temp_a(0) = real_temp
    '    If old_th(0) = 0 Then old_th(0) = temp_a(0)
    '    If temp_a(0) = old_th(0) Then
    '        temp_c(0) = Val(temp_a(0) + ud_SensorCorrenction(5))   '온도보정값
    '    Else
    '        If temp_a(0) > old_th(0) Then
    '            ssa = (temp_a(0) - old_th(0))
    '            old_th(0) = old_th(0) + (ssa / 2)
    '        Else
    '            ssa = (old_th(0) - temp_a(0))
    '            old_th(0) = old_th(0) - (ssa / 2)

    '        End If
    '        temp_c(0) = Val(old_th(0) + ud_SensorCorrenction(5))   '온도보정값

    '    End If
    '    If temp_c(0) < -20.0 Then temp_c(0) = -24.0
    'End Sub
    Sub val_temp2(ByVal tss As Single, ByVal i As Integer)       '무선배지온도
        Dim real_temp As Single
        Dim ssa As Single
        textTset = tss

        If tss > 3631 Then
            real_temp = 1000
        Else
            ' 70~60
            If 415 <= tss And tss < 3631 Then
                '906
                real_temp = (3631 - tss) / 3.6
                real_temp = 1000 - real_temp
            End If


            ' -10~-20
            If 415 > tss Then             ' 
                real_temp = (415 - tss) / 4
                real_temp = 100 - real_temp
            End If

            If 10 > tss Then
                real_temp = -21
            End If
        End If




        Try
            ''[phg 180529]
            'tss = tss + 30


            '' 70도 이상
            'If tss > 9390 Then
            '    real_temp = 900
            'End If

            '' 70~40
            'If 6260 <= tss And tss < 9390 Then
            '    '922
            '    real_temp = (9390 - tss) / 10.43
            '    real_temp = 900 - real_temp
            'End If

            '' 40~0
            'If 2192 <= tss And tss < 6260 Then
            '    real_temp = (6260 - tss) / 10.17
            '    real_temp = 600 - real_temp
            'End If

            '' 0~-10
            'If 1221 <= tss And tss < 2192 Then
            '    real_temp = (2192 - tss) / 9.71
            '    real_temp = 200 - real_temp
            'End If

            '' -10~-20
            'If 300 <= tss And tss < 1221 Then
            '    ' 365
            '    real_temp = (1221 - tss) / 9.21
            '    real_temp = 100 - real_temp
            'End If

            'If 300 > tss Then
            '    real_temp = -21
            'End If



            real_temp = (real_temp / 10) - 20
            temp_a(0) = real_temp


            If old_th(0) = 0 Then old_th(0) = temp_a(0)
            If temp_a(0) = old_th(0) Then
                temp_c(0) = Format(Val(old_th(0) + ud_SensorCorrenction(5)), "##0.0")   '온도보정값

            Else
                If temp_a(0) > old_th(0) Then
                    ssa = (temp_a(0) - old_th(0))
                    old_th(0) = old_th(0) + (ssa / 2)

                Else
                    ssa = (old_th(0) - temp_a(0))
                    old_th(0) = old_th(0) - (ssa / 2)

                End If

                temp_c(0) = Format(Val(old_th(0) + ud_SensorCorrenction(5)), "##0.0")
            End If
            textTset2 = old_th(0)
            If temp_c(0) < -20.0 Then temp_c(0) = -24.0
        Catch exp As Exception
            exp.ToString()
        End Try
    End Sub

    'Sub val_temp3(ByVal tss As Single, ByVal i As Integer)       '유선배지온도
    '    Dim real_temp As Single
    '    Dim ssa As Single
    '    Try
    '        ' temp_a(i) = tss
    '        ' 60 이상
    '        ' 80 이상
    '        temp_x(0) = tss
    '        If tss < 3424 Then
    '            real_temp = 110
    '        End If
    '        ' 80~60
    '        If 3424 <= tss And tss < 5237 Then
    '            '906
    '            real_temp = (tss - 3424) / 9.06
    '            real_temp = 1000 - real_temp
    '        End If

    '        ' 60~40
    '        If 5237 <= tss And tss < 7369 Then
    '            '  1067
    '            real_temp = (tss - 5237) / 10.67
    '            real_temp = 800 - real_temp
    '        End If

    '        ' 40~30
    '        If 7369 <= tss And tss < 8368 Then
    '            ' 999
    '            real_temp = (tss - 7369) / 9.99
    '            real_temp = 600 - real_temp
    '        End If

    '        ' 30~20
    '        If 8368 <= tss And tss < 9250 Then
    '            '882
    '            real_temp = (tss - 8368) / 8.82
    '            real_temp = 500 - real_temp
    '        End If
    '        ' 20~10
    '        If 9250 <= tss And tss < 9942 Then
    '            '692
    '            real_temp = (tss - 9250) / 6.92
    '            real_temp = 400 - real_temp
    '        End If

    '        ' 10~0
    '        If 9942 <= tss And tss < 10462 Then
    '            ' 520
    '            real_temp = (tss - 9942) / 5.2
    '            real_temp = 300 - real_temp
    '        End If

    '        ' 0~-10
    '        If 10462 <= tss And tss < 10832 Then
    '            ' 370
    '            real_temp = (tss - 10462) / 3.7
    '            real_temp = 200 - real_temp
    '        End If

    '        ' -10~-20
    '        If 10832 <= tss And tss < 11062 Then
    '            ' 230
    '            real_temp = (tss - 10832) / 2.3
    '            real_temp = 100 - real_temp
    '        End If

    '        If 11062 <= tss Then
    '            real_temp = -21
    '        End If
    '        real_temp = (real_temp / 10) - 20
    '        temp_a(0) = real_temp
    '        If old_th(0) = 0 Then old_th(0) = temp_a(0)
    '        If temp_a(0) = old_th(0) Then
    '            temp_c(0) = Val(temp_a(0) + ud_SensorCorrenction(5))   '온도보정값
    '        Else
    '            If temp_a(0) > old_th(0) Then
    '                ssa = (temp_a(0) - old_th(0))
    '                old_th(0) = old_th(0) + (ssa / 2)
    '            Else
    '                ssa = (old_th(0) - temp_a(0))
    '                old_th(0) = old_th(0) - (ssa / 2)

    '            End If
    '            temp_c(0) = Val(old_th(0) + ud_SensorCorrenction(5))   '온도보정값

    '        End If
    '        If temp_c(0) < -20.0 Then temp_c(0) = -24.0
    '    Catch exp As Exception
    '        exp.ToString()
    '    End Try
    'End Sub

    'Public Sub val_humi()                           '배지무선센서
    '    Dim Temp As Single, s(1) As Single
    '    Dim up_humi As Single, ssa As Single, tmp_x As Integer
    '    Dim q As Integer = 0
    '    Try
    '        If temp_c(0) >= 26 Then
    '            q = (temp_c(0) - 26) * 2
    '            If q > 15 Then q = 15
    '        End If


    '        Select Case radio_SetBase(12)

    '            Case 1                  '무선 배액,수분   ' 배액측정 센서 노드  + 배지온도 수분측정장치 노드 + tdr
    '                Dim z As Integer = 2000 - (ud_SensorCorrenction(6) * 100)
    '                Dim Y As Integer = (z * 40) / 100
    '                temp_x(2) = ZB_BUF(0)
    '                Temp = ZB_BUF(0)

    '                If wt_int = 0 Then wt_int = Temp
    '                total_lod = Temp / 40
    '                tmp_x = wt_int


    '                If Temp >= 1000 Then
    '                    up_humi = 99.9

    '                Else



    '                    If (tmp_x - z) + Y <= Temp Then
    '                        up_humi = (Temp - (tmp_x - z)) / (z / 100)
    '                    Else
    '                        Dim w As Single = (((tmp_x - z) + Y) - Temp)
    '                        w = w / ((tmp_x - z) + Y) * 100
    '                        up_humi = 40 - ((40 * w) / 100)

    '                    End If
    '                End If


    '            Case 0                   '무선 배무게   '   '   배지온도 수분측정장치 노드 + tdr
    '                Dim z As Integer = 2000 - (ud_SensorCorrenction(6) * 100)
    '                Dim Y As Integer = (z * 40) / 100
    '                temp_x(2) = Val(ZB_BUF(0))

    '                Temp = Val(ZB_BUF(0))  '- (q * 5)
    '                If wt_int = 0 Then wt_int = ZB_BUF(0)
    '                total_lod = (wt_int - 500) / 100
    '                tmp_x = wt_int

    '                If Temp >= 10000 Then
    '                    up_humi = 99.9

    '                    temp_a(2) = 99.9
    '                Else

    '                    If (tmp_x - z) + Y <= Temp Then
    '                        up_humi = (Temp - (tmp_x - z)) / (z / 100)
    '                    Else
    '                        Dim w As Single = (((tmp_x - z) + Y) - Temp)
    '                        w = w / ((tmp_x - z) + Y) * 100
    '                        up_humi = 40 - ((40 * w) / 100)
    '                        temp_a(2) = 40 - ((40 * w) / 100)
    '                    End If
    '                End If

    '        End Select



    '        If old_th(1) = 0 Then old_th(1) = up_humi
    '        If up_humi = old_th(1) Then
    '            temp_c(2) = up_humi
    '        Else
    '            If up_humi > old_th(1) Then
    '                ssa = (up_humi - old_th(1)) / 4
    '                old_th(1) = old_th(1) + ssa
    '            Else
    '                ssa = (old_th(1) - up_humi) / 4
    '                old_th(1) = old_th(1) - ssa
    '            End If
    '            temp_c(2) = old_th(1)
    '        End If

    '        If temp_c(2) < 1 Then temp_c(2) = 0
    '        If temp_c(2) >= 100 Then temp_c(2) = 99.7

    '        If wt_q(0) = 0 Then wt_q(0) = temp_c(2)
    '        If wt_q(0) < temp_c(2) Then
    '            wt_q(0) = temp_c(2)
    '        End If


    '    Catch exp As Exception
    '        exp.ToString()
    '    End Try
    'End Sub
    'Public Sub val_humi2()                      '유선배지수분
    '    Dim Temp As Single, s(1) As Single
    '    Dim up_humi As Single, ssa As Single, tmp_x As Integer
    '    Dim q As Integer = 0
    '    Try
    '        If temp_c(0) >= 26 Then
    '            q = (temp_c(0) - 26) * 2
    '            If q > 15 Then q = 15
    '        End If


    '        Dim z As Integer = 2000 - (ud_SensorCorrenction(6) * 100)
    '        Dim Y As Integer = (z * 40) / 100
    '        'temp_x(2) = temp_a(2)
    '        Temp = temp_a(2)

    '        If wt_int = 0 Then wt_int = Temp
    '        total_lod = Temp / 40
    '        tmp_x = wt_int

    '        If Temp >= 10000 Then
    '            up_humi = 99.9

    '        Else

    '            If (tmp_x - z) + Y <= Temp Then
    '                up_humi = (Temp - (tmp_x - z)) / (z / 100)
    '            Else
    '                Dim w As Single = (((tmp_x - z) + Y) - Temp)
    '                w = w / ((tmp_x - z) + Y) * 100
    '                up_humi = 40 - ((40 * w) / 100)

    '            End If
    '        End If




    '        If old_th(1) = 0 Then old_th(1) = up_humi
    '        If up_humi = old_th(1) Then
    '            temp_c(2) = up_humi
    '        Else
    '            If up_humi > old_th(1) Then
    '                ssa = (up_humi - old_th(1)) / 4
    '                old_th(1) = old_th(1) + ssa
    '            Else
    '                ssa = (old_th(1) - up_humi) / 4
    '                old_th(1) = old_th(1) - ssa
    '            End If
    '            temp_c(2) = old_th(1)
    '        End If

    '        If temp_c(2) < 1 Then temp_c(2) = 0
    '        If temp_c(2) >= 100 Then temp_c(2) = 99.7

    '        If wt_q(0) = 0 Then wt_q(0) = temp_c(2)
    '        If wt_q(0) < temp_c(2) Then
    '            wt_q(0) = temp_c(2)
    '        End If


    '    Catch exp As Exception
    '        exp.ToString()
    '    End Try
    'End Sub
    Public Sub val_ilsa()
        Dim Temp As Single
        Dim real_ilsa As Single
        Dim up_ilsa As Single, ssa As Single
        Dim k As Integer
        Dim x As Single = 2 + (temp_a(1) / 10000)


        Temp = temp_a(1)
        '  이상
        temp_x(1) = temp_a(1)

        If Temp < 3500 Then
            If 2 < Temp And Temp < 3500 Then
                up_ilsa = Temp / 2  '2.1
                real_ilsa = up_ilsa
            End If
            If 2 > Temp Then
                up_ilsa = 0
                real_ilsa = 0
            End If
            ex_rxd_bit_A(4) = 0
        Else
            real_ilsa = 0
            up_ilsa = 0
            ex_rxd_bit_A(4) = 1
        End If




        k = (real_ilsa * ud_SensorCorrenction(4)) / 100
        temp_a(1) = real_ilsa
        temp_c(1) = up_ilsa + k

        If old_th(2) = 0 Then old_th(2) = temp_c(1)
        If temp_c(1) = old_th(2) Then

        Else
            If temp_c(1) > old_th(2) Then
                ssa = (temp_c(1) - old_th(2)) / 3
                old_th(2) = old_th(2) + ssa
            Else
                ssa = (old_th(2) - temp_c(1)) / 3
                old_th(2) = old_th(2) - ssa
            End If


            temp_c(1) = old_th(2)
        End If

        'temp_c(1) = 750  '[phg180201]살려둠

    End Sub

    'Public Sub val_ec(ByVal tss As Single)       'ec
    '    Dim Temp As Single
    '    Dim real_Temp As Single

    '    temp_x(3) = tss
    '    Temp = tss
    '    Temp = Temp - 1
    '    ts_aa(0) = Temp
    '    '  15이상
    '    Dim z As Single = (Temp - 690) / 10

    '    If radio_SetBase(10) = 1 Then   '디아케이컨버트
    '        If Temp > 4090 Then
    '            real_Temp = 11.0
    '        End If
    '        If 1 <= Temp And Temp < 4096 Then
    '            real_Temp = (Temp - 1) / 372
    '            real_Temp = real_Temp
    '        End If
    '    Else
    '        If Temp < 600 Then
    '            real_Temp = 0
    '        Else
    '            If 1000 <= Temp And Temp < 1422 Then
    '                real_Temp = (Temp - 1000) / 350
    '                real_Temp = real_Temp
    '            Else
    '                If 1422 <= Temp And Temp < 1765 Then
    '                    real_Temp = (Temp - 1422) / 857
    '                    real_Temp = 1 + real_Temp
    '                Else
    '                    If 1765 <= Temp And Temp < 2237 Then
    '                        real_Temp = (Temp - 1765) / 224
    '                        real_Temp = 1.4 + real_Temp
    '                    Else
    '                        If 2237 <= Temp And Temp < 3000 Then
    '                            real_Temp = (Temp - 2237) / 93.3
    '                            real_Temp = 3.5 + real_Temp
    '                        End If
    '                    End If
    '                End If
    '            End If
    '        End If

    '        'If Temp < 750 Then
    '        '    real_Temp = 0
    '        'Else
    '        '    If Temp > 4000 Then
    '        '        real_Temp = 11.0
    '        '    End If
    '        '    If 750 <= Temp And Temp < 1296 Then
    '        '        real_Temp = (Temp - 750) / 260
    '        '        real_Temp = real_Temp
    '        '    Else
    '        '        If 1296 <= Temp And Temp < 3000 Then
    '        '            real_Temp = (Temp - 1296) / 163
    '        '            real_Temp = real_Temp + 2
    '        '        Else
    '        '            real_Temp = 8
    '        '        End If
    '        '    End If
    '        'End If
    '    End If
    '    psd_ec = Format(Val(real_Temp), "#0.00")
    '    temp_a(3) = Format(Val(real_Temp), "#0.00")
    '    temp_a(3) = Val(temp_a(3) + ud_SensorCorrenction(0))       '보정값

    '    If temp_a(3) < 0 Then
    '        temp_a(3) = 0
    '    End If
    'End Sub

    Public Sub val_ec(ByVal tss As Single)       'ec
        Dim Temp As Single
        Dim real_Temp As Single
        Dim o_Temp As Single
        Dim x As Single '
        Dim y As Single

        temp_x(3) = tss
        Temp = tss
        'Temp = Temp
        ts_aa(0) = Temp
        '  15이상Temp
        Dim W As Single = ((Temp - 800) / 30)
        '   Dim z As Single = ((Temp - 250) * ud_SensorCorrenction(0)) / 300   '센서 보정

        'If radio_SetBase(10) = 1 Then   '디아케이컨버트


        '    If Temp >= 4090 Then
        '        real_Temp = 11.0
        '        o_Temp = 11.0
        '    Else
        '        If Temp <= 0 Then
        '            real_Temp = 0
        '            o_Temp = 0
        '        Else
        '            ''If 500 <= Temp And Temp < 4090 Then
        '            'x = (Temp - 500) / 10
        '            'real_Temp = Temp / ((500 - x) - z)
        '            'o_Temp = Temp / (500 - x)
        '            'Else
        '            If 10 <= Temp Then
        '                '  x = (Temp * ud_SensorCorrenction(0)) / 10 ' ((Temp - 100) * 80) / 100
        '                real_Temp = Temp / (300 - x) 'Temp / ((200 + x) - z)
        '                o_Temp = Temp / 300 'Temp / (200 + x)
        '            Else
        '                real_Temp = 0.0
        '                o_Temp = 0.0
        '            End If
        '        End If

        '    End If





        '    'If Temp > 4090 Then
        '    '    real_Temp = 11.0
        '    '    o_Temp = 11.0
        '    'End If
        '    'If 1 <= Temp And Temp < 4096 Then
        '    '    real_Temp = (Temp - 1) / ((372 + W) - z)
        '    '    o_Temp = (Temp - 1) / (372 + W)
        '    '    real_Temp = real_Temp
        '    'End If
        'Else


        If 20 <= Temp Then
            x = (Temp * (-0.5)) / 10    '센서 보정

            real_Temp = Temp / (300 - x)
            o_Temp = Temp / (300 - x)
            '  psd_ec = Format(Val(Temp / (300 - y)), "#0.00")

        Else
            If 2 <= Temp Then
                real_Temp = 0.0
                psd_ec = 0.0
                o_Temp = 0.0
            Else
                real_Temp = -0.1
                psd_ec = -0.1
                o_Temp = -0.1
            End If
        End If


        'If Temp < 250 Then
        '    real_Temp = 0
        '    o_Temp = 0
        'Else

        '    If Temp > 4000 Then
        '        real_Temp = 14.0
        '        o_Temp = 14.0
        '    Else
        '        If 250 <= Temp And Temp < 4000 Then
        '            real_Temp = (Temp - 250) / ((370 + W)) '- z)
        '            o_Temp = (Temp - 250) / (370 + W)
        '            real_Temp = real_Temp
        '        End If

        '    End If
        'End If

        'End If
        psd_ec = Format(Val(real_Temp), "#0.00")
        psd_ec_o = Format(Val(o_Temp), "#0.00")
        temp_a(3) = Format(Val(real_Temp + ud_SensorCorrenction(0)), "#0.00")
        'temp_a(3) = Val(temp_a(3))  + ud_SensorCorrenction(0))       '보정값

        If temp_a(3) < 0 Then
            temp_a(3) = 0
        End If
    End Sub


    Public Sub val_ec2(ByVal tss As Single)       '소프트웨어 보정ec
        Dim Temp As Single
        Dim real_Temp As Single
        Dim o_Temp As Single


        temp_x(3) = tss
        Temp = tss
        'Temp = Temp
        ts_aa(0) = Temp
        '  15이상Temp
        Dim W As Single = ((Temp - 800) / 30)

        Dim dif As Double = Math.Round((EC_High_Value - EC_Low_Value) / 3.6, 0)

        Dim zero As Double = EC_Low_Value - Math.Round(1.4 * dif, 0)
        Dim max As Double = Math.Round(14 * dif, 0)


        If dif > 425 And dif < 485 Then
            EC_modOn = False
            EC_ADC_Error = True
            Return
        End If


        If Temp < 20 Then
            real_Temp = 0.0
            psd_ec = 0.0
            o_Temp = 0.0
        ElseIf Temp > max Then
            real_Temp = 14.0
            psd_ec = 14.0
            o_Temp = 14.0
        Else
            real_Temp = 1.4 + ((Temp - EC_Low_Value) / dif)
            o_Temp = 1.4 + ((Temp - EC_Low_Value) / dif)
        End If




        psd_ec = Format(Val(real_Temp), "#0.00")
        psd_ec_o = Format(Val(o_Temp), "#0.00")
        temp_a(3) = Format(Val(real_Temp + ud_SensorCorrenction(0)), "#0.00")
        'temp_a(3) = Val(temp_a(3))  + ud_SensorCorrenction(0))       '보정값

        If temp_a(3) < 0 Then
            temp_a(3) = 0
        End If
    End Sub

    Public Sub val_ph(ByVal tss As Single)           'ph
        Dim Temp As Single
        Dim real_Temp As Single
        Dim o_Temp As Single
        Try
            temp_x(4) = tss
            Temp = tss
            Temp = Temp - 1
            ts_aa(1) = Temp
            Dim z As Single = 0 ' ((Temp - 1000) * ud_SensorCorrenction(2)) / 300
            Dim x As Single = Temp - 1000
            'If radio_SetBase(10) = 1 Then   '디아케이컨버트

            '    If Temp >= 4000 Then
            '        real_Temp = 15.0
            '        o_Temp = 15.0
            '    End If

            '    If 1 <= Temp And Temp < 1240 Then
            '        real_Temp = (Temp - 1) / (310 - z)
            '        o_Temp = (Temp - 1) / (310)
            '        real_Temp = real_Temp
            '    End If
            '    If 1240 <= Temp And Temp < 4000 Then
            '        real_Temp = (Temp - 1240) / (170 - z)
            '        real_Temp = real_Temp + 4
            '        o_Temp = (Temp - 1240) / (170)
            '        o_Temp = o_Temp + 4
            '    End If


            'Else

            If Temp >= 4000 Then
                real_Temp = 14.0
                psd_ph = 14.0
            Else
                If 1 <= Temp And Temp < 1220 Then

                    real_Temp = (Temp - 500) / (180)
                    o_Temp = (Temp - 500) / (180)
                Else
                    If 1220 <= Temp And Temp < 4000 Then

                        real_Temp = (Temp - 500) / (180)
                        o_Temp = (Temp - 500) / (180)
                    End If
                End If
            End If



            ''wsh 컨버터 개발시 
            'If Temp >= 4000 Then
            '    real_Temp = 15.0
            '    o_Temp = 15.0
            'Else
            '    If 1 <= Temp And Temp < 1240 Then
            '        real_Temp = (Temp - 1) / (310 - z)
            '        o_Temp = (Temp - 1) / (310)
            '        real_Temp = real_Temp
            '    Else
            '        If 1240 <= Temp And Temp < 4000 Then
            '            real_Temp = (Temp - 1240) / (170 - z)
            '            real_Temp = real_Temp + 4
            '            o_Temp = (Temp - 1240) / (170)
            '            o_Temp = o_Temp + 4

            '        End If
            '    End If
            'End If



            '    End If

            psd_ph = Format(Val(real_Temp), "#0.00")
            psd_ph_o = Format(Val(o_Temp), "#0.00")
            temp_a(4) = Format(Val(real_Temp + ud_SensorCorrenction(2)), "#0.00")
            ' temp_a(4) = Val(temp_a(4)) + ud_SensorCorrenction(2))       '보정값
            Arl_ph = 0
            If temp_a(4) >= 12 Or temp_a(4) <= 2 Then Arl_ph = 1
        Catch exp As Exception
            exp.ToString()
        End Try
    End Sub

    Public Sub val_ph2(ByVal tss As Single)           '소프트웨어 보정 ph
        Dim Temp As Single
        Dim real_Temp As Single
        Dim o_Temp As Single

        temp_x(4) = tss
        Temp = tss
        ' Temp = Temp - 1
        ts_aa(1) = Temp
        Dim z As Single = 0 ' ((Temp - 1000) * ud_SensorCorrenction(2)) / 300
        Dim x As Single = Temp - 1000

        Dim dif As Double = Math.Round((pH_High_Value - pH_Low_Value) / 2.86, 0)

        Dim zero As Double = pH_Low_Value - Math.Round(4 * dif, 0)
        Dim max As Double = Math.Round(14 * dif, 0)

        Try
            If Temp < zero Then
                real_Temp = 0.0
                psd_ph = 0.0
                o_Temp = 0.0
            ElseIf Temp > max Then
                real_Temp = 14.0
                psd_ph = 14.0
                o_Temp = 14.0
            Else
                real_Temp = 4 + ((Temp - pH_Low_Value) / dif)
                o_Temp = 4 + ((Temp - pH_Low_Value) / dif)
            End If




            psd_ph = Format(Val(real_Temp), "#0.00")
            psd_ph_o = Format(Val(o_Temp), "#0.00")
            temp_a(4) = Format(Val(real_Temp + ud_SensorCorrenction(2)), "#0.00")
            ' temp_a(4) = Val(temp_a(4)) + ud_SensorCorrenction(2))       '보정값
            Arl_ph = 0
            If temp_a(4) >= 12 Or temp_a(4) <= 2 Then Arl_ph = 1
        Catch exp As Exception
            exp.ToString()
        End Try
    End Sub

    Public Sub val_do(ByVal tss As Single)
        Dim Temp As Single
        Dim real_Temp As Single
        Dim o_Temp As Single
        Try
            temp_x(4) = tss
            Temp = tss
            Temp = Temp - 1
            ts_aa(2) = Temp
            Dim z As Single = 0 ' ((Temp - 1000) * ud_SensorCorrenction(2)) / 300
            Dim x As Single = Temp - 1000
            'If radio_SetBase(10) = 1 Then   '디아케이컨버트

            '    If Temp >= 4000 Then
            '        real_Temp = 15.0
            '        o_Temp = 15.0
            '    End If

            '    If 1 <= Temp And Temp < 1240 Then
            '        real_Temp = (Temp - 1) / (310 - z)
            '        o_Temp = (Temp - 1) / (310)
            '        real_Temp = real_Temp
            '    End If
            '    If 1240 <= Temp And Temp < 4000 Then
            '        real_Temp = (Temp - 1240) / (170 - z)
            '        real_Temp = real_Temp + 4
            '        o_Temp = (Temp - 1240) / (170)
            '        o_Temp = o_Temp + 4
            '    End If


            'Else

            If Temp >= 4000 Then
                real_Temp = 14.0
                psd_ph = 14.0
            Else
                If 1 <= Temp And Temp < 1220 Then

                    real_Temp = (Temp - 500) / (180)

                Else
                    If 1220 <= Temp And Temp < 4000 Then

                        real_Temp = (Temp - 500) / (180)

                    End If
                End If
            End If



            ''wsh 컨버터 개발시 
            'If Temp >= 4000 Then
            '    real_Temp = 15.0
            '    o_Temp = 15.0
            'Else
            '    If 1 <= Temp And Temp < 1240 Then
            '        real_Temp = (Temp - 1) / (310 - z)
            '        o_Temp = (Temp - 1) / (310)
            '        real_Temp = real_Temp
            '    Else
            '        If 1240 <= Temp And Temp < 4000 Then
            '            real_Temp = (Temp - 1240) / (170 - z)
            '            real_Temp = real_Temp + 4
            '            o_Temp = (Temp - 1240) / (170)
            '            o_Temp = o_Temp + 4

            '        End If
            '    End If
            'End If



            '  End If


            temp_a(5) = Format(Val(real_Temp + ud_SensorCorrenction(3)), "#0.00")
            'If radio_SetBase(11) = 0 Then   'ph*2
            '    If temp_a(5) >= 11 Or temp_a(5) <= 2 Then Arl_ph = 1
            'End If

            ' temp_a(4) = Val(temp_a(4)) + ud_SensorCorrenction(2))       '보정값
            'Arl_ph = 0
            'If temp_a(4) >= 12 Or temp_a(4) <= 2 Then Arl_ph = 1






            '
            'Dim Temp As Single
            'Dim real_Temp As Single

            'Try
            '    Temp = tss
            '    Temp = Temp - 1
            '    temp_x(5) = tss

            '    If Temp < 2146 Then
            '        real_Temp = 0
            '    Else
            '        If Temp > 4000 Then
            '            real_Temp = 12.0
            '        End If
            '        If 2146 <= Temp And Temp < 4000 Then
            '            real_Temp = (Temp - 2146) / 176.6
            '            real_Temp = real_Temp + 2
            '        End If

            '    End If

            '    temp_a(5) = Format(Val(real_Temp), "#0.00")
            '    'temp_a(5) = Val(temp_a(5) + ud_SensorCorrenction(3))       '보정값
            '    If radio_SetBase(11) = 0 Then   'ph*2
            '        If temp_a(5) >= 11 Or temp_a(5) <= 2 Then Arl_ph = 1
            '    End If

        Catch exp As Exception

            exp.ToString()
        End Try
    End Sub

End Module





