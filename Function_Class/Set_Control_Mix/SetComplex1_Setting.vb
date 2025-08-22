Public Module SetComplex1_Setting
    Dim dataList As List(Of String) = New List(Of String)
    Dim _dataform As Set_Control_Mix
    Dim Data As String = ""


    Dim lengthCount As Integer = 0




    Sub dataSave(ByVal form As Set_Control_Mix)

        _dataform = form

        SetComplex1_LocalCheckBoxValueSetting()
        SetComplex1_LocalLabelValueSetting()

        dataList.Add(_dataform.cb_sunStandard.Checked.ToString)   ' 일출 일몰 적용
        dataList.Add(_dataform.label_sunRiseTime.Text)
        dataList.Add(_dataform.label_sunSetTime.Text)

        If _dataform.cb_sunStandard.Checked = True Then
            dataList.Add(DateTypeCheange(MODULE1.label_SetComplex1_time1(0)))
        Else
            dataList.Add(_dataform.label_sTime1.Text)
        End If



        'If _dataform.radio_Solar.Checked = True Then
        '    dataList.Add("0")
        'Else
        '    dataList.Add("1")
        'End If

        dataList.Add("0")

        dataList.Add(_dataform.cb_MaxWait1.Checked.ToString)
        dataList.Add(_dataform.label_wait_Min1.Text)
        dataList.Add(_dataform.label_solar1.Text)
        dataList.Add(_dataform.label_maxMin1.Text)

        dataList.Add(_dataform.label_supply1.Text)
        dataList.Add(_dataform.cb_supply1.Checked.ToString)

        dataList.Add(_dataform.cb_area1_1.Checked.ToString)
        dataList.Add(_dataform.cb_area1_2.Checked.ToString)
        dataList.Add(_dataform.cb_area1_3.Checked.ToString)
        dataList.Add(_dataform.cb_area1_4.Checked.ToString)
        dataList.Add(_dataform.cb_area1_5.Checked.ToString)
        dataList.Add(_dataform.cb_area1_6.Checked.ToString)
        dataList.Add(_dataform.cb_area1_7.Checked.ToString)
        dataList.Add(_dataform.cb_area1_8.Checked.ToString)
        dataList.Add(_dataform.cb_area1_9.Checked.ToString)
        dataList.Add(_dataform.cb_area1_10.Checked.ToString)
        dataList.Add(_dataform.cb_area1_11.Checked.ToString)
        dataList.Add(_dataform.cb_area1_12.Checked.ToString)

        ' 2지역

        dataList.Add(_dataform.label_sTime2.Text)
        dataList.Add("a") ' 나중에 지워야함
        dataList.Add(_dataform.cb_MaxWait2.Checked.ToString)
        dataList.Add(_dataform.label_wait_Min2.Text)
        dataList.Add(_dataform.label_solar2.Text)
        dataList.Add(_dataform.label_maxMin2.Text)

        dataList.Add(_dataform.label_supply2.Text)
        dataList.Add(_dataform.cb_supply2.Checked.ToString)

        dataList.Add(_dataform.cb_area2_1.Checked.ToString)
        dataList.Add(_dataform.cb_area2_2.Checked.ToString)
        dataList.Add(_dataform.cb_area2_3.Checked.ToString)
        dataList.Add(_dataform.cb_area2_4.Checked.ToString)
        dataList.Add(_dataform.cb_area2_5.Checked.ToString)
        dataList.Add(_dataform.cb_area2_6.Checked.ToString)
        dataList.Add(_dataform.cb_area2_7.Checked.ToString)
        dataList.Add(_dataform.cb_area2_8.Checked.ToString)
        dataList.Add(_dataform.cb_area2_9.Checked.ToString)
        dataList.Add(_dataform.cb_area2_10.Checked.ToString)
        dataList.Add(_dataform.cb_area2_11.Checked.ToString)
        dataList.Add(_dataform.cb_area2_12.Checked.ToString)


        '3 지역

        dataList.Add(_dataform.label_sTime3.Text)

        If _dataform.cb_sunStandard.Checked = True Then
            dataList.Add(DateTypeCheange(MODULE1.label_SetComplex1_time3(1)))
        Else
            dataList.Add(_dataform.label_eTime3.Text)
        End If

        dataList.Add(_dataform.cb_MaxWait3.Checked.ToString)
        dataList.Add(_dataform.label_wait_Min3.Text)
        dataList.Add(_dataform.label_solar3.Text)
        dataList.Add(_dataform.label_maxMin3.Text)

        dataList.Add(_dataform.label_supply3.Text)
        dataList.Add(_dataform.cb_supply3.Checked.ToString)

        dataList.Add(_dataform.cb_area3_1.Checked.ToString)
        dataList.Add(_dataform.cb_area3_2.Checked.ToString)
        dataList.Add(_dataform.cb_area3_3.Checked.ToString)
        dataList.Add(_dataform.cb_area3_4.Checked.ToString)
        dataList.Add(_dataform.cb_area3_5.Checked.ToString)
        dataList.Add(_dataform.cb_area3_6.Checked.ToString)
        dataList.Add(_dataform.cb_area3_7.Checked.ToString)
        dataList.Add(_dataform.cb_area3_8.Checked.ToString)
        dataList.Add(_dataform.cb_area3_9.Checked.ToString)
        dataList.Add(_dataform.cb_area3_10.Checked.ToString)
        dataList.Add(_dataform.cb_area3_11.Checked.ToString)
        dataList.Add(_dataform.cb_area3_12.Checked.ToString)

        dataList.Add(cb_SetComplex1_Sunrize_L.ToString)
        dataList.Add(cb_SetComplex1_Sunset_L.ToString)
        dataList.Add(_dataform.cb_mix_startSupply.Checked.ToString)


        Funtion_FileIO.File_Save(Main, "SetComplex1.ini", dataList)

        dataList.Clear()

    End Sub

    Private Sub SetComplex1_LocalCheckBoxValueSetting()

        '복합제어 1지역
        MODULE1.cb_SetComplex1_Sun = cb_SetComplex1_Sun_Local  '복합 1지역 일출 일몰 적용

        MODULE1.cb_SetComplex1_1(0) = cb_SetComplex1_1_Local(0)  ' 복합 1지역 1시간대 강제공급 체크
        MODULE1.cb_SetComplex1_1(1) = cb_SetComplex1_1_Local(1) ' 복합 1지역 1시간대 공급량 조절 적용 체크


        MODULE1.cb_SetComplex1_2(1) = cb_SetComplex1_2_Local(0) ' 복합 1지역 2시간대 강제공급 체크
        MODULE1.cb_SetComplex1_2(2) = cb_SetComplex1_2_Local(1) ' 복합 1지역 2시간대 공급량 조절 적용 체크


        MODULE1.cb_SetComplex1_3(1) = cb_SetComplex1_3_Local(0) ' 복합 1지역 3시간대 강제공급 체크
        MODULE1.cb_SetComplex1_3(2) = cb_SetComplex1_3_Local(1) ' 복합 1지역 3시간대 공급량 조절 적용 체크

        MODULE1.cb_SetComplex1_time1(0) = _dataform.cb_area1_1.Checked '복합 1지역 1시간대 1구역 공급 체크
        MODULE1.cb_SetComplex1_time1(1) = _dataform.cb_area1_2.Checked '복합 1지역 1시간대 2구역 공급 체크
        MODULE1.cb_SetComplex1_time1(2) = _dataform.cb_area1_3.Checked '복합 1지역 1시간대 3구역 공급 체크
        MODULE1.cb_SetComplex1_time1(3) = _dataform.cb_area1_4.Checked '복합 1지역 1시간대 4구역 공급 체크
        MODULE1.cb_SetComplex1_time1(4) = _dataform.cb_area1_5.Checked '복합 1지역 1시간대 5구역 공급 체크
        MODULE1.cb_SetComplex1_time1(5) = _dataform.cb_area1_6.Checked '복합 1지역 1시간대 6구역 공급 체크
        MODULE1.cb_SetComplex1_time1(6) = _dataform.cb_area1_7.Checked '복합 1지역 1시간대 7구역 공급 체크
        MODULE1.cb_SetComplex1_time1(7) = _dataform.cb_area1_8.Checked '복합 1지역 1시간대 8구역 공급 체크
        MODULE1.cb_SetComplex1_time1(8) = _dataform.cb_area1_9.Checked '복합 1지역 1시간대 9구역 공급 체크
        MODULE1.cb_SetComplex1_time1(9) = _dataform.cb_area1_10.Checked '복합 1지역 1시간대 10구역 공급 체크
        MODULE1.cb_SetComplex1_time1(10) = _dataform.cb_area1_11.Checked '복합 1지역 1시간대 11구역 공급 체크
        MODULE1.cb_SetComplex1_time1(11) = _dataform.cb_area1_12.Checked '복합 1지역 1시간대 12구역 공급 체크

        MODULE1.cb_SetComplex1_time2(0) = _dataform.cb_area2_1.Checked '복합 1지역 2시간대 1구역 공급 체크
        MODULE1.cb_SetComplex1_time2(1) = _dataform.cb_area2_2.Checked '복합 1지역 2시간대 2구역 공급 체크
        MODULE1.cb_SetComplex1_time2(2) = _dataform.cb_area2_3.Checked '복합 1지역 2시간대 3구역 공급 체크
        MODULE1.cb_SetComplex1_time2(3) = _dataform.cb_area2_4.Checked '복합 1지역 2시간대 4구역 공급 체크
        MODULE1.cb_SetComplex1_time2(4) = _dataform.cb_area2_5.Checked '복합 1지역 2시간대 5구역 공급 체크
        MODULE1.cb_SetComplex1_time2(5) = _dataform.cb_area2_6.Checked '복합 1지역 2시간대 6구역 공급 체크
        MODULE1.cb_SetComplex1_time2(6) = _dataform.cb_area2_7.Checked '복합 1지역 2시간대 7구역 공급 체크
        MODULE1.cb_SetComplex1_time2(7) = _dataform.cb_area2_8.Checked '복합 1지역 2시간대 8구역 공급 체크
        MODULE1.cb_SetComplex1_time2(8) = _dataform.cb_area2_9.Checked '복합 1지역 2시간대 9구역 공급 체크
        MODULE1.cb_SetComplex1_time2(9) = _dataform.cb_area2_10.Checked '복합 1지역 2시간대 10구역 공급 체크
        MODULE1.cb_SetComplex1_time2(10) = _dataform.cb_area2_11.Checked '복합 1지역 2시간대 11구역 공급 체크
        MODULE1.cb_SetComplex1_time2(11) = _dataform.cb_area2_12.Checked '복합 1지역 2시간대 12구역 공급 체크


        MODULE1.cb_SetComplex1_time3(0) = _dataform.cb_area3_1.Checked '복합 1지역 3시간대 1구역 공급 체크
        MODULE1.cb_SetComplex1_time3(1) = _dataform.cb_area3_2.Checked '복합 1지역 3시간대 2구역 공급 체크
        MODULE1.cb_SetComplex1_time3(2) = _dataform.cb_area3_3.Checked '복합 1지역 3시간대 3구역 공급 체크
        MODULE1.cb_SetComplex1_time3(3) = _dataform.cb_area3_4.Checked '복합 1지역 3시간대 4구역 공급 체크
        MODULE1.cb_SetComplex1_time3(4) = _dataform.cb_area3_5.Checked '복합 1지역 3시간대 5구역 공급 체크
        MODULE1.cb_SetComplex1_time3(5) = _dataform.cb_area3_6.Checked '복합 1지역 3시간대 6구역 공급 체크
        MODULE1.cb_SetComplex1_time3(6) = _dataform.cb_area3_7.Checked '복합 1지역 3시간대 7구역 공급 체크
        MODULE1.cb_SetComplex1_time3(7) = _dataform.cb_area3_8.Checked '복합 1지역 3시간대 8구역 공급 체크
        MODULE1.cb_SetComplex1_time3(8) = _dataform.cb_area3_9.Checked '복합 1지역 3시간대 9구역 공급 체크
        MODULE1.cb_SetComplex1_time3(9) = _dataform.cb_area3_10.Checked '복합 1지역 3시간대 10구역 공급 체크
        MODULE1.cb_SetComplex1_time3(10) = _dataform.cb_area3_11.Checked '복합 1지역 3시간대 11구역 공급 체크
        MODULE1.cb_SetComplex1_time3(11) = _dataform.cb_area3_12.Checked '복합 1지역 3시간대 12구역 공급 체크

        cb_SetComplex1_Sunrize = cb_SetComplex1_Sunrize_L
        cb_SetComplex1_Sunset = cb_SetComplex1_Sunset_L
        MODULE1.cb_mix_start = _dataform.cb_mix_startSupply.Checked

    End Sub

    Private Sub SetComplex1_LocalLabelValueSetting()

        MODULE1.label_SetComplex1_Sun(0) = Convert.ToInt32(_dataform.label_sunRiseTime.Text) '일출 몇분후 시작
        MODULE1.label_SetComplex1_Sun(1) = Convert.ToInt32(_dataform.label_sunSetTime.Text) ' 일몰 몇분 전 종료


        If _dataform.cb_sunStandard.Checked = True Then
            MODULE1.label_SetComplex1_time1(0) = MODULE1.label_SetComplex1_time1(0)
        Else

            MODULE1.label_SetComplex1_time1(0) = Convert.ToInt32(_dataform.label_sTime1.Text.Replace(":", "")) ' 1시간대 시작시간
        End If

        '  MODULE1.label_SetComplex1_time1(1) = Convert.ToInt32(_dataform.label_eTime1.Text.Replace(":", "")) ' 1시간대 종료시간
        MODULE1.label_SetComplex1_time1(2) = Convert.ToInt32(_dataform.label_solar1.Text) ' 1시간대 누적일사량
        MODULE1.label_SetComplex1_time1(3) = Convert.ToInt32(_dataform.label_wait_Min1.Text) ' 1시간대 기본대기
        MODULE1.label_SetComplex1_time1(4) = Convert.ToInt32(_dataform.label_maxMin1.Text) ' 1시간대 강제공급
        MODULE1.label_SetComplex1_time1(5) = Convert.ToInt32(_dataform.label_supply1.Text) ' 1시간대 공급량 조절

        MODULE1.label_SetComplex1_time2(0) = Convert.ToInt32(_dataform.label_sTime2.Text.Replace(":", "")) ' 2시간대 시작시간
        ' MODULE1.label_SetComplex1_time2(1) = Convert.ToInt32(_dataform.label_eTime2.Text.Replace(":", "")) ' 2시간대 종료시간
        MODULE1.label_SetComplex1_time2(2) = Convert.ToInt32(_dataform.label_solar2.Text) ' 2시간대 누적일사량
        MODULE1.label_SetComplex1_time2(3) = Convert.ToInt32(_dataform.label_wait_Min2.Text) ' 2시간대 기본대기
        MODULE1.label_SetComplex1_time2(4) = Convert.ToInt32(_dataform.label_maxMin2.Text) ' 2시간대 강제공급
        MODULE1.label_SetComplex1_time2(5) = Convert.ToInt32(_dataform.label_supply2.Text) ' 2시간대 공급량 조절

        MODULE1.label_SetComplex1_time3(0) = Convert.ToInt32(_dataform.label_sTime3.Text.Replace(":", "")) ' 3시간대 시작시간
        If _dataform.cb_sunStandard.Checked = True Then
            MODULE1.label_SetComplex1_time3(1) = MODULE1.label_SetComplex1_time3(1)
        Else
            MODULE1.label_SetComplex1_time3(1) = Convert.ToInt32(_dataform.label_eTime3.Text.Replace(":", "")) ' 3시간대 종료시간
        End If

        MODULE1.label_SetComplex1_time3(2) = Convert.ToInt32(_dataform.label_solar3.Text) ' 3시간대 누적일사량
        MODULE1.label_SetComplex1_time3(3) = Convert.ToInt32(_dataform.label_wait_Min3.Text) ' 3시간대 기본대기
        MODULE1.label_SetComplex1_time3(4) = Convert.ToInt32(_dataform.label_maxMin3.Text) ' 3시간대 강제공급
        MODULE1.label_SetComplex1_time3(5) = Convert.ToInt32(_dataform.label_supply3.Text) ' 3시간대 공급량 조절



    End Sub


End Module
