Imports DataComm
Imports System.Net
Imports System.Text

Public Module ControlMode_Event


    Dim dataPointList As Dictionary(Of String, Integer) = New Dictionary(Of String, Integer)
    Dim dataList() As String
    Dim _dataform As Set_Drive








    Sub DataLoad(ByVal form As Set_Drive, ByVal data() As String)

        _dataform = form
        dataList = data


        Try






            ControlMode_LocalRadioButtonValueSetting()
            ControlMode_LocalCheckBoxValueSetting()


            '_dataform.ud_DLine_inhale_StartTime.Value = EtcFuntion.String_Check(dataList(4), NullCheckList.intValue)
            '_dataform.ud_DLine_inhale_StopTime.Value = EtcFuntion.String_Check(dataList(5), NullCheckList.intValue)    '1그룹 수


            If dataList(4) = "0" Then
                Radio_Check(_dataform.radio_Control_Mix, EtcFuntion.String_Check("True", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_Control_Time, EtcFuntion.String_Check("False", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_Control_Self, EtcFuntion.String_Check("False", NullCheckList.checkBox))
                _dataform.Control_Mix_Setting()
            ElseIf dataList(4) = "1" Then
                Radio_Check(_dataform.radio_Control_Mix, EtcFuntion.String_Check("False", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_Control_Time, EtcFuntion.String_Check("True", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_Control_Self, EtcFuntion.String_Check("False", NullCheckList.checkBox))
                _dataform.Control_Time_Setting()
            ElseIf dataList(4) = "2" Then
                Radio_Check(_dataform.radio_Control_Mix, EtcFuntion.String_Check("False", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_Control_Time, EtcFuntion.String_Check("False", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_Control_Self, EtcFuntion.String_Check("True", NullCheckList.checkBox))
                _dataform.Control_Self_Setting()
            End If

            If dataList(4) = "1" Then
                If dataList(5) = "0" Then
                    Radio_Check(_dataform.radio_supply_Time, EtcFuntion.String_Check("True", NullCheckList.checkBox))
                    Radio_Check(_dataform.radio_supply_meter, EtcFuntion.String_Check("False", NullCheckList.checkBox))

                ElseIf dataList(5) = "1" Then
                    Radio_Check(_dataform.radio_supply_Time, EtcFuntion.String_Check("False", NullCheckList.checkBox))
                    Radio_Check(_dataform.radio_supply_meter, EtcFuntion.String_Check("True", NullCheckList.checkBox))
                End If
            End If
            



            If dataList(4) = "2" Then
                _dataform.cb_SelfControl_Area1.Checked = Convert.ToBoolean(intChange(dataList(6)))
                _dataform.cb_SelfControl_Area2.Checked = Convert.ToBoolean(intChange(dataList(7)))
                _dataform.cb_SelfControl_Area3.Checked = Convert.ToBoolean(intChange(dataList(8)))
                _dataform.cb_SelfControl_Area4.Checked = Convert.ToBoolean(intChange(dataList(9)))
                _dataform.cb_SelfControl_Area5.Checked = Convert.ToBoolean(intChange(dataList(10)))
                _dataform.cb_SelfControl_Area6.Checked = Convert.ToBoolean(intChange(dataList(11)))
                _dataform.cb_SelfControl_Area7.Checked = Convert.ToBoolean(intChange(dataList(12)))
                _dataform.cb_SelfControl_Area8.Checked = Convert.ToBoolean(intChange(dataList(13)))
                _dataform.cb_SelfControl_Area9.Checked = Convert.ToBoolean(intChange(dataList(14)))
                _dataform.cb_SelfControl_Area10.Checked = Convert.ToBoolean(intChange(dataList(15)))
                _dataform.cb_SelfControl_Area11.Checked = Convert.ToBoolean(intChange(dataList(16)))
                _dataform.cb_SelfControl_Area12.Checked = Convert.ToBoolean(intChange(dataList(17)))
                _dataform.cb_supply_mix.Checked = Convert.ToBoolean(intChange(dataList(18)))
                _dataform.cb_supply_time.Checked = Convert.ToBoolean(intChange(dataList(19)))
            End If

      

            '  _dataform.cb_mix_startSupply.Checked = Convert.ToBoolean(intChange(dataList(18)))
            


            'textTset5 = _dataform.radio_supply_Time.Checked.ToString + "/" + _dataform.radio_supply_meter.Checked.ToString

            ControlMode_Setting.dataSave(form)
            PageMove(PageView.ControlMode)

            Viewer_SendToServer2("#SR" + "," + deviceIp + "," + "X" + my_id & ","  + "#RO" + "," + "#D2" + "," + "1" + "," + "$")
        Catch ex As Exception
            Viewer_SendToServer2("#SR" + "," + deviceIp + "," + "X" + my_id & "," + "#RO" + "," + "#D2" + "," + "2" + "," + "$")
            loadError = loadError & ",d2"
        End Try





    End Sub


    Private Sub ControlMode_LocalRadioButtonValueSetting()

        '복합,시간,수동 제어 선택
      
        MODULE1.radio_ControlMode(0) = Convert.ToInt32(dataList(4))


        '시간제어에서 시간간격,인정간격
   
        MODULE1.radio_ControlMode(1) = Convert.ToInt32(dataList(5))


    End Sub

    Private Sub ControlMode_LocalCheckBoxValueSetting()
        '수동제어 구역
        MODULE1.cb_ControlMode(0) = Convert.ToBoolean(intChange(dataList(6)))
        MODULE1.cb_ControlMode(1) = Convert.ToBoolean(intChange(dataList(7)))
        MODULE1.cb_ControlMode(2) = Convert.ToBoolean(intChange(dataList(8)))
        MODULE1.cb_ControlMode(3) = Convert.ToBoolean(intChange(dataList(9)))
        MODULE1.cb_ControlMode(4) = Convert.ToBoolean(intChange(dataList(10)))
        MODULE1.cb_ControlMode(5) = Convert.ToBoolean(intChange(dataList(11)))
        MODULE1.cb_ControlMode(6) = Convert.ToBoolean(intChange(dataList(12)))
        MODULE1.cb_ControlMode(7) = Convert.ToBoolean(intChange(dataList(13)))
        MODULE1.cb_ControlMode(8) = Convert.ToBoolean(intChange(dataList(14)))
        MODULE1.cb_ControlMode(9) = Convert.ToBoolean(intChange(dataList(15)))
        MODULE1.cb_ControlMode(10) = Convert.ToBoolean(intChange(dataList(16)))
        MODULE1.cb_ControlMode(11) = Convert.ToBoolean(intChange(dataList(17)))


        ' MODULE1.cb_mix_start = Convert.ToBoolean(intChange(dataList(18)))
    End Sub



    Sub Radio_Check(ByRef radiobtn As SmartX.SmartRadioButton, ByRef isCheck As Boolean)

        If isCheck = True Then
            radiobtn.Checked = True

        End If

    End Sub
    Function intChange(ByRef data As Integer)

        If data = Nothing Then
            Return 0
        Else
            Return Convert.ToInt32(data)
        End If


    End Function

    Sub DataSave(ByVal form As Set_Drive, ByVal code As String)
        Dim s_msg As String



        _dataform = form

        s_msg = SendDataSetting(code)

        Viewer_send(s_msg)



    End Sub



    Function SendDataSetting(ByVal code As String)
        Dim sendData As String
        sendData = code & ","
        sendData += deviceIp & ","
        sendData += "X" + my_id & ","
        sendData += "#RC" & ","
        sendData += "#D2" & ","



        If _dataform.radio_Control_Mix.Checked = True Then
            sendData += "0" & ","
        ElseIf _dataform.radio_Control_Time.Checked = True Then
            sendData += "1" & ","
        ElseIf _dataform.radio_Control_Self.Checked = True Then
            sendData += "2" & ","
        Else
            sendData += "2" & ","
        End If

        If _dataform.radio_Control_Time.Checked = True Then
            If _dataform.radio_supply_Time.Checked = True Then
                sendData += "0" & ","
            ElseIf _dataform.radio_supply_meter.Checked = True Then
                sendData += "1" & ","
            End If
        Else
            sendData += radio_ControlMode(1) & ","
        End If



        sendData += Convert.ToInt32(_dataform.cb_SelfControl_Area1.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_SelfControl_Area2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_SelfControl_Area3.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_SelfControl_Area4.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_SelfControl_Area5.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_SelfControl_Area6.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_SelfControl_Area7.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_SelfControl_Area8.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_SelfControl_Area9.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_SelfControl_Area10.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_SelfControl_Area11.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_SelfControl_Area12.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_mix.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_time.Checked) & ","
        'If _dataform.cb_mix_startSupply.Checked = True Then
        '    sendData += "1" & ","
        'Else
        '    sendData += "0" & ","
        'End If





        Return sendData
    End Function



    Sub Supply_Count1_Mix(ByVal form As Set_Drive)
        Dim n As Integer

        If form.radio_Control_Mix.Checked = True And radio_ControlMode(0) <> 0 Then
            Exit Sub
        ElseIf form.radio_Control_Time.Checked = True And radio_ControlMode(0) <> 1 Then
            Exit Sub
        End If



        If radio_SetCom(1) = 0 Then Exit Sub
        Try
            If main_st = 0 Then Exit Sub '#############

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

    Sub Supply_Count1_Self(ByVal form As Set_Drive)
        Dim k As Integer, n As Integer

        If radio_SetCom(1) = 0 Then Exit Sub
        Try




            If main_st = 0 Then Exit Sub '#############

            If radio_ControlMode(1) = 0 Then
                form.radio_supply_Time.RadioCheckColor = Color.Gray
                form.radio_supply_Time.Checked = True


            Else
                form.radio_supply_meter.RadioCheckColor = Color.Gray
                form.radio_supply_meter.Checked = True
            End If


            ControlMode_Setting.dataSave(form)

            form.radio_supply_Time.Checked = False
            form.radio_supply_meter.Checked = False
            form.radio_supply_Time.RadioCheckColor = Color.Red
            form.radio_supply_meter.RadioCheckColor = Color.Red

            '   If form.btn_Oncesupply_3.ButtonStatus = SmartX.SmartButton.BUTSTATUS.DOWN Then
            '    If Arl_on(0) Or Arl_on(1) Or Arl_on(2) Or Arl_on(3) = 1 Then Return
            If S0ST_BT1 = 1 Then Return '|||
            S0ST_BT1 = 1

            If MODULE1.cb_SetBaseAreaControl = False Then
                S0ST_BT2 = 0
            Else
                S0ST_BT2 = 3
            End If


            'MsgBox("수동 제어 1회 공급")
            gu_no = 0

            If Not tms_on2 = 0 Then n = tms_on2 - 1
            If tms_on2 = 4 Then n = 0
            PageMove(PageView.MainDrive)
            Main.Timer2.Enabled = True
            'Else
            '    If S0ST_BT1 = 0 Then Return
            '    main_ebt = " 공급 대기중"
            '    soket_main_ebt = 0
            '    S0ST_BT1 = 0
            '    gu_no = 0
            '    zone = 0
            '    gu_cnt = 0
            '    guon1_cnt = 0
            '    guon4_cnt = 0
            '    gu_vbit = 0
            '    form.wt_end3()            '====저장

            '    For k = 12 To 24             '구역밸브
            '        ST4_PT(k) = 0
            '    Next k

            '    For k = 0 To 11             '
            '        ST4_PT(k) = 0
            '    Next k
            'End If
            rx_on = 0   '통신작동
            'Me.Timer_1.Interval = 2000
        Catch exp As Exception
            exp.ToString()

        End Try
    End Sub



End Module



