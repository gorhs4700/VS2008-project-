Imports DataComm
Imports System.Net
Imports System.Text

Public Module SetComplex4_Event

    Dim dataPointList As Dictionary(Of String, Integer) = New Dictionary(Of String, Integer)
    Dim dataList() As String
    Dim _dataform As Set_Control_Mix








    Sub DataLoad(ByVal form As Set_Control_Mix, ByVal data() As String)

        _dataform = form
        dataList = data


        Try





            _dataform.cb_solarCheck_C_B.Checked = Convert.ToBoolean(intChange(dataList(4)))
            _dataform.label_WindPower_C_B.Text = EtcFuntion.String_Check(dataList(5), NullCheckList.intValue)
            _dataform.label_solar_time_C_B.Text = EtcFuntion.String_Check(dataList(6), NullCheckList.intValue)
            _dataform.label_EC_C_B.Text = EtcFuntion.String_Check(dataList(7), NullCheckList.doubleValue)



            _dataform.cb_solarCheck_S_B.Checked = Convert.ToBoolean(intChange(dataList(8)))
            _dataform.label_WindPower_S_B.Text = EtcFuntion.String_Check(dataList(9), NullCheckList.intValue)
            _dataform.label_solar_time_S_B.Text = EtcFuntion.String_Check(dataList(10), NullCheckList.intValue)
            _dataform.label_EC_S_B.Text = EtcFuntion.String_Check(dataList(11), NullCheckList.doubleValue)



        

            _dataform.cb_1Day_MAX_Supply_B.Checked = Convert.ToBoolean(intChange(dataList(12)))
            _dataform.label_1Day_MAX_Supply_B.Text = EtcFuntion.String_Check(dataList(13), NullCheckList.intValue)

            SetComplex4_LocalCheckBoxValueSetting()
            SetComplex4_LocalLabelValueSetting()


            _dataform.SolarCheck_C_B(_dataform.cb_solarCheck_C.Checked)
            _dataform.SolarCheck_S_B(_dataform.cb_solarCheck_S.Checked)
     
            _dataform.OneDay_MAX_Supply_B(_dataform.cb_1Day_MAX_Supply.Checked)


            SetComplex4_Setting.dataSave(Global_value.Set_Control_Mix_Form)

            PageMove(PageView.SetComplex4)
            Viewer_SendToServer2("#SR" + "," + deviceIp + "," + "X" + my_id & "," + "#RO" + "," + "#M4" + "," + "1" + "," + "$")
        Catch ex As Exception
            Viewer_SendToServer2("#SR" + "," + deviceIp + "," + "X" + my_id & "," + "#RO" + "," + "#M4" + "," + "2" + "," + "$")
            loadError = loadError & ",m4"
        End Try





    End Sub


    Private Sub SetComplex4_LocalCheckBoxValueSetting()

        '복합제어 고급기능설정
        MODULE1.cb_SetComplex3_B(0) = Convert.ToBoolean(intChange(dataList(4))) '복합 고급기능설정 일사량적용 흐린날
        MODULE1.cb_SetComplex3_B(1) = Convert.ToBoolean(intChange(dataList(8))) '복합 고급기능설정 일사량적용 맑은날
      
        'MODULE1.cb_SetComplex3(7) = _dataform.cb_ET.Checked '증산량 대비 공급량 조절





    End Sub

    Private Sub SetComplex4_LocalLabelValueSetting()

        '복합제어 고급기능설정
        MODULE1.label_solar_ECControl_C_B(0) = EtcFuntion.String_Check(dataList(6), NullCheckList.intValue)   '몇분 값
        MODULE1.label_solar_ECControl_C_B(1) = EtcFuntion.String_Check(dataList(5), NullCheckList.intValue)   ' 순간 최고 일사량 값
        MODULE1.label_solar_ECControl_C_B(2) = EtcFuntion.String_Check(dataList(7), NullCheckList.doubleValue)  'ec 값

        MODULE1.label_solar_ECControl_S_B(0) = EtcFuntion.String_Check(dataList(10), NullCheckList.intValue)   '몇분 값
        MODULE1.label_solar_ECControl_S_B(1) = EtcFuntion.String_Check(dataList(9), NullCheckList.intValue)   ' 순간 최고 일사량 값
        MODULE1.label_solar_ECControl_S_B(2) = EtcFuntion.String_Check(dataList(11), NullCheckList.doubleValue)   'ec 값

     

        MODULE1.label_OneDay_MAX_Supply_B(0) = EtcFuntion.String_Check(dataList(13), NullCheckList.intValue) '1일최대공급 횟수




        'MODULE1.label_ET(0) = Convert.ToInt32(_dataform.label_ET_Value_1.Text) '증산량 %
        'MODULE1.label_ET(1) = Convert.ToInt32(_dataform.label_ET_Value_2.Text) '증산량 %
        'MODULE1.label_ET(2) = Convert.ToInt32(_dataform.label_ET_Supply_Value_1.Text) '증산량에 따른 비례공급 %
        'MODULE1.label_ET(3) = Convert.ToInt32(_dataform.label_ET_Supply_Value_2.Text) '증산량에 따른 비례공급 %
        'MODULE1.label_ET(4) = Convert.ToInt32(_dataform.label_ET_Count.Text) '횟수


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

    Sub DataSave(ByVal form As Set_Control_Mix, ByRef code As String)
        Dim s_msg As String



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
        sendData += "#M4" & ","



        sendData += Convert.ToInt32(_dataform.cb_solarCheck_C_B.Checked) & ","
        sendData += _dataform.label_WindPower_C_B.Text & ","
        sendData += _dataform.label_solar_time_C_B.Text & ","
        sendData += _dataform.label_EC_C_B.Text & ","



        sendData += Convert.ToInt32(_dataform.cb_solarCheck_S_B.Checked) & ","
        sendData += _dataform.label_WindPower_S_B.Text & ","
        sendData += _dataform.label_solar_time_S_B.Text & ","
        sendData += _dataform.label_EC_S_B.Text & ","





        sendData += Convert.ToInt32(_dataform.cb_1Day_MAX_Supply_B.Checked) & ","
        sendData += _dataform.label_1Day_MAX_Supply_B.Text & ","



        Return sendData
    End Function

End Module



