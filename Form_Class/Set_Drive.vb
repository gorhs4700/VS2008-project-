Public Class Set_Drive


    Dim _selectArea = 1
    Dim _isShow = False
    '메인화면전환
    'Private Sub Mainback()
    '    Display_Init()
    '    DirectCast((Owner), Main).smart_form.Show(0)
    '    DSP_CH = 0
    'End Sub

    '메인화면으로 이동시 화면 위치 초기화
    'Private Sub Display_Init()
    '    innerForm_DriveMenu.Visible = True
    '    innerForm_DriveMenu.Location = New Point(0, 0)
    'End Sub
    '화면 전환 시 모든 innerForm 비활성화(순간적으로)


    '메인화면전환 클릭
    Private Sub btn_back0_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_back0.Click
        If Main.SmartTimer2.IsStart = True Then Main.SmartTimer2.Stop()
        Main.SmartTimer2.TimeCount = 600
        Main.SmartTimer2.Start()
        Main.Timer2.Enabled = True
        pay_cont = 0
        passwordClickCheck = True

    End Sub

    '운전설정메뉴로 이동 클릭
    Private Sub btn_back1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_back1.Click
        Set_DriveTimerEnd()
        PageMove(PageView.DriveMenu)
        If radio_SetCom(0) = 1 Then
            Page_Event.DataSave(PageView.DriveMenu)
        End If
    End Sub

    '운전설정메뉴로 이동 클릭
    Private Sub btn_back2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_back2.Click
        PageMove(PageView.DriveMenu)
        If radio_SetCom(0) = 1 Then
            Page_Event.DataSave(PageView.DriveMenu)
        End If
    End Sub

    '구역설정화면으로 이동 클릭
    Private Sub btn_back3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_back3.Click
        PageMove(PageView.DriveMenu)
        If radio_SetCom(0) = 1 Then
            Page_Event.DataSave(PageView.DriveMenu)
        End If
    End Sub

    '구역설정화면 이동 클릭
    Private Sub btn_AreaSet_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_AreaSet.Click


        TimeSetting(Convert.ToInt32(Global_value.Set_Drive_Form.label_area.Text))
        PageMove(PageView.AreaSet)
        If radio_SetCom(0) = 1 Then
            Page_Event.DataSave(PageView.AreaSet)
        End If

    End Sub

    '제어모드화면 이동 클릭
    Private Sub btn_ControlMode_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_ControlMode.Click
        PageMove(PageView.ControlMode)
        If radio_SetCom(0) = 1 Then
            Page_Event.DataSave(PageView.ControlMode)
        End If
    End Sub

    '구역설정 저장 클릭
    Private Sub btn_save_AreaSet_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_save_AreaSet.Click
        If S0ST_BT1 = 0 Then    '공급중
            Data_Apply()
            AreaSet_Setting.dataSave(Me)
            Funtion_InputData.DataResult_Send()

            SaveEvent()
            SettingData_Save()
            If radio_SetCom(0) = 1 Then
                AreaSet_Event.DataSave(Global_value.Set_Drive_Form, "#SR")
            End If
        Else
            SaveErrorEvent()
        End If



        ' Set_DriveTimerEnd()
    End Sub

    '제어방식설정 저장 클릭
    Private Sub btn_save_ControlMode_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_save_ControlMode.Click

        Dim n As Integer

        tap_no = 0
        If S0ST_BT1 = 0 Then
            zone_bit(1) = 1


            If radio_Control_Mix.Checked = True Then '복합
                guon5_cnt = 0
                guon5_1_cnt = 0

            ElseIf radio_Control_Time.Checked = True Then '시간
                guon5_cnt = 0
                guon5_1_cnt = 0

            Else                                    '수동

            End If

            '     s0_set1(Me)


            If tms_on2 = 4 Then n = 2
            If Not tms_on2 = 0 Then n = tms_on2 - 1

            Dim count_min As Integer
            Dim count_max As Integer

            If n = 0 Then
                count_min = label_SetComplex1_time1(3)
                count_max = label_SetComplex1_time1(4)
            ElseIf n = 1 Then
                count_min = label_SetComplex1_time2(3)
                count_max = label_SetComplex1_time2(4)
            Else
                count_min = label_SetComplex1_time3(3)
                count_max = label_SetComplex1_time3(4)

            End If



            guon2_cnt = count_min ' [phg] 복합제어 최소 기본대기
            guon3_cnt = count_max
            ilsa1_temp = 0
            ET_da(0) = 0
            guon2_1_cnt = label_SetComplex2_time1(3)
            guon3_1_cnt = label_SetComplex2_time1(4)
            ilsa2_1_temp = 0

            If radio_Control_Time.Checked <> True Then
                If radio_ControlMode(1) = 0 Then
                    radio_supply_Time.RadioCheckColor = Color.Gray
                    radio_supply_Time.Checked = True

                Else
                    radio_supply_meter.RadioCheckColor = Color.Gray
                    radio_supply_meter.Checked = True

                End If
            End If



            ControlMode_Setting.dataSave(Me)

            'If radio_Control_Time.Checked <> True Then
            '    radio_supply_Time.Checked = False
            '    radio_supply_meter.Checked = False
            '    radio_supply_Time.RadioCheckColor = Color.Red
            '    radio_supply_meter.RadioCheckColor = Color.Red
            'End If

            SaveEvent()
            SettingData_Save()
            If radio_SetCom(0) = 1 Then
                ControlMode_Event.DataSave(Global_value.Set_Drive_Form, "#SR")
            End If

        Else
            SaveErrorEvent()
        End If



    End Sub

    ' 공급량 초기화 & 교반기 설정
    Private Sub btn_SupplyReset_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_EtcLineSetting.Click
        '   SetEtcLine_Setting.dataSave(Me)

        If Global_value.Set_Config_Form.radio_Dline_3.Checked = True Or Global_value.Set_Config_Form.radio_Eline_2.Checked = True Then
            PageMove(PageView.EtcLine)

            If radio_SetCom(0) = 1 Then
                Page_Event.DataSave(PageView.EtcLine)
            End If
        End If


    End Sub

    '시간제어, 복합제어 설정과 관련한 세부설정으로 이동
    Private Sub btn_set_detail_1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_set_detail_1.Click
        If radio_Control_Mix.Checked = True Then
            PageMove(PageView.SetComplex1)

            If radio_SetCom(0) = 1 Then
                Page_Event.DataSave(PageView.SetComplex1)
            End If
        End If




    End Sub

    '총 공급량 초기화
    Private Sub btn_init_Total_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        MsgBox("총 공급량 초기화")
    End Sub

    '금일 공급량 초기화
    Private Sub btn_init_Today_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        MsgBox("금일 공급량 초기화")
    End Sub

    '1구역과 동일하게
    Private Sub btn_sameConfig_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        MsgBox("1구역과 동일하게 저장")
    End Sub




    Private Sub btn_sameConfig1_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_sameConfig1.Click
        Data_Apply()
        AreaSet_Funtion.SameConfig1_Setting()
    End Sub


#Region "1구역"

    Private Sub label_AreaChange1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_AreaChange1.Click, label_EC_area1.Click, label_pH_area1.Click, label_Supply_area1.Click
        Data_Apply()
        AreaSet_Funtion.DisplayChange(1)
        TimeSetting(1)
    End Sub

#End Region


#Region "2 구역"

    Private Sub label_AreaChange2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_AreaChange2.Click, label_EC_area2.Click, label_pH_area2.Click, label_Supply_area2.Click
        Data_Apply()
        AreaSet_Funtion.DisplayChange(2)
        TimeSetting(2)
    End Sub

#End Region


#Region "3구역"

    Private Sub label_AreaChange3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_AreaChange3.Click, label_EC_area3.Click, label_pH_area3.Click, label_Supply_area3.Click
        Data_Apply()
        AreaSet_Funtion.DisplayChange(3)
        TimeSetting(3)
    End Sub

#End Region


#Region "4구역"

    Private Sub label_AreaChange4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_AreaChange4.Click, label_EC_area4.Click, label_pH_area4.Click, label_Supply_area4.Click
        Data_Apply()
        AreaSet_Funtion.DisplayChange(4)
        TimeSetting(4)
    End Sub

#End Region

#Region "5구역"

    Private Sub label_AreaChange5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_AreaChange5.Click, label_EC_area5.Click, label_pH_area5.Click, label_Supply_area5.Click
        Data_Apply()
        AreaSet_Funtion.DisplayChange(5)
        TimeSetting(5)
    End Sub






#End Region

#Region "6구역"


    Private Sub label_AreaChange6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_AreaChange6.Click, label_EC_area6.Click, label_pH_area6.Click, label_Supply_area6.Click
        Data_Apply()
        AreaSet_Funtion.DisplayChange(6)
        TimeSetting(6)
    End Sub

#End Region


#Region "지역 7"

    Private Sub label_AreaChange7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_AreaChange7.Click, label_EC_area7.Click, label_pH_area7.Click, label_Supply_area7.Click
        Data_Apply()
        AreaSet_Funtion.DisplayChange(7)
        TimeSetting(7)
    End Sub

#End Region

#Region "8 구역"

    Private Sub label_AreaChange8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_AreaChange8.Click, label_EC_area8.Click, label_pH_area8.Click, label_Supply_area8.Click
        Data_Apply()
        AreaSet_Funtion.DisplayChange(8)
        TimeSetting(8)
    End Sub

#End Region


#Region "지역 9"

    Private Sub label_AreaChange9_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_AreaChange9.Click, label_EC_area9.Click, label_pH_area9.Click, label_Supply_area9.Click
        Data_Apply()
        AreaSet_Funtion.DisplayChange(9)
        TimeSetting(9)
    End Sub


#End Region

#Region "10 지역"

    Private Sub label_AreaChange10_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_AreaChange10.Click, label_EC_area10.Click, label_pH_area10.Click, label_Supply_area10.Click
        Data_Apply()
        AreaSet_Funtion.DisplayChange(10)
        TimeSetting(10)
    End Sub


#End Region

#Region "11"


    Private Sub label_AreaChange11_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_AreaChange11.Click, label_EC_area11.Click, label_pH_area11.Click, label_Supply_area11.Click
        Data_Apply()
        AreaSet_Funtion.DisplayChange(11)
        TimeSetting(11)
    End Sub


#End Region


#Region "12"

    Private Sub label_AreaChange12_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_AreaChange12.Click, label_EC_area12.Click, label_pH_area12.Click, label_Supply_area12.Click
        Data_Apply()
        AreaSet_Funtion.DisplayChange(12)
        TimeSetting(12)
    End Sub


#End Region





    Private Sub label_SupplySetting_AllAreaSupply_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'INPUT_DATA_Setting(label_SupplySetting_AllAreaSupply, LabelType.int)
    End Sub






    Private Sub btn_Oncesupply_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Oncesupply_1.Click, btn_Oncesupply_2.Click   ' 복합제어,시간제어 1회공급
        Dim n As Integer

        If radio_Control_Mix.Checked = True And radio_ControlMode(0) <> 0 Then
            Exit Sub
        ElseIf radio_Control_Time.Checked = True And radio_ControlMode(0) <> 1 Then
            Exit Sub
        End If



        If radio_SetCom(1) = 0 Then Exit Sub
        Try
            If main_st = 0 Then Exit Sub '#############

            If Arl_on(0) Or Arl_on(1) Or Arl_on(2) Or Arl_on(3) = 1 Or Arl_on(6) = 1 Then Return
            ' If Arl_on(0) Or Arl_on(1) Or Arl_on(2) Or Arl_on(3) = 1 Then Return
            If S0ST_BT1 = 1 Then Return '|||
            S0ST_BT1 = 1
            gu_no = 0

            '   ControlMode_Setting.dataSave(Me)


            Dim count_min As Integer
            Dim count_max As Integer

            If tms_on2 = 4 Then n = 0
            If Not tms_on2 = 0 Then n = tms_on2 - 1

            Select Case radio_ControlMode(0)            '운전방식
                Case 0  '"  복합제어"
                    If tms_on2 >= 26 Then tms_on2 = 0

                    If n = 0 Then
                        count_min = label_SetComplex1_time1(3)
                        count_max = label_SetComplex1_time1(4)
                    ElseIf n = 1 Then
                        count_min = label_SetComplex1_time2(3)
                        count_max = label_SetComplex1_time2(4)
                    Else
                        count_min = label_SetComplex2_time1(3)
                        count_max = label_SetComplex2_time1(4)

                    End If

                    guon2_cnt = count_min ' [phg] 복합제어 최소 기본대기
                    guon3_cnt = count_max
                    guon2_1_cnt = label_SetComplex2_time1(3) ' 최소시간
                    guon3_1_cnt = label_SetComplex2_time1(4) '최대시간

                Case 1  '"  시간제어"

                    If tms_on >= 26 Then tms_on = 0
                    If radio_ControlMode(1) = 1 Then                    '일정간격 공급

                        guon5_cnt = label_Set_Time_SupplyMeter_SupplyTime     ')))) 공급간격
                        guon5_1_cnt = label_Set_Time_SupplyMeter_SupplyTime     ')))) 공급간격
                    Else
                        guon5_cnt = 5
                        guon5_1_cnt = 5
                    End If
            End Select




            If cb_SetBaseAreaControl = True Then '2제어?

                S0ST_BT2 = 3


            Else
                S0ST_BT2 = 0
            End If


            ilsa1_temp = 0
            ilsa2_1_temp = 0
            ET_da(0) = 0
            tms_per = 100
            'tms_per1 = 100
            'tms_per2 = 100

            selfSupply = 1


            PageMove(PageView.MainDrive)
            If radio_SetCom(0) = 1 Then
                Page_Event.DataSave(PageView.MainDrive)
            End If
            Main.Timer2.Enabled = True
        Catch exp As Exception
            MsgBox(exp.ToString())

        End Try




    End Sub
    Private Sub btn_Oncesupply_3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Oncesupply_3.Click


        If S0ST_BT1 = 1 Then Return '|||

        Dim k As Integer, n As Integer
        Dim check1 As Integer = 0
        Dim check2 As Integer = 0
        Dim checkData As SmartX.SmartCheckBox() = {cb_SelfControl_Area1, cb_SelfControl_Area2, cb_SelfControl_Area3, cb_SelfControl_Area4, cb_SelfControl_Area5, cb_SelfControl_Area6, cb_SelfControl_Area7, cb_SelfControl_Area8, cb_SelfControl_Area9, cb_SelfControl_Area10, cb_SelfControl_Area11, cb_SelfControl_Area12}
        If radio_SetCom(1) = 0 Then Exit Sub
        Try




            If main_st = 0 Then Exit Sub '#############
            If Arl_on(0) Or Arl_on(1) Or Arl_on(2) Or Arl_on(3) = 1 Or Arl_on(6) = 1 Then Return
            'If Arl_on(0) Or Arl_on(1) Or Arl_on(2) Or Arl_on(3) = 1 Then Return
            If radio_ControlMode(1) = 0 Then
                radio_supply_Time.RadioCheckColor = Color.Gray
                radio_supply_Time.Checked = True


            Else
                radio_supply_meter.RadioCheckColor = Color.Gray
                radio_supply_meter.Checked = True
            End If


            ControlMode_Setting.dataSave(Me)
            SettingData_Save()
            radio_supply_Time.Checked = False
            radio_supply_meter.Checked = False
            radio_supply_Time.RadioCheckColor = Color.Red
            radio_supply_meter.RadioCheckColor = Color.Red

            If Me.btn_Oncesupply_3.ButtonStatus = SmartX.SmartButton.BUTSTATUS.DOWN Then

                If S0ST_BT1 = 1 Then Return '|||
                S0ST_BT1 = 1





                If MODULE1.cb_SetBaseAreaControl = False Then
                    S0ST_BT2 = 0
                Else

                    For k = 0 To MODULE1.ud_SetBase(1) - 1
                        If checkData(k).Checked = True Then
                            check1 = 1
                        End If
                    Next

                    For i = MODULE1.ud_SetBase(1) To MODULE1.ud_SetBase(1) + MODULE1.ud_SetBase(2) - 1
                        If checkData(i).Checked = True Then
                            check2 = 1
                        End If
                    Next

                    If check1 = 1 And check2 = 1 Then
                        S0ST_BT2 = 3
                    ElseIf check1 = 1 And check2 = 0 Then
                        S0ST_BT2 = 1
                    ElseIf check1 = 0 And check2 = 1 Then
                        S0ST_BT2 = 2
                    End If


                    check1 = 0
                    check2 = 0
                End If


                'MsgBox("수동 제어 1회 공급")
                gu_no = 0

                If cb_supply_mix.Checked = True Then
                    If MODULE1.cb_SetBaseAreaControl = False Then
                        guon2_cnt = label_SetComplex1_time1(3)
                        guon3_cnt = label_SetComplex1_time1(4)
                        guon2_1_cnt = 0
                        guon3_1_cnt = 0
                    Else
                        guon2_cnt = label_SetComplex1_time1(3)
                        guon2_1_cnt = label_SetComplex2_time1(3)
                        guon3_cnt = label_SetComplex1_time1(4)
                        guon3_1_cnt = label_SetComplex2_time1(4)
                    End If
                End If

                If Not tms_on2 = 0 Then n = tms_on2 - 1
                If tms_on2 = 4 Then n = 0
                PageMove(PageView.MainDrive)
                If radio_SetCom(0) = 1 Then
                    Page_Event.DataSave(PageView.MainDrive)
                End If
                Main.Timer2.Enabled = True
            Else
                If S0ST_BT1 = 0 Then Return
                main_ebt = " 공급 대기중"
                soket_main_ebt = 0
                S0ST_BT1 = 0
                gu_no = 0
                zone = 0
                gu_cnt = 0
                guon1_cnt = 0
                guon4_cnt = 0
                gu_vbit = 0
                wt_end3()            '====저장

                For k = 12 To 24             '구역밸브
                    ST4_PT(k) = 0
                Next k

                For k = 0 To 11             '
                    ST4_PT(k) = 0
                Next k
            End If
            rx_on = 0   '통신작동
            'Me.Timer_1.Interval = 2000
        Catch exp As Exception
            exp.ToString()
        End Try


    End Sub

    Private Sub btn_set_detail_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_set_detail_2.Click

        If radio_Control_Time.Checked = True Then

            If radio_supply_Time.Checked = False And radio_supply_meter.Checked = False Then
                Return
            End If



            If radio_supply_Time.Checked = True Then     ' 시간 간격 제어 체크시 
                PageMove(PageView.SetTime1)
                If radio_SetCom(0) = 1 Then
                    Page_Event.DataSave(PageView.SetTime1)
                End If
            Else                             '일정간격 공급 체크
                PageMove(PageView.SetTime2)
                If radio_SetCom(0) = 1 Then
                    Page_Event.DataSave(PageView.SetTime2)
                End If
            End If


        End If




    End Sub





    Private Sub btn_Setting_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Setting.Click
        PageMove(PageView.SetMenu)
        If radio_SetCom(0) = 1 Then
            Page_Event.DataSave(PageView.SetMenu)
        End If
    End Sub

    Private Sub btn_DrivingMonitor_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_DrivingMonitor.Click
        PageMove(PageView.MainDrive)
        If radio_SetCom(0) = 1 Then
            Page_Event.DataSave(PageView.MainDrive)
        End If
    End Sub

    Private Sub btn_SensorInfo_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_SensorInfo.Click
        PageMove(PageView.MainMonitor)
    End Sub

    Private Sub radio_TimeSupply_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles radio_TimeSupply.Click

        'pb_SupplyValue.Image = My.Resources.img_supplyValue_Time

        If MODULE1.radio_SetBase(9) = 0 Then
            'label_supplyValue1.Text = "공급시간(분)"
            'label_supplyValue2.Text = "공급시간(분)"
            innerForm_AreaSet.BackImage = My.Resources.img_AreaSet3
        Else
            innerForm_AreaSet.BackImage = My.Resources.img_AreaSet1
            'label_supplyValue1.Text = "공급시간(초)"
            'label_supplyValue2.Text = "공급시간(초)"
        End If

        'label_WatherStop.Text = "초"


        SupplyTypeChange(2)



    End Sub

    Private Sub radio_MeterSupply_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles radio_MeterSupply.Click
        'label_supplyValue1.Text = "공급량(L)"
        'label_supplyValue2.Text = "공급량(L)"
        'label_WatherStop.Text = "L"
        innerForm_AreaSet.BackImage = My.Resources.img_AreaSet2
        SupplyTypeChange(1)

    End Sub

    Private Sub radio_Control_Mix_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles radio_Control_Mix.Click
        Control_Mix_Setting()
    End Sub

    Private Sub radio_Control_Time_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles radio_Control_Time.Click
        Control_Time_Setting()


        'If radio_supply_Time.Checked = False And radio_supply_meter.Checked = False Then
        '    radio_supply_Time.Checked = True
        'End If

    End Sub

    Private Sub radio_Control_Self_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles radio_Control_Self.Click
        Control_Self_Setting()
    End Sub


    Public Sub Control_Mix_Setting()
        btn_set_detail_1.Enabled = True
        btn_Oncesupply_1.Enabled = True


        btn_set_detail_2.Enabled = False
        btn_Oncesupply_2.Enabled = False
        btn_Oncesupply_3.Enabled = False

        '   CommonFuntion.RadioButtonChange(radio_supply_Time, Color.Gray, False, radio_supply_Time.Checked)
        '  CommonFuntion.RadioButtonChange(radio_supply_meter, Color.Gray, False, radio_supply_meter.Checked)
        radio_supply_Time.RadioBackColor = Color.Gray
        radio_supply_Time.Enabled = False
        radio_supply_meter.RadioBackColor = Color.Gray
        radio_supply_meter.Enabled = False

        If radio_ControlMode(1) = 0 Then
            radio_supply_Time.Checked = True
        Else
            radio_supply_meter.Checked = True
        End If


        CommonFuntion.CheckBoxChange(cb_SelfControl_Area1, Color.Gray, False)
        CommonFuntion.CheckBoxChange(cb_SelfControl_Area2, Color.Gray, False)
        CommonFuntion.CheckBoxChange(cb_SelfControl_Area3, Color.Gray, False)
        CommonFuntion.CheckBoxChange(cb_SelfControl_Area4, Color.Gray, False)
        CommonFuntion.CheckBoxChange(cb_SelfControl_Area5, Color.Gray, False)
        CommonFuntion.CheckBoxChange(cb_SelfControl_Area6, Color.Gray, False)
        CommonFuntion.CheckBoxChange(cb_SelfControl_Area7, Color.Gray, False)
        CommonFuntion.CheckBoxChange(cb_SelfControl_Area8, Color.Gray, False)
        CommonFuntion.CheckBoxChange(cb_SelfControl_Area9, Color.Gray, False)
        CommonFuntion.CheckBoxChange(cb_SelfControl_Area10, Color.Gray, False)
        CommonFuntion.CheckBoxChange(cb_SelfControl_Area11, Color.Gray, False)
        CommonFuntion.CheckBoxChange(cb_SelfControl_Area12, Color.Gray, False)
        CommonFuntion.CheckBoxChange(cb_supply_mix, Color.Gray, False)
        CommonFuntion.CheckBoxChange(cb_supply_time, Color.Gray, False)
        cb_SelfControl_Area1.Checked = False
        cb_SelfControl_Area2.Checked = False
        cb_SelfControl_Area3.Checked = False
        cb_SelfControl_Area4.Checked = False
        cb_SelfControl_Area5.Checked = False
        cb_SelfControl_Area6.Checked = False
        cb_SelfControl_Area7.Checked = False
        cb_SelfControl_Area8.Checked = False
        cb_SelfControl_Area9.Checked = False
        cb_SelfControl_Area10.Checked = False
        cb_SelfControl_Area11.Checked = False
        cb_SelfControl_Area12.Checked = False
        cb_supply_mix.Checked = False
        cb_supply_time.Checked = False
    End Sub

    Public Sub Control_Time_Setting()
        btn_set_detail_1.Enabled = False
        btn_Oncesupply_1.Enabled = False


        btn_set_detail_2.Enabled = True
        btn_Oncesupply_2.Enabled = True
        btn_Oncesupply_3.Enabled = False

        'CommonFuntion.RadioButtonChange(radio_supply_Time, Color.White, True, False)
        'CommonFuntion.RadioButtonChange(radio_supply_meter, Color.White, True, False)

        radio_supply_Time.RadioBackColor = Color.White
        radio_supply_Time.RadioCheckColor = Color.Red
        radio_supply_Time.Enabled = True
        radio_supply_meter.RadioBackColor = Color.White
        radio_supply_meter.Enabled = True
        radio_supply_meter.RadioCheckColor = Color.Red


        If radio_ControlMode(1) = 0 Then
            radio_supply_Time.Checked = True
        Else
            radio_supply_meter.Checked = True
        End If




        CommonFuntion.CheckBoxChange2(cb_SelfControl_Area1, Color.Gray, False, False)
        CommonFuntion.CheckBoxChange2(cb_SelfControl_Area2, Color.Gray, False, False)
        CommonFuntion.CheckBoxChange2(cb_SelfControl_Area3, Color.Gray, False, False)
        CommonFuntion.CheckBoxChange2(cb_SelfControl_Area4, Color.Gray, False, False)
        CommonFuntion.CheckBoxChange2(cb_SelfControl_Area5, Color.Gray, False, False)
        CommonFuntion.CheckBoxChange2(cb_SelfControl_Area6, Color.Gray, False, False)
        CommonFuntion.CheckBoxChange2(cb_SelfControl_Area7, Color.Gray, False, False)
        CommonFuntion.CheckBoxChange2(cb_SelfControl_Area8, Color.Gray, False, False)
        CommonFuntion.CheckBoxChange2(cb_SelfControl_Area9, Color.Gray, False, False)
        CommonFuntion.CheckBoxChange2(cb_SelfControl_Area10, Color.Gray, False, False)
        CommonFuntion.CheckBoxChange2(cb_SelfControl_Area11, Color.Gray, False, False)
        CommonFuntion.CheckBoxChange2(cb_SelfControl_Area12, Color.Gray, False, False)
        CommonFuntion.CheckBoxChange2(cb_supply_mix, Color.Gray, False, False)
        CommonFuntion.CheckBoxChange2(cb_supply_time, Color.Gray, False, False)
    End Sub

    Public Sub Control_Self_Setting()
        Dim cb_SelfControl() As SmartX.SmartCheckBox = {cb_SelfControl_Area1, cb_SelfControl_Area2, cb_SelfControl_Area3, _
                                                  cb_SelfControl_Area4, cb_SelfControl_Area5, cb_SelfControl_Area6, _
                                                  cb_SelfControl_Area7, cb_SelfControl_Area8, cb_SelfControl_Area9, _
                                                  cb_SelfControl_Area10, cb_SelfControl_Area11, cb_SelfControl_Area12}

        btn_set_detail_1.Enabled = False
        btn_Oncesupply_1.Enabled = False


        btn_set_detail_2.Enabled = False
        btn_Oncesupply_2.Enabled = False
        btn_Oncesupply_3.Enabled = True

        'CommonFuntion.RadioButtonChange(radio_supply_Time, Color.Gray, False, radio_supply_Time.Checked)
        'CommonFuntion.RadioButtonChange(radio_supply_meter, Color.Gray, False, radio_supply_meter.Checked)
        radio_supply_Time.RadioBackColor = Color.Gray
        radio_supply_Time.Enabled = False
        radio_supply_meter.RadioBackColor = Color.Gray
        radio_supply_meter.Enabled = False

        If radio_ControlMode(1) = 0 Then
            radio_supply_Time.Checked = True
        Else
            radio_supply_meter.Checked = True
        End If

        Dim areaCount As Integer = 0



        If Base_SettingValue.AreaSetting = False Then

            areaCount = Base_SettingValue.Area2
        Else

            areaCount = Base_SettingValue.Area2 + Base_SettingValue.Area3
        End If

        For i As Integer = 0 To areaCount - 1
            CommonFuntion.CheckBoxChange2(cb_SelfControl(i), Color.White, True, True)
        Next

        For j As Integer = areaCount To 11
            CommonFuntion.CheckBoxChange(cb_SelfControl(j), Color.Gray, False)
        Next
        CommonFuntion.CheckBoxChange3(cb_supply_mix, Color.White, True)
        CommonFuntion.CheckBoxChange3(cb_supply_time, Color.White, True)
        If MODULE1.radio_ControlMode(0) = 0 Then
            cb_supply_mix.Checked = True
        ElseIf MODULE1.radio_ControlMode(0) = 1 Then
            cb_supply_time.Checked = True
        End If
    End Sub










    Private Sub btn_save_supply_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_save_supply.Click


        If S0ST_BT1 = 0 Then    '공급중
            SetEtcLine_Setting.dataSave(Me)

            SaveEvent()
            If radio_SetCom(0) = 1 Then
                Set_EtcLine_Event.DataSave(Global_value.Set_Drive_Form, "#SR")
            End If
        Else
            SaveErrorEvent()
        End If


    End Sub




    Private Sub ud_SupplySetting_PortCount_OnDecButClick_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ud_SupplySetting_PortCount.OnDownButtonClick, ud_SupplySetting_PortCount.OnUpButtonClick, ud_SupplySetting_OneSupply.OnDownButtonClick, ud_SupplySetting_OneSupply.OnUpButtonClick
        Dim udValue As Integer = Math.Round(ud_SupplySetting_PortCount.Value * ud_SupplySetting_OneSupply.Value * 0.001, 0)
        If (udValue \ 10) * 10 + IIf((udValue Mod 10) >= 5, 10, 0) <= 10 Then
            ud_SupplySetting_AllAreaSupply.Value = 10
        ElseIf (udValue \ 10) * 10 + IIf((udValue Mod 10) >= 5, 10, 0) >= 1990 Then
            ud_SupplySetting_AllAreaSupply.Value = 1990
        Else
            ud_SupplySetting_AllAreaSupply.Value = (udValue \ 10) * 10 + IIf((udValue Mod 10) >= 5, 10, 0)
        End If
        Dim key As String = "Area" + label_area.Text
        ControlListValue(key).Label_supply.Text = ud_SupplySetting_AllAreaSupply.Value
    End Sub


    Public Sub wt_end3()
        gu_vbit = 0
        stop_time = hor1 '관수종료시간=====
        sev_wat(Main)
        sev_power(Main)          '정전대비 저장

    End Sub



    Private Sub btn_ViewData_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_ViewData.Click
        PageMove(PageView.SensorGrapfView)
    End Sub

    Private Sub ud_ecValue_Setting_OnDecButClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ud_ecValue_Setting.OnDownButtonClick, ud_ecValue_Setting.OnUpButtonClick

        Dim key As String = "Area" + label_area.Text
        ControlListValue(key).Label_ecValue.Text = Format(ud_ecValue_Setting.Value, "#0.0")

    End Sub

    Private Sub ud_phValue_Setting_OnDecButClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ud_phValue_Setting.OnDownButtonClick, ud_phValue_Setting.OnUpButtonClick
        Dim key As String = "Area" + label_area.Text
        ControlListValue(key).Label_phValue.Text = Format(ud_phValue_Setting.Value, "#0.0")

    End Sub

    Private Sub ud_SupplyTime_OnDecButClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ud_SupplyTime.OnDownButtonClick, ud_SupplyTime.OnUpButtonClick
        Dim key As String = "Area" + label_area.Text
        ControlListValue(key).Label_supply.Text = ud_SupplyTime.Value

    End Sub


    Private Sub ud_SupplySetting_AllAreaSupply_OnDecButClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ud_SupplySetting_AllAreaSupply.OnDownButtonClick, ud_SupplySetting_AllAreaSupply.OnUpButtonClick
        Dim key As String = "Area" + label_area.Text
        ControlListValue(key).Label_supply.Text = ud_SupplySetting_AllAreaSupply.Value

    End Sub

    Sub TimeSetting(ByRef area As Integer)

        Dim img() As PictureBox = {pb_areaSet_1, pb_areaSet_2, pb_areaSet_3, pb_areaSet_4, pb_areaSet_5, pb_areaSet_6, pb_areaSet_7, pb_areaSet_8, pb_areaSet_9, pb_areaSet_10, pb_areaSet_11, pb_areaSet_12}


        img(_selectArea - 1).Show()
        label_area.Show()
        _selectArea = area

        SmartTimer1.Interval = 500
        SmartTimer1.Start()

    End Sub

    Sub Set_DriveTimer_Funtion()

        Dim img() As PictureBox = {pb_areaSet_1, pb_areaSet_2, pb_areaSet_3, pb_areaSet_4, pb_areaSet_5, pb_areaSet_6, pb_areaSet_7, pb_areaSet_8, pb_areaSet_9, pb_areaSet_10, pb_areaSet_11, pb_areaSet_12}


        If _isShow = False Then

            img(_selectArea - 1).Hide()
            label_area.Hide()
            _isShow = True
        ElseIf _isShow = True Then
            img(_selectArea - 1).Show()
            label_area.Show()
            _isShow = False
        End If

    End Sub



    Private Sub SmartTimer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SmartTimer1.Tick
        Set_DriveTimer_Funtion()
    End Sub

    Sub Set_DriveTimerEnd()
        Dim img() As PictureBox = {pb_areaSet_1, pb_areaSet_2, pb_areaSet_3, pb_areaSet_4, pb_areaSet_5, pb_areaSet_6, pb_areaSet_7, pb_areaSet_8, pb_areaSet_9, pb_areaSet_10, pb_areaSet_11, pb_areaSet_12}
        img(_selectArea - 1).Show()
        label_area.Show()
        _selectArea = 1
        SmartTimer1.Stop()
        _isShow = False



    End Sub


    Private Sub cb_todayWatherStop_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_todayWatherStopSetting.Click
        If cb_todayWatherStopSetting.Checked = True Then

            cb_todayWatherStop = 1
            sev_power(Main)
            today_watherStopBit = 5
            sev_arm2(Main)

            selectMsgBox = MsgBoxMenu.TodayWatherStop
            showForm = ShowMenu.msg
            Dim form As Msg = New Msg
            msgForm = form
            msgForm.ShowDialog()

        Else


            cb_todayWatherStop = 0
            sev_power(Main)
            main_ebt = "공급 대기중"
            soket_main_ebt = 0
            today_watherStopBit = 6
            sev_arm2(Main)
            today_watherStopBit = 0

            selectMsgBox = MsgBoxMenu.TodayWatherStopCancle
            showForm = ShowMenu.msg
            Dim form As Msg = New Msg
            msgForm = form
            msgForm.ShowDialog()

        End If
        If radio_SetCom(0) = 1 Then
            Set_Drive_Event.DataSave(Global_value.Set_Drive_Form, "#SR")
        End If

    End Sub






    Private Sub cb_ReadyTime_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_ReadyTime.Click
        Dim img() As PictureBox = {pb_ready_1, pb_ready_2, pb_ready_3, pb_ready_4, pb_ready_5, pb_ready_6, pb_ready_7, pb_ready_8, pb_ready_9, pb_ready_10, pb_ready_11, pb_ready_12}
        Dim key As Integer = Convert.ToInt32(label_area.Text) - 1
        If cb_ReadyTime.Checked = True Then
            '  cb_OnlyWather.Enabled = True
            ud_ReadyTime.Enabled = True

            '   cb_OnlyWather.CheckBoxBackColor = Color.White
            ud_ReadyTime.TextColor = Color.Red
            img(key).Visible = True
        Else
            ' cb_OnlyWather.Enabled = False
            ud_ReadyTime.Enabled = False

            ' cb_OnlyWather.CheckBoxBackColor = Color.Gray
            ud_ReadyTime.TextColor = Color.Gray
            img(key).Visible = False
        End If


    End Sub


    Private Sub cb_Wash_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_Wash.Click
        Dim img() As PictureBox = {pb_wash_1, pb_wash_2, pb_wash_3, pb_wash_4, pb_wash_5, pb_wash_6, pb_wash_7, pb_wash_8, pb_wash_9, pb_wash_10, pb_wash_11, pb_wash_12}
        Dim key As Integer = Convert.ToInt32(label_area.Text) - 1

        If cb_Wash.Checked = True Then
            ud_WashTime.Enabled = True
            ud_WashAmount.Enabled = True

            ud_WashTime.TextColor = Color.Red
            ud_WashAmount.TextColor = Color.Red
            img(key).Visible = True
        Else
            ud_WashTime.Enabled = False
            ud_WashAmount.Enabled = False

            ud_WashTime.TextColor = Color.Gray
            ud_WashAmount.TextColor = Color.Gray
            img(key).Visible = False
        End If
    End Sub






    Private Sub btn_sameBefore_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_sameBefore.Click


        If label_area.Text = "1" Then
            Return
        End If

        Data_Apply()
        AreaSet_Funtion.SameConfig2_Setting()
    End Sub

    Private Sub cb_supply_mix_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_supply_mix.Click
        cb_supply_time.Checked = False
    End Sub

    Private Sub cb_supply_time_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_supply_time.Click
        cb_supply_mix.Checked = False
    End Sub


    Private Sub cb_EtcDLine_NotUse_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_EtcDLine_NotUse.Click
        If cb_EtcDLine_NotUse.Checked = True Then
            cb_EtcDLine_1AreaUse.Enabled = False
            cb_EtcDLine_2AreaUse.Enabled = False
            cb_EtcDLine_1AreaUse.Checked = False
            cb_EtcDLine_2AreaUse.Checked = False

            cb_EtcDLine_1AreaUse.CheckBoxBackColor = Color.Gray
            cb_EtcDLine_2AreaUse.CheckBoxBackColor = Color.Gray
        Else
            cb_EtcDLine_1AreaUse.Enabled = True
            cb_EtcDLine_2AreaUse.Enabled = True
            cb_EtcDLine_1AreaUse.CheckBoxBackColor = Color.White
            cb_EtcDLine_2AreaUse.CheckBoxBackColor = Color.White
        End If
    End Sub

    Private Sub cb_EtcELine_NotUse_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_EtcELine_NotUse.Click
        If cb_EtcELine_NotUse.Checked = True Then
            cb_EtcELine_1AreaUse.Enabled = False
            cb_EtcELine_2AreaUse.Enabled = False
            cb_EtcELine_1AreaUse.Checked = False
            cb_EtcELine_2AreaUse.Checked = False
            cb_EtcELine_1AreaUse.CheckBoxBackColor = Color.Gray
            cb_EtcELine_2AreaUse.CheckBoxBackColor = Color.Gray
        Else
            cb_EtcELine_1AreaUse.Enabled = True
            cb_EtcELine_2AreaUse.Enabled = True
            cb_EtcELine_1AreaUse.CheckBoxBackColor = Color.White
            cb_EtcELine_2AreaUse.CheckBoxBackColor = Color.White
        End If
    End Sub


    Public Sub OutSingle_Play(ByVal timeZone_A As Integer, ByVal timeZone_B As Integer, ByVal playBit As Integer)
        Dim n As Integer


        Try
            If main_st = 0 Then Exit Sub '#############

            If Arl_on(0) Or Arl_on(1) Or Arl_on(2) Or Arl_on(3) = 1 Or Arl_on(6) = 1 Then Return
            ' If Arl_on(0) Or Arl_on(1) Or Arl_on(2) Or Arl_on(3) = 1 Then Return
            If S0ST_BT1 = 1 Then Return '|||

            gu_no = 0

            '   ControlMode_Setting.dataSave(Me)


            Dim count_A_min As Integer
            Dim count_A_max As Integer
            Dim conut_A_per As Integer
            Dim count_B_min As Integer
            Dim count_B_max As Integer
            Dim conut_B_per As Integer


            If timeZone_A = 0 Then
                count_A_min = label_SetComplex1_time1(3)
                count_A_max = label_SetComplex1_time1(4)
                conut_A_per = label_SetComplex1_time1(5)
            ElseIf timeZone_A = 1 Then
                count_A_min = label_SetComplex1_time2(3)
                count_A_max = label_SetComplex1_time2(4)
                conut_A_per = label_SetComplex1_time2(5)
            Else
                count_A_min = label_SetComplex1_time3(3)
                count_A_max = label_SetComplex1_time3(4)
                conut_A_per = label_SetComplex1_time3(5)
            End If



            If timeZone_B = 0 Then
                count_B_min = label_SetComplex2_time1(3)
                count_B_max = label_SetComplex2_time1(4)
                conut_B_per = label_SetComplex2_time1(5)
            ElseIf timeZone_B = 1 Then
                count_B_min = label_SetComplex2_time2(3)
                count_B_max = label_SetComplex2_time2(4)
                conut_B_per = label_SetComplex2_time2(5)
            Else
                count_B_min = label_SetComplex2_time3(3)
                count_B_max = label_SetComplex2_time3(4)
                conut_B_per = label_SetComplex2_time3(5)
            End If


            guon2_cnt = count_A_min ' [phg] 복합제어 최소 기본대기
            guon3_cnt = count_A_max
            guon2_1_cnt = count_B_min ' 최소시간
            guon3_1_cnt = count_B_max '최대시간
       

            S0ST_BT2 = playBit

            ' textTset11 = playBit

            ilsa1_temp = 0
            ilsa2_1_temp = 0
            ET_da(0) = 0
            ' tms_per = 100
            tms_per1 = conut_A_per
            tms_per2 = conut_B_per

            selfSupply = 1
            S0ST_BT1 = 1

            PageMove(PageView.MainDrive)
            If radio_SetCom(0) = 1 Then
                Page_Event.DataSave(PageView.MainDrive)
            End If
            Main.Timer2.Enabled = True
        Catch exp As Exception
            MsgBox(exp.ToString())

        End Try


    End Sub

End Class

