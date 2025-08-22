Public Module Set_Alert_Reder
    Dim dataPointList As Dictionary(Of String, Integer) = New Dictionary(Of String, Integer)
    Dim dataList() As String
    Dim _dataform As Set_Config


 


    Sub Set_Alert_Reder_Init()

        dataPointList.Add("radio_pHWarning_Y", 0) 'ph이상공급 Y
        dataPointList.Add("radio_pHWarning_N", 1) 'ph이상공급 N
        dataPointList.Add("ud_ph_high", 2) 'ph 설정값 보다 높게
        dataPointList.Add("ud_ph_low", 3) 'ph 설정값 보다 낮게
        dataPointList.Add("cb_Stop_ph", 4) 'ph이상공급 멈춤
        dataPointList.Add("cb_alam_ph", 5) 'ph이상공급 알람

        dataPointList.Add("radio_ECWarning_Y", 6) 'ec이상공급 Y
        dataPointList.Add("radio_ECWarning_N", 7) 'ec이상공급 N
        dataPointList.Add("ud_ec_high", 8) 'ec 설정값 보다 높게
        dataPointList.Add("ud_ec_low", 9) 'ec 설정값 보다 낮게
        dataPointList.Add("cb_Stop_ec", 10) 'ec이상공급  멈춤
        dataPointList.Add("cb_alam_ec", 11) 'ec이상공급  알람

        dataPointList.Add("radio_LowWaterWarning_Y", 12) '저수위경보 사용
        dataPointList.Add("radio_LowWaterWarning_N", 13) '저수위경보 사용안함
        dataPointList.Add("cb_Stop_lowWater", 14) '저수위경보시 공급중지
        dataPointList.Add("cb_alam_lowWater", 15) '저수위경보 알람

        dataPointList.Add("radio_FluxWarning_Y", 16) '유량이상공급 사용
        dataPointList.Add("radio_FluxWarning_N", 17) '유량이상공급 사용안합
        dataPointList.Add("ud_discharge_high", 18) '유량이상 설정값 보다 높게
        dataPointList.Add("ud_discharge_low", 19) '유량이상 설정값 보다 낮게
        dataPointList.Add("cb_Stop_discharge", 20) '유량이상 시 멈춤
        dataPointList.Add("cb_alam_discharge", 21) '유량이상 시 알람

        dataPointList.Add("radio_ReStart_Y", 22) '공급중지후 재시작 사용
        dataPointList.Add("radio_ReStart_N", 23) '공급중지후 재시작 사용 안함
        dataPointList.Add("ud_Restart_Time", 24) '공급중지 설정 값 
        dataPointList.Add("ud_Restart_Count", 25) '공급중지 설정 값 

        dataPointList.Add("radio_phValue_distinction_Y", 26) 'ph 값 차이 경보
        dataPointList.Add("radio_phValue_distinction_N", 27)
        dataPointList.Add("ud_phValue_distinction", 28) 'ph 차이 값
        dataPointList.Add("cb_Stop_phValue_distinction", 29) 'ph값 차이 이상 시 멈춤
        dataPointList.Add("cb_alam_phValue_distinction", 30) 'ph값 차이 이상 시 알람

        dataPointList.Add("isAlamClearCheck", 31) '전체 경보 해제 사용유무 

 

    End Sub


    Sub DataLoad(ByVal form As Set_Config, ByVal path As String)
        _dataform = form
        Dim data As String = Funtion_FileIO.File_Load(Main, path)

        If data = "" Then
            loadError = loadError & ",s3"
            Return
        End If

        dataList = data.Split(",")

        Try
          

            Set_Alert_Reder_Init()

            Set_Alert_LocalRadioValueLoad()

            Set_Alert_LocalCheckBoxValueLoad()

            Set_Alert_LocalUpDownButtonValueLoad()

            MODULE1.isAlamClearCheck = EtcFuntion.String_Check(DataValue("isAlamClearCheck"), NullCheckList.checkBox)

            Dim Warring As WarringPageEvent = New WarringPageEvent()
           
        Catch ex As Exception
            loadError = loadError & ",s3"
        End Try

      


    End Sub

    Private Sub Set_Alert_LocalRadioValueLoad()
        'ph 이상 공급경보
        If EtcFuntion.String_Check(DataValue("radio_pHWarning_Y"), NullCheckList.checkBox) = True Then
            MODULE1.radio_SetAlert(1) = 0
        Else
            MODULE1.radio_SetAlert(1) = 1
        End If

        'ec 이상 공급경보
        If EtcFuntion.String_Check(DataValue("radio_ECWarning_Y"), NullCheckList.checkBox) = True Then
            MODULE1.radio_SetAlert(0) = 0
        Else
            MODULE1.radio_SetAlert(0) = 1
        End If

        '저수위경보
        If EtcFuntion.String_Check(DataValue("radio_LowWaterWarning_Y"), NullCheckList.checkBox) = True Then
            MODULE1.radio_SetAlert(3) = 0
        Else
            MODULE1.radio_SetAlert(3) = 1
        End If


        '유량 이상공급 경보
        If EtcFuntion.String_Check(DataValue("radio_FluxWarning_Y"), NullCheckList.checkBox) = True Then
            MODULE1.radio_SetAlert(4) = 0
        Else
            MODULE1.radio_SetAlert(4) = 1
        End If

        '공급중지 후 재작동
        If EtcFuntion.String_Check(DataValue("radio_ReStart_Y"), NullCheckList.checkBox) = True Then
            MODULE1.radio_SetAlert(5) = 0
        Else
            MODULE1.radio_SetAlert(5) = 1
        End If


        'ph값 차이 경보
        If EtcFuntion.String_Check(DataValue("radio_phValue_distinction_Y"), NullCheckList.checkBox) = True Then
            MODULE1.radio_SetAlert(2) = 0
        Else
            MODULE1.radio_SetAlert(2) = 1
        End If



    End Sub
    Private Sub Set_Alert_LocalUpDownButtonValueLoad()

        'ph 이상공급 경보 업다운
        MODULE1.ud_SetAlert_pHWarning(0) = EtcFuntion.String_Check(DataValue("ud_ph_high"), NullCheckList.doubleValue)
        MODULE1.ud_SetAlert_pHWarning(1) = EtcFuntion.String_Check(DataValue("ud_ph_low"), NullCheckList.doubleValue)

        'ec 이상공급 경보 업다운
        MODULE1.ud_SetAlert_ECWarning(0) = EtcFuntion.String_Check(DataValue("ud_ec_high"), NullCheckList.doubleValue)
        MODULE1.ud_SetAlert_ECWarning(1) = EtcFuntion.String_Check(DataValue("ud_ec_low"), NullCheckList.doubleValue)

        '유량 이상공급 경보 업다운
        MODULE1.ud_SetAlert_fluxWarning(0) = EtcFuntion.String_Check(DataValue("ud_discharge_high"), NullCheckList.intValue)
        MODULE1.ud_SetAlert_fluxWarning(1) = EtcFuntion.String_Check(DataValue("ud_discharge_low"), NullCheckList.intValue)

        MODULE1.ud_SetAlert_ReStart(0) = EtcFuntion.String_Check(DataValue("ud_Restart_Time"), NullCheckList.intValue)
        MODULE1.ud_SetAlert_ReStart(1) = EtcFuntion.String_Check(DataValue("ud_Restart_Count"), NullCheckList.intValue)

        'ph값 차이 경보 업다운
        MODULE1.ud_SetAlert_pHValueWarning(0) = EtcFuntion.String_Check(DataValue("ud_phValue_distinction"), NullCheckList.doubleValue)

    End Sub
    Private Sub Set_Alert_LocalCheckBoxValueLoad()

        'ph 이상공급 체크박스
        MODULE1.cb_SetAlert_pHWarning(0) = EtcFuntion.String_Check(DataValue("cb_Stop_ph"), NullCheckList.checkBox)
        MODULE1.cb_SetAlert_pHWarning(1) = EtcFuntion.String_Check(DataValue("cb_alam_ph"), NullCheckList.checkBox)

        'ec 이상공급 체크박스
        MODULE1.cb_SetAlert_ECWarning(0) = EtcFuntion.String_Check(DataValue("cb_Stop_ec"), NullCheckList.checkBox)
        MODULE1.cb_SetAlert_ECWarning(1) = EtcFuntion.String_Check(DataValue("cb_alam_ec"), NullCheckList.checkBox)

        '저수위 경보 체크박스
        MODULE1.cb_SetAlert_LowWaterWarning(0) = EtcFuntion.String_Check(DataValue("cb_Stop_lowWater"), NullCheckList.checkBox)
        MODULE1.cb_SetAlert_LowWaterWarning(1) = EtcFuntion.String_Check(DataValue("cb_alam_lowWater"), NullCheckList.checkBox)

        '유량 이상공급 경보 체크박스
        MODULE1.cb_SetAlert_fluxWarning(0) = EtcFuntion.String_Check(DataValue("cb_Stop_discharge"), NullCheckList.checkBox)
        MODULE1.cb_SetAlert_fluxWarning(1) = EtcFuntion.String_Check(DataValue("cb_alam_discharge"), NullCheckList.checkBox)

        'pH값 차이 경보 체크박스
        MODULE1.cb_SetAlert_pHValueWarning(0) = EtcFuntion.String_Check(DataValue("cb_Stop_phValue_distinction"), NullCheckList.checkBox)
        MODULE1.cb_SetAlert_pHValueWarning(1) = EtcFuntion.String_Check(DataValue("cb_alam_phValue_distinction"), NullCheckList.checkBox)

    End Sub

    Function DataValue(ByVal key As String) As String

        If dataList.Length - 2 >= dataPointList(key) Then
            Return dataList(dataPointList(key))
        End If
        Return ""
    End Function
    Sub Radio_Check(ByRef radiobtn As SmartX.SmartRadioButton, ByRef isCheck As Boolean)

        If isCheck = True Then
            radiobtn.Checked = True

        End If

    End Sub
End Module

