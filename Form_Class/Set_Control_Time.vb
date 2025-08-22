Public Class Set_Control_Time





















    Private Sub btn_saveTime2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Save.Click


        If S0ST_BT1 = 0 Then    '공급중
            INPUT_END()
            Set_Time1_Setting.SameSetTime1Area(Me)
            Set_Time1_Setting.dataSave(Me)

            SaveEvent()
            SettingData_Save()
            If radio_SetCom(0) = 1 Then
                Set_Time1_Event.DataSave(Global_value.Set_Control_Time_Form, "#SR")
            End If
        Else
            SaveErrorEvent()
        End If


    End Sub

    Private Sub btn_back6_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Back.Click
        INPUT_END()
        PageMove(PageView.ControlMode)
        If radio_SetCom(0) = 1 Then
            Page_Event.DataSave(PageView.ControlMode)
        End If
    End Sub

#Region "글자 포커스 플래쉬 기능"
    Sub Timer_Setting()
        Timer_Stop()
        SmartTimer1.Stop()
        SmartTimer1.Interval = 500
        SmartTimer1.Start()

    End Sub

    Private Sub SmartTimer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SmartTimer1.Tick
        Timer_Funtion(SmartTimer1)
    End Sub
#End Region
    Sub INPUT_END()
        DataResult_Send()
        SmartTimer1.Stop()
    End Sub





#Region "공급시간지정 세부설정1 1~ 9"



#End Region













#Region "공급시간지정 세부설정 2 1지역"


    Private Sub cb_supply_stime1_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_stime1.Click
        INPUT_DATA_Setting(label_supply_stime1, LabelType.Time, "", "", 99)
        Timer_Setting()
    End Sub


    Private Sub cb_supply_stime2_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_stime2.Click
        INPUT_DATA_Setting(label_supply_stime2, LabelType.Time, "", "", 99)
        Timer_Setting()
    End Sub

    Private Sub cb_supply_stime3_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_stime3.Click
        INPUT_DATA_Setting(label_supply_stime3, LabelType.Time, "", "", 99)
        Timer_Setting()
    End Sub

    Private Sub cb_supply_stime4_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_stime4.Click
        INPUT_DATA_Setting(label_supply_stime4, LabelType.Time, "", "", 99)
        Timer_Setting()
    End Sub

    Private Sub cb_supply_stime5_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_stime5.Click
        INPUT_DATA_Setting(label_supply_stime5, LabelType.Time, "", "", 99)
        Timer_Setting()
    End Sub

    Private Sub cb_supply_stime6_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_stime6.Click
        INPUT_DATA_Setting(label_supply_stime6, LabelType.Time, "", "", 99)
        Timer_Setting()
    End Sub

    Private Sub cb_supply_stime7_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_stime7.Click
        INPUT_DATA_Setting(label_supply_stime7, LabelType.Time, "", "", 99)
        Timer_Setting()
    End Sub

    Private Sub cb_supply_stime8_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_stime8.Click
        INPUT_DATA_Setting(label_supply_stime8, LabelType.Time, "", "", 99)
        Timer_Setting()
    End Sub

    Private Sub cb_supply_stime9_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_stime9.Click
        INPUT_DATA_Setting(label_supply_stime9, LabelType.Time, "", "", 99)
        Timer_Setting()
    End Sub

    Private Sub cb_supply_stime10_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_stime10.Click
        INPUT_DATA_Setting(label_supply_stime10, LabelType.Time, "", "", 99)
        Timer_Setting()
    End Sub

    Private Sub cb_supply_stime11_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_stime11.Click
        INPUT_DATA_Setting(label_supply_stime11, LabelType.Time, "", "", 99)
        Timer_Setting()
    End Sub

    Private Sub cb_supply_stime12_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_stime12.Click
        INPUT_DATA_Setting(label_supply_stime12, LabelType.Time, "", "", 99)
        Timer_Setting()
    End Sub

    Private Sub cb_supply_stime13_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_stime13.Click
        INPUT_DATA_Setting(label_supply_stime13, LabelType.Time, "", "", 99)
        Timer_Setting()
    End Sub

    Private Sub cb_supply_stime14_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_stime14.Click
        INPUT_DATA_Setting(label_supply_stime14, LabelType.Time, "", "", 99)
        Timer_Setting()
    End Sub

    Private Sub cb_supply_stime15_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_stime15.Click
        INPUT_DATA_Setting(label_supply_stime15, LabelType.Time, "", "", 99)
        Timer_Setting()
    End Sub

    Private Sub cb_supply_stime16_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_stime16.Click
        INPUT_DATA_Setting(label_supply_stime16, LabelType.Time, "", "", 99)
        Timer_Setting()
    End Sub

    Private Sub cb_supply_stime17_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_stime17.Click
        INPUT_DATA_Setting(label_supply_stime17, LabelType.Time, "", "", 99)
        Timer_Setting()
    End Sub

    Private Sub cb_supply_stime18_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_stime18.Click
        INPUT_DATA_Setting(label_supply_stime18, LabelType.Time, "", "", 99)
        Timer_Setting()
    End Sub

    Private Sub cb_supply_stime1_3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_stime19.Click
        INPUT_DATA_Setting(label_supply_stime19, LabelType.Time, "", "", 99)
        Timer_Setting()
    End Sub

    Private Sub cb_supply_stime2_3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_stime20.Click
        INPUT_DATA_Setting(label_supply_stime20, LabelType.Time, "", "", 99)
        Timer_Setting()
    End Sub


    Private Sub cb_supply_Amount1_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_Amount1.Click
        INPUT_DATA_Setting(label_supply_Amount1, LabelType.bigInt, "30", "200", 99)
        Timer_Setting()
    End Sub

    Private Sub cb_supply_Amount2_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_Amount2.Click
        INPUT_DATA_Setting(label_supply_Amount2, LabelType.bigInt, "30", "200", 99)
        Timer_Setting()
    End Sub

    Private Sub cb_supply_Amount3_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_Amount3.Click
        INPUT_DATA_Setting(label_supply_Amount3, LabelType.bigInt, "30", "200", 99)
        Timer_Setting()
    End Sub

    Private Sub cb_supply_Amount4_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_Amount4.Click
        INPUT_DATA_Setting(label_supply_Amount4, LabelType.bigInt, "30", "200", 99)
        Timer_Setting()
    End Sub

    Private Sub cb_supply_Amount5_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_Amount5.Click
        INPUT_DATA_Setting(label_supply_Amount5, LabelType.bigInt, "30", "200", 99)
        Timer_Setting()
    End Sub

    Private Sub cb_supply_Amount6_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_Amount6.Click
        INPUT_DATA_Setting(label_supply_Amount6, LabelType.bigInt, "30", "200", 99)
        Timer_Setting()
    End Sub


    Private Sub cb_supply_Amount7_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_Amount7.Click
        INPUT_DATA_Setting(label_supply_Amount7, LabelType.bigInt, "30", "200", 99)
        Timer_Setting()
    End Sub

    Private Sub cb_supply_Amount8_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_Amount8.Click
        INPUT_DATA_Setting(label_supply_Amount8, LabelType.bigInt, "30", "200", 99)
        Timer_Setting()
    End Sub

    Private Sub cb_supply_Amount9_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_Amount9.Click
        INPUT_DATA_Setting(label_supply_Amount9, LabelType.bigInt, "30", "200", 99)
        Timer_Setting()
    End Sub

    Private Sub cb_supply_Amount10_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_Amount10.Click
        INPUT_DATA_Setting(label_supply_Amount10, LabelType.bigInt, "30", "200", 99)
        Timer_Setting()
    End Sub

    Private Sub cb_supply_Amount11_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_Amount11.Click
        INPUT_DATA_Setting(label_supply_Amount11, LabelType.bigInt, "30", "200", 99)
        Timer_Setting()
    End Sub

    Private Sub cb_supply_Amount12_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_Amount12.Click
        INPUT_DATA_Setting(label_supply_Amount12, LabelType.bigInt, "30", "200", 99)
        Timer_Setting()
    End Sub

    Private Sub cb_supply_Amount13_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_Amount13.Click
        INPUT_DATA_Setting(label_supply_Amount13, LabelType.bigInt, "30", "200", 99)
        Timer_Setting()
    End Sub

    Private Sub cb_supply_Amount14_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_Amount14.Click
        INPUT_DATA_Setting(label_supply_Amount14, LabelType.bigInt, "30", "200", 99)
        Timer_Setting()
    End Sub

    Private Sub cb_supply_Amount15_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_Amount15.Click
        INPUT_DATA_Setting(label_supply_Amount15, LabelType.bigInt, "30", "200", 99)
        Timer_Setting()
    End Sub

    Private Sub cb_supply_Amount16_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_Amount16.Click
        INPUT_DATA_Setting(label_supply_Amount16, LabelType.bigInt, "30", "200", 99)
        Timer_Setting()
    End Sub

    Private Sub cb_supply_Amount17_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_Amount17.Click
        INPUT_DATA_Setting(label_supply_Amount17, LabelType.bigInt, "30", "200", 99)
        Timer_Setting()
    End Sub

    Private Sub cb_supply_Amount18_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_Amount18.Click
        INPUT_DATA_Setting(label_supply_Amount18, LabelType.bigInt, "30", "200", 99)
        Timer_Setting()
    End Sub

    Private Sub cb_supply_Amount1_3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_Amount19.Click
        INPUT_DATA_Setting(label_supply_Amount19, LabelType.bigInt, "30", "200", 99)
        Timer_Setting()
    End Sub

    Private Sub cb_supply_Amount2_3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_Amount20.Click
        INPUT_DATA_Setting(label_supply_Amount20, LabelType.bigInt, "30", "200", 99)
        Timer_Setting()
    End Sub


#End Region

#Region "2지역"

    Private Sub label_supply_Amount1_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_Amount9_2.Click, label_supply_Amount8_2.Click, label_supply_Amount7_2.Click, label_supply_Amount6_2.Click, label_supply_Amount5_2.Click, label_supply_Amount4_2.Click, label_supply_Amount3_2.Click, label_supply_Amount20_2.Click, label_supply_Amount2_2.Click, label_supply_Amount19_2.Click, label_supply_Amount18_2.Click, label_supply_Amount17_2.Click, label_supply_Amount16_2.Click, label_supply_Amount15_2.Click, label_supply_Amount14_2.Click, label_supply_Amount13_2.Click, label_supply_Amount12_2.Click, label_supply_Amount11_2.Click, label_supply_Amount10_2.Click, label_supply_Amount1_2.Click
        Dim item As SmartX.SmartLabel = CType(sender, SmartX.SmartLabel)
        INPUT_DATA_Setting(item, LabelType.bigInt, "30", "200", 99)
        Timer_Setting()

    End Sub


#End Region





    Private Sub btn_num5_1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Up.Click
        Funtion_InputData.Value_UP()
    End Sub

    Private Sub btn_num5_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Down.Click
        Funtion_InputData.Value_Down()
    End Sub






    Private Sub btn_Back_4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Back_2.Click
        INPUT_END()
        PageMove(PageView.ControlMode)
        If radio_SetCom(0) = 1 Then
            Page_Event.DataSave(PageView.ControlMode)
        End If
    End Sub

    Private Sub btn_Save_4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Save_2.Click


        If S0ST_BT1 = 0 Then    '공급중
            INPUT_END()
            Set_Time2_Setting.SameSetTime2Area(Me)
            Set_Time2_Setting.dataSave(Me)

            SaveEvent()
            SettingData_Save()
            If radio_SetCom(0) = 1 Then
                Set_Time2_Event.DataSave(Global_value.Set_Control_Time_Form, "#SR")
            End If
        Else
            SaveErrorEvent()
        End If
    End Sub



#Region "일정간격 공급 라벨 이벤트 2"



    Private Sub label_supply_Start_Time_1_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_Start_Time.Click
        'INPUT_DATA_Setting(label_supply_Start_Time_1, LabelType.Time, "", "", 99)

        Dim label() As SmartX.SmartLabel = {label_supply_Start_Time, label_supply_End_Time}
        TimeControl_INPUT_DATA_Setting(label, 0, LabelType.timeControl)

        Timer_Setting()
    End Sub

    Private Sub label_supply_End_Time_1_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_End_Time.Click
        ' INPUT_DATA_Setting(label_supply_End_Time_1, LabelType.Time, "", "", 99)

        Dim label() As SmartX.SmartLabel = {label_supply_Start_Time, label_supply_End_Time}
        TimeControl_INPUT_DATA_Setting(label, 1, LabelType.timeControl)
        Timer_Setting()
    End Sub

    Private Sub label_supply_Time_1_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        INPUT_DATA_Setting(label_supply_Time, LabelType.int, "0", "100", 99)
        Timer_Setting()
    End Sub

    Private Sub label_supply_Stop_Time_1_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_Time.Click
        INPUT_DATA_Setting(label_supply_Time, LabelType.int, "1", "300", 99)
        Timer_Setting()
    End Sub

    Private Sub label_supply_Meter_1_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_Meter_A.Click
        INPUT_DATA_Setting(label_supply_Meter_A, LabelType.bigInt, "30", "200", 99)
        Timer_Setting()
    End Sub

  

   

    Private Sub label_supply_Meter_4_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply_Meter_B.Click
        INPUT_DATA_Setting(label_supply_Meter_B, LabelType.bigInt, "30", "200", 99)
        Timer_Setting()
    End Sub


#End Region

 

    Private Sub btn_Up_4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Up_2.Click
        Value_UP()

    End Sub

    Private Sub btn_Down_4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Down_2.Click
        Value_Down()
    End Sub

    Private Sub cb_sunrize_check_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_sunrize_check.Click
        If cb_sunrize_check.Checked = True Then
            label_Set_Time_SupplyMeter_StartTime_old = label_supply_Start_Time.Text
            label_supply_Start_Time.Text = lb_sunrize_calc.Text
            label_supply_Start_Time.Enabled = False
        ElseIf cb_sunrize_check.Checked = False Then
            label_supply_Start_Time.Text = label_Set_Time_SupplyMeter_StartTime_old.Substring(0, label_Set_Time_SupplyMeter_StartTime_old.Length - 1) + "0"
            label_supply_Start_Time.Enabled = True
        End If

        INPUT_END()
    End Sub

    Private Sub lb_sunrize_time_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lb_sunrize_time.Click
        INPUT_DATA_Setting(lb_sunrize_time, LabelType.bigInt, "0", "360", 99)
        Timer_Setting()
    End Sub

    Private Sub lb_sunset_time_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lb_sunset_time.Click
        INPUT_DATA_Setting(lb_sunset_time, LabelType.bigInt, "0", "360", 99)
        Timer_Setting()
    End Sub

    Private Sub cb_sunset_check_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_sunset_check.Click
        If cb_sunset_check.Checked = True Then
            label_Set_Time_SupplyMeter_EndTime_old = label_supply_End_Time.Text
            label_supply_End_Time.Text = lb_sunset_calc.Text
            label_supply_End_Time.Enabled = False
        ElseIf cb_sunset_check.Checked = False Then
            label_supply_End_Time.Text = label_Set_Time_SupplyMeter_EndTime_old.Substring(0, label_Set_Time_SupplyMeter_EndTime_old.Length - 1) + "0"
            label_supply_End_Time.Enabled = True
        End If

        INPUT_END()
    End Sub

    Private Sub cb_supply_AmountControl_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_supply_AmountControl.Click

        label_supply_Amount1.Enabled = cb_supply_AmountControl.Checked
        label_supply_Amount2.Enabled = cb_supply_AmountControl.Checked
        label_supply_Amount3.Enabled = cb_supply_AmountControl.Checked
        label_supply_Amount4.Enabled = cb_supply_AmountControl.Checked
        label_supply_Amount5.Enabled = cb_supply_AmountControl.Checked
        label_supply_Amount6.Enabled = cb_supply_AmountControl.Checked
        label_supply_Amount7.Enabled = cb_supply_AmountControl.Checked
        label_supply_Amount8.Enabled = cb_supply_AmountControl.Checked
        label_supply_Amount9.Enabled = cb_supply_AmountControl.Checked
        label_supply_Amount10.Enabled = cb_supply_AmountControl.Checked
        label_supply_Amount11.Enabled = cb_supply_AmountControl.Checked
        label_supply_Amount12.Enabled = cb_supply_AmountControl.Checked
        label_supply_Amount13.Enabled = cb_supply_AmountControl.Checked
        label_supply_Amount14.Enabled = cb_supply_AmountControl.Checked
        label_supply_Amount15.Enabled = cb_supply_AmountControl.Checked
        label_supply_Amount16.Enabled = cb_supply_AmountControl.Checked
        label_supply_Amount17.Enabled = cb_supply_AmountControl.Checked
        label_supply_Amount18.Enabled = cb_supply_AmountControl.Checked
        label_supply_Amount19.Enabled = cb_supply_AmountControl.Checked
        label_supply_Amount20.Enabled = cb_supply_AmountControl.Checked


        label_supply_Amount1_2.Enabled = cb_supply_AmountControl.Checked
        label_supply_Amount2_2.Enabled = cb_supply_AmountControl.Checked
        label_supply_Amount3_2.Enabled = cb_supply_AmountControl.Checked
        label_supply_Amount4_2.Enabled = cb_supply_AmountControl.Checked
        label_supply_Amount5_2.Enabled = cb_supply_AmountControl.Checked
        label_supply_Amount6_2.Enabled = cb_supply_AmountControl.Checked
        label_supply_Amount7_2.Enabled = cb_supply_AmountControl.Checked
        label_supply_Amount8_2.Enabled = cb_supply_AmountControl.Checked
        label_supply_Amount9_2.Enabled = cb_supply_AmountControl.Checked
        label_supply_Amount10_2.Enabled = cb_supply_AmountControl.Checked
        label_supply_Amount11_2.Enabled = cb_supply_AmountControl.Checked
        label_supply_Amount12_2.Enabled = cb_supply_AmountControl.Checked
        label_supply_Amount13_2.Enabled = cb_supply_AmountControl.Checked
        label_supply_Amount14_2.Enabled = cb_supply_AmountControl.Checked
        label_supply_Amount15_2.Enabled = cb_supply_AmountControl.Checked
        label_supply_Amount16_2.Enabled = cb_supply_AmountControl.Checked
        label_supply_Amount17_2.Enabled = cb_supply_AmountControl.Checked
        label_supply_Amount18_2.Enabled = cb_supply_AmountControl.Checked
        label_supply_Amount19_2.Enabled = cb_supply_AmountControl.Checked
        label_supply_Amount20_2.Enabled = cb_supply_AmountControl.Checked

    End Sub

    Private Sub cb_supply_AmountControl_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_supply_AmountControl_2.Click
        label_supply_Meter_A.Enabled = cb_supply_AmountControl_2.Checked
        label_supply_Meter_B.Enabled = cb_supply_AmountControl_2.Checked
    End Sub


    Public Sub SunTimeInitSetting()

        Dim y As Integer = label_Set_Time_SupplyMeter_sunrize  '일출 후 시작
        Dim x As Integer = label_Set_Time_SupplyMeter_sunset  '일몰 전 종료

        If cb_Set_Time_SupplyMeter_sunrize_BA = False Then
            lb_sunrize_calc.Text = Format(DateAdd("n", -y, sunRize), "HHmm").Insert(2, ":")
        Else
            lb_sunrize_calc.Text = Format(DateAdd("n", +y, sunRize), "HHmm").Insert(2, ":")
        End If

        If cb_Set_Time_SupplyMeter_sunset_BA = False Then
            lb_sunset_calc.Text = Format(DateAdd("n", -x, sunSet), "HHmm").Insert(2, ":")
        Else
            lb_sunset_calc.Text = Format(DateAdd("n", +x, sunSet), "HHmm").Insert(2, ":")
        End If

        If cb_Set_Time_SupplyMeter_sunrize = True Then
            label_Set_Time_SupplyMeter_StartTime_old = label_supply_Start_Time.Text
            label_supply_Start_Time.Text = lb_sunrize_calc.Text
            label_supply_Start_Time.Enabled = False
        End If

        If cb_Set_Time_SupplyMeter_sunset = True Then
            label_Set_Time_SupplyMeter_EndTime_old = label_supply_End_Time.Text
            label_supply_End_Time.Text = lb_sunset_calc.Text
            label_supply_End_Time.Enabled = False
        End If


    End Sub
End Class