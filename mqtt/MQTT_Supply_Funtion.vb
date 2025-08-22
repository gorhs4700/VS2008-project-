Module MQTT_Supply_Funtion

    Sub Supply_manual()
        If S0ST_BT1 = 1 Then Return '|||

        Dim k As Integer, n As Integer
        Dim check1 As Integer = 0
        Dim check2 As Integer = 0
        Dim checkData As SmartX.SmartCheckBox() = {Set_Drive_Form.cb_SelfControl_Area1, Set_Drive_Form.cb_SelfControl_Area2, Set_Drive_Form.cb_SelfControl_Area3, _
                                                   Set_Drive_Form.cb_SelfControl_Area4, Set_Drive_Form.cb_SelfControl_Area5, Set_Drive_Form.cb_SelfControl_Area6, _
                                                   Set_Drive_Form.cb_SelfControl_Area7, Set_Drive_Form.cb_SelfControl_Area8, Set_Drive_Form.cb_SelfControl_Area9, _
                                                   Set_Drive_Form.cb_SelfControl_Area10, Set_Drive_Form.cb_SelfControl_Area11, Set_Drive_Form.cb_SelfControl_Area12}
        If radio_SetCom(1) = 0 Then Exit Sub
        Try




            If main_st = 0 Then Exit Sub '#############
            If Arl_on(0) Or Arl_on(1) Or Arl_on(2) Or Arl_on(3) = 1 Or Arl_on(6) = 1 Then Return
            'If Arl_on(0) Or Arl_on(1) Or Arl_on(2) Or Arl_on(3) = 1 Then Return
            If radio_ControlMode(1) = 0 Then
                Set_Drive_Form.radio_supply_Time.RadioCheckColor = Color.Gray
                Set_Drive_Form.radio_supply_Time.Checked = True


            Else
                Set_Drive_Form.radio_supply_meter.RadioCheckColor = Color.Gray
                Set_Drive_Form.radio_supply_meter.Checked = True
            End If


            ControlMode_Setting.dataSave(Set_Drive_Form)
            SettingData_Save()
            Set_Drive_Form.radio_supply_Time.Checked = False
            Set_Drive_Form.radio_supply_meter.Checked = False
            Set_Drive_Form.radio_supply_Time.RadioCheckColor = Color.Red
            Set_Drive_Form.radio_supply_meter.RadioCheckColor = Color.Red

            If Set_Drive_Form.btn_Oncesupply_3.ButtonStatus = SmartX.SmartButton.BUTSTATUS.DOWN Then

                If S0ST_BT1 = 1 Then Return '|||
                S0ST_BT1 = 1





                If MODULE1.cb_SetBaseAreaControl = False Then
                    S0ST_BT2 = 0
                Else

                    For k = 0 To MODULE1.ud_SetBase(1) - 1
                        If checkData(k).Checked = True Then
                            check1 = 1
                        End If
                    Next

                    For i = MODULE1.ud_SetBase(1) To MODULE1.ud_SetBase(1) + MODULE1.ud_SetBase(2) - 1
                        If checkData(i).Checked = True Then
                            check2 = 1
                        End If
                    Next

                    If check1 = 1 And check2 = 1 Then
                        S0ST_BT2 = 3
                    ElseIf check1 = 1 And check2 = 0 Then
                        S0ST_BT2 = 1
                    ElseIf check1 = 0 And check2 = 1 Then
                        S0ST_BT2 = 2
                    End If


                    check1 = 0
                    check2 = 0
                End If


                'MsgBox("수동 제어 1회 공급")
                gu_no = 0

                If Set_Drive_Form.cb_supply_mix.Checked = True Then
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

                Main.Timer2.Enabled = True
            Else
                If S0ST_BT1 = 0 Then Return
                main_ebt = " 공급 대기중"
                soket_main_ebt = 0
                S0ST_BT1 = 0
                gu_no = 0
                zone = 0
                gu_cnt = 0
                guon1_cnt = 0
                guon4_cnt = 0
                gu_vbit = 0
                Set_Drive_Form.wt_end3()            '====저장

                For k = 12 To 24             '구역밸브
                    ST4_PT(k) = 0
                Next k

                For k = 0 To 11             '
                    ST4_PT(k) = 0
                Next k
            End If
            rx_on = 0   '통신작동
            'Me.Timer_1.Interval = 2000
        Catch exp As Exception
            exp.ToString()
        End Try
    End Sub


    Sub Supply_Auto()
        Dim n As Integer

        If Set_Drive_Form.radio_Control_Mix.Checked = True And radio_ControlMode(0) <> 0 Then
            Exit Sub
        ElseIf Set_Drive_Form.radio_Control_Time.Checked = True And radio_ControlMode(0) <> 1 Then
            Exit Sub
        End If



        If radio_SetCom(1) = 0 Then Exit Sub
        Try
            If main_st = 0 Then Exit Sub '#############

            If Arl_on(0) Or Arl_on(1) Or Arl_on(2) Or Arl_on(3) = 1 Or Arl_on(6) = 1 Then Return
            ' If Arl_on(0) Or Arl_on(1) Or Arl_on(2) Or Arl_on(3) = 1 Then Return
            If S0ST_BT1 = 1 Then Return '|||
            S0ST_BT1 = 1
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
            End Select




            If cb_SetBaseAreaControl = True Then '2제어?

                S0ST_BT2 = 3


            Else
                S0ST_BT2 = 0
            End If


            ilsa1_temp = 0
            ilsa2_1_temp = 0
            ET_da(0) = 0
            tms_per = 100
            'tms_per1 = 100
            'tms_per2 = 100

            selfSupply = 1


            PageMove(PageView.MainDrive)
          
            Main.Timer2.Enabled = True
        Catch exp As Exception
            MsgBox(exp.ToString())

        End Try
    End Sub

End Module
