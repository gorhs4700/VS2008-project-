Imports DataComm
Imports System.Net
Imports System.Text

Public Module Set_SensorCorrection_Event

    Dim dataPointList As Dictionary(Of String, Integer) = New Dictionary(Of String, Integer)
    Dim dataList() As String
    Dim _dataform As Set_Config








    Sub DataLoad(ByVal form As Set_Config, ByVal data() As String)

        _dataform = form
        dataList = data


        Try

            Set_SensorCorrection_LocalUpDownButtonValueSetting()





            _dataform.ud_ec_correctionV.Value = EtcFuntion.String_Check(dataList(4), NullCheckList.doubleValue)

            _dataform.ud_ph_correctionV.Value = EtcFuntion.String_Check(dataList(5), NullCheckList.doubleValue)

            _dataform.ud_monitorPh_correctionV.Value = EtcFuntion.String_Check(dataList(6), NullCheckList.doubleValue)

            _dataform.ud_solar_correctionV.Value = EtcFuntion.String_Check(dataList(7), NullCheckList.intValue)

            _dataform.ud_mTemp_correctionV.Value = EtcFuntion.String_Check(dataList(8), NullCheckList.doubleValue)

            _dataform.ud_rTemp_correctionV_A.Value = EtcFuntion.String_Check(dataList(9), NullCheckList.doubleValue)

            _dataform.ud_rHumidity_correctionV_A.Value = EtcFuntion.String_Check(dataList(10), NullCheckList.intValue)

            _dataform.ud_CO2_correctionV_A.Value = EtcFuntion.String_Check(dataList(11), NullCheckList.intValue)

            _dataform.cb_AutoUpdate.Checked = Convert.ToBoolean(intChange(dataList(12)))

            _dataform.ud_MinWatherValueSetting.Value = EtcFuntion.String_Check(dataList(13), NullCheckList.intValue)

            _dataform.ud_MaxWatherValueSetting.Value = EtcFuntion.String_Check(dataList(14), NullCheckList.intValue)

            Set_SensorCorrection_Setting.dataSave(Global_value.Set_Config_Form)

            PageMove(PageView.SetSensorCorrection)
            Viewer_SendToServer2("#SR" + "," + deviceIp + "," + "X" + my_id & "," + "#RO" + "," + "#B4" + "," + "1" + "," + "$")
        Catch ex As Exception
            Viewer_SendToServer2("#SR" + "," + deviceIp + "," + "X" + my_id & "," + "#RO" + "," + "#B4" + "," + "2" + "," + "$")
            loadError = loadError & ",s4"
        End Try





    End Sub
    Private Sub Set_SensorCorrection_LocalUpDownButtonValueSetting()


        'ec센서 보정

        MODULE1.ud_SensorCorrenction(0) = EtcFuntion.String_Check(dataList(4), NullCheckList.doubleValue)
        '배지함수율 최대값

        MODULE1.ud_SensorCorrenction(1) = EtcFuntion.String_Check(dataList(14), NullCheckList.intValue)
        '1번 ph 센서 보정

        MODULE1.ud_SensorCorrenction(2) = EtcFuntion.String_Check(dataList(5), NullCheckList.doubleValue)
        '2번 ph 센서 보정

        MODULE1.ud_SensorCorrenction(3) = EtcFuntion.String_Check(dataList(6), NullCheckList.doubleValue)
        '일사량 센서 보정

        MODULE1.ud_SensorCorrenction(4) = EtcFuntion.String_Check(dataList(7), NullCheckList.intValue)
        '배지 온도 센서 보정

        MODULE1.ud_SensorCorrenction(5) = EtcFuntion.String_Check(dataList(8), NullCheckList.doubleValue)
        '배지함수율 최소값

        MODULE1.ud_SensorCorrenction(6) = EtcFuntion.String_Check(dataList(13), NullCheckList.intValue)
        '실내 온도 센서 보정

        MODULE1.ud_SensorCorrenction(7) = EtcFuntion.String_Check(dataList(9), NullCheckList.doubleValue)
        '실내 습도 센서 보정

        MODULE1.ud_SensorCorrenction(8) = EtcFuntion.String_Check(dataList(10), NullCheckList.intValue)
        'CO2 센서 보정

        MODULE1.ud_SensorCorrenction(9) = EtcFuntion.String_Check(dataList(11), NullCheckList.intValue)

        MODULE1.cb_SetValve(1) = Convert.ToBoolean(intChange(dataList(12)))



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
        sendData += "#B4" & ","

        sendData += Math.Round(_dataform.ud_ec_correctionV.Value, 1) & ","
        sendData += Math.Round(_dataform.ud_ph_correctionV.Value, 1) & ","
        sendData += Math.Round(_dataform.ud_monitorPh_correctionV.Value, 1) & ","
        sendData += _dataform.ud_solar_correctionV.Value & ","
        sendData += Math.Round(_dataform.ud_mTemp_correctionV.Value, 1) & ","
        sendData += Math.Round(_dataform.ud_rTemp_correctionV_A.Value, 1) & ","
        sendData += _dataform.ud_rHumidity_correctionV_A.Value & ","
        sendData += _dataform.ud_CO2_correctionV_A.Value & ","
        sendData += Convert.ToInt32(_dataform.cb_AutoUpdate.Checked) & ","
        sendData += _dataform.ud_MinWatherValueSetting.Value & ","
        sendData += _dataform.ud_MaxWatherValueSetting.Value & "," & ","


        Return sendData
    End Function

End Module



