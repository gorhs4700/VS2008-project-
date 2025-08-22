Imports DataComm
Imports System.Net
Imports System.Text

Public Module Set_Value_Event

    Dim dataPointList As Dictionary(Of String, Integer) = New Dictionary(Of String, Integer)
    Dim dataList() As String
    Dim _dataform As Set_Config








    Sub DataLoad(ByVal form As Set_Config, ByVal data() As String)

        _dataform = form
        dataList = data


        Try

            Set_Value_LocalCheckBoxValueLoad()
            Set_Value_LocalUpDownButtonValueLoad()


 
            _dataform.ud_agitator_StartTime.Value = EtcFuntion.String_Check(dataList(4), NullCheckList.intValue)

            _dataform.ud_agitator_EndTime.Value = EtcFuntion.String_Check(dataList(5), NullCheckList.intValue)

            _dataform.ud_agitator_PlayTime.Value = EtcFuntion.String_Check(dataList(6), NullCheckList.intValue)

            _dataform.ud_agitator_StopTime.Value = EtcFuntion.String_Check(dataList(7), NullCheckList.intValue)

            _dataform.cb_agitator_User.Checked = Convert.ToBoolean(intChange(dataList(8))) ' EtcFuntion.String_Check(dataList(8), NullCheckList.checkBox)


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
            PageMove(PageView.SetValve)
            Viewer_SendToServer2("#SR" + "," + deviceIp + "," + "X" + my_id & "," + "#RO" + "," + "#B2" + "," + "1" + "," + "$")
        Catch ex As Exception
            Viewer_SendToServer2("#SR" + "," + deviceIp + "," + "X" + my_id & "," + "#RO" + "," + "#B2" + "," + "2" + "," + "$")
            loadError = loadError & ",s2"
        End Try





    End Sub




    Private Sub Set_Value_LocalUpDownButtonValueLoad()



        ' 교반기 운전시간 설정
        MODULE1.ud_SetValve_agitator(0) = EtcFuntion.String_Check(dataList(4), NullCheckList.intValue)

        ' 교반기 운전종료 설정
        MODULE1.ud_SetValve_agitator(1) = EtcFuntion.String_Check(dataList(5), NullCheckList.intValue)

        ' 교반기 작동시간 설정
        MODULE1.ud_SetValve_agitator(2) = EtcFuntion.String_Check(dataList(6), NullCheckList.intValue)

        ' 교반기 정지시간 설정
        MODULE1.ud_SetValve_agitator(3) = EtcFuntion.String_Check(dataList(7), NullCheckList.intValue)



        '배지 함수율 Tdr
        'MODULE1.ud_SetValve_Wather(0) = EtcFuntion.String_Check(DataValue("ud_SetValve_Wather"), NullCheckList.intValue)
        'MODULE1.ud_SetValve_Wather(1) = EtcFuntion.String_Check(DataValue("ud_SetValve_WatherSettingValue"), NullCheckList.intValue)

        '배지 함수율 무게
        'MODULE1.ud_SetValve_Weight(0) = EtcFuntion.String_Check(DataValue("ud_SetValve_Weight"), NullCheckList.doubleValue)
        'MODULE1.ud_SetValve_Weight(1) = EtcFuntion.String_Check(DataValue("ud_SetValve_WeightSettingValue"), NullCheckList.doubleValue)


    End Sub

    Private Sub Set_Value_LocalCheckBoxValueLoad()
        ' 교반기 사용 안함 설정

        MODULE1.cb_SetValve(0) = Convert.ToBoolean(intChange(dataList(8)))
        'MODULE1.cb_SetValve(1) = EtcFuntion.String_Check(DataValue("cb_AutoUpdate"), NullCheckList.checkBox)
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
        sendData += "#B2" & ","
        sendData += _dataform.ud_agitator_StartTime.Value & ","
        sendData += _dataform.ud_agitator_EndTime.Value & ","
        sendData += _dataform.ud_agitator_PlayTime.Value & ","
        sendData += _dataform.ud_agitator_StopTime.Value & ","
        sendData += Convert.ToInt32(_dataform.cb_agitator_User.Checked) & ","







        Return sendData
    End Function

End Module




