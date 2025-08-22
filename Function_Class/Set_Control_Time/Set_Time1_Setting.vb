Public Module Set_Time1_Setting
    Dim dataList As List(Of String) = New List(Of String)
    Dim _dataform As Set_Control_Time
    Dim Data As String = ""


    Dim lengthCount As Integer = 0




    Sub dataSave(ByVal form As Set_Control_Time)

        _dataform = form


        SetTime1_LocalCheckBoxValueSetting()
        SetTime1_LocalLabelValueSetting()



        dataList.Add(_dataform.cb_supply_area1.Checked.ToString)
        dataList.Add(_dataform.cb_supply_area2.Checked.ToString)
        dataList.Add(_dataform.cb_supply_area3.Checked.ToString)
        dataList.Add(_dataform.cb_supply_area4.Checked.ToString)
        dataList.Add(_dataform.cb_supply_area5.Checked.ToString)
        dataList.Add(_dataform.cb_supply_area6.Checked.ToString)
        dataList.Add(_dataform.cb_supply_area7.Checked.ToString)
        dataList.Add(_dataform.cb_supply_area8.Checked.ToString)
        dataList.Add(_dataform.cb_supply_area9.Checked.ToString)
        dataList.Add(_dataform.cb_supply_area10.Checked.ToString)
        dataList.Add(_dataform.cb_supply_area11.Checked.ToString)
        dataList.Add(_dataform.cb_supply_area12.Checked.ToString)

        dataList.Add(_dataform.cb_supply_AmountControl.Checked.ToString)


        dataList.Add(_dataform.cb_supply_time_area1.Checked.ToString)
        dataList.Add(_dataform.cb_supply_time_area2.Checked.ToString)
        dataList.Add(_dataform.cb_supply_time_area3.Checked.ToString)
        dataList.Add(_dataform.cb_supply_time_area4.Checked.ToString)
        dataList.Add(_dataform.cb_supply_time_area5.Checked.ToString)
        dataList.Add(_dataform.cb_supply_time_area6.Checked.ToString)
        dataList.Add(_dataform.cb_supply_time_area7.Checked.ToString)
        dataList.Add(_dataform.cb_supply_time_area8.Checked.ToString)
        dataList.Add(_dataform.cb_supply_time_area9.Checked.ToString)
        dataList.Add(_dataform.cb_supply_time_area10.Checked.ToString)
        dataList.Add(_dataform.cb_supply_time_area11.Checked.ToString)
        dataList.Add(_dataform.cb_supply_time_area12.Checked.ToString)
        dataList.Add(_dataform.cb_supply_time_area13.Checked.ToString)
        dataList.Add(_dataform.cb_supply_time_area14.Checked.ToString)
        dataList.Add(_dataform.cb_supply_time_area15.Checked.ToString)
        dataList.Add(_dataform.cb_supply_time_area16.Checked.ToString)
        dataList.Add(_dataform.cb_supply_time_area17.Checked.ToString)
        dataList.Add(_dataform.cb_supply_time_area18.Checked.ToString)
        dataList.Add(_dataform.cb_supply_time_area19.Checked.ToString)
        dataList.Add(_dataform.cb_supply_time_area20.Checked.ToString)


        dataList.Add(_dataform.label_supply_stime1.Text)
        dataList.Add(_dataform.label_supply_stime2.Text)
        dataList.Add(_dataform.label_supply_stime3.Text)
        dataList.Add(_dataform.label_supply_stime4.Text)
        dataList.Add(_dataform.label_supply_stime5.Text)
        dataList.Add(_dataform.label_supply_stime6.Text)
        dataList.Add(_dataform.label_supply_stime7.Text)
        dataList.Add(_dataform.label_supply_stime8.Text)
        dataList.Add(_dataform.label_supply_stime9.Text)
        dataList.Add(_dataform.label_supply_stime10.Text)
        dataList.Add(_dataform.label_supply_stime11.Text)
        dataList.Add(_dataform.label_supply_stime12.Text)
        dataList.Add(_dataform.label_supply_stime13.Text)
        dataList.Add(_dataform.label_supply_stime14.Text)
        dataList.Add(_dataform.label_supply_stime15.Text)
        dataList.Add(_dataform.label_supply_stime16.Text)
        dataList.Add(_dataform.label_supply_stime17.Text)
        dataList.Add(_dataform.label_supply_stime18.Text)
        dataList.Add(_dataform.label_supply_stime19.Text)
        dataList.Add(_dataform.label_supply_stime20.Text)
 

        dataList.Add(_dataform.label_supply_Amount1.Text)
        dataList.Add(_dataform.label_supply_Amount2.Text)
        dataList.Add(_dataform.label_supply_Amount3.Text)
        dataList.Add(_dataform.label_supply_Amount4.Text)
        dataList.Add(_dataform.label_supply_Amount5.Text)
        dataList.Add(_dataform.label_supply_Amount6.Text)
        dataList.Add(_dataform.label_supply_Amount7.Text)
        dataList.Add(_dataform.label_supply_Amount8.Text)
        dataList.Add(_dataform.label_supply_Amount9.Text)
        dataList.Add(_dataform.label_supply_Amount10.Text)
        dataList.Add(_dataform.label_supply_Amount11.Text)
        dataList.Add(_dataform.label_supply_Amount12.Text)
        dataList.Add(_dataform.label_supply_Amount13.Text)
        dataList.Add(_dataform.label_supply_Amount14.Text)
        dataList.Add(_dataform.label_supply_Amount15.Text)
        dataList.Add(_dataform.label_supply_Amount16.Text)
        dataList.Add(_dataform.label_supply_Amount17.Text)
        dataList.Add(_dataform.label_supply_Amount18.Text)
        dataList.Add(_dataform.label_supply_Amount19.Text)
        dataList.Add(_dataform.label_supply_Amount20.Text)
        dataList.Add(_dataform.cb_onlyWater_1.Checked)
        dataList.Add(_dataform.cb_onlyWater_2.Checked)
        dataList.Add(_dataform.cb_onlyWater_3.Checked)
        dataList.Add(_dataform.cb_onlyWater_4.Checked)
        dataList.Add(_dataform.cb_onlyWater_5.Checked)
        dataList.Add(_dataform.cb_onlyWater_6.Checked)
        dataList.Add(_dataform.cb_onlyWater_7.Checked)
        dataList.Add(_dataform.cb_onlyWater_8.Checked)
        dataList.Add(_dataform.cb_onlyWater_9.Checked)
        dataList.Add(_dataform.cb_onlyWater_10.Checked)
        dataList.Add(_dataform.cb_onlyWater_11.Checked)
        dataList.Add(_dataform.cb_onlyWater_12.Checked)
        dataList.Add(_dataform.cb_onlyWater_13.Checked)
        dataList.Add(_dataform.cb_onlyWater_14.Checked)
        dataList.Add(_dataform.cb_onlyWater_15.Checked)
        dataList.Add(_dataform.cb_onlyWater_16.Checked)
        dataList.Add(_dataform.cb_onlyWater_17.Checked)
        dataList.Add(_dataform.cb_onlyWater_18.Checked)
        dataList.Add(_dataform.cb_onlyWater_19.Checked)
        dataList.Add(_dataform.cb_onlyWater_20.Checked)

        dataList.Add(_dataform.cb_supply_time_area1_2.Checked.ToString)
        dataList.Add(_dataform.cb_supply_time_area2_2.Checked.ToString)
        dataList.Add(_dataform.cb_supply_time_area3_2.Checked.ToString)
        dataList.Add(_dataform.cb_supply_time_area4_2.Checked.ToString)
        dataList.Add(_dataform.cb_supply_time_area5_2.Checked.ToString)
        dataList.Add(_dataform.cb_supply_time_area6_2.Checked.ToString)
        dataList.Add(_dataform.cb_supply_time_area7_2.Checked.ToString)
        dataList.Add(_dataform.cb_supply_time_area8_2.Checked.ToString)
        dataList.Add(_dataform.cb_supply_time_area9_2.Checked.ToString)
        dataList.Add(_dataform.cb_supply_time_area10_2.Checked.ToString)
        dataList.Add(_dataform.cb_supply_time_area11_2.Checked.ToString)
        dataList.Add(_dataform.cb_supply_time_area12_2.Checked.ToString)
        dataList.Add(_dataform.cb_supply_time_area13_2.Checked.ToString)
        dataList.Add(_dataform.cb_supply_time_area14_2.Checked.ToString)
        dataList.Add(_dataform.cb_supply_time_area15_2.Checked.ToString)
        dataList.Add(_dataform.cb_supply_time_area16_2.Checked.ToString)
        dataList.Add(_dataform.cb_supply_time_area17_2.Checked.ToString)
        dataList.Add(_dataform.cb_supply_time_area18_2.Checked.ToString)
        dataList.Add(_dataform.cb_supply_time_area19_2.Checked.ToString)
        dataList.Add(_dataform.cb_supply_time_area20_2.Checked.ToString)

        dataList.Add(_dataform.label_supply_Amount1_2.Text)
        dataList.Add(_dataform.label_supply_Amount2_2.Text)
        dataList.Add(_dataform.label_supply_Amount3_2.Text)
        dataList.Add(_dataform.label_supply_Amount4_2.Text)
        dataList.Add(_dataform.label_supply_Amount5_2.Text)
        dataList.Add(_dataform.label_supply_Amount6_2.Text)
        dataList.Add(_dataform.label_supply_Amount7_2.Text)
        dataList.Add(_dataform.label_supply_Amount8_2.Text)
        dataList.Add(_dataform.label_supply_Amount9_2.Text)
        dataList.Add(_dataform.label_supply_Amount10_2.Text)
        dataList.Add(_dataform.label_supply_Amount11_2.Text)
        dataList.Add(_dataform.label_supply_Amount12_2.Text)
        dataList.Add(_dataform.label_supply_Amount13_2.Text)
        dataList.Add(_dataform.label_supply_Amount14_2.Text)
        dataList.Add(_dataform.label_supply_Amount15_2.Text)
        dataList.Add(_dataform.label_supply_Amount16_2.Text)
        dataList.Add(_dataform.label_supply_Amount17_2.Text)
        dataList.Add(_dataform.label_supply_Amount18_2.Text)
        dataList.Add(_dataform.label_supply_Amount19_2.Text)
        dataList.Add(_dataform.label_supply_Amount20_2.Text)
        dataList.Add(_dataform.cb_onlyWater_1_2.Checked)
        dataList.Add(_dataform.cb_onlyWater_2_2.Checked)
        dataList.Add(_dataform.cb_onlyWater_3_2.Checked)
        dataList.Add(_dataform.cb_onlyWater_4_2.Checked)
        dataList.Add(_dataform.cb_onlyWater_5_2.Checked)
        dataList.Add(_dataform.cb_onlyWater_6_2.Checked)
        dataList.Add(_dataform.cb_onlyWater_7_2.Checked)
        dataList.Add(_dataform.cb_onlyWater_8_2.Checked)
        dataList.Add(_dataform.cb_onlyWater_9_2.Checked)
        dataList.Add(_dataform.cb_onlyWater_10_2.Checked)
        dataList.Add(_dataform.cb_onlyWater_11_2.Checked)
        dataList.Add(_dataform.cb_onlyWater_12_2.Checked)
        dataList.Add(_dataform.cb_onlyWater_13_2.Checked)
        dataList.Add(_dataform.cb_onlyWater_14_2.Checked)
        dataList.Add(_dataform.cb_onlyWater_15_2.Checked)
        dataList.Add(_dataform.cb_onlyWater_16_2.Checked)
        dataList.Add(_dataform.cb_onlyWater_17_2.Checked)
        dataList.Add(_dataform.cb_onlyWater_18_2.Checked)
        dataList.Add(_dataform.cb_onlyWater_19_2.Checked)
        dataList.Add(_dataform.cb_onlyWater_20_2.Checked)





        Funtion_FileIO.File_Save(Main, "Set_Time1.ini", dataList)

        dataList.Clear()

    End Sub

    Public Sub SameSetTime1Area(ByVal form As Set_Control_Time)   ' 데이터 동일하게 사용 
        form.cb_supply_area1_2.Checked = form.cb_supply_area1.Checked
        form.cb_supply_area2_2.Checked = form.cb_supply_area2.Checked
        form.cb_supply_area3_2.Checked = form.cb_supply_area3.Checked
        form.cb_supply_area4_2.Checked = form.cb_supply_area4.Checked
        form.cb_supply_area5_2.Checked = form.cb_supply_area5.Checked
        form.cb_supply_area6_2.Checked = form.cb_supply_area6.Checked
        form.cb_supply_area7_2.Checked = form.cb_supply_area7.Checked
        form.cb_supply_area8_2.Checked = form.cb_supply_area8.Checked
        form.cb_supply_area9_2.Checked = form.cb_supply_area9.Checked
        form.cb_supply_area10_2.Checked = form.cb_supply_area10.Checked
        form.cb_supply_area11_2.Checked = form.cb_supply_area11.Checked
        form.cb_supply_area12_2.Checked = form.cb_supply_area12.Checked

        form.cb_supply_AmountControl_2.Checked = form.cb_supply_AmountControl.Checked

        Set_Time2_Setting.dataSave(form)
    End Sub



    Private Sub SetTime1_LocalCheckBoxValueSetting()

        '시간제어 공급시간지정
        MODULE1.cb_Set_Time_Supply_Area(0) = _dataform.cb_supply_area1.Checked '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(1) = _dataform.cb_supply_area2.Checked '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(2) = _dataform.cb_supply_area3.Checked '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(3) = _dataform.cb_supply_area4.Checked '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(4) = _dataform.cb_supply_area5.Checked '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(5) = _dataform.cb_supply_area6.Checked '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(6) = _dataform.cb_supply_area7.Checked '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(7) = _dataform.cb_supply_area8.Checked '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(8) = _dataform.cb_supply_area9.Checked '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(9) = _dataform.cb_supply_area10.Checked '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(10) = _dataform.cb_supply_area11.Checked '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(11) = _dataform.cb_supply_area12.Checked '공급할 구역

        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(0) = _dataform.cb_supply_time_area1.Checked
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(1) = _dataform.cb_supply_time_area2.Checked
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(2) = _dataform.cb_supply_time_area3.Checked
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(3) = _dataform.cb_supply_time_area4.Checked
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(4) = _dataform.cb_supply_time_area5.Checked
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(5) = _dataform.cb_supply_time_area6.Checked
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(6) = _dataform.cb_supply_time_area7.Checked
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(7) = _dataform.cb_supply_time_area8.Checked
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(8) = _dataform.cb_supply_time_area9.Checked
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(9) = _dataform.cb_supply_time_area10.Checked
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(10) = _dataform.cb_supply_time_area11.Checked
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(11) = _dataform.cb_supply_time_area12.Checked
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(12) = _dataform.cb_supply_time_area13.Checked
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(13) = _dataform.cb_supply_time_area14.Checked
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(14) = _dataform.cb_supply_time_area15.Checked
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(15) = _dataform.cb_supply_time_area16.Checked
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(16) = _dataform.cb_supply_time_area17.Checked
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(17) = _dataform.cb_supply_time_area18.Checked
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(18) = _dataform.cb_supply_time_area19.Checked
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(19) = _dataform.cb_supply_time_area20.Checked
    
        MODULE1.cb_Set_Time_Supply_SupplySettingCheck = _dataform.cb_supply_AmountControl.Checked

        MODULE1.cb_Set_time_onlyWater(0) = _dataform.cb_onlyWater_1.Checked
        MODULE1.cb_Set_time_onlyWater(1) = _dataform.cb_onlyWater_2.Checked
        MODULE1.cb_Set_time_onlyWater(2) = _dataform.cb_onlyWater_3.Checked
        MODULE1.cb_Set_time_onlyWater(3) = _dataform.cb_onlyWater_4.Checked
        MODULE1.cb_Set_time_onlyWater(4) = _dataform.cb_onlyWater_5.Checked
        MODULE1.cb_Set_time_onlyWater(5) = _dataform.cb_onlyWater_6.Checked
        MODULE1.cb_Set_time_onlyWater(6) = _dataform.cb_onlyWater_7.Checked
        MODULE1.cb_Set_time_onlyWater(7) = _dataform.cb_onlyWater_8.Checked
        MODULE1.cb_Set_time_onlyWater(8) = _dataform.cb_onlyWater_9.Checked
        MODULE1.cb_Set_time_onlyWater(9) = _dataform.cb_onlyWater_10.Checked
        MODULE1.cb_Set_time_onlyWater(10) = _dataform.cb_onlyWater_11.Checked
        MODULE1.cb_Set_time_onlyWater(11) = _dataform.cb_onlyWater_12.Checked
        MODULE1.cb_Set_time_onlyWater(12) = _dataform.cb_onlyWater_13.Checked
        MODULE1.cb_Set_time_onlyWater(13) = _dataform.cb_onlyWater_14.Checked
        MODULE1.cb_Set_time_onlyWater(14) = _dataform.cb_onlyWater_15.Checked
        MODULE1.cb_Set_time_onlyWater(15) = _dataform.cb_onlyWater_16.Checked
        MODULE1.cb_Set_time_onlyWater(16) = _dataform.cb_onlyWater_17.Checked
        MODULE1.cb_Set_time_onlyWater(17) = _dataform.cb_onlyWater_18.Checked
        MODULE1.cb_Set_time_onlyWater(18) = _dataform.cb_onlyWater_19.Checked
        MODULE1.cb_Set_time_onlyWater(19) = _dataform.cb_onlyWater_20.Checked


        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(0) = _dataform.cb_supply_time_area1_2.Checked
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(1) = _dataform.cb_supply_time_area2_2.Checked
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(2) = _dataform.cb_supply_time_area3_2.Checked
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(3) = _dataform.cb_supply_time_area4_2.Checked
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(4) = _dataform.cb_supply_time_area5_2.Checked
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(5) = _dataform.cb_supply_time_area6_2.Checked
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(6) = _dataform.cb_supply_time_area7_2.Checked
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(7) = _dataform.cb_supply_time_area8_2.Checked
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(8) = _dataform.cb_supply_time_area9_2.Checked
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(9) = _dataform.cb_supply_time_area10_2.Checked
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(10) = _dataform.cb_supply_time_area11_2.Checked
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(11) = _dataform.cb_supply_time_area12_2.Checked
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(12) = _dataform.cb_supply_time_area13_2.Checked
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(13) = _dataform.cb_supply_time_area14_2.Checked
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(14) = _dataform.cb_supply_time_area15_2.Checked
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(15) = _dataform.cb_supply_time_area16_2.Checked
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(16) = _dataform.cb_supply_time_area17_2.Checked
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(17) = _dataform.cb_supply_time_area18_2.Checked
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(18) = _dataform.cb_supply_time_area19_2.Checked
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(19) = _dataform.cb_supply_time_area20_2.Checked


        MODULE1.cb_Set_time_onlyWater_2(0) = _dataform.cb_onlyWater_1_2.Checked
        MODULE1.cb_Set_time_onlyWater_2(1) = _dataform.cb_onlyWater_2_2.Checked
        MODULE1.cb_Set_time_onlyWater_2(2) = _dataform.cb_onlyWater_3_2.Checked
        MODULE1.cb_Set_time_onlyWater_2(3) = _dataform.cb_onlyWater_4_2.Checked
        MODULE1.cb_Set_time_onlyWater_2(4) = _dataform.cb_onlyWater_5_2.Checked
        MODULE1.cb_Set_time_onlyWater_2(5) = _dataform.cb_onlyWater_6_2.Checked
        MODULE1.cb_Set_time_onlyWater_2(6) = _dataform.cb_onlyWater_7_2.Checked
        MODULE1.cb_Set_time_onlyWater_2(7) = _dataform.cb_onlyWater_8_2.Checked
        MODULE1.cb_Set_time_onlyWater_2(8) = _dataform.cb_onlyWater_9_2.Checked
        MODULE1.cb_Set_time_onlyWater_2(9) = _dataform.cb_onlyWater_10_2.Checked
        MODULE1.cb_Set_time_onlyWater_2(10) = _dataform.cb_onlyWater_11_2.Checked
        MODULE1.cb_Set_time_onlyWater_2(11) = _dataform.cb_onlyWater_12_2.Checked
        MODULE1.cb_Set_time_onlyWater_2(12) = _dataform.cb_onlyWater_13_2.Checked
        MODULE1.cb_Set_time_onlyWater_2(13) = _dataform.cb_onlyWater_14_2.Checked
        MODULE1.cb_Set_time_onlyWater_2(14) = _dataform.cb_onlyWater_15_2.Checked
        MODULE1.cb_Set_time_onlyWater_2(15) = _dataform.cb_onlyWater_16_2.Checked
        MODULE1.cb_Set_time_onlyWater_2(16) = _dataform.cb_onlyWater_17_2.Checked
        MODULE1.cb_Set_time_onlyWater_2(17) = _dataform.cb_onlyWater_18_2.Checked
        MODULE1.cb_Set_time_onlyWater_2(18) = _dataform.cb_onlyWater_19_2.Checked
        MODULE1.cb_Set_time_onlyWater_2(19) = _dataform.cb_onlyWater_20_2.Checked



    End Sub

    Private Sub SetTime1_LocalLabelValueSetting()

        MODULE1.label_Set_Time_SupplyTime_TimeSetting(0) = Convert.ToInt32(_dataform.label_supply_stime1.Text.Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(1) = Convert.ToInt32(_dataform.label_supply_stime2.Text.Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(2) = Convert.ToInt32(_dataform.label_supply_stime3.Text.Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(3) = Convert.ToInt32(_dataform.label_supply_stime4.Text.Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(4) = Convert.ToInt32(_dataform.label_supply_stime5.Text.Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(5) = Convert.ToInt32(_dataform.label_supply_stime6.Text.Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(6) = Convert.ToInt32(_dataform.label_supply_stime7.Text.Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(7) = Convert.ToInt32(_dataform.label_supply_stime8.Text.Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(8) = Convert.ToInt32(_dataform.label_supply_stime9.Text.Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(9) = Convert.ToInt32(_dataform.label_supply_stime10.Text.Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(10) = Convert.ToInt32(_dataform.label_supply_stime11.Text.Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(11) = Convert.ToInt32(_dataform.label_supply_stime12.Text.Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(12) = Convert.ToInt32(_dataform.label_supply_stime13.Text.Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(13) = Convert.ToInt32(_dataform.label_supply_stime14.Text.Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(14) = Convert.ToInt32(_dataform.label_supply_stime15.Text.Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(15) = Convert.ToInt32(_dataform.label_supply_stime16.Text.Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(16) = Convert.ToInt32(_dataform.label_supply_stime17.Text.Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(17) = Convert.ToInt32(_dataform.label_supply_stime18.Text.Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(18) = Convert.ToInt32(_dataform.label_supply_stime19.Text.Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(19) = Convert.ToInt32(_dataform.label_supply_stime20.Text.Replace(":", ""))




        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(0) = Convert.ToInt32(_dataform.label_supply_Amount1.Text)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(1) = Convert.ToInt32(_dataform.label_supply_Amount2.Text)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(2) = Convert.ToInt32(_dataform.label_supply_Amount3.Text)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(3) = Convert.ToInt32(_dataform.label_supply_Amount4.Text)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(4) = Convert.ToInt32(_dataform.label_supply_Amount5.Text)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(5) = Convert.ToInt32(_dataform.label_supply_Amount6.Text)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(6) = Convert.ToInt32(_dataform.label_supply_Amount7.Text)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(7) = Convert.ToInt32(_dataform.label_supply_Amount8.Text)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(8) = Convert.ToInt32(_dataform.label_supply_Amount9.Text)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(9) = Convert.ToInt32(_dataform.label_supply_Amount10.Text)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(10) = Convert.ToInt32(_dataform.label_supply_Amount11.Text)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(11) = Convert.ToInt32(_dataform.label_supply_Amount12.Text)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(12) = Convert.ToInt32(_dataform.label_supply_Amount13.Text)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(13) = Convert.ToInt32(_dataform.label_supply_Amount14.Text)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(14) = Convert.ToInt32(_dataform.label_supply_Amount15.Text)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(15) = Convert.ToInt32(_dataform.label_supply_Amount16.Text)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(16) = Convert.ToInt32(_dataform.label_supply_Amount17.Text)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(17) = Convert.ToInt32(_dataform.label_supply_Amount18.Text)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(18) = Convert.ToInt32(_dataform.label_supply_Amount19.Text)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(19) = Convert.ToInt32(_dataform.label_supply_Amount20.Text)

        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(0) = Convert.ToInt32(_dataform.label_supply_Amount1_2.Text)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(1) = Convert.ToInt32(_dataform.label_supply_Amount2_2.Text)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(2) = Convert.ToInt32(_dataform.label_supply_Amount3_2.Text)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(3) = Convert.ToInt32(_dataform.label_supply_Amount4_2.Text)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(4) = Convert.ToInt32(_dataform.label_supply_Amount5_2.Text)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(5) = Convert.ToInt32(_dataform.label_supply_Amount6_2.Text)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(6) = Convert.ToInt32(_dataform.label_supply_Amount7_2.Text)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(7) = Convert.ToInt32(_dataform.label_supply_Amount8_2.Text)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(8) = Convert.ToInt32(_dataform.label_supply_Amount9_2.Text)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(9) = Convert.ToInt32(_dataform.label_supply_Amount10_2.Text)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(10) = Convert.ToInt32(_dataform.label_supply_Amount11_2.Text)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(11) = Convert.ToInt32(_dataform.label_supply_Amount12_2.Text)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(12) = Convert.ToInt32(_dataform.label_supply_Amount13_2.Text)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(13) = Convert.ToInt32(_dataform.label_supply_Amount14_2.Text)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(14) = Convert.ToInt32(_dataform.label_supply_Amount15_2.Text)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(15) = Convert.ToInt32(_dataform.label_supply_Amount16_2.Text)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(16) = Convert.ToInt32(_dataform.label_supply_Amount17_2.Text)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(17) = Convert.ToInt32(_dataform.label_supply_Amount18_2.Text)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(18) = Convert.ToInt32(_dataform.label_supply_Amount19_2.Text)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(19) = Convert.ToInt32(_dataform.label_supply_Amount20_2.Text)



    End Sub


End Module
