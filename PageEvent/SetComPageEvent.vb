Public Class SetComPageEvent

    Sub New()
        PageEvent()
    End Sub

    Sub PageEvent()
        SeverConnectEvent()
        NetworkSettingEvent()
        OutSignalEvent()
        PasswordEvent()

    End Sub

    Sub SeverConnectEvent() '서버연결
        If MODULE1.radio_SetCom(0) = 0 Then
            Global_value.Set_Config_Form.radio_FarmserverY.Checked = True
        ElseIf MODULE1.radio_SetCom(0) = 1 Then
            Global_value.Set_Config_Form.radio_WellsysServerY.Checked = True
        ElseIf MODULE1.radio_SetCom(0) = 2 Then
            Global_value.Set_Config_Form.radio_etcServer.Checked = True
        Else
            Global_value.Set_Config_Form.radio_serverN.Checked = True
        End If
    End Sub

    Sub NetworkSettingEvent()  '네트워크세팅
        Global_value.Set_Config_Form.label_deviceIp.Text = MODULE1.deviceIp
        Global_value.Set_Config_Form.label_deviceSerialNumber.Text = MODULE1.deviceSerialNumber
        Global_value.Set_Config_Form.label_devicePort.Text = MODULE1.devicePort
        Global_value.Set_Config_Form.label_deviceServer.Text = MODULE1.deviceServerIP
        Global_value.Set_Config_Form.label_deviceGateWay.Text = MODULE1.deviceGateway
        Global_value.Set_Config_Form.txt_etcip.Text = MODULE1.deviceEtcIP
        Global_value.Set_Config_Form.txt_etcport.Text = MODULE1.deviceEtcPort
    End Sub

    Sub OutSignalEvent() ' 외부신호 작동
        If MODULE1.radio_SetCom(1) = 0 Then
            Global_value.Set_Config_Form.radio_R.Checked = True
        ElseIf MODULE1.radio_SetCom(1) = 1 Then
            Global_value.Set_Config_Form.radio_MR.Checked = True
        Else
            Global_value.Set_Config_Form.radio_N.Checked = True
        End If
    End Sub

    Sub ComProtEvent() ' 통신포트
        Global_value.Set_Config_Form.ud_COM.Value = MODULE1.ud_SetCom(0)
    End Sub

    Sub PasswordEvent() ' 패스워드 사용유무
        Global_value.Set_Config_Form.cb_password.Checked = cb_SetCom(0)
    End Sub

End Class
