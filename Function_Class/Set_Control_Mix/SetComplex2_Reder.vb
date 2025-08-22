Public Module SetComplex2_Reder
    Dim dataPointList As Dictionary(Of String, Integer) = New Dictionary(Of String, Integer)
    Dim dataList() As String
    Dim _dataform As Set_Control_Mix



    Sub SetComplex2_Reder_Init()

        dataPointList.Add("cb_sunStandard_2", 0)
        dataPointList.Add("label_sunRiseTime_2", 1)
        dataPointList.Add("label_sunSetTime_2", 2)


        dataPointList.Add("label_sTime1_2", 3)
        dataPointList.Add("cb_MaxWait1_2", 4)
        dataPointList.Add("label_wait_Min1_2", 5)
        dataPointList.Add("label_solar1_2", 6)
        dataPointList.Add("label_maxMin1_2", 7)
        dataPointList.Add("label_supply1_2", 8)
        dataPointList.Add("cb_supply1_2", 9)
        dataPointList.Add("cb_area1_1_2", 10)
        dataPointList.Add("cb_area1_2_2", 11)
        dataPointList.Add("cb_area1_3_2", 12)
        dataPointList.Add("cb_area1_4_2", 13)
        dataPointList.Add("cb_area1_5_2", 14)
        dataPointList.Add("cb_area1_6_2", 15)
        dataPointList.Add("cb_area1_7_2", 16)
        dataPointList.Add("cb_area1_8_2", 17)
        dataPointList.Add("cb_area1_9_2", 18)
        dataPointList.Add("cb_area1_10_2", 19)
        dataPointList.Add("cb_area1_11_2", 20)
        dataPointList.Add("cb_area1_12_2", 21)

        dataPointList.Add("label_sTime2_2", 22)
        dataPointList.Add("cb_MaxWait2_2", 23)
        dataPointList.Add("label_wait_Min2_2", 24)
        dataPointList.Add("label_solar2_2", 25)
        dataPointList.Add("label_maxMin2_2", 26)
        dataPointList.Add("label_supply2_2", 27)
        dataPointList.Add("cb_supply2_2", 28)
        dataPointList.Add("cb_area2_1_2", 29)
        dataPointList.Add("cb_area2_2_2", 30)
        dataPointList.Add("cb_area2_3_2", 31)
        dataPointList.Add("cb_area2_4_2", 32)
        dataPointList.Add("cb_area2_5_2", 33)
        dataPointList.Add("cb_area2_6_2", 34)
        dataPointList.Add("cb_area2_7_2", 35)
        dataPointList.Add("cb_area2_8_2", 36)
        dataPointList.Add("cb_area2_9_2", 37)
        dataPointList.Add("cb_area2_10_2", 38)
        dataPointList.Add("cb_area2_11_2", 39)
        dataPointList.Add("cb_area2_12_2", 40)

        dataPointList.Add("label_sTime3_2", 41)
        dataPointList.Add("label_eTime3_2", 42)
        dataPointList.Add("cb_MaxWait3_2", 43)
        dataPointList.Add("label_wait_Min3_2", 44)
        dataPointList.Add("label_solar3_2", 45)
        dataPointList.Add("label_maxMin3_2", 46)
        dataPointList.Add("label_supply3_2", 47)
        dataPointList.Add("cb_supply3_2", 48)
        dataPointList.Add("cb_area3_1_2", 49)
        dataPointList.Add("cb_area3_2_2", 50)
        dataPointList.Add("cb_area3_3_2", 51)
        dataPointList.Add("cb_area3_4_2", 52)
        dataPointList.Add("cb_area3_5_2", 53)
        dataPointList.Add("cb_area3_6_2", 54)
        dataPointList.Add("cb_area3_7_2", 55)
        dataPointList.Add("cb_area3_8_2", 56)
        dataPointList.Add("cb_area3_9_2", 57)
        dataPointList.Add("cb_area3_10_2", 58)
        dataPointList.Add("cb_area3_11_2", 59)
        dataPointList.Add("cb_area3_12_2", 60)

        dataPointList.Add("pb_SetComplex2_Sun_1", 61)
        dataPointList.Add("pb_SetComplex2_Sun_2", 62)
        dataPointList.Add("cb_mix_start_2", 63)


    End Sub


    Sub DataLoad(ByVal form As Set_Control_Mix, ByVal path As String)

        _dataform = form
        Dim data As String = Funtion_FileIO.File_Load(Main, path)
        If data = "" Then
            loadError = loadError & ",m2"
            Return
        End If

        '_dataform.radio_MeterSupply = Radio_Check(EtcFuntion.String_Check(DataValue( "radio_Area1", NullCheckList.checkBox)

        dataList = data.Split(",")

        Try

            SetComplex2_Reder_Init()

            SetComplex2_LocalCheckBoxValueSetting()

            SetComplex2_LocalLabelValueSetting()

            cb_SetComplex2_Sun_Local = EtcFuntion.String_Check(DataValue("cb_sunStandard_2"), NullCheckList.checkBox)

            label_SetComplex2_Sun_Local(0) = EtcFuntion.String_Check(DataValue("label_sunRiseTime_2"), NullCheckList.intValue)

            label_SetComplex2_Sun_Local(1) = EtcFuntion.String_Check(DataValue("label_sunSetTime_2"), NullCheckList.intValue)

            label_SetComplex2_time1_Local(0) = EtcFuntion.String_Check(DataValue("label_sTime1_2"), NullCheckList.text)

            cb_SetComplex2_1_Local(0) = EtcFuntion.String_Check(DataValue("cb_MaxWait1_2"), NullCheckList.checkBox)
            label_SetComplex2_time1_Local(2) = EtcFuntion.String_Check(DataValue("label_solar1_2"), NullCheckList.text)
            label_SetComplex2_time1_Local(3) = EtcFuntion.String_Check(DataValue("label_wait_Min1_2"), NullCheckList.text)
            label_SetComplex2_time1_Local(4) = EtcFuntion.String_Check(DataValue("label_maxMin1_2"), NullCheckList.text)
            label_SetComplex2_time1_Local(5) = EtcFuntion.String_Check(DataValue("label_supply1_2"), NullCheckList.text)
            cb_SetComplex2_1_Local(1) = EtcFuntion.String_Check(DataValue("cb_supply1_2"), NullCheckList.checkBox)
            cb_SetComplex2_time1_Local(0) = EtcFuntion.String_Check(DataValue("cb_area1_1_2"), NullCheckList.checkBox)
            cb_SetComplex2_time1_Local(1) = EtcFuntion.String_Check(DataValue("cb_area1_2_2"), NullCheckList.checkBox)
            cb_SetComplex2_time1_Local(2) = EtcFuntion.String_Check(DataValue("cb_area1_3_2"), NullCheckList.checkBox)
            cb_SetComplex2_time1_Local(3) = EtcFuntion.String_Check(DataValue("cb_area1_4_2"), NullCheckList.checkBox)
            cb_SetComplex2_time1_Local(4) = EtcFuntion.String_Check(DataValue("cb_area1_5_2"), NullCheckList.checkBox)
            cb_SetComplex2_time1_Local(5) = EtcFuntion.String_Check(DataValue("cb_area1_6_2"), NullCheckList.checkBox)
            cb_SetComplex2_time1_Local(6) = EtcFuntion.String_Check(DataValue("cb_area1_7_2"), NullCheckList.checkBox)
            cb_SetComplex2_time1_Local(7) = EtcFuntion.String_Check(DataValue("cb_area1_8_2"), NullCheckList.checkBox)
            cb_SetComplex2_time1_Local(8) = EtcFuntion.String_Check(DataValue("cb_area1_9_2"), NullCheckList.checkBox)
            cb_SetComplex2_time1_Local(9) = EtcFuntion.String_Check(DataValue("cb_area1_10_2"), NullCheckList.checkBox)
            cb_SetComplex2_time1_Local(10) = EtcFuntion.String_Check(DataValue("cb_area1_11_2"), NullCheckList.checkBox)
            cb_SetComplex2_time1_Local(11) = EtcFuntion.String_Check(DataValue("cb_area1_12_2"), NullCheckList.checkBox)


            label_SetComplex2_time2_Local(0) = EtcFuntion.String_Check(DataValue("label_sTime2_2"), NullCheckList.text)
            cb_SetComplex2_2_Local(0) = EtcFuntion.String_Check(DataValue("cb_MaxWait2_2"), NullCheckList.checkBox)
            label_SetComplex2_time2_Local(2) = EtcFuntion.String_Check(DataValue("label_solar2_2"), NullCheckList.text)
            label_SetComplex2_time2_Local(3) = EtcFuntion.String_Check(DataValue("label_wait_Min2_2"), NullCheckList.text)
            label_SetComplex2_time2_Local(4) = EtcFuntion.String_Check(DataValue("label_maxMin2_2"), NullCheckList.text)
            label_SetComplex2_time2_Local(5) = EtcFuntion.String_Check(DataValue("label_supply2_2"), NullCheckList.text)
            cb_SetComplex2_2_Local(1) = EtcFuntion.String_Check(DataValue("cb_supply2_2"), NullCheckList.checkBox)
            cb_SetComplex2_time2_Local(0) = EtcFuntion.String_Check(DataValue("cb_area2_1_2"), NullCheckList.checkBox)
            cb_SetComplex2_time2_Local(1) = EtcFuntion.String_Check(DataValue("cb_area2_2_2"), NullCheckList.checkBox)
            cb_SetComplex2_time2_Local(2) = EtcFuntion.String_Check(DataValue("cb_area2_3_2"), NullCheckList.checkBox)
            cb_SetComplex2_time2_Local(3) = EtcFuntion.String_Check(DataValue("cb_area2_4_2"), NullCheckList.checkBox)
            cb_SetComplex2_time2_Local(4) = EtcFuntion.String_Check(DataValue("cb_area2_5_2"), NullCheckList.checkBox)
            cb_SetComplex2_time2_Local(5) = EtcFuntion.String_Check(DataValue("cb_area2_6_2"), NullCheckList.checkBox)
            cb_SetComplex2_time2_Local(6) = EtcFuntion.String_Check(DataValue("cb_area2_7_2"), NullCheckList.checkBox)
            cb_SetComplex2_time2_Local(7) = EtcFuntion.String_Check(DataValue("cb_area2_8_2"), NullCheckList.checkBox)
            cb_SetComplex2_time2_Local(8) = EtcFuntion.String_Check(DataValue("cb_area2_9_2"), NullCheckList.checkBox)
            cb_SetComplex2_time2_Local(9) = EtcFuntion.String_Check(DataValue("cb_area2_10_2"), NullCheckList.checkBox)
            cb_SetComplex2_time2_Local(10) = EtcFuntion.String_Check(DataValue("cb_area2_11_2"), NullCheckList.checkBox)
            cb_SetComplex2_time2_Local(11) = EtcFuntion.String_Check(DataValue("cb_area2_12_2"), NullCheckList.checkBox)


            label_SetComplex2_time3_Local(0) = EtcFuntion.String_Check(DataValue("label_sTime3_2"), NullCheckList.text)
            label_SetComplex2_time3_Local(1) = EtcFuntion.String_Check(DataValue("label_eTime3_2"), NullCheckList.text)
            cb_SetComplex2_3_Local(0) = EtcFuntion.String_Check(DataValue("cb_MaxWait3_2"), NullCheckList.checkBox)
            label_SetComplex2_time3_Local(2) = EtcFuntion.String_Check(DataValue("label_solar3_2"), NullCheckList.text)
            label_SetComplex2_time3_Local(3) = EtcFuntion.String_Check(DataValue("label_wait_Min3_2"), NullCheckList.text)
            label_SetComplex2_time3_Local(4) = EtcFuntion.String_Check(DataValue("label_maxMin3_2"), NullCheckList.text)
            label_SetComplex2_time3_Local(5) = EtcFuntion.String_Check(DataValue("label_supply3_2"), NullCheckList.text)
            cb_SetComplex2_3_Local(1) = EtcFuntion.String_Check(DataValue("cb_supply3_2"), NullCheckList.checkBox)
            cb_SetComplex2_time3_Local(0) = EtcFuntion.String_Check(DataValue("cb_area3_1_2"), NullCheckList.checkBox)
            cb_SetComplex2_time3_Local(1) = EtcFuntion.String_Check(DataValue("cb_area3_2_2"), NullCheckList.checkBox)
            cb_SetComplex2_time3_Local(2) = EtcFuntion.String_Check(DataValue("cb_area3_3_2"), NullCheckList.checkBox)
            cb_SetComplex2_time3_Local(3) = EtcFuntion.String_Check(DataValue("cb_area3_4_2"), NullCheckList.checkBox)
            cb_SetComplex2_time3_Local(4) = EtcFuntion.String_Check(DataValue("cb_area3_5_2"), NullCheckList.checkBox)
            cb_SetComplex2_time3_Local(5) = EtcFuntion.String_Check(DataValue("cb_area3_6_2"), NullCheckList.checkBox)
            cb_SetComplex2_time3_Local(6) = EtcFuntion.String_Check(DataValue("cb_area3_7_2"), NullCheckList.checkBox)
            cb_SetComplex2_time3_Local(7) = EtcFuntion.String_Check(DataValue("cb_area3_8_2"), NullCheckList.checkBox)
            cb_SetComplex2_time3_Local(8) = EtcFuntion.String_Check(DataValue("cb_area3_9_2"), NullCheckList.checkBox)
            cb_SetComplex2_time3_Local(9) = EtcFuntion.String_Check(DataValue("cb_area3_10_2"), NullCheckList.checkBox)
            cb_SetComplex2_time3_Local(10) = EtcFuntion.String_Check(DataValue("cb_area3_11_2"), NullCheckList.checkBox)
            cb_SetComplex2_time3_Local(11) = EtcFuntion.String_Check(DataValue("cb_area3_12_2"), NullCheckList.checkBox)

            '  _dataform.label_eTime3_2.Text = EtcFuntion.String_Check(DataValue("label_eTime3_2"), NullCheckList.text)

            cb_SetComplex2_Sunrize_L = EtcFuntion.String_Check(DataValue("pb_SetComplex2_Sun_1"), NullCheckList.checkBox)
            cb_SetComplex2_Sunset_L = EtcFuntion.String_Check(DataValue("pb_SetComplex2_Sun_2"), NullCheckList.checkBox)
            cb_mix_start_2_Local = EtcFuntion.String_Check(DataValue("cb_mix_start_2"), NullCheckList.checkBox)

        Catch ex As Exception
            loadError = loadError & ",m2"
        End Try

















    End Sub


    'Sub SunriseSettinClaer()
    '    _dataform.label_sTime1_2.Text = DateTypeCheange(MODULE1.label_SetComplex2_time1(0))

    '    _dataform.label_eTime3_2.Text = DateTypeCheange(MODULE1.label_SetComplex2_time3(1))



    'End Sub


    Private Sub SetComplex2_LocalCheckBoxValueSetting()

        '복합제어 1지역
        MODULE1.cb_SetComplex2_Sun = EtcFuntion.String_Check(DataValue("cb_sunStandard_2"), NullCheckList.checkBox) '복합 1지역 일출 일몰 적용

        MODULE1.cb_SetComplex2_1(0) = EtcFuntion.String_Check(DataValue("cb_MaxWait1_2"), NullCheckList.checkBox) ' 복합 1지역 1시간대 강제공급 체크
        MODULE1.cb_SetComplex2_1(1) = EtcFuntion.String_Check(DataValue("cb_supply1_2"), NullCheckList.checkBox) ' 복합 1지역 1시간대 공급량 조절 적용 체크

        MODULE1.cb_SetComplex2_2(1) = EtcFuntion.String_Check(DataValue("cb_MaxWait2_2"), NullCheckList.checkBox) ' 복합 1지역 2시간대 강제공급 체크
        MODULE1.cb_SetComplex2_2(2) = EtcFuntion.String_Check(DataValue("cb_supply2_2"), NullCheckList.checkBox) ' 복합 1지역 2시간대 공급량 조절 적용 체크


        MODULE1.cb_SetComplex2_3(1) = EtcFuntion.String_Check(DataValue("cb_MaxWait3_2"), NullCheckList.checkBox) ' 복합 1지역 3시간대 강제공급 체크
        MODULE1.cb_SetComplex2_3(2) = EtcFuntion.String_Check(DataValue("cb_supply3_2"), NullCheckList.checkBox) ' 복합 1지역 3시간대 공급량 조절 적용 체크


        MODULE1.cb_SetComplex2_time1(0) = EtcFuntion.String_Check(DataValue("cb_area1_1_2"), NullCheckList.checkBox) '복합 1지역 1시간대 1구역 공급 체크
        MODULE1.cb_SetComplex2_time1(1) = EtcFuntion.String_Check(DataValue("cb_area1_2_2"), NullCheckList.checkBox) '복합 1지역 1시간대 2구역 공급 체크
        MODULE1.cb_SetComplex2_time1(2) = EtcFuntion.String_Check(DataValue("cb_area1_3_2"), NullCheckList.checkBox) '복합 1지역 1시간대 3구역 공급 체크
        MODULE1.cb_SetComplex2_time1(3) = EtcFuntion.String_Check(DataValue("cb_area1_4_2"), NullCheckList.checkBox) '복합 1지역 1시간대 4구역 공급 체크
        MODULE1.cb_SetComplex2_time1(4) = EtcFuntion.String_Check(DataValue("cb_area1_5_2"), NullCheckList.checkBox) '복합 1지역 1시간대 5구역 공급 체크
        MODULE1.cb_SetComplex2_time1(5) = EtcFuntion.String_Check(DataValue("cb_area1_6_2"), NullCheckList.checkBox) '복합 1지역 1시간대 6구역 공급 체크
        MODULE1.cb_SetComplex2_time1(6) = EtcFuntion.String_Check(DataValue("cb_area1_7_2"), NullCheckList.checkBox) '복합 1지역 1시간대 7구역 공급 체크
        MODULE1.cb_SetComplex2_time1(7) = EtcFuntion.String_Check(DataValue("cb_area1_8_2"), NullCheckList.checkBox) '복합 1지역 1시간대 8구역 공급 체크
        MODULE1.cb_SetComplex2_time1(8) = EtcFuntion.String_Check(DataValue("cb_area1_9_2"), NullCheckList.checkBox) '복합 1지역 1시간대 9구역 공급 체크
        MODULE1.cb_SetComplex2_time1(9) = EtcFuntion.String_Check(DataValue("cb_area1_10_2"), NullCheckList.checkBox) '복합 1지역 1시간대 10구역 공급 체크
        MODULE1.cb_SetComplex2_time1(10) = EtcFuntion.String_Check(DataValue("cb_area1_11_2"), NullCheckList.checkBox) '복합 1지역 1시간대 11구역 공급 체크
        MODULE1.cb_SetComplex2_time1(11) = EtcFuntion.String_Check(DataValue("cb_area1_12_2"), NullCheckList.checkBox) '복합 1지역 1시간대 12구역 공급 체크


        MODULE1.cb_SetComplex2_time2(0) = EtcFuntion.String_Check(DataValue("cb_area2_1_2"), NullCheckList.checkBox) '복합 1지역 1시간대 1구역 공급 체크
        MODULE1.cb_SetComplex2_time2(1) = EtcFuntion.String_Check(DataValue("cb_area2_2_2"), NullCheckList.checkBox) '복합 1지역 1시간대 2구역 공급 체크
        MODULE1.cb_SetComplex2_time2(2) = EtcFuntion.String_Check(DataValue("cb_area2_3_2"), NullCheckList.checkBox) '복합 1지역 1시간대 3구역 공급 체크
        MODULE1.cb_SetComplex2_time2(3) = EtcFuntion.String_Check(DataValue("cb_area2_4_2"), NullCheckList.checkBox) '복합 1지역 1시간대 4구역 공급 체크
        MODULE1.cb_SetComplex2_time2(4) = EtcFuntion.String_Check(DataValue("cb_area2_5_2"), NullCheckList.checkBox) '복합 1지역 1시간대 5구역 공급 체크
        MODULE1.cb_SetComplex2_time2(5) = EtcFuntion.String_Check(DataValue("cb_area2_6_2"), NullCheckList.checkBox) '복합 1지역 1시간대 6구역 공급 체크
        MODULE1.cb_SetComplex2_time2(6) = EtcFuntion.String_Check(DataValue("cb_area2_7_2"), NullCheckList.checkBox) '복합 1지역 1시간대 7구역 공급 체크
        MODULE1.cb_SetComplex2_time2(7) = EtcFuntion.String_Check(DataValue("cb_area2_8_2"), NullCheckList.checkBox) '복합 1지역 1시간대 8구역 공급 체크
        MODULE1.cb_SetComplex2_time2(8) = EtcFuntion.String_Check(DataValue("cb_area2_9_2"), NullCheckList.checkBox) '복합 1지역 1시간대 9구역 공급 체크
        MODULE1.cb_SetComplex2_time2(9) = EtcFuntion.String_Check(DataValue("cb_area2_10_2"), NullCheckList.checkBox) '복합 1지역 1시간대 10구역 공급 체크
        MODULE1.cb_SetComplex2_time2(10) = EtcFuntion.String_Check(DataValue("cb_area2_11_2"), NullCheckList.checkBox) '복합 1지역 1시간대 11구역 공급 체크
        MODULE1.cb_SetComplex2_time2(11) = EtcFuntion.String_Check(DataValue("cb_area2_12_2"), NullCheckList.checkBox) '복합 1지역 1시간대 12구역 공급 체크


        MODULE1.cb_SetComplex2_time3(0) = EtcFuntion.String_Check(DataValue("cb_area3_1_2"), NullCheckList.checkBox) '복합 1지역 1시간대 1구역 공급 체크
        MODULE1.cb_SetComplex2_time3(1) = EtcFuntion.String_Check(DataValue("cb_area3_2_2"), NullCheckList.checkBox) '복합 1지역 1시간대 2구역 공급 체크
        MODULE1.cb_SetComplex2_time3(2) = EtcFuntion.String_Check(DataValue("cb_area3_3_2"), NullCheckList.checkBox) '복합 1지역 1시간대 3구역 공급 체크
        MODULE1.cb_SetComplex2_time3(3) = EtcFuntion.String_Check(DataValue("cb_area3_4_2"), NullCheckList.checkBox) '복합 1지역 1시간대 4구역 공급 체크
        MODULE1.cb_SetComplex2_time3(4) = EtcFuntion.String_Check(DataValue("cb_area3_5_2"), NullCheckList.checkBox) '복합 1지역 1시간대 5구역 공급 체크
        MODULE1.cb_SetComplex2_time3(5) = EtcFuntion.String_Check(DataValue("cb_area3_6_2"), NullCheckList.checkBox) '복합 1지역 1시간대 6구역 공급 체크
        MODULE1.cb_SetComplex2_time3(6) = EtcFuntion.String_Check(DataValue("cb_area3_7_2"), NullCheckList.checkBox) '복합 1지역 1시간대 7구역 공급 체크
        MODULE1.cb_SetComplex2_time3(7) = EtcFuntion.String_Check(DataValue("cb_area3_8_2"), NullCheckList.checkBox) '복합 1지역 1시간대 8구역 공급 체크
        MODULE1.cb_SetComplex2_time3(8) = EtcFuntion.String_Check(DataValue("cb_area3_9_2"), NullCheckList.checkBox) '복합 1지역 1시간대 9구역 공급 체크
        MODULE1.cb_SetComplex2_time3(9) = EtcFuntion.String_Check(DataValue("cb_area3_10_2"), NullCheckList.checkBox) '복합 1지역 1시간대 10구역 공급 체크
        MODULE1.cb_SetComplex2_time3(10) = EtcFuntion.String_Check(DataValue("cb_area3_11_2"), NullCheckList.checkBox) '복합 1지역 1시간대 11구역 공급 체크
        MODULE1.cb_SetComplex2_time3(11) = EtcFuntion.String_Check(DataValue("cb_area3_12_2"), NullCheckList.checkBox) '복합 1지역 1시간대 12구역 공급 체크
     


        cb_SetComplex2_Sunrize = EtcFuntion.String_Check(DataValue("pb_SetComplex2_Sun_1"), NullCheckList.checkBox)

        cb_SetComplex2_Sunset = EtcFuntion.String_Check(DataValue("pb_SetComplex2_Sun_2"), NullCheckList.checkBox)

        cb_mix_start_2 = EtcFuntion.String_Check(DataValue("cb_mix_start_2"), NullCheckList.checkBox)


    End Sub

    Private Sub SetComplex2_LocalLabelValueSetting()

        MODULE1.label_SetComplex2_Sun(0) = EtcFuntion.String_Check(DataValue("label_sunRiseTime_2"), NullCheckList.intValue) '일출 몇분후 시작
        MODULE1.label_SetComplex2_Sun(1) = EtcFuntion.String_Check(DataValue("label_sunSetTime_2"), NullCheckList.intValue) ' 일몰 몇분 전 종료

        MODULE1.label_SetComplex2_time1(0) = Convert.ToInt32(EtcFuntion.String_Check(DataValue("label_sTime1_2"), NullCheckList.text).ToString.Replace(":", "")) ' 1시간대 시작시간
        '  MODULE1.label_SetComplex2_time1(1) = Convert.ToInt32(EtcFuntion.String_Check(DataValue("label_eTime1_2"), NullCheckList.text).ToString.Replace(":", "")) ' 1시간대 종료시간
        MODULE1.label_SetComplex2_time1(2) = EtcFuntion.String_Check(DataValue("label_solar1_2"), NullCheckList.intValue) ' 1시간대 누적일사량
        MODULE1.label_SetComplex2_time1(3) = EtcFuntion.String_Check(DataValue("label_wait_Min1_2"), NullCheckList.intValue) ' 1시간대 기본대기
        MODULE1.label_SetComplex2_time1(4) = EtcFuntion.String_Check(DataValue("label_maxMin1_2"), NullCheckList.intValue) ' 1시간대 강제공급
        MODULE1.label_SetComplex2_time1(5) = EtcFuntion.String_Check(DataValue("label_supply1_2"), NullCheckList.intValue) ' 1시간대 공급량 조절

        MODULE1.label_SetComplex2_time2(0) = Convert.ToInt32(EtcFuntion.String_Check(DataValue("label_sTime2_2"), NullCheckList.text).ToString.Replace(":", "")) ' 1시간대 시작시간
        '  MODULE1.label_SetComplex2_time1(1) = Convert.ToInt32(EtcFuntion.String_Check(DataValue("label_eTime1_2"), NullCheckList.text).ToString.Replace(":", "")) ' 1시간대 종료시간
        MODULE1.label_SetComplex2_time2(2) = EtcFuntion.String_Check(DataValue("label_solar2_2"), NullCheckList.intValue) ' 1시간대 누적일사량
        MODULE1.label_SetComplex2_time2(3) = EtcFuntion.String_Check(DataValue("label_wait_Min2_2"), NullCheckList.intValue) ' 1시간대 기본대기
        MODULE1.label_SetComplex2_time2(4) = EtcFuntion.String_Check(DataValue("label_maxMin2_2"), NullCheckList.intValue) ' 1시간대 강제공급
        MODULE1.label_SetComplex2_time2(5) = EtcFuntion.String_Check(DataValue("label_supply2_2"), NullCheckList.intValue) ' 1시간대 공급량 조절


        MODULE1.label_SetComplex2_time3(0) = Convert.ToInt32(EtcFuntion.String_Check(DataValue("label_sTime3_2"), NullCheckList.text).ToString.Replace(":", "")) ' 1시간대 시작시간
        MODULE1.label_SetComplex2_time3(1) = Convert.ToInt32(EtcFuntion.String_Check(DataValue("label_eTime3_2"), NullCheckList.text).ToString.Replace(":", "")) ' 1시간대 종료시간
        MODULE1.label_SetComplex2_time3(2) = EtcFuntion.String_Check(DataValue("label_solar3_2"), NullCheckList.intValue) ' 1시간대 누적일사량
        MODULE1.label_SetComplex2_time3(3) = EtcFuntion.String_Check(DataValue("label_wait_Min3_2"), NullCheckList.intValue) ' 1시간대 기본대기
        MODULE1.label_SetComplex2_time3(4) = EtcFuntion.String_Check(DataValue("label_maxMin3_2"), NullCheckList.intValue) ' 1시간대 강제공급
        MODULE1.label_SetComplex2_time3(5) = EtcFuntion.String_Check(DataValue("label_supply3_2"), NullCheckList.intValue) ' 1시간대 공급량 조절

     

    End Sub

    Function DataValue(ByVal key As String) As String

        If dataList.Length - 2 >= dataPointList(key) Then
            Return dataList(dataPointList(key))
        End If
        Return ""

    End Function
End Module

