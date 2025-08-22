Public Class Set_Control_Mix

    Dim area1_CheckBox() As SmartX.SmartCheckBox = {cb_area1_1, cb_area1_2, cb_area1_3, cb_area1_4, cb_area1_5, cb_area1_6, cb_area1_7, cb_area1_8, cb_area1_9, cb_area1_10, cb_area1_11, cb_area1_12}
    Dim area2_CheckBox() As SmartX.SmartCheckBox = {cb_area2_1, cb_area2_2, cb_area2_3, cb_area2_4, cb_area2_5, cb_area2_6, cb_area2_7, cb_area2_8, cb_area2_9, cb_area2_10, cb_area2_11, cb_area2_12}
    Dim area3_CheckBox() As SmartX.SmartCheckBox = {cb_area3_1, cb_area3_2, cb_area3_3, cb_area3_4, cb_area3_5, cb_area3_6, cb_area3_7, cb_area3_8, cb_area3_9, cb_area3_10, cb_area3_11, cb_area3_12}











    '첫번째 복합제어 화면에서 Back버튼을 누르면 이전화면으로 이동
    Private Sub btn_back1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_back1.Click
        INPUT_END()
        ViewInit()
        PageMove(PageView.ControlMode)
        If radio_SetCom(0) = 1 Then
            Page_Event.DataSave(PageView.ControlMode)
        End If
    End Sub

    '고급설정화면으로 이동
    Private Sub btn_next1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_next1.Click
        INPUT_END()
        ' If Base_SettingValue.AreaSetting = False Then

        If rd_A.Checked = True Then
            'SetComplex3_DataChange()
            'innerForm_SetComplex3.BackImage = My.Resources.img_SetComplex3
            PageMove(PageView.SetComplex3)
        ElseIf rd_b.Checked = True Then
            'SetComplex4_DataChange()
            'innerForm_SetComplex3.BackImage = My.Resources.img_SetComplex4
            PageMove(PageView.SetComplex4)
        End If
        ' MixControlFuntionSetting()
        'PageMove(PageView.SetComplex3)
        If radio_SetCom(0) = 1 Then
            Page_Event.DataSave(PageView.SetComplex3)
        End If
        'Else
        '    PageMove(PageView.SetComplex2)   '버튼에서  라디오 버튼으로 이동 됨 .
        '    If radio_SetCom(0) = 1 Then
        '        Page_Event.DataSave(PageView.SetComplex2)
        '    End If
        'End If

    End Sub
    '2번화면으로 이동
    Private Sub btn_next2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        INPUT_END()
        PageMove(PageView.SetComplex3)

        If radio_SetCom(0) = 1 Then
            Page_Event.DataSave(PageView.SetComplex3)
        End If
    End Sub

    '이전화면으로 이동
    'Private Sub btn_back2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_back2.Click
    '    INPUT_END()
    '    PageMove(PageView.SetComplex1)
    '    If radio_SetCom(0) = 1 Then
    '        Page_Event.DataSave(PageView.SetComplex1)
    '    End If

    'End Sub

    '3번화면으로 이동
    Private Sub btn_back4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_back4.Click
        INPUT_END()
        PageMove(PageView.SetComplex1)
        'If Base_SettingValue.AreaSetting = False Then
        '    PageMove(PageView.SetComplex1)
        '    If radio_SetCom(0) = 1 Then
        '        Page_Event.DataSave(PageView.SetComplex1)
        '    End If


        'Else
        '    PageMove(PageView.SetComplex2)

        '    If radio_SetCom(0) = 1 Then
        '        Page_Event.DataSave(PageView.SetComplex2)
        '    End If

        'End If
    End Sub








    Private Sub btn_num1_1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_num1_1.Click
        Value_UP()

        If rd_A.Checked = True Then
            SetComlex1_UIDataSave()
        ElseIf rd_b.Checked = True Then
            SetComlex2_UIDataSave()
        End If

    End Sub


    Private Sub btn_num1_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_num1_2.Click
        Value_Down()
        If rd_A.Checked = True Then
            SetComlex1_UIDataSave()
        ElseIf rd_b.Checked = True Then
            SetComlex2_UIDataSave()
        End If
    End Sub

    Private Sub btn_num4_1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_num4_1.Click, btn_num4_1_B.Click
        Value_UP()
    End Sub


    Private Sub btn_num4_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_num4_2.Click, btn_num4_2_B.Click
        Value_Down()
    End Sub



#Region " 1시간대 "
    Private Sub label_sTime1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_sTime1.Click
        'INPUT_DATA_Setting(label_sTime1, LabelType.Time, "", "")
        Dim lable() As SmartX.SmartLabel = {label_sTime1, label_sTime2, label_sTime3, label_eTime3}

        MixControltime_Setting(lable, 0, LabelType.mixTime)
        Timer_Setting()
    End Sub



    Private Sub label_wait_Min1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_wait_Min1.Click

        INPUT_DATA_Setting(label_wait_Min1, LabelType.int, "5", "200", 99)
        Timer_Setting()
    End Sub

    Private Sub label_solar1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_solar1.Click

        INPUT_DATA_Setting(label_solar1, LabelType.int, "1", "990", 99)
        Timer_Setting()
    End Sub

    Private Sub label_maxMin1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_maxMin1.Click

        INPUT_DATA_Setting(label_maxMin1, LabelType.bigInt, "0", "300", 99)
        Timer_Setting()
    End Sub

    Private Sub label_supply1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply1.Click

        INPUT_DATA_Setting(label_supply1, LabelType.bigInt, "30", "200", 99)
        Timer_Setting()
    End Sub

#End Region

#Region " 2 시간대"
    Private Sub label_sTime2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_sTime2.Click
        'INPUT_DATA_Setting(label_sTime2, LabelType.Time, "", "")
        Dim lable() As SmartX.SmartLabel = {label_sTime1, label_sTime2, label_sTime3, label_eTime3}
        MixControltime_Setting(lable, 1, LabelType.mixTime)
        Timer_Setting()
    End Sub



    Private Sub label_wait_Min2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_wait_Min2.Click
        INPUT_DATA_Setting(label_wait_Min2, LabelType.int, "5", "200", 99)
        Timer_Setting()
    End Sub

    Private Sub label_solar2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_solar2.Click
        INPUT_DATA_Setting(label_solar2, LabelType.int, "1", "990", 99)
        Timer_Setting()
    End Sub

    Private Sub label_maxMin2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_maxMin2.Click
        INPUT_DATA_Setting(label_maxMin2, LabelType.bigInt, "0", "300", 99)
        Timer_Setting()
    End Sub

    Private Sub label_supply2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply2.Click
        INPUT_DATA_Setting(label_supply2, LabelType.bigInt, "30", "200", 99)
        Timer_Setting()
    End Sub
#End Region

#Region "3 시간대"
    Private Sub label_sTime3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_sTime3.Click

        Dim lable() As SmartX.SmartLabel = {label_sTime1, label_sTime2, label_sTime3, label_eTime3}
        MixControltime_Setting(lable, 2, LabelType.mixTime)
        'INPUT_DATA_Setting(label_sTime3, LabelType.Time, "", "")
        Timer_Setting()
    End Sub

    Private Sub label_eTime3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_eTime3.Click
        'INPUT_DATA_Setting(label_eTime3, LabelType.Time, "", "")
        Dim time1 As Integer = Convert.ToInt32(label_sTime3.Text.Replace(":", ""))
        Dim time2 As Integer = Convert.ToInt32(label_eTime3.Text.Replace(":", ""))

        If time2 <= time1 Then
            time1 = time1 + 10
            label_eTime3.Text = time1.ToString.Substring(0, 2) + ":" + time1.ToString.Substring(2, 2)
        End If


        Dim lable() As SmartX.SmartLabel = {label_sTime1, label_sTime2, label_sTime3, label_eTime3}
        MixControltime_Setting(lable, 3, LabelType.mixTime)
        Timer_Setting()
    End Sub

    Private Sub label_wait_Min3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_wait_Min3.Click
        INPUT_DATA_Setting(label_wait_Min3, LabelType.int, "5", "200", 99)
        Timer_Setting()
    End Sub

    Private Sub label_solar3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_solar3.Click
        INPUT_DATA_Setting(label_solar3, LabelType.int, "1", "990", 99)
        Timer_Setting()
    End Sub

    Private Sub label_maxMin3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_maxMin3.Click
        INPUT_DATA_Setting(label_maxMin3, LabelType.bigInt, "0", "300", 99)
        Timer_Setting()
    End Sub

    Private Sub label_supply3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_supply3.Click
        INPUT_DATA_Setting(label_supply3, LabelType.bigInt, "30", "200", 99)
        Timer_Setting()
    End Sub
#End Region
#Region "글자 포커스 플래쉬 기능"
    Sub Timer_Setting()
        Timer_Stop()
        SmartTimer1.Stop()
        SmartTimer1.Interval = 500
        SmartTimer1.Start()

    End Sub

    Private Sub SmartTimer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SmartTimer1.Tick
        Timer_Funtion(SmartTimer1)
    End Sub





#End Region























#Region "복합제어 고급설정"

    Private Sub label_solar_time_C_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_solar_time_C.Click
        INPUT_DATA_Setting(label_solar_time_C, LabelType.int, "10", "60", 99)
        Timer_Setting()
    End Sub

    Private Sub label_WindPower_C_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_WindPower_C.Click
        INPUT_DATA_Setting(label_WindPower_C, LabelType.bigInt, "10", "200", 99)   ' 10식 증가
        Timer_Setting()
    End Sub

    Private Sub label_EC_C_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_EC_C.Click
        INPUT_DATA_Setting(label_EC_C, LabelType.float, "0.1", "2.0", 99)
        Timer_Setting()
    End Sub

    Private Sub label_solar_time_S_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_solar_time_S.Click
        INPUT_DATA_Setting(label_solar_time_S, LabelType.int, "10", "60", 99)
        Timer_Setting()
    End Sub

    Private Sub labe_WindPower_S_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_WindPower_S.Click
        INPUT_DATA_Setting(label_WindPower_S, LabelType.bigInt, "210", "990", 99)
        Timer_Setting()
    End Sub

    Private Sub label_EC_S_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_EC_S.Click
        INPUT_DATA_Setting(label_EC_S, LabelType.float, "0.1", "2.0", 99)
        Timer_Setting()
    End Sub

    Private Sub label_1Day_MAX_Supply_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_1Day_MAX_Supply.Click
        INPUT_DATA_Setting(label_1Day_MAX_Supply, LabelType.int, "3", "60", 99)
        Timer_Setting()
    End Sub


    Private Sub label_badge_Start_time_A_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_badge_Start_time_A.Click
        INPUT_DATA_Setting(label_badge_Start_time_A, LabelType.Time, "12:00", "23:50", 0)
        Timer_Setting()
    End Sub

    Private Sub label_badge_End_time_A_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_badge_End_time_A.Click
        INPUT_DATA_Setting(label_badge_End_time_A, LabelType.Time, "12:00", "23:50", 1)
        Timer_Setting()
    End Sub

    Private Sub label_badge_Base_Amount_A_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_badge_Base_Amount_A.Click
        INPUT_DATA_Setting(label_badge_Base_Amount_A, LabelType.percent, "10", "70", 99)
        Timer_Setting()
    End Sub

    Private Sub label_badge_Base_Amount_C_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_badge_Base_Amount_C.Click
        INPUT_DATA_Setting(label_badge_Base_Amount_C, LabelType.percent, "40", "99", 99)
        Timer_Setting()
    End Sub

    Private Sub label_Suppluy_scale_D_C_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_Suppluy_scale_D_C.Click
        INPUT_DATA_Setting(label_Suppluy_scale_D_C, LabelType.percent, "0", "30", 99)
        Timer_Setting()
    End Sub

    Private Sub label_badge_Temperature_MAX_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_badge_Temperature_MAX.Click
        INPUT_DATA_Setting(label_badge_Temperature_MAX, LabelType.int, "20", "30", 99)
        Timer_Setting()
    End Sub

    Private Sub label_badge_Temperature_Min_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_badge_Temperature_Min.Click
        INPUT_DATA_Setting(label_badge_Temperature_Min, LabelType.int, "5", "20", 99)
        Timer_Setting()
    End Sub

    Private Sub label_Suppluy_scale_T_C_MAX_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_Supply_scale_T_C_MAX.Click
        INPUT_DATA_Setting(label_Supply_scale_T_C_MAX, LabelType.percent, "0", "30", 99)
        Timer_Setting()
    End Sub

    Private Sub label_Suppluy_scale_T_C_Min_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_Supply_scale_T_C_Min.Click
        INPUT_DATA_Setting(label_Supply_scale_T_C_Min, LabelType.percent, "0", "30", 99)
        Timer_Setting()
    End Sub


#End Region


    Public Sub btn_saveComplex1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_saveComplex1.Click

        If S0ST_BT1 = 0 Then    '공급중
            INPUT_END()
            If rd_A.Checked = True Then
                SetComplex1_Setting.dataSave(Me)

                If cb_SetComplex1_Sun_Local = True Then
                    Area1_SunRise_ApplySetting(cb_SetComplex1_Sunrize_L, cb_SetComplex1_Sunset_L)
                    SetComplex1_Setting.dataSave(Me)
                End If

                SaveEvent()
                SettingData_Save()
                If radio_SetCom(0) = 1 Then
                    SetComplex1_Event.DataSave(Global_value.Set_Control_Mix_Form, "#SR")
                End If
            ElseIf rd_b.Checked = True Then

                SetComplex2_Setting.dataSave(Me)


                If cb_SetComplex2_Sun_Local = True Then
                    Area2_SunRise_ApplySetting(cb_SetComplex2_Sunrize_L, cb_SetComplex2_Sunset_L)
                    SetComplex2_Setting.dataSave(Me)
                End If

                SaveEvent()
                SettingData_Save()
                If radio_SetCom(0) = 1 Then
                    SetComplex2_Event.DataSave(Global_value.Set_Control_Mix_Form, "#SR")
                End If
            End If


        Else
            SaveErrorEvent()
        End If

    End Sub


    'Private Sub btn_saveComplex2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)  'Set_Control2 저장
    '    If S0ST_BT1 = 0 Then    '공급중
    '        INPUT_END()

    '        SetComplex2_Setting.dataSave(Me)


    '        If cb_sunStandard_2.Checked = True Then
    '            Area2_SunRise_ApplySetting()
    '            SetComplex2_Setting.dataSave(Me)
    '        End If

    '        SaveEvent()
    '        SettingData_Save()
    '        If radio_SetCom(0) = 1 Then
    '            SetComplex2_Event.DataSave(Global_value.Set_Control_Mix_Form)
    '        End If
    '    Else
    '        SaveErrorEvent()
    '    End If


    'End Sub



    Private Sub btn_saveComplex3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_saveComplex4.Click 'Set_Control4 저장

        If S0ST_BT1 = 0 Then    '공급중
            INPUT_END()

            SetComplex3_Setting.dataSave(Me)
        


            SaveEvent()
            If radio_SetCom(0) = 1 Then
                SetComplex3_Event.DataSave(Global_value.Set_Control_Mix_Form, "#SR")
            End If
        Else
            SaveErrorEvent()
        End If

    End Sub


    Sub INPUT_END()
        DataResult_Send()
        SmartTimer1.Stop()
    End Sub


















    Public Function AreaCount(ByVal area As Integer)
        If Base_SettingValue.AreaSetting = False Then
            Return Base_SettingValue.Area2
        Else
            If area = 1 Then
                Return Base_SettingValue.Area2
            ElseIf area = 2 Then
                Return Base_SettingValue.Area3
            End If

        End If

        Return 0
    End Function
#Region "복합제어 체크에 따른 라벨 컨트롤"
    Private Sub cb_MaxWait1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_MaxWait1.Click

        If rd_A.Checked = True Then
            cb_SetComplex1_1_Local(0) = cb_MaxWait1.Checked
        ElseIf rd_b.Checked = True Then
            cb_SetComplex2_1_Local(0) = cb_MaxWait1.Checked
        End If

        If cb_MaxWait1.Checked = True Then
            CommonFuntion.FontChange(label_maxMin1, Color.WhiteSmoke, True)
        Else
            CommonFuntion.FontChange(label_maxMin1, Color.Gray, False)
        End If
    End Sub

    Private Sub cb_supply1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_supply1.Click

        If rd_A.Checked = True Then
            cb_SetComplex1_1_Local(1) = cb_supply1.Checked
        ElseIf rd_b.Checked = True Then
            cb_SetComplex2_1_Local(1) = cb_supply1.Checked
        End If

        If cb_supply1.Checked = True Then
            CommonFuntion.FontChange(label_supply1, Color.Red, True)
        Else
            CommonFuntion.FontChange(label_supply1, Color.Gray, False)
        End If
    End Sub

    Private Sub cb_MaxWait2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_MaxWait2.Click

        If rd_A.Checked = True Then
            cb_SetComplex1_2_Local(0) = cb_MaxWait2.Checked
        ElseIf rd_b.Checked = True Then
            cb_SetComplex2_2_Local(0) = cb_MaxWait2.Checked
        End If


        If cb_MaxWait2.Checked = True Then
            CommonFuntion.FontChange(label_maxMin2, Color.Red, True)
        Else
            CommonFuntion.FontChange(label_maxMin2, Color.Gray, False)
        End If
    End Sub

    Private Sub cb_supply2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_supply2.Click

        If rd_A.Checked = True Then
            cb_SetComplex1_2_Local(1) = cb_supply2.Checked
        ElseIf rd_b.Checked = True Then
            cb_SetComplex2_2_Local(1) = cb_supply2.Checked
        End If
        If cb_supply2.Checked = True Then
            CommonFuntion.FontChange(label_supply2, Color.Red, True)
        Else
            CommonFuntion.FontChange(label_supply2, Color.Gray, False)
        End If
    End Sub

    Private Sub cb_MaxWait3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_MaxWait3.Click

        If rd_A.Checked = True Then
            cb_SetComplex1_3_Local(0) = cb_MaxWait3.Checked
        ElseIf rd_b.Checked = True Then
            cb_SetComplex2_3_Local(0) = cb_MaxWait3.Checked
        End If

        If cb_MaxWait3.Checked = True Then
            CommonFuntion.FontChange(label_maxMin3, Color.Red, True)
        Else
            CommonFuntion.FontChange(label_maxMin3, Color.Gray, False)
        End If
    End Sub

    Private Sub cb_supply3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_supply3.Click

        If rd_A.Checked = True Then
            cb_SetComplex1_3_Local(1) = cb_supply3.Checked
        ElseIf rd_b.Checked = True Then
            cb_SetComplex2_3_Local(1) = cb_supply3.Checked
        End If

        If cb_supply3.Checked = True Then
            CommonFuntion.FontChange(label_supply3, Color.Red, True)
        Else
            CommonFuntion.FontChange(label_supply3, Color.Gray, False)
        End If
    End Sub

    'Private Sub cb_MaxWait1_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
    '    If cb_MaxWait1_2.Checked = True Then
    '        CommonFuntion.FontChange(label_maxMin1_2, Color.WhiteSmoke, True)
    '    Else
    '        CommonFuntion.FontChange(label_maxMin1_2, Color.Gray, False)
    '    End If
    'End Sub

    'Private Sub cb_supply1_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
    '    If cb_supply1_2.Checked = True Then
    '        CommonFuntion.FontChange(label_supply1_2, Color.GreenYellow, True)
    '    Else
    '        CommonFuntion.FontChange(label_supply1_2, Color.Gray, False)
    '    End If
    'End Sub



#End Region

    Private Sub cb_sunStandard_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_sunStandard.Click

        Dim sunrizeCheck As Integer = 0
        Dim sunsetCheck As Integer = 0
        Dim check As Integer = 0

        If rd_A.Checked = True Then
            cb_SetComplex1_Sun_Local = cb_sunStandard.Checked
            sunrizeCheck = cb_sunrize_S.Checked
            sunsetCheck = cb_sunset_S.Checked
            check = 0
        ElseIf rd_b.Checked = True Then
            cb_SetComplex2_Sun_Local = cb_sunStandard.Checked
            sunrizeCheck = cb_sunrize_S.Checked
            sunsetCheck = cb_sunset_S.Checked
            check = 1
        End If

        label_sunRiseTime.Enabled = cb_sunStandard.Checked
        label_sunSetTime.Enabled = cb_sunStandard.Checked
        cb_sunrize_S.Enabled = cb_sunStandard.Checked
        cb_sunset_S.Enabled = cb_sunStandard.Checked
        If cb_sunStandard.Checked = True Then
            If rd_A.Checked = True Then
                Area1_SunRise_ApplySetting(sunrizeCheck, sunsetCheck)
            ElseIf rd_b.Checked = True Then
                Area2_SunRise_ApplySetting(sunrizeCheck, sunsetCheck)
            End If
        Else
            Area1_SunRisw_ApplyClear(check)
        End If

        INPUT_END()

    End Sub




    Sub Area1_SunRise_ApplySetting(ByRef sunrizeCheck As Boolean, ByRef sunsetCheck As Boolean)

        Dim y As Integer = label_SetComplex1_Sun(0) '일출 후 시작
        Dim x As Integer = label_SetComplex1_Sun(1) '일몰 전 종료
        Dim startTime As Integer
        Dim endTime As Integer

        Dim test As String





        Dim time2 As Integer = Format(DateAdd("n", 0, label_sTime2.Text), "HHmm")
        Dim time3 As Integer = Format(DateAdd("n", 0, label_sTime3.Text), "HHmm")

        label_sTime1.Enabled = False
        If sunrizeCheck = False Then
            label_sTime1.Text = Format(DateAdd("n", -y, sunRize), "HHmm").Insert(2, ":")
        Else
            label_sTime1.Text = Format(DateAdd("n", +y, sunRize), "HHmm").Insert(2, ":")
        End If


        label_eTime3.Enabled = False
        If sunsetCheck = False Then
            label_eTime3.Text = Format(DateAdd("n", -x, sunSet), "HHmm").Insert(2, ":")
        Else
            label_eTime3.Text = Format(DateAdd("n", +x, sunSet), "HHmm").Insert(2, ":")
        End If



        startTime = Format(DateAdd("n", 0, label_sTime1.Text), "HHmm")
        endTime = Format(DateAdd("n", 0, label_eTime3.Text), "HHmm")

        '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        If startTime >= time2 Then
            test = label_sTime1.Text
            If test.Substring(4) <> "0" Then
                test = test.Substring(0, 4).Insert(4, "0")
                label_sTime2.Text = Format(DateAdd("n", +10, test), "HHmm").Insert(2, ":")

            Else
                label_sTime2.Text = Format(DateAdd("n", +10, label_sTime1.Text), "HHmm").Insert(2, ":")
            End If

            time3 = Format(DateAdd("n", 0, label_sTime3.Text), "HHmm")
        End If




        If time3 <= Format(DateAdd("n", 0, label_sTime2.Text), "HHmm") Then
            label_sTime3.Text = Format(DateAdd("n", +10, label_sTime2.Text), "HHmm").Insert(2, ":")
        End If

        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''


        If time3 >= endTime Then
            test = label_eTime3.Text
            If test.Substring(4) <> "0" Then
                test = test.Substring(0, 4).Insert(4, "0")
                label_sTime3.Text = Format(DateAdd("n", -10, test), "HHmm").Insert(2, ":")

            Else
                label_sTime3.Text = Format(DateAdd("n", -10, label_eTime3.Text), "HHmm").Insert(2, ":")
            End If
            time2 = Format(DateAdd("n", 0, label_sTime2.Text), "HHmm")
        End If

        If time2 >= Format(DateAdd("n", 0, label_sTime3.Text), "HHmm") Then
            label_sTime2.Text = Format(DateAdd("n", -10, label_sTime3.Text), "HHmm").Insert(2, ":")
        End If
        '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''

    End Sub
    Sub Area1_SunRisw_ApplyClear(ByRef check As Integer)
        SetComplex1_Reder.SunriseSettinClaer(check)


        label_sTime1.Enabled = True
        label_sTime1.ForeColor = Color.Red
        label_eTime3.Enabled = True
        label_eTime3.ForeColor = Color.Red





    End Sub

    Sub Area2_SunRise_ApplySetting(ByRef sunrizeCheck As Boolean, ByRef sunsetCheck As Boolean)



        Dim y As Integer = label_SetComplex2_Sun(0) '일출 후 시작
        Dim x As Integer = label_SetComplex2_Sun(1) '일몰 전 종료
        Dim startTime As Integer
        Dim endTime As Integer

        Dim test As String





        Dim time2 As Integer = Format(DateAdd("n", 0, label_sTime2.Text), "HHmm")
        Dim time3 As Integer = Format(DateAdd("n", 0, label_sTime3.Text), "HHmm")

        label_sTime1.Enabled = False
        If sunrizeCheck = False Then
            label_sTime1.Text = Format(DateAdd("n", -y, sunRize), "HHmm").Insert(2, ":")
        Else
            label_sTime1.Text = Format(DateAdd("n", +y, sunRize), "HHmm").Insert(2, ":")
        End If


        label_eTime3.Enabled = False
        If sunsetCheck = False Then
            label_eTime3.Text = Format(DateAdd("n", -x, sunSet), "HHmm").Insert(2, ":")
        Else
            label_eTime3.Text = Format(DateAdd("n", +x, sunSet), "HHmm").Insert(2, ":")
        End If



        startTime = Format(DateAdd("n", 0, label_sTime1.Text), "HHmm")
        endTime = Format(DateAdd("n", 0, label_eTime3.Text), "HHmm")

        '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        If startTime >= time2 Then
            test = label_sTime1.Text
            If test.Substring(4) <> "0" Then
                test = test.Substring(0, 4).Insert(4, "0")
                label_sTime2.Text = Format(DateAdd("n", +10, test), "HHmm").Insert(2, ":")

            Else
                label_sTime2.Text = Format(DateAdd("n", +10, label_sTime1.Text), "HHmm").Insert(2, ":")
            End If

            time3 = Format(DateAdd("n", 0, label_sTime3.Text), "HHmm")
        End If




        If time3 <= Format(DateAdd("n", 0, label_sTime2.Text), "HHmm") Then
            label_sTime3.Text = Format(DateAdd("n", +10, label_sTime2.Text), "HHmm").Insert(2, ":")
        End If

        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''


        If time3 >= endTime Then
            test = label_eTime3.Text
            If test.Substring(4) <> "0" Then
                test = test.Substring(0, 4).Insert(4, "0")
                label_sTime3.Text = Format(DateAdd("n", -10, test), "HHmm").Insert(2, ":")

            Else
                label_sTime3.Text = Format(DateAdd("n", -10, label_eTime3.Text), "HHmm").Insert(2, ":")
            End If
            time2 = Format(DateAdd("n", 0, label_sTime2.Text), "HHmm")
        End If

        If time2 >= Format(DateAdd("n", 0, label_sTime3.Text), "HHmm") Then
            label_sTime2.Text = Format(DateAdd("n", -10, label_sTime3.Text), "HHmm").Insert(2, ":")
        End If
        '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''




    End Sub
    'Sub Area2_SunRisw_ApplyClear()
    '    SetComplex2_Reder.SunriseSettinClaer()


    '    label_sTime1_2.Enabled = True
    '    label_sTime1_2.ForeColor = Color.Gold
    '    label_eTime3_2.Enabled = True
    '    label_eTime3_2.ForeColor = Color.Red






    'End Sub


    Function RiseTimeCalc(ByRef value As String) As String ' 일출시간 계산


        Dim sunRiseTime As String = sunRize.ToString.Replace(":", "")


        Dim riseTime As Integer = Convert.ToInt32(sunRiseTime)  ' 일출시간


        Dim riseSum As Integer = riseTime + TimeCalc(value)

        Dim number As Integer = 3

        If riseSum.ToString.Length = 3 Then
            number = 2
        End If


        If Convert.ToInt32(Mid(riseSum.ToString, number)) >= 60 Then
            riseSum += 40
        End If



        Dim riseSumValue As String

        If riseSum.ToString.Length = 3 Then
            riseSumValue = "0" + riseSum.ToString
        Else
            riseSumValue = riseSum.ToString
        End If


        Return riseSumValue.Insert(2, ":")

    End Function


    Function SetTimeCalc(ByRef value As String) As String    '일몰 시간 계산
        Dim sunSetTime As String = CommonFuntion.SunsetTime.ToString.Replace(":", "")
        Dim setTime As Integer = Convert.ToInt32(sunSetTime) ' 일몰시간


        Dim setSum As Integer = setTime - TimeCalc(value)

        Dim number As Integer = 3

        If setSum.ToString.Length = 3 Then
            number = 2
        End If

        If Convert.ToInt32(Mid(setSum.ToString, number)) >= 60 Then
            setSum += 40
        End If

        Dim setSumValue As String

        If setSum.ToString.Length = 3 Then
            setSumValue = "0" + setSum.ToString
        Else
            setSumValue = setSum.ToString
        End If


        Return setSumValue.Insert(2, ":")

    End Function

    Function TimeCalc(ByRef value As String) As Integer  '일출몰 입력값 적용 시간

        Dim num As Integer = Convert.ToInt32(value)    ' 시간계산

        Dim hour As String = Convert.ToString(num \ 60)
        Dim minute As String = Convert.ToString(num Mod 60)


        If minute.Replace(" ", "").Length = 1 Then
            minute = "0" + minute
        End If

        Dim time As String = hour + minute

        Return Convert.ToInt32(time)
    End Function



    Private Sub label_WatherBase_ECSetting_Value_1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_WatherBase_ECSetting_Value_1.Click
        INPUT_DATA_Setting(label_WatherBase_ECSetting_Value_1, LabelType.float, "0.1", "3.0", 99)
        Timer_Setting()
    End Sub

    Private Sub label_WatherBase_EC_Value_1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_WatherBase_EC_Value_1.Click
        INPUT_DATA_Setting(label_WatherBase_EC_Value_1, LabelType.float, "0.0", "2.0", 99)
        Timer_Setting()
    End Sub

    Private Sub label_WatherBase_Supply_Value_1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_WatherBase_Supply_Value_1.Click
        INPUT_DATA_Setting(label_WatherBase_Supply_Value_1, LabelType.percent, "0", "30", 99)
        Timer_Setting()
    End Sub

    Private Sub label_WatherBase_ECSetting_Value_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_WatherBase_ECSetting_Value_2.Click
        INPUT_DATA_Setting(label_WatherBase_ECSetting_Value_2, LabelType.float, "2.0", "5.0", 99)
        Timer_Setting()
    End Sub

    Private Sub label_WatherBase_EC_Value_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_WatherBase_EC_Value_2.Click
        INPUT_DATA_Setting(label_WatherBase_EC_Value_2, LabelType.float, "0.0", "4.0", 99)
        Timer_Setting()
    End Sub

    Private Sub label_WatherBase_Supply_Value_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_WatherBase_Supply_Value_2.Click
        INPUT_DATA_Setting(label_WatherBase_Supply_Value_2, LabelType.percent, "0", "30", 99)
        Timer_Setting()
    End Sub





    Private Sub label_sunRiseTime_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_sunRiseTime.Click
        INPUT_DATA_Setting(label_sunRiseTime, LabelType.bigInt, "0", "300", 99)
        Timer_Setting()
    End Sub

    Private Sub label_sunSetTime_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_sunSetTime.Click
        INPUT_DATA_Setting(label_sunSetTime, LabelType.bigInt, "0", "300", 99)
        Timer_Setting()
    End Sub




    Private Sub cb_solarCheck_C_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_solarCheck_C.Click
        INPUT_END()
        SolarCheck_C(cb_solarCheck_C.Checked)
    End Sub

    Private Sub cb_solarCheck_S_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_solarCheck_S.Click
        INPUT_END()
        SolarCheck_S(cb_solarCheck_S.Checked)
    End Sub

    Private Sub cb_WatherBase_ECSetting_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_WatherBase_ECSetting.Click
        INPUT_END()
        WatherBase_ECSetting(cb_WatherBase_ECSetting.Checked)
    End Sub

    Private Sub cb_1Day_MAX_Supply_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_1Day_MAX_Supply.Click
        INPUT_END()
        OneDay_MAX_Supply(cb_1Day_MAX_Supply.Checked)
    End Sub

    Private Sub cb_badge_low_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_badge_low.Click
        INPUT_END()
        Badge_low(cb_badge_low.Checked)
    End Sub

    Private Sub cb_badge_high_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_badge_high.Click
        INPUT_END()
        Badge_high(cb_badge_high.Checked)
    End Sub

    Private Sub cb_badge_Temperature_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_badge_Temperature.Click
        INPUT_END()
        Badge_Temperature(cb_badge_Temperature.Checked)
    End Sub



    Sub SolarCheck_C(ByRef isCheck As Boolean)
        If isCheck = True Then
            CommonFuntion.FontChange(label_solar_time_C, Color.Red, isCheck)
            CommonFuntion.FontChange(label_WindPower_C, Color.Red, isCheck)
            CommonFuntion.FontChange(label_EC_C, Color.Red, isCheck)
        Else
            CommonFuntion.FontChange(label_solar_time_C, Color.Gray, isCheck)
            CommonFuntion.FontChange(label_WindPower_C, Color.Gray, isCheck)
            CommonFuntion.FontChange(label_EC_C, Color.Gray, isCheck)
        End If
    End Sub

    Sub SolarCheck_S(ByRef isCheck As Boolean)
        If isCheck = True Then
            CommonFuntion.FontChange(label_solar_time_S, Color.Red, isCheck)
            CommonFuntion.FontChange(label_WindPower_S, Color.Red, isCheck)
            CommonFuntion.FontChange(label_EC_S, Color.Red, isCheck)
        Else
            CommonFuntion.FontChange(label_solar_time_S, Color.Gray, isCheck)
            CommonFuntion.FontChange(label_WindPower_S, Color.Gray, isCheck)
            CommonFuntion.FontChange(label_EC_S, Color.Gray, isCheck)
        End If
    End Sub

    Sub WatherBase_ECSetting(ByRef isCheck As Boolean)
        If isCheck = True Then
            CommonFuntion.FontChange(label_WatherBase_ECSetting_Value_1, Color.Red, isCheck)
            CommonFuntion.FontChange(label_WatherBase_ECSetting_Value_2, Color.Red, isCheck)
            CommonFuntion.FontChange(label_WatherBase_EC_Value_1, Color.Red, isCheck)
            CommonFuntion.FontChange(label_WatherBase_EC_Value_2, Color.Red, isCheck)
            CommonFuntion.FontChange(label_WatherBase_Supply_Value_1, Color.Red, isCheck)
            CommonFuntion.FontChange(label_WatherBase_Supply_Value_2, Color.Red, isCheck)
        Else
            CommonFuntion.FontChange(label_WatherBase_ECSetting_Value_1, Color.Gray, isCheck)
            CommonFuntion.FontChange(label_WatherBase_ECSetting_Value_2, Color.Gray, isCheck)
            CommonFuntion.FontChange(label_WatherBase_EC_Value_1, Color.Gray, isCheck)
            CommonFuntion.FontChange(label_WatherBase_EC_Value_2, Color.Gray, isCheck)
            CommonFuntion.FontChange(label_WatherBase_Supply_Value_1, Color.Gray, isCheck)
            CommonFuntion.FontChange(label_WatherBase_Supply_Value_2, Color.Gray, isCheck)
        End If
    End Sub

    Sub OneDay_MAX_Supply(ByRef isCheck As Boolean)
        If isCheck = True Then
            CommonFuntion.FontChange(label_1Day_MAX_Supply, Color.Red, isCheck)
        Else
            CommonFuntion.FontChange(label_1Day_MAX_Supply, Color.Gray, isCheck)
        End If
    End Sub

    Sub Badge_low(ByRef isCheck As Boolean)
        If isCheck = True Then
            CommonFuntion.FontChange(label_badge_Start_time_A, Color.Red, isCheck)
            CommonFuntion.FontChange(label_badge_End_time_A, Color.Red, isCheck)
            CommonFuntion.FontChange(label_badge_Base_Amount_A, Color.Red, isCheck)
        Else
            CommonFuntion.FontChange(label_badge_Start_time_A, Color.Gray, isCheck)
            CommonFuntion.FontChange(label_badge_End_time_A, Color.Gray, isCheck)
            CommonFuntion.FontChange(label_badge_Base_Amount_A, Color.Gray, isCheck)
        End If
    End Sub

    Sub Badge_high(ByRef isCheck As Boolean)
        If isCheck = True Then
            CommonFuntion.FontChange(label_badge_Base_Amount_C, Color.Red, isCheck)
            CommonFuntion.FontChange(label_Suppluy_scale_D_C, Color.Red, isCheck)
        Else
            CommonFuntion.FontChange(label_badge_Base_Amount_C, Color.Gray, isCheck)
            CommonFuntion.FontChange(label_Suppluy_scale_D_C, Color.Gray, isCheck)
        End If
    End Sub

    Sub Badge_Temperature(ByRef isCheck As Boolean)
        If isCheck = True Then
            CommonFuntion.FontChange(label_badge_Temperature_MAX, Color.Red, isCheck)
            CommonFuntion.FontChange(label_badge_Temperature_Min, Color.Red, isCheck)
            CommonFuntion.FontChange(label_Supply_scale_T_C_MAX, Color.Red, isCheck)
            CommonFuntion.FontChange(label_Supply_scale_T_C_Min, Color.Red, isCheck)
        Else
            CommonFuntion.FontChange(label_badge_Temperature_MAX, Color.Gray, isCheck)
            CommonFuntion.FontChange(label_badge_Temperature_Min, Color.Gray, isCheck)
            CommonFuntion.FontChange(label_Supply_scale_T_C_MAX, Color.Gray, isCheck)
            CommonFuntion.FontChange(label_Supply_scale_T_C_Min, Color.Gray, isCheck)
        End If
    End Sub




    Private Sub label_Sunset_D_3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_Sunset_D_3.Click, label_Sunset_D.Click
        PageMove(PageView.MainDrive)
    End Sub





    Sub CheckBoxUpdate()
        cb_MaxWait1.BackGround = innerForm_SetComplex1
        cb_MaxWait2.BackGround = innerForm_SetComplex1
        cb_MaxWait3.BackGround = innerForm_SetComplex1
    End Sub


   






    Private Sub cb_area1_1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_area1_9.Click, cb_area1_8.Click, cb_area1_7.Click, cb_area1_6.Click, cb_area1_5.Click, cb_area1_4.Click, cb_area1_3.Click, cb_area1_2.Click, cb_area1_12.Click, cb_area1_11.Click, cb_area1_10.Click, cb_area1_1.Click
        Dim cb As SmartX.SmartCheckBox = CType(sender, SmartX.SmartCheckBox)

        Dim count As Integer = 0
        Dim zone As Integer = 0

        If cb.Name.Length = 10 Then
            count = Convert.ToInt32(cb.Name.Substring(9, 1))
        Else
            count = Convert.ToInt32(cb.Name.Substring(9, 2))
        End If

        If rd_A.Checked = True Then
            cb_SetComplex1_time1_Local(count - 1) = cb.Checked
        ElseIf rd_b.Checked = True Then
            cb_SetComplex2_time1_Local(count - 1) = cb.Checked
        End If


    End Sub

    Private Sub cb_area2_1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_area2_9.Click, cb_area2_8.Click, cb_area2_7.Click, cb_area2_6.Click, cb_area2_5.Click, cb_area2_4.Click, cb_area2_3.Click, cb_area2_2.Click, cb_area2_12.Click, cb_area2_11.Click, cb_area2_10.Click, cb_area2_1.Click
        Dim cb As SmartX.SmartCheckBox = CType(sender, SmartX.SmartCheckBox)

        Dim count As Integer = 0
        Dim zone As Integer = 0

        If cb.Name.Length = 10 Then
            count = Convert.ToInt32(cb.Name.Substring(9, 1))
        Else
            count = Convert.ToInt32(cb.Name.Substring(9, 2))
        End If

        If rd_A.Checked = True Then
            cb_SetComplex1_time2_Local(count - 1) = cb.Checked
        ElseIf rd_b.Checked = True Then
            cb_SetComplex2_time2_Local(count - 1) = cb.Checked
        End If

    End Sub

    Private Sub cb_mix_startSupply_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_mix_startSupply.Click
        If rd_A.Checked = True Then
            cb_mix_start_Local = cb_mix_startSupply.Checked
        ElseIf rd_b.Checked = True Then
            cb_mix_start_2_Local = cb_mix_startSupply.Checked
        End If
    End Sub

    Sub checkboxSetting(ByRef check As Boolean)

        If check = True Then

        ElseIf check = False Then

        End If

    End Sub




    Private Sub rd_A_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rd_A.Click

        ' Dim sunrizeCheck As Integer = 0
        '  Dim sunsetCheck As Integer = 0
        'test_3.Text = label_SetComplex1_time1_Local(0)
        cb_sunStandard.Checked = cb_SetComplex1_Sun_Local
        label_sunRiseTime.Enabled = cb_sunStandard.Checked
        label_sunSetTime.Enabled = cb_sunStandard.Checked
        cb_sunrize_S.Enabled = cb_sunStandard.Checked
        cb_sunset_S.Enabled = cb_sunStandard.Checked
        cb_MaxWait1.Checked = cb_SetComplex1_1_Local(0)
        cb_supply1.Checked = cb_SetComplex1_1_Local(1)
        label_sunRiseTime.Text = label_SetComplex1_Sun_Local(0)
        label_sunSetTime.Text = label_SetComplex1_Sun_Local(1)
        label_sTime1.Text = label_SetComplex1_time1_Local(0)
        label_solar1.Text = label_SetComplex1_time1_Local(2)

        label_wait_Min1.Text = label_SetComplex1_time1_Local(3)

        label_maxMin1.Text = label_SetComplex1_time1_Local(4)
        label_supply1.Text = label_SetComplex1_time1_Local(5)


        cb_area1_1.Checked = cb_SetComplex1_time1_Local(0)
        cb_area1_2.Checked = cb_SetComplex1_time1_Local(1)
        cb_area1_3.Checked = cb_SetComplex1_time1_Local(2)
        cb_area1_4.Checked = cb_SetComplex1_time1_Local(3)
        cb_area1_5.Checked = cb_SetComplex1_time1_Local(4)
        cb_area1_6.Checked = cb_SetComplex1_time1_Local(5)
        cb_area1_7.Checked = cb_SetComplex1_time1_Local(6)
        cb_area1_8.Checked = cb_SetComplex1_time1_Local(7)
        cb_area1_9.Checked = cb_SetComplex1_time1_Local(8)
        cb_area1_10.Checked = cb_SetComplex1_time1_Local(9)
        cb_area1_11.Checked = cb_SetComplex1_time1_Local(10)
        cb_area1_12.Checked = cb_SetComplex1_time1_Local(11)

        cb_MaxWait2.Checked = cb_SetComplex1_2_Local(0)
        cb_supply2.Checked = cb_SetComplex1_2_Local(1)
        label_sTime2.Text = label_SetComplex1_time2_Local(0)
        label_solar2.Text = label_SetComplex1_time2_Local(2)

        label_wait_Min2.Text = label_SetComplex1_time2_Local(3)

        label_maxMin2.Text = label_SetComplex1_time2_Local(4)

        label_supply2.Text = label_SetComplex1_time2_Local(5)


        cb_area2_1.Checked = cb_SetComplex1_time2_Local(0)
        cb_area2_2.Checked = cb_SetComplex1_time2_Local(1)
        cb_area2_3.Checked = cb_SetComplex1_time2_Local(2)
        cb_area2_4.Checked = cb_SetComplex1_time2_Local(3)
        cb_area2_5.Checked = cb_SetComplex1_time2_Local(4)
        cb_area2_6.Checked = cb_SetComplex1_time2_Local(5)
        cb_area2_7.Checked = cb_SetComplex1_time2_Local(6)
        cb_area2_8.Checked = cb_SetComplex1_time2_Local(7)
        cb_area2_9.Checked = cb_SetComplex1_time2_Local(8)
        cb_area2_10.Checked = cb_SetComplex1_time2_Local(9)
        cb_area2_11.Checked = cb_SetComplex1_time2_Local(10)
        cb_area2_12.Checked = cb_SetComplex1_time2_Local(11)

        cb_MaxWait3.Checked = cb_SetComplex1_3_Local(0)
        cb_supply3.Checked = cb_SetComplex1_3_Local(1)
        label_sTime3.Text = label_SetComplex1_time3_Local(0)
        label_eTime3.Text = label_SetComplex1_time3_Local(1)
        label_solar3.Text = label_SetComplex1_time3_Local(2)
        label_wait_Min3.Text = label_SetComplex1_time3_Local(3)
        label_maxMin3.Text = label_SetComplex1_time3_Local(4)
        label_supply3.Text = label_SetComplex1_time3_Local(5)


        cb_area3_1.Checked = cb_SetComplex1_time3_Local(0)
        cb_area3_2.Checked = cb_SetComplex1_time3_Local(1)
        cb_area3_3.Checked = cb_SetComplex1_time3_Local(2)
        cb_area3_4.Checked = cb_SetComplex1_time3_Local(3)
        cb_area3_5.Checked = cb_SetComplex1_time3_Local(4)
        cb_area3_6.Checked = cb_SetComplex1_time3_Local(5)
        cb_area3_7.Checked = cb_SetComplex1_time3_Local(6)
        cb_area3_8.Checked = cb_SetComplex1_time3_Local(7)
        cb_area3_9.Checked = cb_SetComplex1_time3_Local(8)
        cb_area3_10.Checked = cb_SetComplex1_time3_Local(9)
        cb_area3_11.Checked = cb_SetComplex1_time3_Local(10)
        cb_area3_12.Checked = cb_SetComplex1_time3_Local(11)

        If cb_SetComplex1_Sunrize_L = False Then
            cb_sunrize_S.Checked = False
        Else
            cb_sunrize_S.Checked = True
        End If

        If cb_SetComplex1_Sunset_L = False Then
            cb_sunset_S.Checked = False
        Else
            cb_sunset_S.Checked = True
        End If





        If cb_SetComplex1_1_Local(0) = True Then
            CommonFuntion.FontChange(label_maxMin1, Color.Red, True)
        Else
            CommonFuntion.FontChange(label_maxMin1, Color.Gray, False)
        End If

        If cb_SetComplex1_1_Local(1) = True Then
            CommonFuntion.FontChange(label_supply1, Color.Red, True)
        Else
            CommonFuntion.FontChange(label_supply1, Color.Gray, False)
        End If

        If cb_SetComplex1_2_Local(0) = True Then
            CommonFuntion.FontChange(label_maxMin2, Color.Red, True)
        Else
            CommonFuntion.FontChange(label_maxMin2, Color.Gray, False)
        End If

        If cb_SetComplex1_2_Local(1) = True Then
            CommonFuntion.FontChange(label_supply2, Color.Red, True)
        Else
            CommonFuntion.FontChange(label_supply2, Color.Gray, False)
        End If

        If cb_SetComplex1_3_Local(0) = True Then
            CommonFuntion.FontChange(label_maxMin3, Color.Red, True)
        Else
            CommonFuntion.FontChange(label_maxMin3, Color.Gray, False)
        End If

        If cb_SetComplex1_3_Local(1) = True Then
            CommonFuntion.FontChange(label_supply3, Color.Red, True)
        Else
            CommonFuntion.FontChange(label_supply3, Color.Gray, False)
        End If

        cb_mix_startSupply.Checked = cb_mix_start_Local
        innerForm_SetComplex1.BackImage = My.Resources.img_SetComplex1

        '  sunrizeCheck = pb_SetComplex1_Sun_Local(0)
        '  sunsetCheck = pb_SetComplex1_Sun_Local(1)

        If cb_sunStandard.Checked = True Then
            Area1_SunRise_ApplySetting(cb_SetComplex1_Sunrize_L, cb_SetComplex1_Sunset_L)
        Else
            Area1_SunRisw_ApplyClear(0)
        End If


        Mix_CheckBoxSetting(True, Me)

        INPUT_END()

    End Sub
    Private Sub rd_B_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rd_b.Click

        Dim sunrizeCheck As Integer = 0
        Dim sunsetCheck As Integer = 0

        cb_sunStandard.Checked = cb_SetComplex2_Sun_Local
        label_sunRiseTime.Enabled = cb_sunStandard.Checked
        label_sunSetTime.Enabled = cb_sunStandard.Checked
        cb_sunrize_S.Enabled = cb_sunStandard.Checked
        cb_sunset_S.Enabled = cb_sunStandard.Checked
        cb_MaxWait1.Checked = cb_SetComplex2_1_Local(0)
        cb_supply1.Checked = cb_SetComplex2_1_Local(1)




        label_sunRiseTime.Text = label_SetComplex2_Sun_Local(0)
        label_sunSetTime.Text = label_SetComplex2_Sun_Local(1)
        label_sTime1.Text = label_SetComplex2_time1_Local(0)


        label_solar1.Text = label_SetComplex2_time1_Local(2)

        label_wait_Min1.Text = label_SetComplex2_time1_Local(3)

        label_maxMin1.Text = label_SetComplex2_time1_Local(4)
        label_supply1.Text = label_SetComplex2_time1_Local(5)



        cb_area1_1.Checked = cb_SetComplex2_time1_Local(0)
        cb_area1_2.Checked = cb_SetComplex2_time1_Local(1)
        cb_area1_3.Checked = cb_SetComplex2_time1_Local(2)
        cb_area1_4.Checked = cb_SetComplex2_time1_Local(3)
        cb_area1_5.Checked = cb_SetComplex2_time1_Local(4)
        cb_area1_6.Checked = cb_SetComplex2_time1_Local(5)
        cb_area1_7.Checked = cb_SetComplex2_time1_Local(6)
        cb_area1_8.Checked = cb_SetComplex2_time1_Local(7)
        cb_area1_9.Checked = cb_SetComplex2_time1_Local(8)
        cb_area1_10.Checked = cb_SetComplex2_time1_Local(9)
        cb_area1_11.Checked = cb_SetComplex2_time1_Local(10)
        cb_area1_12.Checked = cb_SetComplex2_time1_Local(11)

        cb_MaxWait2.Checked = cb_SetComplex2_2_Local(0)
        cb_supply2.Checked = cb_SetComplex2_2_Local(1)
        label_sTime2.Text = label_SetComplex2_time2_Local(0)
        label_solar2.Text = label_SetComplex2_time2_Local(2)

        label_wait_Min2.Text = label_SetComplex2_time2_Local(3)

        label_maxMin2.Text = label_SetComplex2_time2_Local(4)

        label_supply2.Text = label_SetComplex2_time2_Local(5)


        cb_area2_1.Checked = cb_SetComplex2_time2_Local(0)
        cb_area2_2.Checked = cb_SetComplex2_time2_Local(1)
        cb_area2_3.Checked = cb_SetComplex2_time2_Local(2)
        cb_area2_4.Checked = cb_SetComplex2_time2_Local(3)
        cb_area2_5.Checked = cb_SetComplex2_time2_Local(4)
        cb_area2_6.Checked = cb_SetComplex2_time2_Local(5)
        cb_area2_7.Checked = cb_SetComplex2_time2_Local(6)
        cb_area2_8.Checked = cb_SetComplex2_time2_Local(7)
        cb_area2_9.Checked = cb_SetComplex2_time2_Local(8)
        cb_area2_10.Checked = cb_SetComplex2_time2_Local(9)
        cb_area2_11.Checked = cb_SetComplex2_time2_Local(10)
        cb_area2_12.Checked = cb_SetComplex2_time2_Local(11)

        cb_MaxWait3.Checked = cb_SetComplex2_3_Local(0)
        cb_supply3.Checked = cb_SetComplex2_3_Local(1)
        label_sTime3.Text = label_SetComplex2_time3_Local(0)
        If label_SetComplex2_time3_Local(1) = "00:00" Then
            label_eTime3.Text = label_SetComplex2_time3_Local(0)
        Else
            label_eTime3.Text = label_SetComplex2_time3_Local(1)
        End If
        'label_eTime3.Text = label_SetComplex2_time3_Local(1)
        label_solar3.Text = label_SetComplex2_time3_Local(2)
        label_wait_Min3.Text = label_SetComplex2_time3_Local(3)
        label_maxMin3.Text = label_SetComplex2_time3_Local(4)
        label_supply3.Text = label_SetComplex2_time3_Local(5)


        cb_area3_1.Checked = cb_SetComplex2_time3_Local(0)
        cb_area3_2.Checked = cb_SetComplex2_time3_Local(1)
        cb_area3_3.Checked = cb_SetComplex2_time3_Local(2)
        cb_area3_4.Checked = cb_SetComplex2_time3_Local(3)
        cb_area3_5.Checked = cb_SetComplex2_time3_Local(4)
        cb_area3_6.Checked = cb_SetComplex2_time3_Local(5)
        cb_area3_7.Checked = cb_SetComplex2_time3_Local(6)
        cb_area3_8.Checked = cb_SetComplex2_time3_Local(7)
        cb_area3_9.Checked = cb_SetComplex2_time3_Local(8)
        cb_area3_10.Checked = cb_SetComplex2_time3_Local(9)
        cb_area3_11.Checked = cb_SetComplex2_time3_Local(10)
        cb_area3_12.Checked = cb_SetComplex2_time3_Local(11)

        If cb_SetComplex2_Sunrize_L = False Then
            cb_sunrize_S.Checked = False
        Else
            cb_sunrize_S.Checked = True
        End If

        If cb_SetComplex2_Sunset_L = False Then
            cb_sunset_S.Checked = False
        Else
            cb_sunset_S.Checked = True
        End If




        If cb_SetComplex2_1_Local(0) = True Then
            CommonFuntion.FontChange(label_maxMin1, Color.WhiteSmoke, True)
        Else
            CommonFuntion.FontChange(label_maxMin1, Color.Gray, False)
        End If

        If cb_SetComplex2_1_Local(1) = True Then
            CommonFuntion.FontChange(label_supply1, Color.GreenYellow, True)
        Else
            CommonFuntion.FontChange(label_supply1, Color.Gray, False)
        End If

        If cb_SetComplex2_2_Local(0) = True Then
            CommonFuntion.FontChange(label_maxMin2, Color.WhiteSmoke, True)
        Else
            CommonFuntion.FontChange(label_maxMin2, Color.Gray, False)
        End If

        If cb_SetComplex2_2_Local(1) = True Then
            CommonFuntion.FontChange(label_supply2, Color.GreenYellow, True)
        Else
            CommonFuntion.FontChange(label_supply2, Color.Gray, False)
        End If

        If cb_SetComplex2_3_Local(0) = True Then
            CommonFuntion.FontChange(label_maxMin3, Color.WhiteSmoke, True)
        Else
            CommonFuntion.FontChange(label_maxMin3, Color.Gray, False)
        End If

        If cb_SetComplex2_3_Local(1) = True Then
            CommonFuntion.FontChange(label_supply3, Color.GreenYellow, True)
        Else
            CommonFuntion.FontChange(label_supply3, Color.Gray, False)
        End If

        cb_mix_startSupply.Checked = cb_mix_start_2_Local



        innerForm_SetComplex1.BackImage = My.Resources.img_SetComplex2


        If cb_sunStandard.Checked = True Then
            Area2_SunRise_ApplySetting(cb_SetComplex2_Sunrize_L, cb_SetComplex2_Sunset_L)
        Else
            Area1_SunRisw_ApplyClear(1)
        End If



        Mix_CheckBoxSetting(False, Me)


        INPUT_END()
    End Sub

    Private Sub cb_sunrize_S_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_sunrize_S.Click
        If rd_A.Checked = True Then
            cb_SetComplex1_Sunrize_L = cb_sunrize_S.Checked
        ElseIf rd_b.Checked = True Then
            cb_SetComplex2_Sunrize_L = cb_sunrize_S.Checked
        End If

    End Sub

    Private Sub cb_sunset_S_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_sunset_S.Click
        If rd_A.Checked = True Then
            cb_SetComplex1_Sunset_L = cb_sunset_S.Checked
        ElseIf rd_b.Checked = True Then
            cb_SetComplex2_Sunset_L = cb_sunset_S.Checked
        End If

    End Sub

    '////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////// B
    Private Sub cb_solarCheck_C_B_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_solarCheck_C_B.Click
        INPUT_END()
        SolarCheck_C_B(cb_solarCheck_C_B.Checked)
    End Sub

    Private Sub cb_solarCheck_S_B_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_solarCheck_S_B.Click
        INPUT_END()
        SolarCheck_S_B(cb_solarCheck_S_B.Checked)
    End Sub
    Private Sub cb_1Day_MAX_Supply_B_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_1Day_MAX_Supply_B.Click
        INPUT_END()
        OneDay_MAX_Supply(cb_1Day_MAX_Supply_B.Checked)
    End Sub


    Sub SolarCheck_C_B(ByRef isCheck As Boolean)
        If isCheck = True Then
            CommonFuntion.FontChange(label_solar_time_C_B, Color.Red, isCheck)
            CommonFuntion.FontChange(label_WindPower_C_B, Color.Red, isCheck)
            CommonFuntion.FontChange(label_EC_C_B, Color.Red, isCheck)
        Else
            CommonFuntion.FontChange(label_solar_time_C_B, Color.Gray, isCheck)
            CommonFuntion.FontChange(label_WindPower_C_B, Color.Gray, isCheck)
            CommonFuntion.FontChange(label_EC_C_B, Color.Gray, isCheck)
        End If
    End Sub

    Sub SolarCheck_S_B(ByRef isCheck As Boolean)
        If isCheck = True Then
            CommonFuntion.FontChange(label_solar_time_S_B, Color.Red, isCheck)
            CommonFuntion.FontChange(label_WindPower_S_B, Color.Red, isCheck)
            CommonFuntion.FontChange(label_EC_S_B, Color.Red, isCheck)
        Else
            CommonFuntion.FontChange(label_solar_time_S_B, Color.Gray, isCheck)
            CommonFuntion.FontChange(label_WindPower_S_B, Color.Gray, isCheck)
            CommonFuntion.FontChange(label_EC_S_B, Color.Gray, isCheck)
        End If
    End Sub


   

    Sub OneDay_MAX_Supply_B(ByRef isCheck As Boolean)
        If isCheck = True Then
            CommonFuntion.FontChange(label_1Day_MAX_Supply_B, Color.Red, isCheck)
        Else
            CommonFuntion.FontChange(label_1Day_MAX_Supply_B, Color.Gray, isCheck)
        End If
    End Sub

   
    Private Sub label_WindPower_C_B_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_WindPower_C_B.Click
        INPUT_DATA_Setting(label_WindPower_C_B, LabelType.bigInt, "10", "150", 99)   ' 10식 증가
        Timer_Setting()
    End Sub

    Private Sub label_solar_time_C_B_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_solar_time_C_B.Click
        INPUT_DATA_Setting(label_solar_time_C_B, LabelType.int, "10", "60", 99)
        Timer_Setting()
    End Sub

    Private Sub label_EC_C_B_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_EC_C_B.Click
        INPUT_DATA_Setting(label_EC_C_B, LabelType.float, "0.1", "2.0", 99)
        Timer_Setting()
    End Sub

    Private Sub label_WindPower_S_B_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_WindPower_S_B.Click
        INPUT_DATA_Setting(label_WindPower_S_B, LabelType.bigInt, "160", "990", 99)
        Timer_Setting()
    End Sub

    Private Sub label_solar_time_S_B_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_solar_time_S_B.Click
        INPUT_DATA_Setting(label_solar_time_S_B, LabelType.int, "10", "60", 99)
        Timer_Setting()
    End Sub

    Private Sub label_EC_S_B_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_EC_S_B.Click
        INPUT_DATA_Setting(label_EC_S_B, LabelType.float, "0.1", "2.0", 99)
        Timer_Setting()
    End Sub

    Private Sub label_1Day_MAX_Supply_B_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_1Day_MAX_Supply_B.Click
        INPUT_DATA_Setting(label_1Day_MAX_Supply_B, LabelType.int, "3", "60", 99)
        Timer_Setting()
    End Sub

    Private Sub btn_back4_B_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_back4_B.Click
        INPUT_END()
        PageMove(PageView.SetComplex1)
    End Sub

    Private Sub btn_saveComplex4_B_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_saveComplex4_B.Click
        If S0ST_BT1 = 0 Then    '공급중
            INPUT_END()
           
            SetComplex4_Setting.dataSave(Me)



            SaveEvent()
            If radio_SetCom(0) = 1 Then
                SetComplex4_Event.DataSave(Global_value.Set_Control_Mix_Form, "#SR")
            End If
        Else
            SaveErrorEvent()
        End If
    End Sub




    Private Sub cb_area3_1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_area3_9.Click, cb_area3_8.Click, cb_area3_7.Click, cb_area3_6.Click, cb_area3_5.Click, cb_area3_4.Click, cb_area3_3.Click, cb_area3_2.Click, cb_area3_12.Click, cb_area3_11.Click, cb_area3_10.Click, cb_area3_1.Click
        Dim cb As SmartX.SmartCheckBox = CType(sender, SmartX.SmartCheckBox)

        Dim count As Integer = 0
        Dim zone As Integer = 0

        If cb.Name.Length = 10 Then
            count = Convert.ToInt32(cb.Name.Substring(9, 1))
        Else
            count = Convert.ToInt32(cb.Name.Substring(9, 2))
        End If

        If rd_A.Checked = True Then
            cb_SetComplex1_time3_Local(count - 1) = cb.Checked
        ElseIf rd_b.Checked = True Then
            cb_SetComplex2_time3_Local(count - 1) = cb.Checked
        End If
    End Sub

    Public Sub ViewInit()
        rd_A.Checked = True
        cb_sunStandard.Checked = cb_SetComplex1_Sun_Local
        label_sunRiseTime.Enabled = cb_sunStandard.Checked
        label_sunSetTime.Enabled = cb_sunStandard.Checked
        cb_sunrize_S.Enabled = cb_sunStandard.Checked
        cb_sunset_S.Enabled = cb_sunStandard.Checked
        cb_MaxWait1.Checked = cb_SetComplex1_1_Local(0)
        cb_supply1.Checked = cb_SetComplex1_1_Local(1)
        label_sunRiseTime.Text = label_SetComplex1_Sun_Local(0)
        label_sunSetTime.Text = label_SetComplex1_Sun_Local(1)
        label_sTime1.Text = label_SetComplex1_time1_Local(0)
        label_solar1.Text = label_SetComplex1_time1_Local(2)

        label_wait_Min1.Text = label_SetComplex1_time1_Local(3)

        label_maxMin1.Text = label_SetComplex1_time1_Local(4)
        label_supply1.Text = label_SetComplex1_time1_Local(5)


        cb_area1_1.Checked = cb_SetComplex1_time1_Local(0)
        cb_area1_2.Checked = cb_SetComplex1_time1_Local(1)
        cb_area1_3.Checked = cb_SetComplex1_time1_Local(2)
        cb_area1_4.Checked = cb_SetComplex1_time1_Local(3)
        cb_area1_5.Checked = cb_SetComplex1_time1_Local(4)
        cb_area1_6.Checked = cb_SetComplex1_time1_Local(5)
        cb_area1_7.Checked = cb_SetComplex1_time1_Local(6)
        cb_area1_8.Checked = cb_SetComplex1_time1_Local(7)
        cb_area1_9.Checked = cb_SetComplex1_time1_Local(8)
        cb_area1_10.Checked = cb_SetComplex1_time1_Local(9)
        cb_area1_11.Checked = cb_SetComplex1_time1_Local(10)
        cb_area1_12.Checked = cb_SetComplex1_time1_Local(11)

        cb_MaxWait2.Checked = cb_SetComplex1_2_Local(0)
        cb_supply2.Checked = cb_SetComplex1_2_Local(1)
        label_sTime2.Text = label_SetComplex1_time2_Local(0)
        label_solar2.Text = label_SetComplex1_time2_Local(2)

        label_wait_Min2.Text = label_SetComplex1_time2_Local(3)

        label_maxMin2.Text = label_SetComplex1_time2_Local(4)

        label_supply2.Text = label_SetComplex1_time2_Local(5)


        cb_area2_1.Checked = cb_SetComplex1_time2_Local(0)
        cb_area2_2.Checked = cb_SetComplex1_time2_Local(1)
        cb_area2_3.Checked = cb_SetComplex1_time2_Local(2)
        cb_area2_4.Checked = cb_SetComplex1_time2_Local(3)
        cb_area2_5.Checked = cb_SetComplex1_time2_Local(4)
        cb_area2_6.Checked = cb_SetComplex1_time2_Local(5)
        cb_area2_7.Checked = cb_SetComplex1_time2_Local(6)
        cb_area2_8.Checked = cb_SetComplex1_time2_Local(7)
        cb_area2_9.Checked = cb_SetComplex1_time2_Local(8)
        cb_area2_10.Checked = cb_SetComplex1_time2_Local(9)
        cb_area2_11.Checked = cb_SetComplex1_time2_Local(10)
        cb_area2_12.Checked = cb_SetComplex1_time2_Local(11)

        cb_MaxWait3.Checked = cb_SetComplex1_3_Local(0)
        cb_supply3.Checked = cb_SetComplex1_3_Local(1)
        label_sTime3.Text = label_SetComplex1_time3_Local(0)
        label_eTime3.Text = label_SetComplex1_time3_Local(1)
        label_solar3.Text = label_SetComplex1_time3_Local(2)
        label_wait_Min3.Text = label_SetComplex1_time3_Local(3)
        label_maxMin3.Text = label_SetComplex1_time3_Local(4)
        label_supply3.Text = label_SetComplex1_time3_Local(5)


        cb_area3_1.Checked = cb_SetComplex1_time3_Local(0)
        cb_area3_2.Checked = cb_SetComplex1_time3_Local(1)
        cb_area3_3.Checked = cb_SetComplex1_time3_Local(2)
        cb_area3_4.Checked = cb_SetComplex1_time3_Local(3)
        cb_area3_5.Checked = cb_SetComplex1_time3_Local(4)
        cb_area3_6.Checked = cb_SetComplex1_time3_Local(5)
        cb_area3_7.Checked = cb_SetComplex1_time3_Local(6)
        cb_area3_8.Checked = cb_SetComplex1_time3_Local(7)
        cb_area3_9.Checked = cb_SetComplex1_time3_Local(8)
        cb_area3_10.Checked = cb_SetComplex1_time3_Local(9)
        cb_area3_11.Checked = cb_SetComplex1_time3_Local(10)
        cb_area3_12.Checked = cb_SetComplex1_time3_Local(11)

        If cb_SetComplex1_Sunrize_L = False Then
            cb_sunrize_S.Checked = False
        Else
            cb_sunrize_S.Checked = True
        End If

        If cb_SetComplex1_Sunset_L = False Then
            cb_sunset_S.Checked = False
        Else
            cb_sunset_S.Checked = True
        End If





        If cb_SetComplex1_1_Local(0) = True Then
            CommonFuntion.FontChange(label_maxMin1, Color.Red, True)
        Else
            CommonFuntion.FontChange(label_maxMin1, Color.Gray, False)
        End If

        If cb_SetComplex1_1_Local(1) = True Then
            CommonFuntion.FontChange(label_supply1, Color.Red, True)
        Else
            CommonFuntion.FontChange(label_supply1, Color.Gray, False)
        End If

        If cb_SetComplex1_2_Local(0) = True Then
            CommonFuntion.FontChange(label_maxMin2, Color.Red, True)
        Else
            CommonFuntion.FontChange(label_maxMin2, Color.Gray, False)
        End If

        If cb_SetComplex1_2_Local(1) = True Then
            CommonFuntion.FontChange(label_supply2, Color.Red, True)
        Else
            CommonFuntion.FontChange(label_supply2, Color.Gray, False)
        End If

        If cb_SetComplex1_3_Local(0) = True Then
            CommonFuntion.FontChange(label_maxMin3, Color.Red, True)
        Else
            CommonFuntion.FontChange(label_maxMin3, Color.Gray, False)
        End If

        If cb_SetComplex1_3_Local(1) = True Then
            CommonFuntion.FontChange(label_supply3, Color.Red, True)
        Else
            CommonFuntion.FontChange(label_supply3, Color.Gray, False)
        End If

        cb_mix_startSupply.Checked = cb_mix_start_Local
        innerForm_SetComplex1.BackImage = My.Resources.img_SetComplex1

        '  sunrizeCheck = pb_SetComplex1_Sun_Local(0)
        '  sunsetCheck = pb_SetComplex1_Sun_Local(1)

        If cb_sunStandard.Checked = True Then
            Area1_SunRise_ApplySetting(cb_SetComplex1_Sunrize_L, cb_SetComplex1_Sunset_L)
        Else
            Area1_SunRisw_ApplyClear(0)
        End If


        Mix_CheckBoxSetting(True, Me)

        INPUT_END()
    End Sub
End Class