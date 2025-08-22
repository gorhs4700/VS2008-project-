Public Module Set_Alert_Setting
    Dim dataList As List(Of String) = New List(Of String)
    Dim _dataform As Set_Config
    Dim Data As String = ""


    Dim lengthCount As Integer = 0




    Sub dataSave(ByVal form As Set_Config)

        _dataform = form

        Set_Alert_LocalRadioValueSetting()
        Set_Alert_LocalCheckBoxValueSetting()
        Set_Alert_LocalUpDownButtonValueSetting()


        dataList.Add(_dataform.radio_pHWarning_Y.Checked.ToString)
        dataList.Add(_dataform.radio_pHWarning_N.Checked.ToString)
        dataList.Add(_dataform.ud_ph_high.Value)
        dataList.Add(_dataform.ud_ph_low.Value)
        dataList.Add(_dataform.cb_Stop_ph.Checked.ToString)
        dataList.Add(_dataform.cb_alam_ph.Checked.ToString)

        dataList.Add(_dataform.radio_ECWarning_Y.Checked.ToString)
        dataList.Add(_dataform.radio_ECWarning_N.Checked.ToString)
        dataList.Add(_dataform.ud_ec_high.Value)
        dataList.Add(_dataform.ud_ec_low.Value)
        dataList.Add(_dataform.cb_Stop_ec.Checked.ToString)
        dataList.Add(_dataform.cb_alam_ec.Checked.ToString)


        dataList.Add(_dataform.radio_LowWaterWarning_Y.Checked.ToString)
        dataList.Add(_dataform.radio_LowWaterWarning_N.Checked.ToString)
        dataList.Add(_dataform.cb_Stop_lowWater.Checked.ToString)
        dataList.Add(_dataform.cb_alam_lowWater.Checked.ToString)


        dataList.Add(_dataform.radio_FluxWarning_Y.Checked.ToString)
        dataList.Add(_dataform.radio_FluxWarning_N.Checked.ToString)
        dataList.Add(_dataform.ud_discharge_high.Value)
        dataList.Add(_dataform.ud_discharge_low.Value)
        dataList.Add(_dataform.cb_Stop_FluxWarning.Checked.ToString)
        dataList.Add(_dataform.cb_alam_FluxWarning.Checked.ToString)


        dataList.Add(_dataform.radio_ReStart_Y.Checked.ToString)
        dataList.Add(_dataform.radio_ReStart_N.Checked.ToString)
        dataList.Add(_dataform.ud_Restart_Time.Value)
        dataList.Add(_dataform.ud_Restart_Count.Value)

        dataList.Add(_dataform.radio_phValue_distinction_Y.Checked.ToString)
        dataList.Add(_dataform.radio_phValue_distinction_N.Checked.ToString)
        dataList.Add(_dataform.ud_phValue_distinction.Value)
        dataList.Add(_dataform.cb_Stop_phValue_distinction.Checked.ToString)
        dataList.Add(_dataform.cb_alam_phValue_distinction.Checked.ToString)
        dataList.Add(isAlamClearCheck.ToString)


        Funtion_FileIO.File_Save(Main, "Set_Alert.ini", dataList)

        dataList.Clear()

    End Sub


    Private Sub Set_Alert_LocalRadioValueSetting()
        'ph 이상 공급경보
        If _dataform.radio_pHWarning_Y.Checked = True Then
            MODULE1.radio_SetAlert(1) = 0
        Else
            MODULE1.radio_SetAlert(1) = 1
        End If

        'ec 이상 공급경보
        If _dataform.radio_ECWarning_Y.Checked = True Then
            MODULE1.radio_SetAlert(0) = 0
        Else
            MODULE1.radio_SetAlert(0) = 1
        End If

        '저수위경보
        If _dataform.radio_LowWaterWarning_Y.Checked = True Then
            MODULE1.radio_SetAlert(3) = 0
        Else
            MODULE1.radio_SetAlert(3) = 1
        End If


        '유량 이상공급 경보
        If _dataform.radio_FluxWarning_Y.Checked = True Then
            MODULE1.radio_SetAlert(4) = 0
        Else
            MODULE1.radio_SetAlert(4) = 1
        End If

        '공급중지 후 재작동
        If _dataform.radio_ReStart_Y.Checked = True Then
            MODULE1.radio_SetAlert(5) = 0
        Else
            MODULE1.radio_SetAlert(5) = 1
        End If


        'ph값 차이 경보
        If _dataform.radio_phValue_distinction_Y.Checked = True Then
            MODULE1.radio_SetAlert(2) = 0
        Else
            MODULE1.radio_SetAlert(2) = 1
        End If



    End Sub
    Private Sub Set_Alert_LocalUpDownButtonValueSetting()

        'ph 이상공급 경보 업다운
        MODULE1.ud_SetAlert_pHWarning(0) = _dataform.ud_ph_high.Value
        MODULE1.ud_SetAlert_pHWarning(1) = _dataform.ud_ph_low.Value

        'ec 이상공급 경보 업다운
        MODULE1.ud_SetAlert_ECWarning(0) = _dataform.ud_ec_high.Value
        MODULE1.ud_SetAlert_ECWarning(1) = _dataform.ud_ec_low.Value

        '유량 이상공급 경보 업다운
        MODULE1.ud_SetAlert_fluxWarning(0) = _dataform.ud_discharge_high.Value
        MODULE1.ud_SetAlert_fluxWarning(1) = _dataform.ud_discharge_low.Value

        MODULE1.ud_SetAlert_ReStart(0) = _dataform.ud_Restart_Time.Value
        MODULE1.ud_SetAlert_ReStart(1) = _dataform.ud_Restart_Count.Value

        'ph값 차이 경보 업다운
        MODULE1.ud_SetAlert_pHValueWarning(0) = _dataform.ud_phValue_distinction.Value

    End Sub
    Private Sub Set_Alert_LocalCheckBoxValueSetting()

        'ph 이상공급 체크박스
        MODULE1.cb_SetAlert_pHWarning(0) = _dataform.cb_Stop_ph.Checked
        MODULE1.cb_SetAlert_pHWarning(1) = _dataform.cb_alam_ph.Checked

        'ec 이상공급 체크박스
        MODULE1.cb_SetAlert_ECWarning(0) = _dataform.cb_Stop_ec.Checked
        MODULE1.cb_SetAlert_ECWarning(1) = _dataform.cb_alam_ec.Checked

        '저수위 경보 체크박스
        MODULE1.cb_SetAlert_LowWaterWarning(0) = _dataform.cb_Stop_lowWater.Checked
        MODULE1.cb_SetAlert_LowWaterWarning(1) = _dataform.cb_alam_lowWater.Checked

        '유량 이상공급 경보 체크박스
        MODULE1.cb_SetAlert_fluxWarning(0) = _dataform.cb_Stop_FluxWarning.Checked
        MODULE1.cb_SetAlert_fluxWarning(1) = _dataform.cb_alam_FluxWarning.Checked

        'pH값 차이 경보 체크박스
        MODULE1.cb_SetAlert_pHValueWarning(0) = _dataform.cb_Stop_phValue_distinction.Checked
        MODULE1.cb_SetAlert_pHValueWarning(1) = _dataform.cb_alam_phValue_distinction.Checked

    End Sub








    Function IntTypeLengthCheck(ByVal data As Integer)

        If data < 10 And data >= 0 Then

            Return "0" + data.ToString
        End If
        Return data.ToString
    End Function
End Module
