Imports DataComm
Imports System.Net
Imports System.Text

Public Module Set_Alert_Event

    Dim dataPointList As Dictionary(Of String, Integer) = New Dictionary(Of String, Integer)
    Dim dataList() As String
    Dim _dataform As Set_Config








    Sub DataLoad(ByVal form As Set_Config, ByVal data() As String)

        _dataform = form
        dataList = data


        Try


            Set_Alert_LocalRadioValueSetting()
            Set_Alert_LocalCheckBoxValueSetting()
            Set_Alert_LocalUpDownButtonValueSetting()

            If dataList(4) = "0" Then
                _dataform.radio_ECWarning_Y.Checked = True
            Else
                _dataform.radio_ECWarning_N.Checked = True
            End If

            _dataform.ud_ec_high.Value = EtcFuntion.String_Check(dataList(5), NullCheckList.doubleValue)    'ec값 이상 높게
            _dataform.ud_ec_low.Value = EtcFuntion.String_Check(dataList(6), NullCheckList.doubleValue)    'ec값 이상 낮게


            _dataform.cb_Stop_ec.Checked = Convert.ToBoolean(intChange(dataList(7)))  'ec값 이상 공급중지
            _dataform.cb_alam_ec.Checked = Convert.ToBoolean(intChange(dataList(8)))  'ec값 이상 경보출력


            If dataList(9) = "0" Then
                _dataform.radio_pHWarning_Y.Checked = True
            Else
                _dataform.radio_pHWarning_N.Checked = True
            End If

            _dataform.ud_ph_high.Value = EtcFuntion.String_Check(dataList(10), NullCheckList.doubleValue)    'ph값 이상 높게
            _dataform.ud_ph_low.Value = EtcFuntion.String_Check(dataList(11), NullCheckList.doubleValue)    'ph값 이상 낮게


            _dataform.cb_Stop_ph.Checked = Convert.ToBoolean(intChange(dataList(12)))  'ph값 이상 공급중지
            _dataform.cb_alam_ph.Checked = Convert.ToBoolean(intChange(dataList(13)))  'ph값 이상 경보출력


            If dataList(14) = "0" Then
                _dataform.radio_phValue_distinction_Y.Checked = True
            Else
                _dataform.radio_phValue_distinction_N.Checked = True
            End If

            _dataform.ud_phValue_distinction.Value = EtcFuntion.String_Check(dataList(15), NullCheckList.doubleValue)    'ph값 이상 높게



            _dataform.cb_Stop_phValue_distinction.Checked = Convert.ToBoolean(intChange(dataList(16)))  'ph값 이상 공급중지
            _dataform.cb_alam_phValue_distinction.Checked = Convert.ToBoolean(intChange(dataList(17)))  'ph값 이상 경보출력


            If dataList(18) = "0" Then
                _dataform.radio_LowWaterWarning_Y.Checked = True
            Else
                _dataform.radio_LowWaterWarning_N.Checked = True
            End If


            _dataform.cb_Stop_lowWater.Checked = Convert.ToBoolean(intChange(dataList(19)))  '저수위 이상 공급중지
            _dataform.cb_alam_lowWater.Checked = Convert.ToBoolean(intChange(dataList(20)))  '저수위 이상 경보출력



            If dataList(21) = "0" Then
                _dataform.radio_FluxWarning_Y.Checked = True
            Else
                _dataform.radio_FluxWarning_N.Checked = True
            End If

            _dataform.ud_discharge_high.Value = EtcFuntion.String_Check(dataList(22), NullCheckList.intValue)    '유량값 이상 높게
            _dataform.ud_discharge_low.Value = EtcFuntion.String_Check(dataList(23), NullCheckList.intValue)    '유령값 이상 낮게


            _dataform.cb_Stop_FluxWarning.Checked = Convert.ToBoolean(intChange(dataList(24)))  'ph값 이상 공급중지
            _dataform.cb_alam_FluxWarning.Checked = Convert.ToBoolean(intChange(dataList(25)))  'ph값 이상 경보출력

            If dataList(26) = "0" Then
                _dataform.radio_ReStart_Y.Checked = True
            Else
                _dataform.radio_ReStart_N.Checked = True
            End If

            _dataform.ud_Restart_Time.Value = EtcFuntion.String_Check(dataList(27), NullCheckList.intValue)    '유량값 이상 높게
            _dataform.ud_Restart_Count.Value = EtcFuntion.String_Check(dataList(28), NullCheckList.intValue)    '유령값 이상 낮게


            Set_Alert_Setting.dataSave(form)
            SetAlert_Init()
            PageMove(PageView.SetAlert)
            Viewer_SendToServer2("#SR" + "," + deviceIp + "," + "X" + my_id & "," + "#RO" + "," + "#B3" + "," + "1" + "," + "$")

        Catch ex As Exception
            Viewer_SendToServer2("#SR" + "," + deviceIp + "," + "X" + my_id & "," + "#RO" + "," + "#B3" + "," + "2" + "," + "$")
            loadError = loadError & ",s3"
        End Try





    End Sub

    Private Sub Set_Alert_LocalRadioValueSetting()
        'ec 이상 공급경보
        MODULE1.radio_SetAlert(0) = Convert.ToInt32(dataList(4))

        'ph 이상 공급경보
        MODULE1.radio_SetAlert(1) = Convert.ToInt32(dataList(9))

        'ph값 차이 경보
        MODULE1.radio_SetAlert(2) = Convert.ToInt32(dataList(14))

        '저수위경보
        MODULE1.radio_SetAlert(3) = Convert.ToInt32(dataList(18))
  
        '유량 이상공급 경보
        MODULE1.radio_SetAlert(4) = Convert.ToInt32(dataList(21))

        '공급중지 후 재작동
        MODULE1.radio_SetAlert(5) = Convert.ToInt32(dataList(26))
     
    End Sub
    Private Sub Set_Alert_LocalUpDownButtonValueSetting()
        'ec 이상공급 경보 업다운
        MODULE1.ud_SetAlert_ECWarning(0) = Convert.ToSingle(dataList(5))
        MODULE1.ud_SetAlert_ECWarning(1) = Convert.ToSingle(dataList(6))


        'ph 이상공급 경보 업다운
        MODULE1.ud_SetAlert_pHWarning(0) = Convert.ToSingle(dataList(10))
        MODULE1.ud_SetAlert_pHWarning(1) = Convert.ToSingle(dataList(11))

        'ph값 차이 경보 업다운
        MODULE1.ud_SetAlert_pHValueWarning(0) = Convert.ToSingle(dataList(15))

        '유량 이상공급 경보 업다운
        MODULE1.ud_SetAlert_fluxWarning(0) = Convert.ToInt32(dataList(22))
        MODULE1.ud_SetAlert_fluxWarning(1) = Convert.ToInt32(dataList(23))

        '공급중지 후 재작동
        MODULE1.ud_SetAlert_ReStart(0) = Convert.ToInt32(dataList(27))
        MODULE1.ud_SetAlert_ReStart(1) = Convert.ToInt32(dataList(28))

    

    End Sub
    Private Sub Set_Alert_LocalCheckBoxValueSetting()
        'ec 이상공급 체크박스
        MODULE1.cb_SetAlert_ECWarning(0) = Convert.ToBoolean(intChange(dataList(7)))
        MODULE1.cb_SetAlert_ECWarning(1) = Convert.ToBoolean(intChange(dataList(8)))

        'ph 이상공급 체크박스
        MODULE1.cb_SetAlert_pHWarning(0) = Convert.ToBoolean(intChange(dataList(12)))
        MODULE1.cb_SetAlert_pHWarning(1) = Convert.ToBoolean(intChange(dataList(13)))

        'pH값 차이 경보 체크박스
        MODULE1.cb_SetAlert_pHValueWarning(0) = Convert.ToBoolean(intChange(dataList(16)))
        MODULE1.cb_SetAlert_pHValueWarning(1) = Convert.ToBoolean(intChange(dataList(17)))

        '저수위 경보 체크박스
        MODULE1.cb_SetAlert_LowWaterWarning(0) = Convert.ToBoolean(intChange(dataList(19)))
        MODULE1.cb_SetAlert_LowWaterWarning(1) = Convert.ToBoolean(intChange(dataList(20)))

        '유량 이상공급 경보 체크박스
        MODULE1.cb_SetAlert_fluxWarning(0) = Convert.ToBoolean(intChange(dataList(24)))
        MODULE1.cb_SetAlert_fluxWarning(1) = Convert.ToBoolean(intChange(dataList(25)))

     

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
        sendData += "#B3" & ","

        If _dataform.radio_ECWarning_Y.Checked = True Then  'ec경보 유무
            sendData += "0" & ","
        ElseIf _dataform.radio_ECWarning_N.Checked = True Then
            sendData += "1" & ","
        End If

        sendData += Math.Round(_dataform.ud_ec_high.Value, 1) & ","
        sendData += Math.Round(_dataform.ud_ec_low.Value, 1) & ","

        sendData += Convert.ToInt32(_dataform.cb_Stop_ec.Checked) & "," 'ec경보시 정지
        sendData += Convert.ToInt32(_dataform.cb_alam_ec.Checked) & "," 'ec경보시 알람


        If _dataform.radio_pHWarning_Y.Checked = True Then  'ph경보 유무
            sendData += "0" & ","
        ElseIf _dataform.radio_pHWarning_N.Checked = True Then
            sendData += "1" & ","
        End If

        sendData += Math.Round(_dataform.ud_ph_high.Value, 1) & ","
        sendData += Math.Round(_dataform.ud_ph_low.Value, 1) & ","

        sendData += Convert.ToInt32(_dataform.cb_Stop_ph.Checked) & "," 'ph경보시 정지
        sendData += Convert.ToInt32(_dataform.cb_alam_ph.Checked) & "," 'ph경보시 알람

        If _dataform.radio_phValue_distinction_Y.Checked = True Then 'ph값차이경보 유무
            sendData += "0" & ","
        ElseIf _dataform.radio_phValue_distinction_N.Checked = True Then
            sendData += "1" & ","
        End If

        sendData += Math.Round(_dataform.ud_phValue_distinction.Value, 1) & ","


        sendData += Convert.ToInt32(_dataform.cb_Stop_phValue_distinction.Checked) & "," 'ph값차이 경보시 정지
        sendData += Convert.ToInt32(_dataform.cb_alam_phValue_distinction.Checked) & "," 'ph값차이 경보시 알람

        If _dataform.radio_LowWaterWarning_Y.Checked = True Then  'c라인 라디오
            sendData += "0" & ","
        ElseIf _dataform.radio_LowWaterWarning_N.Checked = True Then
            sendData += "1" & ","
        End If


        sendData += Convert.ToInt32(_dataform.cb_Stop_lowWater.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_alam_lowWater.Checked) & ","

        If _dataform.radio_FluxWarning_Y.Checked = True Then  'c라인 라디오
            sendData += "0" & ","
        ElseIf _dataform.radio_FluxWarning_N.Checked = True Then
            sendData += "1" & ","
        End If

        sendData += _dataform.ud_discharge_high.Value & ","
        sendData += _dataform.ud_discharge_low.Value & ","

        sendData += Convert.ToInt32(_dataform.cb_Stop_FluxWarning.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_alam_FluxWarning.Checked) & ","

        If _dataform.radio_ReStart_Y.Checked = True Then  'c라인 라디오
            sendData += "0" & ","
        ElseIf _dataform.radio_ReStart_N.Checked = True Then
            sendData += "1" & ","
        End If

        sendData += _dataform.ud_Restart_Time.Value & ","
        sendData += _dataform.ud_Restart_Count.Value & ","




        Return sendData
    End Function

End Module



