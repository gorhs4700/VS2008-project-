Module TimeFormFuntion

    Function TimeInitControl(ByRef form As Set_Control_Time, ByRef check As Boolean)

        TimeCheckControl(form.cb_supply_time_area1_2, check, 0)
        TimeCheckControl(form.cb_supply_time_area2_2, check, 1)
        TimeCheckControl(form.cb_supply_time_area3_2, check, 2)
        TimeCheckControl(form.cb_supply_time_area4_2, check, 3)
        TimeCheckControl(form.cb_supply_time_area5_2, check, 4)
        TimeCheckControl(form.cb_supply_time_area6_2, check, 5)
        TimeCheckControl(form.cb_supply_time_area7_2, check, 6)
        TimeCheckControl(form.cb_supply_time_area8_2, check, 7)
        TimeCheckControl(form.cb_supply_time_area9_2, check, 8)
        TimeCheckControl(form.cb_supply_time_area10_2, check, 9)
        TimeCheckControl(form.cb_supply_time_area11_2, check, 10)
        TimeCheckControl(form.cb_supply_time_area12_2, check, 11)
        TimeCheckControl(form.cb_supply_time_area13_2, check, 12)
        TimeCheckControl(form.cb_supply_time_area14_2, check, 13)
        TimeCheckControl(form.cb_supply_time_area15_2, check, 14)
        TimeCheckControl(form.cb_supply_time_area16_2, check, 15)
        TimeCheckControl(form.cb_supply_time_area17_2, check, 16)
        TimeCheckControl(form.cb_supply_time_area18_2, check, 17)
        TimeCheckControl(form.cb_supply_time_area19_2, check, 18)
        TimeCheckControl(form.cb_supply_time_area20_2, check, 19)

        TimeCheckControl2(form.cb_onlyWater_1_2, check, 0)
        TimeCheckControl2(form.cb_onlyWater_2_2, check, 1)
        TimeCheckControl2(form.cb_onlyWater_3_2, check, 2)
        TimeCheckControl2(form.cb_onlyWater_4_2, check, 3)
        TimeCheckControl2(form.cb_onlyWater_5_2, check, 4)
        TimeCheckControl2(form.cb_onlyWater_6_2, check, 5)
        TimeCheckControl2(form.cb_onlyWater_7_2, check, 6)
        TimeCheckControl2(form.cb_onlyWater_8_2, check, 7)
        TimeCheckControl2(form.cb_onlyWater_9_2, check, 8)
        TimeCheckControl2(form.cb_onlyWater_10_2, check, 9)
        TimeCheckControl2(form.cb_onlyWater_11_2, check, 10)
        TimeCheckControl2(form.cb_onlyWater_12_2, check, 11)
        TimeCheckControl2(form.cb_onlyWater_13_2, check, 12)
        TimeCheckControl2(form.cb_onlyWater_14_2, check, 13)
        TimeCheckControl2(form.cb_onlyWater_15_2, check, 14)
        TimeCheckControl2(form.cb_onlyWater_16_2, check, 15)
        TimeCheckControl2(form.cb_onlyWater_17_2, check, 16)
        TimeCheckControl2(form.cb_onlyWater_18_2, check, 17)
        TimeCheckControl2(form.cb_onlyWater_19_2, check, 18)
        TimeCheckControl2(form.cb_onlyWater_20_2, check, 19)



        Dim check2 As Boolean = False

        If check = True Then
            check2 = form.cb_supply_AmountControl.Checked
        Else
            check2 = False
        End If


        TimeLabelControl(form.label_supply_Amount1_2, check2)
        TimeLabelControl(form.label_supply_Amount2_2, check2)
        TimeLabelControl(form.label_supply_Amount3_2, check2)
        TimeLabelControl(form.label_supply_Amount4_2, check2)
        TimeLabelControl(form.label_supply_Amount5_2, check2)
        TimeLabelControl(form.label_supply_Amount6_2, check2)
        TimeLabelControl(form.label_supply_Amount7_2, check2)
        TimeLabelControl(form.label_supply_Amount8_2, check2)
        TimeLabelControl(form.label_supply_Amount9_2, check2)
        TimeLabelControl(form.label_supply_Amount10_2, check2)
        TimeLabelControl(form.label_supply_Amount11_2, check2)
        TimeLabelControl(form.label_supply_Amount12_2, check2)
        TimeLabelControl(form.label_supply_Amount13_2, check2)
        TimeLabelControl(form.label_supply_Amount14_2, check2)
        TimeLabelControl(form.label_supply_Amount15_2, check2)
        TimeLabelControl(form.label_supply_Amount16_2, check2)
        TimeLabelControl(form.label_supply_Amount17_2, check2)
        TimeLabelControl(form.label_supply_Amount18_2, check2)
        TimeLabelControl(form.label_supply_Amount19_2, check2)
        TimeLabelControl(form.label_supply_Amount20_2, check2)



        Return Nothing
    End Function


    Function TimeCheckControl(ByRef item As SmartX.SmartCheckBox, ByRef check As Boolean, ByRef num As Integer)
        If check = True Then
            item.Enabled = True
            item.Checked = MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(num)
            item.CheckBoxBackColor = Color.White
        ElseIf check = False Then
            item.Enabled = False
            item.Checked = False
            item.CheckBoxBackColor = Color.Gray
        End If

        Return Nothing

    End Function


    Function TimeCheckControl2(ByRef item As SmartX.SmartCheckBox, ByRef check As Boolean, ByRef num As Integer)
        If check = True Then
            item.Enabled = True
            item.Checked = MODULE1.cb_Set_time_onlyWater_2(num)
            item.CheckBoxBackColor = Color.White
        ElseIf check = False Then
            item.Enabled = False
            item.Checked = False
            item.CheckBoxBackColor = Color.Gray
        End If

        Return Nothing

    End Function

    Function TimeLabelControl(ByRef item As SmartX.SmartLabel, ByRef check As Boolean)

        If check = True Then
            item.Enabled = True
            item.ForeColor = Color.Lime

        ElseIf check = False Then
            item.Enabled = False
            item.ForeColor = Color.Gray
        End If

        Return Nothing

    End Function

End Module
