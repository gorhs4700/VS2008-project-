Public Module SetComplex4_Reder
    Dim dataPointList As Dictionary(Of String, Integer) = New Dictionary(Of String, Integer)
    Dim dataList() As String
    Dim _dataform As Set_Control_Mix
    Dim index As Integer = -1


    Sub SetComplex4_Reder_Init()

        dataPointList.Add("cb_solarCheck_C", IndexValue)
        dataPointList.Add("label_solar_time_C", IndexValue)
        dataPointList.Add("label_WindPower_C", IndexValue)
        dataPointList.Add("label_EC_C", IndexValue)

        dataPointList.Add("cb_solarCheck_S", IndexValue)
        dataPointList.Add("label_solar_time_S", IndexValue)
        dataPointList.Add("label_WindPower_S", IndexValue)
        dataPointList.Add("label_EC_S", IndexValue)

      

        dataPointList.Add("cb_1Day_MAX_Supply", IndexValue)
        dataPointList.Add("label_1Day_MAX_Supply", IndexValue)

    






    End Sub


    Sub DataLoad(ByVal form As Set_Control_Mix, ByVal path As String)

        _dataform = form

        Dim data As String = Funtion_FileIO.File_Load(Main, path)
        If data = "" Then
            loadError = loadError & ",m4"
            Return
        End If

        dataList = data.Split(",")

        Try

            SetComplex4_Reder_Init()

            SetComplex4_LocalLabelValueLoad()

            SetComplex4_LocalCheckBoxValueLoad()

            _dataform.cb_solarCheck_C_B.Checked = EtcFuntion.String_Check(DataValue("cb_solarCheck_C"), NullCheckList.checkBox)
            _dataform.label_solar_time_C_B.Text = EtcFuntion.String_Check(DataValue("label_solar_time_C"), NullCheckList.intValue)
            _dataform.label_WindPower_C_B.Text = EtcFuntion.String_Check(DataValue("label_WindPower_C"), NullCheckList.intValue)
            _dataform.label_EC_C_B.Text = EtcFuntion.String_Check(DataValue("label_EC_C"), NullCheckList.doubleValue)

            _dataform.cb_solarCheck_S_B.Checked = EtcFuntion.String_Check(DataValue("cb_solarCheck_S"), NullCheckList.checkBox)
            _dataform.label_solar_time_S_B.Text = EtcFuntion.String_Check(DataValue("label_solar_time_S"), NullCheckList.intValue)
            _dataform.label_WindPower_S_B.Text = EtcFuntion.String_Check(DataValue("label_WindPower_S"), NullCheckList.intValue)
            _dataform.label_EC_S_B.Text = EtcFuntion.String_Check(DataValue("label_EC_S"), NullCheckList.doubleValue)

            '_dataform.cb_WatherBase_ECSetting.Checked = EtcFuntion.String_Check(DataValue("cb_WatherBase_ECSetting"), NullCheckList.checkBox)
            '_dataform.label_WatherBase_ECSetting_Value_1.Text = EtcFuntion.String_Check(DataValue("label_WatherBase_ECSetting_Value_1"), NullCheckList.doubleValue)
            '_dataform.label_WatherBase_EC_Value_1.Text = EtcFuntion.String_Check(DataValue("label_WatherBase_EC_Value_1"), NullCheckList.doubleValue)
            '_dataform.label_WatherBase_Supply_Value_1.Text = EtcFuntion.String_Check(DataValue("label_WatherBase_Supply_Value_1"), NullCheckList.intValue)

            '_dataform.label_WatherBase_ECSetting_Value_2.Text = EtcFuntion.String_Check(DataValue("label_WatherBase_ECSetting_Value_2"), NullCheckList.doubleValue)
            '_dataform.label_WatherBase_EC_Value_2.Text = EtcFuntion.String_Check(DataValue("label_WatherBase_EC_Value_2"), NullCheckList.doubleValue)
            '_dataform.label_WatherBase_Supply_Value_2.Text = EtcFuntion.String_Check(DataValue("label_WatherBase_Supply_Value_2"), NullCheckList.intValue)

            _dataform.cb_1Day_MAX_Supply_B.Checked = EtcFuntion.String_Check(DataValue("cb_1Day_MAX_Supply"), NullCheckList.checkBox)
            _dataform.label_1Day_MAX_Supply_B.Text = EtcFuntion.String_Check(DataValue("label_1Day_MAX_Supply"), NullCheckList.intValue)

            '_dataform.cb_badge_low.Checked = EtcFuntion.String_Check(DataValue("cb_badge_low"), NullCheckList.checkBox)
            '_dataform.label_badge_Start_time_A.Text = EtcFuntion.String_Check(DataValue("label_badge_Start_time_A"), NullCheckList.text)
            '_dataform.label_badge_End_time_A.Text = EtcFuntion.String_Check(DataValue("label_badge_End_time_A"), NullCheckList.text)
            '_dataform.label_badge_Base_Amount_A.Text = EtcFuntion.String_Check(DataValue("label_badge_Base_Amount_A"), NullCheckList.intValue)

            '_dataform.cb_badge_high.Checked = EtcFuntion.String_Check(DataValue("cb_badge_high"), NullCheckList.checkBox)
            '_dataform.label_badge_Base_Amount_C.Text = EtcFuntion.String_Check(DataValue("label_badge_Base_Amount_C"), NullCheckList.intValue)
            '_dataform.label_Suppluy_scale_D_C.Text = EtcFuntion.String_Check(DataValue("label_Suppluy_scale_D_C"), NullCheckList.intValue)

            '_dataform.cb_badge_Temperature.Checked = EtcFuntion.String_Check(DataValue("cb_badge_Temperature"), NullCheckList.checkBox)
            '_dataform.label_badge_Temperature_MAX.Text = EtcFuntion.String_Check(DataValue("label_badge_Temperature_MAX"), NullCheckList.intValue)
            '_dataform.label_badge_Temperature_Min.Text = EtcFuntion.String_Check(DataValue("label_badge_Temperature_Min"), NullCheckList.intValue)
            '_dataform.label_Supply_scale_T_C_MAX.Text = EtcFuntion.String_Check(DataValue("label_Supply_scale_T_C_MAX"), NullCheckList.intValue)
            '_dataform.label_Supply_scale_T_C_Min.Text = EtcFuntion.String_Check(DataValue("label_Supply_scale_T_C_Min"), NullCheckList.intValue)


        Catch ex As Exception
            loadError = loadError & ",m4"
        End Try



    End Sub

    Private Sub SetComplex4_LocalCheckBoxValueLoad()

        '복합제어 고급기능설정
        MODULE1.cb_SetComplex3_B(0) = EtcFuntion.String_Check(DataValue("cb_solarCheck_C"), NullCheckList.checkBox) '복합 고급기능설정 일사량적용 흐린날
        MODULE1.cb_SetComplex3_B(1) = EtcFuntion.String_Check(DataValue("cb_solarCheck_S"), NullCheckList.checkBox) '복합 고급기능설정 일사량적용 맑은날
        '  MODULE1.cb_SetComplex3_B(2) = EtcFuntion.String_Check(DataValue("cb_WatherBase_ECSetting"), NullCheckList.checkBox) '배액의 ec기준으로 ec 공급량 조절
        MODULE1.cb_SetComplex3_B(3) = EtcFuntion.String_Check(DataValue("cb_1Day_MAX_Supply"), NullCheckList.checkBox) '1일 최대 공급 횟수
        ' MODULE1.cb_SetComplex3_B(4) = EtcFuntion.String_Check(DataValue("cb_badge_low"), NullCheckList.checkBox) '배지함수량이 낮을때 추가 공급
        ' MODULE1.cb_SetComplex3_B(5) = EtcFuntion.String_Check(DataValue("cb_badge_high"), NullCheckList.checkBox) '배지함수량이 높을때 공급량 감소
        ' MODULE1.cb_SetComplex3_B(6) = EtcFuntion.String_Check(DataValue("cb_badge_Temperature"), NullCheckList.checkBox) '배지온도에 따라 공급량 비례조절
        ' MODULE1.cb_SetComplex3_B(7) = EtcFuntion.String_Check(DataValue("cb_ET"), NullCheckList.checkBox) '증산량 대비 공급량 조절





    End Sub

    Private Sub SetComplex4_LocalLabelValueLoad()

        '복합제어 고급기능설정
        MODULE1.label_solar_ECControl_C_B(0) = EtcFuntion.String_Check(DataValue("label_solar_time_C"), NullCheckList.intValue) '몇분 값
        MODULE1.label_solar_ECControl_C_B(1) = EtcFuntion.String_Check(DataValue("label_WindPower_C"), NullCheckList.intValue) ' 순간 최고 일사량 값

        MODULE1.label_solar_ECControl_C_B(2) = EtcFuntion.String_Check(DataValue("label_EC_C"), NullCheckList.doubleValue) 'ec 값

        MODULE1.label_solar_ECControl_S_B(0) = EtcFuntion.String_Check(DataValue("label_solar_time_S"), NullCheckList.intValue) '몇분 값
        MODULE1.label_solar_ECControl_S_B(1) = EtcFuntion.String_Check(DataValue("label_WindPower_S"), NullCheckList.intValue) ' 순간 최고 일사량 값
        MODULE1.label_solar_ECControl_S_B(2) = EtcFuntion.String_Check(DataValue("label_EC_S"), NullCheckList.doubleValue) 'ec 값

        'MODULE1.label_WatherBase_ECSetting_B(0) = EtcFuntion.String_Check(DataValue("label_WatherBase_ECSetting_Value_1"), NullCheckList.doubleValue) '배액 ec값
        'MODULE1.label_WatherBase_ECSetting_B(1) = EtcFuntion.String_Check(DataValue("label_WatherBase_ECSetting_Value_2"), NullCheckList.doubleValue) '배액 ec값
        'MODULE1.label_WatherBase_ECSetting_B(2) = EtcFuntion.String_Check(DataValue("label_WatherBase_EC_Value_1"), NullCheckList.doubleValue)
        'MODULE1.label_WatherBase_ECSetting_B(3) = EtcFuntion.String_Check(DataValue("label_WatherBase_EC_Value_2"), NullCheckList.doubleValue)
        'MODULE1.label_WatherBase_ECSetting_B(4) = EtcFuntion.String_Check(DataValue("label_WatherBase_Supply_Value_1"), NullCheckList.intValue) ' 공급량 %
        'MODULE1.label_WatherBase_ECSetting_B(5) = EtcFuntion.String_Check(DataValue("label_WatherBase_Supply_Value_2"), NullCheckList.intValue) '공급량 %

        MODULE1.label_OneDay_MAX_Supply_B(0) = EtcFuntion.String_Check(DataValue("label_1Day_MAX_Supply"), NullCheckList.intValue) '1일최대공급 횟수



        'MODULE1.label_Badge_low_B(0) = Convert.ToInt32(EtcFuntion.String_Check(DataValue("label_badge_Start_time_A"), NullCheckList.text).ToString.Replace(":", "")) '배지 함수량 낮을때 추가공급 시작시간
        'MODULE1.label_Badge_low_B(1) = Convert.ToInt32(EtcFuntion.String_Check(DataValue("label_badge_End_time_A"), NullCheckList.text).ToString.Replace(":", "")) '배지 함수량 낮을때 추가공급 종료시간
        'MODULE1.label_Badge_low_B(2) = EtcFuntion.String_Check(DataValue("label_badge_Base_Amount_A"), NullCheckList.intValue) '배지 함수량 낮을때 기준함수량

        'MODULE1.label_Badge_high_B(0) = EtcFuntion.String_Check(DataValue("label_badge_Base_Amount_C"), NullCheckList.intValue)
        'MODULE1.label_Badge_high_B(1) = EtcFuntion.String_Check(DataValue("label_Suppluy_scale_D_C"), NullCheckList.intValue)

        'MODULE1.label_Badge_Temperature_B(0) = EtcFuntion.String_Check(DataValue("label_badge_Temperature_MAX"), NullCheckList.intValue)

        'MODULE1.label_Badge_Temperature_B(1) = EtcFuntion.String_Check(DataValue("label_badge_Temperature_Min"), NullCheckList.intValue)

        'MODULE1.label_Badge_Temperature_B(2) = EtcFuntion.String_Check(DataValue("label_Supply_scale_T_C_MAX"), NullCheckList.intValue)
        'MODULE1.label_Badge_Temperature_B(3) = EtcFuntion.String_Check(DataValue("label_Supply_scale_T_C_Min"), NullCheckList.intValue)


        'MODULE1.label_ET_B(0) = EtcFuntion.String_Check(DataValue("label_ET_Value_1"), NullCheckList.intValue)
        'MODULE1.label_ET_B(1) = EtcFuntion.String_Check(DataValue("label_ET_Value_2"), NullCheckList.intValue)
        'MODULE1.label_ET_B(2) = EtcFuntion.String_Check(DataValue("label_ET_Supply_Value_1"), NullCheckList.intValue)
        'MODULE1.label_ET_B(3) = EtcFuntion.String_Check(DataValue("label_ET_Supply_Value_2"), NullCheckList.intValue)
        'MODULE1.label_ET_B(4) = EtcFuntion.String_Check(DataValue("label_ET_Count"), NullCheckList.intValue)


    End Sub

    Function DataValue(ByVal key As String) As String
        If dataList.Length - 2 >= dataPointList(key) Then
            Return dataList(dataPointList(key))
        End If
        Return ""
    End Function

    Function IndexValue() As Integer

        index += 1
        Return index

    End Function

    Sub SetComplex4_DataChange()
        '_dataform.cb_solarCheck_C_B.Checked = MODULE1.cb_SetComplex3_B(0)
        '_dataform.label_solar_time_C_B.Text = MODULE1.label_solar_ECControl_C_B(0)
        '_dataform.label_WindPower_C_B.Text = MODULE1.label_solar_ECControl_C_B(1)
        '_dataform.label_EC_C_B.Text = MODULE1.label_solar_ECControl_C_B(2)

        '_dataform.cb_solarCheck_S_B.Checked = MODULE1.cb_SetComplex3_B(1)
        '_dataform.label_solar_time_S_B.Text = MODULE1.label_solar_ECControl_S_B(0)
        '_dataform.label_WindPower_S_B.Text = MODULE1.label_solar_ECControl_S_B(1)
        '_dataform.label_EC_S.Text = MODULE1.label_solar_ECControl_S_B(2)

        ''_dataform.cb_WatherBase_ECSetting.Checked = MODULE1.cb_SetComplex3_B(2)
        ''_dataform.label_WatherBase_ECSetting_Value_1.Text = MODULE1.label_WatherBase_ECSetting_B(0)
        ''_dataform.label_WatherBase_EC_Value_1.Text = MODULE1.label_WatherBase_ECSetting_B(2)
        ''_dataform.label_WatherBase_Supply_Value_1.Text = MODULE1.label_WatherBase_ECSetting_B(4)

        ''_dataform.label_WatherBase_ECSetting_Value_2.Text = MODULE1.label_WatherBase_ECSetting_B(1)
        ''_dataform.label_WatherBase_EC_Value_2.Text = MODULE1.label_WatherBase_ECSetting_B(3)
        ''_dataform.label_WatherBase_Supply_Value_2.Text = MODULE1.label_WatherBase_ECSetting_B(5)

        '_dataform.cb_1Day_MAX_Supply.Checked = MODULE1.cb_SetComplex3_B(3)
        '_dataform.label_1Day_MAX_Supply.Text = MODULE1.label_OneDay_MAX_Supply_B(0)

        '_dataform.cb_badge_low.Checked = MODULE1.cb_SetComplex3_B(4)

        '_dataform.label_badge_Start_time_A.Text = TimeCalc(MODULE1.label_Badge_low_B(0))
        '_dataform.label_badge_End_time_A.Text = TimeCalc(MODULE1.label_Badge_low_B(1))

        '_dataform.label_badge_Base_Amount_A.Text = MODULE1.label_Badge_low_B(2)

        '_dataform.cb_badge_high.Checked = MODULE1.cb_SetComplex3_B(5)
        '_dataform.label_badge_Base_Amount_C.Text = MODULE1.label_Badge_high_B(0)
        '_dataform.label_Suppluy_scale_D_C.Text = MODULE1.label_Badge_high_B(1)

        '_dataform.cb_badge_Temperature.Checked = MODULE1.cb_SetComplex3_B(6)
        '_dataform.label_badge_Temperature_MAX.Text = MODULE1.label_Badge_Temperature_B(0)
        '_dataform.label_badge_Temperature_Min.Text = MODULE1.label_Badge_Temperature_B(1)
        '_dataform.label_Supply_scale_T_C_MAX.Text = MODULE1.label_Badge_Temperature_B(2)
        '_dataform.label_Supply_scale_T_C_Min.Text = MODULE1.label_Badge_Temperature_B(3)


    End Sub

End Module



