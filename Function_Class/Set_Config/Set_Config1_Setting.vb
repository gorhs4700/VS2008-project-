Public Module Set_Config1_Setting


    Dim dataList As List(Of String) = New List(Of String)
    Dim _dataform As Set_Config
    Dim Data As String = ""


    Dim lengthCount As Integer = 0

 


    Sub dataSave(ByVal form As Set_Config)

        _dataform = form

        DataSetting(_dataform)
        Set_Config1_LocalCheckBoxValueSetting()
        Set_Config1_LocalComboValueSetting()
        Set_Config1_LocalDateValueSetting()
        Set_Config1_LocalRadioButtonValueSetting()
        Set_Config1_LocalUpDownButtonValueSetting()
        Set_Config1_LocalEtcSetting()


        'dataList.Add(_dataform.radio_Area1.Checked.ToString) '1지역관수
        dataList.Add("0")

        'dataList.Add(_dataform.radio_Area2.Checked.ToString) '2지역관수
        dataList.Add(_dataform.cb_AreaControl.Checked.ToString)
        dataList.Add(_dataform.ud_Area2_1_cnt.Value)
        dataList.Add(_dataform.ud_Area2_2_cnt.Value)

        dataList.Add(_dataform.ud_Line_1_cnt.Value) '라인수

        dataList.Add(_dataform.radio_Aline_1.Checked.ToString) 'A라인 용도

        dataList.Add(_dataform.radio_Bline_1.Checked.ToString) 'B라인 용도

        dataList.Add(_dataform.radio_Cline_1.Checked.ToString) 'C라인 용도
        dataList.Add(_dataform.radio_Cline_2.Checked.ToString) 'C라인 용도

        dataList.Add(_dataform.radio_Dline_1.Checked.ToString) 'D라인 용도
        dataList.Add(_dataform.radio_Dline_2.Checked.ToString)
        dataList.Add(_dataform.radio_Dline_3.Checked.ToString)
        dataList.Add(_dataform.radio_Dline_4.Checked.ToString)

        dataList.Add(_dataform.radio_Eline_1.Checked.ToString) 'E라인 용도
        dataList.Add(_dataform.radio_Eline_2.Checked.ToString)
        dataList.Add(_dataform.radio_Eline_3.Checked.ToString)

        dataList.Add(_dataform.datepicker_plantDate.Value.ToString) '작물 정식일자
        dataList.Add(_dataform.datepicker_harvestDate.Value.ToString) '종료 예상일자

        dataList.Add(0) '재배작물

        dataList.Add(_dataform.radio_FlowMeter_Y.Checked.ToString) ' 유량계
        dataList.Add(_dataform.radio_FlowMeter_N.Checked.ToString)

        dataList.Add("0") '퇴수밸브
        dataList.Add("0")

        dataList.Add(_dataform.radio_Insolation_Y.Checked.ToString) ' 일사량
        dataList.Add(_dataform.radio_Insolation_N.Checked.ToString)


        dataList.Add(_dataform.radio_decimapoint_1.Checked.ToString) '자리수 표시
        dataList.Add(_dataform.radio_decimapoint_2.Checked.ToString)

        dataList.Add(_dataform.radio_supply_min.Checked.ToString) '공급단위시간
        dataList.Add(_dataform.radio_supply_sec.Checked.ToString)

        dataList.Add(_dataform.radio_SupplyCycle_1.Checked.ToString) 'ph센서
        dataList.Add(_dataform.radio_SupplyCycle_2.Checked.ToString)

        dataList.Add(_dataform.radio_monitorPhSensor_Y.Checked.ToString) '모니터용 ph센서
        dataList.Add(_dataform.radio_monitorPhSensor_N.Checked.ToString)

        '주변센서
        dataList.Add(_dataform.cb_sensor_1.Checked.ToString)
        dataList.Add(_dataform.cb_sensor_2.Checked.ToString)
        dataList.Add(_dataform.cb_sensor_3.Checked.ToString)
        ' dataList.Add(_dataform.cb_sensor_3_T_A.Checked.ToString)

        dataList.Add(_dataform.radio_sensor_1.Checked.ToString)
        dataList.Add(_dataform.radio_sensor_2.Checked.ToString)


        '배양액 공급량
        dataList.Add(_dataform.radio_100.Checked.ToString)
        dataList.Add(_dataform.radio_150.Checked.ToString)
        dataList.Add(_dataform.radio_200.Checked.ToString)

        dataList.Add(_dataform.ud_supplyInterval.Value.ToString)
        'dataList.Add(_dataform.cb_sensor_1_B.Checked.ToString)
        'dataList.Add(_dataform.cb_sensor_2_B.Checked.ToString)
        'dataList.Add(_dataform.cb_sensor_3_W_B.Checked.ToString)



        Funtion_FileIO.File_Save(Main, "Set_Config1.ini", dataList)

        dataList.Clear()

    End Sub


    Private Sub Set_Config1_LocalRadioButtonValueSetting()


        ' 공급지역 라디오 버튼 0
        'If _dataform.radio_Area1.Checked = True Then
        '    MODULE1.radio_SetBase(0) = 0
        'Else
        '    MODULE1.radio_SetBase(0) = 1
        'End If

        MODULE1.cb_SetBaseAreaControl = _dataform.cb_AreaControl.Checked

        '양액 주입 라인 A 라인 라디오 버튼 1
        MODULE1.radio_SetBase(0) = 0

        '양액 주입 라인 B 라인 라디오 버튼 2
        MODULE1.radio_SetBase(1) = 0

        '양액 주입 라인 C 라인 라디오 버튼 3
        If _dataform.radio_Cline_1.Checked = True Then
            MODULE1.radio_SetBase(2) = 0
        ElseIf _dataform.radio_Cline_2.Checked = True Then
            MODULE1.radio_SetBase(2) = 1
        Else
            MODULE1.radio_SetBase(2) = 2
        End If

        '양액 주입 라인 D 라인 라디오 버튼 4
        If _dataform.radio_Dline_1.Checked = True Then
            MODULE1.radio_SetBase(3) = 0
        ElseIf _dataform.radio_Dline_2.Checked = True Then
            MODULE1.radio_SetBase(3) = 1
        ElseIf _dataform.radio_Dline_3.Checked = True Then
            MODULE1.radio_SetBase(3) = 2
        ElseIf _dataform.radio_Dline_3.Checked = True Then
            MODULE1.radio_SetBase(3) = 3
        Else
            MODULE1.radio_SetBase(3) = 4
        End If

        '양액 주입 라인 E 라인 라디오 버튼 5
        If _dataform.radio_Eline_1.Checked = True Then
            MODULE1.radio_SetBase(4) = 0
        ElseIf _dataform.radio_Eline_2.Checked = True Then
            MODULE1.radio_SetBase(4) = 1
        ElseIf _dataform.radio_Eline_3.Checked = True Then
            MODULE1.radio_SetBase(4) = 2
        Else
            MODULE1.radio_SetBase(4) = 3
        End If

        '유량계 라디오 버튼 6
        If _dataform.radio_FlowMeter_Y.Checked = True Then
            MODULE1.radio_SetBase(5) = 0
        Else
            MODULE1.radio_SetBase(5) = 1
        End If

        ''퇴수밸브 라디오 버튼 7
        'If _dataform.radio_OutWaterValve_Y.Checked = True Then
        '    MODULE1.radio_SetBase(6) = 0
        'Else
        '    MODULE1.radio_SetBase(6) = 1
        'End If

        '일사량 센서 라디오 버튼 8
        If _dataform.radio_Insolation_Y.Checked = True Then
            MODULE1.radio_SetBase(7) = 0
        Else
            MODULE1.radio_SetBase(7) = 1
        End If

        '소수점 이하 라디오 버튼 9
        If _dataform.radio_decimapoint_1.Checked = True Then
            MODULE1.radio_SetBase(8) = 0
        Else
            MODULE1.radio_SetBase(8) = 1
        End If

        '공급시간 단위 라디오 버튼 10
        If _dataform.radio_supply_min.Checked = True Then
            MODULE1.radio_SetBase(9) = 0
        Else
            MODULE1.radio_SetBase(9) = 1
        End If

        'ph센서 모델 라디오 버튼 11
        If _dataform.radio_SupplyCycle_1.Checked = True Then
            MODULE1.radio_SetBase(10) = 0
            supplyInterval = 0             '몇일 간격 공급  초기화
            supplyInterval_End = 0
            fewday_stop = False
            main_ebt = "공급 대기중"
        Else
            MODULE1.radio_SetBase(10) = 1
            supplyInterval = 0 '_dataform.ud_supplyInterval.Value '몇일 간격 공급 데이터
            supplyInterval_End = 0
            fewday_stop = False
            main_ebt = "공급 대기중"
        End If

        ''모니터용 ph센서 모델 라디오 버튼 12
        If _dataform.radio_monitorPhSensor_Y.Checked = True Then
            MODULE1.radio_SetBase(11) = 0
        Else
            MODULE1.radio_SetBase(11) = 1
        End If

        '주변장치 라디오 버튼 12
        If _dataform.radio_sensor_1.Checked = True Then
            MODULE1.radio_SetBase(12) = 0
        ElseIf _dataform.radio_sensor_2.Checked Then
            MODULE1.radio_SetBase(12) = 1
        Else
            MODULE1.radio_SetBase(12) = 2
        End If


        '양액밸브 작동 기준
        If _dataform.radio_100.Checked = True Then
            MODULE1.radio_SetValve(1) = 0
        ElseIf _dataform.radio_150.Checked = True Then
            MODULE1.radio_SetValve(1) = 1
        Else
            MODULE1.radio_SetValve(1) = 2
        End If



    End Sub
    Private Sub Set_Config1_LocalCheckBoxValueSetting()
        '' 주변장치 실내 환경센서노드 체크박스
        'MODULE1.cb_SetBase_A(0) = _dataform.cb_sensor_1.Checked

        '' 주변장치 배엑 측정센서노드 체크박스
        'MODULE1.cb_SetBase_A(1) = _dataform.cb_sensor_2.Checked

        'If _dataform.cb_sensor_3_W_A.Checked = True Or _dataform.cb_sensor_3_T_A.Checked = True Then
        '    MODULE1.cb_SetBase_A(2) = True
        'Else
        '    MODULE1.cb_SetBase_A(2) = False
        'End If

        'cb_SetBase_B(0) = _dataform.cb_sensor_1_B.Checked
        'cb_SetBase_B(1) = _dataform.cb_sensor_2_B.Checked
        'cb_SetBase_B(2) = _dataform.cb_sensor_3_W_B.Checked
        ' 주변장치 실내 환경센서노드 체크박스
        MODULE1.cb_SetBase(0) = _dataform.cb_sensor_1.Checked

        ' 주변장치 배엑 측정센서노드 체크박스
        MODULE1.cb_SetBase(1) = _dataform.cb_sensor_2.Checked

        ' 주변장치 배지온도.수분 측정장치노드 체크박스
        MODULE1.cb_SetBase(2) = _dataform.cb_sensor_3.Checked

        ' 주변장치 배지온도.수분 측정장치노드 체크박스

    End Sub
    Private Sub Set_Config1_LocalUpDownButtonValueSetting()
        '공급 지역 1 업다운 버튼
        '  MODULE1.ud_SetBase(0) = _dataform.ud_Area1_1_cnt.Value

        '공급 지역 2-1 업다운 버튼
        MODULE1.ud_SetBase(1) = _dataform.ud_Area2_1_cnt.Value

        '공급 지역 2-2 업다운 버튼
        MODULE1.ud_SetBase(2) = _dataform.ud_Area2_2_cnt.Value

        '양액 주입라인 라인 수량 업다운 버튼
        MODULE1.ud_SetBase(3) = _dataform.ud_Line_1_cnt.Value
        ud_SetBase(4) = _dataform.ud_supplyInterval.Value
    End Sub
    Private Sub Set_Config1_LocalDateValueSetting()

        '작물 정식일자
        MODULE1.date_SetBase(0) = _dataform.datepicker_plantDate.Value

        '종료 예상일자
        MODULE1.date_SetBase(1) = _dataform.datepicker_harvestDate.Value

    End Sub
    Private Sub Set_Config1_LocalComboValueSetting()

        '재배작물 콤보박스
        ' MODULE1.combo_SetBase(0) = _dataform.cb_crop.SelectedIndex

    End Sub

    Private Sub Set_Config1_LocalEtcSetting()
        If MODULE1.radio_SetBase(3) = 0 And MODULE1.radio_SetBase(4) = 0 Then
            MODULE1.etc_SetBase = True
        Else
            MODULE1.etc_SetBase = False
        End If


    End Sub


    Sub DataSetting(ByVal form As Set_Config)
        _dataform = form







        If Base_SettingValue.AreaSetting <> _dataform.cb_AreaControl.Checked Or _
        Base_SettingValue.Area2 <> Convert.ToInt32(_dataform.ud_Area2_1_cnt.Value) Or Base_SettingValue.Area3 <> Convert.ToInt32(_dataform.ud_Area2_2_cnt.Value) Then
            areaSupplyChangeCheck = True
        Else
            areaSupplyChangeCheck = False
        End If

        If _dataform.cb_AreaControl.Checked = True And 12 < _dataform.ud_Area2_1_cnt.Value + _dataform.ud_Area2_2_cnt.Value Then
            '  _dataform.ud_Area2_1_cnt.Value = _dataform.ud_Area1_1_cnt.Value
            _dataform.ud_Area2_2_cnt.Value = 0
        End If



        Base_SettingValue.AreaSetting = _dataform.cb_AreaControl.Checked
        '  Base_SettingValue.Area1 = Convert.ToInt32(_dataform.ud_Area1_1_cnt.Value)
        Base_SettingValue.Area2 = Convert.ToInt32(_dataform.ud_Area2_1_cnt.Value)
        Base_SettingValue.Area3 = Convert.ToInt32(_dataform.ud_Area2_2_cnt.Value)



        If _dataform.radio_Dline_1.Checked = True Then
            Base_SettingValue.ALineValue = LineType.ec
        ElseIf _dataform.radio_Dline_2.Checked = True Then
            Base_SettingValue.DLineValue = LineType.ph
        ElseIf _dataform.radio_Dline_2.Checked = True Then
            Base_SettingValue.DLineValue = LineType.Etc
        Else
            Base_SettingValue.DLineValue = LineType.notUsed
        End If


        If _dataform.radio_Eline_1.Checked = True Then
            Base_SettingValue.ELineValue = LineType.ec
        ElseIf _dataform.radio_Eline_2.Checked = True Then
            Base_SettingValue.ELineValue = LineType.Etc
        Else
            Base_SettingValue.ELineValue = LineType.notUsed
        End If




    End Sub





    Function IntTypeLengthCheck(ByVal data As Integer)

        If data < 10 And data >= 0 Then

            Return "0" + data.ToString
        End If
        Return data.ToString
    End Function
End Module


