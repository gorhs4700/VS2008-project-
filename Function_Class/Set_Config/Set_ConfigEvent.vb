Imports DataComm
Imports System.Net
Imports System.Text

Public Module Set_ConfigEvent

    Dim dataPointList As Dictionary(Of String, Integer) = New Dictionary(Of String, Integer)
    Dim dataList() As String
    Dim _dataform As Set_Config








    Sub DataLoad(ByVal form As Set_Config, ByVal data() As String)

        _dataform = form
        dataList = data


        Try

            BaseSettingCheckBoxDataLoad()  '체크박스 데이터

            BaseSettingRadioButtonDataLoad() '라디오 버튼 데이터

            BaseSettingUpDownButtonDataLoad() '업다운 버튼 데이터

            BaseSettingEtcSettingLoad()





            _dataform.cb_AreaControl.Checked = Convert.ToBoolean(intChange(dataList(4)))  '그룹분리제어 체크
            _dataform.ud_Area2_1_cnt.Value = EtcFuntion.String_Check(dataList(5), NullCheckList.intValue)    '1그룹 수
            _dataform.ud_Area2_2_cnt.Value = EtcFuntion.String_Check(dataList(6), NullCheckList.intValue)    '2그룹 수
            '  textTset5 = "//2"
            If dataList(7) = "0" Then
                Radio_Check(_dataform.radio_100, EtcFuntion.String_Check("True", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_150, EtcFuntion.String_Check("False", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_200, EtcFuntion.String_Check("False", NullCheckList.checkBox))
            ElseIf dataList(7) = "1" Then
                Radio_Check(_dataform.radio_100, EtcFuntion.String_Check("False", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_150, EtcFuntion.String_Check("True", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_200, EtcFuntion.String_Check("False", NullCheckList.checkBox))
            ElseIf dataList(7) = "2" Then
                Radio_Check(_dataform.radio_100, EtcFuntion.String_Check("False", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_150, EtcFuntion.String_Check("False", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_200, EtcFuntion.String_Check("True", NullCheckList.checkBox))
            Else
                Radio_Check(_dataform.radio_100, EtcFuntion.String_Check("True", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_150, EtcFuntion.String_Check("False", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_200, EtcFuntion.String_Check("False", NullCheckList.checkBox))
            End If






            _dataform.ud_Line_1_cnt.Value = EtcFuntion.String_Check(dataList(8), NullCheckList.intValue) ' 라인 수

            If dataList(9) = "0" Then  'c라인 라디오
                _dataform.radio_Cline_1.Checked = True
            ElseIf dataList(9) = "1" Then
                _dataform.radio_Cline_2.Checked = True
            Else
                _dataform.radio_Cline_1.Checked = False
                _dataform.radio_Cline_2.Checked = False
            End If




            If dataList(10) = "0" Then 'd라인 라디오
                _dataform.radio_Dline_1.Checked = True
            ElseIf dataList(10) = "1" Then
                _dataform.radio_Dline_2.Checked = True
            ElseIf dataList(10) = "2" Then
                _dataform.radio_Dline_3.Checked = True
            ElseIf dataList(10) = "3" Then
                _dataform.radio_Dline_4.Checked = True
            Else
                _dataform.radio_Dline_1.Checked = False
                _dataform.radio_Dline_2.Checked = False
                _dataform.radio_Dline_3.Checked = False
                _dataform.radio_Dline_4.Checked = False
            End If


            If dataList(11) = "0" Then  'e라인 라디오
                _dataform.radio_Eline_1.Checked = True
            ElseIf dataList(11) = "1" Then
                _dataform.radio_Eline_2.Checked = True
            ElseIf dataList(11) = "2" Then
                _dataform.radio_Eline_3.Checked = True
            Else
                _dataform.radio_Eline_1.Checked = False
                _dataform.radio_Eline_2.Checked = False
                _dataform.radio_Eline_3.Checked = False
            End If


            If dataList(12) = "0" Then  '유량계 유무
                Radio_Check(_dataform.radio_FlowMeter_Y, EtcFuntion.String_Check("True", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_FlowMeter_N, EtcFuntion.String_Check("False", NullCheckList.checkBox))
            ElseIf dataList(12) = "1" Then
                Radio_Check(_dataform.radio_FlowMeter_Y, EtcFuntion.String_Check("False", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_FlowMeter_N, EtcFuntion.String_Check("True", NullCheckList.checkBox))
            Else
                Radio_Check(_dataform.radio_FlowMeter_Y, EtcFuntion.String_Check("True", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_FlowMeter_N, EtcFuntion.String_Check("False", NullCheckList.checkBox))
            End If

            If dataList(13) = "0" Then  '일사센서 유무
                Radio_Check(_dataform.radio_Insolation_Y, EtcFuntion.String_Check("True", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_Insolation_N, EtcFuntion.String_Check("False", NullCheckList.checkBox))
            ElseIf dataList(13) = "1" Then
                Radio_Check(_dataform.radio_Insolation_Y, EtcFuntion.String_Check("False", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_Insolation_N, EtcFuntion.String_Check("True", NullCheckList.checkBox))
            Else
                Radio_Check(_dataform.radio_Insolation_Y, EtcFuntion.String_Check("True", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_Insolation_N, EtcFuntion.String_Check("False", NullCheckList.checkBox))
            End If


            If dataList(14) = "0" Then  '소수점 표시
                Radio_Check(_dataform.radio_decimapoint_1, EtcFuntion.String_Check("True", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_decimapoint_2, EtcFuntion.String_Check("False", NullCheckList.checkBox))
            ElseIf dataList(14) = "1" Then
                Radio_Check(_dataform.radio_decimapoint_1, EtcFuntion.String_Check("False", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_decimapoint_2, EtcFuntion.String_Check("True", NullCheckList.checkBox))
            Else
                Radio_Check(_dataform.radio_decimapoint_1, EtcFuntion.String_Check("True", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_decimapoint_2, EtcFuntion.String_Check("False", NullCheckList.checkBox))
            End If

            If dataList(15) = "0" Then  '공급시간 단위
                Radio_Check(_dataform.radio_supply_min, EtcFuntion.String_Check("True", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_supply_sec, EtcFuntion.String_Check("False", NullCheckList.checkBox))
            ElseIf dataList(15) = "1" Then
                Radio_Check(_dataform.radio_supply_min, EtcFuntion.String_Check("False", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_supply_sec, EtcFuntion.String_Check("True", NullCheckList.checkBox))
            Else
                Radio_Check(_dataform.radio_supply_min, EtcFuntion.String_Check("True", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_supply_sec, EtcFuntion.String_Check("False", NullCheckList.checkBox))
            End If


            If dataList(16) = "0" Then  '제어용 ph센서 모델
                Radio_Check(_dataform.radio_SupplyCycle_1, EtcFuntion.String_Check("True", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_SupplyCycle_2, EtcFuntion.String_Check("False", NullCheckList.checkBox))
            ElseIf dataList(16) = "1" Then
                Radio_Check(_dataform.radio_SupplyCycle_1, EtcFuntion.String_Check("False", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_SupplyCycle_2, EtcFuntion.String_Check("True", NullCheckList.checkBox))
            Else
                Radio_Check(_dataform.radio_SupplyCycle_1, EtcFuntion.String_Check("True", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_SupplyCycle_2, EtcFuntion.String_Check("False", NullCheckList.checkBox))
            End If

            If dataList(17) = "0" Then  '측정용 ph센서 모델
                Radio_Check(_dataform.radio_monitorPhSensor_Y, EtcFuntion.String_Check("True", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_monitorPhSensor_N, EtcFuntion.String_Check("False", NullCheckList.checkBox))
            ElseIf dataList(17) = "1" Then
                Radio_Check(_dataform.radio_monitorPhSensor_Y, EtcFuntion.String_Check("False", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_monitorPhSensor_N, EtcFuntion.String_Check("True", NullCheckList.checkBox))
            Else
                Radio_Check(_dataform.radio_monitorPhSensor_Y, EtcFuntion.String_Check("False", NullCheckList.checkBox))
                Radio_Check(_dataform.radio_monitorPhSensor_N, EtcFuntion.String_Check("False", NullCheckList.checkBox))
            End If





            _dataform.cb_sensor_1.Checked = Convert.ToBoolean(intChange(dataList(18))) ' 실내환경센서 노드
            _dataform.cb_sensor_2.Checked = Convert.ToBoolean(intChange(dataList(19))) ' 배액환경센서 노드
            _dataform.cb_sensor_3.Checked = Convert.ToBoolean(intChange(dataList(20))) ' 배지환경센서 노드

            If dataList(21) = "0" Then  '배지환경센서
                _dataform.radio_sensor_1.Checked = True
            ElseIf dataList(21) = "1" Then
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

            _dataform.datepicker_plantDate.Value = dataList(22)
            _dataform.datepicker_harvestDate.Value = dataList(23)
            _dataform.ud_supplyInterval.Value = EtcFuntion.String_Check(dataList(24), NullCheckList.intValue)


            Set_Config1_Setting.DataSetting(_dataform)

            Set_Config1_Setting.dataSave(_dataform)
            Init_Setting.Area_Init()
            SetComplex1_Setting.dataSave(Global_value.Set_Control_Mix_Form)
            SetComplex2_Setting.dataSave(Global_value.Set_Control_Mix_Form)
            Set_Time1_Setting.SameSetTime1Area(Global_value.Set_Control_Time_Form)
            Set_Time2_Setting.SameSetTime2Area(Global_value.Set_Control_Time_Form)
            SetEtcLine_Setting.dataSave(Global_value.Set_Drive_Form)
            AreaSet_Setting.dataSave(Global_value.Set_Drive_Form)

            PageMove(PageView.SetBase)
            Viewer_SendToServer2("#SR" + "," + deviceIp + "," + "X" + my_id & "," + "#RO" + "," + "#B1" + "," + "1" + "," + "$")
        Catch ex As Exception
            Viewer_SendToServer2("#SR" + "," + deviceIp + "," + "X" + my_id & "," + "#RO" + "," + "#B1" + "," + "2" + "," + "$")
            loadError = loadError & ",s1"
        End Try





    End Sub

    Private Sub BaseSettingRadioButtonDataLoad()

        '양액밸브 작동 기준
        MODULE1.radio_SetValve(1) = Convert.ToInt32(dataList(7))
        '양액 주입 라인 A 라인 라디오 버튼 1
        MODULE1.radio_SetBase(0) = 0
        '양액 주입 라인 B 라인 라디오 버튼 2
        MODULE1.radio_SetBase(1) = 0
        '양액 주입 라인 C 라인 라디오 버튼 3
        MODULE1.radio_SetBase(2) = Convert.ToInt32(dataList(9))
        '양액 주입 라인 D 라인 라디오 버튼 4
        MODULE1.radio_SetBase(3) = Convert.ToInt32(dataList(10))
        '양액 주입 라인 E 라인 라디오 버튼 5
        MODULE1.radio_SetBase(4) = Convert.ToInt32(dataList(11))
        '유량계 라디오 버튼 6
        MODULE1.radio_SetBase(5) = Convert.ToInt32(dataList(12))
        '일사량 센서 라디오 버튼 8
        MODULE1.radio_SetBase(7) = Convert.ToInt32(dataList(13))
        '소수점 이하 라디오 버튼 9
        MODULE1.radio_SetBase(8) = Convert.ToInt32(dataList(14))
        '공급시간 단위 라디오 버튼 10
        MODULE1.radio_SetBase(9) = Convert.ToInt32(dataList(15))
        'ph센서 모델 라디오 버튼 11
        MODULE1.radio_SetBase(10) = Convert.ToInt32(dataList(16))
        ''모니터용 ph센서 모델 라디오 버튼 12
        MODULE1.radio_SetBase(11) = Convert.ToInt32(dataList(17))
        '주변장치 라디오 버튼 12
        MODULE1.radio_SetBase(12) = Convert.ToInt32(dataList(21))

    End Sub
    Private Sub BaseSettingCheckBoxDataLoad()

        '그룹분리 체크
        MODULE1.cb_SetBaseAreaControl = Convert.ToBoolean(intChange(dataList(4)))

        ' 주변장치 실내 환경센서노드 체크박스
        MODULE1.cb_SetBase(0) = Convert.ToBoolean(intChange(dataList(18)))

        ' 주변장치 배엑 측정센서노드 체크박스
        MODULE1.cb_SetBase(1) = Convert.ToBoolean(intChange(dataList(19)))

        ' 주변장치 배지온도.수분 측정장치노드 체크박스
        MODULE1.cb_SetBase(2) = Convert.ToBoolean(intChange(dataList(20)))
    End Sub
    Private Sub BaseSettingUpDownButtonDataLoad()
        '공급 지역 1 업다운 버튼
        '    MODULE1.ud_SetBase(0) = EtcFuntion.String_Check(DataValue("ud_Area1_1_cnt"), NullCheckList.intValue)

        '공급 지역 2-1 업다운 버튼
        MODULE1.ud_SetBase(1) = EtcFuntion.String_Check(dataList(5), NullCheckList.intValue)

        '공급 지역 2-2 업다운 버튼

        MODULE1.ud_SetBase(2) = EtcFuntion.String_Check(dataList(6), NullCheckList.intValue)

        '양액 주입라인 라인 수량 업다운 버튼

        MODULE1.ud_SetBase(3) = EtcFuntion.String_Check(dataList(8), NullCheckList.intValue)


        MODULE1.date_SetBase(0) = Convert.ToDateTime(dataList(22))

        '종료 예상일자
        MODULE1.date_SetBase(1) = Convert.ToDateTime(dataList(23))

        MODULE1.ud_SetBase(4) = EtcFuntion.String_Check(dataList(24), NullCheckList.intValue)

    End Sub
    Private Sub BaseSettingEtcSettingLoad()
        If MODULE1.radio_SetBase(3) = 0 And MODULE1.radio_SetBase(4) = 0 Then
            MODULE1.etc_SetBase = True
        Else
            MODULE1.etc_SetBase = False
        End If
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
        sendData += "#B1" & ","
        sendData += Convert.ToInt32(_dataform.cb_AreaControl.Checked) & ","
        sendData += _dataform.ud_Area2_1_cnt.Value & ","       '1그룹 수
        sendData += _dataform.ud_Area2_2_cnt.Value & ","       '2그룹 수

        If _dataform.radio_100.Checked = True Then
            sendData += "0" & ","
        ElseIf _dataform.radio_150.Checked Then
            sendData += "1" & ","
        ElseIf _dataform.radio_200.Checked Then
            sendData += "2" & ","
        Else
            sendData += "0" & ","
        End If


        sendData += _dataform.ud_Line_1_cnt.Value & "," ' 라인 수

        If _dataform.radio_Cline_1.Checked = True Then  'c라인 라디오
            sendData += "0" & ","
        ElseIf _dataform.radio_Cline_2.Checked = True Then
            sendData += "1" & ","
        Else
            sendData += "2" & ","
        End If




        If _dataform.radio_Dline_1.Checked = True Then 'd라인 라디오
            sendData += "0" & ","
        ElseIf _dataform.radio_Dline_2.Checked = True Then
            sendData += "1" & ","
        ElseIf _dataform.radio_Dline_3.Checked = True Then
            sendData += "2" & ","
        ElseIf _dataform.radio_Dline_4.Checked = True Then
            sendData += "3" & ","
        Else
            sendData += "4" & ","
        End If


        If _dataform.radio_Eline_1.Checked Then  'e라인 라디오
            sendData += "0" & ","
        ElseIf _dataform.radio_Eline_2.Checked Then
            sendData += "1" & ","
        ElseIf _dataform.radio_Eline_3.Checked Then
            sendData += "2" & ","
        Else
            sendData += "3" & ","
        End If


        If _dataform.radio_FlowMeter_Y.Checked = True Then  '유량계 유무
            sendData += "0" & ","
        ElseIf _dataform.radio_FlowMeter_N.Checked = True Then
            sendData += "1" & ","
        Else
            sendData += "1" & ","
        End If

        If _dataform.radio_Insolation_Y.Checked = True Then  '일사센서 유무
            sendData += "0" & ","
        ElseIf _dataform.radio_Insolation_N.Checked = True Then
            sendData += "1" & ","
        Else
            sendData += "1" & ","
        End If


        If _dataform.radio_decimapoint_1.Checked = True Then  '소수점 표시
            sendData += "0" & ","
        ElseIf _dataform.radio_decimapoint_2.Checked = True Then
            sendData += "1" & ","
        Else
            sendData += "0" & ","
        End If

        If _dataform.radio_supply_min.Checked = True Then  '공급시간 단위
            sendData += "0" & ","
        ElseIf _dataform.radio_supply_sec.Checked = True Then
            sendData += "1" & ","
        Else
            sendData += "0" & ","
        End If




        If _dataform.radio_SupplyCycle_1.Checked = True Then  '관수 주기
            sendData += "0" & ","
        ElseIf _dataform.radio_SupplyCycle_2.Checked = True Then
            sendData += "1" & ","
        Else
            sendData += "0" & ","
        End If




        If _dataform.radio_monitorPhSensor_Y.Checked = True Then  '측정용 ph센서 모델
            sendData += "0" & ","
        ElseIf _dataform.radio_monitorPhSensor_N.Checked = True Then
            sendData += "1" & ","
        Else
            sendData += "1" & ","
        End If





        sendData += Convert.ToInt32(_dataform.cb_sensor_1.Checked) & "," ' 실내환경센서 노드"
        sendData += Convert.ToInt32(_dataform.cb_sensor_2.Checked) & "," ' 배액환경센서 노드"
        sendData += Convert.ToInt32(_dataform.cb_sensor_3.Checked) & "," ' 배지환경센서 노드"

        If _dataform.radio_sensor_1.Checked = True Then  '배지환경센서
            sendData += "0" & ","
        ElseIf _dataform.radio_sensor_2.Checked = True Then
            sendData += "1" & ","
        Else
            sendData += "2" & ","
        End If


        sendData += _dataform.datepicker_plantDate.Value & ","
        sendData += _dataform.datepicker_harvestDate.Value & ","
        sendData += _dataform.ud_supplyInterval.Value & ","  '관수주기 데이터

        Return sendData
    End Function

End Module



