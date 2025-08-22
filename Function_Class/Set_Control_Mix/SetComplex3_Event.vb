Imports DataComm
Imports System.Net
Imports System.Text

Public Module SetComplex3_Event

    Dim dataPointList As Dictionary(Of String, Integer) = New Dictionary(Of String, Integer)
    Dim dataList() As String
    Dim _dataform As Set_Control_Mix








    Sub DataLoad(ByVal form As Set_Control_Mix, ByVal data() As String)

        _dataform = form
        dataList = data


        Try





            _dataform.cb_solarCheck_C.Checked = Convert.ToBoolean(intChange(dataList(4)))
            _dataform.label_WindPower_C.Text = EtcFuntion.String_Check(dataList(5), NullCheckList.intValue)
            _dataform.label_solar_time_C.Text = EtcFuntion.String_Check(dataList(6), NullCheckList.intValue)
            _dataform.label_EC_C.Text = EtcFuntion.String_Check(dataList(7), NullCheckList.doubleValue)



            _dataform.cb_solarCheck_S.Checked = Convert.ToBoolean(intChange(dataList(8)))
            _dataform.label_WindPower_S.Text = EtcFuntion.String_Check(dataList(9), NullCheckList.intValue)
            _dataform.label_solar_time_S.Text = EtcFuntion.String_Check(dataList(10), NullCheckList.intValue)
            _dataform.label_EC_S.Text = EtcFuntion.String_Check(dataList(11), NullCheckList.doubleValue)



            _dataform.cb_WatherBase_ECSetting.Checked = Convert.ToBoolean(intChange(dataList(12)))
            _dataform.label_WatherBase_ECSetting_Value_1.Text = EtcFuntion.String_Check(dataList(13), NullCheckList.doubleValue)
            _dataform.label_WatherBase_ECSetting_Value_2.Text = EtcFuntion.String_Check(dataList(14), NullCheckList.doubleValue)
            _dataform.label_WatherBase_EC_Value_1.Text = EtcFuntion.String_Check(dataList(15), NullCheckList.doubleValue)
            _dataform.label_WatherBase_Supply_Value_1.Text = EtcFuntion.String_Check(dataList(16), NullCheckList.intValue)
            _dataform.label_WatherBase_EC_Value_2.Text = EtcFuntion.String_Check(dataList(17), NullCheckList.doubleValue)
            _dataform.label_WatherBase_Supply_Value_2.Text = EtcFuntion.String_Check(dataList(18), NullCheckList.intValue)

            _dataform.cb_badge_low.Checked = Convert.ToBoolean(intChange(dataList(19)))
            _dataform.label_badge_Start_time_A.Text = dataList(20)
            _dataform.label_badge_End_time_A.Text = dataList(21)
            _dataform.label_badge_Base_Amount_A.Text = EtcFuntion.String_Check(dataList(22), NullCheckList.intValue)

            _dataform.cb_badge_high.Checked = Convert.ToBoolean(intChange(dataList(23)))
            _dataform.label_badge_Base_Amount_C.Text = EtcFuntion.String_Check(dataList(24), NullCheckList.intValue)
            _dataform.label_Suppluy_scale_D_C.Text = EtcFuntion.String_Check(dataList(25), NullCheckList.intValue)


            _dataform.cb_badge_Temperature.Checked = Convert.ToBoolean(intChange(dataList(26)))
            _dataform.label_badge_Temperature_Min.Text = EtcFuntion.String_Check(dataList(27), NullCheckList.intValue)
            _dataform.label_badge_Temperature_MAX.Text = EtcFuntion.String_Check(dataList(28), NullCheckList.intValue)
            _dataform.label_Supply_scale_T_C_Min.Text = EtcFuntion.String_Check(dataList(29), NullCheckList.intValue)
            _dataform.label_Supply_scale_T_C_MAX.Text = EtcFuntion.String_Check(dataList(30), NullCheckList.intValue)

            _dataform.cb_1Day_MAX_Supply.Checked = Convert.ToBoolean(intChange(dataList(31)))
            _dataform.label_1Day_MAX_Supply.Text = EtcFuntion.String_Check(dataList(32), NullCheckList.intValue)

            SetComplex3_LocalCheckBoxValueSetting()
            SetComplex3_LocalLabelValueSetting()


            _dataform.SolarCheck_C(_dataform.cb_solarCheck_C.Checked)
            _dataform.SolarCheck_S(_dataform.cb_solarCheck_S.Checked)
            _dataform.WatherBase_ECSetting(_dataform.cb_WatherBase_ECSetting.Checked)
            _dataform.Badge_low(_dataform.cb_badge_low.Checked)
            _dataform.Badge_high(_dataform.cb_badge_high.Checked)
            _dataform.Badge_Temperature(_dataform.cb_badge_Temperature.Checked)
            _dataform.OneDay_MAX_Supply(_dataform.cb_1Day_MAX_Supply.Checked)


            SetComplex3_Setting.dataSave(Global_value.Set_Control_Mix_Form)

            PageMove(PageView.SetComplex3)
            Viewer_SendToServer2("#SR" + "," + deviceIp + "," + "X" + my_id & ","  + "#RO" + "," + "#M3" + "," + "1" + "," + "$")
        Catch ex As Exception
            Viewer_SendToServer2("#SR" + "," + deviceIp + "," + "X" + my_id & "," + "#RO" + "," + "#M3" + "," + "2" + "," + "$")
            loadError = loadError & ",m3"
        End Try





    End Sub


    Private Sub SetComplex3_LocalCheckBoxValueSetting()

        '복합제어 고급기능설정
        MODULE1.cb_SetComplex3_A(0) = Convert.ToBoolean(intChange(dataList(4))) '복합 고급기능설정 일사량적용 흐린날
        MODULE1.cb_SetComplex3_A(1) = Convert.ToBoolean(intChange(dataList(8))) '복합 고급기능설정 일사량적용 맑은날
        MODULE1.cb_SetComplex3_A(2) = Convert.ToBoolean(intChange(dataList(12))) '배액의 ec기준으로 ec 공급량 조절
        MODULE1.cb_SetComplex3_A(3) = Convert.ToBoolean(intChange(dataList(31))) '1일 최대 공급 횟수
        MODULE1.cb_SetComplex3_A(4) = Convert.ToBoolean(intChange(dataList(19))) '배지함수량이 낮을때 추가 공급
        MODULE1.cb_SetComplex3_A(5) = Convert.ToBoolean(intChange(dataList(23))) '배지함수량이 높을때 공급량 감소
        MODULE1.cb_SetComplex3_A(6) = Convert.ToBoolean(intChange(dataList(26))) '배지온도에 따라 공급량 비례조절
        'MODULE1.cb_SetComplex3(7) = _dataform.cb_ET.Checked '증산량 대비 공급량 조절





    End Sub

    Private Sub SetComplex3_LocalLabelValueSetting()

        '복합제어 고급기능설정
        MODULE1.label_solar_ECControl_C_A(0) = EtcFuntion.String_Check(dataList(6), NullCheckList.intValue)   '몇분 값
        MODULE1.label_solar_ECControl_C_A(1) = EtcFuntion.String_Check(dataList(5), NullCheckList.intValue)   ' 순간 최고 일사량 값
        MODULE1.label_solar_ECControl_C_A(2) = EtcFuntion.String_Check(dataList(7), NullCheckList.doubleValue)  'ec 값

        MODULE1.label_solar_ECControl_S_A(0) = EtcFuntion.String_Check(dataList(10), NullCheckList.intValue)   '몇분 값
        MODULE1.label_solar_ECControl_S_A(1) = EtcFuntion.String_Check(dataList(9), NullCheckList.intValue)   ' 순간 최고 일사량 값
        MODULE1.label_solar_ECControl_S_A(2) = EtcFuntion.String_Check(dataList(11), NullCheckList.doubleValue)   'ec 값

        MODULE1.label_WatherBase_ECSetting_A(0) = EtcFuntion.String_Check(dataList(13), NullCheckList.doubleValue) '배액 ec값
        MODULE1.label_WatherBase_ECSetting_A(1) = EtcFuntion.String_Check(dataList(14), NullCheckList.doubleValue) '배액 ec값
        MODULE1.label_WatherBase_ECSetting_A(2) = EtcFuntion.String_Check(dataList(15), NullCheckList.doubleValue) 'ec %
        MODULE1.label_WatherBase_ECSetting_A(3) = EtcFuntion.String_Check(dataList(17), NullCheckList.doubleValue) 'ec %
        MODULE1.label_WatherBase_ECSetting_A(4) = EtcFuntion.String_Check(dataList(16), NullCheckList.intValue) ' 공급량 %
        MODULE1.label_WatherBase_ECSetting_A(5) = EtcFuntion.String_Check(dataList(18), NullCheckList.intValue) '공급량 %

        MODULE1.label_OneDay_MAX_Supply_A(0) = EtcFuntion.String_Check(dataList(32), NullCheckList.intValue) '1일최대공급 횟수


        MODULE1.label_Badge_low_A(0) = Convert.ToInt32(dataList(20).Replace(":", "")) '배지 함수량 낮을때 추가공급 시작시간
        MODULE1.label_Badge_low_A(1) = Convert.ToInt32(dataList(21).Replace(":", "")) '배지 함수량 낮을때 추가공급 종료시간
        MODULE1.label_Badge_low_A(2) = EtcFuntion.String_Check(dataList(22), NullCheckList.intValue) '배지 함수량 낮을때 기준함수량

        MODULE1.label_Badge_high_A(0) = EtcFuntion.String_Check(dataList(24), NullCheckList.intValue) '배지 함수량 높을때 기준함수량
        MODULE1.label_Badge_high_A(1) = EtcFuntion.String_Check(dataList(25), NullCheckList.intValue) '배지 함수량 높을때 공급량 비례감소

        MODULE1.label_Badge_Temperature_A(0) = EtcFuntion.String_Check(dataList(27), NullCheckList.intValue) '최고배지온도
        MODULE1.label_Badge_Temperature_A(1) = EtcFuntion.String_Check(dataList(28), NullCheckList.intValue) '최저배지온도
        MODULE1.label_Badge_Temperature_A(2) = EtcFuntion.String_Check(dataList(29), NullCheckList.intValue) ' 최고배지온도에 따른 공급량 비례 
        MODULE1.label_Badge_Temperature_A(3) = EtcFuntion.String_Check(dataList(30), NullCheckList.intValue) '최저배지온도에 따른 공급량 비례 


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
        sendData += "#M3" & ","



        sendData += Convert.ToInt32(_dataform.cb_solarCheck_C.Checked) & ","
        sendData += _dataform.label_WindPower_C.Text & ","
        sendData += _dataform.label_solar_time_C.Text & ","
        sendData += _dataform.label_EC_C.Text & ","



        sendData += Convert.ToInt32(_dataform.cb_solarCheck_S.Checked) & ","
        sendData += _dataform.label_WindPower_S.Text & ","
        sendData += _dataform.label_solar_time_S.Text & ","
        sendData += _dataform.label_EC_S.Text & ","



        sendData += Convert.ToInt32(_dataform.cb_WatherBase_ECSetting.Checked) & ","
        sendData += _dataform.label_WatherBase_ECSetting_Value_1.Text & ","
        sendData += _dataform.label_WatherBase_ECSetting_Value_2.Text & ","
        sendData += _dataform.label_WatherBase_EC_Value_1.Text & ","
        sendData += _dataform.label_WatherBase_Supply_Value_1.Text & ","
        sendData += _dataform.label_WatherBase_EC_Value_2.Text & ","
        sendData += _dataform.label_WatherBase_Supply_Value_2.Text & ","

        sendData += Convert.ToInt32(_dataform.cb_badge_low.Checked) & ","
        sendData += _dataform.label_badge_Start_time_A.Text & ","
        sendData += _dataform.label_badge_End_time_A.Text & ","
        sendData += _dataform.label_badge_Base_Amount_A.Text & ","

        sendData += Convert.ToInt32(_dataform.cb_badge_high.Checked) & ","
        sendData += _dataform.label_badge_Base_Amount_C.Text & ","
        sendData += _dataform.label_Suppluy_scale_D_C.Text & ","


        sendData += Convert.ToInt32(_dataform.cb_badge_Temperature.Checked) & ","
        sendData += _dataform.label_badge_Temperature_Min.Text & ","
        sendData += _dataform.label_badge_Temperature_MAX.Text & ","
        sendData += _dataform.label_Supply_scale_T_C_Min.Text & ","
        sendData += _dataform.label_Supply_scale_T_C_MAX.Text & ","

        sendData += Convert.ToInt32(_dataform.cb_1Day_MAX_Supply.Checked) & ","
        sendData += _dataform.label_1Day_MAX_Supply.Text & ","

































        Return sendData
    End Function

End Module



