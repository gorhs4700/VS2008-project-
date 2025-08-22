Public Module SetComplex4_Setting
    Dim dataList As List(Of String) = New List(Of String)
    Dim _dataform As Set_Control_Mix
    Dim Data As String = ""


    Dim lengthCount As Integer = 0




    Sub dataSave(ByVal form As Set_Control_Mix)

        _dataform = form

        SetComplex4_LocalCheckBoxValueSetting()
        SetComplex4_LocalLabelValueSetting()

        dataList.Add(_dataform.cb_solarCheck_C_B.Checked)
        dataList.Add(_dataform.label_solar_time_C_B.Text)   ' 일사량 적용 흐린날
        dataList.Add(_dataform.label_WindPower_C_B.Text)
        dataList.Add(_dataform.label_EC_C_B.Text)

        dataList.Add(_dataform.cb_solarCheck_S_B.Checked)
        dataList.Add(_dataform.label_solar_time_S_B.Text)   ' 일사량 적용 맑은날
        dataList.Add(_dataform.label_WindPower_S_B.Text)
        dataList.Add(_dataform.label_EC_S_B.Text)

      

        dataList.Add(_dataform.cb_1Day_MAX_Supply_B.Checked)
        dataList.Add(_dataform.label_1Day_MAX_Supply_B.Text)



        'dataList.Add(_dataform.cb_ET.Checked)
        'dataList.Add(_dataform.label_ET_Value_1.Text)
        'dataList.Add(_dataform.label_ET_Value_2.Text)
        'dataList.Add(_dataform.label_ET_Supply_Value_1.Text)
        'dataList.Add(_dataform.label_ET_Supply_Value_2.Text)
        'dataList.Add(_dataform.label_ET_Count.Text)


        Funtion_FileIO.File_Save(Main, "SetComplex4.ini", dataList)

        dataList.Clear()

    End Sub

    Private Sub SetComplex4_LocalCheckBoxValueSetting()

        '복합제어 고급기능설정
        MODULE1.cb_SetComplex3_B(0) = _dataform.cb_solarCheck_C_B.Checked '복합 고급기능설정 일사량적용 흐린날
        MODULE1.cb_SetComplex3_B(1) = _dataform.cb_solarCheck_S_B.Checked '복합 고급기능설정 일사량적용 맑은날
        'MODULE1.cb_SetComplex3_B(2) = _dataform.cb_WatherBase_ECSetting.Checked '배액의 ec기준으로 ec 공급량 조절
        MODULE1.cb_SetComplex3_B(3) = _dataform.cb_1Day_MAX_Supply_B.Checked '1일 최대 공급 횟수
        'MODULE1.cb_SetComplex3_B(4) = _dataform.cb_badge_low.Checked '배지함수량이 낮을때 추가 공급

        'MODULE1.cb_SetComplex3_B(5) = _dataform.cb_badge_high.Checked '배지함수량이 높을때 공급량 감소
        'MODULE1.cb_SetComplex3_B(6) = _dataform.cb_badge_Temperature.Checked '배지온도에 따라 공급량 비례조절
        'MODULE1.cb_SetComplex3(7) = _dataform.cb_ET.Checked '증산량 대비 공급량 조절





    End Sub

    Private Sub SetComplex4_LocalLabelValueSetting()

        '복합제어 고급기능설정
        MODULE1.label_solar_ECControl_C_B(0) = Convert.ToInt32(_dataform.label_solar_time_C_B.Text) '몇분 값
        MODULE1.label_solar_ECControl_C_B(1) = Convert.ToInt32(_dataform.label_WindPower_C_B.Text) ' 순간 최고 일사량 값
        MODULE1.label_solar_ECControl_C_B(2) = Convert.ToSingle(_dataform.label_EC_C_B.Text) 'ec 값

        MODULE1.label_solar_ECControl_S_B(0) = Convert.ToInt32(_dataform.label_solar_time_S_B.Text) '몇분 값
        MODULE1.label_solar_ECControl_S_B(1) = Convert.ToInt32(_dataform.label_WindPower_S_B.Text) ' 순간 최고 일사량 값
        MODULE1.label_solar_ECControl_S_B(2) = Convert.ToSingle(_dataform.label_EC_S_B.Text) 'ec 값

     
        MODULE1.label_OneDay_MAX_Supply_B(0) = Convert.ToInt32(_dataform.label_1Day_MAX_Supply_B.Text) '1일최대공급 횟수


      

        'MODULE1.label_ET(0) = Convert.ToInt32(_dataform.label_ET_Value_1.Text) '증산량 %
        'MODULE1.label_ET(1) = Convert.ToInt32(_dataform.label_ET_Value_2.Text) '증산량 %
        'MODULE1.label_ET(2) = Convert.ToInt32(_dataform.label_ET_Supply_Value_1.Text) '증산량에 따른 비례공급 %
        'MODULE1.label_ET(3) = Convert.ToInt32(_dataform.label_ET_Supply_Value_2.Text) '증산량에 따른 비례공급 %
        'MODULE1.label_ET(4) = Convert.ToInt32(_dataform.label_ET_Count.Text) '횟수


    End Sub

End Module
