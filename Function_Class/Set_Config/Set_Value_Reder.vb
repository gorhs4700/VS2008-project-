Public Module Set_Value_Reder
    Dim dataPointList As Dictionary(Of String, Integer) = New Dictionary(Of String, Integer)
    Dim dataList() As String
    Dim _dataform As Set_Config


 



    Sub Set_Value_Init()

    
        'dataPointList.Add("radio_100", 0) '양액밸브 작동 기준 100
        'dataPointList.Add("radio_150", 1) '양액밸브 작동 기준 150
        'dataPointList.Add("radio_200", 2) '양액밸브 작동 기준 200
        dataPointList.Add("ud_agitator_StartTime", 0) '교반기 운전시작
        dataPointList.Add("ud_agitator_EndTime", 1) '교반기 운전종료
        dataPointList.Add("ud_agitator_PlayTime", 2) '교반기 작동시간 
        dataPointList.Add("ud_agitator_StopTime", 3) '교반기 작동시간 
        dataPointList.Add("cb_agitator_User", 4) '교반기 사용 유무
        ' dataPointList.Add("cb_AutoUpdate", 5) '자동갱신
        'dataPointList.Add("ud_SetValve_Wather", 6) '배지 최대무게
        'dataPointList.Add("ud_SetValve_Weight", 7) '배지 최소 무게 설정
        'dataPointList.Add("ud_SetValve_WatherSettingValue", 8) '배지 최대수분
        'dataPointList.Add("ud_SetValve_WeightSettingValue", 9) '배지 최소 수분


    End Sub


    Sub DataLoad(ByVal form As Set_Config, ByVal path As String)

        _dataform = form
        Dim data As String = Funtion_FileIO.File_Load(Main, path)
        If data = "" Then
            loadError = loadError & ",s2"
            Return
        End If
        dataList = data.Split(",")

        Try
            Set_Value_Init()
            Set_Value_LocalRadioValueLoad()
            Set_Value_LocalCheckBoxValueLoad()
            Set_Value_LocalUpDownButtonValueLoad()


            'Radio_Check(_dataform.radio_100, EtcFuntion.String_Check(DataValue("radio_100"), NullCheckList.checkBox))
            'Radio_Check(_dataform.radio_150, EtcFuntion.String_Check(DataValue("radio_150"), NullCheckList.checkBox))
            'Radio_Check(_dataform.radio_200, EtcFuntion.String_Check(DataValue("radio_200"), NullCheckList.checkBox))
            _dataform.ud_agitator_StartTime.Value = EtcFuntion.String_Check(DataValue("ud_agitator_StartTime"), NullCheckList.intValue)
            _dataform.ud_agitator_EndTime.Value = EtcFuntion.String_Check(DataValue("ud_agitator_EndTime"), NullCheckList.intValue)
            _dataform.ud_agitator_PlayTime.Value = EtcFuntion.String_Check(DataValue("ud_agitator_PlayTime"), NullCheckList.intValue)
            _dataform.ud_agitator_StopTime.Value = EtcFuntion.String_Check(DataValue("ud_agitator_StopTime"), NullCheckList.intValue)
            _dataform.cb_agitator_User.Checked = EtcFuntion.String_Check(DataValue("cb_agitator_User"), NullCheckList.checkBox)

            '    _dataform.cb_AutoUpdate.Checked = EtcFuntion.String_Check(DataValue("cb_AutoUpdate"), NullCheckList.checkBox)
            '_dataform.ud_MaxWeightValue.fValue = EtcFuntion.String_Check(DataValue("ud_MaxWeightValue"), NullCheckList.doubleValue)
            ' _dataform.ud_MinWeightValueSetting.fValue = EtcFuntion.String_Check(DataValue("ud_MinWeightValueSetting"), NullCheckList.doubleValue)
            '_dataform.ud_MaxWatherValue.Value = EtcFuntion.String_Check(DataValue("ud_MaxWatherValue"), NullCheckList.doubleValue)
            ' _dataform.ud_MinWatherValueSetting.Value = EtcFuntion.String_Check(DataValue("ud_MinWatherValueSetting"), NullCheckList.doubleValue)

        Catch ex As Exception
            loadError = loadError & ",s2"
        End Try

    

    End Sub

    Private Sub Set_Value_LocalRadioValueLoad()

        
        ''양액밸브 작동 기준
        'If EtcFuntion.String_Check(DataValue("radio_100"), NullCheckList.checkBox) = True Then
        '    MODULE1.radio_SetValve(1) = 0
        'ElseIf EtcFuntion.String_Check(DataValue("radio_150"), NullCheckList.checkBox) = True Then
        '    MODULE1.radio_SetValve(1) = 1
        'Else
        '    MODULE1.radio_SetValve(1) = 2
        'End If

    End Sub

    Private Sub Set_Value_LocalUpDownButtonValueLoad()

     

        ' 교반기 운전시간 설정
        MODULE1.ud_SetValve_agitator(0) = EtcFuntion.String_Check(DataValue("ud_agitator_StartTime"), NullCheckList.intValue)

        ' 교반기 운전종료 설정
        MODULE1.ud_SetValve_agitator(1) = EtcFuntion.String_Check(DataValue("ud_agitator_EndTime"), NullCheckList.intValue)

        ' 교반기 작동시간 설정
        MODULE1.ud_SetValve_agitator(2) = EtcFuntion.String_Check(DataValue("ud_agitator_PlayTime"), NullCheckList.intValue)

        ' 교반기 정지시간 설정
        MODULE1.ud_SetValve_agitator(3) = EtcFuntion.String_Check(DataValue("ud_agitator_StopTime"), NullCheckList.intValue)



        ''배지 함수율 Tdr
        'MODULE1.ud_SetValve_Wather(0) = EtcFuntion.String_Check(DataValue("ud_SetValve_Wather"), NullCheckList.intValue)
        'MODULE1.ud_SetValve_Wather(1) = EtcFuntion.String_Check(DataValue("ud_SetValve_WatherSettingValue"), NullCheckList.intValue)

        ''배지 함수율 무게
        'MODULE1.ud_SetValve_Weight(0) = EtcFuntion.String_Check(DataValue("ud_SetValve_Weight"), NullCheckList.doubleValue)
        'MODULE1.ud_SetValve_Weight(1) = EtcFuntion.String_Check(DataValue("ud_SetValve_WeightSettingValue"), NullCheckList.doubleValue)


    End Sub

    Private Sub Set_Value_LocalCheckBoxValueLoad()
        ' 교반기 사용 안함 설정
        MODULE1.cb_SetValve(0) = EtcFuntion.String_Check(DataValue("cb_agitator_User"), NullCheckList.checkBox)
        '  MODULE1.cb_SetValve(1) = EtcFuntion.String_Check(DataValue("cb_AutoUpdate"), NullCheckList.checkBox)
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
