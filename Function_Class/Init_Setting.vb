Module Init_Setting


    Sub Area_Init()

        If onLoad = True Then
            If cb_SetBase(0) = True Or cb_SetBase(1) = True Or cb_SetBase(2) = True And radio_SetBase(12) = 0 Then ' [phg] 기초사항설정 주변장치
                If Main.SmartSerialPort1.IsOpen = False Then
                    Main.SmartSerialPort1.PortNo = SmartX.SmartSerialPort.COMPORTNO.COM2                  '포트 설정
                    Main.SmartSerialPort1.Baud_Rate = SmartX.SmartSerialPort.BAUDRATE._38400bps '보드레이트 설정
                    Main.SmartSerialPort1.FrameBufferSize = 40000                                     '버퍼사이즈 설정
                    Main.SmartSerialPort1.ReadTimeout = 20                                            'ReadTimeout 설정

                    Main.SmartSerialPort1.ErrorCode_Location = SmartX.SmartSerialPort.ERRORCODELOCATION.HEADER    'Error 위치 설정
                    Main.SmartSerialPort1.FrameSeparationType = SmartX.SmartSerialPort.FRAMESEPARATIONTYPES.STXANDETX 'NONEFRAME_READTIMEOUT 'FrameType 설정
                    Main.SmartSerialPort1.RS485SoftwareDetection = False                                 '485 Software 설정
                    Main.SmartSerialPort1.ReceiveFrameDebugMode = False                                  'Debug모드 설정
                    Main.SmartSerialPort1.ErrorCheckMode = SmartX.SmartSerialPort.ERRORCHECK.NONE        'Error 모드 설정
                    Main.SmartSerialPort1.ErrorCheckCodeType = SmartX.SmartSerialPort.ERRORCHECKCODETYPES.BINARY 'ErrorCode의 타입을 설정
                    Main.SmartSerialPort1.ReceiveDetect = SmartX.SmartSerialPort.RECEIVEDETECTTYPE.EVENT_QUEUE    'Event, Polling 선택
                    Main.SmartSerialPort1.Open()
                End If


            Else
                If Main.SmartSerialPort1.IsOpen = True Then Main.SmartSerialPort1.Close()
            End If
        End If



        If Global_value.Set_Config_Form.radio_FlowMeter_N.Checked = True Then                       '유량계 유무에 따른 이미지 변경
            If Global_value.Set_Config_Form.radio_supply_min.Checked = True Then
                Global_value.Set_Drive_Form.innerForm_AreaSet.BackImage = My.Resources.img_AreaSet3

            Else
                Global_value.Set_Drive_Form.innerForm_AreaSet.BackImage = My.Resources.img_AreaSet1
            End If


            CommonFuntion.RadioButtonChange(Global_value.Set_Drive_Form.radio_MeterSupply, Color.Gray, False, Global_value.Set_Drive_Form.radio_MeterSupply.Checked)
            CommonFuntion.RadioButtonChange(Global_value.Set_Drive_Form.radio_supply_meter, Color.Gray, False, Global_value.Set_Drive_Form.radio_supply_meter.Checked)
            Global_value.Set_Drive_Form.radio_TimeSupply.Checked = True
            radio_AreaSet_SupplyType = 1
            SupplyTypeChange(2)
        Else
            If Global_value.Set_Drive_Form.radio_MeterSupply.Checked = True Then
                Global_value.Set_Drive_Form.innerForm_AreaSet.BackImage = My.Resources.img_AreaSet2
                SupplyTypeChange(1)
                radio_AreaSet_SupplyType = 0
            Else
                If Global_value.Set_Config_Form.radio_supply_min.Checked = True Then
                    Global_value.Set_Drive_Form.innerForm_AreaSet.BackImage = My.Resources.img_AreaSet3

                Else
                    Global_value.Set_Drive_Form.innerForm_AreaSet.BackImage = My.Resources.img_AreaSet1
                End If

                radio_AreaSet_SupplyType = 1
            End If


            CommonFuntion.RadioButtonChange(Global_value.Set_Drive_Form.radio_MeterSupply, Color.White, True, False)
            CommonFuntion.RadioButtonChange(Global_value.Set_Drive_Form.radio_supply_meter, Color.White, True, False)
        End If



        'If Global_value.Set_Config_Form.cb_sensor_3_W_A.Checked = True Then   '기초 사항 설정 배지무게 센서 체크시 라디오 버튼동작상태
        '    Global_value.Set_Config_Form.radio_sensor_1.Enabled = True
        '    Global_value.Set_Config_Form.radio_sensor_2.Enabled = True
        'Else
        '    Global_value.Set_Config_Form.radio_sensor_1.Enabled = False
        '    Global_value.Set_Config_Form.radio_sensor_2.Enabled = False
        'End If



        SideAreaValueSetting()    ' 재배작물에 따른 옆면적 지수 값 
        Set_Config_Init()
        Set_Control_Mix_Init()    ' 복합제어 세팅
        Set_Control_Time_Init()
        Set_Control_WatherInputLine_Setting()
        SetAlert_Init()
        ControlMode_Init()
        AreaSet_Init()
        Set_Value_Init()
        MixControlFuntionSetting()
        onLoad = True


    End Sub


    Sub SideAreaValueSetting()



        Select Case combo_SetBase(0)
            Case 0 '방울 토마토
                SideAreaIndexValue = 3
            Case 1 '완숙 토마토
                SideAreaIndexValue = 3
            Case 2 '파프리카
                SideAreaIndexValue = 3
            Case 3 '딸기
                SideAreaIndexValue = 3
            Case 4 ' 오이
                SideAreaIndexValue = 3
            Case 5 '수박
                SideAreaIndexValue = 3
            Case 6 ' 호박
                SideAreaIndexValue = 3
            Case Else '그외 ..
                SideAreaIndexValue = 3


        End Select




    End Sub

    Sub Set_Config_Init()

        'If Base_SettingValue.AreaSetting = False Then

        '    Global_value.Set_Config_Form.ud_Area2_2_cnt.Enabled = False
        '    Global_value.Set_Config_Form.ud_Area2_2_cnt.TextColor = Color.Gray
        '    Global_value.Set_Config_Form.ud_Area2_2_cnt.TxtValue = "-"

        'Else
        '    Global_value.Set_Config_Form.ud_Area2_2_cnt.Enabled = True
        '    Global_value.Set_Config_Form.ud_Area2_2_cnt.TextColor = Color.Gold
        '    Global_value.Set_Config_Form.ud_Area2_2_cnt.TxtValue = "0"
        'End If
    End Sub

    Sub Set_Value_Init()
        If cb_SetValve(0) = True Then
            CommonFuntion.UpDownButtonChange(Global_value.Set_Config_Form.ud_agitator_StartTime, Color.Gray, False)
            CommonFuntion.UpDownButtonChange(Global_value.Set_Config_Form.ud_agitator_EndTime, Color.Gray, False)
            CommonFuntion.UpDownButtonChange(Global_value.Set_Config_Form.ud_agitator_PlayTime, Color.Gray, False)
            CommonFuntion.UpDownButtonChange(Global_value.Set_Config_Form.ud_agitator_StopTime, Color.Gray, False)
        ElseIf cb_SetValve(0) = False Then
            CommonFuntion.UpDownButtonChange(Global_value.Set_Config_Form.ud_agitator_StartTime, Color.Gold, True)
            CommonFuntion.UpDownButtonChange(Global_value.Set_Config_Form.ud_agitator_EndTime, Color.Gold, True)
            CommonFuntion.UpDownButtonChange(Global_value.Set_Config_Form.ud_agitator_PlayTime, Color.Gold, True)
            CommonFuntion.UpDownButtonChange(Global_value.Set_Config_Form.ud_agitator_StopTime, Color.Gold, True)
        End If
    End Sub


    Sub Set_Control_Mix_Init()

        Dim set_Contrl_Mix_Area1_1_Label() As SmartX.SmartCheckBox = {Global_value.Set_Control_Mix_Form.cb_area1_1, _
                                                                    Global_value.Set_Control_Mix_Form.cb_area1_2, _
                                                                    Global_value.Set_Control_Mix_Form.cb_area1_3, _
                                                                    Global_value.Set_Control_Mix_Form.cb_area1_4, _
                                                                    Global_value.Set_Control_Mix_Form.cb_area1_5, _
                                                                    Global_value.Set_Control_Mix_Form.cb_area1_6, _
                                                                    Global_value.Set_Control_Mix_Form.cb_area1_7, _
                                                                    Global_value.Set_Control_Mix_Form.cb_area1_8, _
                                                                    Global_value.Set_Control_Mix_Form.cb_area1_9, _
                                                                    Global_value.Set_Control_Mix_Form.cb_area1_10, _
                                                                    Global_value.Set_Control_Mix_Form.cb_area1_11, _
                                                                    Global_value.Set_Control_Mix_Form.cb_area1_12}

        Dim set_Contrl_Mix_Area1_2_Label() As SmartX.SmartCheckBox = {Global_value.Set_Control_Mix_Form.cb_area2_1, _
                                                                    Global_value.Set_Control_Mix_Form.cb_area2_2, _
                                                                    Global_value.Set_Control_Mix_Form.cb_area2_3, _
                                                                    Global_value.Set_Control_Mix_Form.cb_area2_4, _
                                                                    Global_value.Set_Control_Mix_Form.cb_area2_5, _
                                                                    Global_value.Set_Control_Mix_Form.cb_area2_6, _
                                                                    Global_value.Set_Control_Mix_Form.cb_area2_7, _
                                                                    Global_value.Set_Control_Mix_Form.cb_area2_8, _
                                                                    Global_value.Set_Control_Mix_Form.cb_area2_9, _
                                                                    Global_value.Set_Control_Mix_Form.cb_area2_10, _
                                                                    Global_value.Set_Control_Mix_Form.cb_area2_11, _
                                                                    Global_value.Set_Control_Mix_Form.cb_area2_12}

        Dim set_Contrl_Mix_Area1_3_Label() As SmartX.SmartCheckBox = {Global_value.Set_Control_Mix_Form.cb_area3_1, _
                                                              Global_value.Set_Control_Mix_Form.cb_area3_2, _
                                                              Global_value.Set_Control_Mix_Form.cb_area3_3, _
                                                              Global_value.Set_Control_Mix_Form.cb_area3_4, _
                                                              Global_value.Set_Control_Mix_Form.cb_area3_5, _
                                                              Global_value.Set_Control_Mix_Form.cb_area3_6, _
                                                              Global_value.Set_Control_Mix_Form.cb_area3_7, _
                                                              Global_value.Set_Control_Mix_Form.cb_area3_8, _
                                                              Global_value.Set_Control_Mix_Form.cb_area3_9, _
                                                              Global_value.Set_Control_Mix_Form.cb_area3_10, _
                                                              Global_value.Set_Control_Mix_Form.cb_area3_11, _
                                                              Global_value.Set_Control_Mix_Form.cb_area3_12}


        'Dim set_Contrl_Mix_Area2_1_Label() As SmartX.SmartCheckBox = {Global_value.Set_Control_Mix_Form.cb_area1_1_2, _
        '                                                            Global_value.Set_Control_Mix_Form.cb_area1_2_2, _
        '                                                            Global_value.Set_Control_Mix_Form.cb_area1_3_2, _
        '                                                            Global_value.Set_Control_Mix_Form.cb_area1_4_2, _
        '                                                            Global_value.Set_Control_Mix_Form.cb_area1_5_2, _
        '                                                            Global_value.Set_Control_Mix_Form.cb_area1_6_2, _
        '                                                            Global_value.Set_Control_Mix_Form.cb_area1_7_2, _
        '                                                            Global_value.Set_Control_Mix_Form.cb_area1_8_2, _
        '                                                            Global_value.Set_Control_Mix_Form.cb_area1_9_2, _
        '                                                            Global_value.Set_Control_Mix_Form.cb_area1_10_2, _
        '                                                            Global_value.Set_Control_Mix_Form.cb_area1_11_2, _
        '                                                            Global_value.Set_Control_Mix_Form.cb_area1_12_2}





        Dim set_Drive_SelfControl() As SmartX.SmartCheckBox = {Global_value.Set_Drive_Form.cb_SelfControl_Area1, _
                                                                Global_value.Set_Drive_Form.cb_SelfControl_Area2, _
                                                                Global_value.Set_Drive_Form.cb_SelfControl_Area3, _
                                                                Global_value.Set_Drive_Form.cb_SelfControl_Area4, _
                                                                Global_value.Set_Drive_Form.cb_SelfControl_Area5, _
                                                                Global_value.Set_Drive_Form.cb_SelfControl_Area6, _
                                                                Global_value.Set_Drive_Form.cb_SelfControl_Area7, _
                                                                Global_value.Set_Drive_Form.cb_SelfControl_Area8, _
                                                                Global_value.Set_Drive_Form.cb_SelfControl_Area9, _
                                                                Global_value.Set_Drive_Form.cb_SelfControl_Area10, _
                                                                Global_value.Set_Drive_Form.cb_SelfControl_Area11, _
                                                                Global_value.Set_Drive_Form.cb_SelfControl_Area12}





        If Global_value.Set_Control_Mix_Form.cb_sunStandard.Checked = True Then   '1지역 일출일몰적용에 따른 시간 세팅
            Global_value.Set_Control_Mix_Form.Area1_SunRise_ApplySetting(cb_SetComplex1_Sunrize_L, cb_SetComplex1_Sunset_L)
        End If

        'If Global_value.Set_Control_Mix_Form.cb_sunStandard_2.Checked = True Then '2지역 일출일목적용에 따른 시간 세팅
        '    Global_value.Set_Control_Mix_Form.Area2_SunRise_ApplySetting()
        'End If


        Dim areaCount As Integer = 0
        Dim areaConut2 As Integer = 0
        Dim areaConut3 As Integer = 0

        If Base_SettingValue.AreaSetting = False Then   '1지역만 사용

            areaCount = Base_SettingValue.Area2
            areaConut2 = Base_SettingValue.Area2
            areaConut3 = Base_SettingValue.Area2
            ' Global_value.Set_Control_Mix_Form.radio_A.Checked = True
            ' Global_value.Set_Control_Mix_Form.radio_B.Checked = False

            Global_value.Set_Control_Mix_Form.rd_b.Enabled = False
        Else                                        '2지역 사용

            areaCount = Base_SettingValue.Area2 + Base_SettingValue.Area3
            areaConut2 = Base_SettingValue.Area2
            areaConut3 = Base_SettingValue.Area3

            ' Global_value.Set_Control_Mix_Form.radio_A.Checked = True
            ' Global_value.Set_Control_Mix_Form.radio_B.Checked = False

            Global_value.Set_Control_Mix_Form.rd_b.Enabled = True
        End If


        For i As Integer = 0 To 11    '1~2지역 구역 체크박스

            If onLoad = True Then ' 부팅 후 
                CommonFuntion.CheckBoxChange2(set_Contrl_Mix_Area1_1_Label(i), Color.White, True, False)
                CommonFuntion.CheckBoxChange2(set_Contrl_Mix_Area1_2_Label(i), Color.White, True, False)
                CommonFuntion.CheckBoxChange2(set_Contrl_Mix_Area1_3_Label(i), Color.White, True, False)
                '    CommonFuntion.CheckBoxChange2(set_Contrl_Mix_Area2_1_Label(i), Color.White, True, False)
            Else
                CommonFuntion.CheckBoxChange3(set_Contrl_Mix_Area1_1_Label(i), Color.White, True)
                CommonFuntion.CheckBoxChange3(set_Contrl_Mix_Area1_2_Label(i), Color.White, True)
                CommonFuntion.CheckBoxChange3(set_Contrl_Mix_Area1_3_Label(i), Color.White, True)
                'CommonFuntion.CheckBoxChange(set_Contrl_Mix_Area2_1_Label(i), Color.White, True)
            End If


        Next





        For i As Integer = areaConut2 + 1 To 12

            CommonFuntion.CheckBoxChange(set_Contrl_Mix_Area1_1_Label(i - 1), Color.Gray, False)
            CommonFuntion.CheckBoxChange(set_Contrl_Mix_Area1_2_Label(i - 1), Color.Gray, False)
            CommonFuntion.CheckBoxChange(set_Contrl_Mix_Area1_3_Label(i - 1), Color.Gray, False)

            CommonFuntion.CheckBoxChange(set_Drive_SelfControl(i - 1), Color.Gray, False)

        Next


        'For i As Integer = 1 To 12
        '    If i < areaConut2 + 1 Or i > areaConut2 + areaConut3 Then
        '        CommonFuntion.CheckBoxChange(set_Contrl_Mix_Area2_1_Label(i - 1), Color.Gray, False)
        '    End If
        'Next


        If onLoad = True And areaSupplyChangeCheck = True Then

            For i As Integer = 0 To areaConut2 - 1

                set_Contrl_Mix_Area1_1_Label(i).Checked = True
                set_Contrl_Mix_Area1_2_Label(i).Checked = True
                set_Contrl_Mix_Area1_3_Label(i).Checked = True
                cb_SetComplex1_time1_Local(i) = True
                cb_SetComplex1_time2_Local(i) = True
                cb_SetComplex1_time3_Local(i) = True
            Next

            For i As Integer = 0 To 11
                If i + 1 > areaConut2 And i + 1 <= areaConut2 + areaConut3 Then
                    cb_SetComplex2_time1_Local(i) = True
                    cb_SetComplex2_time2_Local(i) = True
                    cb_SetComplex2_time3_Local(i) = True
                End If
            Next

    
        ElseIf onLoad = True And areaSupplyChangeCheck = False Then

            For i As Integer = 0 To 11
                set_Contrl_Mix_Area1_1_Label(i).Checked = cb_SetComplex1_time1(i)
                set_Contrl_Mix_Area1_2_Label(i).Checked = cb_SetComplex1_time2(i)
                set_Contrl_Mix_Area1_3_Label(i).Checked = cb_SetComplex1_time3(i)
                cb_SetComplex1_time1_Local(i) = cb_SetComplex1_time1(i)
                cb_SetComplex1_time2_Local(i) = cb_SetComplex1_time2(i)
                cb_SetComplex1_time3_Local(i) = cb_SetComplex1_time3(i)
            Next

            For i As Integer = 0 To 11
                If i + 1 > areaConut2 And i + 1 <= areaConut2 + areaConut3 Then
                    cb_SetComplex2_time1_Local(i) = cb_SetComplex2_time1(i)
                    cb_SetComplex2_time2_Local(i) = cb_SetComplex2_time2(i)
                    cb_SetComplex2_time3_Local(i) = cb_SetComplex2_time3(i)
                    cb_SetComplex2_time1_Local(i) = cb_SetComplex2_time1(i)
                    cb_SetComplex2_time2_Local(i) = cb_SetComplex2_time2(i)
                    cb_SetComplex2_time3_Local(i) = cb_SetComplex2_time3(i)
                End If
            Next


        End If










        '1,2지역 최대 몇분후 강제공급, 공급량 조절 컨트롤
        If Global_value.Set_Control_Mix_Form.cb_MaxWait1.Checked = True Then
            CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_maxMin1, Color.WhiteSmoke, True)
        Else
            CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_maxMin1, Color.Gray, False)
        End If

        If Global_value.Set_Control_Mix_Form.cb_supply1.Checked = True Then
            CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_supply1, Color.GreenYellow, True)
        Else
            CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_supply1, Color.Gray, False)
        End If

        If Global_value.Set_Control_Mix_Form.cb_MaxWait2.Checked = True Then
            CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_maxMin2, Color.WhiteSmoke, True)
        Else
            CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_maxMin2, Color.Gray, False)
        End If

        If Global_value.Set_Control_Mix_Form.cb_supply2.Checked = True Then
            CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_supply2, Color.GreenYellow, True)
        Else
            CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_supply2, Color.Gray, False)
        End If

        If Global_value.Set_Control_Mix_Form.cb_MaxWait3.Checked = True Then
            CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_maxMin3, Color.WhiteSmoke, True)
        Else
            CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_maxMin3, Color.Gray, False)
        End If

        If Global_value.Set_Control_Mix_Form.cb_supply3.Checked = True Then
            CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_supply3, Color.GreenYellow, True)
        Else
            CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_supply3, Color.Gray, False)
        End If

        'If Global_value.Set_Control_Mix_Form.cb_MaxWait1_2.Checked = True Then
        '    CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_maxMin1_2, Color.WhiteSmoke, True)
        'Else
        '    CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_maxMin1_2, Color.Gray, False)
        'End If

        'If Global_value.Set_Control_Mix_Form.cb_supply1_2.Checked = True Then
        '    CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_supply1_2, Color.GreenYellow, True)
        'Else
        '    CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_supply1_2, Color.Gray, False)
        'End If








        'If Base_SettingValue.AreaSetting = False Then

        'Global_value.Set_Control_Mix_Form.Area2_1_Update()
        'Global_value.Set_Control_Mix_Form.Area3_1_Update()


        'End If







    End Sub

    Sub Set_EtcLineControl()
        '구역설정 흡입 라인 세팅
        If Global_value.Set_Config_Form.radio_Cline_1.Checked = True Then 'c 사용안함
            Global_value.Set_Drive_Form.cb_ph_CLine_Check.Enabled = True
            Global_value.Set_Drive_Form.cb_ph_CLine_Check.CheckBoxBackColor = Color.White
        Else
            Global_value.Set_Drive_Form.cb_ph_CLine_Check.Enabled = False
            Global_value.Set_Drive_Form.cb_ph_CLine_Check.CheckBoxBackColor = Color.Gray
        End If

        If Global_value.Set_Config_Form.radio_Dline_4.Checked = True Then   'd 사용안함
            Global_value.Set_Drive_Form.cb_ec_DLine_Check.Enabled = False
            Global_value.Set_Drive_Form.cb_ec_DLine_Check.CheckBoxBackColor = Color.Gray
            Global_value.Set_Drive_Form.cb_ph_DLine_Check.Enabled = False
            Global_value.Set_Drive_Form.cb_ph_DLine_Check.CheckBoxBackColor = Color.Gray
        End If

        If Global_value.Set_Config_Form.radio_Eline_3.Checked = True Then    'e 사용안함
            Global_value.Set_Drive_Form.cb_ec_ELine_Check.Enabled = False
            Global_value.Set_Drive_Form.cb_ec_ELine_Check.CheckBoxBackColor = Color.Gray
        End If


        If Global_value.Set_Config_Form.radio_Dline_1.Checked = True And Global_value.Set_Config_Form.radio_Eline_1.Checked = True Then 'd,e라인 ec용액
            Global_value.Set_Drive_Form.cb_ec_DLine_Check.Enabled = True
            Global_value.Set_Drive_Form.cb_ec_DLine_Check.CheckBoxBackColor = Color.White
            Global_value.Set_Drive_Form.cb_ec_ELine_Check.Enabled = True
            Global_value.Set_Drive_Form.cb_ec_ELine_Check.CheckBoxBackColor = Color.White
            Global_value.Set_Drive_Form.cb_ph_DLine_Check.Enabled = False
            Global_value.Set_Drive_Form.cb_ph_DLine_Check.CheckBoxBackColor = Color.Gray

        End If

        If Global_value.Set_Config_Form.radio_Dline_2.Checked = True Then   ' D라인 알칼리
            Global_value.Set_Drive_Form.cb_ec_DLine_Check.Enabled = False
            Global_value.Set_Drive_Form.cb_ec_DLine_Check.CheckBoxBackColor = Color.Gray
            Global_value.Set_Drive_Form.cb_ec_ELine_Check.Enabled = False
            Global_value.Set_Drive_Form.cb_ec_ELine_Check.CheckBoxBackColor = Color.Gray
            Global_value.Set_Drive_Form.cb_ph_DLine_Check.Enabled = True
            Global_value.Set_Drive_Form.cb_ph_DLine_Check.CheckBoxBackColor = Color.White
        End If

        If Global_value.Set_Config_Form.radio_Dline_3.Checked = True Then   ' D라인 별도사용
            Global_value.Set_Drive_Form.cb_ec_DLine_Check.Enabled = False
            Global_value.Set_Drive_Form.cb_ec_DLine_Check.CheckBoxBackColor = Color.Gray
            Global_value.Set_Drive_Form.cb_ec_ELine_Check.Enabled = False
            Global_value.Set_Drive_Form.cb_ec_ELine_Check.CheckBoxBackColor = Color.Gray
            Global_value.Set_Drive_Form.cb_ph_DLine_Check.Enabled = False
            Global_value.Set_Drive_Form.cb_ph_DLine_Check.CheckBoxBackColor = Color.Gray


            Global_value.Set_Drive_Form.ud_DLine_inhale_StartTime.Enabled = True
            Global_value.Set_Drive_Form.ud_DLine_inhale_StartTime.TextColor = Color.Red
            Global_value.Set_Drive_Form.ud_DLine_inhale_StopTime.Enabled = True
            Global_value.Set_Drive_Form.ud_DLine_inhale_StopTime.TextColor = Color.Red
            Global_value.Set_Drive_Form.cb_EtcDLine_NotUse.Enabled = True
            If Global_value.Set_Drive_Form.cb_EtcDLine_NotUse.Checked = True Then
                Global_value.Set_Drive_Form.cb_EtcDLine_1AreaUse.Enabled = False
                Global_value.Set_Drive_Form.cb_EtcDLine_2AreaUse.Enabled = False
                Global_value.Set_Drive_Form.cb_EtcDLine_1AreaUse.CheckBoxBackColor = Color.Gray
                Global_value.Set_Drive_Form.cb_EtcDLine_2AreaUse.CheckBoxBackColor = Color.Gray
            Else
                Global_value.Set_Drive_Form.cb_EtcDLine_1AreaUse.Enabled = True
                Global_value.Set_Drive_Form.cb_EtcDLine_2AreaUse.Enabled = True
                Global_value.Set_Drive_Form.cb_EtcDLine_1AreaUse.CheckBoxBackColor = Color.White
                Global_value.Set_Drive_Form.cb_EtcDLine_2AreaUse.CheckBoxBackColor = Color.White

            End If

        Else
            Global_value.Set_Drive_Form.ud_DLine_inhale_StartTime.Enabled = False
            Global_value.Set_Drive_Form.ud_DLine_inhale_StartTime.TextColor = Color.Gray
            Global_value.Set_Drive_Form.ud_DLine_inhale_StopTime.Enabled = False
            Global_value.Set_Drive_Form.ud_DLine_inhale_StopTime.TextColor = Color.Gray

            Global_value.Set_Drive_Form.cb_EtcDLine_1AreaUse.Enabled = False
            Global_value.Set_Drive_Form.cb_EtcDLine_2AreaUse.Enabled = False
            Global_value.Set_Drive_Form.cb_EtcDLine_1AreaUse.CheckBoxBackColor = Color.Gray
            Global_value.Set_Drive_Form.cb_EtcDLine_2AreaUse.CheckBoxBackColor = Color.Gray
            Global_value.Set_Drive_Form.cb_EtcDLine_NotUse.Checked = True
            Global_value.Set_Drive_Form.cb_EtcDLine_NotUse.Enabled = False
        End If

        If Global_value.Set_Config_Form.radio_Eline_2.Checked = True Then   ' E라인 별도사용
            Global_value.Set_Drive_Form.cb_ec_ELine_Check.Enabled = False
            Global_value.Set_Drive_Form.cb_ec_ELine_Check.CheckBoxBackColor = Color.Gray

            Global_value.Set_Drive_Form.ud_ELine_inhale_StartTime.Enabled = True
            Global_value.Set_Drive_Form.ud_ELine_inhale_StartTime.TextColor = Color.Red
            Global_value.Set_Drive_Form.ud_ELine_inhale_StopTime.Enabled = True
            Global_value.Set_Drive_Form.ud_ELine_inhale_StopTime.TextColor = Color.Red
            Global_value.Set_Drive_Form.cb_EtcELine_NotUse.Enabled = True
            If Global_value.Set_Drive_Form.cb_EtcELine_NotUse.Checked = True Then
                Global_value.Set_Drive_Form.cb_EtcELine_1AreaUse.Enabled = False
                Global_value.Set_Drive_Form.cb_EtcELine_2AreaUse.Enabled = False
                Global_value.Set_Drive_Form.cb_EtcELine_1AreaUse.CheckBoxBackColor = Color.Gray
                Global_value.Set_Drive_Form.cb_EtcELine_2AreaUse.CheckBoxBackColor = Color.Gray
            Else
                Global_value.Set_Drive_Form.cb_EtcELine_1AreaUse.Enabled = True
                Global_value.Set_Drive_Form.cb_EtcELine_2AreaUse.Enabled = True
                Global_value.Set_Drive_Form.cb_EtcELine_1AreaUse.CheckBoxBackColor = Color.White
                Global_value.Set_Drive_Form.cb_EtcELine_2AreaUse.CheckBoxBackColor = Color.White
            End If

        Else
            Global_value.Set_Drive_Form.ud_ELine_inhale_StartTime.Enabled = False
            Global_value.Set_Drive_Form.ud_ELine_inhale_StartTime.TextColor = Color.Gray
            Global_value.Set_Drive_Form.ud_ELine_inhale_StopTime.Enabled = False
            Global_value.Set_Drive_Form.ud_ELine_inhale_StopTime.TextColor = Color.Gray


            Global_value.Set_Drive_Form.cb_EtcELine_1AreaUse.Enabled = False
            Global_value.Set_Drive_Form.cb_EtcELine_2AreaUse.Enabled = False
            Global_value.Set_Drive_Form.cb_EtcELine_1AreaUse.CheckBoxBackColor = Color.Gray
            Global_value.Set_Drive_Form.cb_EtcELine_2AreaUse.CheckBoxBackColor = Color.Gray
            Global_value.Set_Drive_Form.cb_EtcELine_NotUse.Checked = True
            Global_value.Set_Drive_Form.cb_EtcELine_NotUse.Enabled = False
        End If



        If Global_value.Set_Config_Form.radio_Dline_3.Checked = True Or Global_value.Set_Config_Form.radio_Eline_2.Checked = True Then
            Global_value.Set_Drive_Form.btn_EtcLineSetting.Enabled = True
        Else
            Global_value.Set_Drive_Form.btn_EtcLineSetting.Enabled = False


        End If

    End Sub


    Sub Set_Control_WatherInputLine_Setting()


        If Global_value.Set_Config_Form.ud_Line_1_cnt.Value = 1 Then  '기초사항설정 양액 주입라인이 1개
            WatherInputLineControl(True, Color.White, True, Color.Gray, False, Color.Gray, False, Color.Gray, False, Color.Gray)

        ElseIf Global_value.Set_Config_Form.ud_Line_1_cnt.Value = 2 Then '기초사항설정 양액 주입라인이 2개
            WatherInputLineControl(True, Color.White, True, Color.White, False, Color.Gray, False, Color.Gray, False, Color.Gray)
        ElseIf Global_value.Set_Config_Form.ud_Line_1_cnt.Value = 3 Then '기초사항설정 양액 주입라인이 3개
            WatherInputLineControl(True, Color.White, True, Color.White, True, Color.White, False, Color.Gray, False, Color.Gray)
        ElseIf Global_value.Set_Config_Form.ud_Line_1_cnt.Value = 4 Then '기초사항설정 양액 주입라인이 4개
            WatherInputLineControl(True, Color.White, True, Color.White, True, Color.White, True, Color.White, False, Color.Gray)
        ElseIf Global_value.Set_Config_Form.ud_Line_1_cnt.Value = 5 Then '기초사항설정 양액 주입라인이 5개
            WatherInputLineControl(True, Color.White, True, Color.White, True, Color.White, True, Color.White, True, Color.White)

        End If






    End Sub ' 기초사항 설정 라인 설정





    Sub Set_Control_Time_Init()


        Dim set_Control_Time_1_Area() As SmartX.SmartCheckBox = {Global_value.Set_Control_Time_Form.cb_supply_area1, _
                                                           Global_value.Set_Control_Time_Form.cb_supply_area2, _
                                                           Global_value.Set_Control_Time_Form.cb_supply_area3, _
                                                           Global_value.Set_Control_Time_Form.cb_supply_area4, _
                                                           Global_value.Set_Control_Time_Form.cb_supply_area5, _
                                                           Global_value.Set_Control_Time_Form.cb_supply_area6, _
                                                           Global_value.Set_Control_Time_Form.cb_supply_area7, _
                                                           Global_value.Set_Control_Time_Form.cb_supply_area8, _
                                                           Global_value.Set_Control_Time_Form.cb_supply_area9, _
                                                           Global_value.Set_Control_Time_Form.cb_supply_area10, _
                                                           Global_value.Set_Control_Time_Form.cb_supply_area11, _
                                                           Global_value.Set_Control_Time_Form.cb_supply_area12}



        Dim set_Control_Time_2_Area() As SmartX.SmartCheckBox = {Global_value.Set_Control_Time_Form.cb_supply_area1_2, _
                                                           Global_value.Set_Control_Time_Form.cb_supply_area2_2, _
                                                           Global_value.Set_Control_Time_Form.cb_supply_area3_2, _
                                                           Global_value.Set_Control_Time_Form.cb_supply_area4_2, _
                                                           Global_value.Set_Control_Time_Form.cb_supply_area5_2, _
                                                           Global_value.Set_Control_Time_Form.cb_supply_area6_2, _
                                                           Global_value.Set_Control_Time_Form.cb_supply_area7_2, _
                                                           Global_value.Set_Control_Time_Form.cb_supply_area8_2, _
                                                           Global_value.Set_Control_Time_Form.cb_supply_area9_2, _
                                                           Global_value.Set_Control_Time_Form.cb_supply_area10_2, _
                                                           Global_value.Set_Control_Time_Form.cb_supply_area11_2, _
                                                           Global_value.Set_Control_Time_Form.cb_supply_area12_2}

        Dim set_Control_Time_PictrueBox_1() As PictureBox = {Global_value.Set_Control_Time_Form.pb_supply_area1_2, _
                                                   Global_value.Set_Control_Time_Form.pb_supply_area2_2, _
                                                   Global_value.Set_Control_Time_Form.pb_supply_area3_2, _
                                                   Global_value.Set_Control_Time_Form.pb_supply_area4_2, _
                                                   Global_value.Set_Control_Time_Form.pb_supply_area5_2, _
                                                   Global_value.Set_Control_Time_Form.pb_supply_area6_2, _
                                                   Global_value.Set_Control_Time_Form.pb_supply_area7_2, _
                                                   Global_value.Set_Control_Time_Form.pb_supply_area8_2, _
                                                   Global_value.Set_Control_Time_Form.pb_supply_area9_2, _
                                                   Global_value.Set_Control_Time_Form.pb_supply_area10_2, _
                                                   Global_value.Set_Control_Time_Form.pb_supply_area11_2, _
                                                   Global_value.Set_Control_Time_Form.pb_supply_area12_2}

        Dim set_Control_Time_PictrueBox_2() As PictureBox = {Global_value.Set_Control_Time_Form.pb_supply_area1_4, _
                                                 Global_value.Set_Control_Time_Form.pb_supply_area2_4, _
                                                 Global_value.Set_Control_Time_Form.pb_supply_area3_4, _
                                                 Global_value.Set_Control_Time_Form.pb_supply_area4_4, _
                                                 Global_value.Set_Control_Time_Form.pb_supply_area5_4, _
                                                 Global_value.Set_Control_Time_Form.pb_supply_area6_4, _
                                                 Global_value.Set_Control_Time_Form.pb_supply_area7_4, _
                                                 Global_value.Set_Control_Time_Form.pb_supply_area8_4, _
                                                 Global_value.Set_Control_Time_Form.pb_supply_area9_4, _
                                                 Global_value.Set_Control_Time_Form.pb_supply_area10_4, _
                                                 Global_value.Set_Control_Time_Form.pb_supply_area11_4, _
                                                 Global_value.Set_Control_Time_Form.pb_supply_area12_4}

        Dim set_Drive_areaSet_PictrueBox() As PictureBox = {Global_value.Set_Drive_Form.pb_areaSet_1, _
                                                            Global_value.Set_Drive_Form.pb_areaSet_2, _
                                                            Global_value.Set_Drive_Form.pb_areaSet_3, _
                                                            Global_value.Set_Drive_Form.pb_areaSet_4, _
                                                            Global_value.Set_Drive_Form.pb_areaSet_5, _
                                                            Global_value.Set_Drive_Form.pb_areaSet_6, _
                                                            Global_value.Set_Drive_Form.pb_areaSet_7, _
                                                            Global_value.Set_Drive_Form.pb_areaSet_8, _
                                                            Global_value.Set_Drive_Form.pb_areaSet_9, _
                                                            Global_value.Set_Drive_Form.pb_areaSet_10, _
                                                            Global_value.Set_Drive_Form.pb_areaSet_11, _
                                                            Global_value.Set_Drive_Form.pb_areaSet_12}

        Dim set_Drive_SelfControl_PictrueBox() As PictureBox = {Global_value.Set_Drive_Form.pb_SelfControl_1, _
                                                         Global_value.Set_Drive_Form.pb_SelfControl_2, _
                                                         Global_value.Set_Drive_Form.pb_SelfControl_3, _
                                                         Global_value.Set_Drive_Form.pb_SelfControl_4, _
                                                         Global_value.Set_Drive_Form.pb_SelfControl_5, _
                                                         Global_value.Set_Drive_Form.pb_SelfControl_6, _
                                                         Global_value.Set_Drive_Form.pb_SelfControl_7, _
                                                         Global_value.Set_Drive_Form.pb_SelfControl_8, _
                                                         Global_value.Set_Drive_Form.pb_SelfControl_9, _
                                                         Global_value.Set_Drive_Form.pb_SelfControl_10, _
                                                         Global_value.Set_Drive_Form.pb_SelfControl_11, _
                                                         Global_value.Set_Drive_Form.pb_SelfControl_12}







        Dim areaCount As Integer = 0

        If Base_SettingValue.AreaSetting = False Then   ' 2지역 사용안함

            areaCount = Base_SettingValue.Area2
        Else

            areaCount = Base_SettingValue.Area2 + Base_SettingValue.Area3
        End If



        If onLoad = False Then  '처음 시작시
            For i As Integer = areaCount To 11 '시간제어 공급할 구역 세팅

                CommonFuntion.CheckBoxChange(set_Control_Time_1_Area(i), Color.Gray, False)
                CommonFuntion.CheckBoxChange(set_Control_Time_2_Area(i), Color.Gray, False)

            Next
        Else

            For i As Integer = 0 To areaCount - 1

                CommonFuntion.CheckBoxChange2(set_Control_Time_1_Area(i), Color.White, True, True)
                CommonFuntion.CheckBoxChange2(set_Control_Time_2_Area(i), Color.White, True, True)
            Next


            For i As Integer = areaCount To 11

                CommonFuntion.CheckBoxChange2(set_Control_Time_1_Area(i), Color.Gray, False, False)
                CommonFuntion.CheckBoxChange2(set_Control_Time_2_Area(i), Color.Gray, False, False)

            Next


        End If


        'For initCount As Integer = 0 To 11
        '    set_Control_Time_PictrueBox_1(initCount).Visible = False
        '    set_Control_Time_PictrueBox_2(initCount).Visible = False
        '    set_Drive_areaSet_PictrueBox(initCount).Visible = False
        '    set_Drive_SelfControl_PictrueBox(initCount).Visible = False
        'Next


        For j As Integer = 0 To 11    '시간제어 공급할 구역 옆에 지역 색 세팅
            If Base_SettingValue.AreaSetting = True Then  ' 2지역 사용

                If Base_SettingValue.Area2 - 1 >= j Then

                    set_Control_Time_PictrueBox_1(j).Visible = True
                    set_Control_Time_PictrueBox_1(j).BackColor = Color.Lime
                    set_Control_Time_PictrueBox_2(j).Visible = True
                    set_Control_Time_PictrueBox_2(j).BackColor = Color.Lime
                    set_Drive_areaSet_PictrueBox(j).Visible = True
                    set_Drive_areaSet_PictrueBox(j).BackColor = Color.Lime


                    set_Drive_SelfControl_PictrueBox(j).Visible = True
                    set_Drive_SelfControl_PictrueBox(j).BackColor = Color.Lime

                ElseIf areaCount - 1 >= j Then

                    set_Control_Time_PictrueBox_1(j).Visible = True
                    set_Control_Time_PictrueBox_1(j).BackColor = Color.FromArgb(249, 145, 6)
                    set_Control_Time_PictrueBox_2(j).Visible = True
                    set_Control_Time_PictrueBox_2(j).BackColor = Color.FromArgb(249, 145, 6)
                    set_Drive_areaSet_PictrueBox(j).Visible = True
                    set_Drive_areaSet_PictrueBox(j).BackColor = Color.FromArgb(249, 145, 6)


                    set_Drive_SelfControl_PictrueBox(j).Visible = True
                    set_Drive_SelfControl_PictrueBox(j).BackColor = Color.FromArgb(249, 145, 6)


                Else

                    set_Control_Time_PictrueBox_1(j).Visible = False
                    set_Control_Time_PictrueBox_2(j).Visible = False
                    set_Drive_areaSet_PictrueBox(j).Visible = False
                    set_Drive_SelfControl_PictrueBox(j).Visible = False


                End If
            ElseIf Base_SettingValue.AreaSetting = False Then  ' 2지역 사용안함


                If areaCount - 1 >= j Then


                    set_Control_Time_PictrueBox_1(j).Visible = True
                    set_Control_Time_PictrueBox_1(j).BackColor = Color.Lime
                    set_Control_Time_PictrueBox_2(j).Visible = True
                    set_Control_Time_PictrueBox_2(j).BackColor = Color.Lime

                    set_Drive_areaSet_PictrueBox(j).Visible = True
                    set_Drive_areaSet_PictrueBox(j).BackColor = Color.Lime

                    set_Drive_SelfControl_PictrueBox(j).Visible = True
                    set_Drive_SelfControl_PictrueBox(j).BackColor = Color.Lime

                Else
                    set_Control_Time_PictrueBox_1(j).Visible = False
                    set_Control_Time_PictrueBox_2(j).Visible = False
                    set_Drive_areaSet_PictrueBox(j).Visible = False
                    set_Drive_SelfControl_PictrueBox(j).Visible = False

                End If
            End If
        Next

        TimeInitControl(Set_Control_Time_Form, Base_SettingValue.AreaSetting)


    End Sub



    Sub AreaSet_Init()

        Dim areaCount As Integer = 0


        If MODULE1.cb_SetBaseAreaControl = False Then   '2지역 사용 유무
            areaCount = Base_SettingValue.Area2




            If Global_value.Set_Config_Form.radio_Dline_3.Checked = False Then     ' 별도사용양액 사용할 지역 세팅
                Global_value.Set_Drive_Form.cb_EtcDLine_1AreaUse.Enabled = False
                Global_value.Set_Drive_Form.cb_EtcDLine_1AreaUse.CheckBoxBackColor = Color.Gray
            Else
                Global_value.Set_Drive_Form.cb_EtcDLine_1AreaUse.Enabled = True
                Global_value.Set_Drive_Form.cb_EtcDLine_1AreaUse.CheckBoxBackColor = Color.White
            End If

            If Global_value.Set_Config_Form.radio_Eline_2.Checked = False Then
                Global_value.Set_Drive_Form.cb_EtcELine_1AreaUse.Enabled = False
                Global_value.Set_Drive_Form.cb_EtcELine_1AreaUse.CheckBoxBackColor = Color.Gray
            Else
                Global_value.Set_Drive_Form.cb_EtcELine_1AreaUse.Enabled = True
                Global_value.Set_Drive_Form.cb_EtcELine_1AreaUse.CheckBoxBackColor = Color.White
            End If


            Global_value.Set_Drive_Form.cb_EtcDLine_2AreaUse.Enabled = False
            Global_value.Set_Drive_Form.cb_EtcDLine_2AreaUse.CheckBoxBackColor = Color.Gray
            'Global_value.Set_Drive_Form.cb_EtcDLine_allUse.Enabled = False
            'Global_value.Set_Drive_Form.cb_EtcDLine_allUse.RadioBackColor = Color.Gray

            Global_value.Set_Drive_Form.cb_EtcELine_2AreaUse.Enabled = False
            Global_value.Set_Drive_Form.cb_EtcELine_2AreaUse.CheckBoxBackColor = Color.Gray
            'Global_value.Set_Drive_Form.cb_EtcELine_allUse.Enabled = False
            'Global_value.Set_Drive_Form.cb_EtcELine_allUse.RadioBackColor = Color.Gray



        Else
            areaCount = Base_SettingValue.Area2 + Base_SettingValue.Area3


            If Global_value.Set_Config_Form.radio_Dline_3.Checked = False Then

                Global_value.Set_Drive_Form.cb_EtcDLine_1AreaUse.Enabled = False
                Global_value.Set_Drive_Form.cb_EtcDLine_1AreaUse.CheckBoxBackColor = Color.Gray
                Global_value.Set_Drive_Form.cb_EtcDLine_2AreaUse.Enabled = False
                Global_value.Set_Drive_Form.cb_EtcDLine_2AreaUse.CheckBoxBackColor = Color.Gray
                '  Global_value.Set_Drive_Form.cb_EtcDLine_allUse.Enabled = False
                ' Global_value.Set_Drive_Form.cb_EtcDLine_allUse.RadioBackColor = Color.Gray
            Else
                Global_value.Set_Drive_Form.cb_EtcDLine_1AreaUse.Enabled = True
                Global_value.Set_Drive_Form.cb_EtcDLine_1AreaUse.CheckBoxBackColor = Color.White
                Global_value.Set_Drive_Form.cb_EtcDLine_2AreaUse.Enabled = True
                Global_value.Set_Drive_Form.cb_EtcDLine_2AreaUse.CheckBoxBackColor = Color.White
                '  Global_value.Set_Drive_Form.cb_EtcDLine_allUse.Enabled = True
                ' Global_value.Set_Drive_Form.cb_EtcDLine_allUse.RadioBackColor = Color.White
            End If

            If Global_value.Set_Config_Form.radio_Eline_2.Checked = False Then

                Global_value.Set_Drive_Form.cb_EtcELine_1AreaUse.Enabled = False
                Global_value.Set_Drive_Form.cb_EtcELine_1AreaUse.CheckBoxBackColor = Color.Gray
                Global_value.Set_Drive_Form.cb_EtcELine_2AreaUse.Enabled = False
                Global_value.Set_Drive_Form.cb_EtcELine_2AreaUse.CheckBoxBackColor = Color.Gray
                ' Global_value.Set_Drive_Form.cb_EtcELine_allUse.Enabled = False
                ' Global_value.Set_Drive_Form.cb_EtcELine_allUse.RadioBackColor = Color.Gray
            Else
                Global_value.Set_Drive_Form.cb_EtcELine_1AreaUse.Enabled = True
                Global_value.Set_Drive_Form.cb_EtcELine_1AreaUse.CheckBoxBackColor = Color.White
                Global_value.Set_Drive_Form.cb_EtcELine_2AreaUse.Enabled = True
                Global_value.Set_Drive_Form.cb_EtcELine_2AreaUse.CheckBoxBackColor = Color.White
                ' Global_value.Set_Drive_Form.cb_EtcELine_allUse.Enabled = True
                '  Global_value.Set_Drive_Form.cb_EtcELine_allUse.RadioBackColor = Color.White
            End If








        End If


        If areaSupplyChangeCheck = True And onLoad = True Then
            Global_value.Set_Drive_Form.cb_EtcELine_NotUse.Checked = True
            Global_value.Set_Drive_Form.cb_EtcDLine_NotUse.Checked = True
        End If



        Dim dataform As Set_Drive = Global_value.Set_Drive_Form
        Dim label_area() As SmartX.SmartLabel = {dataform.label_AreaChange1, _
                                                 dataform.label_AreaChange2, _
                                                 dataform.label_AreaChange3, _
                                                 dataform.label_AreaChange4, _
                                                 dataform.label_AreaChange5, _
                                                 dataform.label_AreaChange6, _
                                                 dataform.label_AreaChange7, _
                                                 dataform.label_AreaChange8, _
                                                 dataform.label_AreaChange9, _
                                                 dataform.label_AreaChange10, _
                                                 dataform.label_AreaChange11, _
                                                 dataform.label_AreaChange12}  '구역설정 구역라인

        Dim img() As PictureBox = {dataform.pb_wash_1, dataform.pb_wash_2, dataform.pb_wash_3, dataform.pb_wash_4, dataform.pb_wash_5, dataform.pb_wash_6, dataform.pb_wash_7, dataform.pb_wash_8, dataform.pb_wash_9, dataform.pb_wash_10, dataform.pb_wash_11, dataform.pb_wash_12}
        Dim img2() As PictureBox = {dataform.pb_ready_1, dataform.pb_ready_2, dataform.pb_ready_3, dataform.pb_ready_4, dataform.pb_ready_5, dataform.pb_ready_6, dataform.pb_ready_7, dataform.pb_ready_8, dataform.pb_ready_9, dataform.pb_ready_10, dataform.pb_ready_11, dataform.pb_ready_12}
        For i As Integer = 1 To areaCount

            Dim key As String = "Area" + i.ToString



            CommonFuntion.FontChange(AreaSet_Funtion.ControlListValue(key).Label_ecValue, Color.Red, True)
            CommonFuntion.FontChange(AreaSet_Funtion.ControlListValue(key).Label_phValue, Color.Red, True)
            CommonFuntion.FontChange(AreaSet_Funtion.ControlListValue(key).Label_supply, Color.Red, True)

            label_area(i - 1).Enabled = True
            img(i - 1).Visible = MODULE1.areaSetDataList(key).IsWash
            img2(i - 1).Visible = MODULE1.areaSetDataList(key).IsReady

        Next

        For i As Integer = areaCount + 1 To 12

            Dim key As String = "Area" + i.ToString

            CommonFuntion.FontChange(AreaSet_Funtion.ControlListValue(key).Label_ecValue, Color.Gray, False)
            CommonFuntion.FontChange(AreaSet_Funtion.ControlListValue(key).Label_phValue, Color.Gray, False)
            CommonFuntion.FontChange(AreaSet_Funtion.ControlListValue(key).Label_supply, Color.Gray, False)
            label_area(i - 1).Enabled = False

            img(i - 1).Visible = False
            img2(i - 1).Visible = False

        Next



        Set_EtcLineControl()
        AreaSet_LineInit()

    End Sub

    Sub AreaSet_LineInit()


        ClineCheck()
        DlineCheck()
        ElineCheck()

        'Dim key As String = "Area"

        'If Global_value.Set_Config_Form.ud_Line_1_cnt.Value = 3 Then   '기초사항설정 양액주입라인 3개에 따른 세팅


        '    Global_value.Set_Drive_Form.cb_ec_DLine_Check.Enabled = False
        '    Global_value.Set_Drive_Form.cb_ec_ELine_Check.Enabled = False

        '    Global_value.Set_Drive_Form.cb_ph_DLine_Check.Enabled = False




        '    Global_value.Set_Drive_Form.cb_ec_DLine_Check.CheckBoxBackColor = Color.Gray
        '    Global_value.Set_Drive_Form.cb_ec_ELine_Check.CheckBoxBackColor = Color.Gray

        '    Global_value.Set_Drive_Form.cb_ph_DLine_Check.CheckBoxBackColor = Color.Gray


        '    Global_value.Set_Drive_Form.cb_ec_DLine_Check.Checked = False
        '    Global_value.Set_Drive_Form.cb_ec_ELine_Check.Checked = False            
        '    Global_value.Set_Drive_Form.cb_ph_DLine_Check.Checked = False


        '    For i As Integer = 1 To 12

        '        MODULE1.areaSetDataList(key + i.ToString).ECDline = False
        '        MODULE1.areaSetDataList(key + i.ToString).ECEline = False
        '        MODULE1.areaSetDataList(key + i.ToString).PhDline = False

        '    Next


        '    ClineCheck()







        'ElseIf Global_value.Set_Config_Form.ud_Line_1_cnt.Value = 4 Then '기초사항설정 양액주입라인 4개에 따른 세팅





        '    Global_value.Set_Drive_Form.cb_ec_ELine_Check.Enabled = False
        '    Global_value.Set_Drive_Form.cb_ec_ELine_Check.CheckBoxBackColor = Color.Gray



        '    Global_value.Set_Drive_Form.cb_ec_ELine_Check.Checked = False


        '    For i As Integer = 1 To 12

        '        MODULE1.areaSetDataList(key + i.ToString).ECEline = False
        '    Next


        '    ClineCheck()
        '    DlineCheck()




        'ElseIf Global_value.Set_Config_Form.ud_Line_1_cnt.Value = 5 Then '기초사항설정 양액주입라인 5개에 따른 세팅


        '    Global_value.Set_Drive_Form.cb_ec_DLine_Check.Enabled = True
        '    Global_value.Set_Drive_Form.cb_ec_ELine_Check.Enabled = True
        '    Global_value.Set_Drive_Form.cb_ph_CLine_Check.Enabled = True
        '    Global_value.Set_Drive_Form.cb_ph_DLine_Check.Enabled = True

        '    Global_value.Set_Drive_Form.cb_ec_DLine_Check.CheckBoxBackColor = Color.White
        '    Global_value.Set_Drive_Form.cb_ec_ELine_Check.CheckBoxBackColor = Color.White
        '    Global_value.Set_Drive_Form.cb_ph_CLine_Check.CheckBoxBackColor = Color.White
        '    Global_value.Set_Drive_Form.cb_ph_DLine_Check.CheckBoxBackColor = Color.White



        'Else

        '    Global_value.Set_Drive_Form.cb_ec_DLine_Check.Enabled = False
        '    Global_value.Set_Drive_Form.cb_ec_ELine_Check.Enabled = False
        '    Global_value.Set_Drive_Form.cb_ph_CLine_Check.Enabled = False
        '    Global_value.Set_Drive_Form.cb_ph_DLine_Check.Enabled = False


        '    Global_value.Set_Drive_Form.cb_ec_DLine_Check.CheckBoxBackColor = Color.Gray
        '    Global_value.Set_Drive_Form.cb_ec_ELine_Check.CheckBoxBackColor = Color.Gray
        '    Global_value.Set_Drive_Form.cb_ph_CLine_Check.CheckBoxBackColor = Color.Gray
        '    Global_value.Set_Drive_Form.cb_ph_DLine_Check.CheckBoxBackColor = Color.Gray


        'End If




    End Sub


    Sub ClineCheck()
        Dim key As String = "Area"
        If Global_value.Set_Config_Form.radio_Cline_1.Checked = True Then  ' C라인 사용안함
            Global_value.Set_Drive_Form.cb_ph_CLine_Check.Enabled = True
            Global_value.Set_Drive_Form.cb_ph_CLine_Check.CheckBoxBackColor = Color.White
        Else
            Global_value.Set_Drive_Form.cb_ph_CLine_Check.Enabled = False
            Global_value.Set_Drive_Form.cb_ph_CLine_Check.CheckBoxBackColor = Color.Gray
            Global_value.Set_Drive_Form.cb_ph_CLine_Check.Checked = False
            For i As Integer = 1 To 12
                MODULE1.areaSetDataList(key + i.ToString).PhCline = False
            Next

        End If

    End Sub

    Sub DlineCheck()
        Dim key As String = "Area"

        If Global_value.Set_Config_Form.radio_Dline_1.Checked = True Then
            Global_value.Set_Drive_Form.cb_ec_DLine_Check.Enabled = True
            Global_value.Set_Drive_Form.cb_ec_DLine_Check.CheckBoxBackColor = Color.White
            Global_value.Set_Drive_Form.cb_ph_DLine_Check.Enabled = False
            Global_value.Set_Drive_Form.cb_ph_DLine_Check.CheckBoxBackColor = Color.Gray
            Global_value.Set_Drive_Form.cb_ph_DLine_Check.Checked = False
            For i As Integer = 1 To 12
                MODULE1.areaSetDataList(key + i.ToString).PhDline = False
            Next
        ElseIf Global_value.Set_Config_Form.radio_Dline_2.Checked = True Then  ' D라인 ph조절액
            Global_value.Set_Drive_Form.cb_ec_DLine_Check.Enabled = False
            Global_value.Set_Drive_Form.cb_ec_DLine_Check.CheckBoxBackColor = Color.Gray
            Global_value.Set_Drive_Form.cb_ec_DLine_Check.Checked = False
            Global_value.Set_Drive_Form.cb_ph_DLine_Check.Enabled = True
            Global_value.Set_Drive_Form.cb_ph_DLine_Check.CheckBoxBackColor = Color.White
            For i As Integer = 1 To 12
                MODULE1.areaSetDataList(key + i.ToString).ECDline = False
            Next
        Else
            Global_value.Set_Drive_Form.cb_ec_DLine_Check.Enabled = False
            Global_value.Set_Drive_Form.cb_ec_DLine_Check.CheckBoxBackColor = Color.Gray
            Global_value.Set_Drive_Form.cb_ec_DLine_Check.Checked = False
            Global_value.Set_Drive_Form.cb_ph_DLine_Check.Enabled = False
            Global_value.Set_Drive_Form.cb_ph_DLine_Check.CheckBoxBackColor = Color.Gray
            Global_value.Set_Drive_Form.cb_ph_DLine_Check.Checked = False
            For i As Integer = 1 To 12
                MODULE1.areaSetDataList(key + i.ToString).ECDline = False
                MODULE1.areaSetDataList(key + i.ToString).PhDline = False
            Next
        End If
    End Sub

    Sub ElineCheck()
        Dim key As String = "Area"
        If Global_value.Set_Config_Form.radio_Eline_1.Checked = True Then
            Global_value.Set_Drive_Form.cb_ec_ELine_Check.Enabled = True
            Global_value.Set_Drive_Form.cb_ec_ELine_Check.CheckBoxBackColor = Color.White


        Else
            Global_value.Set_Drive_Form.cb_ec_ELine_Check.Enabled = False
            Global_value.Set_Drive_Form.cb_ec_ELine_Check.CheckBoxBackColor = Color.Gray
            Global_value.Set_Drive_Form.cb_ec_ELine_Check.Checked = False
            For i As Integer = 1 To 12
                MODULE1.areaSetDataList(key + i.ToString).ECEline = False
            Next
        End If

    End Sub


    Public Sub WatherInputLineControl(ByRef isAline As Boolean, ByRef aColor As Color, ByRef isBline As Boolean, ByRef bColor As Color, ByRef isCline As Boolean, ByRef cColor As Color, ByRef isDline As Boolean, ByRef dColor As Color, ByRef isEline As Boolean, ByRef eColor As Color)

        'Dim aLine() As SmartX.SmartRadioButton = {Global_value.Set_Config_Form.radio_Aline_1, _
        '                                      Global_value.Set_Config_Form.radio_Aline_2}

        'Dim bLine() As SmartX.SmartRadioButton = {Global_value.Set_Config_Form.radio_Bline_1, _
        '                                          Global_value.Set_Config_Form.radio_Bline_2}

        'Dim cLine() As SmartX.SmartRadioButton = {Global_value.Set_Config_Form.radio_Cline_1, _
        '                                          Global_value.Set_Config_Form.radio_Cline_2}

        Dim dLine() As SmartX.SmartRadioButton = {Global_value.Set_Config_Form.radio_Dline_1, _
                                                  Global_value.Set_Config_Form.radio_Dline_2, _
                                                  Global_value.Set_Config_Form.radio_Dline_3, _
                                                  Global_value.Set_Config_Form.radio_Dline_4}

        Dim eLine() As SmartX.SmartRadioButton = {Global_value.Set_Config_Form.radio_Eline_1, _
                                                  Global_value.Set_Config_Form.radio_Eline_2, _
                                                  Global_value.Set_Config_Form.radio_Eline_3}


        '   For i As Integer = 0 To 1


        CommonFuntion.RadioButtonChange(Global_value.Set_Config_Form.radio_Aline_1, aColor, isAline, False)
        CommonFuntion.RadioButtonChange(Global_value.Set_Config_Form.radio_Bline_1, bColor, isBline, False)

        CommonFuntion.RadioButtonChange(Global_value.Set_Config_Form.radio_Cline_1, cColor, isCline, False)
        CommonFuntion.RadioButtonChange(Global_value.Set_Config_Form.radio_Cline_2, cColor, isCline, False)



        ' Next

        For j As Integer = 0 To 2
            CommonFuntion.RadioButtonChange(eLine(j), eColor, isEline, False)
        Next

        For j As Integer = 0 To 3
            CommonFuntion.RadioButtonChange(dLine(j), dColor, isDline, False)
        Next


    End Sub

    Public Sub SetAlert_Init()
        '경보 사용유무에따른 컨트롤 세팅

        ' ph
        If Global_value.Set_Config_Form.radio_pHWarning_Y.Checked = True Then
            CommonFuntion.UpDownButtonChange(Global_value.Set_Config_Form.ud_ph_high, Color.Gold, True)
            CommonFuntion.UpDownButtonChange(Global_value.Set_Config_Form.ud_ph_low, Color.Gold, True)
            CommonFuntion.CheckBoxChange3(Global_value.Set_Config_Form.cb_Stop_ph, Color.White, True)
            CommonFuntion.CheckBoxChange3(Global_value.Set_Config_Form.cb_alam_ph, Color.White, True)
        Else
            CommonFuntion.UpDownButtonChange(Global_value.Set_Config_Form.ud_ph_high, Color.Gray, False)
            CommonFuntion.UpDownButtonChange(Global_value.Set_Config_Form.ud_ph_low, Color.Gray, False)
            CommonFuntion.CheckBoxChange3(Global_value.Set_Config_Form.cb_Stop_ph, Color.Gray, False)
            CommonFuntion.CheckBoxChange3(Global_value.Set_Config_Form.cb_alam_ph, Color.Gray, False)
        End If
        'ec
        If Global_value.Set_Config_Form.radio_ECWarning_Y.Checked = True Then
            CommonFuntion.UpDownButtonChange(Global_value.Set_Config_Form.ud_ec_high, Color.Gold, True)
            CommonFuntion.UpDownButtonChange(Global_value.Set_Config_Form.ud_ec_low, Color.Gold, True)
            CommonFuntion.CheckBoxChange3(Global_value.Set_Config_Form.cb_Stop_ec, Color.White, True)
            CommonFuntion.CheckBoxChange3(Global_value.Set_Config_Form.cb_alam_ec, Color.White, True)
        Else
            CommonFuntion.UpDownButtonChange(Global_value.Set_Config_Form.ud_ec_high, Color.Gray, False)
            CommonFuntion.UpDownButtonChange(Global_value.Set_Config_Form.ud_ec_low, Color.Gray, False)
            CommonFuntion.CheckBoxChange3(Global_value.Set_Config_Form.cb_Stop_ec, Color.Gray, False)
            CommonFuntion.CheckBoxChange3(Global_value.Set_Config_Form.cb_alam_ec, Color.Gray, False)
        End If
        '저수위경보
        If Global_value.Set_Config_Form.radio_LowWaterWarning_Y.Checked = True Then
            CommonFuntion.CheckBoxChange3(Global_value.Set_Config_Form.cb_Stop_lowWater, Color.White, True)
            CommonFuntion.CheckBoxChange3(Global_value.Set_Config_Form.cb_alam_lowWater, Color.White, True)
        Else

            CommonFuntion.CheckBoxChange3(Global_value.Set_Config_Form.cb_Stop_lowWater, Color.Gray, False)
            CommonFuntion.CheckBoxChange3(Global_value.Set_Config_Form.cb_alam_lowWater, Color.Gray, False)
        End If

        '유량 이상경보

        If radio_SetBase(5) = 0 Then

            Global_value.Set_Config_Form.radio_FluxWarning_Y.Enabled = True
            Global_value.Set_Config_Form.radio_FluxWarning_Y.RadioBackColor = Color.White
            If Global_value.Set_Config_Form.radio_FluxWarning_Y.Checked = True Then
                CommonFuntion.UpDownButtonChange(Global_value.Set_Config_Form.ud_discharge_high, Color.Gold, True)
                CommonFuntion.UpDownButtonChange(Global_value.Set_Config_Form.ud_discharge_low, Color.Gold, True)
                CommonFuntion.CheckBoxChange3(Global_value.Set_Config_Form.cb_Stop_FluxWarning, Color.White, True)
                CommonFuntion.CheckBoxChange3(Global_value.Set_Config_Form.cb_alam_FluxWarning, Color.White, True)
            Else
                CommonFuntion.UpDownButtonChange(Global_value.Set_Config_Form.ud_discharge_high, Color.Gray, False)
                CommonFuntion.UpDownButtonChange(Global_value.Set_Config_Form.ud_discharge_low, Color.Gray, False)
                CommonFuntion.CheckBoxChange3(Global_value.Set_Config_Form.cb_Stop_FluxWarning, Color.Gray, False)
                CommonFuntion.CheckBoxChange3(Global_value.Set_Config_Form.cb_alam_FluxWarning, Color.Gray, False)
            End If
        Else
            Global_value.Set_Config_Form.radio_FluxWarning_Y.Enabled = False
            Global_value.Set_Config_Form.radio_FluxWarning_Y.RadioBackColor = Color.Gray
            Global_value.Set_Config_Form.radio_FluxWarning_N.Checked = True
            CommonFuntion.UpDownButtonChange(Global_value.Set_Config_Form.ud_discharge_high, Color.Gray, False)
            CommonFuntion.UpDownButtonChange(Global_value.Set_Config_Form.ud_discharge_low, Color.Gray, False)
            CommonFuntion.CheckBoxChange3(Global_value.Set_Config_Form.cb_Stop_FluxWarning, Color.Gray, False)
            CommonFuntion.CheckBoxChange3(Global_value.Set_Config_Form.cb_alam_FluxWarning, Color.Gray, False)
            radio_SetAlert(4) = 1
        End If




        '공급 중지후 재작동
        If Global_value.Set_Config_Form.radio_ReStart_Y.Checked = True Then
            CommonFuntion.UpDownButtonChange(Global_value.Set_Config_Form.ud_Restart_Time, Color.Gold, True)
            CommonFuntion.UpDownButtonChange(Global_value.Set_Config_Form.ud_Restart_Count, Color.Gold, True)
        Else
            CommonFuntion.UpDownButtonChange(Global_value.Set_Config_Form.ud_Restart_Time, Color.Gray, False)
            CommonFuntion.UpDownButtonChange(Global_value.Set_Config_Form.ud_Restart_Count, Color.Gray, False)
        End If

        'ph 값 차이 경보 
        If Global_value.Set_Config_Form.radio_monitorPhSensor_Y.Checked = True Then
            Global_value.Set_Config_Form.radio_phValue_distinction_Y.Enabled = True
            Global_value.Set_Config_Form.radio_phValue_distinction_Y.RadioBackColor = Color.White

            If Global_value.Set_Config_Form.radio_phValue_distinction_Y.Checked = True Then
                CommonFuntion.UpDownButtonChange(Global_value.Set_Config_Form.ud_phValue_distinction, Color.Gold, True)
                CommonFuntion.CheckBoxChange3(Global_value.Set_Config_Form.cb_Stop_phValue_distinction, Color.White, True)
                CommonFuntion.CheckBoxChange3(Global_value.Set_Config_Form.cb_alam_phValue_distinction, Color.White, True)
            Else
                CommonFuntion.UpDownButtonChange(Global_value.Set_Config_Form.ud_phValue_distinction, Color.Gray, False)
                CommonFuntion.CheckBoxChange3(Global_value.Set_Config_Form.cb_Stop_phValue_distinction, Color.Gray, False)
                CommonFuntion.CheckBoxChange3(Global_value.Set_Config_Form.cb_alam_phValue_distinction, Color.Gray, False)
            End If

        Else
            Global_value.Set_Config_Form.radio_phValue_distinction_Y.Enabled = False
            Global_value.Set_Config_Form.radio_phValue_distinction_Y.RadioBackColor = Color.Gray
            Global_value.Set_Config_Form.radio_phValue_distinction_N.Checked = True
            CommonFuntion.UpDownButtonChange(Global_value.Set_Config_Form.ud_phValue_distinction, Color.Gray, False)
            CommonFuntion.CheckBoxChange3(Global_value.Set_Config_Form.cb_Stop_phValue_distinction, Color.Gray, False)
            CommonFuntion.CheckBoxChange3(Global_value.Set_Config_Form.cb_alam_phValue_distinction, Color.Gray, False)
            radio_SetAlert(2) = 1

        End If

    End Sub


    Public Sub ControlMode_Init()

        '제어방식 선택에 따른 컨트롤 세팅

        If Global_value.Set_Drive_Form.radio_Control_Mix.Checked = True Then
            Global_value.Set_Drive_Form.Control_Mix_Setting()
        End If

        If Global_value.Set_Drive_Form.radio_Control_Time.Checked = True Then
            Global_value.Set_Drive_Form.Control_Time_Setting()
        End If

        If Global_value.Set_Drive_Form.radio_Control_Self.Checked = True Then
            Global_value.Set_Drive_Form.Control_Self_Setting()
        End If


    End Sub


    Public Sub MixControlFuntionSetting()


        If radio_SetBase(7) = 0 Then    '  일사 센서 유무
            Global_value.Set_Control_Mix_Form.cb_solarCheck_C.Enabled = True    ' 흐린날
            Global_value.Set_Control_Mix_Form.cb_solarCheck_C.CheckBoxBackColor = Color.White

            Global_value.Set_Control_Mix_Form.cb_solarCheck_S.Enabled = True  ' 맑은날
            Global_value.Set_Control_Mix_Form.cb_solarCheck_S.CheckBoxBackColor = Color.White

          
            If cb_SetComplex3_A(0) = True Then   '흐린날 체크
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_solar_time_C, Color.Red, cb_SetComplex3_A(0))
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_WindPower_C, Color.Red, cb_SetComplex3_A(0))
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_EC_C, Color.Red, cb_SetComplex3_A(0))
            Else
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_solar_time_C, Color.Gray, cb_SetComplex3_A(0))
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_WindPower_C, Color.Gray, cb_SetComplex3_A(0))
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_EC_C, Color.Gray, cb_SetComplex3_A(0))
            End If

            If cb_SetComplex3_A(1) = True Then  ' 맑은날 체크
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_solar_time_S, Color.Red, cb_SetComplex3_A(1))
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_WindPower_S, Color.Red, cb_SetComplex3_A(1))
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_EC_S, Color.Red, cb_SetComplex3_A(1))
            Else
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_solar_time_S, Color.Gray, cb_SetComplex3_A(1))
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_WindPower_S, Color.Gray, cb_SetComplex3_A(1))
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_EC_S, Color.Gray, cb_SetComplex3_A(1))
            End If


            Global_value.Set_Control_Mix_Form.cb_solarCheck_C_B.Enabled = True    ' 흐린날
            Global_value.Set_Control_Mix_Form.cb_solarCheck_C_B.CheckBoxBackColor = Color.White

            Global_value.Set_Control_Mix_Form.cb_solarCheck_S_B.Enabled = True  ' 맑은날
            Global_value.Set_Control_Mix_Form.cb_solarCheck_S_B.CheckBoxBackColor = Color.White

      
            If cb_SetComplex3_B(0) = True Then   '흐린날 체크
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_solar_time_C_B, Color.Red, cb_SetComplex3_B(0))
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_WindPower_C_B, Color.Red, cb_SetComplex3_B(0))
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_EC_C_B, Color.Red, cb_SetComplex3_B(0))
            Else
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_solar_time_C_B, Color.Gray, cb_SetComplex3_B(0))
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_WindPower_C_B, Color.Gray, cb_SetComplex3_B(0))
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_EC_C_B, Color.Gray, cb_SetComplex3_B(0))
            End If

            If cb_SetComplex3_B(1) = True Then  ' 맑은날 체크
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_solar_time_S_B, Color.Red, cb_SetComplex3_B(1))
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_WindPower_S_B, Color.Red, cb_SetComplex3_B(1))
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_EC_S_B, Color.Red, cb_SetComplex3_B(1))
            Else
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_solar_time_S_B, Color.Gray, cb_SetComplex3_B(1))
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_WindPower_S_B, Color.Gray, cb_SetComplex3_B(1))
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_EC_S_B, Color.Gray, cb_SetComplex3_B(1))
            End If


        Else

            cb_SetComplex3_A(0) = False
            cb_SetComplex3_A(1) = False
            cb_SetComplex3_B(0) = False
            cb_SetComplex3_B(1) = False
            Global_value.Set_Control_Mix_Form.cb_solarCheck_C.Enabled = False
            Global_value.Set_Control_Mix_Form.cb_solarCheck_C.Checked = False
            Global_value.Set_Control_Mix_Form.cb_solarCheck_C.CheckBoxBackColor = Color.Gray
            CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_solar_time_C, Color.Gray, False)
            CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_WindPower_C, Color.Gray, False)
            CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_EC_C, Color.Gray, False)

            Global_value.Set_Control_Mix_Form.cb_solarCheck_S.Enabled = False
            Global_value.Set_Control_Mix_Form.cb_solarCheck_S.Checked = False
            Global_value.Set_Control_Mix_Form.cb_solarCheck_S.CheckBoxBackColor = Color.Gray
            CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_solar_time_S, Color.Gray, False)
            CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_WindPower_S, Color.Gray, False)
            CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_EC_S, Color.Gray, False)

            Global_value.Set_Control_Mix_Form.cb_solarCheck_C_B.Enabled = False
            Global_value.Set_Control_Mix_Form.cb_solarCheck_C_B.Checked = False
            Global_value.Set_Control_Mix_Form.cb_solarCheck_C_B.CheckBoxBackColor = Color.Gray
            CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_solar_time_C_B, Color.Gray, False)
            CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_WindPower_C_B, Color.Gray, False)
            CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_EC_C_B, Color.Gray, False)

            Global_value.Set_Control_Mix_Form.cb_solarCheck_S_B.Enabled = False
            Global_value.Set_Control_Mix_Form.cb_solarCheck_S_B.Checked = False
            Global_value.Set_Control_Mix_Form.cb_solarCheck_S_B.CheckBoxBackColor = Color.Gray
            CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_solar_time_S_B, Color.Gray, False)
            CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_WindPower_S_B, Color.Gray, False)
            CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_EC_S_B, Color.Gray, False)

        End If






        If cb_SetBase(1) = True Then '배액측정센서 유무
            Global_value.Set_Control_Mix_Form.cb_WatherBase_ECSetting.Enabled = True
            Global_value.Set_Control_Mix_Form.cb_WatherBase_ECSetting.CheckBoxBackColor = Color.White



            If cb_SetComplex3_A(2) = True Then '배액의 ec를 기준으로 ec 공급량 조절 체크
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_WatherBase_ECSetting_Value_1, Color.Red, True)
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_WatherBase_ECSetting_Value_2, Color.Red, True)
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_WatherBase_EC_Value_1, Color.Red, True)
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_WatherBase_EC_Value_2, Color.Red, True)
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_WatherBase_Supply_Value_1, Color.Red, True)
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_WatherBase_Supply_Value_2, Color.Red, True)
            Else
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_WatherBase_ECSetting_Value_1, Color.Gray, False)
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_WatherBase_ECSetting_Value_2, Color.Gray, False)
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_WatherBase_EC_Value_1, Color.Gray, False)
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_WatherBase_EC_Value_2, Color.Gray, False)
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_WatherBase_Supply_Value_1, Color.Gray, False)
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_WatherBase_Supply_Value_2, Color.Gray, False)
            End If

        Else
            cb_SetComplex3_A(2) = False
            'cb_SetComplex3_B(2) = False
            Global_value.Set_Control_Mix_Form.cb_WatherBase_ECSetting.Enabled = False
            Global_value.Set_Control_Mix_Form.cb_WatherBase_ECSetting.Checked = False
            Global_value.Set_Control_Mix_Form.cb_WatherBase_ECSetting.CheckBoxBackColor = Color.Gray

            CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_WatherBase_ECSetting_Value_1, Color.Gray, False)
            CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_WatherBase_ECSetting_Value_2, Color.Gray, False)
            CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_WatherBase_EC_Value_1, Color.Gray, False)
            CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_WatherBase_EC_Value_2, Color.Gray, False)
            CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_WatherBase_Supply_Value_1, Color.Gray, False)
            CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_WatherBase_Supply_Value_2, Color.Gray, False)

        End If

        '//////////////////////////////////////////////////////////////
        Dim setComplex3Check_count As Boolean = False

        'If Global_value.Set_Control_Mix_Form.rd_A.Checked = True Then
        setComplex3Check_count = cb_SetComplex3_A(3)
        ' ElseIf Global_value.Set_Control_Mix_Form.rd_b.Checked = True Then
        'setComplex3Check_count = cb_SetComplex3_B(3)
        'End If


        If setComplex3Check_count = True = True Then
            CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_1Day_MAX_Supply, Color.Red, True)
        Else
            CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_1Day_MAX_Supply, Color.Gray, False)
        End If
        '///////////////////////////////////////////////////////////////////////


        If cb_SetBase(2) = True Then

            Global_value.Set_Control_Mix_Form.cb_badge_low.Enabled = True
            Global_value.Set_Control_Mix_Form.cb_badge_high.Enabled = True
            Global_value.Set_Control_Mix_Form.cb_badge_Temperature.Enabled = True

            Global_value.Set_Control_Mix_Form.cb_badge_low.CheckBoxBackColor = Color.White
            Global_value.Set_Control_Mix_Form.cb_badge_high.CheckBoxBackColor = Color.White
            Global_value.Set_Control_Mix_Form.cb_badge_Temperature.CheckBoxBackColor = Color.White

            If cb_SetComplex3_A(4) = True Then
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_badge_Start_time_A, Color.Red, True)
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_badge_End_time_A, Color.Red, True)
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_badge_Base_Amount_A, Color.Red, True)
            Else
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_badge_Start_time_A, Color.Gray, False)
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_badge_End_time_A, Color.Gray, False)
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_badge_Base_Amount_A, Color.Gray, False)
            End If



            If cb_SetComplex3_A(5) = True Then
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_badge_Base_Amount_C, Color.Red, True)
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_Suppluy_scale_D_C, Color.Red, True)
            Else
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_badge_Base_Amount_C, Color.Gray, False)
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_Suppluy_scale_D_C, Color.Gray, False)
            End If



            If cb_SetComplex3_A(6) = True Then
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_badge_Temperature_MAX, Color.Red, True)
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_badge_Temperature_Min, Color.Red, True)
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_Supply_scale_T_C_MAX, Color.Red, True)
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_Supply_scale_T_C_Min, Color.Red, True)
            Else
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_badge_Temperature_MAX, Color.Gray, False)
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_badge_Temperature_Min, Color.Gray, False)
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_Supply_scale_T_C_MAX, Color.Gray, False)
                CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_Supply_scale_T_C_Min, Color.Gray, False)
            End If

        Else

            cb_SetComplex3_A(4) = False
            cb_SetComplex3_A(5) = False
            cb_SetComplex3_A(6) = False


            Global_value.Set_Control_Mix_Form.cb_badge_low.Enabled = False
            Global_value.Set_Control_Mix_Form.cb_badge_high.Enabled = False
            Global_value.Set_Control_Mix_Form.cb_badge_Temperature.Enabled = False

            Global_value.Set_Control_Mix_Form.cb_badge_low.CheckBoxBackColor = Color.Gray
            Global_value.Set_Control_Mix_Form.cb_badge_high.CheckBoxBackColor = Color.Gray
            Global_value.Set_Control_Mix_Form.cb_badge_Temperature.CheckBoxBackColor = Color.Gray

            Global_value.Set_Control_Mix_Form.cb_badge_low.Checked = False
            Global_value.Set_Control_Mix_Form.cb_badge_high.Checked = False
            Global_value.Set_Control_Mix_Form.cb_badge_Temperature.Checked = False


            CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_badge_Start_time_A, Color.Gray, False)
            CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_badge_End_time_A, Color.Gray, False)
            CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_badge_Base_Amount_A, Color.Gray, False)

            CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_badge_Base_Amount_C, Color.Gray, False)
            CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_Suppluy_scale_D_C, Color.Gray, False)


            CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_badge_Temperature_MAX, Color.Gray, False)
            CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_badge_Temperature_Min, Color.Gray, False)
            CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_Supply_scale_T_C_MAX, Color.Gray, False)
            CommonFuntion.FontChange(Global_value.Set_Control_Mix_Form.label_Supply_scale_T_C_Min, Color.Gray, False)




        End If













    End Sub

End Module



