Public Module SetEtcLine_Setting
    Dim dataList As List(Of String) = New List(Of String)
    Dim _dataform As Set_Drive
    Dim Data As String = ""


    Dim lengthCount As Integer = 0




    Sub dataSave(ByVal form As Set_Drive)

        _dataform = form
        SetEtc_LocalRadioButtonValueSetting()
        SetEtc_LocalUpDownButtonValueSetting()

        dataList.Add(_dataform.ud_DLine_inhale_StartTime.Value.ToString)
        dataList.Add(_dataform.ud_DLine_inhale_StopTime.Value.ToString)

        dataList.Add(_dataform.cb_EtcDLine_1AreaUse.Checked.ToString)
        dataList.Add(_dataform.cb_EtcDLine_2AreaUse.Checked.ToString)
        'dataList.Add(_dataform.cb_EtcDLine_allUse.Checked.ToString)
        dataList.Add(_dataform.cb_EtcDLine_NotUse.Checked.ToString)

        dataList.Add(_dataform.ud_ELine_inhale_StartTime.Value.ToString)
        dataList.Add(_dataform.ud_ELine_inhale_StopTime.Value.ToString)

        dataList.Add(_dataform.cb_EtcELine_1AreaUse.Checked.ToString)
        dataList.Add(_dataform.cb_EtcELine_2AreaUse.Checked.ToString)
        'dataList.Add(_dataform.radio_EtcELine_allUse.Checked.ToString)
        dataList.Add(_dataform.cb_EtcELine_NotUse.Checked.ToString)






        Funtion_FileIO.File_Save(Main, "SetEtcLine.ini", dataList)

        dataList.Clear()

    End Sub

    Private Sub SetEtc_LocalRadioButtonValueSetting()


        If _dataform.cb_EtcDLine_NotUse.Checked = True Then
            MODULE1.radio_Set_EtcLine_D = 3
        ElseIf _dataform.cb_EtcDLine_1AreaUse.Checked = True And _dataform.cb_EtcDLine_2AreaUse.Checked = True Then
            MODULE1.radio_Set_EtcLine_D = 2
        ElseIf _dataform.cb_EtcDLine_1AreaUse.Checked = False And _dataform.cb_EtcDLine_2AreaUse.Checked = True Then
            MODULE1.radio_Set_EtcLine_D = 1
        ElseIf _dataform.cb_EtcDLine_1AreaUse.Checked = True And _dataform.cb_EtcDLine_2AreaUse.Checked = False Then
            MODULE1.radio_Set_EtcLine_D = 0
        ElseIf _dataform.cb_EtcDLine_1AreaUse.Checked = False And _dataform.cb_EtcDLine_2AreaUse.Checked = False Then
            MODULE1.radio_Set_EtcLine_D = 3
        End If

        If _dataform.cb_EtcELine_NotUse.Checked = True Then
            MODULE1.radio_Set_EtcLine_E = 3
        ElseIf _dataform.cb_EtcELine_1AreaUse.Checked = True And _dataform.cb_EtcELine_2AreaUse.Checked = True Then
            MODULE1.radio_Set_EtcLine_E = 2
        ElseIf _dataform.cb_EtcELine_1AreaUse.Checked = False And _dataform.cb_EtcELine_2AreaUse.Checked = True Then
            MODULE1.radio_Set_EtcLine_E = 1
        ElseIf _dataform.cb_EtcELine_1AreaUse.Checked = True And _dataform.cb_EtcELine_2AreaUse.Checked = False Then
            MODULE1.radio_Set_EtcLine_E = 0
        ElseIf _dataform.cb_EtcELine_1AreaUse.Checked = False And _dataform.cb_EtcELine_2AreaUse.Checked = False Then
            MODULE1.radio_Set_EtcLine_E = 3
        End If


        ''d라인 사용 선택
        'If _dataform.radio_EtcDLine_1AreaUse.Checked = True Then
        '    MODULE1.radio_Set_EtcLine_D = 0
        'ElseIf _dataform.radio_EtcDLine_2AreaUse.Checked = True Then
        '    MODULE1.radio_Set_EtcLine_D = 1
        'ElseIf _dataform.radio_EtcDLine_allUse.Checked = True Then
        '    MODULE1.radio_Set_EtcLine_D = 2
        'Else
        '    MODULE1.radio_Set_EtcLine_D = 3
        'End If

        ''e라인 사용 선택
        'If _dataform.radio_EtcELine_1AreaUse.Checked = True Then
        '    MODULE1.radio_Set_EtcLine_E = 0
        'ElseIf _dataform.radio_EtcELine_2AreaUse.Checked = True Then
        '    MODULE1.radio_Set_EtcLine_E = 1
        'ElseIf _dataform.radio_EtcELine_allUse.Checked = True Then
        '    MODULE1.radio_Set_EtcLine_E = 2
        'Else
        '    MODULE1.radio_Set_EtcLine_E = 3
        'End If

    End Sub

    Private Sub SetEtc_LocalUpDownButtonValueSetting()

        MODULE1.ud_Set_EtcLine_D(0) = _dataform.ud_DLine_inhale_StartTime.Value
        MODULE1.ud_Set_EtcLine_D(1) = _dataform.ud_DLine_inhale_StopTime.Value

        MODULE1.ud_Set_EtcLine_E(0) = _dataform.ud_ELine_inhale_StartTime.Value
        MODULE1.ud_Set_EtcLine_E(1) = _dataform.ud_ELine_inhale_StopTime.Value
 
    End Sub

End Module
