Public Module Set_Config1_Reder

    Dim dataPointList As Dictionary(Of String, Integer) = New Dictionary(Of String, Integer)
    Dim dataList() As String
    Dim _dataform As Set_Config









    Sub Set_Config1_Init()

        'dataPointList.Add("radio_Area1", 0) '1지역관수
        dataPointList.Add("ud_Area1_1_cnt", 0)

        dataPointList.Add("cb_AreaControl", 1) '2지역관수
        dataPointList.Add("ud_Area2_1_cnt", 2)

        dataPointList.Add("ud_Area2_2_cnt", 3)


        dataPointList.Add("ud_Line_1_cnt", 4) '라인 수

        dataPointList.Add("radio_Aline_1", 5) 'A라인 용도



        dataPointList.Add("radio_Bline_1", 6) 'B라인 용도



        dataPointList.Add("radio_Cline_1", 7) 'C라인 용도
        dataPointList.Add("radio_Cline_2", 8) 'C라인 용도




        dataPointList.Add("radio_Dline_1", 9) 'D라인
        dataPointList.Add("radio_Dline_2", 10)
        dataPointList.Add("radio_Dline_3", 11)
        dataPointList.Add("radio_Dline_4", 12)


        dataPointList.Add("radio_Eline_1", 13) 'E라인 
        dataPointList.Add("radio_Eline_2", 14)
        dataPointList.Add("radio_Eline_3", 15)

        dataPointList.Add("datepicker_plantDate", 16) '작물 정식일자
        dataPointList.Add("datepicker_harvestDate", 17) '종료 예상일자


        dataPointList.Add("cb_crop", 18) '재배작물

        dataPointList.Add("radio_FlowMeter_Y", 19) ' 유량계
        dataPointList.Add("radio_FlowMeter_N", 20)

        dataPointList.Add("radio_OutWaterValve_Y", 21) '퇴수밸브
        dataPointList.Add("radio_OutWaterValve_N", 22)

        dataPointList.Add("radio_Insolation_Y", 23) '일사량
        dataPointList.Add("radio_Insolation_N", 24)


        dataPointList.Add("radio_decimapoint_1", 25) '자리수 표시
        dataPointList.Add("radio_decimapoint_2", 26)

        dataPointList.Add("radio_supply_min", 27) '공급단위시간
        dataPointList.Add("radio_supply_sec", 28)

        dataPointList.Add("radio_pHsensor_1", 29) 'pH센서
        dataPointList.Add("radio_pHsensor_2", 30)

        dataPointList.Add("radio_monitorPhSensor_Y", 31) ' 모니터 ph센서
        dataPointList.Add("radio_monitorPhSensor_N", 32)

        '주변센서
        dataPointList.Add("cb_sensor_1", 33)
        dataPointList.Add("cb_sensor_2", 34)
        dataPointList.Add("cb_sensor_3", 35)


        dataPointList.Add("radio_sensor_1", 36)
        dataPointList.Add("radio_sensor_2", 37)

        '배양액 공급량
        dataPointList.Add("radio_100", 38) '양액밸브 작동 기준 100
        dataPointList.Add("radio_150", 39) '양액밸브 작동 기준 150
        dataPointList.Add("radio_200", 40) '양액밸브 작동 기준 200
        dataPointList.Add("supplyInterval", 41) '몇일 간격 데이터

        'dataPointList.Add("cb_sensor_1_B", 41)
        'dataPointList.Add("cb_sensor_2_B", 42)
        'dataPointList.Add("cb_sensor_3_W_B", 43)
    End Sub


    Sub DataLoad(ByVal form As Set_Config, ByVal path As String)

        _dataform = form



        Dim data As String = Funtion_FileIO.File_Load(Main, path) 'textTset10 'Funtion_FileIO.File_Load(Main, path)

   
        '    Dim data As String = textTset10




        '
        ' FileLodeTest(Main, path)
        If data = "" Then
            loadError = loadError & ",s1"
            Return
        End If
        dataList = data.Split(",")


        Try

            Set_Config1_Init()

            Set_Config1_LocalCheckBoxValueLoad()

            Set_Config1_LocalComboValueLoad()

            Set_Config1_LocalDateValueLoad()

            Set_Config1_LocalRadioButtonValueLoad()

            Set_Config1_LocalUpDownButtonValueLoad()

            Set_Config1_LocalEtcSettingLoad()



            ' Radio_Check(_dataform.radio_Area1, EtcFuntion.String_Check(DataValue("radio_Area1"), NullCheckList.checkBox))   ' 1구역

            ' _dataform.ud_Area1_1_cnt.Value = EtcFuntion.String_Check(DataValue("ud_Area1_1_cnt"), NullCheckList.intValue)


            'Radio_Check(_dataform.radio_Area2, EtcFuntion.String_Check(DataValue("radio_Area2"), NullCheckList.checkBox))         ' 1구역

            _dataform.cb_AreaControl.Checked = EtcFuntion.String_Check(DataValue("cb_AreaControl"), NullCheckList.checkBox)
            _dataform.ud_Area2_1_cnt.Value = EtcFuntion.String_Check(DataValue("ud_Area2_1_cnt"), NullCheckList.intValue)
            _dataform.ud_Area2_2_cnt.Value = EtcFuntion.String_Check(DataValue("ud_Area2_2_cnt"), NullCheckList.intValue)


            _dataform.ud_Line_1_cnt.Value = EtcFuntion.String_Check(DataValue("ud_Line_1_cnt"), NullCheckList.intValue) ' 라인 수

            Radio_Check(_dataform.radio_Aline_1, EtcFuntion.String_Check(DataValue("radio_Aline_1"), NullCheckList.checkBox))
            Radio_Check(_dataform.radio_Bline_1, EtcFuntion.String_Check(DataValue("radio_Bline_1"), NullCheckList.checkBox))
            Radio_Check(_dataform.radio_Cline_1, EtcFuntion.String_Check(DataValue("radio_Cline_1"), NullCheckList.checkBox))
            Radio_Check(_dataform.radio_Cline_2, EtcFuntion.String_Check(DataValue("radio_Cline_2"), NullCheckList.checkBox))




            Radio_Check(_dataform.radio_Dline_1, EtcFuntion.String_Check(DataValue("radio_Dline_1"), NullCheckList.checkBox))
            Radio_Check(_dataform.radio_Dline_2, EtcFuntion.String_Check(DataValue("radio_Dline_2"), NullCheckList.checkBox))
            Radio_Check(_dataform.radio_Dline_3, EtcFuntion.String_Check(DataValue("radio_Dline_3"), NullCheckList.checkBox))
            Radio_Check(_dataform.radio_Dline_4, EtcFuntion.String_Check(DataValue("radio_Dline_4"), NullCheckList.checkBox))


            Radio_Check(_dataform.radio_Eline_1, EtcFuntion.String_Check(DataValue("radio_Eline_1"), NullCheckList.checkBox))
            Radio_Check(_dataform.radio_Eline_2, EtcFuntion.String_Check(DataValue("radio_Eline_2"), NullCheckList.checkBox))
            Radio_Check(_dataform.radio_Eline_3, EtcFuntion.String_Check(DataValue("radio_Eline_3"), NullCheckList.checkBox))

            If _dataform.ud_Line_1_cnt.Value = 2 Then
                _dataform.radio_Cline_1.Checked = False
                _dataform.radio_Dline_1.Checked = False
                _dataform.radio_Eline_1.Checked = False
            ElseIf _dataform.ud_Line_1_cnt.Value = 3 Then
                _dataform.radio_Dline_1.Checked = False
                _dataform.radio_Eline_1.Checked = False
            ElseIf _dataform.ud_Line_1_cnt.Value = 4 Then
                _dataform.radio_Eline_3.Checked = False
            End If

            _dataform.datepicker_plantDate.Value = EtcFuntion.String_Check(DataValue("datepicker_plantDate"), NullCheckList.dateValue) ' 작물 정식일자
            _dataform.datepicker_harvestDate.Value = EtcFuntion.String_Check(DataValue("datepicker_harvestDate"), NullCheckList.dateValue) ' 종료 예상일자

            '  _dataform.cb_crop.SelectedIndex = EtcFuntion.String_Check(DataValue("cb_crop"), NullCheckList.intValue) ' 재배작물

            Radio_Check(_dataform.radio_FlowMeter_Y, EtcFuntion.String_Check(DataValue("radio_FlowMeter_Y"), NullCheckList.checkBox))
            Radio_Check(_dataform.radio_FlowMeter_N, EtcFuntion.String_Check(DataValue("radio_FlowMeter_N"), NullCheckList.checkBox))

            'Radio_Check(_dataform.radio_OutWaterValve_Y, EtcFuntion.String_Check(DataValue("radio_OutWaterValve_Y"), NullCheckList.checkBox))
            'Radio_Check(_dataform.radio_OutWaterValve_N, EtcFuntion.String_Check(DataValue("radio_OutWaterValve_N"), NullCheckList.checkBox))

            Radio_Check(_dataform.radio_Insolation_Y, EtcFuntion.String_Check(DataValue("radio_Insolation_Y"), NullCheckList.checkBox))
            Radio_Check(_dataform.radio_Insolation_N, EtcFuntion.String_Check(DataValue("radio_Insolation_N"), NullCheckList.checkBox))

            Radio_Check(_dataform.radio_decimapoint_1, EtcFuntion.String_Check(DataValue("radio_decimapoint_1"), NullCheckList.checkBox))
            Radio_Check(_dataform.radio_decimapoint_2, EtcFuntion.String_Check(DataValue("radio_decimapoint_2"), NullCheckList.checkBox))

            Radio_Check(_dataform.radio_supply_min, EtcFuntion.String_Check(DataValue("radio_supply_min"), NullCheckList.checkBox))
            Radio_Check(_dataform.radio_supply_sec, EtcFuntion.String_Check(DataValue("radio_supply_sec"), NullCheckList.checkBox))

            Radio_Check(_dataform.radio_SupplyCycle_1, EtcFuntion.String_Check(DataValue("radio_pHsensor_1"), NullCheckList.checkBox))
            Radio_Check(_dataform.radio_SupplyCycle_2, EtcFuntion.String_Check(DataValue("radio_pHsensor_2"), NullCheckList.checkBox))

            Radio_Check(_dataform.radio_monitorPhSensor_Y, EtcFuntion.String_Check(DataValue("radio_monitorPhSensor_Y"), NullCheckList.checkBox))
            Radio_Check(_dataform.radio_monitorPhSensor_N, EtcFuntion.String_Check(DataValue("radio_monitorPhSensor_N"), NullCheckList.checkBox))

            _dataform.cb_sensor_1.Checked = EtcFuntion.String_Check(DataValue("cb_sensor_1"), NullCheckList.checkBox) ' 재배작물
            _dataform.cb_sensor_2.Checked = EtcFuntion.String_Check(DataValue("cb_sensor_2"), NullCheckList.checkBox) ' 재배작물
            _dataform.cb_sensor_3.Checked = EtcFuntion.String_Check(DataValue("cb_sensor_3"), NullCheckList.checkBox) ' 재배작물
            '_dataform.cb_sensor_3_T_A.Checked = EtcFuntion.String_Check(DataValue("cb_sensor_3_T_A"), NullCheckList.checkBox) ' 재배작물


            Radio_Check(_dataform.radio_sensor_1, EtcFuntion.String_Check(DataValue("radio_sensor_1"), NullCheckList.checkBox))
            Radio_Check(_dataform.radio_sensor_2, EtcFuntion.String_Check(DataValue("radio_sensor_2"), NullCheckList.checkBox))


            Radio_Check(_dataform.radio_100, EtcFuntion.String_Check(DataValue("radio_100"), NullCheckList.checkBox))
            Radio_Check(_dataform.radio_150, EtcFuntion.String_Check(DataValue("radio_150"), NullCheckList.checkBox))
            Radio_Check(_dataform.radio_200, EtcFuntion.String_Check(DataValue("radio_200"), NullCheckList.checkBox))


            _dataform.ud_supplyInterval.Value = EtcFuntion.String_Check(DataValue("supplyInterval"), NullCheckList.intValue)
            ' _dataform.cb_sensor_1_B.Checked = EtcFuntion.String_Check(DataValue("cb_sensor_1_B"), NullCheckList.checkBox) ' 재배작물
            '_dataform.cb_sensor_2_B.Checked = EtcFuntion.String_Check(DataValue("cb_sensor_2_B"), NullCheckList.checkBox) ' 재배작물
            '_dataform.cb_sensor_3_W_B.Checked = EtcFuntion.String_Check(DataValue("cb_sensor_3_W_B"), NullCheckList.checkBox) ' 재배작물


            Set_Config1_Setting.DataSetting(_dataform)

            If _dataform.radio_SupplyCycle_1.Checked = True Then
                _dataform.ud_supplyInterval.Enabled = False
            ElseIf _dataform.radio_SupplyCycle_2.Checked = True Then
                _dataform.ud_supplyInterval.Enabled = True
            End If

        Catch ex As Exception
            loadError = loadError & ",s1"
        End Try





    End Sub

    Private Sub Set_Config1_LocalRadioButtonValueLoad()

            ' 공급지역 라디오 버튼 0
            'If EtcFuntion.String_Check(DataValue("radio_Area1"), NullCheckList.checkBox) = True Then
            '    MODULE1.radio_SetBase(0) = 0
            'Else
            '    MODULE1.radio_SetBase(0) = 1
            'End If

            MODULE1.cb_SetBaseAreaControl = EtcFuntion.String_Check(DataValue("cb_AreaControl"), NullCheckList.checkBox)
            '양액 주입 라인 A 라인 라디오 버튼 1
            MODULE1.radio_SetBase(0) = 0

            '양액 주입 라인 B 라인 라디오 버튼 2
            MODULE1.radio_SetBase(1) = 0

            '양액 주입 라인 C 라인 라디오 버튼 3
            If EtcFuntion.String_Check(DataValue("radio_Cline_1"), NullCheckList.checkBox) = True Then
                MODULE1.radio_SetBase(2) = 0
            Else
                MODULE1.radio_SetBase(2) = 1
            End If

            '양액 주입 라인 D 라인 라디오 버튼 4
            If EtcFuntion.String_Check(DataValue("radio_Dline_1"), NullCheckList.checkBox) = True Then
                MODULE1.radio_SetBase(3) = 0
            ElseIf EtcFuntion.String_Check(DataValue("radio_Dline_2"), NullCheckList.checkBox) = True Then
                MODULE1.radio_SetBase(3) = 1
            ElseIf EtcFuntion.String_Check(DataValue("radio_Dline_3"), NullCheckList.checkBox) = True Then
                MODULE1.radio_SetBase(3) = 2
            Else
                MODULE1.radio_SetBase(3) = 3
            End If

            '양액 주입 라인 E 라인 라디오 버튼 5
            If EtcFuntion.String_Check(DataValue("radio_Eline_1"), NullCheckList.checkBox) = True Then
                MODULE1.radio_SetBase(4) = 0
            ElseIf EtcFuntion.String_Check(DataValue("radio_Eline_2"), NullCheckList.checkBox) = True Then
                MODULE1.radio_SetBase(4) = 1
            Else
                MODULE1.radio_SetBase(4) = 2
            End If

            '유량계 라디오 버튼 6
            If EtcFuntion.String_Check(DataValue("radio_FlowMeter_Y"), NullCheckList.checkBox) = True Then
                MODULE1.radio_SetBase(5) = 0
            Else
                MODULE1.radio_SetBase(5) = 1
            End If

            ''퇴수밸브 라디오 버튼 7
            'If EtcFuntion.String_Check(DataValue("radio_OutWaterValve_Y"), NullCheckList.checkBox) = True Then
            '    MODULE1.radio_SetBase(6) = 0
            'Else
            '    MODULE1.radio_SetBase(6) = 1
            'End If

            '일사량 센서 라디오 버튼 8
            If EtcFuntion.String_Check(DataValue("radio_Insolation_Y"), NullCheckList.checkBox) = True Then
                MODULE1.radio_SetBase(7) = 0
            Else
                MODULE1.radio_SetBase(7) = 1
            End If

            '소수점 이하 라디오 버튼 9
            If EtcFuntion.String_Check(DataValue("radio_decimapoint_1"), NullCheckList.checkBox) = True Then
                MODULE1.radio_SetBase(8) = 0
            Else
                MODULE1.radio_SetBase(8) = 1
            End If

            '공급시간 단위 라디오 버튼 10
            If EtcFuntion.String_Check(DataValue("radio_supply_min"), NullCheckList.checkBox) = True Then
                MODULE1.radio_SetBase(9) = 0
            Else
                MODULE1.radio_SetBase(9) = 1
            End If

            'ph센서 모델 라디오 버튼 11
            If EtcFuntion.String_Check(DataValue("radio_pHsensor_1"), NullCheckList.checkBox) = True Then
                MODULE1.radio_SetBase(10) = 0
            Else
                MODULE1.radio_SetBase(10) = 1
            End If



            ''모니터용 ph센서 모델 라디오 버튼 12
            If EtcFuntion.String_Check(DataValue("radio_monitorPhSensor_Y"), NullCheckList.checkBox) = True Then
                MODULE1.radio_SetBase(11) = 0
            Else
                MODULE1.radio_SetBase(11) = 1
            End If

            '주변장치 라디오 버튼 12
            If EtcFuntion.String_Check(DataValue("radio_sensor_1"), NullCheckList.checkBox) = True Then
                MODULE1.radio_SetBase(12) = 0
            ElseIf EtcFuntion.String_Check(DataValue("radio_sensor_2"), NullCheckList.checkBox) = True Then
                MODULE1.radio_SetBase(12) = 1
            Else
                MODULE1.radio_SetBase(12) = 2
            End If

            '양액밸브 작동 기준
            If EtcFuntion.String_Check(DataValue("radio_100"), NullCheckList.checkBox) = True Then
                MODULE1.radio_SetValve(1) = 0
            ElseIf EtcFuntion.String_Check(DataValue("radio_150"), NullCheckList.checkBox) = True Then
                MODULE1.radio_SetValve(1) = 1
            Else
                MODULE1.radio_SetValve(1) = 2
            End If




    End Sub
    Private Sub Set_Config1_LocalCheckBoxValueLoad()
        ' 주변장치 실내 환경센서노드 체크박스
        MODULE1.cb_SetBase(0) = EtcFuntion.String_Check(DataValue("cb_sensor_1"), NullCheckList.checkBox)

            ' 주변장치 배엑 측정센서노드 체크박스
            MODULE1.cb_SetBase(1) = EtcFuntion.String_Check(DataValue("cb_sensor_2"), NullCheckList.checkBox)

        ' 주변장치 배지온도.수분 측정장치노드 체크박스
        MODULE1.cb_SetBase(2) = EtcFuntion.String_Check(DataValue("cb_sensor_3"), NullCheckList.checkBox)
       
    End Sub
    Private Sub Set_Config1_LocalUpDownButtonValueLoad()
        '공급 지역 1 업다운 버튼
        '    MODULE1.ud_SetBase(0) = EtcFuntion.String_Check(DataValue("ud_Area1_1_cnt"), NullCheckList.intValue)

            '공급 지역 2-1 업다운 버튼
            MODULE1.ud_SetBase(1) = EtcFuntion.String_Check(DataValue("ud_Area2_1_cnt"), NullCheckList.intValue)

            '공급 지역 2-2 업다운 버튼
            MODULE1.ud_SetBase(2) = EtcFuntion.String_Check(DataValue("ud_Area2_2_cnt"), NullCheckList.intValue)

            '양액 주입라인 라인 수량 업다운 버튼
            MODULE1.ud_SetBase(3) = EtcFuntion.String_Check(DataValue("ud_Line_1_cnt"), NullCheckList.intValue)
            ud_SetBase(4) = EtcFuntion.String_Check(DataValue("supplyInterval"), NullCheckList.intValue)


    End Sub
    Private Sub Set_Config1_LocalDateValueLoad()

        '작물 정식일자
        MODULE1.date_SetBase(0) = EtcFuntion.String_Check(DataValue("datepicker_plantDate"), NullCheckList.dateValue)

            '종료 예상일자
            MODULE1.date_SetBase(1) = EtcFuntion.String_Check(DataValue("datepicker_harvestDate"), NullCheckList.dateValue)


    End Sub
    Private Sub Set_Config1_LocalComboValueLoad()

        '재배작물 콤보박스
        MODULE1.combo_SetBase(0) = EtcFuntion.String_Check(DataValue("cb_crop"), NullCheckList.intValue)


    End Sub

    Private Sub Set_Config1_LocalEtcSettingLoad()
        If MODULE1.radio_SetBase(3) = 0 And MODULE1.radio_SetBase(4) = 0 Then
            MODULE1.etc_SetBase = True
        Else
            MODULE1.etc_SetBase = False
        End If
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



