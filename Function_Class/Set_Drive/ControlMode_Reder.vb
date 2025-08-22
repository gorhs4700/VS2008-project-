Public Module ControlMode_Reder
    Dim dataPointList As Dictionary(Of String, Integer) = New Dictionary(Of String, Integer)
    Dim dataList() As String
    Dim _dataform As Set_Drive



    Sub ControlMode_Reder_Init()

        dataPointList.Add("radio_Control_Mix", 0) '제어방식 선택
        dataPointList.Add("radio_Control_Time", 1)
        dataPointList.Add("radio_Control_Self", 2)


        dataPointList.Add("radio_supply_Time", 3) '시간제어 공급방식
        dataPointList.Add("radio_supply_meter", 4)

        dataPointList.Add("cb_mix_start", 5)
        dataPointList.Add("cb_SelfControl_Area1", 6)
        dataPointList.Add("cb_SelfControl_Area2", 7)
        dataPointList.Add("cb_SelfControl_Area3", 8)
        dataPointList.Add("cb_SelfControl_Area4", 9)
        dataPointList.Add("cb_SelfControl_Area5", 10)
        dataPointList.Add("cb_SelfControl_Area6", 11)
        dataPointList.Add("cb_SelfControl_Area7", 12)
        dataPointList.Add("cb_SelfControl_Area8", 13)
        dataPointList.Add("cb_SelfControl_Area9", 14)
        dataPointList.Add("cb_SelfControl_Area10", 15)
        dataPointList.Add("cb_SelfControl_Area11", 16)
        dataPointList.Add("cb_SelfControl_Area12", 17)









    End Sub



    Sub DataLoad(ByVal form As Set_Drive, ByVal path As String)

        _dataform = form
        Dim data As String = Funtion_FileIO.File_Load(Main, path)
        If data = "" Then
            loadError = loadError & ",d2"
            Return
        End If
        dataList = data.Split(",")
        '_dataform.radio_MeterSupply = Radio_Check(EtcFuntion.String_Check(DataValue( "radio_Area1", NullCheckList.checkBox)


        Try

            ControlMode_Reder_Init()

            ControlMode_LocalRadioButtonValueLoad()
            ControlMode_LocalCheckBoxValueLoad()


            Radio_Check(_dataform.radio_Control_Mix, EtcFuntion.String_Check(DataValue("radio_Control_Mix"), NullCheckList.checkBox))
            Radio_Check(_dataform.radio_Control_Time, EtcFuntion.String_Check(DataValue("radio_Control_Time"), NullCheckList.checkBox))
            Radio_Check(_dataform.radio_Control_Self, EtcFuntion.String_Check(DataValue("radio_Control_Self"), NullCheckList.checkBox))


            If _dataform.radio_Control_Time.Checked = True Then
                _dataform.radio_supply_Time.RadioBackColor = Color.White
                _dataform.radio_supply_Time.Enabled = True
                _dataform.radio_supply_meter.RadioBackColor = Color.White
                _dataform.radio_supply_meter.Enabled = True
            Else
                _dataform.radio_supply_Time.RadioBackColor = Color.Gray
                _dataform.radio_supply_Time.Enabled = False
                _dataform.radio_supply_meter.RadioBackColor = Color.Gray
                _dataform.radio_supply_meter.Enabled = False
            End If

            ' If MODULE1.radio_ControlMode(0) = 1 Then
            Radio_Check(_dataform.radio_supply_Time, EtcFuntion.String_Check(DataValue("radio_supply_Time"), NullCheckList.checkBox))
            Radio_Check(_dataform.radio_supply_meter, EtcFuntion.String_Check(DataValue("radio_supply_meter"), NullCheckList.checkBox))
            'End If

            'If MODULE1.radio_ControlMode(0) = 0 Then
            '    _dataform.cb_mix_startSupply.Checked = EtcFuntion.String_Check(DataValue("cb_mix_start"), NullCheckList.checkBox)
            'End If

            '_dataform.cb_SelfControl_Area1.Checked = EtcFuntion.String_Check(DataValue("cb_SelfControl_Area1"), NullCheckList.checkBox)
            '_dataform.cb_SelfControl_Area2.Checked = EtcFuntion.String_Check(DataValue("cb_SelfControl_Area2"), NullCheckList.checkBox)
            '_dataform.cb_SelfControl_Area3.Checked = EtcFuntion.String_Check(DataValue("cb_SelfControl_Area3"), NullCheckList.checkBox)
            '_dataform.cb_SelfControl_Area4.Checked = EtcFuntion.String_Check(DataValue("cb_SelfControl_Area4"), NullCheckList.checkBox)
            '_dataform.cb_SelfControl_Area5.Checked = EtcFuntion.String_Check(DataValue("cb_SelfControl_Area5"), NullCheckList.checkBox)
            '_dataform.cb_SelfControl_Area6.Checked = EtcFuntion.String_Check(DataValue("cb_SelfControl_Area6"), NullCheckList.checkBox)
            '_dataform.cb_SelfControl_Area7.Checked = EtcFuntion.String_Check(DataValue("cb_SelfControl_Area7"), NullCheckList.checkBox)
            '_dataform.cb_SelfControl_Area8.Checked = EtcFuntion.String_Check(DataValue("cb_SelfControl_Area8"), NullCheckList.checkBox)
            '_dataform.cb_SelfControl_Area9.Checked = EtcFuntion.String_Check(DataValue("cb_SelfControl_Area9"), NullCheckList.checkBox)
            '_dataform.cb_SelfControl_Area10.Checked = EtcFuntion.String_Check(DataValue("cb_SelfControl_Area10"), NullCheckList.checkBox)
            '_dataform.cb_SelfControl_Area11.Checked = EtcFuntion.String_Check(DataValue("cb_SelfControl_Area11"), NullCheckList.checkBox)
            '_dataform.cb_SelfControl_Area12.Checked = EtcFuntion.String_Check(DataValue("cb_SelfControl_Area12"), NullCheckList.checkBox)
        Catch ex As Exception

            loadError = loadError & ",d2"

        End Try








    End Sub

    Private Sub ControlMode_LocalRadioButtonValueLoad()

        '복합,시간,수동 제어 선택
        If EtcFuntion.String_Check(DataValue("radio_Control_Mix"), NullCheckList.checkBox) = True Then
            MODULE1.radio_ControlMode(0) = 0
        ElseIf EtcFuntion.String_Check(DataValue("radio_Control_Time"), NullCheckList.checkBox) = True Then
            MODULE1.radio_ControlMode(0) = 1
        Else
            MODULE1.radio_ControlMode(0) = 2
        End If

        '시간제어에서 시간간격,인정간격
        If EtcFuntion.String_Check(DataValue("radio_supply_Time"), NullCheckList.checkBox) = True Then
            MODULE1.radio_ControlMode(1) = 0
        Else
            MODULE1.radio_ControlMode(1) = 1
        End If

        '복합제어 최초관수
        ' MODULE1.cb_mix_start = EtcFuntion.String_Check(DataValue("cb_mix_start"), NullCheckList.checkBox)
    End Sub

    Private Sub ControlMode_LocalCheckBoxValueLoad()
        '수동제어 구역
        MODULE1.cb_ControlMode(0) = EtcFuntion.String_Check(DataValue("cb_SelfControl_Area1"), NullCheckList.checkBox)
        MODULE1.cb_ControlMode(1) = EtcFuntion.String_Check(DataValue("cb_SelfControl_Area2"), NullCheckList.checkBox)
        MODULE1.cb_ControlMode(2) = EtcFuntion.String_Check(DataValue("cb_SelfControl_Area3"), NullCheckList.checkBox)
        MODULE1.cb_ControlMode(3) = EtcFuntion.String_Check(DataValue("cb_SelfControl_Area4"), NullCheckList.checkBox)
        MODULE1.cb_ControlMode(4) = EtcFuntion.String_Check(DataValue("cb_SelfControl_Area5"), NullCheckList.checkBox)
        MODULE1.cb_ControlMode(5) = EtcFuntion.String_Check(DataValue("cb_SelfControl_Area6"), NullCheckList.checkBox)
        MODULE1.cb_ControlMode(6) = EtcFuntion.String_Check(DataValue("cb_SelfControl_Area7"), NullCheckList.checkBox)
        MODULE1.cb_ControlMode(7) = EtcFuntion.String_Check(DataValue("cb_SelfControl_Area8"), NullCheckList.checkBox)
        MODULE1.cb_ControlMode(8) = EtcFuntion.String_Check(DataValue("cb_SelfControl_Area9"), NullCheckList.checkBox)
        MODULE1.cb_ControlMode(9) = EtcFuntion.String_Check(DataValue("cb_SelfControl_Area10"), NullCheckList.checkBox)
        MODULE1.cb_ControlMode(10) = EtcFuntion.String_Check(DataValue("cb_SelfControl_Area11"), NullCheckList.checkBox)
        MODULE1.cb_ControlMode(11) = EtcFuntion.String_Check(DataValue("cb_SelfControl_Area12"), NullCheckList.checkBox)
    End Sub



    Sub Radio_Check(ByRef radiobtn As SmartX.SmartRadioButton, ByRef isCheck As Boolean)

        If isCheck = True Then
            radiobtn.Checked = True

        End If
    End Sub

    Function DataValue(ByVal key As String) As String

        If dataList.Length - 2 >= dataPointList(key) Then
            Return dataList(dataPointList(key))
        End If
        Return ""
    End Function
End Module
