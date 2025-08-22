Public Module SetComplex3_Setting
    Dim dataList As List(Of String) = New List(Of String)
    Dim _dataform As Set_Control_Mix
    Dim Data As String = ""


    Dim lengthCount As Integer = 0




    Sub dataSave(ByVal form As Set_Control_Mix)

        _dataform = form

        SetComplex3_LocalCheckBoxValueSetting()
        SetComplex3_LocalLabelValueSetting()

        dataList.Add(_dataform.cb_solarCheck_C.Checked)
        dataList.Add(_dataform.label_solar_time_C.Text)   ' 일사량 적용 흐린날
        dataList.Add(_dataform.label_WindPower_C.Text)
        dataList.Add(_dataform.label_EC_C.Text)

        dataList.Add(_dataform.cb_solarCheck_S.Checked)
        dataList.Add(_dataform.label_solar_time_S.Text)   ' 일사량 적용 맑은날
        dataList.Add(_dataform.label_WindPower_S.Text)
        dataList.Add(_dataform.label_EC_S.Text)

        dataList.Add(_dataform.cb_WatherBase_ECSetting.Checked)
        dataList.Add(_dataform.label_WatherBase_ECSetting_Value_1.Text)
        dataList.Add(_dataform.label_WatherBase_EC_Value_1.Text)
        dataList.Add(_dataform.label_WatherBase_Supply_Value_1.Text)

        dataList.Add(_dataform.label_WatherBase_ECSetting_Value_2.Text)
        dataList.Add(_dataform.label_WatherBase_EC_Value_2.Text)
        dataList.Add(_dataform.label_WatherBase_Supply_Value_2.Text)

        dataList.Add(_dataform.cb_1Day_MAX_Supply.Checked)
        dataList.Add(_dataform.label_1Day_MAX_Supply.Text)

        dataList.Add(_dataform.cb_badge_low.Checked)
        dataList.Add(_dataform.label_badge_Start_time_A.Text)
        dataList.Add(_dataform.label_badge_End_time_A.Text)
        dataList.Add(_dataform.label_badge_Base_Amount_A.Text)

        dataList.Add(_dataform.cb_badge_high.Checked)
        dataList.Add(_dataform.label_badge_Base_Amount_C.Text)
        dataList.Add(_dataform.label_Suppluy_scale_D_C.Text)

        dataList.Add(_dataform.cb_badge_Temperature.Checked)
        dataList.Add(_dataform.label_badge_Temperature_MAX.Text)
        dataList.Add(_dataform.label_badge_Temperature_Min.Text)
        dataList.Add(_dataform.label_Supply_scale_T_C_MAX.Text)
        dataList.Add(_dataform.label_Supply_scale_T_C_Min.Text)


        'dataList.Add(_dataform.cb_ET.Checked)
        'dataList.Add(_dataform.label_ET_Value_1.Text)
        'dataList.Add(_dataform.label_ET_Value_2.Text)
        'dataList.Add(_dataform.label_ET_Supply_Value_1.Text)
        'dataList.Add(_dataform.label_ET_Supply_Value_2.Text)
        'dataList.Add(_dataform.label_ET_Count.Text)


        Funtion_FileIO.File_Save(Main, "SetComplex3.ini", dataList)

        dataList.Clear()

    End Sub

    Private Sub SetComplex3_LocalCheckBoxValueSetting()

        '복합제어 고급기능설정
        MODULE1.cb_SetComplex3_A(0) = _dataform.cb_solarCheck_C.Checked '복합 고급기능설정 일사량적용 흐린날
        MODULE1.cb_SetComplex3_A(1) = _dataform.cb_solarCheck_S.Checked '복합 고급기능설정 일사량적용 맑은날
        MODULE1.cb_SetComplex3_A(2) = _dataform.cb_WatherBase_ECSetting.Checked '배액의 ec기준으로 ec 공급량 조절
        MODULE1.cb_SetComplex3_A(3) = _dataform.cb_1Day_MAX_Supply.Checked '1일 최대 공급 횟수
        MODULE1.cb_SetComplex3_A(4) = _dataform.cb_badge_low.Checked '배지함수량이 낮을때 추가 공급
        MODULE1.cb_SetComplex3_A(5) = _dataform.cb_badge_high.Checked '배지함수량이 높을때 공급량 감소
        MODULE1.cb_SetComplex3_A(6) = _dataform.cb_badge_Temperature.Checked '배지온도에 따라 공급량 비례조절
        'MODULE1.cb_SetComplex3(7) = _dataform.cb_ET.Checked '증산량 대비 공급량 조절





    End Sub

    Private Sub SetComplex3_LocalLabelValueSetting()

        '복합제어 고급기능설정
        MODULE1.label_solar_ECControl_C_A(0) = Convert.ToInt32(_dataform.label_solar_time_C.Text) '몇분 값
        MODULE1.label_solar_ECControl_C_A(1) = Convert.ToInt32(_dataform.label_WindPower_C.Text) ' 순간 최고 일사량 값
        MODULE1.label_solar_ECControl_C_A(2) = Convert.ToSingle(_dataform.label_EC_C.Text) 'ec 값

        MODULE1.label_solar_ECControl_S_A(0) = Convert.ToInt32(_dataform.label_solar_time_S.Text) '몇분 값
        MODULE1.label_solar_ECControl_S_A(1) = Convert.ToInt32(_dataform.label_WindPower_S.Text) ' 순간 최고 일사량 값
        MODULE1.label_solar_ECControl_S_A(2) = Convert.ToSingle(_dataform.label_EC_S.Text) 'ec 값

        MODULE1.label_WatherBase_ECSetting_A(0) = Convert.ToSingle(_dataform.label_WatherBase_ECSetting_Value_1.Text) '배액 ec값
        MODULE1.label_WatherBase_ECSetting_A(1) = Convert.ToSingle(_dataform.label_WatherBase_ECSetting_Value_2.Text) '배액 ec값
        MODULE1.label_WatherBase_ECSetting_A(2) = Convert.ToSingle(_dataform.label_WatherBase_EC_Value_1.Text) 'ec %
        MODULE1.label_WatherBase_ECSetting_A(3) = Convert.ToSingle(_dataform.label_WatherBase_EC_Value_2.Text) 'ec %
        MODULE1.label_WatherBase_ECSetting_A(4) = Convert.ToInt32(_dataform.label_WatherBase_Supply_Value_1.Text) ' 공급량 %
        MODULE1.label_WatherBase_ECSetting_A(5) = Convert.ToInt32(_dataform.label_WatherBase_Supply_Value_2.Text) '공급량 %

        MODULE1.label_OneDay_MAX_Supply_A(0) = Convert.ToInt32(_dataform.label_1Day_MAX_Supply.Text) '1일최대공급 횟수


        MODULE1.label_Badge_low_A(0) = Convert.ToInt32(_dataform.label_badge_Start_time_A.Text.Replace(":", "")) '배지 함수량 낮을때 추가공급 시작시간
        MODULE1.label_Badge_low_A(1) = Convert.ToInt32(_dataform.label_badge_End_time_A.Text.Replace(":", "")) '배지 함수량 낮을때 추가공급 종료시간
        MODULE1.label_Badge_low_A(2) = Convert.ToInt32(_dataform.label_badge_Base_Amount_A.Text) '배지 함수량 낮을때 기준함수량

        MODULE1.label_Badge_high_A(0) = Convert.ToInt32(_dataform.label_badge_Base_Amount_C.Text) '배지 함수량 높을때 기준함수량
        MODULE1.label_Badge_high_A(1) = Convert.ToInt32(_dataform.label_Suppluy_scale_D_C.Text) '배지 함수량 높을때 공급량 비례감소

        MODULE1.label_Badge_Temperature_A(0) = Convert.ToInt32(_dataform.label_badge_Temperature_MAX.Text) '최고배지온도
        MODULE1.label_Badge_Temperature_A(1) = Convert.ToInt32(_dataform.label_badge_Temperature_Min.Text) '최저배지온도
        MODULE1.label_Badge_Temperature_A(2) = Convert.ToInt32(_dataform.label_Supply_scale_T_C_MAX.Text) ' 최고배지온도에 따른 공급량 비례 
        MODULE1.label_Badge_Temperature_A(3) = Convert.ToInt32(_dataform.label_Supply_scale_T_C_Min.Text) '최저배지온도에 따른 공급량 비례 


        'MODULE1.label_ET(0) = Convert.ToInt32(_dataform.label_ET_Value_1.Text) '증산량 %
        'MODULE1.label_ET(1) = Convert.ToInt32(_dataform.label_ET_Value_2.Text) '증산량 %
        'MODULE1.label_ET(2) = Convert.ToInt32(_dataform.label_ET_Supply_Value_1.Text) '증산량에 따른 비례공급 %
        'MODULE1.label_ET(3) = Convert.ToInt32(_dataform.label_ET_Supply_Value_2.Text) '증산량에 따른 비례공급 %
        'MODULE1.label_ET(4) = Convert.ToInt32(_dataform.label_ET_Count.Text) '횟수


    End Sub

End Module
