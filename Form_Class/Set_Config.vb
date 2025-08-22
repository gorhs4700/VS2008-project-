Imports System.IO


Public Class Set_Config
    '메인화면전환
    Dim passward As String = ""


    Dim flag As Boolean = False

    '메인화면전환 클릭
    Private Sub btn_back0_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_back0.Click
        If Main.SmartTimer2.IsStart = True Then Main.SmartTimer2.Stop()
        Main.SmartTimer2.TimeCount = 600
        Main.SmartTimer2.Start()
        Main.Timer2.Enabled = True
        pay_cont = 0
        passwordClickCheck = True
    End Sub


    '기본설정메뉴로 이동 클릭
    Private Sub btn_back1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_back1.Click
        PageMove(PageView.SetMenu)
        If radio_SetCom(0) = 1 Then
            Page_Event.DataSave(PageView.SetMenu)
        End If
    End Sub

    '기본설정메뉴로 이동 클릭
    Private Sub btn_back3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_back3.Click
        PageMove(PageView.SetMenu)
        If radio_SetCom(0) = 1 Then
            Page_Event.DataSave(PageView.SetMenu)
        End If
    End Sub

    '기본설정메뉴로 이동 클릭
    Private Sub btn_back4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_back4.Click
        PageMove(PageView.SetMenu)
        If radio_SetCom(0) = 1 Then
            Page_Event.DataSave(PageView.SetMenu)
        End If
    End Sub

    '기본설정메뉴로 이동 클릭
    Private Sub btn_back5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_back5.Click
        PageMove(PageView.SetMenu)
        EC_Time_Count = 0
        pH_Time_Count = 0
        If radio_SetCom(0) = 1 Then
            Page_Event.DataSave(PageView.SetMenu)
        End If
    End Sub

    '기본설정메뉴로 이동 클릭
    Private Sub btn_back6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_back6.Click
        PageMove(PageView.SetMenu)

    End Sub

    '기본설정메뉴로 이동 클릭
    Private Sub btn_back7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_back7.Click
        Button_State_AllClear()
        PageMove(PageView.SetMenu)

    End Sub


    Private Sub btn_DrivingSetting_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_DrivingSetting.Click
        PageMove(PageView.DriveMenu)
        If radio_SetCom(0) = 1 Then
            Page_Event.DataSave(PageView.DriveMenu)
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


    '기초설정 이동 클릭
    Private Sub btn_base_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_base.Click
        PageMove(PageView.SetBase)
        If radio_SetCom(0) = 1 Then
            Page_Event.DataSave(PageView.SetBase)
        End If
    End Sub

    '밸브설정 이동 클릭
    Private Sub btn_valve_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_valve.Click
        PageMove(PageView.SetValve)
        If radio_SetCom(0) = 1 Then
            Page_Event.DataSave(PageView.SetValve)
        End If
    End Sub

    '경보설정 이동 클릭
    Private Sub btn_alert_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_alert.Click
        PageMove(PageView.SetAlert)
        If radio_SetCom(0) = 1 Then
            Page_Event.DataSave(PageView.SetAlert)
        End If
    End Sub

    '보정설정 이동 클릭
    Private Sub btn_correction_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_correction.Click
        PageMove(PageView.SetSensorCorrection)
        If radio_SetCom(0) = 1 Then
            Page_Event.DataSave(PageView.SetSensorCorrection)
        End If
    End Sub

    '컴퓨터셋팅 이동 클릭
    Private Sub btn_comset_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_comset.Click
        PageMove(PageView.SetCom)
    End Sub

    '장비테스트 이동 클릭
    Private Sub btn_test_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_test.Click
        PageMove(PageView.DeviceTest)
    End Sub

    Private Sub btn_save_base_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_save_base.Click
        If S0ST_BT1 = 0 Then    '공급중
            Set_Config1_Setting.dataSave(Me)
            Such_Grow()
            Init_Setting.Area_Init()
            Mix_CheckBoxReset(Global_value.Set_Control_Mix_Form)
            SetComplex1_Setting.dataSave(Global_value.Set_Control_Mix_Form)
            SetComplex2_Setting.dataSave(Global_value.Set_Control_Mix_Form)
            Set_Time1_Setting.SameSetTime1Area(Global_value.Set_Control_Time_Form)
            Set_Time2_Setting.SameSetTime2Area(Global_value.Set_Control_Time_Form)
            SetEtcLine_Setting.dataSave(Global_value.Set_Drive_Form)
            AreaSet_Setting.dataSave(Global_value.Set_Drive_Form)

            SaveEvent()
            If radio_SetCom(0) = 1 Then
                Set_ConfigEvent.DataSave(Global_value.Set_Config_Form, "#SR")
            End If
            SettingData_Save()
        Else
            SaveErrorEvent()
        End If


    End Sub

    Private Sub btn_save_valve_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_save_valve.Click
        If S0ST_BT1 = 0 Then    '공급중
            Set_Value_Setting.dataSave(Me)

            SaveEvent()
            If radio_SetCom(0) = 1 Then
                Set_Value_Event.DataSave(Global_value.Set_Config_Form, "#SR")
            End If
        Else
            SaveErrorEvent()
        End If

    End Sub

    Private Sub btn_save_alert_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_save_alert.Click


        If S0ST_BT1 = 0 Then    '공급중
            Set_Alert_Setting.dataSave(Me)

            SaveEvent()
            SettingData_Save()
            If radio_SetCom(0) = 1 Then
                Set_Alert_Event.DataSave(Global_value.Set_Config_Form, "#SR")
            End If
        Else
            SaveErrorEvent()
        End If
    End Sub

    Private Sub btn_save_correction_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_save_correction.Click


        If S0ST_BT1 = 0 Then    '공급중
            Set_SensorCorrection_Setting.dataSave(Me)

            SaveEvent()
            If radio_SetCom(0) = 1 Then
                Set_SensorCorrection_Event.DataSave(Global_value.Set_Config_Form, "#SR")
            End If
        Else
            SaveErrorEvent()
        End If

    End Sub

    Private Sub btn_save_comset_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_save_comset.Click


        If S0ST_BT1 = 0 Then    '공급중
            Set_Com_Setting.dataSave(Me)
            SaveEvent()
            If radio_SetCom(0) = 1 Then
                Set_Com_Event.DataSave(Global_value.Set_Config_Form, "#SR")
            End If
        Else
            SaveErrorEvent()
        End If
    End Sub

    Private Sub btn_comSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_comSave.Click
        '     SmartConfigs1.RegistryAllSave()
        SmartX.SmartConfigs.RegistryAllSave()

    End Sub

    Private Sub btn_sound_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_sound.Click
        SmartConfigs1.ControlPanel.SystemVolumeSettings()
    End Sub

    Private Sub btn_date_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_date.Click
        SmartConfigs1.ControlPanel.DateTimeSettings()
    End Sub

    Private Sub btn_calibration_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_calibration.Click
        SmartConfigs1.ControlPanel.TouchCalibration()
    End Sub








    Private Sub ud_Line_1_cnt_OnDecButClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ud_Line_1_cnt.OnDownButtonClick
        LineCount_Setting(ud_Line_1_cnt.Value, False)
    End Sub

    Private Sub ud_Line_1_cnt_OnIncButClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ud_Line_1_cnt.OnUpButtonClick
        LineCount_Setting(ud_Line_1_cnt.Value, True)
    End Sub


    Sub LineCount_Setting(ByVal count As Integer, ByRef isUp As Boolean)


        Dim dLine() As SmartX.SmartRadioButton = {radio_Dline_1, radio_Dline_2, radio_Dline_3, radio_Dline_4}
        Dim eLine() As SmartX.SmartRadioButton = {radio_Eline_1, radio_Eline_2, radio_Eline_3}


        Select Case count
            Case 1

                radioButton_Funtion(radio_Aline_1, True)
                radioButton_Funtion(radio_Bline_1, False)
                radioButton_Funtion(radio_Cline_1, False)
                radioButton_Funtion(radio_Cline_2, False)


                For i As Integer = 0 To dLine.Length - 1
                    radioButton_Funtion(dLine(i), False)
                Next

                For i As Integer = 0 To eLine.Length - 1
                    radioButton_Funtion(eLine(i), False)
                Next
            Case 2


                radioButton_Funtion(radio_Aline_1, True)
                radioButton_Funtion(radio_Bline_1, True)
                radioButton_Funtion(radio_Cline_1, False)
                radioButton_Funtion(radio_Cline_2, False)

                radioButton_Funtion2(radio_Cline_1, radio_Cline_1.Checked)
                radioButton_Funtion2(radio_Cline_2, radio_Cline_2.Checked)

                For i As Integer = 0 To dLine.Length - 1
                    radioButton_Funtion(dLine(i), False)

                Next

                For i As Integer = 0 To eLine.Length - 1
                    radioButton_Funtion(eLine(i), False)

                Next



            Case 3

                radioButton_Funtion(radio_Aline_1, True)
                radioButton_Funtion(radio_Bline_1, True)
                radioButton_Funtion(radio_Cline_1, True)
                radioButton_Funtion(radio_Cline_2, True)

                For i As Integer = 0 To dLine.Length - 1
                    radioButton_Funtion(dLine(i), False)
                    If isUp = False Then
                        radioButton_Funtion2(dLine(i), dLine(i).Checked)
                    End If
                Next

                For i As Integer = 0 To eLine.Length - 1
                    radioButton_Funtion(eLine(i), False)
                    If isUp = False Then
                        radioButton_Funtion2(eLine(i), eLine(i).Checked)
                    End If

                Next

                If isUp = True Then
                    radio_Cline_2.Checked = True
                End If


            Case 4

                radioButton_Funtion(radio_Aline_1, True)
                radioButton_Funtion(radio_Bline_1, True)
                radioButton_Funtion(radio_Cline_1, True)
                radioButton_Funtion(radio_Cline_2, True)



                For i As Integer = 0 To dLine.Length - 1
                    radioButton_Funtion(dLine(i), True)
                Next


                For i As Integer = 0 To eLine.Length - 1
                    radioButton_Funtion(eLine(i), False)
                    If isUp = False Then
                        radioButton_Funtion2(eLine(i), eLine(i).Checked)
                    End If
                Next

                If isUp = True Then
                    dLine(3).Checked = True
                End If

            Case 5

                radioButton_Funtion(radio_Aline_1, True)
                radioButton_Funtion(radio_Bline_1, True)
                radioButton_Funtion(radio_Cline_1, True)
                radioButton_Funtion(radio_Cline_2, True)

                For i As Integer = 0 To dLine.Length - 1
                    radioButton_Funtion(dLine(i), True)
                Next

                For i As Integer = 0 To eLine.Length - 1
                    radioButton_Funtion(eLine(i), True)
                Next

                If isUp = True Then
                    eLine(2).Checked = True
                End If


            Case Else
                Return
        End Select


    End Sub






    Sub radioButton_Funtion(ByVal radio As SmartX.SmartRadioButton, ByVal isCheck As Boolean)

        If isCheck = True Then
            radio.RadioBackColor = Color.White
            radio.Enabled = True
        Else
            radio.RadioBackColor = Color.Gray
            radio.Enabled = False

        End If

    End Sub

    Sub radioButton_Funtion2(ByVal radio As SmartX.SmartRadioButton, ByVal isCheck As Boolean)

        If isCheck = True Then
            radio.Checked = False
        End If

    End Sub




    Private Sub ud_Area2_1_cnt_OnIncButClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ud_Area2_1_cnt.OnUpButtonClick

        ud_Area2_1_cnt.Value += AreaCountSum()
    End Sub



    Private Sub ud_Area2_2_cnt_OnIncButClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ud_Area2_2_cnt.OnUpButtonClick

        ud_Area2_2_cnt.Value += AreaCountSum()
    End Sub



    Function AreaCountSum()
        Dim value As Integer = ud_Area2_1_cnt.Value + ud_Area2_2_cnt.Value

        If value < 13 Then
            Return 0
        End If

        Return -1
    End Function


    Private Sub ud_Area2_1_cnt_OnDecButClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ud_Area2_1_cnt.OnDownButtonClick
        'If ud_Area2_1_cnt.Value > 0 Then
        '    ud_Area2_1_cnt.Value -= 1
        'End If

    End Sub

    Private Sub ud_Area2_2_cnt_OnDecButClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ud_Area2_2_cnt.OnDownButtonClick
        'If ud_Area2_2_cnt.Value > 0 Then
        '    ud_Area2_2_cnt.Value -= 1
        'End If
    End Sub







    '패스워드 키보드 입력
    Private Sub btn_num1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_num1.Click
        '  PassWardSetting("1")

        showForm = ShowMenu.password

        Dim form As PassWord = New PassWord

        passwordForm = form

        passwordForm.text_newPassword.Text = ""
        passwordForm.text_nowPassword.Text = ""
        passwordForm.network_keybord.Visible = True
        passwordForm.ShowDialog()
        passwordForm.text_nowPassword.Focus()



    End Sub

    Private Sub btn_num2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        PassWardSetting("2")
    End Sub

    Private Sub btn_num3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        PassWardSetting("3")
    End Sub

    Private Sub btn_num4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        PassWardSetting("4")
    End Sub

    Private Sub btn_num5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        PassWardSetting("5")
    End Sub

    Private Sub btn_point_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        PassWardSetting(".")
    End Sub

    Private Sub btn_backspace_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        If passward.Length > 0 Then
            MsgBox(passward)
            passward = Mid(passward, 1, passward.Length - 1)

            tb_password.Text = passward
        End If

        Return
    End Sub

    Private Sub btn_num6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        PassWardSetting("6")
    End Sub

    Private Sub btn_num7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        PassWardSetting("7")
    End Sub

    Private Sub btn_num8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        PassWardSetting("8")
    End Sub

    Private Sub btn_num9_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        PassWardSetting("9")
    End Sub

    Private Sub btn_num0_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        PassWardSetting("0")
    End Sub

    Private Sub btn_enter_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub


    Sub PassWardSetting(ByRef inputValue As String)
        If passward.Length < 4 Then
            passward += inputValue
            tb_password.Text = passward
            tb_password.SelectionStart = passward.Length + 1

        End If



    End Sub




    Private Sub btn_alam_Clear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_alam_Clear.Click
        radio_pHWarning_N.Checked = True
        radio_ECWarning_N.Checked = True
        radio_LowWaterWarning_N.Checked = True
        radio_FluxWarning_N.Checked = True
        radio_ReStart_N.Checked = True
        radio_phValue_distinction_N.Checked = True

        CommonFuntion.UpDownButtonChange(ud_ph_high, Color.Gray, False)
        CommonFuntion.UpDownButtonChange(ud_ph_low, Color.Gray, False)
        cb_Stop_ph.Enabled = False
        cb_Stop_ph.CheckBoxBackColor = Color.Gray

        cb_alam_ph.Enabled = False
        cb_alam_ph.CheckBoxBackColor = Color.Gray


        'CommonFuntion.CheckBoxChange(cb_Stop_ph, Color.Gray, False)
        'CommonFuntion.CheckBoxChange(cb_alam_ph, Color.Gray, False)

        CommonFuntion.UpDownButtonChange(ud_ec_high, Color.Gray, False)
        CommonFuntion.UpDownButtonChange(ud_ec_low, Color.Gray, False)

        cb_Stop_ec.Enabled = False
        cb_Stop_ec.CheckBoxBackColor = Color.Gray

        cb_alam_ec.Enabled = False
        cb_alam_ec.CheckBoxBackColor = Color.Gray

        '   CommonFuntion.CheckBoxChange(cb_Stop_ec, Color.Gray, False)
        ' CommonFuntion.CheckBoxChange(cb_alam_ec, Color.Gray, False)


        cb_Stop_lowWater.Enabled = False
        cb_Stop_lowWater.CheckBoxBackColor = Color.Gray

        cb_alam_lowWater.Enabled = False
        cb_alam_lowWater.CheckBoxBackColor = Color.Gray

        ' CommonFuntion.CheckBoxChange(cb_Stop_lowWater, Color.Gray, False)
        ' CommonFuntion.CheckBoxChange(cb_alam_lowWater, Color.Gray, False)

        CommonFuntion.UpDownButtonChange(ud_discharge_high, Color.Gray, False)
        CommonFuntion.UpDownButtonChange(ud_discharge_low, Color.Gray, False)

        cb_Stop_FluxWarning.Enabled = False
        cb_Stop_FluxWarning.CheckBoxBackColor = Color.Gray

        cb_alam_FluxWarning.Enabled = False
        cb_alam_FluxWarning.CheckBoxBackColor = Color.Gray

        '  CommonFuntion.CheckBoxChange(cb_Stop_discharge, Color.Gray, False)
        ' CommonFuntion.CheckBoxChange(cb_alam_discharge, Color.Gray, False)

        CommonFuntion.UpDownButtonChange(ud_Restart_Time, Color.Gray, False)
        CommonFuntion.UpDownButtonChange(ud_Restart_Count, Color.Gray, False)

        CommonFuntion.UpDownButtonChange(ud_phValue_distinction, Color.Gray, False)
        CommonFuntion.CheckBoxChange(cb_Stop_phValue_distinction, Color.Gray, False)
        CommonFuntion.CheckBoxChange(cb_alam_phValue_distinction, Color.Gray, False)

        isAlamClearCheck = True

    End Sub


    Private Sub btn_alam_Use_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_alam_Use.Click
        radio_pHWarning_Y.Checked = True
        radio_ECWarning_Y.Checked = True
        radio_LowWaterWarning_Y.Checked = True
        radio_FluxWarning_Y.Checked = True
        radio_ReStart_Y.Checked = True


        CommonFuntion.UpDownButtonChange(ud_ph_high, Color.Gold, True)
        CommonFuntion.UpDownButtonChange(ud_ph_low, Color.Gold, True)

        cb_Stop_ph.Enabled = True
        cb_Stop_ph.CheckBoxBackColor = Color.White

        cb_alam_ph.Enabled = True
        cb_alam_ph.CheckBoxBackColor = Color.White

        ' CommonFuntion.CheckBoxChange(cb_Stop_ph, Color.White, True)
        '  CommonFuntion.CheckBoxChange(cb_alam_ph, Color.White, True)

        CommonFuntion.UpDownButtonChange(ud_ec_high, Color.Gold, True)
        CommonFuntion.UpDownButtonChange(ud_ec_low, Color.Gold, True)

        cb_Stop_ec.Enabled = True
        cb_Stop_ec.CheckBoxBackColor = Color.White

        cb_alam_ec.Enabled = True
        cb_alam_ec.CheckBoxBackColor = Color.White

        '  CommonFuntion.CheckBoxChange(cb_Stop_ec, Color.White, True)
        'CommonFuntion.CheckBoxChange(cb_alam_ec, Color.White, True)

        cb_Stop_lowWater.Enabled = True
        cb_Stop_lowWater.CheckBoxBackColor = Color.White

        cb_alam_lowWater.Enabled = True
        cb_alam_lowWater.CheckBoxBackColor = Color.White

        '  CommonFuntion.CheckBoxChange(cb_Stop_lowWater, Color.White, True)
        '  CommonFuntion.CheckBoxChange(cb_alam_lowWater, Color.White, True)

        CommonFuntion.UpDownButtonChange(ud_discharge_high, Color.Gold, True)
        CommonFuntion.UpDownButtonChange(ud_discharge_low, Color.Gold, True)

        If MODULE1.radio_SetBase(5) = 0 Then
            cb_Stop_FluxWarning.Enabled = True
            cb_Stop_FluxWarning.CheckBoxBackColor = Color.White

            cb_alam_FluxWarning.Enabled = True
            cb_alam_FluxWarning.CheckBoxBackColor = Color.White
        End If


        '    CommonFuntion.CheckBoxChange(cb_Stop_discharge, Color.White, True)
        ' CommonFuntion.CheckBoxChange(cb_alam_discharge, Color.White, True)

        CommonFuntion.UpDownButtonChange(ud_Restart_Time, Color.Gold, True)
        CommonFuntion.UpDownButtonChange(ud_Restart_Count, Color.Gold, True)

        If MODULE1.radio_SetBase(11) = 0 Then
            radio_phValue_distinction_Y.Checked = True
            CommonFuntion.UpDownButtonChange(ud_phValue_distinction, Color.Gold, True)

            cb_Stop_phValue_distinction.Enabled = True
            cb_Stop_phValue_distinction.CheckBoxBackColor = Color.White

            cb_alam_phValue_distinction.Enabled = True
            cb_alam_phValue_distinction.CheckBoxBackColor = Color.White

        End If


        isAlamClearCheck = False
        'CommonFuntion.CheckBoxChange(cb_Stop_phValue_distinction, Color.White, True)
        'CommonFuntion.CheckBoxChange(cb_alam_phValue_distinction, Color.White, True)
    End Sub


    ' ph이상공급 경보
#Region "경보설정"
    Private Sub radio_pHWarning_Y_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles radio_pHWarning_Y.Click

        CommonFuntion.UpDownButtonChange(ud_ph_high, Color.Gold, True)
        CommonFuntion.UpDownButtonChange(ud_ph_low, Color.Gold, True)
        cb_Stop_ph.Enabled = True
        cb_Stop_ph.CheckBoxBackColor = Color.White

        cb_alam_ph.Enabled = True
        cb_alam_ph.CheckBoxBackColor = Color.White

        isAllAramCheck(False)
        'CommonFuntion.CheckBoxChange(cb_Stop_ph, Color.White, True)
        'CommonFuntion.CheckBoxChange(cb_alam_ph, Color.White, True)
    End Sub

    Private Sub radio_pHWarning_N_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles radio_pHWarning_N.Click
        CommonFuntion.UpDownButtonChange(ud_ph_high, Color.Gray, False)
        CommonFuntion.UpDownButtonChange(ud_ph_low, Color.Gray, False)

        cb_Stop_ph.Enabled = False
        cb_Stop_ph.CheckBoxBackColor = Color.Gray

        cb_alam_ph.Enabled = False
        cb_alam_ph.CheckBoxBackColor = Color.Gray
        isAllAramCheck(True)
        ' CommonFuntion.CheckBoxChange(cb_Stop_ph, Color.Gray, False)
        ' CommonFuntion.CheckBoxChange(cb_alam_ph, Color.Gray, False)
    End Sub

    Private Sub radio_ECWarning_Y_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles radio_ECWarning_Y.Click
        CommonFuntion.UpDownButtonChange(ud_ec_high, Color.Gold, True)
        CommonFuntion.UpDownButtonChange(ud_ec_low, Color.Gold, True)

        cb_Stop_ec.Enabled = True
        cb_Stop_ec.CheckBoxBackColor = Color.White
        cb_alam_ec.Enabled = True
        cb_alam_ec.CheckBoxBackColor = Color.White
        isAllAramCheck(False)
        'CommonFuntion.CheckBoxChange(cb_Stop_ec, Color.White, True)
        'CommonFuntion.CheckBoxChange(cb_alam_ec, Color.White, True)
    End Sub

    Private Sub radio_ECWarning_N_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles radio_ECWarning_N.Click
        CommonFuntion.UpDownButtonChange(ud_ec_high, Color.Gray, False)
        CommonFuntion.UpDownButtonChange(ud_ec_low, Color.Gray, False)

        cb_Stop_ec.Enabled = False
        cb_Stop_ec.CheckBoxBackColor = Color.Gray
        cb_alam_ec.Enabled = False
        cb_alam_ec.CheckBoxBackColor = Color.Gray
        isAllAramCheck(True)
        '  CommonFuntion.CheckBoxChange(cb_Stop_ec, Color.Gray, False)
        '  CommonFuntion.CheckBoxChange(cb_alam_ec, Color.Gray, False)
    End Sub

    Private Sub radio_LowWaterWarning_Y_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles radio_LowWaterWarning_Y.Click
        'CommonFuntion.CheckBoxChange(cb_Stop_lowWater, Color.White, True)
        'CommonFuntion.CheckBoxChange(cb_alam_lowWater, Color.White, True)


        cb_Stop_lowWater.Enabled = True
        cb_Stop_lowWater.CheckBoxBackColor = Color.White
        cb_alam_lowWater.Enabled = True
        cb_alam_lowWater.CheckBoxBackColor = Color.White
        isAllAramCheck(False)

    End Sub

    Private Sub radio_LowWaterWarning_N_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles radio_LowWaterWarning_N.Click
        '   CommonFuntion.CheckBoxChange(cb_Stop_lowWater, Color.Gray, False)
        '   CommonFuntion.CheckBoxChange(cb_alam_lowWater, Color.Gray, False)

        cb_Stop_lowWater.Enabled = False
        cb_Stop_lowWater.CheckBoxBackColor = Color.Gray
        cb_alam_lowWater.Enabled = False
        cb_alam_lowWater.CheckBoxBackColor = Color.Gray
        isAllAramCheck(True)
    End Sub

    Private Sub radio_FluxWarning_Y_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles radio_FluxWarning_Y.Click
        CommonFuntion.UpDownButtonChange(ud_discharge_high, Color.Gold, True)
        CommonFuntion.UpDownButtonChange(ud_discharge_low, Color.Gold, True)


        cb_Stop_FluxWarning.Enabled = True
        cb_Stop_FluxWarning.CheckBoxBackColor = Color.White
        cb_alam_FluxWarning.Enabled = True
        cb_alam_FluxWarning.CheckBoxBackColor = Color.White
        isAllAramCheck(False)
        'CommonFuntion.CheckBoxChange(cb_Stop_discharge, Color.White, True)
        ' CommonFuntion.CheckBoxChange(cb_alam_discharge, Color.White, True)
    End Sub

    Private Sub radio_FluxWarning_N_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles radio_FluxWarning_N.Click
        CommonFuntion.UpDownButtonChange(ud_discharge_high, Color.Gray, False)
        CommonFuntion.UpDownButtonChange(ud_discharge_low, Color.Gray, False)

        cb_Stop_FluxWarning.Enabled = False
        cb_Stop_FluxWarning.CheckBoxBackColor = Color.Gray
        cb_alam_FluxWarning.Enabled = False
        cb_alam_FluxWarning.CheckBoxBackColor = Color.Gray
        isAllAramCheck(True)
        'CommonFuntion.CheckBoxChange(cb_Stop_discharge, Color.Gray, False)
        ' CommonFuntion.CheckBoxChange(cb_alam_discharge, Color.Gray, False)
    End Sub

    Private Sub radio_ReStart_Y_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles radio_ReStart_Y.Click
        CommonFuntion.UpDownButtonChange(ud_Restart_Time, Color.Gold, True)
        CommonFuntion.UpDownButtonChange(ud_Restart_Count, Color.Gold, True)
        isAllAramCheck(False)
    End Sub

    Private Sub radio_ReStart_N_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles radio_ReStart_N.Click
        CommonFuntion.UpDownButtonChange(ud_Restart_Time, Color.Gray, False)
        CommonFuntion.UpDownButtonChange(ud_Restart_Count, Color.Gray, False)
        isAllAramCheck(True)
    End Sub











#End Region
    Private Sub SmartLabel1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_SettingInfomation.Click
        PageMove(PageView.DeviceSettingInfo)
    End Sub

    Private Sub TotalWaterAmount_Reset_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)     ' 임시 삭제
        Dim msg, Style, Title, Response

        Try
            If S0ST_BT1 = 0 Then    '수동1회관수시작
                Title = "관수총량 초기화"
                msg = "관수총량을 초기화합니다. 초기화하시겠습니까?"   ' 기본 메시지.
                Style = vbYesNo + vbQuestion + vbDefaultButton2   ' Define buttons.
                Response = MsgBox(msg, Style, Title) ', Help, Ctxt)
                If Not (Response = vbYes) Then Exit Sub

                MessageBox.Show("초기화 완료 !!")
            Else
                Title = "작동중"
                msg = "공급중에는 초기화 할 수 없습니다"   ' 기본 메시지.
                Style = vbYesNo + vbDefaultButton2   ' Define buttons.
                Response = MsgBox(msg, Style, Title) ', Help, Ctxt)

                If Not (Response = vbYes) Then Exit Sub
            End If
        Catch exp As Exception
        End Try
    End Sub

    'Private Sub TodayWaterAmount_Reset_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TodayWaterAmount_Reset.Click



    '    Try
    '        If S0ST_BT1 = 0 Then    '공급중
    '            selectMsgBox = MsgBoxMenu.WatherSupplyTotal
    '            showForm = ShowMenu.msg
    '            Dim form As Msg = New Msg
    '            msgForm = form
    '            msgForm.ShowDialog()

    '        Else
    '            selectMsgBox = MsgBoxMenu.SupplyError
    '            showForm = ShowMenu.msg
    '            Dim form As Msg = New Msg
    '            msgForm = form
    '            msgForm.ShowDialog()

    '        End If
    '    Catch exp As Exception
    '    End Try
    'End Sub

    'Private Sub TodaySupplyCount_Reset_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TodaySupplyCount_Reset.Click
    '    Try
    '        If S0ST_BT1 = 0 Then    '공급중
    '            selectMsgBox = MsgBoxMenu.TodaySupplyCount
    '            showForm = ShowMenu.msg
    '            Dim form As Msg = New Msg
    '            msgForm = form
    '            msgForm.ShowDialog()

    '        Else
    '            selectMsgBox = MsgBoxMenu.SupplyError
    '            showForm = ShowMenu.msg
    '            Dim form As Msg = New Msg
    '            msgForm = form
    '            msgForm.ShowDialog()

    '        End If
    '    Catch exp As Exception
    '    End Try

    '    '  MsgBox("오늘공급 횟수 초기화 초기화")
    'End Sub



    Private Sub cb_agitator_User_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_agitator_User.Click
        If cb_agitator_User.Checked = True Then
            CommonFuntion.UpDownButtonChange(ud_agitator_StartTime, Color.Gray, False)
            CommonFuntion.UpDownButtonChange(ud_agitator_EndTime, Color.Gray, False)
            CommonFuntion.UpDownButtonChange(ud_agitator_PlayTime, Color.Gray, False)
            CommonFuntion.UpDownButtonChange(ud_agitator_StopTime, Color.Gray, False)
        ElseIf cb_agitator_User.Checked = False Then
            CommonFuntion.UpDownButtonChange(ud_agitator_StartTime, Color.Gold, True)
            CommonFuntion.UpDownButtonChange(ud_agitator_EndTime, Color.Gold, True)
            CommonFuntion.UpDownButtonChange(ud_agitator_PlayTime, Color.Gold, True)
            CommonFuntion.UpDownButtonChange(ud_agitator_StopTime, Color.Gold, True)
        End If
    End Sub


    Private Sub ud_ec_correctionV_OnDecButMouseUp(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ud_ec_correctionV.OnDownButtonClick, ud_ec_correctionV.OnUpButtonClick
        MODULE1.ud_SensorCorrenction(0) = ud_ec_correctionV.Value
        'label_ec_correction.Text = Format(Val(psd_ec + ud_ec_correctionV.fValue), "#0.0") ' + ud_ec_correctionV.fValue).ToString
    End Sub



    Private Sub ud_ph_correctionV_OnDecButClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ud_ph_correctionV.OnUpButtonClick, ud_ph_correctionV.OnDownButtonClick
        MODULE1.ud_SensorCorrenction(2) = ud_ph_correctionV.Value
        'label_ph_correction.Text = Format(Val(psd_ph + ud_ph_correctionV.fValue), "#0.0") ' + ud_ph_correctionV.fValue).ToString
    End Sub

    Private Sub ud_monitorPh_correctionV_OnDecButClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ud_monitorPh_correctionV.OnDownButtonClick, ud_monitorPh_correctionV.OnUpButtonClick
        MODULE1.ud_SensorCorrenction(3) = ud_monitorPh_correctionV.Value
        'label_monitorPh_correction.Text = (Convert.ToDouble(label_monitorPh.Text) + ud_monitorPh_correctionV.fValue).ToString
    End Sub

    Private Sub ud_solar_correctionV_OnDecButClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ud_solar_correctionV.OnDownButtonClick, ud_solar_correctionV.OnUpButtonClick
        label_solar_correction.Text = Format(temp_a(1) + (temp_a(1) * (ud_solar_correctionV.Value * 0.01)), "#0").ToString
    End Sub

    Private Sub ud_mTemp_correctionV_OnDecButClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ud_mTemp_correctionV.OnDownButtonClick, ud_mTemp_correctionV.OnUpButtonClick
        label_mTemp_correction.Text = (Convert.ToDouble(label_mTemp.Text) + ud_mTemp_correctionV.Value).ToString
    End Sub

    Private Sub ud_rTemp_correctionV_OnDecButClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ud_rTemp_correctionV_A.OnDownButtonClick, ud_rTemp_correctionV_A.OnUpButtonClick
        label_rTemp_correction_A.Text = (Convert.ToDouble(label_rTemp_A.Text) + ud_rTemp_correctionV_A.Value).ToString
    End Sub

    Private Sub ud_rHumidity_correctionV_OnDecButClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ud_rHumidity_correctionV_A.OnDownButtonClick, ud_rHumidity_correctionV_A.OnUpButtonClick
        label_rHumidity_correction_A.Text = (Convert.ToDouble(label_rHumidity_A.Text) + ud_rHumidity_correctionV_A.Value).ToString
    End Sub

    Private Sub ud_CO2_correctionV_OnDecButClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ud_CO2_correctionV_A.OnDownButtonClick, ud_CO2_correctionV_A.OnUpButtonClick
        label_CO2_correction_A.Text = Format(Convert.ToInt32(label_CO2_A.Text) + ((Convert.ToInt32(label_CO2_A.Text) * ud_CO2_correctionV_A.Value * 0.01)), "#0").ToString
    End Sub

    Private Sub radio_phValue_distinction_Y_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles radio_phValue_distinction_Y.Click
        ud_phValue_distinction.Enabled = True
        cb_Stop_phValue_distinction.Enabled = True
        cb_alam_phValue_distinction.Enabled = True

        ud_phValue_distinction.TextColor = Color.Gold
        cb_Stop_phValue_distinction.CheckBoxBackColor = Color.White
        cb_alam_phValue_distinction.CheckBoxBackColor = Color.White
        isAllAramCheck(False)
    End Sub

    Private Sub radio_phValue_distinction_N_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles radio_phValue_distinction_N.Click
        ud_phValue_distinction.TextColor = Color.Gray
        cb_Stop_phValue_distinction.CheckBoxBackColor = Color.Gray
        cb_alam_phValue_distinction.CheckBoxBackColor = Color.Gray
        isAllAramCheck(True)
    End Sub




    ' 작동테스트

    Private Sub btn_test1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_test1.Click  ' 원수펌프
        Button_State_Clear1(0)
    End Sub

    Private Sub btn_test2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_test2.Click   '순환모터
        Button_State_Clear1(1)
    End Sub


    Private Sub btn_test3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_test3.Click  '공급펌프
        Button_State_Clear1(2)
    End Sub



    Private Sub btn_test4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_test4.Click  ' 교반기
        Button_State_Clear1(3)
    End Sub

    Private Sub btn_test5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_test5.Click  ' 경보출력
        Button_State_Clear1(4)
    End Sub

    Private Sub btn_test6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_test6.Click    ' 양액밸브 a
        Button_State_Clear1(5)
    End Sub

    Private Sub btn_test7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_test7.Click    '양액밸브 b
        Button_State_Clear1(6)
    End Sub

    Private Sub btn_test8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_test8.Click   ' 양액밸브 c
        Button_State_Clear1(7)
    End Sub

    Private Sub btn_test9_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_test9.Click   '양액밸브 d
        Button_State_Clear1(8)
    End Sub

    Private Sub btn_test10_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_test10.Click    '양액밸브 e
        Button_State_Clear1(9)
    End Sub



    Private Sub btn_test14_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_test14.Click '구역밸브 1
        Button_State_Clear2(0)
    End Sub

    Private Sub btn_test15_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_test15.Click '구역밸브 2
        Button_State_Clear2(1)
    End Sub

    Private Sub btn_test16_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_test16.Click '구역밸브 3
        Button_State_Clear2(2)
    End Sub

    Private Sub btn_test17_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_test17.Click '구역밸브 4
        Button_State_Clear2(3)
    End Sub

    Private Sub btn_test18_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_test18.Click '구역밸브 5
        Button_State_Clear2(4)
    End Sub

    Private Sub btn_test19_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_test19.Click '구역밸브 6
        Button_State_Clear2(5)
    End Sub

    Private Sub btn_test20_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_test20.Click '구역밸브 7
        Button_State_Clear2(6)
    End Sub

    Private Sub btn_test21_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_test21.Click '구역밸브 8
        Button_State_Clear2(7)
    End Sub

    Private Sub btn_test22_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_test22.Click '구역밸브 9
        Button_State_Clear2(8)
    End Sub


    Private Sub btn_test23_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_test23.Click ' 구역밸브 10
        Button_State_Clear2(9)
    End Sub

    Private Sub btn_test24_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_test24.Click ' 구역밸브 11
        Button_State_Clear2(10)
    End Sub

    Private Sub btn_test25_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_test25.Click ' 구역밸브 12
        Button_State_Clear2(11)
    End Sub

    Private Sub radio_Eline_1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles radio_Eline_1.Click, radio_Dline_1.Click
        radio_Dline_1.Checked = True
        radio_Eline_1.Checked = True

    End Sub

    Private Sub radio_Dline_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles radio_Dline_2.Click, radio_Dline_3.Click, radio_Dline_4.Click
        If radio_Eline_1.Checked = True Then
            radio_Eline_3.Checked = True
        End If


    End Sub

    Private Sub radio_Eline_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles radio_Eline_2.Click, radio_Eline_3.Click
        If radio_Dline_1.Checked = True Then
            radio_Dline_4.Checked = True
        End If

    End Sub


    Private Sub cb_AreaControl_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_AreaControl.Click

        'ud_Area2_1_cnt.Value = ud_Area1_1_cnt.Value
        ud_Area2_2_cnt.Value = 0


        If cb_AreaControl.Checked = False Then
            ud_Area2_2_cnt.Enabled = False
            ud_Area2_2_cnt.TextColor = Color.Gray
        Else
            ud_Area2_2_cnt.Enabled = True
            ud_Area2_2_cnt.TextColor = Color.Gold
        End If

    End Sub

    Public Sub Senser_SensorCorrection_Setting()
        Try
            label_ec.Text = Format(Val(psd_ec_o), "#0.0")  ' ec 센서 보정
            label_ec_correction.Text = Format(Val(temp_c(3)), "#0.0") 'Format(Val(psd_ec), "#0.0") ' + ud_ec_correctionV.fValue).ToString

            'label_exec.Text = Format(Val(out_ec), "#0.00")                             'ex-ec 센서보정
            'label_exec_correction.Text = (Convert.ToDouble(label_exec.Text) + ud_exec_correctionV.fValue).ToString

            label_ph.Text = Format(Val(psd_ph_o), "#0.0")    '1번 ph 센서 보정
            label_ph_correction.Text = Format(Val(temp_c(4)), "#0.0") 'Format(Val(psd_ph), "#0.0") ' + ud_ph_correctionV.fValue).ToString


            If radio_SetBase(11) = 0 Then    'ph모니터 센서 있을때.
                ud_monitorPh_correctionV.Enabled = True
                label_monitorPh.Text = Format(temp_a(5), "#0.0")                         '2번 ph센서 보정
                label_monitorPh_correction.Text = (Convert.ToDouble(label_monitorPh.Text) + ud_monitorPh_correctionV.Value).ToString
            Else
                label_monitorPh.Text = "---"                         '2번 ph센서 보정
                label_monitorPh_correction.Text = "---"
                ud_monitorPh_correctionV.Value = 0
                ud_monitorPh_correctionV.Enabled = False
            End If

            If radio_SetBase(7) = 0 Then    '일사센서 유무
                ud_solar_correctionV.Enabled = True
                label_solar.Text = Format(Val(temp_a(1)), "#0")  '일사량 센서 보정
                label_solar_correction.Text = Format(temp_a(1) + (temp_a(1) * (ud_solar_correctionV.Value * 0.01)), "#0").ToString
            Else
                label_solar.Text = "---"
                label_solar_correction.Text = "---"
                ud_solar_correctionV.Value = 0
                ud_solar_correctionV.Enabled = False
            End If

            If cb_SetBase(2) = True Then   ' 배지수분. 온도 센서 유무

                If radio_SetBase(12) = 0 Then
                    If Val(temp_c(0)) > -19 And cb_SetBase(2) = True And ex_rxd_bit_A(3) = 0 And ex_rxd_bit_A(0) = 0 Then
                        ud_mTemp_correctionV.Enabled = True

                        label_mTemp.Text = Format(Val(temp_a(0)), "#0.0") ' 배지온도 센서 보정
                        label_mTemp_correction.Text = (Convert.ToDouble(label_mTemp.Text) + ud_mTemp_correctionV.Value).ToString
                    Else
                        ud_mTemp_correctionV.Enabled = False

                        label_mTemp.Text = "---"
                        label_mTemp_correction.Text = "---"

                        ud_mTemp_correctionV.Value = 0
                    End If
                    
                Else
                    If Val(temp_c(0)) > -19 And cb_SetBase(2) = True And ex_rxd_bit_A(3) = 0 And ex_rxd_bit_A(3) = 0 Then        '배지온도노드 
                        ud_mTemp_correctionV.Enabled = True

                        label_mTemp.Text = Format(Val(temp_a(0)), "#0.0") ' 배지온도 센서 보정
                        label_mTemp_correction.Text = (Convert.ToDouble(label_mTemp.Text) + ud_mTemp_correctionV.Value).ToString
                    Else
                        ud_mTemp_correctionV.Enabled = False

                        label_mTemp.Text = "---"
                        label_mTemp_correction.Text = "---"

                        ud_mTemp_correctionV.Value = 0
                    End If
                End If



            Else
                ud_mTemp_correctionV.Enabled = False

                label_mTemp.Text = "---"
                label_mTemp_correction.Text = "---"

                ud_mTemp_correctionV.Value = 0

            End If





            '/////////////////////////////////////////////////////////////////////////////  환경센서 유무

            If cb_SetBase(0) = True And ex_rxd_bit_A(1) = 0 Then '실내환경센서 유무
                ud_rTemp_correctionV_A.Enabled = True
                ud_rHumidity_correctionV_A.Enabled = True
                ud_CO2_correctionV_A.Enabled = True
                label_rTemp_A.Text = ZB_temp1_A(1)                 '실내온도 센서 보정
                label_rTemp_correction_A.Text = ZB_temp1_A(1) + ud_rTemp_correctionV_A.Value

                label_rHumidity_A.Text = ZB_temp1_A(0)                 '실내 습도 센서 보정
                label_rHumidity_correction_A.Text = ZB_temp1_A(0) + ud_rHumidity_correctionV_A.Value

                label_CO2_A.Text = Format(ZB_temp1_A(2), "#0").ToString                           'co2 센서보정
                label_CO2_correction_A.Text = Format(ZB_temp1_A(2) + ((ZB_temp1_A(2) * ud_CO2_correctionV_A.Value * 0.01)), "#0").ToString
            Else



                label_rTemp_A.Text = "---"                          '실내온도 센서 보정
                label_rTemp_correction_A.Text = "---"

                label_rHumidity_A.Text = "---"
                label_rHumidity_correction_A.Text = "---"

                label_CO2_A.Text = "---"
                label_CO2_correction_A.Text = "---"

                ud_rTemp_correctionV_A.Enabled = False
                ud_rHumidity_correctionV_A.Enabled = False
                ud_CO2_correctionV_A.Enabled = False

                ud_rTemp_correctionV_A.Value = 0
                ud_rHumidity_correctionV_A.Value = 0
                ud_CO2_correctionV_A.Value = 0

            End If




            'If cb_SetBase_B(0) = True Then
            '    ud_rTemp_correctionV_B.Enabled = True
            '    ud_rHumidity_correctionV_B.Enabled = True
            '    ud_CO2_correctionV_B.Enabled = True
            '    label_rTemp_B.Text = ZB_temp1_A(1)                 '실내온도 센서 보정
            '    label_rTemp_correction_B.Text = ZB_temp1_B(1) - ud_rTemp_correctionV_B.fValue

            '    label_rHumidity_B.Text = ZB_temp1_B(0)                 '실내 습도 센서 보정
            '    label_rHumidity_correction_B.Text = Convert.ToInt32(ZB_temp1_B(0)) - ud_rHumidity_correctionV_B.Value

            '    label_CO2_B.Text = Format(ZB_temp1_B(3), "#0").ToString                           'co2 센서보정
            '    label_CO2_correction_B.Text = Format(ZB_temp1_B(3) + ((ZB_temp1_B(3) * ud_CO2_correctionV_B.Value * 0.01)), "#0").ToString
            'Else



            '    label_rTemp_B.Text = "---"                          '실내온도 센서 보정
            '    label_rTemp_correction_B.Text = "---"

            '    label_rHumidity_B.Text = "---"
            '    label_rHumidity_correction_B.Text = "---"

            '    label_CO2_B.Text = "---"
            '    label_CO2_correction_B.Text = "---"

            '    ud_rTemp_correctionV_B.Enabled = False
            '    ud_rHumidity_correctionV_B.Enabled = False
            '    ud_CO2_correctionV_B.Enabled = False

            '    ud_rTemp_correctionV_B.fValue = 0
            '    ud_rHumidity_correctionV_B.Value = 0
            '    ud_CO2_correctionV_B.Value = 0
            'End If
            '////////////////////////////////////////////////////////////////////
        Catch exp As Exception

            exp.ToString()
        End Try

    End Sub


    Private Sub btn_networkSetting_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_networkSetting.Click
        form_IpSetting.Visible = True
        network_keybord.Visible = True
        network_keybord.Location = New Point(255, 90)
    End Sub

    Private Sub TextBox1_GotFocus(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_deviceIp.GotFocus
        network_keybord.TargetInputObject = label_deviceIp
        network_keybord.Visible = True
        network_keybord.Location = New Point(255, 90)
    End Sub

    Private Sub TextBox2_GotFocus(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_deviceSerialNumber.GotFocus
        network_keybord.TargetInputObject = label_deviceSerialNumber
        network_keybord.Visible = True
        network_keybord.Location = New Point(255, 90)
    End Sub

    Private Sub TextBox3_GotFocus(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_devicePort.GotFocus
        network_keybord.TargetInputObject = label_devicePort
        network_keybord.Visible = True
        network_keybord.Location = New Point(255, 90)
    End Sub

    Private Sub Label_networkInit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_networkInit.Click

        label_deviceIp.Text = "192.168.0.20"
        label_deviceSerialNumber.Text = "99998"
        label_devicePort.Text = "9000"
        label_deviceGateWay.Text = "192.168.0.1"
        txt_etcip.Text = "192.168.0.2"
        txt_etcport.Text = "9000"
        'label_deviceGateWay.Text = "192.168.0.2"
    End Sub

    Private Sub label_networkClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_networkClose.Click
        form_IpSetting.Visible = False
        network_keybord.Visible = False
    End Sub




    Private Sub label_deviceGateWay_GotFocus(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_deviceServer.GotFocus
        network_keybord.TargetInputObject = label_deviceServer
        network_keybord.Visible = True
        network_keybord.Location = New Point(255, 90)
    End Sub

    Private Sub btn_ViewData_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_ViewData.Click
        PageMove(PageView.SensorGrapfView)
    End Sub



    Private Sub isAllAramCheck(ByRef isCheck As Boolean)

        If isCheck = False Then
            MODULE1.isAlamClearCheck = False
        Else
            If radio_pHWarning_N.Checked = True And radio_ECWarning_N.Checked = True And radio_LowWaterWarning_N.Checked = True And _
             radio_FluxWarning_N.Checked = True And radio_ReStart_N.Checked = True And radio_phValue_distinction_N.Checked = True Then
                MODULE1.isAlamClearCheck = True
            End If
        End If

    End Sub





    Private Sub btn_backUp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_backUp.Click
        'flash to sd
        Try
            Dim SourceDir As String = "flash disk\\INI\\" '"flash disk\\test\\"  '"SD Card\\WSH\\SET\\"   '소스 디렉토리
            Dim TargetDir As String = "SD Card\\INI\\" '"SD Card\\WSH\\SET\\" '"flash disk\\run\\"   ' 복사될 디렉토리

            If Directory.Exists(TargetDir) = False Then
                Directory.CreateDirectory(TargetDir)
            End If



            Dim arryFileName(System.IO.Directory.GetFiles(SourceDir).Length) As String  '소스 디렉토리의 파일수 만큼 배열을 잡아둔다
            Dim tmpFileInfo As System.IO.FileInfo
            Dim cntFileCount As Integer = 0


            For Each FileFullName As String In System.IO.Directory.GetFiles(SourceDir)         '소스 디렉토리의 파일을 가져온다
                tmpFileInfo = New System.IO.FileInfo(FileFullName)
                arryFileName(cntFileCount) = tmpFileInfo.Name                                              '가져온 경로와 파일명에서 파일명만 추출

                '소스 디렉토리에서 추출한 파일을 타겟 디렉토리로 복사
                System.IO.File.Copy(SourceDir + "\" + arryFileName(cntFileCount), TargetDir + "\" + arryFileName(cntFileCount), True)
                cntFileCount = cntFileCount + 1
            Next
            selectMsgBox = MsgBoxMenu.DataBackUp
            showForm = ShowMenu.msg
            Dim form As Msg = New Msg
            msgForm = form
            msgForm.ShowDialog()
        Catch ex As System.IO.IOException
            selectMsgBox = MsgBoxMenu.BackUpError
            showForm = ShowMenu.msg
            Dim form As Msg = New Msg
            msgForm = form
            msgForm.ShowDialog()
        End Try

    End Sub


    Private Sub btn_Load_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Load.Click '데이터 불러오기
        selectMsgBox = MsgBoxMenu.DataLoad
        showForm = ShowMenu.msg
        Dim form As Msg = New Msg
        msgForm = form
        msgForm.ShowDialog()


    End Sub

    Private Sub ud_Area1_1_cnt_OnDecButClick(ByVal sender As System.Object, ByVal e As System.EventArgs)
        '   ud_Area2_1_cnt.Value = ud_Area1_1_cnt.Value
    End Sub


    Sub Button_State_Clear1(ByRef selectButton As Integer)

        Dim button() As SmartX.SmartButton = {btn_test1, btn_test2, btn_test3, btn_test4, btn_test5, btn_test6, btn_test7, btn_test8, btn_test9, btn_test10} ' 원수펌프 , 순환, 공급 , 교반기 ,경보 ,양액 a,양액 b,양액 c,양액 d,양액 e 

        If button(selectButton).ButtonStatus = SmartX.SmartButton.BUTSTATUS.DOWN Then '해당버튼 누르는거 

            'For i As Integer = 0 To 9
            '    If button(i).ButtonStatus = SmartX.SmartButton.BUTSTATUS.DOWN Then '눌려진 버튼 있으면 초기화 
            '        button(i).ButtonUp()
            '        PortContorl1(i, 0)
            '    End If
            'Next

            button(selectButton).ButtonDown()
            PortContorl1(selectButton, 1, SmartX.SmartGPIO.PinStatus.High)

        Else
            button(selectButton).ButtonUp()
            PortContorl1(selectButton, 0, SmartX.SmartGPIO.PinStatus.Low)
        End If


    End Sub

    Sub PortContorl1(ByRef value As Integer, ByRef ischeck As Integer, ByRef state As SmartX.SmartGPIO.PinStatus)
        Select Case value
            Case 0
                ST4_PT(0) = ischeck
            Case 1

                If ischeck = 0 And test_bit3_2 = 0 Then
                    test_bit3 = 0
                ElseIf ischeck = 0 Then
                    test_bit3_1 = 0
                ElseIf ischeck = 1 Then
                    test_bit3_1 = 1
                    test_bit3 = 1
                End If



                Main.S_GPIO_B.Data7 = state '순환
                Main.img_CyclePump.Visible = ischeck
            Case 2

                If ischeck = 0 And test_bit3_1 = 0 Then
                    test_bit3 = 0
                ElseIf ischeck = 0 Then
                    test_bit3_2 = 0
                ElseIf ischeck = 1 Then
                    test_bit3_2 = 1
                    test_bit3 = 1
                End If


                Main.S_GPIO_B.Data1 = state
                Main.img_SupplyPump.Visible = ischeck
            Case 3
                ST4_PT(3) = ischeck
                test_bit1 = ischeck
            Case 4
                ST4_PT(2) = ischeck
            Case 5
                ST4_PT(8) = ischeck
            Case 6
                ST4_PT(9) = ischeck
            Case 7
                ST4_PT(10) = ischeck
            Case 8
                ST4_PT(11) = ischeck
            Case 9
                ST4_PT(7) = ischeck
            Case Else
        End Select

    End Sub


    Sub Button_State_Clear2(ByRef selectButton As Integer)

        Dim button() As SmartX.SmartButton = {btn_test14, btn_test15, btn_test16, btn_test17, btn_test18, btn_test19, btn_test20, btn_test21, btn_test22, _
                                              btn_test23, btn_test24, btn_test25} ' 지역밸브 1 ~ 12


        If button(selectButton).ButtonStatus = SmartX.SmartButton.BUTSTATUS.DOWN Then

            'For i As Integer = 0 To 11
            '    If button(i).ButtonStatus = SmartX.SmartButton.BUTSTATUS.DOWN Then
            '        button(i).ButtonUp()
            '        PortContorl2(i, 0)
            '    End If
            'Next

            button(selectButton).ButtonDown()
            PortContorl2(selectButton, 1, SmartX.SmartGPIO.PinStatus.High)

        Else
            button(selectButton).ButtonUp()
            PortContorl2(selectButton, 0, SmartX.SmartGPIO.PinStatus.Low)
        End If


    End Sub


    Sub PortContorl2(ByRef value As Integer, ByRef ischeck As Integer, ByRef state As SmartX.SmartGPIO.PinStatus)
        test_bit2 = ischeck
        Select Case value
            Case 0
                Main.S_GPIO_C.Data0 = state
                Main.img_AreaPort.Image = My.Resources.img_Area1
                Main.img_AreaPort.Location = New Point(97, 409)
                Main.img_AreaPort.Visible = ischeck
            Case 1
                Main.S_GPIO_C.Data1 = state
                Main.img_AreaPort.Image = My.Resources.img_Area2
                Main.img_AreaPort.Location = New Point(135, 409)
                Main.img_AreaPort.Visible = ischeck
            Case 2
                Main.S_GPIO_C.Data2 = state
                Main.img_AreaPort.Image = My.Resources.img_Area3
                Main.img_AreaPort.Location = New Point(173, 409)
                Main.img_AreaPort.Visible = ischeck
            Case 3
                Main.S_GPIO_C.Data3 = state
                Main.img_AreaPort.Image = My.Resources.img_Area4
                Main.img_AreaPort.Location = New Point(211, 409)
                Main.img_AreaPort.Visible = ischeck
            Case 4
                Main.S_GPIO_E.Data0 = state
                Main.img_AreaPort.Image = My.Resources.img_Area5
                Main.img_AreaPort.Location = New Point(249, 409)
                Main.img_AreaPort.Visible = ischeck
            Case 5
                Main.S_GPIO_E.Data1 = state
                Main.img_AreaPort.Image = My.Resources.img_Area6
                Main.img_AreaPort.Location = New Point(287, 409)
                Main.img_AreaPort.Visible = ischeck
            Case 6
                Main.S_GPIO_E.Data2 = state
                Main.img_AreaPort.Image = My.Resources.img_Area7
                Main.img_AreaPort.Location = New Point(326, 409)
                Main.img_AreaPort.Visible = ischeck
            Case 7
                Main.S_GPIO_E.Data3 = state
                Main.img_AreaPort.Image = My.Resources.img_Area8
                Main.img_AreaPort.Location = New Point(364, 409)
                Main.img_AreaPort.Visible = ischeck
            Case 8
                Main.S_GPIO_G.Data0 = state
                Main.img_AreaPort.Image = My.Resources.img_Area9
                Main.img_AreaPort.Location = New Point(402, 409)
                Main.img_AreaPort.Visible = ischeck
            Case 9
                Main.S_GPIO_G.Data1 = state
                Main.img_AreaPort.Image = My.Resources.img_Area10
                Main.img_AreaPort.Location = New Point(440, 409)
                Main.img_AreaPort.Visible = ischeck
            Case 10
                Main.S_GPIO_G.Data2 = state
                Main.img_AreaPort.Image = My.Resources.img_Area11
                Main.img_AreaPort.Location = New Point(478, 409)
                Main.img_AreaPort.Visible = ischeck
            Case 11
                Main.S_GPIO_G.Data3 = state
                Main.img_AreaPort.Image = My.Resources.img_Area12
                Main.img_AreaPort.Location = New Point(516, 409)
                Main.img_AreaPort.Visible = ischeck
            Case Else
        End Select

    End Sub


    Sub Button_State_AllClear()
        Dim button1() As SmartX.SmartButton = {btn_test1, btn_test3, btn_test2, btn_test4, btn_test5, btn_test6, btn_test7, btn_test8, btn_test9, btn_test10}
        Dim button2() As SmartX.SmartButton = {btn_test14, btn_test15, btn_test16, btn_test17, btn_test18, btn_test19, btn_test20, btn_test21, btn_test22, _
                                             btn_test23, btn_test24, btn_test25}
        ' 원수펌프 , 순환, 공급 , 교반기 ,경보 ,양액 a,양액 b,양액 c,양액 d,양액 e 지역밸브 1 ~ 12

        For i As Integer = 0 To 9
            If button1(i).ButtonStatus = SmartX.SmartButton.BUTSTATUS.DOWN Then '눌려진 버튼 있으면 초기화 
                button1(i).ButtonUp()
                PortContorl1(i, 0, SmartX.SmartGPIO.PinStatus.Low)
            End If
        Next

        For i As Integer = 0 To 11
            If button2(i).ButtonStatus = SmartX.SmartButton.BUTSTATUS.DOWN Then
                button2(i).ButtonUp()
                PortContorl2(i, 0, SmartX.SmartGPIO.PinStatus.Low)
            End If
        Next



    End Sub




    'Private Sub Set_Config_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    'End Sub






    'Private Sub ud_MaxWeightValue_OnDecButClick(ByVal sender As System.Object, ByVal e As System.EventArgs)

    '    If ud_SetValve_Weight(0) > 0 Then
    '        ud_SetValve_Weight(0) = ud_SetValve_Weight(0) - 10.0
    '    End If


    'End Sub

    'Private Sub ud_MaxWeightValue_OnIncButClick(ByVal sender As System.Object, ByVal e As System.EventArgs)
    '    If ud_SetValve_Weight(0) < 100.0 Then
    '        ud_SetValve_Weight(0) = ud_SetValve_Weight(0) + 10.0
    '    End If
    'End Sub

    'Private Sub ud_MaxWatherValue_OnDecButClick(ByVal sender As System.Object, ByVal e As System.EventArgs)
    '    If ud_SetValve_Wather(0) > 0 Then
    '        ud_SetValve_Wather(0) = ud_SetValve_Wather(0) - 10
    '    Else
    '        ud_SetValve_Wather(0) = 0
    '    End If
    'End Sub

    'Private Sub ud_MaxWatherValue_OnIncButClick(ByVal sender As System.Object, ByVal e As System.EventArgs)
    '    If ud_SetValve_Wather(0) < 100 Then
    '        ud_SetValve_Wather(0) = ud_SetValve_Wather(0) + 10
    '    End If
    'End Sub

    'Private Sub ud_MinWeightValueSetting_OnDecButClick(ByVal sender As System.Object, ByVal e As System.EventArgs)
    '    If ud_SetValve_Weight(1) > 0 Then
    '        ud_SetValve_Weight(1) = ud_SetValve_Weight(1) - 1
    '    Else
    '        ud_SetValve_Weight(1) = 0
    '    End If

    '    label_minSetting.Text = ud_SetValve_Weight(1)

    'End Sub

    'Private Sub ud_MinWeightValueSetting_OnIncButClick(ByVal sender As System.Object, ByVal e As System.EventArgs)
    '    If ud_SetValve_Weight(1) < 10 Then
    '        ud_SetValve_Weight(1) = ud_SetValve_Weight(1) + 1
    '    End If

    '    label_minSetting.Text = ud_SetValve_Weight(1)
    'End Sub

    'Private Sub ud_MinWatherValueSetting_OnDecButClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ud_MinWatherValueSetting.OnDecButClick
    '    If ud_SetValve_Wather(1) > 99 Then
    '        ud_SetValve_Wather(1) = ud_SetValve_Wather(1) - 100
    '    Else
    '        ud_SetValve_Wather(1) = 0
    '    End If

    '    label_minSetting.Text = ud_SetValve_Wather(1)

    'End Sub

    'Private Sub ud_MinWatherValueSetting_OnIncButClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ud_MinWatherValueSetting.OnIncButClick
    '    If ud_SetValve_Wather(1) < 1000 Then
    '        ud_SetValve_Wather(1) = ud_SetValve_Wather(1) + 100
    '    End If
    '    label_minSetting.Text = ud_SetValve_Wather(1)
    'End Sub




    Private Sub label_deviceGateWay_GotFocus_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_deviceGateWay.GotFocus
        network_keybord.TargetInputObject = label_deviceGateWay
        network_keybord.Visible = True
        network_keybord.Location = New Point(255, 90)
    End Sub

    Private Sub txt_etcip_GotFocus(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txt_etcip.GotFocus
        network_keybord.TargetInputObject = txt_etcip
        network_keybord.Visible = True
        network_keybord.Location = New Point(255, 90)
    End Sub

    Private Sub txt_etcport_GotFocus(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txt_etcport.GotFocus
        network_keybord.TargetInputObject = txt_etcport
        network_keybord.Visible = True
        network_keybord.Location = New Point(255, 90)
    End Sub

    Private Sub ud_MinWatherValueSetting_OnIncButClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ud_MinWatherValueSetting.OnUpButtonClick
        If ud_MinWatherValueSetting.Value >= ud_MaxWatherValueSetting.Value Then
            ud_MinWatherValueSetting.Value = ud_MaxWatherValueSetting.Value - 10
        End If
    End Sub

    Private Sub ud_MaxWatherValueSetting_OnDecButClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ud_MaxWatherValueSetting.OnDownButtonClick
        If ud_MaxWatherValueSetting.Value <= ud_MinWatherValueSetting.Value Then
            ud_MaxWatherValueSetting.Value = ud_MinWatherValueSetting.Value + 10
        End If
    End Sub


#Region "ec ph 센세 프로그램 보정"


    Private Sub label_ec_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_ec.Click
        EC_Time_Count = EC_Time_Count + 1
        If EC_Time_Count > 5 Then
            gb_ECSetting.Location = New Point(6, 174)

        End If
    End Sub

    Private Sub label_ph_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_ph.Click
        pH_Time_Count = pH_Time_Count + 1
        If pH_Time_Count > 5 Then
            gb_pHSetting.Location = New Point(324, 43)
        End If
    End Sub





    Private Sub btn_ec_low_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_ec_low.Click
        EC_Low_Value = Math.Round(EC_ADC_Value, 0)
        lb_ec_lowSetting.Text = Math.Round(EC_Low_Value, 0).ToString
    End Sub

    Private Sub btn_ec_high_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_ec_high.Click
        EC_High_Value = Math.Round(EC_ADC_Value, 0)
        lb_ec_highSetting.Text = Math.Round(EC_High_Value, 0).ToString
    End Sub

    Private Sub btn_ec_ok_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_ec_ok.Click
        EC_modOn = True
        EC_ADC_Error = False
        gb_ECSetting.Location = New Point(6, 500)
        SenserSetting.File_Save()
        EC_Time_Count = 0
    End Sub

    Private Sub btn_ec_init_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_ec_init.Click
        EC_Low_Value = 0
        EC_High_Value = 0
        lb_ec_lowSetting.Text = 0
        lb_ec_highSetting.Text = 0
        EC_modOn = False
        gb_ECSetting.Location = New Point(6, 500)
        SenserSetting.File_Save()
        EC_Time_Count = 0
    End Sub

    Private Sub btn_ph_low_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_ph_low.Click
        pH_Low_Value = Math.Round(pH_ADC_Value, 0)
        lb_ph_lowSetting.Text = Math.Round(pH_Low_Value, 0).ToString
    End Sub

    Private Sub btn_ph_high_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_ph_high.Click
        pH_High_Value = Math.Round(pH_ADC_Value, 0)
        lb_ph_highSetting.Text = Math.Round(pH_High_Value, 0).ToString
    End Sub

    Private Sub btn_ph_ok_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_ph_ok.Click
        pH_modOn = True
        gb_pHSetting.Location = New Point(324, 500)
        SenserSetting.File_Save()
        pH_Time_Count = 0
    End Sub

    Private Sub btn_ph_init_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_ph_init.Click
        pH_Low_Value = 0
        pH_High_Value = 0
        lb_ph_lowSetting.Text = 0
        lb_ph_highSetting.Text = 0
        pH_modOn = False
        gb_pHSetting.Location = New Point(324, 500)
        SenserSetting.File_Save()

        pH_Time_Count = 0
    End Sub
#End Region




    Private Sub cb_sensor_3_W_A_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_sensor_3.Click
        If cb_sensor_3.Checked = True Then
            radio_sensor_1.Checked = True
            radio_sensor_1.Enabled = True
            radio_sensor_2.Enabled = True
        ElseIf cb_sensor_3.Checked = False Then
            radio_sensor_1.Checked = False
            radio_sensor_2.Checked = False
            radio_sensor_1.Enabled = False
            radio_sensor_2.Enabled = False
        End If
    End Sub

    'Private Sub cb_sensor_3_T_A_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
    '    If cb_sensor_3_T_A.Checked = True Then
    '        cb_sensor_3_T_A.Checked = False
    '    Else
    '        cb_sensor_3.Checked = False
    '    End If
    'End Sub





    Private Sub radio_pHsensor_1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles radio_SupplyCycle_1.Click
        ud_supplyInterval.Enabled = False
    End Sub

    Private Sub radio_pHsensor_2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles radio_SupplyCycle_2.Click
        ud_supplyInterval.Enabled = True
    End Sub

   
  
End Class
