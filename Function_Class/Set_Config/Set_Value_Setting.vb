Public Module Set_Value_Setting


    Dim dataList As List(Of String) = New List(Of String)
    Dim _dataform As Set_Config
    Dim Data As String = ""


    Dim lengthCount As Integer = 0




    Sub dataSave(ByVal form As Set_Config)

        _dataform = form


        Set_Value_LocalCheckBoxValueSetting()
        Set_Value_LocalRadioValueSetting()
        Set_Value_LocalUpDownButtonValueSetting()


        'dataList.Add(_dataform.radio_100.Checked.ToString)
        'dataList.Add(_dataform.radio_150.Checked.ToString)
        'dataList.Add(_dataform.radio_200.Checked.ToString)
        dataList.Add(_dataform.ud_agitator_StartTime.Value)
        dataList.Add(_dataform.ud_agitator_EndTime.Value)
        dataList.Add(_dataform.ud_agitator_PlayTime.Value)
        dataList.Add(_dataform.ud_agitator_StopTime.Value)
        dataList.Add(_dataform.cb_agitator_User.Checked)


        'dataList.Add(_dataform.cb_AutoUpdate.Checked)
        'dataList.Add(ud_SetValve_Wather(0))
        'dataList.Add(ud_SetValve_Weight(0))
        'dataList.Add(ud_SetValve_Wather(1))
        'dataList.Add(ud_SetValve_Weight(1))




        Funtion_FileIO.File_Save(Main, "Set_Value.ini", dataList)

        dataList.Clear()

    End Sub


    Private Sub Set_Value_LocalRadioValueSetting()

        ' 원수펌프 일시정지

    
        ''양액밸브 작동 기준
        'If _dataform.radio_100.Checked = True Then
        '    MODULE1.radio_SetValve(1) = 0
        'ElseIf _dataform.radio_150.Checked = True Then
        '    MODULE1.radio_SetValve(1) = 1
        'Else
        '    MODULE1.radio_SetValve(1) = 2
        'End If

    End Sub

    Private Sub Set_Value_LocalUpDownButtonValueSetting()
  

        ' 교반기 운전시간 설정
        MODULE1.ud_SetValve_agitator(0) = _dataform.ud_agitator_StartTime.Value

        ' 교반기 운전종료 설정
        MODULE1.ud_SetValve_agitator(1) = _dataform.ud_agitator_EndTime.Value

        ' 교반기 작동시간 설정
        MODULE1.ud_SetValve_agitator(2) = _dataform.ud_agitator_PlayTime.Value

        ' 교반기 정지시간 설정
        MODULE1.ud_SetValve_agitator(3) = _dataform.ud_agitator_StopTime.Value


        ''배지 함수율 Tdr
        'MODULE1.ud_SetValve_Wather(0) = _dataform.ud_MaxWatherValue.Value
        'MODULE1.ud_SetValve_Wather(1) = _dataform.ud_MinWatherValueSetting.Value

        ''배지 함수율 무게
        'MODULE1.ud_SetValve_Weight(0) = _dataform.ud_MaxWeightValue.Value
        'MODULE1.ud_SetValve_Weight(1) = _dataform.ud_MinWeightValueSetting.Value


    End Sub

    Private Sub Set_Value_LocalCheckBoxValueSetting()
        ' 교반기 사용 안함 설정
        MODULE1.cb_SetValve(0) = _dataform.cb_agitator_User.Checked
        '배지함수율 자동갱신 체크
        ' MODULE1.cb_SetValve(1) = _dataform.cb_AutoUpdate.Checked

    End Sub






End Module


