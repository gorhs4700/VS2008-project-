Public Class WarringPageEvent

    Sub New()
        PageEvent()
    End Sub


    Sub PageEvent()

        PhWarringEvent()
        pHValueDistinctionEvent()
        ECWarringEvent()
        LowWatherWarringEvnet()
        FluxWarringEvent()
        ReStartEvent()

    End Sub

    Sub PhWarringEvent()
        If MODULE1.radio_SetAlert(1) = 0 Then                                           'ph 경고
            Global_value.Set_Config_Form.radio_pHWarning_Y.Checked = True
        Else
            Global_value.Set_Config_Form.radio_pHWarning_N.Checked = True
        End If

        Global_value.Set_Config_Form.ud_ph_high.Value = MODULE1.ud_SetAlert_pHWarning(0)
        Global_value.Set_Config_Form.ud_ph_low.Value = MODULE1.ud_SetAlert_pHWarning(1)
        Global_value.Set_Config_Form.cb_Stop_ph.Checked = MODULE1.cb_SetAlert_pHWarning(0)
        Global_value.Set_Config_Form.cb_alam_ph.Checked = MODULE1.cb_SetAlert_pHWarning(1)
    End Sub

    Sub ECWarringEvent()                    'ec 경고
        If MODULE1.radio_SetAlert(0) = 0 Then
            Global_value.Set_Config_Form.radio_ECWarning_Y.Checked = True
        Else
            Global_value.Set_Config_Form.radio_ECWarning_N.Checked = True
        End If

        Global_value.Set_Config_Form.ud_ec_high.Value = MODULE1.ud_SetAlert_ECWarning(0)
        Global_value.Set_Config_Form.ud_ec_low.Value = MODULE1.ud_SetAlert_ECWarning(1)
        Global_value.Set_Config_Form.cb_Stop_ec.Checked = MODULE1.cb_SetAlert_ECWarning(0)
        Global_value.Set_Config_Form.cb_alam_ec.Checked = MODULE1.cb_SetAlert_ECWarning(1)
    End Sub

    Sub LowWatherWarringEvnet()   '저수위 경고 
        If MODULE1.radio_SetAlert(3) = 0 Then
            Global_value.Set_Config_Form.radio_LowWaterWarning_Y.Checked = True
        Else
            Global_value.Set_Config_Form.radio_LowWaterWarning_N.Checked = True
        End If

        Global_value.Set_Config_Form.cb_Stop_lowWater.Checked = MODULE1.cb_SetAlert_LowWaterWarning(0)
        Global_value.Set_Config_Form.cb_alam_lowWater.Checked = MODULE1.cb_SetAlert_LowWaterWarning(1)
    End Sub

    Sub FluxWarringEvent()   '유량경보

        If MODULE1.radio_SetAlert(4) = 0 Then
            Global_value.Set_Config_Form.radio_FluxWarning_Y.Checked = True
        Else
            Global_value.Set_Config_Form.radio_FluxWarning_N.Checked = True
        End If


        Global_value.Set_Config_Form.ud_discharge_high.Value = MODULE1.ud_SetAlert_fluxWarning(0)
        Global_value.Set_Config_Form.ud_discharge_low.Value = MODULE1.ud_SetAlert_fluxWarning(1)
        Global_value.Set_Config_Form.cb_Stop_FluxWarning.Checked = MODULE1.cb_SetAlert_fluxWarning(0)
        Global_value.Set_Config_Form.cb_alam_FluxWarning.Checked = MODULE1.cb_SetAlert_fluxWarning(1)
    End Sub

    Sub ReStartEvent() '공급중지후 재작동

        If MODULE1.radio_SetAlert(5) = 0 Then
            Global_value.Set_Config_Form.radio_ReStart_Y.Checked = True
        Else
            Global_value.Set_Config_Form.radio_ReStart_N.Checked = True
        End If

        Global_value.Set_Config_Form.ud_Restart_Time.Value = MODULE1.ud_SetAlert_ReStart(0)
        Global_value.Set_Config_Form.ud_Restart_Count.Value = MODULE1.ud_SetAlert_ReStart(1)

    End Sub


    Sub pHValueDistinctionEvent()  'ph값 차이 경보
        If MODULE1.radio_SetAlert(2) = 0 Then
            Global_value.Set_Config_Form.radio_phValue_distinction_Y.Checked = True
        Else
            Global_value.Set_Config_Form.radio_phValue_distinction_N.Checked = True
        End If


        Global_value.Set_Config_Form.ud_phValue_distinction.Value = MODULE1.ud_SetAlert_pHValueWarning(0)

        Global_value.Set_Config_Form.cb_Stop_phValue_distinction.Checked = MODULE1.cb_SetAlert_pHValueWarning(0)
        Global_value.Set_Config_Form.cb_alam_phValue_distinction.Checked = MODULE1.cb_SetAlert_pHValueWarning(1)
    End Sub


End Class
