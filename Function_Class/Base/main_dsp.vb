Imports System.IO
Imports DataComm
Imports System.Text
Imports System.Diagnostics


Module main_dsp

    Public Sub dsp_main(ByVal frm As Main) '메인화면 디스플레이

        Try
            If radio_SetBase(7) = 1 Or ex_rxd_bit_A(4) = 1 Then        '일사센서?   [부장님]
                Global_value.Set_Control_Mix_Form.label_nowSolar_1.Text = "---"
                Global_value.Set_Control_Mix_Form.label_addSolar_1.Text = "---"
                ' Global_value.Set_Control_Mix_Form.label_nowSolar_2.Text = "---"
                ' Global_value.Set_Control_Mix_Form.label_addSolar_2.Text = "---"
            Else
                Global_value.Set_Control_Mix_Form.label_nowSolar_1.Text = Format(Val(temp_c(1)), "#0")
                



                If cb_SetBaseAreaControl = True Then
                    If Global_value.Set_Control_Mix_Form.rd_A.Checked = True Then
                        Global_value.Set_Control_Mix_Form.label_addSolar_1.Text = Format(Val(ilsa1_temp), "#0.00")
                    ElseIf Global_value.Set_Control_Mix_Form.rd_b.Checked = True Then
                        Global_value.Set_Control_Mix_Form.label_addSolar_1.Text = Format(Val(ilsa2_1_temp), "#0.00")
                    End If
                Else
                    If Global_value.Set_Control_Mix_Form.rd_A.Checked = True Then
                        Global_value.Set_Control_Mix_Form.label_addSolar_1.Text = Format(Val(ilsa1_temp), "#0.00")
                    ElseIf Global_value.Set_Control_Mix_Form.rd_b.Checked = True Then
                        Global_value.Set_Control_Mix_Form.label_addSolar_1.Text = ""
                    End If


                End If
            End If

            If slaveUIBit = True Then
                frm.mqtt_display.Enabled = True
            End If

            If DSP_CH >= PageView.SetMenu Then Return


            Dim s1 As String

            s1 = ""





            If test_bit1 = 0 Then
                If ST4_PT(3) = 1 Then       '교반기 
                    If agitatorTime = 0 And agitatorTime < 1 Then
                        'frm.img_agitator.Image = My.Resources.img_agitator_on1
                        frm.img_agitator.DrawNext(1)

                        agitatorTime = agitatorTime + 1
                    ElseIf agitatorTime >= 1 And agitatorTime < 2 Then
                        frm.img_agitator.DrawNext(2)
                        'frm.img_agitator.Image = My.Resources.img_agitator_on2
                        agitatorTime = agitatorTime + 1
                    ElseIf agitatorTime >= 2 And agitatorTime < 3 Then
                        frm.img_agitator.DrawNext(3)
                        'frm.img_agitator.Image = My.Resources.img_agitator_on3
                        agitatorTime = agitatorTime + 1
                    ElseIf agitatorTime >= 3 And agitatorTime < 4 Then
                        frm.img_agitator.DrawNext(4)
                        '   frm.img_agitator.Image = My.Resources.img_agitator_on4
                        agitatorTime = 0
                    End If
                Else
                    frm.img_agitator.DrawNext(0)
                    'frm.img_agitator.Image = My.Resources.img_agitator_off
                    agitatorTime = 0
                End If

            End If



            'Global_value.Explanation_Form.SmartLabel3.Text = ex_x(0)
            'Global_value.Explanation_Form.SmartLabel4.Text = ex_x(1)
            'Global_value.Explanation_Form.SmartLabel5.Text = Format(Val(ZB_BUF(0)), "#0.0")   '함수량

            'If radio_SetBase(12) = 0 Then
            '    Global_value.Explanation_Form.SmartLabel6.Text = Format(Val(ZB_BUF(1)), "#0.0") ' 온도
            'Else
            '    Global_value.Explanation_Form.SmartLabel6.Text = Format(textTset, "#0.0") ' 온도
            'End If




            '  frm.SmartLabel7.Text = Format(ul_cnt(1) / 10, "#0.0") & " ℓ" ' [phg] 모르겟음


            ' frm.SL_1.Text = " 분당유량=" & ST1LT1(3) & "ℓ/" & wat_old3 & " 관수제한=" & (((tms_per2 * tms_per) / 100) * tms_per1) / 100 & "%" & " 설정일사=" & ilsa_set1 & "mj/w" & "  남은시간=" & guon2_cnt & "/" & guon3_cnt & "분 " & tms_on2 & tms_on + 1 ' [phg] 모르겟음

            '   frm.MDLB_ph.Text = Format(temp_a(4), "#0.0")  '[phg] 모르겟음
            '   frm.MDLB_ec.Text = Format(temp_a(3), "#0.00") '[phg] 모르겟음

            'frm.slb_1.Text = vb_con0(1) & "/" & vb_con(1) '[phg] 모르겟음
            'frm.slb_2.Text = vb_con0(3) & "/" & vb_con(3) ' [phg] 모르겟음

            'If Val(ST0CB(4)) = 0 Then       '양액복수
            '    frm.slb_3.Text = vb_con(5) '[phg] 모르겟음
            'Else
            '    frm.slb_3.Text = vb_con0(1) & "/" & vb_con(1) ' [phg] 모르겟음
            'End If

            on_dsp(frm)
            If main_st = 1 Then
                  gDat_dsp(frm)
            End If

            If DSP_CH = PageView.MainDrive Then
                dsp_aa3(frm)
                dsp_main2(frm)

            End If







        Catch exp As Exception
            exp.ToString()
        End Try
    End Sub




    Sub vpd_call(ByVal frm As Main)   ' 증산량 계산
        Dim z As Single, z1 As Single, x As Single, x1 As Single
        Dim A As Single, A1 As Single
        Dim S As Single, S1 As Single
        Dim vpdValue As Double
        '  ZB_temp1(1) = 25
        ' ZB_temp1(0) = 50

        Try
            z = (Val(ZB_temp1_A(1) * 10))
            If z < 0 Then
                Return
            ElseIf z > 50 Then
                Return
            Else
                z1 = ms_Table(z)
            End If

            vpd_da(0) = (ZB_temp1_A(0) * z1) / 100                                     '습부족분/HD

            x = 611 * (Math.Exp((19.65 * ZB_temp1_A(1)) / (ZB_temp1_A(1) + 273)))         ' 포화수증기압
            x1 = (ZB_temp1_A(0) * x) / 100                                             '실제수증기압
            vpd_da(2) = (x - x1) / 1000                                             '수증기압포차/VPD

            'A = (234.97 / (1 + Math.Exp(((81.605 - temp_c(1)) / 40.91)))) - 28.101  '광도보정식
            A = (157.2357 * (1 - Math.Exp(-0.0023 * temp_c(1)))) / 0.3102
            'vpd_da(3) = SideAreaIndexValue / (1 + (Math.Exp((37.2 - ts_day) / 13.2)))              '옆면적지수 보정
            vpd_da(3) = SideAreaIndexValue / (1 + (Math.Exp((21.7006 - ts_day) / 5.5875)))           '옆면적지수 보정
            vpdValue = (89.922 * Math.Exp(-0.5 * Math.Pow(Convert.ToDouble((vpd_da(2) - (2.285 / 0.789))), 2)) / 29.463)   'vpd보정

            Dim y As Double = (70 - ZB_temp1_A(0)) / 100
            vpdValue = vpdValue - y

            vpd_da(1) = (0.65 * (1 - Math.Exp(-1 * (0.84 * vpd_da(3) * vpdValue))) * A * 9.519 * vpd_da(3) * vpdValue) * 0.025

        Catch ex As Exception

        End Try


    End Sub






    Sub dsp_aa3(ByVal form As Main)


        Try
            Dim pv_noValue As String = ""
            If form.S_GPIO_B.Data5 = False Then
                pv_no = 0           '혼합통제어
                pv_noValue = "혼합"
            Else
                pv_no = 1           '다이렉트공급방식ㅋ
                pv_noValue = "다이렉트"
            End If



            form.SmartLabel3.Text = S0ST_BT1 & "%" & S0ST_BT2 & " /" & guon2_cnt & "/" & guon3_cnt & "/" & guon5_cnt & "분 " & tms_on2 & "/" & "ec/" & vnt_cp_A(0) & "/" & vnt_cp_A(1) & "/" & vnt_cp_A(2) & "/" & smt_on & "   /" & sok_ok_cnt & "/현재 시간:" & hor2 & "/" & sun_1st & "/" & TestCount

            form.SmartLabel4.Text = guon2_1_cnt & "/" & guon3_1_cnt & "/" & guon5_1_cnt & "분 " & tms_per & "/" & tms_per1 & "/" & tms_per2 & "/" & tms_per3_A & "/" & tms_per4_A & "/" & tms_per5_A & "/" & tms_per6_A & "/" & sok_err & "/소켓 " & s_data
            form.SmartLabel6.Text = "로드에러:" & loadError & "/증산량:" & tms_per4_A & "/제어:" & Format(ET_da(0), "#0.000") & "/일누적:" & Format(ET_da(1), "#0.000") & "/총시간" & (WatherTotalCount / 60).ToString
            form.SmartLabel2.Text = TestCount & "/" & count2 & "  /EC= " & ts_aa(0) & "  /PH= " & ts_aa(1) & "PH/=" & ts_aa(2) & "경보발생위치:" & textTset3 + "/"
            form.SmartLabel1.Text = textTset5 'ex_rxd_bit_A(1) & "/" & ex_cnt_A(1) & "/" & "/" & "현재 분당 유량: " & wat_old3.ToString() + "/" + textTset5 + "/" + fluxCount.ToString() + "회" + "/" + oldfluxCount.ToString() + "회" ' ' & "/" & sok_err_cnt
            form.SmartLabel5.Text = pv_noValue & " 방식///    EC " & "작동 :" & vb_con0(1) & " 대기 :" & vb_con(1) & "///    Ph" & "작동 :" & vb_con0(3) & " 대기 :" & vb_con(3)   'textTset8 '"20210428 센서" + "/ec_Adc에러:" + EC_ADC_Error.ToString + "/" + EC_modOn.ToString + "/" + EC_Low_Value.ToString + "/" + EC_High_Value.ToString + "/" + pH_modOn.ToString + "/" + pH_Low_Value.ToString + "/" + pH_High_Value.ToString
            form.SmartLabel7.Text = Format(Val(WatherTotalCount), "#0") & "," & MODULE1.radio_ControlMode(0) & "," & tms_ch1 & "," & S0ST_BT1 & "," & Format(wat_all1, "#0.00") & "," & Format(Val(ilsa_day), "#0.0") & "//" & testtest & "@@" & sok_err_cnt.ToString & "//" & sok_err_cnt2.ToString & "!!" & Main.SmartTCPClient1.IsConnect.ToString & "//" & sok_reconnectCheck.ToString & "//" & sok_tcp_err.ToString & textTset11 & "//" & cb_mix_start   '& "///cpu:" & Main.SmartMemory1.GetCPUUsage.ToString()

            '  form.SmartLabel8.Text = textTset8
            'dateCheck & "/" & Now.Date & "/" &  "/유량계테스트" & test_up_bit_Count & "/" & gu_no & "/" & Arl_Count(10) &


            If S0ST_BT2 = 3 Then
                form.label_supplyCnt.Text = tms_ch1 + 1 ' & "/" & tms_ch2 + 1 '& "회 공급중"     'ph  '   ' [phg] 없음
                form.label_supplyCnt2.Text = tms_ch2 + 1
                form.label_agitator.Text = tms_per & " %"
            ElseIf S0ST_BT2 = 2 Then
                form.label_supplyCnt.Text = tms_ch1 '& "회 공급중"     'ph  '   ' [phg] 없음
                form.label_supplyCnt2.Text = tms_ch2 + 1
            ElseIf S0ST_BT2 = 1 Then
                form.label_supplyCnt.Text = tms_ch1 + 1
                form.label_supplyCnt2.Text = tms_ch2
            Else
                If S0ST_BT1 = 1 Then
                    form.label_supplyCnt.Text = tms_ch1 + 1
                    form.label_supplyCnt2.Text = ""
                Else
                    If cb_SetBaseAreaControl = True Then '2제어?
                        form.label_supplyCnt.Text = tms_ch1
                        form.label_supplyCnt2.Text = tms_ch2
                    Else
                        form.label_supplyCnt.Text = tms_ch1
                        form.label_supplyCnt2.Text = ""
                    End If
                End If
            End If

            form.label_agitator.Text = tms_per           '관수제한값표시


            If radio_SetBase(5) = 0 Then
                form.label_minPerQuantity.Text = ST1LT1(3) '&' "/" & wat_old3
            Else
                form.label_minPerQuantity.Text = "---"
            End If

            '_________________________________________________________




            If radio_SetBase(7) = 1 Or ex_rxd_bit_A(4) = 1 Then        '일사센서?   '[부장님]
                form.label_Solar_1.Text = "---"
            Else
                form.label_Solar_1.Text = Format(Val(temp_c(1)), "###0")   '현재일사량###########
            End If


            'If radio_SetBase(7) = 1 Then
            ' form.label_Solar_1.Text = Format(Val(temp_c(1)), "###0")   '현재일사량###########
            'End If


        Catch exp As Exception
            exp.ToString()
        End Try
    End Sub

    Sub dsp_main2(ByVal form As Main) '메인화면 디스플레이
        Dim i1 As String, i2 As Integer, z As Integer



        Try


            If s0_jhw = 0 Then
                z = 0
            End If
            If rx_on = 1 Then
                If stso_bit(0) = 1 Then
                    If form.btn_Pause.ButtonStatus = SmartX.SmartButton.BUTSTATUS.UP Then
                        form.btn_Pause.ButtonDown()
                        S0ST_BT = 1
                        '  form.btn_Pause.Text = "정지 해제" '[phg]  버튼 글자 없음
                        main_ebt = " 일시 정지"
                        soket_main_ebt = 1
                        Arl_on(0) = 0
                        Arl_on(1) = 0
                        Arl_on(2) = 0
                        Arl_on(3) = 0
                        Arl_on(6) = 0
                        ST4_PT(2) = 0       '경보릴레이off
                    End If
                Else
                    If stso_bit(0) = 0 Then
                        If form.btn_Pause.ButtonStatus = SmartX.SmartButton.BUTSTATUS.DOWN Then
                            form.btn_Pause.ButtonUp()
                            S0ST_BT = 0
                            ' form.btn_Pause.Text = "일시정지/해제"  '[phg]  버튼 글자 없음
                            main_ebt = " 공급 대기중"
                            soket_main_ebt = 0
                        Else
                            If stso_bit(0) = 2 Then
                                S0ST_BT = 0
                                '    form.btn_Pause.Text = "일시정지/해제" ' [phg]  버튼 글자 없음
                                main_ebt = " 공급 대기중"
                                soket_main_ebt = 0
                            End If
                        End If
                    End If
                End If
            End If
            i1 = ""
            If Not guon1_cnt = 0 Then i1 = guon1_cnt & "초 남음"
            If Not guon4_cnt = 0 Then i1 = Math.Round(guon4_cnt, 0) & "ℓ 남음"

            If Not guon1_cnt = 0 Then
                form.SBar.Value = form.SBar.Maximum - guon1_cnt
                sbar_value = form.SBar.Maximum - guon1_cnt
            End If

            If Not guon4_cnt = 0 Then
                form.SBar.Value = form.SBar.Maximum - guon4_cnt
                sbar_value = form.SBar.Maximum - guon4_cnt
            End If

            If S0ST_BT1 = 0 Then
                form.SBar.Value = 0
                sbar_value = 0
            End If


            If cb_todayWatherStop = 1 And S0ST_BT1 = 0 And er_bit = 0 Then
                main_ebt = "오늘 공급중지"
                soket_main_ebt = 7
            ElseIf fewday_stop = True And S0ST_BT1 = 0 And er_bit = 0 Then
                main_ebt = supplyInterval.ToString + "일 후 공급"
                soket_main_ebt = 7
            End If



            If gu_no = 0 Then
                form.label_info.Text = main_ebt & " " & i1         '|||||||||  [phg] 모르겟음
            Else
                form.label_info.Text = gu_no & "구역" & " " & main_ebt & " " & i1  '  [phg] 모르겟음
            End If

            If Arl_on(0) Or Arl_on(1) Or Arl_on(2) Or Arl_on(3) = 1 Or Arl_on(12) = 1 Or Arl_on(6) = 1 Then
                'If Arl_on(0) Or Arl_on(1) Or Arl_on(2) Or Arl_on(3) = 1 Or Arl_on(12) = 1 Then
                If Arl_on(0) = 1 Then form.img_ECWarning.Visible = True 'form.SLB_05.Text = " EC 경보" ' [phg] 없음
                If Arl_on(1) = 1 Then form.img_PhWarning.Visible = True
                If Arl_on(2) = 1 Then   '유량
                    form.img_LowWaterWarning.Visible = True
                    form.img_LowWaterWarning.Image = My.Resources.img_arm1
                End If

                If Arl_on(3) = 1 Then   '저수위
                    form.img_LowWaterWarning.Visible = True
                    form.img_LowWaterWarning.Image = My.Resources.img_arm2
                End If

                If Arl_on(6) = 1 Then   '유량센서
                    form.img_LowWaterWarning.Visible = True
                    form.img_LowWaterWarning.Image = My.Resources.img_arm3
                End If

                If Arl_on(12) = 1 Then form.img_PhWarning.Visible = True
            Else
                If Arl_on(0) = 0 Then form.img_ECWarning.Visible = False 'form.SLB_05.Text = " EC 경보" ' [phg] 없음
                If Arl_on(1) = 0 Then form.img_PhWarning.Visible = False
                If Arl_on(2) = 0 Then form.img_LowWaterWarning.Visible = False
                If Arl_on(3) = 0 Then form.img_LowWaterWarning.Visible = False
                If Arl_on(6) = 0 Then form.img_LowWaterWarning.Visible = False
                If Arl_on(12) = 0 Then form.img_PhWarning.Visible = False
                '  form.SLB_05.Text = "경보" '없음
            End If

            If Arl_ph = 1 Then
                '   form.SLB_05.Text = " PH 점검"
                '  form.SLB_05.BackColor = Color.Red
            End If

            If gu_no = 0 Then
                i2 = 1
            Else
                i2 = gu_no
            End If

            i2 = (i2 - 1)
            If i2 > 11 Then i2 = 11



            form.label_exEC.Text = Format(psd_ec_o, "#0.00") & "/" & Format(psd_ph_o, "#0.00")


            'If temp_c(3) < 0.1 Then
            '    form.label_EC.Text = "--- "
            'Else
            '    If temp_c(3) >= 10 Then
            '        form.label_EC.Text = "--- "
            '    Else
            If radio_SetBase(8) = 0 Then       '소수자리
                form.label_EC.Text = Format(Val(temp_c(3)), "#0.0")    '현재ec###########
            Else
                form.label_EC.Text = Format(Val(temp_c(3)), "#0.00")    '현재ec###########
            End If
            '      End If
            '  End If


            If temp_c(4) < 0.1 Then
                form.label_PH.Text = "--- "
            Else
                If temp_c(4) >= 12 Then
                    form.label_PH.Text = "--- "
                Else
                    If radio_SetBase(8) = 0 Then       '소수자리
                        form.label_PH.Text = Format(Val(temp_c(4)), "#0.0")    '현재ph###########
                    Else
                        form.label_PH.Text = Format(Val(temp_c(4)), "#0.00")    '현재ph###########
                    End If
                End If
            End If






            Dim key As String = "Area" + (i2 + 1).ToString
            form.label_setPH.Text = Format(Val(areaSetDataList(key).PhValue * 100 / 100), "#0.0")   'ph설정   [phg] 사용방식 틀려짐
            dsp_ph = Format(Val(areaSetDataList(key).PhValue * 100 / 100), "#0.0")
            If i2 + 1 <= ud_SetBase(1) Then
                form.label_setEC.Text = Format(Val((areaSetDataList(key).ECValue + vnt_cp_A(2))), "#0.0")  'ec설정 [phg] 사용방식 틀려짐
                dsp_ec = Format(Val((areaSetDataList(key).ECValue + vnt_cp_A(2))), "#0.0")
            Else
                form.label_setEC.Text = Format(Val((areaSetDataList(key).ECValue + vnt_cp_B(2))), "#0.0")  'ec설정 [phg] 사용방식 틀려짐
                dsp_ec = Format(Val((areaSetDataList(key).ECValue + vnt_cp_B(2))), "#0.0")
            End If
            ' If areaSetDataList.ContainsKey(key) = True Then


            'Else
            '    form.label_setPH.Text = "-key-"
            '    form.label_setEC.Text = "-key-"
            'End If




            If radio_SetBase(11) = 0 Then        'ph2
                form.label_exPH.Visible = True
                form.img_exPH.Visible = True
            Else
                form.label_exPH.Visible = False
                form.img_exPH.Visible = False
            End If





            If temp_c(5) < 0.1 Then
                form.label_exPH.Text = "--- " ' 
            ElseIf temp_c(5) >= 12 Then
                form.label_exPH.Text = "--- " ' 
            Else
                form.label_exPH.Text = Format(Val(temp_c(5)), "#0.0")    '현재ph_2###########   
            End If




        Catch exp As Exception
            exp.ToString()
        End Try
    End Sub







    Sub gDat_dsp(ByVal form As Main)
        Dim i2 As Integer


        'If temp_a(4) > 3 Then
        '    iVal2 = temp_a(4) - 3
        'Else
        '    iVal2 = temp_a(4)
        'End If

        If gu_no = 0 Then
            i2 = 1
        Else
            i2 = gu_no
        End If

        i2 = (i2 - 1)
        If i2 > 11 Then i2 = 11




        Try
            'iVal = Format(Val(iVal2), "#0.0") * 10    '현재ph###########
            'iVal1 = Format(Val(temp_a(3)), "#0.0") * 10         '현재ec###########


            '   Dim key As String = "Area" + (i2 + 1).ToString

            p_dsp(i2)

            Dim i As Integer
            Dim pec As String = ""
            Dim pph As String = ""

            For i = 0 To MODULE1.ud_SetBase(1) + MODULE1.ud_SetBase(2) - 1 '최대구역수
                pec = pec & Format(Val(ec_ds(i)), "#0.0").ToString & "  "
                pph = pph & Format(Val(ph_ds(i)), "#0.0").ToString & "  "
            Next i


            If DSP_CH = PageView.MainMonitor Then
                'Global_value.Explanation_Form.SmartLabel1.Text = "EC= " & pec
                'Global_value.Explanation_Form.SmartLabel2.Text = "pH= " & pph
            End If


            'iVal3 = (Format(Val(areaSetDataList(key).PhValue * 100 / 100), "#0.0") - 3) * 10   'ph설정   [phg] 사용방법 변경
            'iVal4 = Format(Val((areaSetDataList(key).ECValue - vnt_cp(1)) + vnt_cp(0)), "#0.0") * 10 'ec설정 [phg] 사용방법 변경

            'form.SmartDraw4.PutData(iVal3, iVal4, iVal, iVal1) ' [phg]  ?

            'form.SmartDraw4.SetFontCfg(14, Color.Yellow) '[phg] ?

            'Select Case Val(ST0CB(5))
            '    Case 0
            '        form.SmartDraw4.TextOut(15, 3, " 수분=" & Format(Val(temp_c(2)), "##0.0") & "%/" & Format(Val(total_lod), " #0.0") & "%/" & Format(((wt_int / 40) - total_lod), "#0.0") & " %")           '습도  [phg]  ?

            '    Case 1
            '        form.SmartDraw4.TextOut(15, 3, " 무게=" & Format(Val(temp_c(2)), "##0.0") & " %/" & Format(Val((ZB_BUF(0) - 500) / 100), " #0.0 kg / ") & Format((((total_lod - (Val((ZB_BUF(0) - 500) / 100))) / total_lod) * 100), "#0.0") & " %") ' & "kg"      [phg]  ?

            '    Case 2
            '        form.SmartDraw4.TextOut(15, 3, " 수분=" & Format(Val(temp_c(2)), "##0.0"))           '습도 [phg]  ?

            '    Case 3
            '        form.SmartDraw4.TextOut(15, 3, " 무게=" & Format(Val(temp_c(2)), "##0.0") & " %/" & Format(Val((ZB_BUF(0) - 500) / 100), " #0.0 kg / ") & Format((((total_lod - (Val((ZB_BUF(0) - 500) / 100))) / total_lod) * 100), "#0.0") & " %") ' & "kg"      [phg]  ?

            'End Select

            'form.SmartDraw1.PutDataAllClear()

            'form.SmartDraw1.SetFontCfg(13, Color.Lime)  '[phg]  ?

            'form.SmartDraw1.TextOut(5, 5, " 온도= " & Format(Val(temp_x(0)), " ##0") & " /  " & Format(Val(temp_c(0)), " #0.0") & " /  " & Format(Val(temp_a(0)), " #0.0"))           '온도
            'form.SmartDraw1.TextOut(5, 20, " 일사= " & Format(Val(temp_x(1)), " ##0") & " /  " & Format(Val(temp_c(1)), " #0") & " /  " & Format(Val(temp_a(1)), " #0"))           '일사
            'form.SmartDraw1.TextOut(5, 35, " 수분= " & Format(Val(temp_x(2)), " ##0") & " /  " & Format(Val(temp_c(2)), " #0.0  ") & Format((wt_int), "  #0"))            '수분
            'form.SmartDraw1.SetFontCfg(13, Color.Red)
            'form.SmartDraw1.TextOut(5, 50, " EC= " & Format(Val(temp_x(3)), " ##0") & " /  " & Format(Val(temp_c(3)), " #0.00") & " /  " & Format(Val(temp_a(3)), " #0.00"))           'EC
            'form.SmartDraw1.TextOut(5, 65, " PH-1= " & Format(Val(temp_x(4)), " ##0") & " /  " & Format(Val(temp_c(4)), " #0.00") & " /  " & Format(Val(temp_a(4)), " #0.00"))           'PH-1
            'form.SmartDraw1.TextOut(5, 80, " PH-2= " & Format(Val(temp_x(5)), " ##0") & "  /  " & Format(Val(temp_c(5)), " #0.00") & " /  " & Format(Val(temp_a(5)), " #0.00"))           'PH-2
            ''--------------------------평균EC,PH

        Catch exp As Exception
            exp.ToString()
        End Try

    End Sub
    Sub p_dsp(ByVal i As Integer)   ' 평균값표시

        If S0ST_BT1 = 1 Then
            If gu_cnt = 2 Then          '공급중인가?
                pp(i).ec_qp(p_cnt) = temp_a(3)
                pp(i).ph_qp(p_cnt) = temp_a(4)
            End If
        End If

    End Sub
    Sub on_dsp(ByVal form As Main)   ' 센서화면표시
        Dim day1 As String







        Select Case radio_ControlMode(0)                    '운전방식
            Case 0
                form.label_Driving_Mode1.Text = "복합제어"
            Case 1
                form.label_Driving_Mode1.Text = "시간제어"
            Case 2
                form.label_Driving_Mode1.Text = "수동제어"
        End Select




        Select Case radio_AreaSet_SupplyType                    '운전방식
            Case 0
                form.label_Control_Mode1.Text = "리터"
                supplyUnit = 0
            Case 1
                If radio_SetBase(9) = 0 Then
                    form.label_Control_Mode1.Text = "분"
                    supplyUnit = 1
                Else
                    form.label_Control_Mode1.Text = "초"
                    supplyUnit = 2
                End If
        End Select


        Select Case radio_ControlMode(0)                    '운전방식
            Case 0
                form.label_Control_Info.Text = "성장광"
                supplyTypeCode = 0
            Case 1
                If radio_ControlMode(1) = 0 Then
                    form.label_Control_Info.Text = "시간지정"
                    supplyTypeCode = 1
                Else
                    form.label_Control_Info.Text = "일정간격"
                    supplyTypeCode = 2
                End If

            Case 2
                form.label_Control_Info.Text = "수동"
                supplyTypeCode = 3
        End Select


        If radio_SetBase(12) = 0 Then
            If cb_SetBase(2) = True And ex_rxd_bit_A(3) = 0 And ex_rxd_bit_A(0) = 0 Then   '배지 함수율

                form.label_supply.Text = Format(wt_sv_A, " #0.0")  '함수량
            Else
                form.label_supply.Text = "---"
            End If
        Else
            If cb_SetBase(2) = True And ex_rxd_bit_A(3) = 0 And ex_rxd_bit_A(3) = 0 Then   '배지 함수율

                form.label_supply.Text = Format(wt_sv_A, " #0.0")  '함수량
            Else
                form.label_supply.Text = "---"
            End If
        End If

       

        '복합제어 쪽---------------------------------------------------------------------------

        '------------------------------------------------------------------------------------------------------------

        If DSP_CH = PageView.MainMonitor Then

            If s_data = "" Then
                Global_value.Explanation_Form.label_Server_Com.Text = "불량"
                severCheck = 0
            Else
                Global_value.Explanation_Form.label_Server_Com.Text = s_data    '환경모니터 서버통신 텍스트
                severCheck = 1
            End If



            ' form.label_supply.Text = Format(wat_all1, "#0.00") '& "t"   '일관수량
            Global_value.Explanation_Form.lb_Total_Water_today.Text = Format(wat_all1, "######0") '& "t"     '일관수량
          
          

        

            If MODULE1.radio_SetBase(10) = 0 Then
                Global_value.Explanation_Form.lb_Supply_Cycle.Text = "매일운전"
                Global_value.Explanation_Form.lb_End_Cycle.Text = "---"
                Global_value.Explanation_Form.lb_Next_Cycle.Text = "---"
            Else
                Global_value.Explanation_Form.lb_Supply_Cycle.Text = "간격지정"
                Global_value.Explanation_Form.lb_End_Cycle.Text = supplyInterval_End.ToString
                Global_value.Explanation_Form.lb_Next_Cycle.Text = supplyInterval.ToString
            End If




            'day1 = date_SetBase(0)          '"정식일자"
            'ts_day = Val(DateDiff("d", day1, Now()))

            'Global_value.Explanation_Form.lb_Total_Water_2day.Text = ts_day.ToString

            If ex_rxd_bit_A(0) = 0 Then
                Global_value.Explanation_Form.label_Com_status.Text = "정상"
                senserCheck_A = 1
                If MODULE1.cb_SetBase(0) = True And ex_rxd_bit_A(1) = 0 Then        '실내환경센서label_humidity
                    Global_value.Explanation_Form.label_temperature_A.Text = Format(Val(ZB_temp1_A(1)), " #0.0")
                    Global_value.Explanation_Form.label_humidity_A.Text = Format(Val(ZB_temp1_A(0)), " #0.0")
                    Global_value.Explanation_Form.label_Co2_A.Text = Format(ZB_temp1_A(2) + ((ZB_temp1_A(2) * MODULE1.ud_SensorCorrenction(9)) * 0.01), "#0")
                Else
                    Global_value.Explanation_Form.label_temperature_A.Text = "---"
                    Global_value.Explanation_Form.label_humidity_A.Text = "---"
                    Global_value.Explanation_Form.label_Co2_A.Text = "---"
                End If
                If MODULE1.cb_SetBase(1) = True And ex_rxd_bit_A(2) = 0 Then       '배액측정노드  label_Out_EC,ph,수량
                    If out_ec_A > 90 Then
                        Global_value.Explanation_Form.label_Out_EC_A.Text = "---"    '배액ec###########  + ud_SensorCorrenction(1)
                    Else
                        Global_value.Explanation_Form.label_Out_EC_A.Text = Format(Val(out_ec_A), "#0.0")    '배액ec###########  + ud_SensorCorrenction(1)
                    End If
                    If out_ph_A > 90 Then
                        Global_value.Explanation_Form.label_Out_PH_A.Text = "---"
                    Else
                        Global_value.Explanation_Form.label_Out_PH_A.Text = Format(Val(out_ph_A), "#0.0")    '배액 ph########### 
                    End If

                    Global_value.Explanation_Form.label_Out_Water_A.Text = Format(Val(ul_cnt_A(0)), " #0.0") & "ℓ"
                Else
                    Global_value.Explanation_Form.label_Out_EC_A.Text = "---"
                    Global_value.Explanation_Form.label_Out_PH_A.Text = "---"
                    Global_value.Explanation_Form.label_Out_Water_A.Text = "---"
                End If

            Else
                If ex_rxd_bit_A(0) = 1 Then
                    rxd_led = 0
                    Global_value.Explanation_Form.label_Com_status.Text = "불량"
                    Global_value.Explanation_Form.label_temperature_A.Text = "---"
                    Global_value.Explanation_Form.label_humidity_A.Text = "---"
                    Global_value.Explanation_Form.label_Co2_A.Text = "---"
                    Global_value.Explanation_Form.label_Out_EC_A.Text = "---"
                    Global_value.Explanation_Form.label_Out_PH_A.Text = "---"
                    Global_value.Explanation_Form.label_Out_Water_A.Text = "---"
                    senserCheck_A = 0

                End If
            End If

            'If ex_rxd_bit_B(0) = 0 Then
            '    Global_value.Explanation_Form.label_Com_status2.Text = "정상"
            '    senserCheck_B = 1
            '    If MODULE1.cb_SetBase_B(0) = True And ex_rxd_bit_B(1) = 0 Then        '실내환경센서label_humidity
            '        Global_value.Explanation_Form.label_temperature_B.Text = Format(Val(ZB_temp1_B(1)), " #0.0")
            '        Global_value.Explanation_Form.label_humidity_B.Text = Format(Val(ZB_temp1_B(0)), " #0.0")
            '        Global_value.Explanation_Form.label_Co2_B.Text = Format(ZB_temp1_B(2) + ((ZB_temp1_B(2) * MODULE1.ud_SensorCorrenction(9)) * 0.01), "#0")
            '    Else
            '        Global_value.Explanation_Form.label_temperature_B.Text = "---"
            '        Global_value.Explanation_Form.label_humidity_B.Text = "---"
            '        Global_value.Explanation_Form.label_Co2_B.Text = "---"
            '    End If
            '    If MODULE1.cb_SetBase_B(1) = True And ex_rxd_bit_B(2) = 0 Then       '배액측정노드  label_Out_EC,ph,수량
            '        Global_value.Explanation_Form.label_Out_EC_B.Text = Format(Val(out_ec_B), "#0.0")    '배액ec###########  + ud_SensorCorrenction(1)
            '        Global_value.Explanation_Form.label_Out_PH_B.Text = Format(Val(out_ph_B), "#0.0")    '배액 ph########### 
            '        Global_value.Explanation_Form.label_Out_Water_B.Text = Format(Val(ul_cnt_A(0)), " #0.0") & "ℓ"
            '    Else
            '        Global_value.Explanation_Form.label_Out_EC_B.Text = "---"
            '        Global_value.Explanation_Form.label_Out_PH_B.Text = "---"
            '        Global_value.Explanation_Form.label_Out_Water_B.Text = "---"
            '    End If

            'Else
            '    If ex_rxd_bit_B(0) = 1 Then
            '        rxd_led = 0
            '        Global_value.Explanation_Form.label_Com_status2.Text = "불량"
            '        Global_value.Explanation_Form.label_temperature_B.Text = "---"
            '        Global_value.Explanation_Form.label_humidity_B.Text = "---"
            '        Global_value.Explanation_Form.label_Co2_B.Text = "---"
            '        Global_value.Explanation_Form.label_Out_EC_B.Text = "---"
            '        Global_value.Explanation_Form.label_Out_PH_B.Text = "---"
            '        Global_value.Explanation_Form.label_Out_Water_B.Text = "---"
            '        senserCheck_B = 0

            '    End If
            'End If



            If MODULE1.cb_SetBase(0) = False And MODULE1.cb_SetBase(1) = False And MODULE1.cb_SetBase(2) = False And radio_SetBase(12) = 1 Then
                Global_value.Explanation_Form.label_Com_status.Text = "불량"
                senserCheck_A = 0
            End If

            'If MODULE1.cb_SetBase_B(0) = False And MODULE1.cb_SetBase_B(1) = False And MODULE1.cb_SetBase_B(2) = False Then
            '    Global_value.Explanation_Form.label_Com_status2.Text = "불량"
            '    senserCheck_B = 0
            'End If

            If radio_SetBase(12) = 0 Then
                If Val(temp_c(0)) > -19 And cb_SetBase(2) = True And ex_rxd_bit_A(3) = 0 And ex_rxd_bit_A(0) = 0 Then        '배지온도노드 
                    Global_value.Explanation_Form.label_Medium_Temp_A.Text = Format(Val(temp_c(0)), "##0.0")   '토양온도
                Else
                    Global_value.Explanation_Form.label_Medium_Temp_A.Text = "---"
                End If
                '-------------------------------------------------------------------------------------------------------------------
                If cb_SetBase(2) = True And ex_rxd_bit_A(3) = 0 And ex_rxd_bit_A(0) = 0 Then   '배지 함수율
                    Global_value.Explanation_Form.label_Moisture_A.Text = Format(wt_sv_A, " #0.0")
                    Global_value.Explanation_Form.label_wegihtSenserValue_A.Text = ZB_BUF_EX_A(1).ToString + " kg"
                Else
                    Global_value.Explanation_Form.label_Moisture_A.Text = "---"
                End If
            Else
                If Val(temp_c(0)) > -19 And cb_SetBase(2) = True And ex_rxd_bit_A(3) = 0 And ex_rxd_bit_A(0) = 0 Then        '배지온도노드 
                    Global_value.Explanation_Form.label_Medium_Temp_A.Text = Format(Val(temp_c(0)), "##0.0")   '토양온도
                Else
                    Global_value.Explanation_Form.label_Medium_Temp_A.Text = "---"
                End If
                '-------------------------------------------------------------------------------------------------------------------
                If cb_SetBase(2) = True And ex_rxd_bit_A(3) = 0 And ex_rxd_bit_A(3) = 0 Then   '배지 함수율
                    Global_value.Explanation_Form.label_Moisture_A.Text = Format(wt_sv_A, " #0.0")
                    Global_value.Explanation_Form.label_wegihtSenserValue_A.Text = MoistureConTent_SenSer.ToString + " H"
                Else
                    Global_value.Explanation_Form.label_Moisture_A.Text = "---"
                    Global_value.Explanation_Form.label_wegihtSenserValue_A.Text = "---"
                End If
            End If

            'If cb_SetBase_B(0) = True Then
            '    If Val(temp_c_B) > -19 And cb_SetBase_B(1) = True And ex_rxd_bit_B(2) = 0 And ex_rxd_bit_B(0) = 0 Then        '배지온도노드 
            '        Global_value.Explanation_Form.label_Medium_Temp_B.Text = Format(Val(temp_c(0)), "##0.0") & "℃"    '토양온도
            '    Else
            '        Global_value.Explanation_Form.label_Medium_Temp_B.Text = "---"
            '    End If
            'Else
            '    Global_value.Explanation_Form.label_Medium_Temp_B.Text = "---"
            'End If

            'If cb_SetBase_B(2) = True Then
            '    If ex_rxd_bit_B(3) = 0 And ex_rxd_bit_B(0) = 0 Then   '배지 함수율
            '        ' Global_value.Explanation_Form.label_Moisture_B.Text = Format(wt_sv_B, " #0.0") & "%"
            '        Global_value.Explanation_Form.label_wegihtSenserValue_B.Text = ZB_BUF_EX_B(1) & "kg"
            '    End If
            'Else
            '    Global_value.Explanation_Form.label_Moisture_B.Text = "---"
            '    Global_value.Explanation_Form.label_wegihtSenserValue_B.Text = "---"
            'End If

            '  Or ex_rxd_bit(0) = 1

            If radio_SetBase(7) = 1 Or ex_rxd_bit_A(4) = 1 Then        '일사센서?   [부장님]
                Global_value.Explanation_Form.label_Solar.Text = "---"
                Global_value.Explanation_Form.label_d_Solar.Text = "---"

                Global_value.Explanation_Form.label_t_Solar.Text = "---"
                Global_value.Explanation_Form.label_t_Solar2.Text = "---"

            Else
                Global_value.Explanation_Form.label_Solar.Text = Format(Val(temp_c(1)), "#0")   '현재일사량###########
                Global_value.Explanation_Form.label_d_Solar.Text = Format(Val(ilsa_day), "#0.0") '& " /" & Format(ET_da(1), "#0.0")    '오늘누적량
                If cb_SetBaseAreaControl = True Then
                    Global_value.Explanation_Form.label_t_Solar.Text = Format(Val(ilsa1_temp), "#0")
                    Global_value.Explanation_Form.label_t_Solar2.Text = Format(Val(ilsa2_1_temp), "#0")
                Else
                    Global_value.Explanation_Form.label_t_Solar.Text = Format(Val(ilsa1_temp), "#0")
                    Global_value.Explanation_Form.label_t_Solar2.Text = ""
                End If
            End If


            'Global_value.Explanation_Form.label_Solar.Text = Format(Val(temp_c(1)), "#0")   '현재일사량###########
            ''
            'Global_value.Explanation_Form.label_d_Solar.Text = Format(Val(ilsa_day), "#0.0") '& " /" & Format(ET_da(1), "#0.0")    '오늘누적량
            'Global_value.Explanation_Form.label_ET_Value.Text = Format(vpd_da(1), "#0") & " /" & Format(ET_da(0), "#0")
            'Global_value.Explanation_Form.label_ET_Control_Value.Text = Format(ET_da(1), "#0.0") '증산/제어용/일누적

            'If cb_SetBaseAreaControl = True Then
            '    Global_value.Explanation_Form.label_t_Solar.Text = Format(Val(ilsa1_temp), "#0") & "/" & Format(Val(ilsa2_1_temp), "#0")
            'Else
            '    Global_value.Explanation_Form.label_t_Solar.Text = Format(Val(ilsa1_temp), "#0")
            'End If
            '---------------------------------------------------------------------------------------------------------------------------------


            '  Global_value.Explanation_Form.lb_End_Cycle.Text = tms_per           '관수제한값표시
            Global_value.Explanation_Form.lb_Total_Water_today.Text = Format(wat_all1, "#0.00")   ' 관수총량  -> 오늘 관수량


            If cb_SetBaseAreaControl = True Then '2제어?    
                Global_value.Explanation_Form.label_todaySuppy.Text = tms_ch1
                Global_value.Explanation_Form.label_todaySuppy2.Text = tms_ch2
            Else
                Global_value.Explanation_Form.label_todaySuppy.Text = tms_ch1
                Global_value.Explanation_Form.label_todaySuppy2.Text = ""
            End If

        End If
  




    End Sub



End Module
