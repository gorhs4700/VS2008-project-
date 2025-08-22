Imports DataComm
Imports System.Net
Imports System.Text

Public Module Set_EtcLine_Event

    Dim dataPointList As Dictionary(Of String, Integer) = New Dictionary(Of String, Integer)
    Dim dataList() As String
    Dim _dataform As Set_Drive








    Sub DataLoad(ByVal form As Set_Drive, ByVal data() As String)

        _dataform = form
        dataList = data


        Try







            SetEtc_LocalRadioButtonValueSetting()
            SetEtc_LocalUpDownButtonValueSetting()

            _dataform.ud_DLine_inhale_StartTime.Value = EtcFuntion.String_Check(dataList(4), NullCheckList.intValue)
            _dataform.ud_DLine_inhale_StopTime.Value = EtcFuntion.String_Check(dataList(5), NullCheckList.intValue)    '1그룹 수


            If dataList(6) = "0" Then
                _dataform.cb_EtcDLine_1AreaUse.Checked = True
                _dataform.cb_EtcDLine_2AreaUse.Checked = False
                _dataform.cb_EtcDLine_NotUse.Checked = False
            ElseIf dataList(6) = "1" Then
                _dataform.cb_EtcDLine_1AreaUse.Checked = False
                _dataform.cb_EtcDLine_2AreaUse.Checked = True
                _dataform.cb_EtcDLine_NotUse.Checked = False
            ElseIf dataList(6) = "2" Then
                _dataform.cb_EtcDLine_1AreaUse.Checked = True
                _dataform.cb_EtcDLine_2AreaUse.Checked = True
                _dataform.cb_EtcDLine_NotUse.Checked = False
            Else
                _dataform.cb_EtcDLine_1AreaUse.Checked = False
                _dataform.cb_EtcDLine_2AreaUse.Checked = False
                _dataform.cb_EtcDLine_NotUse.Checked = True
            End If


            _dataform.ud_ELine_inhale_StartTime.Value = EtcFuntion.String_Check(dataList(7), NullCheckList.intValue)
            _dataform.ud_ELine_inhale_StopTime.Value = EtcFuntion.String_Check(dataList(8), NullCheckList.intValue)    '1그룹 수


            If dataList(9) = "0" Then
                _dataform.cb_EtcELine_1AreaUse.Checked = True
                _dataform.cb_EtcELine_2AreaUse.Checked = False
                _dataform.cb_EtcELine_NotUse.Checked = False
            ElseIf dataList(9) = "1" Then
                _dataform.cb_EtcELine_1AreaUse.Checked = False
                _dataform.cb_EtcELine_2AreaUse.Checked = True
                _dataform.cb_EtcELine_NotUse.Checked = False
            ElseIf dataList(9) = "2" Then
                _dataform.cb_EtcELine_1AreaUse.Checked = True
                _dataform.cb_EtcELine_2AreaUse.Checked = True
                _dataform.cb_EtcELine_NotUse.Checked = False
            Else
                _dataform.cb_EtcELine_1AreaUse.Checked = False
                _dataform.cb_EtcELine_2AreaUse.Checked = False
                _dataform.cb_EtcELine_NotUse.Checked = True
            End If




            SetEtcLine_Setting.dataSave(form)
            PageMove(PageView.EtcLine)
            Viewer_SendToServer2("#SR" + "," + deviceIp + "," + "X" + my_id & ","  + "#RO" + "," + "#D3" + "," + "1" + "," + "$")
        Catch ex As Exception
            Viewer_SendToServer2("#SR" + "," + deviceIp + "," + "X" + my_id & "," + "#RO" + "," + "#D3" + "," + "2" + "," + "$")
            loadError = loadError & ",d1"
        End Try





    End Sub


    Private Sub SetEtc_LocalRadioButtonValueSetting()

        'd라인 사용 선택
     
        MODULE1.radio_Set_EtcLine_D = Convert.ToInt32(dataList(6))


        'e라인 사용 선택
     
        MODULE1.radio_Set_EtcLine_E = Convert.ToInt32(dataList(9))
  
    End Sub

    Private Sub SetEtc_LocalUpDownButtonValueSetting()

        MODULE1.ud_Set_EtcLine_D(0) = EtcFuntion.String_Check(dataList(4), NullCheckList.intValue)
        MODULE1.ud_Set_EtcLine_D(1) = EtcFuntion.String_Check(dataList(5), NullCheckList.intValue)

        MODULE1.ud_Set_EtcLine_E(0) = EtcFuntion.String_Check(dataList(7), NullCheckList.intValue)
        MODULE1.ud_Set_EtcLine_E(1) = EtcFuntion.String_Check(dataList(8), NullCheckList.intValue)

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

    Sub DataSave(ByVal form As Set_Drive, ByVal code As String)
        Dim s_msg As String



        _dataform = form

        s_msg = SendDataSetting(code)

        Viewer_send(s_msg)



    End Sub



    Function SendDataSetting(ByVal code As String)
        Dim sendData As String
        sendData = code & ","
        sendData += deviceIp & ","
        sendData += "X" + my_id & ","
        sendData += "#RC" & ","
        sendData += "#D3" & ","
        sendData += _dataform.ud_DLine_inhale_StartTime.Value & ","
        sendData += _dataform.ud_DLine_inhale_StopTime.Value & ","

        If _dataform.cb_EtcDLine_NotUse.Checked = True Then
            sendData += "3" & ","
        ElseIf _dataform.cb_EtcDLine_1AreaUse.Checked = True And _dataform.cb_EtcDLine_2AreaUse.Checked = False Then
            sendData += "0" & ","
        ElseIf _dataform.cb_EtcDLine_1AreaUse.Checked = False And _dataform.cb_EtcDLine_2AreaUse.Checked = True Then
            sendData += "1" & ","
        ElseIf _dataform.cb_EtcDLine_1AreaUse.Checked = True And _dataform.cb_EtcDLine_2AreaUse.Checked = True Then
            sendData += "2" & ","
        ElseIf _dataform.cb_EtcDLine_1AreaUse.Checked = False And _dataform.cb_EtcDLine_2AreaUse.Checked = False Then
            sendData += "3" & ","

        End If


        sendData += _dataform.ud_ELine_inhale_StartTime.Value & ","
        sendData += _dataform.ud_ELine_inhale_StopTime.Value & ","

        If _dataform.cb_EtcELine_NotUse.Checked = True Then
            sendData += "3" & ","
        ElseIf _dataform.cb_EtcELine_1AreaUse.Checked = True And _dataform.cb_EtcELine_2AreaUse.Checked = False Then
            sendData += "0" & ","
        ElseIf _dataform.cb_EtcELine_1AreaUse.Checked = False And _dataform.cb_EtcELine_2AreaUse.Checked = True Then
            sendData += "1" & ","
        ElseIf _dataform.cb_EtcELine_1AreaUse.Checked = True And _dataform.cb_EtcELine_2AreaUse.Checked = True Then
            sendData += "2" & ","
        ElseIf _dataform.cb_EtcELine_1AreaUse.Checked = False And _dataform.cb_EtcELine_2AreaUse.Checked = False Then
            sendData += "3" & ","
        End If




        Return sendData
    End Function

End Module



