Public Class SetBasePageEvent

    Sub New()

    End Sub


    Sub PageEvent()


        ' Radio_Check(Global_value.Set_Config_Form.radio_Area1, EtcFuntion.String_Check(DataValue("radio_Area1"), NullCheckList.checkBox))   ' 1구역

        ' Global_value.Set_Config_Form.ud_Area1_1_cnt.Value = EtcFuntion.String_Check(DataValue("ud_Area1_1_cnt"), NullCheckList.intValue)


        'Radio_Check(Global_value.Set_Config_Form.radio_Area2, EtcFuntion.String_Check(DataValue("radio_Area2"), NullCheckList.checkBox))         ' 1구역

  


      



     


       

        'Radio_Check(Global_value.Set_Config_Form.radio_OutWaterValve_Y, EtcFuntion.String_Check(DataValue("radio_OutWaterValve_Y"), NullCheckList.checkBox))
        'Radio_Check(Global_value.Set_Config_Form.radio_OutWaterValve_N, EtcFuntion.String_Check(DataValue("radio_OutWaterValve_N"), NullCheckList.checkBox))

        'Radio_Check(Global_value.Set_Config_Form.radio_Insolation_Y, EtcFuntion.String_Check(DataValue("radio_Insolation_Y"), NullCheckList.checkBox))
        'Radio_Check(Global_value.Set_Config_Form.radio_Insolation_N, EtcFuntion.String_Check(DataValue("radio_Insolation_N"), NullCheckList.checkBox))

        'Radio_Check(Global_value.Set_Config_Form.radio_decimapoint_1, EtcFuntion.String_Check(DataValue("radio_decimapoint_1"), NullCheckList.checkBox))
        'Radio_Check(Global_value.Set_Config_Form.radio_decimapoint_2, EtcFuntion.String_Check(DataValue("radio_decimapoint_2"), NullCheckList.checkBox))

        'Radio_Check(Global_value.Set_Config_Form.radio_supply_min, EtcFuntion.String_Check(DataValue("radio_supply_min"), NullCheckList.checkBox))
        'Radio_Check(Global_value.Set_Config_Form.radio_supply_sec, EtcFuntion.String_Check(DataValue("radio_supply_sec"), NullCheckList.checkBox))

        'Radio_Check(Global_value.Set_Config_Form.radio_pHsensor_1, EtcFuntion.String_Check(DataValue("radio_pHsensor_1"), NullCheckList.checkBox))
        'Radio_Check(Global_value.Set_Config_Form.radio_pHsensor_2, EtcFuntion.String_Check(DataValue("radio_pHsensor_2"), NullCheckList.checkBox))

        'Radio_Check(Global_value.Set_Config_Form.radio_monitorPhSensor_Y, EtcFuntion.String_Check(DataValue("radio_monitorPhSensor_Y"), NullCheckList.checkBox))
        'Radio_Check(Global_value.Set_Config_Form.radio_monitorPhSensor_N, EtcFuntion.String_Check(DataValue("radio_monitorPhSensor_N"), NullCheckList.checkBox))

        'Global_value.Set_Config_Form.cb_sensor_1.Checked = EtcFuntion.String_Check(DataValue("cb_sensor_1"), NullCheckList.checkBox) ' 재배작물
        'Global_value.Set_Config_Form.cb_sensor_2.Checked = EtcFuntion.String_Check(DataValue("cb_sensor_2"), NullCheckList.checkBox) ' 재배작물
        'Global_value.Set_Config_Form.cb_sensor_3.Checked = EtcFuntion.String_Check(DataValue("cb_sensor_3"), NullCheckList.checkBox) ' 재배작물


        'Radio_Check(Global_value.Set_Config_Form.radio_sensor_1, EtcFuntion.String_Check(DataValue("radio_sensor_1"), NullCheckList.checkBox))
        'Radio_Check(Global_value.Set_Config_Form.radio_sensor_2, EtcFuntion.String_Check(DataValue("radio_sensor_2"), NullCheckList.checkBox))


   









    End Sub

    Sub SupplyAreaSettingEvent()  '배양액 공급구역 
        Global_value.Set_Config_Form.cb_AreaControl.Checked = MODULE1.cb_SetBaseAreaControl
        Global_value.Set_Config_Form.ud_Area2_1_cnt.Value = MODULE1.ud_SetBase(1)
        Global_value.Set_Config_Form.ud_Area2_2_cnt.Value = MODULE1.ud_SetBase(2)
    End Sub

    Sub SupplyAmoutEvent() '배양액 공급양

        If MODULE1.radio_SetValve(1) = 0 Then
            Global_value.Set_Config_Form.radio_100.Checked = True
        ElseIf MODULE1.radio_SetValve(1) = 1 Then
            Global_value.Set_Config_Form.radio_150.Checked = True
        Else
            Global_value.Set_Config_Form.radio_200.Checked = True
        End If

    End Sub

    Sub SupplyLineSettingEvent() '양액 흡입라인

        Global_value.Set_Config_Form.ud_Line_1_cnt.Value = MODULE1.ud_SetBase(3)


        If MODULE1.radio_SetBase(2) = 0 Then
            Global_value.Set_Config_Form.radio_Cline_1.Checked = True
        Else
            Global_value.Set_Config_Form.radio_Cline_2.Checked = True
        End If


        If MODULE1.radio_SetBase(3) = 0 Then
            Global_value.Set_Config_Form.radio_Dline_1.Checked = True
        ElseIf MODULE1.radio_SetBase(3) = 1 Then
            Global_value.Set_Config_Form.radio_Dline_2.Checked = True
        ElseIf MODULE1.radio_SetBase(3) = 2 Then
            Global_value.Set_Config_Form.radio_Dline_3.Checked = True
        Else
            Global_value.Set_Config_Form.radio_Dline_4.Checked = True
        End If

        If MODULE1.radio_SetBase(4) = 0 Then
            Global_value.Set_Config_Form.radio_Eline_1.Checked = True
        ElseIf MODULE1.radio_SetBase(4) = 1 Then
            Global_value.Set_Config_Form.radio_Eline_2.Checked = True
        Else
            Global_value.Set_Config_Form.radio_Eline_3.Checked = True
        End If

    End Sub

    Sub PlantEvent()
        Global_value.Set_Config_Form.datepicker_plantDate.Value = MODULE1.date_SetBase(0)
        Global_value.Set_Config_Form.datepicker_harvestDate.Value = MODULE1.date_SetBase(1)
        ' Global_value.Set_Config_Form.cb_crop.SelectedIndex = MODULE1.combo_SetBase(0)
    End Sub

    Sub PlantEndDayEvent()

    End Sub

    Sub FluxSenserEvent()
        If MODULE1.radio_SetBase(5) = 0 Then
            Global_value.Set_Config_Form.radio_FlowMeter_Y.Checked = True
        Else
            Global_value.Set_Config_Form.radio_FlowMeter_N.Checked = True
        End If
    End Sub

    Sub SolarSenserEvent()
        If MODULE1.radio_SetBase(5) = 0 Then
            Global_value.Set_Config_Form.radio_FlowMeter_Y.Checked = True
        Else
            Global_value.Set_Config_Form.radio_FlowMeter_N.Checked = True
        End If
    End Sub

    Sub MoniterDigitEvent()  '모니터 소숫점
        If MODULE1.radio_SetBase(5) = 0 Then
            Global_value.Set_Config_Form.radio_FlowMeter_Y.Checked = True
        Else
            Global_value.Set_Config_Form.radio_FlowMeter_N.Checked = True
        End If
    End Sub

    Sub SupplyUnitEvent() ' 공급시간 단위
        If MODULE1.radio_SetBase(5) = 0 Then
            Global_value.Set_Config_Form.radio_FlowMeter_Y.Checked = True
        Else
            Global_value.Set_Config_Form.radio_FlowMeter_N.Checked = True
        End If
    End Sub

    Sub ControlpHSenserEvent() '컨트롤용ph센서 
        If MODULE1.radio_SetBase(5) = 0 Then
            Global_value.Set_Config_Form.radio_FlowMeter_Y.Checked = True
        Else
            Global_value.Set_Config_Form.radio_FlowMeter_N.Checked = True
        End If
    End Sub

    Sub MoniterpHSenserEvent() '모니터용ph센서
        If MODULE1.radio_SetBase(5) = 0 Then
            Global_value.Set_Config_Form.radio_FlowMeter_Y.Checked = True
        Else
            Global_value.Set_Config_Form.radio_FlowMeter_N.Checked = True
        End If
    End Sub

    Sub WirelessEvent() '무선센서

    End Sub

End Class
