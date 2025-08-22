Public Module Set_Time2_Setting
    Dim dataList As List(Of String) = New List(Of String)
    Dim _dataform As Set_Control_Time
    Dim Data As String = ""


    Dim lengthCount As Integer = 0




    Sub dataSave(ByVal form As Set_Control_Time)

        _dataform = form

        SetTime2_LocalCheckBoxValueSetting()
        SetTime2_LocalLabelValueSetting()



        dataList.Add(_dataform.cb_supply_area1_2.Checked.ToString)
        dataList.Add(_dataform.cb_supply_area2_2.Checked.ToString)
        dataList.Add(_dataform.cb_supply_area3_2.Checked.ToString)
        dataList.Add(_dataform.cb_supply_area4_2.Checked.ToString)
        dataList.Add(_dataform.cb_supply_area5_2.Checked.ToString)
        dataList.Add(_dataform.cb_supply_area6_2.Checked.ToString)
        dataList.Add(_dataform.cb_supply_area7_2.Checked.ToString)
        dataList.Add(_dataform.cb_supply_area8_2.Checked.ToString)
        dataList.Add(_dataform.cb_supply_area9_2.Checked.ToString)
        dataList.Add(_dataform.cb_supply_area10_2.Checked.ToString)
        dataList.Add(_dataform.cb_supply_area11_2.Checked.ToString)
        dataList.Add(_dataform.cb_supply_area12_2.Checked.ToString)

        dataList.Add(_dataform.cb_supply_AmountControl_2.Checked.ToString)

        dataList.Add(_dataform.label_supply_Start_Time.Text)
        dataList.Add(_dataform.label_supply_End_Time.Text)
        dataList.Add(_dataform.label_supply_Time.Text)
        dataList.Add(_dataform.cb_SupplyCheck_A.Checked)
        dataList.Add(_dataform.label_supply_Meter_A.Text)
        dataList.Add(_dataform.cb_onlyWater_A.Checked)
        dataList.Add(_dataform.cb_SupplyCheck_B.Checked)
        dataList.Add(_dataform.label_supply_Meter_B.Text)
        dataList.Add(_dataform.cb_onlyWater_B.Checked)
        dataList.Add(_dataform.lb_sunrize_time.Text)
        dataList.Add(_dataform.cb_sunrize_check.Checked)
        dataList.Add(_dataform.lb_sunset_time.Text)
        dataList.Add(_dataform.cb_sunset_check.Checked)
        dataList.Add(_dataform.cb_sunrize_BA.Checked)
        dataList.Add(_dataform.cb_sunset_BA.Checked)
        If label_Set_Time_SupplyMeter_StartTime_old = "" Then
            dataList.Add(_dataform.label_supply_Start_Time.Text)
        Else
            dataList.Add(label_Set_Time_SupplyMeter_StartTime_old)
        End If
        If label_Set_Time_SupplyMeter_EndTime_old = "" Then
            dataList.Add(_dataform.label_supply_End_Time.Text)
        Else
            dataList.Add(label_Set_Time_SupplyMeter_EndTime_old)
        End If




        Funtion_FileIO.File_Save(Main, "Set_Time2.ini", dataList)

        dataList.Clear()

    End Sub
    Public Sub SameSetTime2Area(ByVal form As Set_Control_Time)
        form.cb_supply_area1.Checked = form.cb_supply_area1_2.Checked
        form.cb_supply_area2.Checked = form.cb_supply_area2_2.Checked
        form.cb_supply_area3.Checked = form.cb_supply_area3_2.Checked
        form.cb_supply_area4.Checked = form.cb_supply_area4_2.Checked
        form.cb_supply_area5.Checked = form.cb_supply_area5_2.Checked
        form.cb_supply_area6.Checked = form.cb_supply_area6_2.Checked
        form.cb_supply_area7.Checked = form.cb_supply_area7_2.Checked
        form.cb_supply_area8.Checked = form.cb_supply_area8_2.Checked
        form.cb_supply_area9.Checked = form.cb_supply_area9_2.Checked
        form.cb_supply_area10.Checked = form.cb_supply_area10_2.Checked
        form.cb_supply_area11.Checked = form.cb_supply_area11_2.Checked
        form.cb_supply_area12.Checked = form.cb_supply_area12_2.Checked

        form.cb_supply_AmountControl.Checked = form.cb_supply_AmountControl_2.Checked

        Set_Time1_Setting.dataSave(form)
    End Sub

    Private Sub SetTime2_LocalCheckBoxValueSetting()

        '시간제어 공급시간지정
        MODULE1.cb_Set_Time_Supply_Area(0) = _dataform.cb_supply_area1_2.Checked '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(1) = _dataform.cb_supply_area2_2.Checked '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(2) = _dataform.cb_supply_area3_2.Checked '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(3) = _dataform.cb_supply_area4_2.Checked '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(4) = _dataform.cb_supply_area5_2.Checked '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(5) = _dataform.cb_supply_area6_2.Checked '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(6) = _dataform.cb_supply_area7_2.Checked '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(7) = _dataform.cb_supply_area8_2.Checked '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(8) = _dataform.cb_supply_area9_2.Checked '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(9) = _dataform.cb_supply_area10_2.Checked '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(10) = _dataform.cb_supply_area11_2.Checked '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(11) = _dataform.cb_supply_area12_2.Checked '공급할 구역



        MODULE1.cb_Set_Time_Supply_SupplySettingCheck = _dataform.cb_supply_AmountControl_2.Checked
        MODULE1.cb_set_Time_SupplyMeter_Supply_A = _dataform.cb_SupplyCheck_A.Checked
        MODULE1.cb_set_Time_SupplyMeter_Supply_B = _dataform.cb_SupplyCheck_B.Checked
        MODULE1.cb_set_Time_SupplyMeter_water_A = _dataform.cb_onlyWater_A.Checked
        MODULE1.cb_set_Time_SupplyMeter_water_B = _dataform.cb_onlyWater_B.Checked
        MODULE1.cb_Set_Time_SupplyMeter_sunrize = _dataform.cb_sunrize_check.Checked
        MODULE1.cb_Set_Time_SupplyMeter_sunset = _dataform.cb_sunset_check.Checked
        MODULE1.cb_Set_Time_SupplyMeter_sunrize_BA = _dataform.cb_sunrize_BA.Checked
        MODULE1.cb_Set_Time_SupplyMeter_sunset_BA = _dataform.cb_sunset_BA.Checked
    End Sub

    Private Sub SetTime2_LocalLabelValueSetting()

        MODULE1.label_Set_Time_SupplyMeter_StartTime = Convert.ToInt32(_dataform.label_supply_Start_Time.Text.Replace(":", ""))
   


        MODULE1.label_Set_Time_SupplyMeter_EndTime = Convert.ToInt32(_dataform.label_supply_End_Time.Text.Replace(":", ""))
   


        MODULE1.label_Set_Time_SupplyMeter_SupplyTime = Convert.ToInt32(_dataform.label_supply_Time.Text)
      


        MODULE1.label_Set_Time_SupplyMeter_SupplyAmount_A = Convert.ToInt32(_dataform.label_supply_Meter_A.Text)
        MODULE1.label_Set_Time_SupplyMeter_SupplyAmount_B = Convert.ToInt32(_dataform.label_supply_Meter_B.Text)
        MODULE1.label_Set_Time_SupplyMeter_sunrize = Convert.ToInt32(_dataform.lb_sunrize_time.Text)
        MODULE1.label_Set_Time_SupplyMeter_sunset = Convert.ToInt32(_dataform.lb_sunset_time.Text)

    End Sub


End Module
