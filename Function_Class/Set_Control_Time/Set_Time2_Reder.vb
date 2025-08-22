Public Module Set_Time2_Reder
    Dim dataPointList As Dictionary(Of String, Integer) = New Dictionary(Of String, Integer)
    Dim dataList() As String
    Dim _dataform As Set_Control_Time



    Sub Set_Time2_Reder_Init()





        dataPointList.Add("cb_supply_area1_2", 0)
        dataPointList.Add("cb_supply_area2_2", 1)
        dataPointList.Add("cb_supply_area3_2", 2)
        dataPointList.Add("cb_supply_area4_2", 3)
        dataPointList.Add("cb_supply_area5_2", 4)
        dataPointList.Add("cb_supply_area6_2", 5)
        dataPointList.Add("cb_supply_area7_2", 6)
        dataPointList.Add("cb_supply_area8_2", 7)
        dataPointList.Add("cb_supply_area9_2", 8)
        dataPointList.Add("cb_supply_area10_2", 9)
        dataPointList.Add("cb_supply_area11_2", 10)
        dataPointList.Add("cb_supply_area12_2", 11)

        dataPointList.Add("cb_supply_AmountControl_2", 12)

        dataPointList.Add("label_supply_Start_Time", 13)
        dataPointList.Add("label_supply_End_Time", 14)
   

        dataPointList.Add("label_supply_Time", 15)
        dataPointList.Add("cb_SupplyCheck_A", 16)
        dataPointList.Add("label_supply_Meter_A", 17)
        dataPointList.Add("cb_onlyWater_A", 18)
        dataPointList.Add("cb_SupplyCheck_B", 19)
        dataPointList.Add("label_supply_Meter_B", 20)
        dataPointList.Add("cb_onlyWater_B", 21)
        dataPointList.Add("lb_sunrize_time", 22)
        dataPointList.Add("cb_sunrize_check", 23)
        dataPointList.Add("lb_sunset_time", 24)
        dataPointList.Add("cb_sunset_check", 25)
        dataPointList.Add("cb_sunrize_BA", 26)
        dataPointList.Add("cb_sunset_BA", 27)
        dataPointList.Add("label_supply_Start_Time_old", 28)
        dataPointList.Add("label_supply_End_Time_old", 29)






    End Sub


    Sub DataLoad(ByVal form As Set_Control_Time, ByVal path As String)

        _dataform = form
        Dim data As String = Funtion_FileIO.File_Load(Main, path)
        If data = "" Then
            loadError = loadError & ",t2"
            Return
        End If
        dataList = data.Split(",")
        '

        Try

            Set_Time2_Reder_Init()

            SetTime2_LocalCheckBoxValueLoad()

            SetTime2_LocalLabelValueLoad()

            _dataform.cb_supply_area1_2.Checked = EtcFuntion.String_Check(DataValue("cb_supply_area1_2"), NullCheckList.checkBox)
            _dataform.cb_supply_area2_2.Checked = EtcFuntion.String_Check(DataValue("cb_supply_area2_2"), NullCheckList.checkBox)
            _dataform.cb_supply_area3_2.Checked = EtcFuntion.String_Check(DataValue("cb_supply_area3_2"), NullCheckList.checkBox)
            _dataform.cb_supply_area4_2.Checked = EtcFuntion.String_Check(DataValue("cb_supply_area4_2"), NullCheckList.checkBox)
            _dataform.cb_supply_area5_2.Checked = EtcFuntion.String_Check(DataValue("cb_supply_area5_2"), NullCheckList.checkBox)
            _dataform.cb_supply_area6_2.Checked = EtcFuntion.String_Check(DataValue("cb_supply_area6_2"), NullCheckList.checkBox)
            _dataform.cb_supply_area7_2.Checked = EtcFuntion.String_Check(DataValue("cb_supply_area7_2"), NullCheckList.checkBox)
            _dataform.cb_supply_area8_2.Checked = EtcFuntion.String_Check(DataValue("cb_supply_area8_2"), NullCheckList.checkBox)
            _dataform.cb_supply_area9_2.Checked = EtcFuntion.String_Check(DataValue("cb_supply_area9_2"), NullCheckList.checkBox)
            _dataform.cb_supply_area10_2.Checked = EtcFuntion.String_Check(DataValue("cb_supply_area10_2"), NullCheckList.checkBox)
            _dataform.cb_supply_area11_2.Checked = EtcFuntion.String_Check(DataValue("cb_supply_area11_2"), NullCheckList.checkBox)
            _dataform.cb_supply_area12_2.Checked = EtcFuntion.String_Check(DataValue("cb_supply_area12_2"), NullCheckList.checkBox)
            _dataform.cb_supply_AmountControl_2.Checked = EtcFuntion.String_Check(DataValue("cb_supply_AmountControl_2"), NullCheckList.checkBox)
            '_dataform.cb_sunrize_BA.Checked = EtcFuntion.String_Check(DataValue("cb_sunrize"), NullCheckList.checkBox)
            '_dataform.cb_sunset_BA.Checked = EtcFuntion.String_Check(DataValue("cb_sunset"), NullCheckList.checkBox)
            _dataform.label_supply_Time.Text = EtcFuntion.String_Check(DataValue("label_supply_Time"), NullCheckList.intValue)
            _dataform.cb_SupplyCheck_A.Checked = EtcFuntion.String_Check(DataValue("cb_SupplyCheck_A"), NullCheckList.checkBox)
            _dataform.label_supply_Meter_A.Text = EtcFuntion.String_Check(DataValue("label_supply_Meter_A"), NullCheckList.intValue)
            _dataform.cb_onlyWater_A.Checked = EtcFuntion.String_Check(DataValue("cb_onlyWater_A"), NullCheckList.checkBox)
            _dataform.cb_SupplyCheck_B.Checked = EtcFuntion.String_Check(DataValue("cb_SupplyCheck_B"), NullCheckList.checkBox)
            _dataform.label_supply_Meter_B.Text = EtcFuntion.String_Check(DataValue("label_supply_Meter_B"), NullCheckList.intValue)
            _dataform.cb_onlyWater_B.Checked = EtcFuntion.String_Check(DataValue("cb_onlyWater_B"), NullCheckList.checkBox)
            _dataform.lb_sunrize_time.Text = EtcFuntion.String_Check(DataValue("lb_sunrize_time"), NullCheckList.intValue)
            _dataform.cb_sunrize_check.Checked = EtcFuntion.String_Check(DataValue("cb_sunrize_check"), NullCheckList.checkBox)
            _dataform.lb_sunset_time.Text = EtcFuntion.String_Check(DataValue("lb_sunset_time"), NullCheckList.intValue)
            _dataform.cb_sunset_check.Checked = EtcFuntion.String_Check(DataValue("cb_sunset_check"), NullCheckList.checkBox)
            _dataform.cb_sunrize_BA.Checked = EtcFuntion.String_Check(DataValue("cb_sunrize_BA"), NullCheckList.checkBox)
            _dataform.cb_sunset_BA.Checked = EtcFuntion.String_Check(DataValue("cb_sunset_BA"), NullCheckList.checkBox)
            MODULE1.label_Set_Time_SupplyMeter_StartTime_old = EtcFuntion.String_Check(DataValue("label_supply_Start_Time_old"), NullCheckList.text)
            MODULE1.label_Set_Time_SupplyMeter_EndTime_old = EtcFuntion.String_Check(DataValue("label_supply_End_Time_old"), NullCheckList.text)

            If _dataform.cb_sunrize_check.Checked = True Then
                _dataform.label_supply_Start_Time.Text = sunCalc(Global_value.Set_Control_Time_Form.label_Sunrise_D_4.Text, label_Set_Time_SupplyMeter_sunrize.ToString, Global_value.Set_Control_Time_Form.cb_sunrize_BA.Checked)
                _dataform.label_supply_Start_Time.Enabled = False
            Else
                _dataform.label_supply_Start_Time.Text = EtcFuntion.String_Check(DataValue("label_supply_Start_Time"), NullCheckList.text)
            End If

            If _dataform.cb_sunset_check.Checked = True Then
                _dataform.label_supply_End_Time.Text = sunCalc(Global_value.Set_Control_Time_Form.label_Sunset_D_4.Text, label_Set_Time_SupplyMeter_sunset.ToString, Global_value.Set_Control_Time_Form.cb_sunset_BA.Checked)
                _dataform.label_supply_End_Time.Enabled = False
            Else
                _dataform.label_supply_End_Time.Text = EtcFuntion.String_Check(DataValue("label_supply_End_Time"), NullCheckList.text)
            End If

            _dataform.label_supply_Meter_A.Enabled = _dataform.cb_supply_AmountControl_2.Checked
            _dataform.label_supply_Meter_B.Enabled = _dataform.cb_supply_AmountControl_2.Checked
            '     textTset8 = _dataform.cb_supply_AmountControl.Checked.ToString + "/" + _dataform.cb_supply_AmountControl_2.Checked.ToString
        Catch ex As Exception
            loadError = loadError & ",t2"
        End Try
        


     




    End Sub

    Private Sub SetTime2_LocalCheckBoxValueLoad()

        '시간제어 공급시간지정
        'MODULE1.cb_Set_Time_SupplyMeter_Area(0) = EtcFuntion.String_Check(DataValue("cb_supply_area1_2"), NullCheckList.checkBox)
        'MODULE1.cb_Set_Time_SupplyMeter_Area(1) = EtcFuntion.String_Check(DataValue("cb_supply_area2_2"), NullCheckList.checkBox)
        'MODULE1.cb_Set_Time_SupplyMeter_Area(2) = EtcFuntion.String_Check(DataValue("cb_supply_area3_2"), NullCheckList.checkBox)
        'MODULE1.cb_Set_Time_SupplyMeter_Area(3) = EtcFuntion.String_Check(DataValue("cb_supply_area4_2"), NullCheckList.checkBox)
        'MODULE1.cb_Set_Time_SupplyMeter_Area(4) = EtcFuntion.String_Check(DataValue("cb_supply_area5_2"), NullCheckList.checkBox)
        'MODULE1.cb_Set_Time_SupplyMeter_Area(5) = EtcFuntion.String_Check(DataValue("cb_supply_area6_2"), NullCheckList.checkBox)
        'MODULE1.cb_Set_Time_SupplyMeter_Area(6) = EtcFuntion.String_Check(DataValue("cb_supply_area7_2"), NullCheckList.checkBox)
        'MODULE1.cb_Set_Time_SupplyMeter_Area(7) = EtcFuntion.String_Check(DataValue("cb_supply_area8_2"), NullCheckList.checkBox)
        'MODULE1.cb_Set_Time_SupplyMeter_Area(8) = EtcFuntion.String_Check(DataValue("cb_supply_area9_2"), NullCheckList.checkBox)
        'MODULE1.cb_Set_Time_SupplyMeter_Area(9) = EtcFuntion.String_Check(DataValue("cb_supply_area10_2"), NullCheckList.checkBox)
        'MODULE1.cb_Set_Time_SupplyMeter_Area(10) = EtcFuntion.String_Check(DataValue("cb_supply_area11_2"), NullCheckList.checkBox)
        'MODULE1.cb_Set_Time_SupplyMeter_Area(11) = EtcFuntion.String_Check(DataValue("cb_supply_area12_2"), NullCheckList.checkBox)



        'MODULE1.cb_Set_Time_SupplyMeter_SupplySettingCheck = EtcFuntion.String_Check(DataValue("cb_supply_AmountControl_2"), NullCheckList.checkBox)


    End Sub

    Private Sub SetTime2_LocalLabelValueLoad()



    

        MODULE1.label_Set_Time_SupplyMeter_SupplyTime = EtcFuntion.String_Check(DataValue("label_supply_Time"), NullCheckList.intValue)
        MODULE1.cb_set_Time_SupplyMeter_Supply_A = EtcFuntion.String_Check(DataValue("cb_SupplyCheck_A"), NullCheckList.checkBox)
        MODULE1.label_Set_Time_SupplyMeter_SupplyAmount_A = EtcFuntion.String_Check(DataValue("label_supply_Meter_A"), NullCheckList.intValue)
        MODULE1.cb_set_Time_SupplyMeter_water_A = EtcFuntion.String_Check(DataValue("cb_onlyWater_A"), NullCheckList.checkBox)
        MODULE1.cb_set_Time_SupplyMeter_Supply_B = EtcFuntion.String_Check(DataValue("cb_SupplyCheck_B"), NullCheckList.checkBox)

        MODULE1.label_Set_Time_SupplyMeter_SupplyAmount_B = EtcFuntion.String_Check(DataValue("label_supply_Meter_B"), NullCheckList.intValue)

        MODULE1.cb_set_Time_SupplyMeter_water_B = EtcFuntion.String_Check(DataValue("cb_onlyWater_B"), NullCheckList.checkBox)

        MODULE1.label_Set_Time_SupplyMeter_sunrize = EtcFuntion.String_Check(DataValue("lb_sunrize_time"), NullCheckList.intValue)

        MODULE1.cb_Set_Time_SupplyMeter_sunrize = EtcFuntion.String_Check(DataValue("cb_sunrize_check"), NullCheckList.checkBox)

        MODULE1.label_Set_Time_SupplyMeter_sunset = EtcFuntion.String_Check(DataValue("lb_sunset_time"), NullCheckList.intValue)

        MODULE1.cb_Set_Time_SupplyMeter_sunset = EtcFuntion.String_Check(DataValue("cb_sunset_check"), NullCheckList.checkBox)

        MODULE1.cb_Set_Time_SupplyMeter_sunrize_BA = EtcFuntion.String_Check(DataValue("cb_sunrize_BA"), NullCheckList.checkBox)

        MODULE1.cb_Set_Time_SupplyMeter_sunset_BA = EtcFuntion.String_Check(DataValue("cb_sunset_BA"), NullCheckList.checkBox)

        'MODULE1.label_Set_Time_SupplyMeter_SupplyAmount_B = EtcFuntion.String_Check(DataValue("label_supply_Meter_B"), NullCheckList.intValue)


        Global_value.Set_Control_Time_Form.lb_sunrize_calc.Text = sunCalc(Global_value.Set_Control_Time_Form.label_Sunrise_D_4.Text, label_Set_Time_SupplyMeter_sunrize.ToString, Global_value.Set_Control_Time_Form.cb_sunrize_BA.Checked)

        Global_value.Set_Control_Time_Form.lb_sunset_calc.Text = sunCalc(Global_value.Set_Control_Time_Form.label_Sunset_D_4.Text, label_Set_Time_SupplyMeter_sunset.ToString, Global_value.Set_Control_Time_Form.cb_sunset_BA.Checked)



        ' MODULE1.label_Set_Time_SupplyMeter_StartTime = Convert.ToInt32(EtcFuntion.String_Check(DataValue("label_supply_Start_Time"), NullCheckList.text).ToString.Replace(":", ""))
        'MODULE1.label_Set_Time_SupplyMeter_EndTime = Convert.ToInt32(EtcFuntion.String_Check(DataValue("label_supply_End_Time"), NullCheckList.text).ToString.Replace(":", ""))

        If MODULE1.cb_Set_Time_SupplyMeter_sunrize = True Then
            MODULE1.label_Set_Time_SupplyMeter_StartTime = sunCalc(Global_value.Set_Control_Time_Form.label_Sunrise_D_4.Text, label_Set_Time_SupplyMeter_sunrize.ToString, Global_value.Set_Control_Time_Form.cb_sunrize_BA.Checked).ToString.Replace(":", "")
        Else
            MODULE1.label_Set_Time_SupplyMeter_StartTime = Convert.ToInt32(EtcFuntion.String_Check(DataValue("label_supply_Start_Time"), NullCheckList.text).ToString.Replace(":", ""))
        End If

        If MODULE1.cb_Set_Time_SupplyMeter_sunset = True Then
            MODULE1.label_Set_Time_SupplyMeter_EndTime = sunCalc(Global_value.Set_Control_Time_Form.label_Sunset_D_4.Text, label_Set_Time_SupplyMeter_sunset.ToString, Global_value.Set_Control_Time_Form.cb_sunset_BA.Checked).ToString.Replace(":", "")
        Else
            MODULE1.label_Set_Time_SupplyMeter_EndTime = Convert.ToInt32(EtcFuntion.String_Check(DataValue("label_supply_End_Time"), NullCheckList.text).ToString.Replace(":", ""))
        End If


    End Sub

    Function DataValue(ByVal key As String) As String

        If dataList.Length - 2 >= dataPointList(key) Then
            Return dataList(dataPointList(key))
        End If
        Return ""
    End Function
End Module
