Public Module Set_SensorCorrection_Reder
    Dim dataPointList As Dictionary(Of String, Integer) = New Dictionary(Of String, Integer)

    Dim _dataform As Set_Config
    Dim dataList() As String


    Sub Set_SensorCorrection_Reder_Init()

      
        dataPointList.Add("ud_ec_correctionV", 0)
        dataPointList.Add("ud_MaxWatherValueSetting", 1)
        dataPointList.Add("ud_ph_correctionV", 2)
        dataPointList.Add("ud_monitorPh_correctionV", 3)
        dataPointList.Add("ud_solar_correctionV", 4)
        dataPointList.Add("ud_mTemp_correctionV", 5)
        dataPointList.Add("ud_MinWatherValueSetting", 6)
        dataPointList.Add("ud_rTemp_correctionV_A", 7)
        dataPointList.Add("ud_rHumidity_correctionV_A", 8)
        dataPointList.Add("ud_CO2_correctionV_A", 9)
        dataPointList.Add("cb_AutoUpdate", 10) '자동갱신
        'dataPointList.Add("ud_rTemp_correctionV_B", 11)
        'dataPointList.Add("ud_rHumidity_correctionV_B", 12)
        'dataPointList.Add("ud_CO2_correctionV_B", 13)





    End Sub


    Sub DataLoad(ByVal form As Set_Config, ByVal path As String)

        _dataform = form
        Dim data As String = Funtion_FileIO.File_Load(Main, path)
        If data = "" Then
            loadError = loadError & ",s4"
            Return
        End If
        dataList = data.Split(",")


        Try

            Set_SensorCorrection_Reder_Init()

            Set_SensorCorrection_LocalUpDownButtonValueLoad()


            _dataform.ud_ec_correctionV.Value = EtcFuntion.String_Check(DataValue("ud_ec_correctionV"), NullCheckList.doubleValue)

            _dataform.ud_MaxWatherValueSetting.Value = EtcFuntion.String_Check(DataValue("ud_MaxWatherValueSetting"), NullCheckList.intValue)

            Dim phV As String = EtcFuntion.String_Check(DataValue("ud_ph_correctionV"), NullCheckList.doubleValue)
            Dim phV2 As Double = Convert.ToDouble(phV)
            _dataform.ud_ph_correctionV.Value = Math.Round(phV2, 0)


            _dataform.ud_monitorPh_correctionV.Value = EtcFuntion.String_Check(DataValue("ud_monitorPh_correctionV"), NullCheckList.doubleValue)


            _dataform.ud_solar_correctionV.Value = EtcFuntion.String_Check(DataValue("ud_solar_correctionV"), NullCheckList.intValue)


            _dataform.ud_mTemp_correctionV.Value = EtcFuntion.String_Check(DataValue("ud_mTemp_correctionV"), NullCheckList.doubleValue)


            _dataform.ud_MinWatherValueSetting.Value = EtcFuntion.String_Check(DataValue("ud_MinWatherValueSetting"), NullCheckList.intValue)


            _dataform.ud_rTemp_correctionV_A.Value = EtcFuntion.String_Check(DataValue("ud_rTemp_correctionV_A"), NullCheckList.doubleValue)


            _dataform.ud_rHumidity_correctionV_A.Value = EtcFuntion.String_Check(DataValue("ud_rHumidity_correctionV_A"), NullCheckList.intValue)


            _dataform.ud_CO2_correctionV_A.Value = EtcFuntion.String_Check(DataValue("ud_CO2_correctionV_A"), NullCheckList.intValue)
            _dataform.cb_AutoUpdate.Checked = EtcFuntion.String_Check(DataValue("cb_AutoUpdate"), NullCheckList.checkBox)

            '_dataform.ud_rTemp_correctionV_B.Value = EtcFuntion.String_Check(DataValue("ud_rTemp_correctionV_B"), NullCheckList.doubleValue)


            '_dataform.ud_rHumidity_correctionV_B.Value = EtcFuntion.String_Check(DataValue("ud_rHumidity_correctionV_B"), NullCheckList.intValue)


            '_dataform.ud_CO2_correctionV_B.Value = EtcFuntion.String_Check(DataValue("ud_CO2_correctionV_B"), NullCheckList.intValue)

            wt_int = _dataform.ud_MaxWatherValueSetting.Value
        Catch ex As Exception
            loadError = loadError & ",s4"
        End Try

       

    End Sub

    Private Sub Set_SensorCorrection_LocalUpDownButtonValueLoad()

        'ec센서 보정
        MODULE1.ud_SensorCorrenction(0) = EtcFuntion.String_Check(DataValue("ud_ec_correctionV"), NullCheckList.doubleValue)
        '배지함수율 최대값
        MODULE1.ud_SensorCorrenction(1) = EtcFuntion.String_Check(DataValue("ud_MaxWatherValueSetting"), NullCheckList.doubleValue)
        '1번 ph 센서 보정
        MODULE1.ud_SensorCorrenction(2) = EtcFuntion.String_Check(DataValue("ud_ph_correctionV"), NullCheckList.doubleValue)
        '2번 ph 센서 보정
        MODULE1.ud_SensorCorrenction(3) = EtcFuntion.String_Check(DataValue("ud_monitorPh_correctionV"), NullCheckList.doubleValue)
        '일사량 센서 보정
        MODULE1.ud_SensorCorrenction(4) = EtcFuntion.String_Check(DataValue("ud_solar_correctionV"), NullCheckList.intValue)
        '배지 온도 센서 보정
        MODULE1.ud_SensorCorrenction(5) = EtcFuntion.String_Check(DataValue("ud_mTemp_correctionV"), NullCheckList.doubleValue)
        '배지함수율 최소값
        MODULE1.ud_SensorCorrenction(6) = EtcFuntion.String_Check(DataValue("ud_MinWatherValueSetting"), NullCheckList.intValue)
        '실내 온도 센서 보정
        MODULE1.ud_SensorCorrenction(7) = EtcFuntion.String_Check(DataValue("ud_rTemp_correctionV_A"), NullCheckList.doubleValue)
        '실내 습도 센서 보정
        MODULE1.ud_SensorCorrenction(8) = EtcFuntion.String_Check(DataValue("ud_rHumidity_correctionV_A"), NullCheckList.intValue)
        'CO2 센서 보정
        MODULE1.ud_SensorCorrenction(9) = EtcFuntion.String_Check(DataValue("ud_CO2_correctionV_A"), NullCheckList.intValue)

        'MODULE1.ud_SensorCorrenction(10) = EtcFuntion.String_Check(DataValue("ud_rTemp_correctionV_B"), NullCheckList.doubleValue)
        ''실내 습도 센서 보정
        'MODULE1.ud_SensorCorrenction(11) = EtcFuntion.String_Check(DataValue("ud_rHumidity_correctionV_B"), NullCheckList.intValue)
        ''CO2 센서 보정
        'MODULE1.ud_SensorCorrenction(12) = EtcFuntion.String_Check(DataValue("ud_CO2_correctionV_B"), NullCheckList.intValue)
        MODULE1.cb_SetValve(1) = EtcFuntion.String_Check(DataValue("cb_AutoUpdate"), NullCheckList.checkBox)

    End Sub

    Function DataValue(ByVal key As String) As String

        If dataList.Length - 2 >= dataPointList(key) Then
            Return dataList(dataPointList(key))
        End If
        Return ""

    End Function
End Module
