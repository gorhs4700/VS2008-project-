Imports DataComm
Imports System.Net
Imports System.Text

Public Module Set_Com_Event

    Dim dataPointList As Dictionary(Of String, Integer) = New Dictionary(Of String, Integer)
    Dim dataList() As String
    Dim _dataform As Set_Config








    Sub DataLoad(ByVal form As Set_Config, ByVal data() As String)

        _dataform = form
        dataList = data


        Try

            Set_Com_LocalRadioValueSetting()



            'Set_Com_SeverValueSetting()
            'Set_Com_CheckBoxSetting()
            'ServerSetting()


            'If dataList(4) = "0" Then
            '    Radio_Check(_dataform.radio_FarmserverY, EtcFuntion.String_Check("True", NullCheckList.checkBox))
            'ElseIf dataList(4) = "1" Then
            '    Radio_Check(_dataform.radio_WellsysServerY, EtcFuntion.String_Check("True", NullCheckList.checkBox))

            'ElseIf dataList(4) = "2" Then
            '    Radio_Check(_dataform.radio_serverN, EtcFuntion.String_Check("True", NullCheckList.checkBox))
            'End If


            If dataList(4) = "0" Then   '5에서 4로 수정
                Radio_Check(_dataform.radio_R, EtcFuntion.String_Check("True", NullCheckList.checkBox))
            ElseIf dataList(4) = "1" Then
                Radio_Check(_dataform.radio_MR, EtcFuntion.String_Check("True", NullCheckList.checkBox))

            ElseIf dataList(4) = "2" Then
                Radio_Check(_dataform.radio_N, EtcFuntion.String_Check("True", NullCheckList.checkBox))
            End If

            '_dataform.label_deviceIp.Text = dataList(6)
            '_dataform.label_deviceSerialNumber.Text = dataList(7)
            '_dataform.label_devicePort.Text = dataList(8)
            '_dataform.label_deviceServer.Text = dataList(9)
            '_dataform.label_deviceGateWay.Text = dataList(11)

            '_dataform.cb_password.Checked = Convert.ToBoolean(intChange(dataList(10)))
            'paswd = dataList(11)


            Set_Com_Setting.dataSave(Global_value.Set_Config_Form)
            PassWord_Save(Main)

            Viewer_SendToServer2("#SR" + "," + deviceIp + "," + "X" + my_id & "," + "#RO" + "," + "#B5" + "," + "1" + "," + "$")
        Catch ex As Exception
            Viewer_SendToServer2("#SR" + "," + deviceIp + "," + "X" + my_id & "," + "#RO" + "," + "#B5" + "," + "2" + "," + "$")
            loadError = loadError & ",s5"
        End Try





    End Sub

    Private Sub Set_Com_LocalRadioValueSetting()

        '서버연결 여부 0

        '  MODULE1.radio_SetCom(0) = Convert.ToInt32(dataList(4))



        '원격 작동

        MODULE1.radio_SetCom(1) = Convert.ToInt32(dataList(4))


    End Sub



    Private Sub Set_Com_SeverValueSetting()
        MODULE1.deviceIp = _dataform.label_deviceIp.Text.Replace(" ", "")
        MODULE1.deviceSerialNumber = _dataform.label_deviceSerialNumber.Text.Replace(" ", "")
        MODULE1.devicePort = _dataform.label_devicePort.Text.Replace(" ", "")
        MODULE1.deviceServerIP = _dataform.label_deviceServer.Text.Replace(" ", "")
        MODULE1.deviceGateway = _dataform.label_deviceGateWay.Text.Replace(" ", "")
        my_id = MODULE1.deviceSerialNumber
    End Sub


    Private Sub Set_Com_CheckBoxSetting()
        cb_SetCom(0) = Convert.ToBoolean(intChange(dataList(10)))
    End Sub

    Private Sub ServerSetting()
        Try
            Main.SmartConfigs1.IPSettings.DHCPEnable = False
            Main.SmartConfigs1.IPSettings.DeviceIP = dataList(6)
            Main.SmartConfigs1.IPSettings.GateWay = MODULE1.deviceGateway
            Main.SmartConfigs1.IPSettings.SubNetMask = "255.255.255.0"
            Main.SmartConfigs1.IPSettings.PrimaryDNS = "168.126.63.1" '
            SmartX.SmartConfigs.RegistryAllSave()
            'Main.SmartConfigs1.RegistryAllSave()
        Catch ex As Exception
            ex.ToString()
        End Try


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

    Sub DataSave(ByVal form As Set_Config, ByRef code As String)
        Dim s_msg As String
        Dim bRet As Boolean


        _dataform = form

        s_msg = SendDataSetting(code)

        Viewer_send(s_msg)



    End Sub



    Function SendDataSetting(ByRef code As String)
        Dim sendData As String
        sendData = code & ","
        sendData += deviceIp & ","
        sendData += "X" + my_id & ","
        sendData += "#RC" & ","
        sendData += "#B5" & ","


        'If _dataform.radio_FarmserverY.Checked = True Then
        '    sendData += "0" & ","
        'ElseIf _dataform.radio_WellsysServerY.Checked Then
        '    sendData += "1" & ","
        'ElseIf _dataform.radio_serverN.Checked Then
        '    sendData += "2" & ","
        'Else
        '    sendData += "2" & ","
        'End If

        If _dataform.radio_R.Checked = True Then  'c라인 라디오
            sendData += "0" & ","
        ElseIf _dataform.radio_MR.Checked = True Then
            sendData += "1" & ","
        ElseIf _dataform.radio_N.Checked = True Then
            sendData += "2" & ","
        Else
            sendData += "2" & ","
        End If

        'sendData += _dataform.label_deviceIp.Text & ","

        'sendData += _dataform.label_deviceSerialNumber.Text & ","

        'sendData += _dataform.label_devicePort.Text & ","

        'sendData += _dataform.label_deviceServer.Text & ","

        'sendData += Convert.ToInt32(_dataform.cb_password.Checked) & "," ' 실내환경센서 노드"
        'sendData += paswd & "," ' 배액환경센서 노드"


        '     sendData += _dataform.label_deviceGateWay.Text & "," ' 배액환경센서 노드" 추후추가


        Return sendData
    End Function

End Module



