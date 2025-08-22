Imports DataComm
Imports System.Net
Imports System.Text

Public Module Set_Time2_Event

    Dim dataPointList As Dictionary(Of String, Integer) = New Dictionary(Of String, Integer)
    Dim dataList() As String
    Dim _dataform As Set_Control_Time








    Sub DataLoad(ByVal form As Set_Control_Time, ByVal data() As String)

        _dataform = form
        dataList = data


        Try


            SetTime2_LocalCheckBoxValueSetting()

            SetTime2_LocalLabelValueSetting()



            _dataform.cb_supply_area1_2.Checked = Convert.ToBoolean(intChange(dataList(4))) '
            _dataform.cb_supply_area2_2.Checked = Convert.ToBoolean(intChange(dataList(5))) '
            _dataform.cb_supply_area3_2.Checked = Convert.ToBoolean(intChange(dataList(6))) '
            _dataform.cb_supply_area4_2.Checked = Convert.ToBoolean(intChange(dataList(7))) '
            _dataform.cb_supply_area5_2.Checked = Convert.ToBoolean(intChange(dataList(8))) '
            _dataform.cb_supply_area6_2.Checked = Convert.ToBoolean(intChange(dataList(9))) '
            _dataform.cb_supply_area7_2.Checked = Convert.ToBoolean(intChange(dataList(10))) '
            _dataform.cb_supply_area8_2.Checked = Convert.ToBoolean(intChange(dataList(11))) '
            _dataform.cb_supply_area9_2.Checked = Convert.ToBoolean(intChange(dataList(12))) '
            _dataform.cb_supply_area10_2.Checked = Convert.ToBoolean(intChange(dataList(13)))
            _dataform.cb_supply_area11_2.Checked = Convert.ToBoolean(intChange(dataList(14)))
            _dataform.cb_supply_area12_2.Checked = Convert.ToBoolean(intChange(dataList(15)))
            _dataform.cb_supply_AmountControl_2.Checked = Convert.ToBoolean(intChange(dataList(16)))

            _dataform.cb_sunrize_check.Checked = Convert.ToBoolean(intChange(dataList(17)))
            _dataform.lb_sunrize_time.Text = dataList(18)
            _dataform.cb_sunrize_BA.Checked = Convert.ToBoolean(intChange(dataList(19)))

            _dataform.cb_sunset_check.Checked = Convert.ToBoolean(intChange(dataList(20)))
            _dataform.lb_sunset_time.Text = dataList(21)
            _dataform.cb_sunset_BA.Checked = Convert.ToBoolean(intChange(dataList(22)))


            _dataform.label_supply_Start_Time.Text = dataList(23)
            _dataform.label_supply_End_Time.Text = dataList(24)
            _dataform.label_supply_Time.Text = dataList(25)
      

            _dataform.cb_SupplyCheck_A.Checked = Convert.ToBoolean(intChange(dataList(26)))
            _dataform.label_supply_Meter_A.Text = dataList(27)
            _dataform.cb_onlyWater_A.Checked = Convert.ToBoolean(intChange(dataList(28)))


            _dataform.cb_SupplyCheck_B.Checked = Convert.ToBoolean(intChange(dataList(29)))
            _dataform.label_supply_Meter_B.Text = dataList(30)
            _dataform.cb_onlyWater_B.Checked = Convert.ToBoolean(intChange(dataList(31)))





            Set_Time2_Setting.dataSave(Global_value.Set_Control_Time_Form)

            PageMove(PageView.SetTime2)
            Viewer_SendToServer2("#SR" + "," + deviceIp + "," + "X" + my_id & ","  + "#RO" + "," + "#T2" + "," + "1" + "," + "$")
        Catch ex As Exception
            Viewer_SendToServer2("#SR" + "," + deviceIp + "," + "X" + my_id & "," + "#RO" + "," + "#T2" + "," + "2" + "," + "$")
            loadError = loadError & ",t2"
        End Try





    End Sub




    Private Sub SetTime2_LocalCheckBoxValueSetting()

        '시간제어 공급시간지정
        MODULE1.cb_Set_Time_Supply_Area(0) = Convert.ToBoolean(intChange(dataList(4))) '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(1) = Convert.ToBoolean(intChange(dataList(5))) '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(2) = Convert.ToBoolean(intChange(dataList(6))) '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(3) = Convert.ToBoolean(intChange(dataList(7))) '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(4) = Convert.ToBoolean(intChange(dataList(8))) '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(5) = Convert.ToBoolean(intChange(dataList(9))) '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(6) = Convert.ToBoolean(intChange(dataList(10))) '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(7) = Convert.ToBoolean(intChange(dataList(11))) '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(8) = Convert.ToBoolean(intChange(dataList(12))) '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(9) = Convert.ToBoolean(intChange(dataList(13))) '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(10) = Convert.ToBoolean(intChange(dataList(14))) '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(11) = Convert.ToBoolean(intChange(dataList(15))) '공급할 구역



        MODULE1.cb_Set_Time_Supply_SupplySettingCheck = Convert.ToBoolean(intChange(dataList(16)))




        cb_Set_Time_SupplyMeter_sunrize = Convert.ToBoolean(intChange(dataList(17)))

        MODULE1.cb_Set_Time_SupplyMeter_sunrize_BA = Convert.ToBoolean(intChange(dataList(19)))

        MODULE1.cb_Set_Time_SupplyMeter_sunset = Convert.ToBoolean(intChange(dataList(20)))

        MODULE1.cb_Set_Time_SupplyMeter_sunset_BA = Convert.ToBoolean(intChange(dataList(22)))


   


        MODULE1.label_Set_Time_SupplyMeter_SupplyAmount_A = Convert.ToBoolean(intChange(dataList(26)))

        MODULE1.cb_set_Time_SupplyMeter_water_A = Convert.ToBoolean(intChange(dataList(28)))


        MODULE1.label_Set_Time_SupplyMeter_SupplyAmount_B = Convert.ToBoolean(intChange(dataList(29)))

        MODULE1.cb_set_Time_SupplyMeter_water_B = Convert.ToBoolean(intChange(dataList(31)))



    End Sub

    Private Sub SetTime2_LocalLabelValueSetting()



        MODULE1.label_Set_Time_SupplyMeter_sunrize = intChange(dataList(18))

        MODULE1.label_Set_Time_SupplyMeter_sunset = intChange(dataList(21))

        MODULE1.label_Set_Time_SupplyMeter_SupplyTime = intChange(dataList(25))

        MODULE1.label_Set_Time_SupplyMeter_SupplyAmount_A = intChange(dataList(27))

        MODULE1.label_Set_Time_SupplyMeter_SupplyAmount_B = intChange(dataList(30))


        Global_value.Set_Control_Time_Form.lb_sunrize_calc.Text = sunCalc(Global_value.Set_Control_Time_Form.label_Sunrise_D_4.Text, label_Set_Time_SupplyMeter_sunrize.ToString, Global_value.Set_Control_Time_Form.cb_sunrize_BA.Checked)

        Global_value.Set_Control_Time_Form.lb_sunset_calc.Text = sunCalc(Global_value.Set_Control_Time_Form.label_Sunset_D_4.Text, label_Set_Time_SupplyMeter_sunset.ToString, Global_value.Set_Control_Time_Form.cb_sunset_BA.Checked)


        If MODULE1.cb_Set_Time_SupplyMeter_sunrize = True Then
            MODULE1.label_Set_Time_SupplyMeter_StartTime = sunCalc(Global_value.Set_Control_Time_Form.label_Sunrise_D_4.Text, label_Set_Time_SupplyMeter_sunrize.ToString, Global_value.Set_Control_Time_Form.cb_sunrize_BA.Checked).ToString.Replace(":", "")
        Else
            MODULE1.label_Set_Time_SupplyMeter_StartTime = Convert.ToInt32(EtcFuntion.String_Check(dataList(23), NullCheckList.text).ToString.Replace(":", ""))
        End If

        If MODULE1.cb_Set_Time_SupplyMeter_sunset = True Then
            MODULE1.label_Set_Time_SupplyMeter_EndTime = sunCalc(Global_value.Set_Control_Time_Form.label_Sunset_D_4.Text, label_Set_Time_SupplyMeter_sunset.ToString, Global_value.Set_Control_Time_Form.cb_sunset_BA.Checked).ToString.Replace(":", "")
        Else
            MODULE1.label_Set_Time_SupplyMeter_EndTime = Convert.ToInt32(EtcFuntion.String_Check(dataList(24), NullCheckList.text).ToString.Replace(":", ""))
        End If



       


    End Sub
    Sub Radio_Check(ByRef radiobtn As SmartX.SmartRadioButton, ByRef isCheck As Boolean)

        If isCheck = True Then
            radiobtn.Checked = True

        End If

    End Sub
    Function intChange(ByRef data As String)

        If data = Nothing Then
            Return 0
        Else
            Return Convert.ToInt32(data)
        End If


    End Function

    Sub DataSave(ByVal form As Set_Control_Time, ByVal code As String)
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
        sendData += "#T2" & ","


        sendData += Convert.ToInt32(_dataform.cb_supply_area1_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_area2_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_area3_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_area4_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_area5_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_area6_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_area7_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_area8_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_area9_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_area10_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_area11_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_area12_2.Checked) & ","

        sendData += Convert.ToInt32(_dataform.cb_supply_AmountControl_2.Checked) & ","

        sendData += Convert.ToInt32(_dataform.cb_sunrize_check.Checked) & ","
        sendData += _dataform.lb_sunrize_time.Text & ","
        sendData += Convert.ToInt32(_dataform.cb_sunrize_BA.Checked) & ","

        sendData += Convert.ToInt32(_dataform.cb_sunset_check.Checked) & ","
        sendData += _dataform.lb_sunset_time.Text & ","
        sendData += Convert.ToInt32(_dataform.cb_sunset_BA.Checked) & ","


        sendData += _dataform.label_supply_Start_Time.Text & ","
        sendData += _dataform.label_supply_End_Time.Text & ","
        sendData += _dataform.label_supply_Time.Text & ","

        sendData += Convert.ToInt32(_dataform.cb_SupplyCheck_A.Checked) & ","
        sendData += _dataform.label_supply_Meter_A.Text & ","
        sendData += Convert.ToInt32(_dataform.cb_onlyWater_A.Checked) & ","

        sendData += Convert.ToInt32(_dataform.cb_SupplyCheck_B.Checked) & ","
        sendData += _dataform.label_supply_Meter_B.Text & ","
        sendData += Convert.ToInt32(_dataform.cb_onlyWater_B.Checked) & ","

        Return sendData
    End Function

End Module



