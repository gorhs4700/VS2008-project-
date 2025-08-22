Public Module Set_SensorCorrection_Setting
    Dim dataList As List(Of String) = New List(Of String)
    Dim _dataform As Set_Config
    Dim Data As String = ""


    Dim lengthCount As Integer = 0




    Sub dataSave(ByVal form As Set_Config)

        _dataform = form

        Set_SensorCorrection_LocalUpDownButtonValueSetting()

        dataList.Add(_dataform.ud_ec_correctionV.Value)
        dataList.Add(_dataform.ud_MaxWatherValueSetting.Value)
        dataList.Add(_dataform.ud_ph_correctionV.Value)
        dataList.Add(_dataform.ud_monitorPh_correctionV.Value)
        dataList.Add(_dataform.ud_solar_correctionV.Value)
        dataList.Add(_dataform.ud_mTemp_correctionV.Value)
        dataList.Add(_dataform.ud_MinWatherValueSetting.Value)
        dataList.Add(_dataform.ud_rTemp_correctionV_A.Value)
        dataList.Add(_dataform.ud_rHumidity_correctionV_A.Value)
        dataList.Add(_dataform.ud_CO2_correctionV_A.Value)
        dataList.Add(_dataform.cb_AutoUpdate.Checked)
        '    dataList.Add(_dataform.ud_rTemp_correctionV_B.Value)
        '   dataList.Add(_dataform.ud_rHumidity_correctionV_B.Value)
        '  dataList.Add(_dataform.ud_CO2_correctionV_B.Value)
        dataList.Add(0)
        dataList.Add(0)
        dataList.Add(0)


        Funtion_FileIO.File_Save(Main, "Set_SensorCorrection.ini", dataList)

        dataList.Clear()

    End Sub


    Private Sub Set_SensorCorrection_LocalUpDownButtonValueSetting()

        'ec센서 보정
        MODULE1.ud_SensorCorrenction(0) = _dataform.ud_ec_correctionV.Value
        '배지함수율 최대
        MODULE1.ud_SensorCorrenction(1) = _dataform.ud_MaxWatherValueSetting.Value
        '1번 ph 센서 보정
        MODULE1.ud_SensorCorrenction(2) = _dataform.ud_ph_correctionV.Value
        '2번 ph 센서 보정
        MODULE1.ud_SensorCorrenction(3) = _dataform.ud_monitorPh_correctionV.Value
        '일사량 센서 보정
        MODULE1.ud_SensorCorrenction(4) = _dataform.ud_solar_correctionV.Value
        '배지 온도 센서 보정
        MODULE1.ud_SensorCorrenction(5) = _dataform.ud_mTemp_correctionV.Value
        '배지 함수율 최소
        MODULE1.ud_SensorCorrenction(6) = _dataform.ud_MinWatherValueSetting.Value
        '실내 온도 센서 보정
        MODULE1.ud_SensorCorrenction(7) = _dataform.ud_rTemp_correctionV_A.Value
        '실내 습도 센서 보정
        MODULE1.ud_SensorCorrenction(8) = _dataform.ud_rHumidity_correctionV_A.Value
        'CO2 센서 보정
        MODULE1.ud_SensorCorrenction(9) = _dataform.ud_CO2_correctionV_A.Value
        ''실내 온도 센서 보정B
        'MODULE1.ud_SensorCorrenction(10) = _dataform.ud_rTemp_correctionV_B.Value
        ''실내 습도 센서 보정B
        'MODULE1.ud_SensorCorrenction(11) = _dataform.ud_rHumidity_correctionV_B.Value
        ''CO2 센서 보정B
        'MODULE1.ud_SensorCorrenction(12) = _dataform.ud_CO2_correctionV_B.Value

        MODULE1.cb_SetValve(1) = _dataform.cb_AutoUpdate.Checked
        '배지 함수율 Tdr
        'MODULE1.ud_SetValve_Wather(0) = _dataform.ud_MaxWatherValue.Value
        'MODULE1.ud_SetValve_Wather(1) = _dataform.ud_MinWatherValueSetting.Value

        ''배지 함수율 무게
        'MODULE1.ud_SetValve_Weight(0) = _dataform.ud_MaxWeightValue.Value
        'MODULE1.ud_SetValve_Weight(1) = _dataform.ud_MinWeightValueSetting.Value

        wt_int = MODULE1.ud_SensorCorrenction(1)
    End Sub






  
End Module
