Public Module ControlMode_Setting
    Dim dataList As List(Of String) = New List(Of String)
    Dim _dataform As Set_Drive
    Dim Data As String = ""


    Dim lengthCount As Integer = 0




    Sub dataSave(ByVal form As Set_Drive)

        _dataform = form
        ControlMode_LocalRadioButtonValueSetting()
        ControlMode_LocalCheckBoxValueSetting()

        dataList.Add(_dataform.radio_Control_Mix.Checked.ToString)
        dataList.Add(_dataform.radio_Control_Time.Checked.ToString)
        dataList.Add(_dataform.radio_Control_Self.Checked.ToString)

        dataList.Add(_dataform.radio_supply_Time.Checked.ToString)
        dataList.Add(_dataform.radio_supply_meter.Checked.ToString)
        ' dataList.Add(_dataform.cb_mix_startSupply.Checked.ToString)
        dataList.Add(_dataform.cb_SelfControl_Area1.Checked.ToString)
        dataList.Add(_dataform.cb_SelfControl_Area2.Checked.ToString)
        dataList.Add(_dataform.cb_SelfControl_Area3.Checked.ToString)
        dataList.Add(_dataform.cb_SelfControl_Area4.Checked.ToString)
        dataList.Add(_dataform.cb_SelfControl_Area5.Checked.ToString)
        dataList.Add(_dataform.cb_SelfControl_Area6.Checked.ToString)
        dataList.Add(_dataform.cb_SelfControl_Area7.Checked.ToString)
        dataList.Add(_dataform.cb_SelfControl_Area8.Checked.ToString)
        dataList.Add(_dataform.cb_SelfControl_Area9.Checked.ToString)
        dataList.Add(_dataform.cb_SelfControl_Area10.Checked.ToString)
        dataList.Add(_dataform.cb_SelfControl_Area11.Checked.ToString)
        dataList.Add(_dataform.cb_SelfControl_Area12.Checked.ToString)



        Funtion_FileIO.File_Save(Main, "ControlMode.ini", dataList)

        dataList.Clear()

    End Sub


    Private Sub ControlMode_LocalRadioButtonValueSetting()

        '복합,시간,수동 제어 선택
        If _dataform.radio_Control_Mix.Checked = True Then
            MODULE1.radio_ControlMode(0) = 0
        ElseIf _dataform.radio_Control_Time.Checked = True Then
            MODULE1.radio_ControlMode(0) = 1
        Else
            MODULE1.radio_ControlMode(0) = 2
        End If

        '시간제어에서 시간간격,인정간격
        If _dataform.radio_supply_Time.Checked = True Then
            MODULE1.radio_ControlMode(1) = 0
        Else
            MODULE1.radio_ControlMode(1) = 1
        End If





    End Sub

    Private Sub ControlMode_LocalCheckBoxValueSetting()
        '수동제어 구역
        MODULE1.cb_ControlMode(0) = _dataform.cb_SelfControl_Area1.Checked
        MODULE1.cb_ControlMode(1) = _dataform.cb_SelfControl_Area2.Checked
        MODULE1.cb_ControlMode(2) = _dataform.cb_SelfControl_Area3.Checked
        MODULE1.cb_ControlMode(3) = _dataform.cb_SelfControl_Area4.Checked
        MODULE1.cb_ControlMode(4) = _dataform.cb_SelfControl_Area5.Checked
        MODULE1.cb_ControlMode(5) = _dataform.cb_SelfControl_Area6.Checked
        MODULE1.cb_ControlMode(6) = _dataform.cb_SelfControl_Area7.Checked
        MODULE1.cb_ControlMode(7) = _dataform.cb_SelfControl_Area8.Checked
        MODULE1.cb_ControlMode(8) = _dataform.cb_SelfControl_Area9.Checked
        MODULE1.cb_ControlMode(9) = _dataform.cb_SelfControl_Area10.Checked
        MODULE1.cb_ControlMode(10) = _dataform.cb_SelfControl_Area11.Checked
        MODULE1.cb_ControlMode(11) = _dataform.cb_SelfControl_Area12.Checked

        ' MODULE1.cb_mix_start = _dataform.cb_mix_startSupply.Checked
    End Sub


End Module


