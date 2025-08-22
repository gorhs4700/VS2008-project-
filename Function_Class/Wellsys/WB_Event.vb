Imports DataComm
Imports System.Net
Imports System.Text


Module WB_Event


    Dim dataPointList As Dictionary(Of String, Integer) = New Dictionary(Of String, Integer)
    Dim dataList() As String
    Dim _dataform2 As Set_Drive
    Dim _dataform As Set_Config

    Sub DataLoad(ByVal data() As String)
        Try
            D0DataLoad(Set_Drive_Form, data)
            D2DataLoad(Set_Drive_Form, data)
            S1DataLoad(Set_Config_Form, data)
            D3DataLoad(Set_Drive_Form, data)
            S4DataLoad(Set_Config_Form, data)
            S2DataLoad(Set_Config_Form, data)
            S3DataLoad(Set_Config_Form, data)
            S5DataLoad(Set_Config_Form, data)

            Viewer_SendToServer2("#SR" + "," + deviceIp + "," + "X" + my_id & "," + "#RO" + "," + "#WB" + "," + "1" + "," + "$")
        Catch ex As Exception
            Viewer_SendToServer2("#SR" + "," + deviceIp + "," + "X" + my_id & "," + "#RO" + "," + "#WB" + "," + "2" + "," + "$")
        End Try
      
    End Sub

    Sub D0DataLoad(ByVal form As Set_Drive, ByVal data() As String)

        _dataform2 = form
        dataList = data

        Try
            _dataform2.cb_todayWatherStopSetting.Checked = Convert.ToBoolean(intChange(dataList(4)))  '그룹분리제어 체크
            If _dataform2.cb_todayWatherStopSetting.Checked = True Then
                cb_todayWatherStop = 1
                sev_power(Main)
                today_watherStopBit = 5
                sev_arm2(Main)

                soket_main_ebt = 7
            Else
                cb_todayWatherStop = 0
                sev_power(Main)
                main_ebt = "공급 대기중"
                soket_main_ebt = 0
                today_watherStopBit = 6
                sev_arm2(Main)
                today_watherStopBit = 0
                soket_main_ebt = 0
            End If

        Catch ex As Exception
            loadError = loadError & ",d0"
        End Try



    End Sub


 


    Sub D2DataLoad(ByVal form As Set_Drive, ByVal data() As String)

        _dataform2 = form
        dataList = data

        Try

            ControlMode_LocalRadioButtonValueSetting()

            If dataList(5) = "0" Then
                Radio_Check(_dataform2.radio_Control_Mix, EtcFuntion.String_Check("True", NullCheckList.checkBox))
                Radio_Check(_dataform2.radio_Control_Time, EtcFuntion.String_Check("False", NullCheckList.checkBox))
                Radio_Check(_dataform2.radio_Control_Self, EtcFuntion.String_Check("False", NullCheckList.checkBox))
                _dataform2.Control_Mix_Setting()
            ElseIf dataList(5) = "1" Then
                Radio_Check(_dataform2.radio_Control_Mix, EtcFuntion.String_Check("False", NullCheckList.checkBox))
                Radio_Check(_dataform2.radio_Control_Time, EtcFuntion.String_Check("True", NullCheckList.checkBox))
                Radio_Check(_dataform2.radio_Control_Self, EtcFuntion.String_Check("False", NullCheckList.checkBox))
                _dataform2.Control_Time_Setting()
            ElseIf dataList(5) = "2" Then
                Radio_Check(_dataform2.radio_Control_Mix, EtcFuntion.String_Check("False", NullCheckList.checkBox))
                Radio_Check(_dataform2.radio_Control_Time, EtcFuntion.String_Check("False", NullCheckList.checkBox))
                Radio_Check(_dataform2.radio_Control_Self, EtcFuntion.String_Check("True", NullCheckList.checkBox))
                _dataform2.Control_Self_Setting()
            End If

            If dataList(5) = "1" Then
                If dataList(6) = "0" Then
                    Radio_Check(_dataform2.radio_supply_Time, EtcFuntion.String_Check("True", NullCheckList.checkBox))
                    Radio_Check(_dataform2.radio_supply_meter, EtcFuntion.String_Check("False", NullCheckList.checkBox))

                ElseIf dataList(6) = "1" Then
                    Radio_Check(_dataform2.radio_supply_Time, EtcFuntion.String_Check("False", NullCheckList.checkBox))
                    Radio_Check(_dataform2.radio_supply_meter, EtcFuntion.String_Check("True", NullCheckList.checkBox))
                End If
            End If

            ControlMode_Setting.dataSave(form)

        Catch ex As Exception
            loadError = loadError & ",d2"
        End Try

    End Sub


    Private Sub ControlMode_LocalRadioButtonValueSetting()  ' 
        '복합,시간,수동 제어 선택

        MODULE1.radio_ControlMode(0) = Convert.ToInt32(dataList(5))
        '시간제어에서 시간간격,인정간격

        MODULE1.radio_ControlMode(1) = Convert.ToInt32(dataList(6))
    End Sub



    Sub S1DataLoad(ByVal form As Set_Config, ByVal data() As String) '4>7

        _dataform = form
        dataList = data


        Try

            BaseSettingCheckBoxDataLoad()  '체크박스 데이터

            BaseSettingRadioButtonDataLoad() '라디오 버튼 데이터

            BaseSettingUpDownButtonDataLoad() '업다운 버튼 데이터

            BaseSettingEtcSettingLoad()





            _dataform.cb_AreaControl.Checked = Convert.ToBoolean(intChange(dataList(7)))  '그룹분리제어 체크
            _dataform.ud_Area2_1_cnt.Value = EtcFuntion.String_Check(dataList(8), NullCheckList.intValue)    '1그룹 수
            _dataform.ud_Area2_2_cnt.Value = EtcFuntion.String_Check(dataList(9), NullCheckList.intValue)    '2그룹 수
            '  textTset5 = "//2"
            If dataList(10) = "0" Then
                Radio_Check(_dataform.radio_100, EtcFuntion.String_Check("True", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_150, EtcFuntion.String_Check("False", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_200, EtcFuntion.String_Check("False", NullCheckList.checkBox))
            ElseIf dataList(10) = "1" Then
                Radio_Check(_dataform.radio_100, EtcFuntion.String_Check("False", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_150, EtcFuntion.String_Check("True", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_200, EtcFuntion.String_Check("False", NullCheckList.checkBox))
            ElseIf dataList(10) = "2" Then
                Radio_Check(_dataform.radio_100, EtcFuntion.String_Check("False", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_150, EtcFuntion.String_Check("False", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_200, EtcFuntion.String_Check("True", NullCheckList.checkBox))
            Else
                Radio_Check(_dataform.radio_100, EtcFuntion.String_Check("True", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_150, EtcFuntion.String_Check("False", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_200, EtcFuntion.String_Check("False", NullCheckList.checkBox))
            End If



            _dataform.ud_Line_1_cnt.Value = EtcFuntion.String_Check(dataList(11), NullCheckList.intValue) ' 라인 수

            If dataList(12) = "0" Then  'c라인 라디오
                _dataform.radio_Cline_1.Checked = True
            ElseIf dataList(12) = "1" Then
                _dataform.radio_Cline_2.Checked = True
            Else
                _dataform.radio_Cline_1.Checked = False
                _dataform.radio_Cline_2.Checked = False
            End If


            If dataList(13) = "0" Then 'd라인 라디오
                _dataform.radio_Dline_1.Checked = True
            ElseIf dataList(13) = "1" Then
                _dataform.radio_Dline_2.Checked = True
            ElseIf dataList(13) = "2" Then
                _dataform.radio_Dline_3.Checked = True
            ElseIf dataList(13) = "3" Then
                _dataform.radio_Dline_4.Checked = True
            Else
                _dataform.radio_Dline_1.Checked = False
                _dataform.radio_Dline_2.Checked = False
                _dataform.radio_Dline_3.Checked = False
                _dataform.radio_Dline_4.Checked = False
            End If


            If dataList(14) = "0" Then  'e라인 라디오
                _dataform.radio_Eline_1.Checked = True
            ElseIf dataList(14) = "1" Then
                _dataform.radio_Eline_2.Checked = True
            ElseIf dataList(14) = "2" Then
                _dataform.radio_Eline_3.Checked = True
            Else
                _dataform.radio_Eline_1.Checked = False
                _dataform.radio_Eline_2.Checked = False
                _dataform.radio_Eline_3.Checked = False
            End If

            If dataList(15) = "0" Then  '유량계 유무
                Radio_Check(_dataform.radio_FlowMeter_Y, EtcFuntion.String_Check("True", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_FlowMeter_N, EtcFuntion.String_Check("False", NullCheckList.checkBox))
            ElseIf dataList(15) = "1" Then
                Radio_Check(_dataform.radio_FlowMeter_Y, EtcFuntion.String_Check("False", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_FlowMeter_N, EtcFuntion.String_Check("True", NullCheckList.checkBox))
            Else
                Radio_Check(_dataform.radio_FlowMeter_Y, EtcFuntion.String_Check("True", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_FlowMeter_N, EtcFuntion.String_Check("False", NullCheckList.checkBox))
            End If

            If dataList(16) = "0" Then  '일사센서 유무
                Radio_Check(_dataform.radio_Insolation_Y, EtcFuntion.String_Check("True", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_Insolation_N, EtcFuntion.String_Check("False", NullCheckList.checkBox))
            ElseIf dataList(16) = "1" Then
                Radio_Check(_dataform.radio_Insolation_Y, EtcFuntion.String_Check("False", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_Insolation_N, EtcFuntion.String_Check("True", NullCheckList.checkBox))
            Else
                Radio_Check(_dataform.radio_Insolation_Y, EtcFuntion.String_Check("True", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_Insolation_N, EtcFuntion.String_Check("False", NullCheckList.checkBox))
            End If


            If dataList(17) = "0" Then  '소수점 표시
                Radio_Check(_dataform.radio_decimapoint_1, EtcFuntion.String_Check("True", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_decimapoint_2, EtcFuntion.String_Check("False", NullCheckList.checkBox))
            ElseIf dataList(17) = "1" Then
                Radio_Check(_dataform.radio_decimapoint_1, EtcFuntion.String_Check("False", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_decimapoint_2, EtcFuntion.String_Check("True", NullCheckList.checkBox))
            Else
                Radio_Check(_dataform.radio_decimapoint_1, EtcFuntion.String_Check("True", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_decimapoint_2, EtcFuntion.String_Check("False", NullCheckList.checkBox))
            End If

            If dataList(18) = "0" Then  '공급시간 단위
                Radio_Check(_dataform.radio_supply_min, EtcFuntion.String_Check("True", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_supply_sec, EtcFuntion.String_Check("False", NullCheckList.checkBox))
            ElseIf dataList(18) = "1" Then
                Radio_Check(_dataform.radio_supply_min, EtcFuntion.String_Check("False", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_supply_sec, EtcFuntion.String_Check("True", NullCheckList.checkBox))
            Else
                Radio_Check(_dataform.radio_supply_min, EtcFuntion.String_Check("True", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_supply_sec, EtcFuntion.String_Check("False", NullCheckList.checkBox))
            End If


            If dataList(19) = "0" Then  '제어용 ph센서 모델
                Radio_Check(_dataform.radio_SupplyCycle_1, EtcFuntion.String_Check("True", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_SupplyCycle_2, EtcFuntion.String_Check("False", NullCheckList.checkBox))
            ElseIf dataList(19) = "1" Then
                Radio_Check(_dataform.radio_SupplyCycle_1, EtcFuntion.String_Check("False", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_SupplyCycle_2, EtcFuntion.String_Check("True", NullCheckList.checkBox))
            Else
                Radio_Check(_dataform.radio_SupplyCycle_1, EtcFuntion.String_Check("True", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_SupplyCycle_2, EtcFuntion.String_Check("False", NullCheckList.checkBox))
            End If

            If dataList(20) = "0" Then  '측정용 ph센서 모델
                Radio_Check(_dataform.radio_monitorPhSensor_Y, EtcFuntion.String_Check("True", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_monitorPhSensor_N, EtcFuntion.String_Check("False", NullCheckList.checkBox))
            ElseIf dataList(20) = "1" Then
                Radio_Check(_dataform.radio_monitorPhSensor_Y, EtcFuntion.String_Check("False", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_monitorPhSensor_N, EtcFuntion.String_Check("True", NullCheckList.checkBox))
            Else
                Radio_Check(_dataform.radio_monitorPhSensor_Y, EtcFuntion.String_Check("False", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_monitorPhSensor_N, EtcFuntion.String_Check("False", NullCheckList.checkBox))
            End If

            _dataform.cb_sensor_1.Checked = Convert.ToBoolean(intChange(dataList(21))) ' 실내환경센서 노드
            _dataform.cb_sensor_2.Checked = Convert.ToBoolean(intChange(dataList(22))) ' 배액환경센서 노드
            _dataform.cb_sensor_3.Checked = Convert.ToBoolean(intChange(dataList(23))) ' 배지환경센서 노드

            If dataList(24) = "0" Then  '배지환경센서
                _dataform.radio_sensor_1.Checked = True
            ElseIf dataList(24) = "1" Then
                _dataform.radio_sensor_2.Checked = True
            Else
                _dataform.radio_sensor_1.Checked = False
                _dataform.radio_sensor_2.Checked = False
            End If





            If _dataform.cb_AreaControl.Checked = False Then
                _dataform.ud_Area2_2_cnt.Enabled = False
                _dataform.ud_Area2_2_cnt.TextColor = Color.Gray
            Else
                _dataform.ud_Area2_2_cnt.Enabled = True
                _dataform.ud_Area2_2_cnt.ForeColor = Color.Gold
            End If

            _dataform.datepicker_plantDate.Value = dataList(25)
            _dataform.datepicker_harvestDate.Value = dataList(26)
            _dataform.ud_supplyInterval.Value = EtcFuntion.String_Check(dataList(27), NullCheckList.intValue)


            Set_Config1_Setting.DataSetting(_dataform)

            Set_Config1_Setting.dataSave(_dataform)
            Init_Setting.Area_Init()
            SetComplex1_Setting.dataSave(Global_value.Set_Control_Mix_Form)
            SetComplex2_Setting.dataSave(Global_value.Set_Control_Mix_Form)
            Set_Time1_Setting.SameSetTime1Area(Global_value.Set_Control_Time_Form)
            Set_Time2_Setting.SameSetTime2Area(Global_value.Set_Control_Time_Form)
            SetEtcLine_Setting.dataSave(Global_value.Set_Drive_Form)
            AreaSet_Setting.dataSave(Global_value.Set_Drive_Form)

         
        Catch ex As Exception

            loadError = loadError & ",s1"
        End Try





    End Sub

    Private Sub BaseSettingRadioButtonDataLoad()

        '양액밸브 작동 기준
        MODULE1.radio_SetValve(1) = Convert.ToInt32(dataList(10))
        '양액 주입 라인 A 라인 라디오 버튼 1
        MODULE1.radio_SetBase(0) = 0
        '양액 주입 라인 B 라인 라디오 버튼 2
        MODULE1.radio_SetBase(1) = 0
        '양액 주입 라인 C 라인 라디오 버튼 3
        MODULE1.radio_SetBase(2) = Convert.ToInt32(dataList(12))
        '양액 주입 라인 D 라인 라디오 버튼 4
        MODULE1.radio_SetBase(3) = Convert.ToInt32(dataList(13))
        '양액 주입 라인 E 라인 라디오 버튼 5
        MODULE1.radio_SetBase(4) = Convert.ToInt32(dataList(14))
        '유량계 라디오 버튼 6
        MODULE1.radio_SetBase(5) = Convert.ToInt32(dataList(15))
        '일사량 센서 라디오 버튼 8
        MODULE1.radio_SetBase(7) = Convert.ToInt32(dataList(16))
        '소수점 이하 라디오 버튼 9
        MODULE1.radio_SetBase(8) = Convert.ToInt32(dataList(17))
        '공급시간 단위 라디오 버튼 10
        MODULE1.radio_SetBase(9) = Convert.ToInt32(dataList(18))
        'ph센서 모델 라디오 버튼 11
        MODULE1.radio_SetBase(10) = Convert.ToInt32(dataList(19))
        ''모니터용 ph센서 모델 라디오 버튼 12
        MODULE1.radio_SetBase(11) = Convert.ToInt32(dataList(20))
        '주변장치 라디오 버튼 12
        MODULE1.radio_SetBase(12) = Convert.ToInt32(dataList(21))

    End Sub
    Private Sub BaseSettingCheckBoxDataLoad()

        '그룹분리 체크
        MODULE1.cb_SetBaseAreaControl = Convert.ToBoolean(intChange(dataList(7)))

        ' 주변장치 실내 환경센서노드 체크박스
        MODULE1.cb_SetBase(0) = Convert.ToBoolean(intChange(dataList(21)))

        ' 주변장치 배엑 측정센서노드 체크박스
        MODULE1.cb_SetBase(1) = Convert.ToBoolean(intChange(dataList(22)))

        ' 주변장치 배지온도.수분 측정장치노드 체크박스
        MODULE1.cb_SetBase(2) = Convert.ToBoolean(intChange(dataList(23)))
    End Sub
    Private Sub BaseSettingUpDownButtonDataLoad()
        '공급 지역 1 업다운 버튼
        '    MODULE1.ud_SetBase(0) = EtcFuntion.String_Check(DataValue("ud_Area1_1_cnt"), NullCheckList.intValue)

        '공급 지역 2-1 업다운 버튼
        MODULE1.ud_SetBase(1) = EtcFuntion.String_Check(dataList(8), NullCheckList.intValue)

        '공급 지역 2-2 업다운 버튼

        MODULE1.ud_SetBase(2) = EtcFuntion.String_Check(dataList(9), NullCheckList.intValue)

        '양액 주입라인 라인 수량 업다운 버튼

        MODULE1.ud_SetBase(3) = EtcFuntion.String_Check(dataList(11), NullCheckList.intValue)


        MODULE1.date_SetBase(0) = Convert.ToDateTime(dataList(25))

        '종료 예상일자
        MODULE1.date_SetBase(1) = Convert.ToDateTime(dataList(26))

        MODULE1.ud_SetBase(4) = EtcFuntion.String_Check(dataList(27), NullCheckList.intValue)

    End Sub
    Private Sub BaseSettingEtcSettingLoad()
        If MODULE1.radio_SetBase(3) = 0 And MODULE1.radio_SetBase(4) = 0 Then
            MODULE1.etc_SetBase = True
        Else
            MODULE1.etc_SetBase = False
        End If
    End Sub
  


    Sub D3DataLoad(ByVal form As Set_Drive, ByVal data() As String) '4> 28

        _dataform2 = form
        dataList = data


        Try







            SetEtc_LocalRadioButtonValueSetting()
            SetEtc_LocalUpDownButtonValueSetting()

            _dataform2.ud_DLine_inhale_StartTime.Value = EtcFuntion.String_Check(dataList(28), NullCheckList.intValue)
            _dataform2.ud_DLine_inhale_StopTime.Value = EtcFuntion.String_Check(dataList(29), NullCheckList.intValue)    '1그룹 수


            If dataList(30) = "0" Then
                _dataform2.cb_EtcDLine_1AreaUse.Checked = True
                _dataform2.cb_EtcDLine_2AreaUse.Checked = False
                _dataform2.cb_EtcDLine_NotUse.Checked = False
            ElseIf dataList(30) = "1" Then
                _dataform2.cb_EtcDLine_1AreaUse.Checked = False
                _dataform2.cb_EtcDLine_2AreaUse.Checked = True
                _dataform2.cb_EtcDLine_NotUse.Checked = False
            ElseIf dataList(30) = "2" Then
                _dataform2.cb_EtcDLine_1AreaUse.Checked = True
                _dataform2.cb_EtcDLine_2AreaUse.Checked = True
                _dataform2.cb_EtcDLine_NotUse.Checked = False
            Else
                _dataform2.cb_EtcDLine_1AreaUse.Checked = False
                _dataform2.cb_EtcDLine_2AreaUse.Checked = False
                _dataform2.cb_EtcDLine_NotUse.Checked = True
            End If


            _dataform2.ud_ELine_inhale_StartTime.Value = EtcFuntion.String_Check(dataList(31), NullCheckList.intValue)
            _dataform2.ud_ELine_inhale_StopTime.Value = EtcFuntion.String_Check(dataList(32), NullCheckList.intValue)    '1그룹 수


            If dataList(33) = "0" Then
                _dataform2.cb_EtcELine_1AreaUse.Checked = True
                _dataform2.cb_EtcELine_2AreaUse.Checked = False
                _dataform2.cb_EtcELine_NotUse.Checked = False
            ElseIf dataList(33) = "1" Then
                _dataform2.cb_EtcELine_1AreaUse.Checked = False
                _dataform2.cb_EtcELine_2AreaUse.Checked = True
                _dataform2.cb_EtcELine_NotUse.Checked = False
            ElseIf dataList(33) = "2" Then
                _dataform2.cb_EtcELine_1AreaUse.Checked = True
                _dataform2.cb_EtcELine_2AreaUse.Checked = True
                _dataform2.cb_EtcELine_NotUse.Checked = False
            Else
                _dataform2.cb_EtcELine_1AreaUse.Checked = False
                _dataform2.cb_EtcELine_2AreaUse.Checked = False
                _dataform2.cb_EtcELine_NotUse.Checked = True
            End If




            SetEtcLine_Setting.dataSave(form)


        Catch ex As Exception
            loadError = loadError & ",d3"
        End Try





    End Sub


    Private Sub SetEtc_LocalRadioButtonValueSetting()

        'd라인 사용 선택

        MODULE1.radio_Set_EtcLine_D = Convert.ToInt32(dataList(30))


        'e라인 사용 선택

        MODULE1.radio_Set_EtcLine_E = Convert.ToInt32(dataList(33))

    End Sub

    Private Sub SetEtc_LocalUpDownButtonValueSetting()

        MODULE1.ud_Set_EtcLine_D(0) = EtcFuntion.String_Check(dataList(28), NullCheckList.intValue)
        MODULE1.ud_Set_EtcLine_D(1) = EtcFuntion.String_Check(dataList(29), NullCheckList.intValue)

        MODULE1.ud_Set_EtcLine_E(0) = EtcFuntion.String_Check(dataList(31), NullCheckList.intValue)
        MODULE1.ud_Set_EtcLine_E(1) = EtcFuntion.String_Check(dataList(32), NullCheckList.intValue)

    End Sub




    Sub S4DataLoad(ByVal form As Set_Config, ByVal data() As String) '4>34

        _dataform = form
        dataList = data


        Try

            Set_SensorCorrection_LocalUpDownButtonValueSetting()





            _dataform.ud_ec_correctionV.Value = EtcFuntion.String_Check(dataList(34), NullCheckList.doubleValue)

            _dataform.ud_ph_correctionV.Value = EtcFuntion.String_Check(dataList(35), NullCheckList.doubleValue)

            _dataform.ud_monitorPh_correctionV.Value = EtcFuntion.String_Check(dataList(36), NullCheckList.doubleValue)

            _dataform.ud_solar_correctionV.Value = EtcFuntion.String_Check(dataList(37), NullCheckList.intValue)

            _dataform.ud_mTemp_correctionV.Value = EtcFuntion.String_Check(dataList(38), NullCheckList.doubleValue)

            _dataform.ud_rTemp_correctionV_A.Value = EtcFuntion.String_Check(dataList(39), NullCheckList.doubleValue)

            _dataform.ud_rHumidity_correctionV_A.Value = EtcFuntion.String_Check(dataList(40), NullCheckList.intValue)

            _dataform.ud_CO2_correctionV_A.Value = EtcFuntion.String_Check(dataList(41), NullCheckList.intValue)

            _dataform.cb_AutoUpdate.Checked = Convert.ToBoolean(intChange(dataList(42)))

            _dataform.ud_MinWatherValueSetting.Value = EtcFuntion.String_Check(dataList(43), NullCheckList.intValue)

            _dataform.ud_MaxWatherValueSetting.Value = EtcFuntion.String_Check(dataList(44), NullCheckList.intValue)

            Set_SensorCorrection_Setting.dataSave(Global_value.Set_Config_Form)

          
        Catch ex As Exception
            loadError = loadError & ",s4"
        End Try





    End Sub
    Private Sub Set_SensorCorrection_LocalUpDownButtonValueSetting()


        'ec센서 보정

        MODULE1.ud_SensorCorrenction(0) = EtcFuntion.String_Check(dataList(34), NullCheckList.doubleValue)
        '배지함수율 최대값

        MODULE1.ud_SensorCorrenction(1) = EtcFuntion.String_Check(dataList(44), NullCheckList.intValue)
        '1번 ph 센서 보정

        MODULE1.ud_SensorCorrenction(2) = EtcFuntion.String_Check(dataList(35), NullCheckList.doubleValue)
        '2번 ph 센서 보정

        MODULE1.ud_SensorCorrenction(3) = EtcFuntion.String_Check(dataList(36), NullCheckList.doubleValue)
        '일사량 센서 보정

        MODULE1.ud_SensorCorrenction(4) = EtcFuntion.String_Check(dataList(37), NullCheckList.intValue)
        '배지 온도 센서 보정

        MODULE1.ud_SensorCorrenction(5) = EtcFuntion.String_Check(dataList(38), NullCheckList.doubleValue)
        '배지함수율 최소값

        MODULE1.ud_SensorCorrenction(6) = EtcFuntion.String_Check(dataList(43), NullCheckList.intValue)
        '실내 온도 센서 보정

        MODULE1.ud_SensorCorrenction(7) = EtcFuntion.String_Check(dataList(39), NullCheckList.doubleValue)
        '실내 습도 센서 보정

        MODULE1.ud_SensorCorrenction(8) = EtcFuntion.String_Check(dataList(40), NullCheckList.intValue)
        'CO2 센서 보정

        MODULE1.ud_SensorCorrenction(9) = EtcFuntion.String_Check(dataList(41), NullCheckList.intValue)

        MODULE1.cb_SetValve(1) = Convert.ToBoolean(intChange(dataList(42)))



    End Sub


    Sub S2DataLoad(ByVal form As Set_Config, ByVal data() As String) '4 >45

        _dataform = form
        dataList = data


        Try

            Set_Value_LocalCheckBoxValueLoad()
            Set_Value_LocalUpDownButtonValueLoad()



            _dataform.ud_agitator_StartTime.Value = EtcFuntion.String_Check(dataList(45), NullCheckList.intValue)

            _dataform.ud_agitator_EndTime.Value = EtcFuntion.String_Check(dataList(46), NullCheckList.intValue)

            _dataform.ud_agitator_PlayTime.Value = EtcFuntion.String_Check(dataList(47), NullCheckList.intValue)

            _dataform.ud_agitator_StopTime.Value = EtcFuntion.String_Check(dataList(48), NullCheckList.intValue)

            _dataform.cb_agitator_User.Checked = Convert.ToBoolean(intChange(dataList(49))) ' EtcFuntion.String_Check(dataList(8), NullCheckList.checkBox)


            '  _dataform.cb_AutoUpdate.Checked = EtcFuntion.String_Check(dataList(9), NullCheckList.checkBox)


            If _dataform.cb_agitator_User.Checked = True Then
                _dataform.ud_agitator_StartTime.TextColor = Color.Gray
                _dataform.ud_agitator_EndTime.TextColor = Color.Gray
                _dataform.ud_agitator_PlayTime.TextColor = Color.Gray
                _dataform.ud_agitator_StopTime.TextColor = Color.Gray
                _dataform.ud_agitator_StartTime.Enabled = False
                _dataform.ud_agitator_EndTime.Enabled = False
                _dataform.ud_agitator_PlayTime.Enabled = False
                _dataform.ud_agitator_StopTime.Enabled = False

            Else
                _dataform.ud_agitator_StartTime.TextColor = Color.Gold
                _dataform.ud_agitator_EndTime.TextColor = Color.Gold
                _dataform.ud_agitator_PlayTime.TextColor = Color.Gold
                _dataform.ud_agitator_StopTime.TextColor = Color.Gold
                _dataform.ud_agitator_StartTime.Enabled = True
                _dataform.ud_agitator_EndTime.Enabled = True
                _dataform.ud_agitator_PlayTime.Enabled = True
                _dataform.ud_agitator_StopTime.Enabled = True

            End If


            Set_Value_Setting.dataSave(form)

        Catch ex As Exception
            loadError = loadError & ",s2"
        End Try





    End Sub




    Private Sub Set_Value_LocalUpDownButtonValueLoad()



        ' 교반기 운전시간 설정
        MODULE1.ud_SetValve_agitator(0) = EtcFuntion.String_Check(dataList(45), NullCheckList.intValue)

        ' 교반기 운전종료 설정
        MODULE1.ud_SetValve_agitator(1) = EtcFuntion.String_Check(dataList(46), NullCheckList.intValue)

        ' 교반기 작동시간 설정
        MODULE1.ud_SetValve_agitator(2) = EtcFuntion.String_Check(dataList(47), NullCheckList.intValue)

        ' 교반기 정지시간 설정
        MODULE1.ud_SetValve_agitator(3) = EtcFuntion.String_Check(dataList(48), NullCheckList.intValue)



        '배지 함수율 Tdr
        'MODULE1.ud_SetValve_Wather(0) = EtcFuntion.String_Check(DataValue("ud_SetValve_Wather"), NullCheckList.intValue)
        'MODULE1.ud_SetValve_Wather(1) = EtcFuntion.String_Check(DataValue("ud_SetValve_WatherSettingValue"), NullCheckList.intValue)

        '배지 함수율 무게
        'MODULE1.ud_SetValve_Weight(0) = EtcFuntion.String_Check(DataValue("ud_SetValve_Weight"), NullCheckList.doubleValue)
        'MODULE1.ud_SetValve_Weight(1) = EtcFuntion.String_Check(DataValue("ud_SetValve_WeightSettingValue"), NullCheckList.doubleValue)


    End Sub

    Private Sub Set_Value_LocalCheckBoxValueLoad()
        ' 교반기 사용 안함 설정

        MODULE1.cb_SetValve(0) = Convert.ToBoolean(intChange(dataList(49)))
        'MODULE1.cb_SetValve(1) = EtcFuntion.String_Check(DataValue("cb_AutoUpdate"), NullCheckList.checkBox)
    End Sub


    Sub S3DataLoad(ByVal form As Set_Config, ByVal data() As String) ' 4>50

        _dataform = form
        dataList = data


        Try


            Set_Alert_LocalRadioValueSetting()

            Set_Alert_LocalCheckBoxValueSetting()

            Set_Alert_LocalUpDownButtonValueSetting()
            If dataList(50) = "0" Then
                _dataform.radio_ECWarning_Y.Checked = True
            Else
                _dataform.radio_ECWarning_N.Checked = True
            End If
            _dataform.ud_ec_high.Value = EtcFuntion.String_Check(dataList(51), NullCheckList.doubleValue)    'ec값 이상 높게
            _dataform.ud_ec_low.Value = EtcFuntion.String_Check(dataList(52), NullCheckList.doubleValue)    'ec값 이상 낮게

            _dataform.cb_Stop_ec.Checked = Convert.ToBoolean(intChange(dataList(53)))  'ec값 이상 공급중지
            _dataform.cb_alam_ec.Checked = Convert.ToBoolean(intChange(dataList(54)))  'ec값 이상 경보출력

            If dataList(55) = "0" Then
                _dataform.radio_pHWarning_Y.Checked = True
            Else
                _dataform.radio_pHWarning_N.Checked = True
            End If
            _dataform.ud_ph_high.Value = EtcFuntion.String_Check(dataList(56), NullCheckList.doubleValue)    'ph값 이상 높게
            _dataform.ud_ph_low.Value = EtcFuntion.String_Check(dataList(57), NullCheckList.doubleValue)    'ph값 이상 낮게


            _dataform.cb_Stop_ph.Checked = Convert.ToBoolean(intChange(dataList(58)))  'ph값 이상 공급중지
            _dataform.cb_alam_ph.Checked = Convert.ToBoolean(intChange(dataList(59)))  'ph값 이상 경보출력


            If dataList(60) = "0" Then
                _dataform.radio_phValue_distinction_Y.Checked = True
            Else
                _dataform.radio_phValue_distinction_N.Checked = True
            End If

            _dataform.ud_phValue_distinction.Value = EtcFuntion.String_Check(dataList(61), NullCheckList.doubleValue)    'ph값 이상 높게


            _dataform.cb_Stop_phValue_distinction.Checked = Convert.ToBoolean(intChange(dataList(62)))  'ph값 이상 공급중지
            _dataform.cb_alam_phValue_distinction.Checked = Convert.ToBoolean(intChange(dataList(63)))  'ph값 이상 경보출력

            If dataList(64) = "0" Then
                _dataform.radio_LowWaterWarning_Y.Checked = True
            Else
                _dataform.radio_LowWaterWarning_N.Checked = True
            End If

            _dataform.cb_Stop_lowWater.Checked = Convert.ToBoolean(intChange(dataList(65)))  '저수위 이상 공급중지
            _dataform.cb_alam_lowWater.Checked = Convert.ToBoolean(intChange(dataList(66)))  '저수위 이상 경보출력

            If dataList(67) = "0" Then
                _dataform.radio_FluxWarning_Y.Checked = True
            Else
                _dataform.radio_FluxWarning_N.Checked = True
            End If

            _dataform.ud_discharge_high.Value = EtcFuntion.String_Check(dataList(68), NullCheckList.intValue)    '유량값 이상 높게
            _dataform.ud_discharge_low.Value = EtcFuntion.String_Check(dataList(69), NullCheckList.intValue)    '유령값 이상 낮게

            _dataform.cb_Stop_FluxWarning.Checked = Convert.ToBoolean(intChange(dataList(70)))  'ph값 이상 공급중지
            _dataform.cb_alam_FluxWarning.Checked = Convert.ToBoolean(intChange(dataList(71)))  'ph값 이상 경보출력

            If dataList(72) = "0" Then
                _dataform.radio_ReStart_Y.Checked = True
            Else
                _dataform.radio_ReStart_N.Checked = True
            End If

            _dataform.ud_Restart_Time.Value = EtcFuntion.String_Check(dataList(73), NullCheckList.intValue)    '유량값 이상 높게
            _dataform.ud_Restart_Count.Value = EtcFuntion.String_Check(dataList(74), NullCheckList.intValue)    '유령값 이상 낮게


            Set_Alert_Setting.dataSave(form)

            SetAlert_Init()



        Catch ex As Exception
            loadError = loadError & ",s3"
        End Try





    End Sub

    Private Sub Set_Alert_LocalRadioValueSetting()
        'ec 이상 공급경보
        MODULE1.radio_SetAlert(0) = Convert.ToInt32(dataList(50))
        'ph 이상 공급경보
        MODULE1.radio_SetAlert(1) = Convert.ToInt32(dataList(55))
        'ph값 차이 경보
        MODULE1.radio_SetAlert(2) = Convert.ToInt32(dataList(60))
        '저수위경보
        MODULE1.radio_SetAlert(3) = Convert.ToInt32(dataList(64))
        '유량 이상공급 경보
        MODULE1.radio_SetAlert(4) = Convert.ToInt32(dataList(67))
        '공급중지 후 재작동
        MODULE1.radio_SetAlert(5) = Convert.ToInt32(dataList(72))

    End Sub
    Private Sub Set_Alert_LocalUpDownButtonValueSetting()

        'ec 이상공급 경보 업다운
        MODULE1.ud_SetAlert_ECWarning(0) = Convert.ToSingle(dataList(51))
        MODULE1.ud_SetAlert_ECWarning(1) = Convert.ToSingle(dataList(52))


        'ph 이상공급 경보 업다운
        MODULE1.ud_SetAlert_pHWarning(0) = Convert.ToSingle(dataList(56))
        MODULE1.ud_SetAlert_pHWarning(1) = Convert.ToSingle(dataList(57))

        'ph값 차이 경보 업다운
        MODULE1.ud_SetAlert_pHValueWarning(0) = Convert.ToSingle(dataList(61))

        '유량 이상공급 경보 업다운
        MODULE1.ud_SetAlert_fluxWarning(0) = Convert.ToInt32(dataList(68))
        MODULE1.ud_SetAlert_fluxWarning(1) = Convert.ToInt32(dataList(69))

        '공급중지 후 재작동
        MODULE1.ud_SetAlert_ReStart(0) = Convert.ToInt32(dataList(73))
        MODULE1.ud_SetAlert_ReStart(1) = Convert.ToInt32(dataList(74))



    End Sub



    Private Sub Set_Alert_LocalCheckBoxValueSetting()
        'ec 이상공급 체크박스
        MODULE1.cb_SetAlert_ECWarning(0) = Convert.ToBoolean(intChange(dataList(53)))
        MODULE1.cb_SetAlert_ECWarning(1) = Convert.ToBoolean(intChange(dataList(54)))

        'ph 이상공급 체크박스
        MODULE1.cb_SetAlert_pHWarning(0) = Convert.ToBoolean(intChange(dataList(58)))
        MODULE1.cb_SetAlert_pHWarning(1) = Convert.ToBoolean(intChange(dataList(59)))

        'pH값 차이 경보 체크박스
        MODULE1.cb_SetAlert_pHValueWarning(0) = Convert.ToBoolean(intChange(dataList(62)))
        MODULE1.cb_SetAlert_pHValueWarning(1) = Convert.ToBoolean(intChange(dataList(63)))

        '저수위 경보 체크박스
        MODULE1.cb_SetAlert_LowWaterWarning(0) = Convert.ToBoolean(intChange(dataList(65)))
        MODULE1.cb_SetAlert_LowWaterWarning(1) = Convert.ToBoolean(intChange(dataList(66)))

        '유량 이상공급 경보 체크박스
        MODULE1.cb_SetAlert_fluxWarning(0) = Convert.ToBoolean(intChange(dataList(70)))
        MODULE1.cb_SetAlert_fluxWarning(1) = Convert.ToBoolean(intChange(dataList(71)))



    End Sub



    Sub S5DataLoad(ByVal form As Set_Config, ByVal data() As String) ' 4>75

        _dataform = form
        dataList = data


        Try

            Set_Com_LocalRadioValueSetting()
            If dataList(75) = "0" Then   '5에서 4로 수정
                Radio_Check(_dataform.radio_R, EtcFuntion.String_Check("True", NullCheckList.checkBox))
            ElseIf dataList(75) = "1" Then
                Radio_Check(_dataform.radio_MR, EtcFuntion.String_Check("True", NullCheckList.checkBox))

            ElseIf dataList(75) = "2" Then
                Radio_Check(_dataform.radio_N, EtcFuntion.String_Check("True", NullCheckList.checkBox))
            End If

            Set_Com_Setting.dataSave(Global_value.Set_Config_Form)
            PassWord_Save(Main)
       
        Catch ex As Exception
            loadError = loadError & ",s5"
        End Try





    End Sub

    Private Sub Set_Com_LocalRadioValueSetting()

        '서버연결 여부 0

        '  MODULE1.radio_SetCom(0) = Convert.ToInt32(dataList(4))
        '원격 작동

        MODULE1.radio_SetCom(1) = Convert.ToInt32(dataList(75))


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



End Module
