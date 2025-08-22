Public Module SetComplex1_Reder
    Dim dataPointList As Dictionary(Of String, Integer) = New Dictionary(Of String, Integer)
    Dim dataList() As String
    Dim _dataform As Set_Control_Mix



    Sub SetComplex1_Reder_Init()

        dataPointList.Add("cb_sunStandard", 0)
        dataPointList.Add("label_sunRiseTime", 1)
        dataPointList.Add("label_sunSetTime", 2)


        dataPointList.Add("label_sTime1", 3)
        dataPointList.Add("radio_type", 4)
        dataPointList.Add("cb_MaxWait1", 5)
        dataPointList.Add("label_wait_Min1", 6)
        dataPointList.Add("label_solar1", 7)
        dataPointList.Add("label_maxMin1", 8)
        dataPointList.Add("label_supply1", 9)
        dataPointList.Add("cb_supply1", 10)
        dataPointList.Add("cb_area1_1", 11)
        dataPointList.Add("cb_area1_2", 12)
        dataPointList.Add("cb_area1_3", 13)
        dataPointList.Add("cb_area1_4", 14)
        dataPointList.Add("cb_area1_5", 15)
        dataPointList.Add("cb_area1_6", 16)
        dataPointList.Add("cb_area1_7", 17)
        dataPointList.Add("cb_area1_8", 18)
        dataPointList.Add("cb_area1_9", 19)
        dataPointList.Add("cb_area1_10", 20)
        dataPointList.Add("cb_area1_11", 21)
        dataPointList.Add("cb_area1_12", 22)


        dataPointList.Add("label_sTime2", 23)
        dataPointList.Add("label_eTime2", 24)
        dataPointList.Add("cb_MaxWait2", 25)
        dataPointList.Add("label_wait_Min2", 26)
        dataPointList.Add("label_solar2", 27)
        dataPointList.Add("label_maxMin2", 28)
        dataPointList.Add("label_supply2", 29)
        dataPointList.Add("cb_supply2", 30)
        dataPointList.Add("cb_area2_1", 31)
        dataPointList.Add("cb_area2_2", 32)
        dataPointList.Add("cb_area2_3", 33)
        dataPointList.Add("cb_area2_4", 34)
        dataPointList.Add("cb_area2_5", 35)
        dataPointList.Add("cb_area2_6", 36)
        dataPointList.Add("cb_area2_7", 37)
        dataPointList.Add("cb_area2_8", 38)
        dataPointList.Add("cb_area2_9", 39)
        dataPointList.Add("cb_area2_10", 40)
        dataPointList.Add("cb_area2_11", 41)
        dataPointList.Add("cb_area2_12", 42)


        dataPointList.Add("label_sTime3", 43)
        dataPointList.Add("label_eTime3", 44)
        dataPointList.Add("cb_MaxWait3", 45)
        dataPointList.Add("label_wait_Min3", 46)
        dataPointList.Add("label_solar3", 47)
        dataPointList.Add("label_maxMin3", 48)
        dataPointList.Add("label_supply3", 49)
        dataPointList.Add("cb_supply3", 50)
        dataPointList.Add("cb_area3_1", 51)
        dataPointList.Add("cb_area3_2", 52)
        dataPointList.Add("cb_area3_3", 53)
        dataPointList.Add("cb_area3_4", 54)
        dataPointList.Add("cb_area3_5", 55)
        dataPointList.Add("cb_area3_6", 56)
        dataPointList.Add("cb_area3_7", 57)
        dataPointList.Add("cb_area3_8", 58)
        dataPointList.Add("cb_area3_9", 59)
        dataPointList.Add("cb_area3_10", 60)
        dataPointList.Add("cb_area3_11", 61)
        dataPointList.Add("cb_area3_12", 62)

  
        dataPointList.Add("pb_SetComplex1_Sun_1", 63)
        dataPointList.Add("pb_SetComplex1_Sun_2", 64)
        dataPointList.Add("cb_mix_start", 65)



    End Sub


    Sub DataLoad(ByVal form As Set_Control_Mix, ByVal path As String)

        _dataform = form
        Dim data As String = Funtion_FileIO.File_Load(Main, path)
        If data = "" Then
            loadError = loadError & ",m1"
            Return
        End If
        dataList = data.Split(",")
        '_dataform.radio_MeterSupply = Radio_Check(EtcFuntion.String_Check(DataValue( "radio_Area1", NullCheckList.checkBox)
        Try

            SetComplex1_Reder_Init()

            SetComplex1_LocalCheckBoxValueSetting()
            SetComplex1_LocalLabelValueSetting()

            _dataform.cb_sunStandard.Checked = EtcFuntion.String_Check(DataValue("cb_sunStandard"), NullCheckList.checkBox)
            _dataform.label_sunRiseTime.Text = EtcFuntion.String_Check(DataValue("label_sunRiseTime"), NullCheckList.intValue)
            _dataform.label_sunSetTime.Text = EtcFuntion.String_Check(DataValue("label_sunSetTime"), NullCheckList.intValue)

            _dataform.label_sTime1.Text = EtcFuntion.String_Check(DataValue("label_sTime1"), NullCheckList.text)

            'If EtcFuntion.String_Check(DataValue("radio_type"), NullCheckList.text) = "0" Then
            '    _dataform.radio_Solar.Checked = True
            'ElseIf EtcFuntion.String_Check(DataValue("radio_type"), NullCheckList.text) = "0" Then
            '    _dataform.radio_ET.Checked = True
            'Else
            '    _dataform.radio_ET.Checked = True
            'End If



            _dataform.cb_MaxWait1.Checked = EtcFuntion.String_Check(DataValue("cb_MaxWait1"), NullCheckList.checkBox)
            _dataform.label_wait_Min1.Text = EtcFuntion.String_Check(DataValue("label_wait_Min1"), NullCheckList.intValue)
            _dataform.label_solar1.Text = EtcFuntion.String_Check(DataValue("label_solar1"), NullCheckList.intValue)
            _dataform.label_maxMin1.Text = EtcFuntion.String_Check(DataValue("label_maxMin1"), NullCheckList.intValue)
            _dataform.label_supply1.Text = EtcFuntion.String_Check(DataValue("label_supply1"), NullCheckList.intValue)
            _dataform.cb_supply1.Checked = EtcFuntion.String_Check(DataValue("cb_supply1"), NullCheckList.checkBox)
            _dataform.cb_area1_1.Checked = EtcFuntion.String_Check(DataValue("cb_area1_1"), NullCheckList.checkBox)
            _dataform.cb_area1_2.Checked = EtcFuntion.String_Check(DataValue("cb_area1_2"), NullCheckList.checkBox)
            _dataform.cb_area1_3.Checked = EtcFuntion.String_Check(DataValue("cb_area1_3"), NullCheckList.checkBox)
            _dataform.cb_area1_4.Checked = EtcFuntion.String_Check(DataValue("cb_area1_4"), NullCheckList.checkBox)
            _dataform.cb_area1_5.Checked = EtcFuntion.String_Check(DataValue("cb_area1_5"), NullCheckList.checkBox)
            _dataform.cb_area1_6.Checked = EtcFuntion.String_Check(DataValue("cb_area1_6"), NullCheckList.checkBox)
            _dataform.cb_area1_7.Checked = EtcFuntion.String_Check(DataValue("cb_area1_7"), NullCheckList.checkBox)
            _dataform.cb_area1_8.Checked = EtcFuntion.String_Check(DataValue("cb_area1_8"), NullCheckList.checkBox)
            _dataform.cb_area1_9.Checked = EtcFuntion.String_Check(DataValue("cb_area1_9"), NullCheckList.checkBox)
            _dataform.cb_area1_10.Checked = EtcFuntion.String_Check(DataValue("cb_area1_10"), NullCheckList.checkBox)
            _dataform.cb_area1_11.Checked = EtcFuntion.String_Check(DataValue("cb_area1_11"), NullCheckList.checkBox)
            _dataform.cb_area1_12.Checked = EtcFuntion.String_Check(DataValue("cb_area1_12"), NullCheckList.checkBox)


            _dataform.label_sTime2.Text = EtcFuntion.String_Check(DataValue("label_sTime2"), NullCheckList.text)
            ' _dataform.label_eTime2.Text = EtcFuntion.String_Check(DataValue("label_eTime2"), NullCheckList.text)
            _dataform.cb_MaxWait2.Checked = EtcFuntion.String_Check(DataValue("cb_MaxWait2"), NullCheckList.checkBox)
            _dataform.label_wait_Min2.Text = EtcFuntion.String_Check(DataValue("label_wait_Min2"), NullCheckList.intValue)
            _dataform.label_solar2.Text = EtcFuntion.String_Check(DataValue("label_solar2"), NullCheckList.intValue)
            _dataform.label_maxMin2.Text = EtcFuntion.String_Check(DataValue("label_maxMin2"), NullCheckList.intValue)
            _dataform.label_supply2.Text = EtcFuntion.String_Check(DataValue("label_supply2"), NullCheckList.intValue)
            _dataform.cb_supply2.Checked = EtcFuntion.String_Check(DataValue("cb_supply2"), NullCheckList.checkBox)
            _dataform.cb_area2_1.Checked = EtcFuntion.String_Check(DataValue("cb_area2_1"), NullCheckList.checkBox)
            _dataform.cb_area2_2.Checked = EtcFuntion.String_Check(DataValue("cb_area2_2"), NullCheckList.checkBox)
            _dataform.cb_area2_3.Checked = EtcFuntion.String_Check(DataValue("cb_area2_3"), NullCheckList.checkBox)
            _dataform.cb_area2_4.Checked = EtcFuntion.String_Check(DataValue("cb_area2_4"), NullCheckList.checkBox)
            _dataform.cb_area2_5.Checked = EtcFuntion.String_Check(DataValue("cb_area2_5"), NullCheckList.checkBox)
            _dataform.cb_area2_6.Checked = EtcFuntion.String_Check(DataValue("cb_area2_6"), NullCheckList.checkBox)
            _dataform.cb_area2_7.Checked = EtcFuntion.String_Check(DataValue("cb_area2_7"), NullCheckList.checkBox)
            _dataform.cb_area2_8.Checked = EtcFuntion.String_Check(DataValue("cb_area2_8"), NullCheckList.checkBox)
            _dataform.cb_area2_9.Checked = EtcFuntion.String_Check(DataValue("cb_area2_9"), NullCheckList.checkBox)
            _dataform.cb_area2_10.Checked = EtcFuntion.String_Check(DataValue("cb_area2_10"), NullCheckList.checkBox)
            _dataform.cb_area2_11.Checked = EtcFuntion.String_Check(DataValue("cb_area2_11"), NullCheckList.checkBox)
            _dataform.cb_area2_12.Checked = EtcFuntion.String_Check(DataValue("cb_area2_12"), NullCheckList.checkBox)



            _dataform.label_sTime3.Text = EtcFuntion.String_Check(DataValue("label_sTime3"), NullCheckList.text)
            _dataform.label_eTime3.Text = EtcFuntion.String_Check(DataValue("label_eTime3"), NullCheckList.text)
            _dataform.cb_MaxWait3.Checked = EtcFuntion.String_Check(DataValue("cb_MaxWait3"), NullCheckList.checkBox)
            _dataform.label_wait_Min3.Text = EtcFuntion.String_Check(DataValue("label_wait_Min3"), NullCheckList.intValue)
            _dataform.label_solar3.Text = EtcFuntion.String_Check(DataValue("label_solar3"), NullCheckList.intValue)
            _dataform.label_maxMin3.Text = EtcFuntion.String_Check(DataValue("label_maxMin3"), NullCheckList.intValue)
            _dataform.label_supply3.Text = EtcFuntion.String_Check(DataValue("label_supply3"), NullCheckList.intValue)
            _dataform.cb_supply3.Checked = EtcFuntion.String_Check(DataValue("cb_supply3"), NullCheckList.checkBox)
            _dataform.cb_area3_1.Checked = EtcFuntion.String_Check(DataValue("cb_area3_1"), NullCheckList.checkBox)
            _dataform.cb_area3_2.Checked = EtcFuntion.String_Check(DataValue("cb_area3_2"), NullCheckList.checkBox)
            _dataform.cb_area3_3.Checked = EtcFuntion.String_Check(DataValue("cb_area3_3"), NullCheckList.checkBox)
            _dataform.cb_area3_4.Checked = EtcFuntion.String_Check(DataValue("cb_area3_4"), NullCheckList.checkBox)
            _dataform.cb_area3_5.Checked = EtcFuntion.String_Check(DataValue("cb_area3_5"), NullCheckList.checkBox)
            _dataform.cb_area3_6.Checked = EtcFuntion.String_Check(DataValue("cb_area3_6"), NullCheckList.checkBox)
            _dataform.cb_area3_7.Checked = EtcFuntion.String_Check(DataValue("cb_area3_7"), NullCheckList.checkBox)
            _dataform.cb_area3_8.Checked = EtcFuntion.String_Check(DataValue("cb_area3_8"), NullCheckList.checkBox)
            _dataform.cb_area3_9.Checked = EtcFuntion.String_Check(DataValue("cb_area3_9"), NullCheckList.checkBox)
            _dataform.cb_area3_10.Checked = EtcFuntion.String_Check(DataValue("cb_area3_10"), NullCheckList.checkBox)
            _dataform.cb_area3_11.Checked = EtcFuntion.String_Check(DataValue("cb_area3_11"), NullCheckList.checkBox)
            _dataform.cb_area3_12.Checked = EtcFuntion.String_Check(DataValue("cb_area3_12"), NullCheckList.checkBox)

            cb_SetComplex1_Sunrize_L = EtcFuntion.String_Check(DataValue("pb_SetComplex1_Sun_1"), NullCheckList.checkBox)
            cb_SetComplex1_Sunset_L = EtcFuntion.String_Check(DataValue("pb_SetComplex1_Sun_2"), NullCheckList.checkBox)
            _dataform.cb_mix_startSupply.Checked = EtcFuntion.String_Check(DataValue("cb_mix_start"), NullCheckList.checkBox)

            '//////////////////////////////////////////////////////////////////////////////////////////////////////////////////'


            cb_SetComplex1_Sun_Local = EtcFuntion.String_Check(DataValue("cb_sunStandard"), NullCheckList.checkBox)
            label_SetComplex1_Sun_Local(0) = EtcFuntion.String_Check(DataValue("label_sunRiseTime"), NullCheckList.intValue)
            label_SetComplex1_Sun_Local(1) = EtcFuntion.String_Check(DataValue("label_sunSetTime"), NullCheckList.intValue)

            label_SetComplex1_time1_Local(0) = EtcFuntion.String_Check(DataValue("label_sTime1"), NullCheckList.text)

            'If EtcFuntion.String_Check(DataValue("radio_type"), NullCheckList.text) = "0" Then
            '    _dataform.radio_Solar.Checked = True
            'ElseIf EtcFuntion.String_Check(DataValue("radio_type"), NullCheckList.text) = "0" Then
            '    _dataform.radio_ET.Checked = True
            'Else
            '    _dataform.radio_ET.Checked = True
            'End If



            cb_SetComplex1_1_Local(0) = EtcFuntion.String_Check(DataValue("cb_MaxWait1"), NullCheckList.checkBox)
            label_SetComplex1_time1_Local(2) = EtcFuntion.String_Check(DataValue("label_solar1"), NullCheckList.intValue)
            label_SetComplex1_time1_Local(3) = EtcFuntion.String_Check(DataValue("label_wait_Min1"), NullCheckList.intValue)
            label_SetComplex1_time1_Local(4) = EtcFuntion.String_Check(DataValue("label_maxMin1"), NullCheckList.intValue)
            label_SetComplex1_time1_Local(5) = EtcFuntion.String_Check(DataValue("label_supply1"), NullCheckList.intValue)
            cb_SetComplex1_1_Local(1) = EtcFuntion.String_Check(DataValue("cb_supply1"), NullCheckList.checkBox)
            cb_SetComplex1_time1_Local(0) = EtcFuntion.String_Check(DataValue("cb_area1_1"), NullCheckList.checkBox)
            cb_SetComplex1_time1_Local(1) = EtcFuntion.String_Check(DataValue("cb_area1_2"), NullCheckList.checkBox)
            cb_SetComplex1_time1_Local(2) = EtcFuntion.String_Check(DataValue("cb_area1_3"), NullCheckList.checkBox)
            cb_SetComplex1_time1_Local(3) = EtcFuntion.String_Check(DataValue("cb_area1_4"), NullCheckList.checkBox)
            cb_SetComplex1_time1_Local(4) = EtcFuntion.String_Check(DataValue("cb_area1_5"), NullCheckList.checkBox)
            cb_SetComplex1_time1_Local(5) = EtcFuntion.String_Check(DataValue("cb_area1_6"), NullCheckList.checkBox)
            cb_SetComplex1_time1_Local(6) = EtcFuntion.String_Check(DataValue("cb_area1_7"), NullCheckList.checkBox)
            cb_SetComplex1_time1_Local(7) = EtcFuntion.String_Check(DataValue("cb_area1_8"), NullCheckList.checkBox)
            cb_SetComplex1_time1_Local(8) = EtcFuntion.String_Check(DataValue("cb_area1_9"), NullCheckList.checkBox)
            cb_SetComplex1_time1_Local(9) = EtcFuntion.String_Check(DataValue("cb_area1_10"), NullCheckList.checkBox)
            cb_SetComplex1_time1_Local(10) = EtcFuntion.String_Check(DataValue("cb_area1_11"), NullCheckList.checkBox)
            cb_SetComplex1_time1_Local(11) = EtcFuntion.String_Check(DataValue("cb_area1_12"), NullCheckList.checkBox)


            label_SetComplex1_time2_Local(0) = EtcFuntion.String_Check(DataValue("label_sTime2"), NullCheckList.text)
            ' _dataform.label_eTime2.Text = EtcFuntion.String_Check(DataValue("label_eTime2"), NullCheckList.text)
            cb_SetComplex1_2_Local(0) = EtcFuntion.String_Check(DataValue("cb_MaxWait2"), NullCheckList.checkBox)
            label_SetComplex1_time2_Local(2) = EtcFuntion.String_Check(DataValue("label_solar2"), NullCheckList.intValue)
            label_SetComplex1_time2_Local(3) = EtcFuntion.String_Check(DataValue("label_wait_Min2"), NullCheckList.intValue)

            label_SetComplex1_time2_Local(4) = EtcFuntion.String_Check(DataValue("label_maxMin2"), NullCheckList.intValue)
            label_SetComplex1_time2_Local(5) = EtcFuntion.String_Check(DataValue("label_supply2"), NullCheckList.intValue)
            cb_SetComplex1_2_Local(1) = EtcFuntion.String_Check(DataValue("cb_supply2"), NullCheckList.checkBox)
            cb_SetComplex1_time2_Local(0) = EtcFuntion.String_Check(DataValue("cb_area2_1"), NullCheckList.checkBox)
            cb_SetComplex1_time2_Local(1) = EtcFuntion.String_Check(DataValue("cb_area2_2"), NullCheckList.checkBox)
            cb_SetComplex1_time2_Local(2) = EtcFuntion.String_Check(DataValue("cb_area2_3"), NullCheckList.checkBox)
            cb_SetComplex1_time2_Local(3) = EtcFuntion.String_Check(DataValue("cb_area2_4"), NullCheckList.checkBox)
            cb_SetComplex1_time2_Local(4) = EtcFuntion.String_Check(DataValue("cb_area2_5"), NullCheckList.checkBox)
            cb_SetComplex1_time2_Local(5) = EtcFuntion.String_Check(DataValue("cb_area2_6"), NullCheckList.checkBox)
            cb_SetComplex1_time2_Local(6) = EtcFuntion.String_Check(DataValue("cb_area2_7"), NullCheckList.checkBox)
            cb_SetComplex1_time2_Local(7) = EtcFuntion.String_Check(DataValue("cb_area2_8"), NullCheckList.checkBox)
            cb_SetComplex1_time2_Local(8) = EtcFuntion.String_Check(DataValue("cb_area2_9"), NullCheckList.checkBox)
            cb_SetComplex1_time2_Local(9) = EtcFuntion.String_Check(DataValue("cb_area2_10"), NullCheckList.checkBox)
            cb_SetComplex1_time2_Local(10) = EtcFuntion.String_Check(DataValue("cb_area2_11"), NullCheckList.checkBox)
            cb_SetComplex1_time2_Local(11) = EtcFuntion.String_Check(DataValue("cb_area2_12"), NullCheckList.checkBox)



            label_SetComplex1_time3_Local(0) = EtcFuntion.String_Check(DataValue("label_sTime3"), NullCheckList.text)
            label_SetComplex1_time3_Local(1) = EtcFuntion.String_Check(DataValue("label_eTime3"), NullCheckList.text)
            cb_SetComplex1_3_Local(0) = EtcFuntion.String_Check(DataValue("cb_MaxWait3"), NullCheckList.checkBox)
            label_SetComplex1_time3_Local(2) = EtcFuntion.String_Check(DataValue("label_solar3"), NullCheckList.intValue)
            label_SetComplex1_time3_Local(3) = EtcFuntion.String_Check(DataValue("label_wait_Min3"), NullCheckList.intValue)
            label_SetComplex1_time3_Local(4) = EtcFuntion.String_Check(DataValue("label_maxMin3"), NullCheckList.intValue)
            label_SetComplex1_time3_Local(5) = EtcFuntion.String_Check(DataValue("label_supply3"), NullCheckList.intValue)
            cb_SetComplex1_3_Local(1) = EtcFuntion.String_Check(DataValue("cb_supply3"), NullCheckList.checkBox)
            cb_SetComplex1_time3_Local(0) = EtcFuntion.String_Check(DataValue("cb_area3_1"), NullCheckList.checkBox)
            cb_SetComplex1_time3_Local(1) = EtcFuntion.String_Check(DataValue("cb_area3_2"), NullCheckList.checkBox)
            cb_SetComplex1_time3_Local(2) = EtcFuntion.String_Check(DataValue("cb_area3_3"), NullCheckList.checkBox)
            cb_SetComplex1_time3_Local(3) = EtcFuntion.String_Check(DataValue("cb_area3_4"), NullCheckList.checkBox)
            cb_SetComplex1_time3_Local(4) = EtcFuntion.String_Check(DataValue("cb_area3_5"), NullCheckList.checkBox)
            cb_SetComplex1_time3_Local(5) = EtcFuntion.String_Check(DataValue("cb_area3_6"), NullCheckList.checkBox)
            cb_SetComplex1_time3_Local(6) = EtcFuntion.String_Check(DataValue("cb_area3_7"), NullCheckList.checkBox)
            cb_SetComplex1_time3_Local(7) = EtcFuntion.String_Check(DataValue("cb_area3_8"), NullCheckList.checkBox)
            cb_SetComplex1_time3_Local(8) = EtcFuntion.String_Check(DataValue("cb_area3_9"), NullCheckList.checkBox)
            cb_SetComplex1_time3_Local(9) = EtcFuntion.String_Check(DataValue("cb_area3_10"), NullCheckList.checkBox)
            cb_SetComplex1_time3_Local(10) = EtcFuntion.String_Check(DataValue("cb_area3_11"), NullCheckList.checkBox)
            cb_SetComplex1_time3_Local(11) = EtcFuntion.String_Check(DataValue("cb_area3_12"), NullCheckList.checkBox)


            cb_mix_start_Local = EtcFuntion.String_Check(DataValue("cb_mix_start"), NullCheckList.checkBox)



            '_dataform.cb_sunStandard.Checked = EtcFuntion.String_Check(DataValue("cb_sunStandard"), NullCheckList.checkBox)
            _dataform.label_sunRiseTime.Enabled = _dataform.cb_sunStandard.Checked
            _dataform.label_sunSetTime.Enabled = _dataform.cb_sunStandard.Checked
            _dataform.cb_sunrize_S.Enabled = _dataform.cb_sunStandard.Checked
            _dataform.cb_sunset_S.Enabled = _dataform.cb_sunStandard.Checked
        Catch ex As Exception
            loadError = loadError & ",m1"
        End Try









    End Sub


    Sub SunriseSettinClaer(ByRef check As Integer)


        If check = 0 Then
            _dataform.label_sTime1.Text = MODULE1.label_SetComplex1_time1_Local(0)
            _dataform.label_eTime3.Text = MODULE1.label_SetComplex1_time3_Local(1)
        ElseIf check = 1 Then
            _dataform.label_sTime1.Text = MODULE1.label_SetComplex2_time1_Local(0)
            _dataform.label_eTime3.Text = MODULE1.label_SetComplex2_time3_Local(1)
        End If
        
    End Sub


    Private Sub SetComplex1_LocalCheckBoxValueSetting()

        '복합제어 1지역
        MODULE1.cb_SetComplex1_Sun = EtcFuntion.String_Check(DataValue("cb_sunStandard"), NullCheckList.checkBox) '복합 1지역 일출 일몰 적용

        MODULE1.cb_SetComplex1_1(0) = EtcFuntion.String_Check(DataValue("cb_MaxWait1"), NullCheckList.checkBox) ' 복합 1지역 1시간대 강제공급 체크
        MODULE1.cb_SetComplex1_1(1) = EtcFuntion.String_Check(DataValue("cb_supply1"), NullCheckList.checkBox) ' 복합 1지역 1시간대 공급량 조절 적용 체크


        MODULE1.cb_SetComplex1_2(1) = EtcFuntion.String_Check(DataValue("cb_MaxWait2"), NullCheckList.checkBox) ' 복합 1지역 2시간대 강제공급 체크
        MODULE1.cb_SetComplex1_2(2) = EtcFuntion.String_Check(DataValue("cb_supply2"), NullCheckList.checkBox) ' 복합 1지역 2시간대 공급량 조절 적용 체크


        MODULE1.cb_SetComplex1_3(1) = EtcFuntion.String_Check(DataValue("cb_MaxWait3"), NullCheckList.checkBox) ' 복합 1지역 3시간대 강제공급 체크
        MODULE1.cb_SetComplex1_3(2) = EtcFuntion.String_Check(DataValue("cb_supply3"), NullCheckList.checkBox) ' 복합 1지역 3시간대 공급량 조절 적용 체크

        MODULE1.cb_SetComplex1_time1(0) = EtcFuntion.String_Check(DataValue("cb_area1_1"), NullCheckList.checkBox) '복합 1지역 1시간대 1구역 공급 체크
        MODULE1.cb_SetComplex1_time1(1) = EtcFuntion.String_Check(DataValue("cb_area1_2"), NullCheckList.checkBox) '복합 1지역 1시간대 2구역 공급 체크
        MODULE1.cb_SetComplex1_time1(2) = EtcFuntion.String_Check(DataValue("cb_area1_3"), NullCheckList.checkBox) '복합 1지역 1시간대 3구역 공급 체크
        MODULE1.cb_SetComplex1_time1(3) = EtcFuntion.String_Check(DataValue("cb_area1_4"), NullCheckList.checkBox) '복합 1지역 1시간대 4구역 공급 체크
        MODULE1.cb_SetComplex1_time1(4) = EtcFuntion.String_Check(DataValue("cb_area1_5"), NullCheckList.checkBox) '복합 1지역 1시간대 5구역 공급 체크
        MODULE1.cb_SetComplex1_time1(5) = EtcFuntion.String_Check(DataValue("cb_area1_6"), NullCheckList.checkBox) '복합 1지역 1시간대 6구역 공급 체크
        MODULE1.cb_SetComplex1_time1(6) = EtcFuntion.String_Check(DataValue("cb_area1_7"), NullCheckList.checkBox) '복합 1지역 1시간대 7구역 공급 체크
        MODULE1.cb_SetComplex1_time1(7) = EtcFuntion.String_Check(DataValue("cb_area1_8"), NullCheckList.checkBox) '복합 1지역 1시간대 8구역 공급 체크
        MODULE1.cb_SetComplex1_time1(8) = EtcFuntion.String_Check(DataValue("cb_area1_9"), NullCheckList.checkBox) '복합 1지역 1시간대 9구역 공급 체크
        MODULE1.cb_SetComplex1_time1(9) = EtcFuntion.String_Check(DataValue("cb_area1_10"), NullCheckList.checkBox) '복합 1지역 1시간대 10구역 공급 체크
        MODULE1.cb_SetComplex1_time1(10) = EtcFuntion.String_Check(DataValue("cb_area1_11"), NullCheckList.checkBox) '복합 1지역 1시간대 11구역 공급 체크
        MODULE1.cb_SetComplex1_time1(11) = EtcFuntion.String_Check(DataValue("cb_area1_12"), NullCheckList.checkBox) '복합 1지역 1시간대 12구역 공급 체크

        MODULE1.cb_SetComplex1_time2(0) = EtcFuntion.String_Check(DataValue("cb_area2_1"), NullCheckList.checkBox) '복합 1지역 2시간대 1구역 공급 체크
        MODULE1.cb_SetComplex1_time2(1) = EtcFuntion.String_Check(DataValue("cb_area2_2"), NullCheckList.checkBox) '복합 1지역 2시간대 2구역 공급 체크
        MODULE1.cb_SetComplex1_time2(2) = EtcFuntion.String_Check(DataValue("cb_area2_3"), NullCheckList.checkBox) '복합 1지역 2시간대 3구역 공급 체크
        MODULE1.cb_SetComplex1_time2(3) = EtcFuntion.String_Check(DataValue("cb_area2_4"), NullCheckList.checkBox) '복합 1지역 2시간대 4구역 공급 체크
        MODULE1.cb_SetComplex1_time2(4) = EtcFuntion.String_Check(DataValue("cb_area2_5"), NullCheckList.checkBox) '복합 1지역 2시간대 5구역 공급 체크
        MODULE1.cb_SetComplex1_time2(5) = EtcFuntion.String_Check(DataValue("cb_area2_6"), NullCheckList.checkBox) '복합 1지역 2시간대 6구역 공급 체크
        MODULE1.cb_SetComplex1_time2(6) = EtcFuntion.String_Check(DataValue("cb_area2_7"), NullCheckList.checkBox) '복합 1지역 2시간대 7구역 공급 체크
        MODULE1.cb_SetComplex1_time2(7) = EtcFuntion.String_Check(DataValue("cb_area2_8"), NullCheckList.checkBox) '복합 1지역 2시간대 8구역 공급 체크
        MODULE1.cb_SetComplex1_time2(8) = EtcFuntion.String_Check(DataValue("cb_area2_9"), NullCheckList.checkBox) '복합 1지역 2시간대 9구역 공급 체크
        MODULE1.cb_SetComplex1_time2(9) = EtcFuntion.String_Check(DataValue("cb_area2_10"), NullCheckList.checkBox) '복합 1지역 2시간대 10구역 공급 체크
        MODULE1.cb_SetComplex1_time2(10) = EtcFuntion.String_Check(DataValue("cb_area2_11"), NullCheckList.checkBox) '복합 1지역 2시간대 11구역 공급 체크
        MODULE1.cb_SetComplex1_time2(11) = EtcFuntion.String_Check(DataValue("cb_area2_12"), NullCheckList.checkBox) '복합 1지역 2시간대 12구역 공급 체크


        MODULE1.cb_SetComplex1_time3(0) = EtcFuntion.String_Check(DataValue("cb_area3_1"), NullCheckList.checkBox) '복합 1지역 3시간대 1구역 공급 체크
        MODULE1.cb_SetComplex1_time3(1) = EtcFuntion.String_Check(DataValue("cb_area3_2"), NullCheckList.checkBox) '복합 1지역 3시간대 2구역 공급 체크
        MODULE1.cb_SetComplex1_time3(2) = EtcFuntion.String_Check(DataValue("cb_area3_3"), NullCheckList.checkBox) '복합 1지역 3시간대 3구역 공급 체크
        MODULE1.cb_SetComplex1_time3(3) = EtcFuntion.String_Check(DataValue("cb_area3_4"), NullCheckList.checkBox) '복합 1지역 3시간대 4구역 공급 체크
        MODULE1.cb_SetComplex1_time3(4) = EtcFuntion.String_Check(DataValue("cb_area3_5"), NullCheckList.checkBox) '복합 1지역 3시간대 5구역 공급 체크
        MODULE1.cb_SetComplex1_time3(5) = EtcFuntion.String_Check(DataValue("cb_area3_6"), NullCheckList.checkBox) '복합 1지역 3시간대 6구역 공급 체크
        MODULE1.cb_SetComplex1_time3(6) = EtcFuntion.String_Check(DataValue("cb_area3_7"), NullCheckList.checkBox) '복합 1지역 3시간대 7구역 공급 체크
        MODULE1.cb_SetComplex1_time3(7) = EtcFuntion.String_Check(DataValue("cb_area3_8"), NullCheckList.checkBox) '복합 1지역 3시간대 8구역 공급 체크
        MODULE1.cb_SetComplex1_time3(8) = EtcFuntion.String_Check(DataValue("cb_area3_9"), NullCheckList.checkBox) '복합 1지역 3시간대 9구역 공급 체크
        MODULE1.cb_SetComplex1_time3(9) = EtcFuntion.String_Check(DataValue("cb_area3_10"), NullCheckList.checkBox) '복합 1지역 3시간대 10구역 공급 체크
        MODULE1.cb_SetComplex1_time3(10) = EtcFuntion.String_Check(DataValue("cb_area3_11"), NullCheckList.checkBox) '복합 1지역 3시간대 11구역 공급 체크
        MODULE1.cb_SetComplex1_time3(11) = EtcFuntion.String_Check(DataValue("cb_area3_12"), NullCheckList.checkBox) '복합 1지역 3시간대 12구역 공급 체크

        cb_SetComplex1_Sunrize = EtcFuntion.String_Check(DataValue("pb_SetComplex1_Sun_1"), NullCheckList.checkBox)
        cb_SetComplex1_Sunset = EtcFuntion.String_Check(DataValue("pb_SetComplex1_Sun_2"), NullCheckList.checkBox)
        cb_mix_start = EtcFuntion.String_Check(DataValue("cb_mix_start"), NullCheckList.checkBox)



    End Sub

    Private Sub SetComplex1_LocalLabelValueSetting()

        MODULE1.label_SetComplex1_Sun(0) = EtcFuntion.String_Check(DataValue("label_sunRiseTime"), NullCheckList.intValue) '일출 몇분후 시작
        MODULE1.label_SetComplex1_Sun(1) = EtcFuntion.String_Check(DataValue("label_sunSetTime"), NullCheckList.intValue) ' 일몰 몇분 전 종료

        MODULE1.label_SetComplex1_time1(0) = Convert.ToInt32(EtcFuntion.String_Check(DataValue("label_sTime1"), NullCheckList.text).ToString.Replace(":", "")) ' 1시간대 시작시간
        'MODULE1.label_SetComplex1_time1(1) = Convert.ToInt32(EtcFuntion.String_Check(DataValue("label_eTime1"), NullCheckList.text).ToString.Replace(":", "")) ' 1시간대 종료시간
        MODULE1.label_SetComplex1_time1(2) = EtcFuntion.String_Check(DataValue("label_solar1"), NullCheckList.intValue) ' 1시간대 누적일사량
        MODULE1.label_SetComplex1_time1(3) = EtcFuntion.String_Check(DataValue("label_wait_Min1"), NullCheckList.intValue) ' 1시간대 기본대기
        MODULE1.label_SetComplex1_time1(4) = EtcFuntion.String_Check(DataValue("label_maxMin1"), NullCheckList.intValue) ' 1시간대 강제공급
        MODULE1.label_SetComplex1_time1(5) = EtcFuntion.String_Check(DataValue("label_supply1"), NullCheckList.intValue) ' 1시간대 공급량 조절

        MODULE1.label_SetComplex1_time2(0) = Convert.ToInt32(EtcFuntion.String_Check(DataValue("label_sTime2"), NullCheckList.text).ToString.Replace(":", "")) ' 2시간대 시작시간
        'MODULE1.label_SetComplex1_time2(1) = Convert.ToInt32(EtcFuntion.String_Check(DataValue("label_eTime2"), NullCheckList.text).ToString.Replace(":", "")) ' 2시간대 종료시간
        MODULE1.label_SetComplex1_time2(2) = EtcFuntion.String_Check(DataValue("label_solar2"), NullCheckList.intValue) ' 2시간대 누적일사량
        MODULE1.label_SetComplex1_time2(3) = EtcFuntion.String_Check(DataValue("label_wait_Min2"), NullCheckList.intValue) ' 2시간대 기본대기
        MODULE1.label_SetComplex1_time2(4) = EtcFuntion.String_Check(DataValue("label_maxMin2"), NullCheckList.intValue) ' 2시간대 강제공급
        MODULE1.label_SetComplex1_time2(5) = EtcFuntion.String_Check(DataValue("label_supply2"), NullCheckList.intValue) ' 2시간대 공급량 조절

        MODULE1.label_SetComplex1_time3(0) = Convert.ToInt32(EtcFuntion.String_Check(DataValue("label_sTime3"), NullCheckList.text).ToString.Replace(":", "")) ' 3시간대 시작시간
        MODULE1.label_SetComplex1_time3(1) = Convert.ToInt32(EtcFuntion.String_Check(DataValue("label_eTime3"), NullCheckList.text).ToString.Replace(":", "")) ' 3시간대 종료시간
        MODULE1.label_SetComplex1_time3(2) = EtcFuntion.String_Check(DataValue("label_solar3"), NullCheckList.intValue) '3시간대 누적일사량
        MODULE1.label_SetComplex1_time3(3) = EtcFuntion.String_Check(DataValue("label_wait_Min3"), NullCheckList.intValue) ' 3시간대 기본대기
        MODULE1.label_SetComplex1_time3(4) = EtcFuntion.String_Check(DataValue("label_maxMin3"), NullCheckList.intValue) ' 3시간대 강제공급
        MODULE1.label_SetComplex1_time3(5) = EtcFuntion.String_Check(DataValue("label_supply3"), NullCheckList.intValue) ' 3시간대 공급량 조절

        radio_SetComplex1 = "0"
        'If EtcFuntion.String_Check(DataValue("radio_type"), NullCheckList.text) = "0" Then   '일사량
        '    radio_SetComplex1 = "0"
        'ElseIf EtcFuntion.String_Check(DataValue("radio_type"), NullCheckList.text) = "1" Then '증산량
        '    radio_SetComplex1 = "1"
        'Else
        '    radio_SetComplex1 = "0"
        'End If

    End Sub



    Function DataValue(ByVal key As String) As String

        If dataList.Length - 2 >= dataPointList(key) Then
            Return dataList(dataPointList(key))
        End If
        Return ""
    End Function
End Module
