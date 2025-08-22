Imports DataComm
Imports System.Net
Imports System.Text


Module WM_A_Event


    Dim dataPointList As Dictionary(Of String, Integer) = New Dictionary(Of String, Integer)
    Dim dataList() As String
    Dim _dataform As Set_Control_Mix


    Sub DataLoad(ByVal form As Set_Control_Mix, ByVal data() As String)
        Try
            M1DataLoad(form, data)
            M3DataLoad(form, data)
            Viewer_SendToServer2("#SR" + "," + deviceIp + "," + "X" + my_id & "," + "#RO" + "," + "#WM1" + "," + "1" + "," + "$")

        Catch ex As Exception
            Viewer_SendToServer2("#SR" + "," + deviceIp + "," + "X" + my_id & "," + "#RO" + "," + "#WM1" + "," + "2" + "," + "$")
        End Try

  



    End Sub


    Sub M1DataLoad(ByVal form As Set_Control_Mix, ByVal data() As String)


        _dataform = form
        dataList = data


        Try

            SetComplex1_LocalCheckBoxValueSetting()

            SetComplex1_LocalLabelValueSetting()


            _dataform.cb_sunStandard.Checked = Convert.ToBoolean(intChange(dataList(4)))  '일출,일몰
            _dataform.label_sunRiseTime.Enabled = _dataform.cb_sunStandard.Checked
            _dataform.label_sunSetTime.Enabled = _dataform.cb_sunStandard.Checked
            _dataform.cb_sunrize_S.Enabled = _dataform.cb_sunStandard.Checked
            _dataform.cb_sunset_S.Enabled = _dataform.cb_sunStandard.Checked
            _dataform.label_sunRiseTime.Text = EtcFuntion.String_Check(dataList(5), NullCheckList.intValue)    '1그룹 수
            _dataform.label_sunSetTime.Text = EtcFuntion.String_Check(dataList(6), NullCheckList.intValue)    '2그룹 수
            _dataform.label_sTime1.Text = dataList(7)
            _dataform.label_sTime2.Text = dataList(8)
            _dataform.label_sTime3.Text = dataList(9)
            _dataform.label_eTime3.Text = dataList(10)

            _dataform.label_solar1.Text = dataList(11)
            _dataform.label_wait_Min1.Text = dataList(12)
            _dataform.label_maxMin1.Text = dataList(13)
            _dataform.cb_MaxWait1.Checked = Convert.ToBoolean(intChange(dataList(14)))
            _dataform.label_supply1.Text = dataList(15)
            _dataform.cb_supply1.Checked = Convert.ToBoolean(intChange(dataList(16)))


            _dataform.label_solar2.Text = dataList(17)
            _dataform.label_wait_Min2.Text = dataList(18)
            _dataform.label_maxMin2.Text = dataList(19)
            _dataform.cb_MaxWait2.Checked = Convert.ToBoolean(intChange(dataList(20)))
            _dataform.label_supply2.Text = dataList(21)
            _dataform.cb_supply2.Checked = Convert.ToBoolean(intChange(dataList(22)))

            _dataform.label_solar3.Text = dataList(23)
            _dataform.label_wait_Min3.Text = dataList(24)
            _dataform.label_maxMin3.Text = dataList(25)
            _dataform.cb_MaxWait3.Checked = Convert.ToBoolean(intChange(dataList(26)))
            _dataform.label_supply3.Text = dataList(27)
            _dataform.cb_supply3.Checked = Convert.ToBoolean(intChange(dataList(28)))



            _dataform.cb_area1_1.Checked = Convert.ToBoolean(intChange(dataList(29))) '
            _dataform.cb_area1_2.Checked = Convert.ToBoolean(intChange(dataList(30))) '
            _dataform.cb_area1_3.Checked = Convert.ToBoolean(intChange(dataList(31))) '
            _dataform.cb_area1_4.Checked = Convert.ToBoolean(intChange(dataList(32))) '
            _dataform.cb_area1_5.Checked = Convert.ToBoolean(intChange(dataList(33))) '
            _dataform.cb_area1_6.Checked = Convert.ToBoolean(intChange(dataList(34))) '
            _dataform.cb_area1_7.Checked = Convert.ToBoolean(intChange(dataList(35))) '
            _dataform.cb_area1_8.Checked = Convert.ToBoolean(intChange(dataList(36))) '
            _dataform.cb_area1_9.Checked = Convert.ToBoolean(intChange(dataList(37))) '
            _dataform.cb_area1_10.Checked = Convert.ToBoolean(intChange(dataList(38)))
            _dataform.cb_area1_11.Checked = Convert.ToBoolean(intChange(dataList(39)))
            _dataform.cb_area1_12.Checked = Convert.ToBoolean(intChange(dataList(40)))

            _dataform.cb_area2_1.Checked = Convert.ToBoolean(intChange(dataList(41))) ''
            _dataform.cb_area2_2.Checked = Convert.ToBoolean(intChange(dataList(42))) ''
            _dataform.cb_area2_3.Checked = Convert.ToBoolean(intChange(dataList(43))) ''
            _dataform.cb_area2_4.Checked = Convert.ToBoolean(intChange(dataList(44))) ''
            _dataform.cb_area2_5.Checked = Convert.ToBoolean(intChange(dataList(45))) ''
            _dataform.cb_area2_6.Checked = Convert.ToBoolean(intChange(dataList(46))) ''
            _dataform.cb_area2_7.Checked = Convert.ToBoolean(intChange(dataList(47))) ''
            _dataform.cb_area2_8.Checked = Convert.ToBoolean(intChange(dataList(48))) ''
            _dataform.cb_area2_9.Checked = Convert.ToBoolean(intChange(dataList(49))) ''
            _dataform.cb_area2_10.Checked = Convert.ToBoolean(intChange(dataList(50)))
            _dataform.cb_area2_11.Checked = Convert.ToBoolean(intChange(dataList(51)))
            _dataform.cb_area2_12.Checked = Convert.ToBoolean(intChange(dataList(52)))


            _dataform.cb_area3_1.Checked = Convert.ToBoolean(intChange(dataList(53))) ''
            _dataform.cb_area3_2.Checked = Convert.ToBoolean(intChange(dataList(54))) ''
            _dataform.cb_area3_3.Checked = Convert.ToBoolean(intChange(dataList(55))) ''
            _dataform.cb_area3_4.Checked = Convert.ToBoolean(intChange(dataList(56))) ''
            _dataform.cb_area3_5.Checked = Convert.ToBoolean(intChange(dataList(57))) ''
            _dataform.cb_area3_6.Checked = Convert.ToBoolean(intChange(dataList(58))) ''
            _dataform.cb_area3_7.Checked = Convert.ToBoolean(intChange(dataList(59))) ''
            _dataform.cb_area3_8.Checked = Convert.ToBoolean(intChange(dataList(60))) ''
            _dataform.cb_area3_9.Checked = Convert.ToBoolean(intChange(dataList(61))) ''
            _dataform.cb_area3_10.Checked = Convert.ToBoolean(intChange(dataList(62)))
            _dataform.cb_area3_11.Checked = Convert.ToBoolean(intChange(dataList(63)))
            _dataform.cb_area3_12.Checked = Convert.ToBoolean(intChange(dataList(64)))

            _dataform.cb_sunrize_S.Checked = Convert.ToBoolean(intChange(dataList(65)))
            _dataform.cb_sunset_S.Checked = Convert.ToBoolean(intChange(dataList(66)))
            _dataform.cb_mix_startSupply.Checked = Convert.ToBoolean(intChange(dataList(67)))


            cb_SetComplex1_Sun_Local = Convert.ToBoolean(intChange(dataList(4)))  '일출,일몰
            label_SetComplex1_Sun_Local(0) = EtcFuntion.String_Check(dataList(5), NullCheckList.intValue)    '1그룹 수
            label_SetComplex1_Sun_Local(1) = EtcFuntion.String_Check(dataList(6), NullCheckList.intValue)    '2그룹 수
            label_SetComplex1_time1_Local(0) = dataList(7)
            label_SetComplex1_time2_Local(0) = dataList(8)
            label_SetComplex1_time3_Local(0) = dataList(9)
            label_SetComplex1_time2_Local(1) = dataList(10)

            label_SetComplex1_time1_Local(2) = dataList(11)
            label_SetComplex1_time1_Local(3) = dataList(12)
            label_SetComplex1_time1_Local(4) = dataList(13)
            cb_SetComplex1_1_Local(0) = Convert.ToBoolean(intChange(dataList(14)))
            label_SetComplex1_time1_Local(5) = dataList(15)
            cb_SetComplex1_1_Local(1) = Convert.ToBoolean(intChange(dataList(16)))


            label_SetComplex1_time2_Local(2) = dataList(17)
            label_SetComplex1_time2_Local(3) = dataList(18)
            label_SetComplex1_time2_Local(4) = dataList(19)
            cb_SetComplex1_2_Local(0) = Convert.ToBoolean(intChange(dataList(20)))
            label_SetComplex1_time2_Local(5) = dataList(21)
            cb_SetComplex1_2_Local(1) = Convert.ToBoolean(intChange(dataList(22)))

            label_SetComplex1_time3_Local(2) = dataList(23)
            label_SetComplex1_time3_Local(3) = dataList(24)
            label_SetComplex1_time3_Local(4) = dataList(25)
            cb_SetComplex1_3_Local(0) = Convert.ToBoolean(intChange(dataList(26)))
            label_SetComplex1_time3_Local(5) = dataList(27)
            cb_SetComplex1_3_Local(1) = Convert.ToBoolean(intChange(dataList(28)))



            cb_SetComplex1_time1_Local(0) = Convert.ToBoolean(intChange(dataList(29))) '
            cb_SetComplex1_time1_Local(1) = Convert.ToBoolean(intChange(dataList(30))) '
            cb_SetComplex1_time1_Local(2) = Convert.ToBoolean(intChange(dataList(31))) '
            cb_SetComplex1_time1_Local(3) = Convert.ToBoolean(intChange(dataList(32))) '
            cb_SetComplex1_time1_Local(4) = Convert.ToBoolean(intChange(dataList(33))) '
            cb_SetComplex1_time1_Local(5) = Convert.ToBoolean(intChange(dataList(34))) '
            cb_SetComplex1_time1_Local(6) = Convert.ToBoolean(intChange(dataList(35))) '
            cb_SetComplex1_time1_Local(7) = Convert.ToBoolean(intChange(dataList(36))) '
            cb_SetComplex1_time1_Local(8) = Convert.ToBoolean(intChange(dataList(37))) '
            cb_SetComplex1_time1_Local(9) = Convert.ToBoolean(intChange(dataList(38)))
            cb_SetComplex1_time1_Local(10) = Convert.ToBoolean(intChange(dataList(39)))
            cb_SetComplex1_time1_Local(11) = Convert.ToBoolean(intChange(dataList(40)))

            cb_SetComplex1_time2_Local(0) = Convert.ToBoolean(intChange(dataList(41))) ''
            cb_SetComplex1_time2_Local(1) = Convert.ToBoolean(intChange(dataList(42))) ''
            cb_SetComplex1_time2_Local(2) = Convert.ToBoolean(intChange(dataList(43))) ''
            cb_SetComplex1_time2_Local(3) = Convert.ToBoolean(intChange(dataList(44))) ''
            cb_SetComplex1_time2_Local(4) = Convert.ToBoolean(intChange(dataList(45))) ''
            cb_SetComplex1_time2_Local(5) = Convert.ToBoolean(intChange(dataList(46))) ''
            cb_SetComplex1_time2_Local(6) = Convert.ToBoolean(intChange(dataList(47))) ''
            cb_SetComplex1_time2_Local(7) = Convert.ToBoolean(intChange(dataList(48))) ''
            cb_SetComplex1_time2_Local(8) = Convert.ToBoolean(intChange(dataList(49))) ''
            cb_SetComplex1_time2_Local(9) = Convert.ToBoolean(intChange(dataList(50)))
            cb_SetComplex1_time2_Local(10) = Convert.ToBoolean(intChange(dataList(51)))
            cb_SetComplex1_time2_Local(11) = Convert.ToBoolean(intChange(dataList(52)))


            cb_SetComplex1_time3_Local(0) = Convert.ToBoolean(intChange(dataList(53))) ''
            cb_SetComplex1_time3_Local(1) = Convert.ToBoolean(intChange(dataList(54))) ''
            cb_SetComplex1_time3_Local(2) = Convert.ToBoolean(intChange(dataList(55))) ''
            cb_SetComplex1_time3_Local(3) = Convert.ToBoolean(intChange(dataList(56))) ''
            cb_SetComplex1_time3_Local(4) = Convert.ToBoolean(intChange(dataList(57))) ''
            cb_SetComplex1_time3_Local(5) = Convert.ToBoolean(intChange(dataList(58))) ''
            cb_SetComplex1_time3_Local(6) = Convert.ToBoolean(intChange(dataList(59))) ''
            cb_SetComplex1_time3_Local(7) = Convert.ToBoolean(intChange(dataList(60))) ''
            cb_SetComplex1_time3_Local(8) = Convert.ToBoolean(intChange(dataList(61))) ''
            cb_SetComplex1_time3_Local(9) = Convert.ToBoolean(intChange(dataList(62)))
            cb_SetComplex1_time3_Local(10) = Convert.ToBoolean(intChange(dataList(63)))
            cb_SetComplex1_time3_Local(11) = Convert.ToBoolean(intChange(dataList(64)))

            cb_SetComplex1_Sunrize_L = Convert.ToBoolean(intChange(dataList(65)))
            cb_SetComplex1_Sunset_L = Convert.ToBoolean(intChange(dataList(66)))
            cb_mix_start_Local = Convert.ToBoolean(intChange(dataList(67)))


            If _dataform.cb_MaxWait1.Checked = True Then
                CommonFuntion.FontChange(_dataform.label_maxMin1, Color.WhiteSmoke, True)
            Else
                CommonFuntion.FontChange(_dataform.label_maxMin1, Color.Gray, False)
            End If

            If _dataform.cb_supply1.Checked = True Then
                CommonFuntion.FontChange(_dataform.label_supply1, Color.GreenYellow, True)
            Else
                CommonFuntion.FontChange(_dataform.label_supply1, Color.Gray, False)
            End If

            If _dataform.cb_MaxWait2.Checked = True Then
                CommonFuntion.FontChange(_dataform.label_maxMin2, Color.WhiteSmoke, True)
            Else
                CommonFuntion.FontChange(_dataform.label_maxMin2, Color.Gray, False)
            End If

            If _dataform.cb_supply2.Checked = True Then
                CommonFuntion.FontChange(_dataform.label_supply2, Color.GreenYellow, True)
            Else
                CommonFuntion.FontChange(_dataform.label_supply2, Color.Gray, False)
            End If

            If _dataform.cb_MaxWait3.Checked = True Then
                CommonFuntion.FontChange(_dataform.label_maxMin3, Color.WhiteSmoke, True)
            Else
                CommonFuntion.FontChange(_dataform.label_maxMin3, Color.Gray, False)
            End If

            If _dataform.cb_supply3.Checked = True Then
                CommonFuntion.FontChange(_dataform.label_supply3, Color.GreenYellow, True)
            Else
                CommonFuntion.FontChange(_dataform.label_supply3, Color.Gray, False)
            End If


            If _dataform.cb_sunStandard.Checked = True Then
                _dataform.Area1_SunRise_ApplySetting(cb_SetComplex1_Sunrize_L, cb_SetComplex1_Sunset_L)
            Else
                _dataform.Area1_SunRisw_ApplyClear(0)
            End If

            _dataform.rd_A.Checked = True




            _dataform.innerForm_SetComplex1.BackImage = My.Resources.img_SetComplex1
            SetComplex1_Setting.dataSave(Global_value.Set_Control_Mix_Form)
            Mix_CheckBoxSetting(True, Global_value.Set_Control_Mix_Form)
        Catch ex As Exception
            loadError = loadError & ",m1"
        End Try

    End Sub

    Sub M3DataLoad(ByVal form As Set_Control_Mix, ByVal data() As String)

        _dataform = form
        dataList = data


        Try
            _dataform.cb_solarCheck_C.Checked = Convert.ToBoolean(intChange(dataList(68)))
            _dataform.label_WindPower_C.Text = EtcFuntion.String_Check(dataList(69), NullCheckList.intValue)
            _dataform.label_solar_time_C.Text = EtcFuntion.String_Check(dataList(70), NullCheckList.intValue)
            _dataform.label_EC_C.Text = EtcFuntion.String_Check(dataList(71), NullCheckList.doubleValue)

            _dataform.cb_solarCheck_S.Checked = Convert.ToBoolean(intChange(dataList(72)))
            _dataform.label_WindPower_S.Text = EtcFuntion.String_Check(dataList(73), NullCheckList.intValue)
            _dataform.label_solar_time_S.Text = EtcFuntion.String_Check(dataList(74), NullCheckList.intValue)
            _dataform.label_EC_S.Text = EtcFuntion.String_Check(dataList(75), NullCheckList.doubleValue)
            _dataform.cb_WatherBase_ECSetting.Checked = Convert.ToBoolean(intChange(dataList(76)))
            _dataform.label_WatherBase_ECSetting_Value_1.Text = EtcFuntion.String_Check(dataList(77), NullCheckList.doubleValue)
            _dataform.label_WatherBase_ECSetting_Value_2.Text = EtcFuntion.String_Check(dataList(78), NullCheckList.doubleValue)
            _dataform.label_WatherBase_EC_Value_1.Text = EtcFuntion.String_Check(dataList(79), NullCheckList.doubleValue)
            _dataform.label_WatherBase_Supply_Value_1.Text = EtcFuntion.String_Check(dataList(80), NullCheckList.intValue)
            _dataform.label_WatherBase_EC_Value_2.Text = EtcFuntion.String_Check(dataList(81), NullCheckList.doubleValue)
            _dataform.label_WatherBase_Supply_Value_2.Text = EtcFuntion.String_Check(dataList(82), NullCheckList.intValue)
            _dataform.cb_badge_low.Checked = Convert.ToBoolean(intChange(dataList(83)))
            _dataform.label_badge_Start_time_A.Text = dataList(84)
            _dataform.label_badge_End_time_A.Text = dataList(85)
            _dataform.label_badge_Base_Amount_A.Text = EtcFuntion.String_Check(dataList(86), NullCheckList.intValue)
            _dataform.cb_badge_high.Checked = Convert.ToBoolean(intChange(dataList(87)))
            _dataform.label_badge_Base_Amount_C.Text = EtcFuntion.String_Check(dataList(88), NullCheckList.intValue)
            _dataform.label_Suppluy_scale_D_C.Text = EtcFuntion.String_Check(dataList(89), NullCheckList.intValue)


            _dataform.cb_badge_Temperature.Checked = Convert.ToBoolean(intChange(dataList(90)))
            _dataform.label_badge_Temperature_Min.Text = EtcFuntion.String_Check(dataList(91), NullCheckList.intValue)
            _dataform.label_badge_Temperature_MAX.Text = EtcFuntion.String_Check(dataList(92), NullCheckList.intValue)
            _dataform.label_Supply_scale_T_C_Min.Text = EtcFuntion.String_Check(dataList(93), NullCheckList.intValue)
            _dataform.label_Supply_scale_T_C_MAX.Text = EtcFuntion.String_Check(dataList(94), NullCheckList.intValue)
            _dataform.cb_1Day_MAX_Supply.Checked = Convert.ToBoolean(intChange(dataList(95)))
            _dataform.label_1Day_MAX_Supply.Text = EtcFuntion.String_Check(dataList(96), NullCheckList.intValue)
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
        Catch ex As Exception
            loadError = loadError & ",m3"
        End Try
    End Sub



    Private Sub SetComplex1_LocalCheckBoxValueSetting()

        '복합제어 1지역
        MODULE1.cb_SetComplex1_Sun = Convert.ToBoolean(intChange(dataList(4))) '복합 1지역 일출 일몰 적용

        MODULE1.cb_SetComplex1_1(0) = Convert.ToBoolean(intChange(dataList(14))) ' 복합 1지역 1시간대 강제공급 체크
        MODULE1.cb_SetComplex1_1(1) = Convert.ToBoolean(intChange(dataList(16))) ' 복합 1지역 1시간대 공급량 조절 적용 체크


        MODULE1.cb_SetComplex1_2(1) = Convert.ToBoolean(intChange(dataList(20))) ' 복합 1지역 2시간대 강제공급 체크
        MODULE1.cb_SetComplex1_2(2) = Convert.ToBoolean(intChange(dataList(22))) ' 복합 1지역 2시간대 공급량 조절 적용 체크


        MODULE1.cb_SetComplex1_3(1) = Convert.ToBoolean(intChange(dataList(26))) ' 복합 1지역 3시간대 강제공급 체크
        MODULE1.cb_SetComplex1_3(2) = Convert.ToBoolean(intChange(dataList(28))) ' 복합 1지역 3시간대 공급량 조절 적용 체크

        MODULE1.cb_SetComplex1_time1(0) = Convert.ToBoolean(intChange(dataList(29))) '복합 1지역 1시간대 1구역 공급 체크
        MODULE1.cb_SetComplex1_time1(1) = Convert.ToBoolean(intChange(dataList(30))) ' 복합 1지역 1시간대 2구역 공급 체크
        MODULE1.cb_SetComplex1_time1(2) = Convert.ToBoolean(intChange(dataList(31))) '복합 1지역 1시간대 3구역 공급 체크
        MODULE1.cb_SetComplex1_time1(3) = Convert.ToBoolean(intChange(dataList(32))) '복합 1지역 1시간대 4구역 공급 체크
        MODULE1.cb_SetComplex1_time1(4) = Convert.ToBoolean(intChange(dataList(33))) '복합 1지역 1시간대 5구역 공급 체크
        MODULE1.cb_SetComplex1_time1(5) = Convert.ToBoolean(intChange(dataList(34))) '복합 1지역 1시간대 6구역 공급 체크
        MODULE1.cb_SetComplex1_time1(6) = Convert.ToBoolean(intChange(dataList(35))) '복합 1지역 1시간대 7구역 공급 체크
        MODULE1.cb_SetComplex1_time1(7) = Convert.ToBoolean(intChange(dataList(36))) '복합 1지역 1시간대 8구역 공급 체크
        MODULE1.cb_SetComplex1_time1(8) = Convert.ToBoolean(intChange(dataList(37))) '복합 1지역 1시간대 9구역 공급 체크
        MODULE1.cb_SetComplex1_time1(9) = Convert.ToBoolean(intChange(dataList(38))) '복합 1지역 1시간대 10구역 공급 체크
        MODULE1.cb_SetComplex1_time1(10) = Convert.ToBoolean(intChange(dataList(39))) '복합 1지역 1시간대 11구역 공급 체크
        MODULE1.cb_SetComplex1_time1(11) = Convert.ToBoolean(intChange(dataList(40))) '복합 1지역 1시간대 12구역 공급 체크

        MODULE1.cb_SetComplex1_time2(0) = Convert.ToBoolean(intChange(dataList(41))) '복합 1지역 2시간대 1구역 공급 체크
        MODULE1.cb_SetComplex1_time2(1) = Convert.ToBoolean(intChange(dataList(42))) '복합 1지역 2시간대 2구역 공급 체크
        MODULE1.cb_SetComplex1_time2(2) = Convert.ToBoolean(intChange(dataList(43))) '복합 1지역 2시간대 3구역 공급 체크
        MODULE1.cb_SetComplex1_time2(3) = Convert.ToBoolean(intChange(dataList(44))) '복합 1지역 2시간대 4구역 공급 체크
        MODULE1.cb_SetComplex1_time2(4) = Convert.ToBoolean(intChange(dataList(45))) '복합 1지역 2시간대 5구역 공급 체크
        MODULE1.cb_SetComplex1_time2(5) = Convert.ToBoolean(intChange(dataList(46))) '복합 1지역 2시간대 6구역 공급 체크
        MODULE1.cb_SetComplex1_time2(6) = Convert.ToBoolean(intChange(dataList(47))) '복합 1지역 2시간대 7구역 공급 체크
        MODULE1.cb_SetComplex1_time2(7) = Convert.ToBoolean(intChange(dataList(48))) '복합 1지역 2시간대 8구역 공급 체크
        MODULE1.cb_SetComplex1_time2(8) = Convert.ToBoolean(intChange(dataList(49))) '복합 1지역 2시간대 9구역 공급 체크
        MODULE1.cb_SetComplex1_time2(9) = Convert.ToBoolean(intChange(dataList(50))) '복합 1지역 2시간대 10구역 공급 체크
        MODULE1.cb_SetComplex1_time2(10) = Convert.ToBoolean(intChange(dataList(51))) '복합 1지역 2시간대 11구역 공급 체크
        MODULE1.cb_SetComplex1_time2(11) = Convert.ToBoolean(intChange(dataList(52))) '복합 1지역 2시간대 12구역 공급 체크


        MODULE1.cb_SetComplex1_time3(0) = Convert.ToBoolean(intChange(dataList(53))) '복합 1지역 3시간대 1구역 공급 체크
        MODULE1.cb_SetComplex1_time3(1) = Convert.ToBoolean(intChange(dataList(54))) '복합 1지역 3시간대 2구역 공급 체크
        MODULE1.cb_SetComplex1_time3(2) = Convert.ToBoolean(intChange(dataList(55))) '복합 1지역 3시간대 3구역 공급 체크
        MODULE1.cb_SetComplex1_time3(3) = Convert.ToBoolean(intChange(dataList(56))) '복합 1지역 3시간대 4구역 공급 체크
        MODULE1.cb_SetComplex1_time3(4) = Convert.ToBoolean(intChange(dataList(57))) '복합 1지역 3시간대 5구역 공급 체크
        MODULE1.cb_SetComplex1_time3(5) = Convert.ToBoolean(intChange(dataList(58))) '복합 1지역 3시간대 6구역 공급 체크
        MODULE1.cb_SetComplex1_time3(6) = Convert.ToBoolean(intChange(dataList(59))) '복합 1지역 3시간대 7구역 공급 체크
        MODULE1.cb_SetComplex1_time3(7) = Convert.ToBoolean(intChange(dataList(60))) '복합 1지역 3시간대 8구역 공급 체크
        MODULE1.cb_SetComplex1_time3(8) = Convert.ToBoolean(intChange(dataList(61))) '복합 1지역 3시간대 9구역 공급 체크
        MODULE1.cb_SetComplex1_time3(9) = Convert.ToBoolean(intChange(dataList(62))) '복합 1지역 3시간대 10구역 공급 체크
        MODULE1.cb_SetComplex1_time3(10) = Convert.ToBoolean(intChange(dataList(63))) '복합 1지역 3시간대 11구역 공급 체크
        MODULE1.cb_SetComplex1_time3(11) = Convert.ToBoolean(intChange(dataList(64))) '복합 1지역 3시간대 12구역 공급 체크

        MODULE1.cb_SetComplex1_Sunrize = Convert.ToBoolean(intChange(dataList(65)))
        MODULE1.cb_SetComplex1_Sunset = Convert.ToBoolean(intChange(dataList(66)))
        MODULE1.cb_mix_start = Convert.ToBoolean(intChange(dataList(67)))

    End Sub

    Private Sub SetComplex1_LocalLabelValueSetting()

        MODULE1.label_SetComplex1_Sun(0) = Convert.ToInt32(dataList(5)) '일출 몇분후 시작
        MODULE1.label_SetComplex1_Sun(1) = Convert.ToInt32(dataList(6)) ' 일몰 몇분 전 종료


        If cb_SetComplex1_Sun = True Then
            MODULE1.label_SetComplex1_time1(0) = MODULE1.label_SetComplex1_time1(0)
        Else

            MODULE1.label_SetComplex1_time1(0) = Convert.ToInt32(dataList(7).Replace(":", "")) ' 1시간대 시작시간
        End If

        '  MODULE1.label_SetComplex1_time1(1) = Convert.ToInt32(_dataform.label_eTime1.Text.Replace(":", "")) ' 1시간대 종료시간
        MODULE1.label_SetComplex1_time1(2) = Convert.ToInt32(dataList(11)) ' 1시간대 누적일사량
        MODULE1.label_SetComplex1_time1(3) = Convert.ToInt32(dataList(12)) ' 1시간대 기본대기
        MODULE1.label_SetComplex1_time1(4) = Convert.ToInt32(dataList(13)) ' 1시간대 강제공급
        MODULE1.label_SetComplex1_time1(5) = Convert.ToInt32(dataList(15))  ' 1시간대 공급량 조절

        MODULE1.label_SetComplex1_time2(0) = Convert.ToInt32(dataList(8).Replace(":", "")) ' 2시간대 시작시간
        ' MODULE1.label_SetComplex1_time2(1) = Convert.ToInt32(_dataform.label_eTime2.Text.Replace(":", "")) ' 2시간대 종료시간
        MODULE1.label_SetComplex1_time2(2) = Convert.ToInt32(dataList(17)) ' 2시간대 누적일사량
        MODULE1.label_SetComplex1_time2(3) = Convert.ToInt32(dataList(18)) ' 2시간대 기본대기
        MODULE1.label_SetComplex1_time2(4) = Convert.ToInt32(dataList(19)) ' 2시간대 강제공급
        MODULE1.label_SetComplex1_time2(5) = Convert.ToInt32(dataList(21))  ' 2시간대 공급량 조절

        MODULE1.label_SetComplex1_time3(0) = Convert.ToInt32(dataList(9).Replace(":", "")) ' 3시간대 시작시간
        If cb_SetComplex1_Sun = True Then
            MODULE1.label_SetComplex1_time3(1) = MODULE1.label_SetComplex1_time3(1)
        Else
            MODULE1.label_SetComplex1_time3(1) = Convert.ToInt32(dataList(10).Replace(":", "")) ' 3시간대 종료시간
        End If

        MODULE1.label_SetComplex1_time3(2) = Convert.ToInt32(dataList(23)) ' 3시간대 누적일사량
        MODULE1.label_SetComplex1_time3(3) = Convert.ToInt32(dataList(24)) ' 3시간대 기본대기
        MODULE1.label_SetComplex1_time3(4) = Convert.ToInt32(dataList(25)) ' 3시간대 강제공급
        MODULE1.label_SetComplex1_time3(5) = Convert.ToInt32(dataList(27))  ' 3시간대 공급량 조절



    End Sub
    Private Sub BaseSettingEtcSettingLoad()
        If MODULE1.radio_SetBase(3) = 0 And MODULE1.radio_SetBase(4) = 0 Then
            MODULE1.etc_SetBase = True
        Else
            MODULE1.etc_SetBase = False
        End If
    End Sub


   
 

    Private Sub SetComplex3_LocalCheckBoxValueSetting()

        '복합제어 고급기능설정
        MODULE1.cb_SetComplex3_A(0) = Convert.ToBoolean(intChange(dataList(68))) '복합 고급기능설정 일사량적용 흐린날
        MODULE1.cb_SetComplex3_A(1) = Convert.ToBoolean(intChange(dataList(72))) '복합 고급기능설정 일사량적용 맑은날
        MODULE1.cb_SetComplex3_A(2) = Convert.ToBoolean(intChange(dataList(76))) '배액의 ec기준으로 ec 공급량 조절
        MODULE1.cb_SetComplex3_A(3) = Convert.ToBoolean(intChange(dataList(95))) '1일 최대 공급 횟수
        MODULE1.cb_SetComplex3_A(4) = Convert.ToBoolean(intChange(dataList(83))) '배지함수량이 낮을때 추가 공급
        MODULE1.cb_SetComplex3_A(5) = Convert.ToBoolean(intChange(dataList(87))) '배지함수량이 높을때 공급량 감소
        MODULE1.cb_SetComplex3_A(6) = Convert.ToBoolean(intChange(dataList(90))) '배지온도에 따라 공급량 비례조절
        'MODULE1.cb_SetComplex3(7) = _dataform.cb_ET.Checked '증산량 대비 공급량 조절





    End Sub

    Private Sub SetComplex3_LocalLabelValueSetting()

        '복합제어 고급기능설정
        MODULE1.label_solar_ECControl_C_A(0) = EtcFuntion.String_Check(dataList(70), NullCheckList.intValue)   '몇분 값
        MODULE1.label_solar_ECControl_C_A(1) = EtcFuntion.String_Check(dataList(69), NullCheckList.intValue)   ' 순간 최고 일사량 값
        MODULE1.label_solar_ECControl_C_A(2) = EtcFuntion.String_Check(dataList(71), NullCheckList.doubleValue)  'ec 값

        MODULE1.label_solar_ECControl_S_A(0) = EtcFuntion.String_Check(dataList(74), NullCheckList.intValue)   '몇분 값
        MODULE1.label_solar_ECControl_S_A(1) = EtcFuntion.String_Check(dataList(73), NullCheckList.intValue)   ' 순간 최고 일사량 값
        MODULE1.label_solar_ECControl_S_A(2) = EtcFuntion.String_Check(dataList(75), NullCheckList.doubleValue)   'ec 값

        MODULE1.label_WatherBase_ECSetting_A(0) = EtcFuntion.String_Check(dataList(77), NullCheckList.doubleValue) '배액 ec값
        MODULE1.label_WatherBase_ECSetting_A(1) = EtcFuntion.String_Check(dataList(78), NullCheckList.doubleValue) '배액 ec값
        MODULE1.label_WatherBase_ECSetting_A(2) = EtcFuntion.String_Check(dataList(79), NullCheckList.doubleValue) 'ec %
        MODULE1.label_WatherBase_ECSetting_A(3) = EtcFuntion.String_Check(dataList(81), NullCheckList.doubleValue) 'ec %
        MODULE1.label_WatherBase_ECSetting_A(4) = EtcFuntion.String_Check(dataList(80), NullCheckList.intValue) ' 공급량 %
        MODULE1.label_WatherBase_ECSetting_A(5) = EtcFuntion.String_Check(dataList(82), NullCheckList.intValue) '공급량 %

        MODULE1.label_OneDay_MAX_Supply_A(0) = EtcFuntion.String_Check(dataList(96), NullCheckList.intValue) '1일최대공급 횟수


        MODULE1.label_Badge_low_A(0) = Convert.ToInt32(dataList(84).Replace(":", "")) '배지 함수량 낮을때 추가공급 시작시간
        MODULE1.label_Badge_low_A(1) = Convert.ToInt32(dataList(85).Replace(":", "")) '배지 함수량 낮을때 추가공급 종료시간
        MODULE1.label_Badge_low_A(2) = EtcFuntion.String_Check(dataList(86), NullCheckList.intValue) '배지 함수량 낮을때 기준함수량

        MODULE1.label_Badge_high_A(0) = EtcFuntion.String_Check(dataList(88), NullCheckList.intValue) '배지 함수량 높을때 기준함수량
        MODULE1.label_Badge_high_A(1) = EtcFuntion.String_Check(dataList(89), NullCheckList.intValue) '배지 함수량 높을때 공급량 비례감소

        MODULE1.label_Badge_Temperature_A(0) = EtcFuntion.String_Check(dataList(91), NullCheckList.intValue) '최고배지온도
        MODULE1.label_Badge_Temperature_A(1) = EtcFuntion.String_Check(dataList(92), NullCheckList.intValue) '최저배지온도
        MODULE1.label_Badge_Temperature_A(2) = EtcFuntion.String_Check(dataList(93), NullCheckList.intValue) ' 최고배지온도에 따른 공급량 비례 
        MODULE1.label_Badge_Temperature_A(3) = EtcFuntion.String_Check(dataList(94), NullCheckList.intValue) '최저배지온도에 따른 공급량 비례 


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







End Module
