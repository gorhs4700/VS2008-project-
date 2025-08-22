Public Module SetEtcLine_Reder
    Dim dataPointList As Dictionary(Of String, Integer) = New Dictionary(Of String, Integer)
    Dim dataList() As String
    Dim _dataform As Set_Drive
    Dim index As Integer = -1


    Sub SetEtcLine_Reder_Init()

        dataPointList.Add("ud_DLine_inhale_StartTime", 0)
        dataPointList.Add("ud_DLine_inhale_StopTime", 1)

        dataPointList.Add("cb_EtcDLine_1AreaUse", 2)
        dataPointList.Add("cb_EtcDLine_2AreaUse", 3)
        'dataPointList.Add("cb_EtcDLine_allUse", 4)
        dataPointList.Add("cb_EtcDLine_NotUse", 4)

        dataPointList.Add("ud_ELine_inhale_StartTime", 5)
        dataPointList.Add("ud_ELine_inhale_StopTime", 6)

        dataPointList.Add("cb_EtcELine_1AreaUse", 7)
        dataPointList.Add("cb_EtcELine_2AreaUse", 8)
        'dataPointList.Add("cb_EtcELine_allUse", 10)
        dataPointList.Add("cb_EtcELine_NotUse", 9)

      


    End Sub


    Sub DataLoad(ByVal form As Set_Drive, ByVal path As String)

        _dataform = form
        Dim data As String = Funtion_FileIO.File_Load(Main, path)
        If data = "" Then
            loadError = loadError & ",d3"
            Return
        End If
        dataList = data.Split(",")

        Try
            SetEtcLine_Reder_Init()
            SetEtc_LocalRadioButtonValueLoad()
            SetEtc_LocalUpDownButtonValueLoad()

            _dataform.ud_DLine_inhale_StartTime.Value = EtcFuntion.String_Check(DataValue("ud_DLine_inhale_StartTime"), NullCheckList.intValue)
            _dataform.ud_DLine_inhale_StopTime.Value = EtcFuntion.String_Check(DataValue("ud_DLine_inhale_StopTime"), NullCheckList.intValue)


            Radio_Check(_dataform.cb_EtcDLine_1AreaUse, EtcFuntion.String_Check(DataValue("cb_EtcDLine_1AreaUse"), NullCheckList.checkBox))
            Radio_Check(_dataform.cb_EtcDLine_2AreaUse, EtcFuntion.String_Check(DataValue("cb_EtcDLine_2AreaUse"), NullCheckList.checkBox))
            '  Radio_Check(_dataform.cb_EtcDLine_allUse, EtcFuntion.String_Check(DataValue("radio_EtcDLine_allUse"), NullCheckList.checkBox))
            Radio_Check(_dataform.cb_EtcDLine_NotUse, EtcFuntion.String_Check(DataValue("cb_EtcDLine_NotUse"), NullCheckList.checkBox))


            _dataform.ud_ELine_inhale_StartTime.Value = EtcFuntion.String_Check(DataValue("ud_ELine_inhale_StartTime"), NullCheckList.intValue)
            _dataform.ud_ELine_inhale_StopTime.Value = EtcFuntion.String_Check(DataValue("ud_ELine_inhale_StopTime"), NullCheckList.intValue)

            Radio_Check(_dataform.cb_EtcELine_1AreaUse, EtcFuntion.String_Check(DataValue("cb_EtcELine_1AreaUse"), NullCheckList.checkBox))
            Radio_Check(_dataform.cb_EtcELine_2AreaUse, EtcFuntion.String_Check(DataValue("cb_EtcELine_2AreaUse"), NullCheckList.checkBox))
            '    Radio_Check(_dataform.cb_EtcELine_allUse, EtcFuntion.String_Check(DataValue("radio_EtcELine_allUse"), NullCheckList.checkBox))
            Radio_Check(_dataform.cb_EtcELine_NotUse, EtcFuntion.String_Check(DataValue("cb_EtcELine_NotUse"), NullCheckList.checkBox))











            'If _dataform.cb_EtcDLine_NotUse.Checked = True Then
            '    _dataform.cb_EtcDLine_1AreaUse.Enabled = False
            '    _dataform.cb_EtcDLine_2AreaUse.Enabled = False
            '    _dataform.cb_EtcDLine_1AreaUse.CheckBoxBackColor = Color.Gray
            '    _dataform.cb_EtcDLine_2AreaUse.CheckBoxBackColor = Color.Gray
            'Else
            '    _dataform.cb_EtcDLine_1AreaUse.Enabled = True
            '    _dataform.cb_EtcDLine_2AreaUse.Enabled = True
            '    _dataform.cb_EtcDLine_1AreaUse.CheckBoxBackColor = Color.White
            '    _dataform.cb_EtcDLine_2AreaUse.CheckBoxBackColor = Color.White
            'End If



            'If _dataform.cb_EtcELine_NotUse.Checked = True Then
            '    _dataform.cb_EtcELine_1AreaUse.Enabled = False
            '    _dataform.cb_EtcELine_2AreaUse.Enabled = False
            '    _dataform.cb_EtcELine_1AreaUse.CheckBoxBackColor = Color.Gray
            '    _dataform.cb_EtcELine_2AreaUse.CheckBoxBackColor = Color.Gray
            'Else
            '    _dataform.cb_EtcELine_1AreaUse.Enabled = True
            '    _dataform.cb_EtcELine_2AreaUse.Enabled = True
            '    _dataform.cb_EtcELine_1AreaUse.CheckBoxBackColor = Color.White
            '    _dataform.cb_EtcELine_2AreaUse.CheckBoxBackColor = Color.White
            'End If



        Catch ex As Exception
            loadError = loadError & ",d3"
        End Try



    End Sub



    Private Sub SetEtc_LocalRadioButtonValueLoad()

        'd라인 사용 선택
        'If EtcFuntion.String_Check(DataValue("radio_EtcDLine_1AreaUse"), NullCheckList.checkBox) = True Then
        '    MODULE1.radio_Set_EtcLine_D = 0
        'ElseIf EtcFuntion.String_Check(DataValue("radio_EtcDLine_2AreaUse"), NullCheckList.checkBox) = True Then
        '    MODULE1.radio_Set_EtcLine_D = 1
        'ElseIf EtcFuntion.String_Check(DataValue("radio_EtcDLine_allUse"), NullCheckList.checkBox) = True Then
        '    MODULE1.radio_Set_EtcLine_D = 2
        'Else
        '    MODULE1.radio_Set_EtcLine_D = 3
        'End If

        ''e라인 사용 선택
        'If EtcFuntion.String_Check(DataValue("radio_EtcELine_1AreaUse"), NullCheckList.checkBox) = True Then
        '    MODULE1.radio_Set_EtcLine_E = 0
        'ElseIf EtcFuntion.String_Check(DataValue("radio_EtcELine_2AreaUse"), NullCheckList.checkBox) = True Then
        '    MODULE1.radio_Set_EtcLine_E = 1
        'ElseIf EtcFuntion.String_Check(DataValue("radio_EtcELine_allUse"), NullCheckList.checkBox) = True Then
        '    MODULE1.radio_Set_EtcLine_E = 2
        'Else
        '    MODULE1.radio_Set_EtcLine_E = 3
        'End If

        If EtcFuntion.String_Check(DataValue("cb_EtcDLine_NotUse"), NullCheckList.checkBox) = True Then
            MODULE1.radio_Set_EtcLine_D = 3
        ElseIf EtcFuntion.String_Check(DataValue("cb_EtcDLine_1AreaUse"), NullCheckList.checkBox) = True And EtcFuntion.String_Check(DataValue("cb_EtcDLine_2AreaUse"), NullCheckList.checkBox) = True Then
            MODULE1.radio_Set_EtcLine_D = 2
        ElseIf EtcFuntion.String_Check(DataValue("cb_EtcDLine_1AreaUse"), NullCheckList.checkBox) = False And EtcFuntion.String_Check(DataValue("cb_EtcDLine_2AreaUse"), NullCheckList.checkBox) = True Then
            MODULE1.radio_Set_EtcLine_D = 1
        ElseIf EtcFuntion.String_Check(DataValue("cb_EtcDLine_1AreaUse"), NullCheckList.checkBox) = True And EtcFuntion.String_Check(DataValue("cb_EtcDLine_2AreaUse"), NullCheckList.checkBox) = False Then
            MODULE1.radio_Set_EtcLine_D = 0
        ElseIf EtcFuntion.String_Check(DataValue("cb_EtcDLine_1AreaUse"), NullCheckList.checkBox) = False And EtcFuntion.String_Check(DataValue("cb_EtcDLine_2AreaUse"), NullCheckList.checkBox) = False Then
            MODULE1.radio_Set_EtcLine_D = 3
        End If

        If EtcFuntion.String_Check(DataValue("cb_EtcELine_NotUse"), NullCheckList.checkBox) = True Then
            MODULE1.radio_Set_EtcLine_E = 3
        ElseIf EtcFuntion.String_Check(DataValue("cb_EtcELine_1AreaUse"), NullCheckList.checkBox) = True And EtcFuntion.String_Check(DataValue("cb_EtcELine_2AreaUse"), NullCheckList.checkBox) = True Then
            MODULE1.radio_Set_EtcLine_E = 2
        ElseIf EtcFuntion.String_Check(DataValue("cb_EtcELine_1AreaUse"), NullCheckList.checkBox) = False And EtcFuntion.String_Check(DataValue("cb_EtcELine_2AreaUse"), NullCheckList.checkBox) = True Then
            MODULE1.radio_Set_EtcLine_E = 1
        ElseIf EtcFuntion.String_Check(DataValue("cb_EtcELine_1AreaUse"), NullCheckList.checkBox) = True And EtcFuntion.String_Check(DataValue("cb_EtcELine_2AreaUse"), NullCheckList.checkBox) = False Then
            MODULE1.radio_Set_EtcLine_E = 0
        ElseIf EtcFuntion.String_Check(DataValue("cb_EtcELine_1AreaUse"), NullCheckList.checkBox) = False And EtcFuntion.String_Check(DataValue("cb_EtcELine_2AreaUse"), NullCheckList.checkBox) = False Then
            MODULE1.radio_Set_EtcLine_E = 3
        End If



    End Sub

    Private Sub SetEtc_LocalUpDownButtonValueLoad()

        MODULE1.ud_Set_EtcLine_D(0) = EtcFuntion.String_Check(DataValue("ud_DLine_inhale_StartTime"), NullCheckList.intValue)
        MODULE1.ud_Set_EtcLine_D(1) = EtcFuntion.String_Check(DataValue("ud_DLine_inhale_StopTime"), NullCheckList.intValue)

        MODULE1.ud_Set_EtcLine_E(0) = EtcFuntion.String_Check(DataValue("ud_ELine_inhale_StartTime"), NullCheckList.intValue)
        MODULE1.ud_Set_EtcLine_E(1) = EtcFuntion.String_Check(DataValue("ud_ELine_inhale_StopTime"), NullCheckList.intValue)

    End Sub

    Sub Radio_Check(ByRef radiobtn As SmartX.SmartCheckBox, ByRef isCheck As Boolean)

        If isCheck = True Then
            radiobtn.Checked = True
        End If
    End Sub



    Function IndexValue() As Integer

        index += 1
        Return index

    End Function

    Function DataValue(ByVal key As String) As String

        If dataList.Length - 2 >= dataPointList(key) Then
            Return dataList(dataPointList(key))
        End If
        Return ""
    End Function

End Module
