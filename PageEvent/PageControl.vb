Module PageControl
#Region "화면"
    Enum PageView

        MainDrive = 0 '운전모니터
        MainMonitor = 1 ' 환경모니터
        SetMenu = 2 '기본설정 화면
        DeviceSettingInfo = 3 ' 기본설정 설정방법안내
        SetBase = 4 ' 기본설정 기초사항 설정
        SetValve = 5 ' 기본설정 양액밸브.교반기 설정
        SetAlert = 6 ' 기본설정 경보설정
        SetSensorCorrection = 7 '기본설정 센서 보정
        SetCom = 8 '기본설정 컴퓨터 설정& 백업
        DeviceTest = 9 ' 기본설정 작동 테스트
        DriveMenu = 10 '운전설정
        AreaSet = 11 ' 운전설정 구역설정
        ControlMode = 12 '운전설정 제어방식
        EtcLine = 13 '운전설정 별도사용 양액라인 설정
        SetComplex1 = 14 '복합제어 1시간
        SetComplex2 = 15 '복합제어 2시간
        SetComplex3 = 16 '복합제어 고급기능 설정
        SetTime1 = 17 '시간제어 시간지정공급
        SetTime2 = 18 ' 시간제어 일정간경 공급
        SensorGrapfView = 19 ' 센서그래프 데이터조회
        SupplyDataView = 20 '일관수 자료 데이터조회
        SupplyGrapfView = 21 ' 관수그래프 데이터 조회
        WarrningDataView = 22 ' 경보 데이터 조회
        SettingDataView = 23 '세팅 저장 데이터 조회
        SetComplex4 = 24 '복합제어 고급기능 설정
        SetFoilar = 25 '화면보호기

    End Enum


#End Region

    Sub PageMove(ByRef page As Integer)




        

        Select Case page
            Case PageView.MainDrive
                DSP_CH = PageView.MainDrive
                MainPageMove()
             


                If showForm = ShowMenu.msg Then
                    msgForm.Close()
                    showForm = ShowMenu.none
                ElseIf showForm = ShowMenu.password Then
                    passwordForm.Close()
                    showForm = ShowMenu.none
                ElseIf showForm = ShowMenu.password2 Then
                    passwordForm2.Close()
                    showForm = ShowMenu.none
                ElseIf showForm = ShowMenu.save Then
                    msgForm.Close()
                    showForm = ShowMenu.none
                End If




            Case PageView.MainMonitor
                DSP_CH = PageView.MainMonitor
                MainPageMove2()

            Case PageView.SetMenu
                DSP_CH = PageView.SetMenu
                SetBasePageMove()

            Case PageView.DeviceSettingInfo
                DSP_CH = PageView.DeviceSettingInfo
                MainPageMove2()

            Case PageView.SetBase
                DSP_CH = PageView.SetBase
                SetBasePageMove()

            Case PageView.SetValve
                DSP_CH = PageView.SetValve
                SetBasePageMove()

            Case PageView.SetAlert
                DSP_CH = PageView.SetAlert

                SetBasePageMove()

            Case PageView.SetSensorCorrection
                DSP_CH = PageView.SetSensorCorrection
                SetBasePageMove()

            Case PageView.SetCom
                DSP_CH = PageView.SetCom
                SetBasePageMove()

            Case PageView.DeviceTest
                DSP_CH = PageView.DeviceTest
                SetBasePageMove()

            Case PageView.DriveMenu
                DSP_CH = PageView.DriveMenu
                DriveMenuPageMove()

            Case PageView.AreaSet
                DSP_CH = PageView.AreaSet
                DriveMenuPageMove()

            Case PageView.ControlMode
                DSP_CH = PageView.ControlMode
                DriveMenuPageMove()

            Case PageView.EtcLine
                DSP_CH = PageView.EtcLine
                DriveMenuPageMove()

            Case PageView.SetComplex1
                DSP_CH = PageView.SetComplex1
                SetComplexPageMove()

            Case PageView.SetComplex2
                DSP_CH = PageView.SetComplex2
                SetComplexPageMove()

            Case PageView.SetComplex3
                DSP_CH = PageView.SetComplex3
                SetComplexPageMove()
            Case PageView.SetComplex4
                DSP_CH = PageView.SetComplex4
                SetComplexPageMove()
            Case PageView.SetTime1
                DSP_CH = PageView.SetTime1
                SetTimePageMove()

            Case PageView.SetTime2
                DSP_CH = PageView.SetTime2
                SetTimePageMove()

            Case PageView.SensorGrapfView
                DSP_CH = PageView.SensorGrapfView
                DataSearchPageMove()

            Case PageView.SupplyDataView
                DSP_CH = PageView.SupplyDataView
                DataSearchPageMove()

            Case PageView.SupplyGrapfView
                DSP_CH = PageView.SupplyGrapfView
                DataSearchPageMove()

            Case PageView.WarrningDataView
                DSP_CH = PageView.WarrningDataView
                DataSearchPageMove()
            Case PageView.SettingDataView
                DSP_CH = PageView.SettingDataView
                DataSearchPageMove()


            Case PageView.SetFoilar
                DSP_CH = PageView.SetFoilar
                '  Main.smart_form.Show(5)
                Set_Foilar_Form.Show()
                If showForm = ShowMenu.msg Then
                    msgForm.Close()
                    showForm = ShowMenu.none
                ElseIf showForm = ShowMenu.password Then
                    passwordForm.Close()
                    showForm = ShowMenu.none
                ElseIf showForm = ShowMenu.password2 Then
                    passwordForm2.Close()
                    showForm = ShowMenu.none
                ElseIf showForm = ShowMenu.save Then
                    msgForm.Close()
                    showForm = ShowMenu.none
                End If

            Case Else
                DSP_CH = 99
        End Select


    End Sub


    Private Sub MainPageMove()
        ' Main.smart_form.Show(0)
        Main.Show()
    End Sub

    Private Sub MainPageMove2()
        'Main.smart_form.Show(6)
        Explanation_Form.Show()
        Global_value.Explanation_Form.inner_DeviceSettingInfo.Visible = False
        Global_value.Explanation_Form.inner_DeviceSettingInfo.Location = New Point(810, 0)

        Global_value.Explanation_Form.inner_Main2.Visible = False
        Global_value.Explanation_Form.inner_Main2.Location = New Point(810, 0)

        If DSP_CH = PageView.MainMonitor Then
            Global_value.Explanation_Form.inner_Main2.Visible = True
            Global_value.Explanation_Form.inner_Main2.Location = New Point(0, 0)

            If radio_SetBase(12) = 0 Then
                'Global_value.Explanation_Form.label_wegihtSenser.Visible = True
                '  Global_value.Explanation_Form.label_wegihtSenserValue_A.Visible = True
                ' Global_value.Explanation_Form.label_wegihtSenser.Text = "무게값"

            ElseIf radio_SetBase(12) = 1 Then
                'Global_value.Explanation_Form.label_wegihtSenser.Visible = True
                'Global_value.Explanation_Form.label_wegihtSenserValue_A.Visible = True
                'Global_value.Explanation_Form.label_wegihtSenser.Text = "수분값"
            Else
                'Global_value.Explanation_Form.label_wegihtSenser.Visible = False
                '  Global_value.Explanation_Form.label_wegihtSenserValue_A.Visible = False
            End If


        ElseIf DSP_CH = PageView.DeviceSettingInfo Then
            Global_value.Explanation_Form.inner_DeviceSettingInfo.Visible = True
            Global_value.Explanation_Form.inner_DeviceSettingInfo.Location = New Point(0, 0)
        End If

    End Sub

    Private Sub SetBasePageMove()
        ' Main.smart_form.Show(1)
        Set_Config_Form.Show()


        Global_value.Set_Config_Form.innerForm_SetMenu.Visible = False
        Global_value.Set_Config_Form.innerForm_SetBase.Visible = False
        Global_value.Set_Config_Form.inner_SetValve.Visible = False
        Global_value.Set_Config_Form.inner_SetAlert.Visible = False
        Global_value.Set_Config_Form.inner_SetSensorCorrection.Visible = False
        Global_value.Set_Config_Form.inner_SetCom.Visible = False
        Global_value.Set_Config_Form.inner_DeviceTest.Visible = False
        Global_value.Set_Config_Form.innerForm_SetMenu.Location = New Point(0, 0)
        Global_value.Set_Config_Form.innerForm_SetBase.Location = New Point(820, 0)
        Global_value.Set_Config_Form.inner_SetValve.Location = New Point(820, 0)
        Global_value.Set_Config_Form.inner_SetAlert.Location = New Point(820, 0)
        Global_value.Set_Config_Form.inner_SetSensorCorrection.Location = New Point(820, 0)
        Global_value.Set_Config_Form.inner_SetCom.Location = New Point(820, 0)
        Global_value.Set_Config_Form.inner_DeviceTest.Location = New Point(820, 0)


        If DSP_CH = PageView.SetMenu Then

            Global_value.Set_Config_Form.innerForm_SetMenu.Visible = True
            'Global_value.Set_Config_Form.innerForm_SetBase.Visible = False
            'Global_value.Set_Config_Form.inner_SetValve.Visible = False
            'Global_value.Set_Config_Form.inner_SetAlert.Visible = False
            'Global_value.Set_Config_Form.inner_SetSensorCorrection.Visible = False
            'Global_value.Set_Config_Form.inner_SetCom.Visible = False
            'Global_value.Set_Config_Form.inner_DeviceTest.Visible = False
            'Global_value.Set_Config_Form.innerForm_SetMenu.Location = New Point(0, 0)
            'Global_value.Set_Config_Form.innerForm_SetBase.Location = New Point(820, 0)
            'Global_value.Set_Config_Form.inner_SetValve.Location = New Point(820, 0)
            'Global_value.Set_Config_Form.inner_SetAlert.Location = New Point(820, 0)
            'Global_value.Set_Config_Form.inner_SetSensorCorrection.Location = New Point(820, 0)
            'Global_value.Set_Config_Form.inner_SetCom.Location = New Point(820, 0)
            'Global_value.Set_Config_Form.inner_DeviceTest.Location = New Point(820, 0)

        ElseIf DSP_CH = PageView.SetBase Then
            Global_value.Set_Config_Form.innerForm_SetBase.Visible = True
            Global_value.Set_Config_Form.innerForm_SetBase.Location = New Point(0, 0)

            If Global_value.Set_Config_Form.cb_AreaControl.Checked = False Then
                Global_value.Set_Config_Form.ud_Area2_2_cnt.Enabled = False
                Global_value.Set_Config_Form.ud_Area2_2_cnt.TextColor = Color.Gray
            Else
                Global_value.Set_Config_Form.ud_Area2_2_cnt.Enabled = True
                Global_value.Set_Config_Form.ud_Area2_2_cnt.ForeColor = Color.Gold
            End If


        ElseIf DSP_CH = PageView.SetValve Then
            Global_value.Set_Config_Form.inner_SetValve.Location = New Point(0, 0)
            Global_value.Set_Config_Form.inner_SetValve.Visible = True

 



        ElseIf DSP_CH = PageView.SetAlert Then
            Global_value.Set_Config_Form.inner_SetAlert.Location = New Point(0, 0)
            Global_value.Set_Config_Form.inner_SetAlert.Visible = True
        ElseIf DSP_CH = PageView.SetSensorCorrection Then
            Global_value.Set_Config_Form.inner_SetSensorCorrection.Location = New Point(0, 0)
            Global_value.Set_Config_Form.inner_SetSensorCorrection.Visible = True

            If radio_SetBase(12) = 0 Then   '기초사항설정에서 주변센서 
       
                Global_value.Set_Config_Form.ud_MinWatherValueSetting.Enabled = False
                Global_value.Set_Config_Form.ud_MaxWatherValueSetting.Enabled = False
                Global_value.Set_Config_Form.cb_AutoUpdate.Enabled = False
                '  Global_value.Set_Config_Form.btn_Max.Visible = False

                ' Global_value.Set_Config_Form.label_Max.Enabled = False
                'Global_value.Set_Config_Form.label_MinValue.Enabled = False
                'Global_value.Set_Config_Form.label_minSetting.Enabled = False

                Global_value.Set_Config_Form.ud_MinWatherValueSetting.TextColor = Color.Gray
                Global_value.Set_Config_Form.ud_MaxWatherValueSetting.TextColor = Color.Gray
                Global_value.Set_Config_Form.cb_AutoUpdate.CheckBoxBackColor = Color.Gray

                Global_value.Set_Config_Form.label_NowMoistureConTent.ForeColor = Color.Gray
                Global_value.Set_Config_Form.label_NowSenSerValue.ForeColor = Color.Gray
                'Global_value.Set_Config_Form.label_Max.ForeColor = Color.Gray
                ' Global_value.Set_Config_Form.label_MinValue.ForeColor = Color.Gray
                ' Global_value.Set_Config_Form.label_minSetting.ForeColor = Color.Gray

            ElseIf radio_SetBase(12) = 1 Then

                Global_value.Set_Config_Form.ud_MinWatherValueSetting.Enabled = True
                Global_value.Set_Config_Form.ud_MaxWatherValueSetting.Enabled = True
                Global_value.Set_Config_Form.cb_AutoUpdate.Enabled = True

                If Global_value.Set_Config_Form.cb_AutoUpdate.Checked = False Then
                    '    Global_value.Set_Config_Form.btn_Max.Visible = True
                Else
                    '    Global_value.Set_Config_Form.btn_Max.Visible = False
                End If


                '                Global_value.Set_Config_Form.label_Max.Enabled = True
                '               Global_value.Set_Config_Form.label_MinValue.Enabled = True
                '              Global_value.Set_Config_Form.label_minSetting.Enabled = True

                '             Global_value.Set_Config_Form.label_Max.Text = Math.Round(wt_int / 10, 0)
                '            Global_value.Set_Config_Form.label_minSetting.Text = ud_SetValve_Wather(1)


                Global_value.Set_Config_Form.ud_MinWatherValueSetting.TextColor = Color.Red
                Global_value.Set_Config_Form.ud_MaxWatherValueSetting.TextColor = Color.Red
                Global_value.Set_Config_Form.cb_AutoUpdate.CheckBoxBackColor = Color.White


                '   Global_value.Set_Config_Form.label_Max.ForeColor = Color.Red
                '   Global_value.Set_Config_Form.label_MinValue.ForeColor = Color.Red
                '   Global_value.Set_Config_Form.label_minSetting.ForeColor = Color.Red
                Global_value.Set_Config_Form.label_NowMoistureConTent.ForeColor = Color.Red
                Global_value.Set_Config_Form.label_NowSenSerValue.ForeColor = Color.Black

            Else

                Global_value.Set_Config_Form.ud_MinWatherValueSetting.Enabled = False
                Global_value.Set_Config_Form.ud_MaxWatherValueSetting.Enabled = False
                Global_value.Set_Config_Form.cb_AutoUpdate.Enabled = False
                '     Global_value.Set_Config_Form.btn_Max.Visible = False

                '    Global_value.Set_Config_Form.label_Max.Enabled = False
                '   Global_value.Set_Config_Form.label_MinValue.Enabled = False
                '   Global_value.Set_Config_Form.label_minSetting.Enabled = False

                Global_value.Set_Config_Form.ud_MinWatherValueSetting.TextColor = Color.Gray
                Global_value.Set_Config_Form.ud_MaxWatherValueSetting.TextColor = Color.Gray
                Global_value.Set_Config_Form.cb_AutoUpdate.CheckBoxBackColor = Color.Gray

                Global_value.Set_Config_Form.label_NowMoistureConTent.ForeColor = Color.Gray
                Global_value.Set_Config_Form.label_NowSenSerValue.ForeColor = Color.Gray
                '     Global_value.Set_Config_Form.label_Max.ForeColor = Color.Gray
                '    Global_value.Set_Config_Form.label_MinValue.ForeColor = Color.Gray
                '   Global_value.Set_Config_Form.label_minSetting.ForeColor = Color.Gray
            End If



            ' Global_value.Set_Config_Form.label_Max.BackPictureBox1 = Set_Config_Form.inner_SetSensorCorrection
            '  Global_value.Set_Config_Form.label_minSetting.BackPictureBox1 = Set_Config_Form.inner_SetSensorCorrection
            '  Global_value.Set_Config_Form.label_MinValue.BackPictureBox1 = Set_Config_Form.inner_SetSensorCorrection
            Global_value.Set_Config_Form.label_NowSenSerValue.BackGround = Set_Config_Form.inner_SetSensorCorrection
            Global_value.Set_Config_Form.label_NowMoistureConTent.BackGround = Set_Config_Form.inner_SetSensorCorrection
            Global_value.Set_Config_Form.cb_AutoUpdate.BackGround = Set_Config_Form.inner_SetSensorCorrection

        ElseIf DSP_CH = PageView.SetCom Then
            Global_value.Set_Config_Form.inner_SetCom.Location = New Point(0, 0)
            Global_value.Set_Config_Form.inner_SetCom.Visible = True
        ElseIf DSP_CH = PageView.DeviceTest Then
            Global_value.Set_Config_Form.inner_DeviceTest.Location = New Point(0, 0)
            Global_value.Set_Config_Form.inner_DeviceTest.Visible = True
        End If


    End Sub

    Private Sub DeviceSettingInfoPageMove()
        'If DSP_CH = PageView.DeviceSettingInfo Then
      
        '     Global_value.Explanation_Form.SmartInnerForm1.Visible = False
        'ElseIf DSP_CH = PageView.DeviceSettingInfo2 Then
        '    Global_value.Explanation_Form.inner_DeviceSettingInfo.Visible = False
        '    '  Global_value.Explanation_Form.SmartInnerForm1.Visible = True
        '    '  Global_value.Explanation_Form.SmartInnerForm1.Location = New Point(0, 0)
        'End If

    End Sub

    Private Sub DriveMenuPageMove()
        'Main.smart_form.Show(2)
        Set_Drive_Form.Show()

        Global_value.Set_Drive_Form.innerForm_DriveMenu.Visible = False
        Global_value.Set_Drive_Form.innerForm_AreaSet.Visible = False
        Global_value.Set_Drive_Form.innerForm_ControlMode.Visible = False
        Global_value.Set_Drive_Form.innerForm_EtcLine.Visible = False
        Global_value.Set_Drive_Form.innerForm_DriveMenu.Location = New Point(820, 0)
        Global_value.Set_Drive_Form.innerForm_AreaSet.Location = New Point(820, 0)
        Global_value.Set_Drive_Form.innerForm_ControlMode.Location = New Point(820, 0)
        Global_value.Set_Drive_Form.innerForm_EtcLine.Location = New Point(820, 0)


        If DSP_CH = PageView.DriveMenu Then
            Global_value.Set_Drive_Form.innerForm_DriveMenu.Visible = True
            Global_value.Set_Drive_Form.innerForm_DriveMenu.Location = New Point(0, 0)
        ElseIf DSP_CH = PageView.AreaSet Then
            Global_value.Set_Drive_Form.innerForm_AreaSet.Visible = True
            Global_value.Set_Drive_Form.innerForm_AreaSet.Location = New Point(0, 0)


            If Global_value.Set_Drive_Form.radio_MeterSupply.Checked = True Then
                Global_value.Set_Drive_Form.ud_SupplyTime.Visible = False
                Global_value.Set_Drive_Form.ud_SupplySetting_PortCount.Visible = True
                Global_value.Set_Drive_Form.ud_SupplySetting_OneSupply.Visible = True
            Else

                Global_value.Set_Drive_Form.ud_SupplySetting_AllAreaSupply.Visible = False
                Global_value.Set_Drive_Form.ud_SupplySetting_PortCount.Visible = False
                Global_value.Set_Drive_Form.ud_SupplySetting_OneSupply.Visible = False
            End If

            If Global_value.Set_Drive_Form.cb_ReadyTime.Checked = True Then
                '  Global_value.Set_Drive_Form.cb_OnlyWather.Enabled = True
                Global_value.Set_Drive_Form.ud_ReadyTime.Enabled = True

                ' Global_value.Set_Drive_Form.cb_OnlyWather.CheckBoxBackColor = Color.White
                Global_value.Set_Drive_Form.ud_ReadyTime.TextColor = Color.Red
            Else
                ' Global_value.Set_Drive_Form.cb_OnlyWather.Enabled = False
                Global_value.Set_Drive_Form.ud_ReadyTime.Enabled = False

                ' Global_value.Set_Drive_Form.cb_OnlyWather.CheckBoxBackColor = Color.Gray
                Global_value.Set_Drive_Form.ud_ReadyTime.TextColor = Color.Gray
            End If


            If Global_value.Set_Drive_Form.cb_Wash.Checked = True Then
                Global_value.Set_Drive_Form.ud_WashTime.Enabled = True
                Global_value.Set_Drive_Form.ud_WashAmount.Enabled = True

                Global_value.Set_Drive_Form.ud_WashTime.TextColor = Color.Red
                Global_value.Set_Drive_Form.ud_WashAmount.TextColor = Color.Red

            Else
                Global_value.Set_Drive_Form.ud_WashTime.Enabled = False
                Global_value.Set_Drive_Form.ud_WashAmount.Enabled = False

                Global_value.Set_Drive_Form.ud_WashTime.TextColor = Color.Gray
                Global_value.Set_Drive_Form.ud_WashAmount.TextColor = Color.Gray
            End If


            ' Global_value.Set_Drive_Form.cb_OnlyWather.BackPictureBox1 = Global_value.Set_Drive_Form.innerForm_AreaSet


        ElseIf DSP_CH = PageView.ControlMode Then
            Global_value.Set_Drive_Form.innerForm_ControlMode.Visible = True
            Global_value.Set_Drive_Form.innerForm_ControlMode.Location = New Point(0, 0)

            MODULE1.cb_ControlMode(0) = Global_value.Set_Drive_Form.cb_SelfControl_Area1.Checked
            MODULE1.cb_ControlMode(1) = Global_value.Set_Drive_Form.cb_SelfControl_Area2.Checked
            MODULE1.cb_ControlMode(2) = Global_value.Set_Drive_Form.cb_SelfControl_Area3.Checked
            MODULE1.cb_ControlMode(3) = Global_value.Set_Drive_Form.cb_SelfControl_Area4.Checked
            MODULE1.cb_ControlMode(4) = Global_value.Set_Drive_Form.cb_SelfControl_Area5.Checked
            MODULE1.cb_ControlMode(5) = Global_value.Set_Drive_Form.cb_SelfControl_Area6.Checked
            MODULE1.cb_ControlMode(6) = Global_value.Set_Drive_Form.cb_SelfControl_Area7.Checked
            MODULE1.cb_ControlMode(7) = Global_value.Set_Drive_Form.cb_SelfControl_Area8.Checked
            MODULE1.cb_ControlMode(8) = Global_value.Set_Drive_Form.cb_SelfControl_Area9.Checked
            MODULE1.cb_ControlMode(9) = Global_value.Set_Drive_Form.cb_SelfControl_Area10.Checked
            MODULE1.cb_ControlMode(10) = Global_value.Set_Drive_Form.cb_SelfControl_Area11.Checked
            MODULE1.cb_ControlMode(11) = Global_value.Set_Drive_Form.cb_SelfControl_Area12.Checked


        ElseIf DSP_CH = PageView.EtcLine Then
            Global_value.Set_Drive_Form.innerForm_EtcLine.Visible = True
            Global_value.Set_Drive_Form.innerForm_EtcLine.Location = New Point(0, 0)

        End If


        If cb_todayWatherStop = 0 Then
            Global_value.Set_Drive_Form.cb_todayWatherStopSetting.Checked = False
        Else
            Global_value.Set_Drive_Form.cb_todayWatherStopSetting.Checked = True
        End If


    End Sub

    Private Sub SetComplexPageMove()
        '  Main.smart_form.Show(3)
        Set_Control_Mix_Form.Show()
        Global_value.Set_Control_Mix_Form.innerForm_SetComplex1.Visible = False

        Global_value.Set_Control_Mix_Form.innerForm_SetComplex3.Visible = False
        Global_value.Set_Control_Mix_Form.innerForm_SetComplex4.Visible = False


        Global_value.Set_Control_Mix_Form.innerForm_SetComplex1.Location = New Point(820, 0)

        Global_value.Set_Control_Mix_Form.innerForm_SetComplex3.Location = New Point(820, 0)
        Global_value.Set_Control_Mix_Form.innerForm_SetComplex4.Location = New Point(820, 0)


        If DSP_CH = PageView.SetComplex1 Then
            Global_value.Set_Control_Mix_Form.innerForm_SetComplex1.Visible = True
            Global_value.Set_Control_Mix_Form.innerForm_SetComplex1.Location = New Point(0, 0)

            'If radio_SetComplex1 = "0" Then
            '    Global_value.Set_Control_Mix_Form.innerForm_SetComplex1.BackImage = My.Resources.img_SetComplex1_Solar
            'Else
            '    Global_value.Set_Control_Mix_Form.innerForm_SetComplex1.BackImage = My.Resources.img_SetComplex1_ET
            'End If

            Global_value.Set_Control_Mix_Form.cb_MaxWait1.BackGround = Global_value.Set_Control_Mix_Form.innerForm_SetComplex1
            Global_value.Set_Control_Mix_Form.cb_MaxWait2.BackGround = Global_value.Set_Control_Mix_Form.innerForm_SetComplex1
            Global_value.Set_Control_Mix_Form.cb_MaxWait3.BackGround = Global_value.Set_Control_Mix_Form.innerForm_SetComplex1



        ElseIf DSP_CH = PageView.SetComplex2 Then
           
        ElseIf DSP_CH = PageView.SetComplex3 Then
            Global_value.Set_Control_Mix_Form.innerForm_SetComplex3.Visible = True
            Global_value.Set_Control_Mix_Form.innerForm_SetComplex3.Location = New Point(0, 0)
        ElseIf DSP_CH = PageView.SetComplex4 Then
            Global_value.Set_Control_Mix_Form.innerForm_SetComplex4.Visible = True
            Global_value.Set_Control_Mix_Form.innerForm_SetComplex4.Location = New Point(0, 0)
        End If

    End Sub

    Private Sub SetTimePageMove()
        'Main.smart_form.Show(4)
        Set_Control_Time_Form.Show()
        Global_value.Set_Control_Time_Form.innerForm_SetTime1.Visible = False
        Global_value.Set_Control_Time_Form.innerForm_SetTime2.Visible = False


        Global_value.Set_Control_Time_Form.innerForm_SetTime1.Location = New Point(0, 0)
        Global_value.Set_Control_Time_Form.innerForm_SetTime2.Location = New Point(0, 0)

        If DSP_CH = PageView.SetTime1 Then
            Global_value.Set_Control_Time_Form.innerForm_SetTime1.Visible = True
            Global_value.Set_Control_Time_Form.innerForm_SetTime1.Location = New Point(0, 0)
            If Base_SettingValue.AreaSetting = False Then
                Global_value.Set_Control_Time_Form.SmartPictureBox12.Visible = False
                Global_value.Set_Control_Time_Form.SmartPictureBox13.Visible = False
                '     Global_value.Set_Control_Time_Form.cb_supply_time_area1_2.Enabled = False
            Else
                Global_value.Set_Control_Time_Form.SmartPictureBox12.Visible = True
                Global_value.Set_Control_Time_Form.SmartPictureBox13.Visible = True
            End If

            'Global_value.Set_Control_Time_Form.cb_supply_time_area19.BackPictureBox1 = Global_value.Set_Control_Time_Form.innerForm_SetTime1
            'Global_value.Set_Control_Time_Form.cb_supply_time_area20.BackPictureBox1 = Global_value.Set_Control_Time_Form.innerForm_SetTime1
            'Global_value.Set_Control_Time_Form.cb_supply_time_area21.BackPictureBox1 = Global_value.Set_Control_Time_Form.innerForm_SetTime1
            'Global_value.Set_Control_Time_Form.cb_supply_time_area22.BackPictureBox1 = Global_value.Set_Control_Time_Form.innerForm_SetTime1
            'Global_value.Set_Control_Time_Form.cb_supply_time_area23.BackPictureBox1 = Global_value.Set_Control_Time_Form.innerForm_SetTime1
            'Global_value.Set_Control_Time_Form.cb_supply_time_area24.BackPictureBox1 = Global_value.Set_Control_Time_Form.innerForm_SetTime1
            'Global_value.Set_Control_Time_Form.cb_supply_time_area25.BackPictureBox1 = Global_value.Set_Control_Time_Form.innerForm_SetTime1
            'Global_value.Set_Control_Time_Form.cb_supply_time_area26.BackPictureBox1 = Global_value.Set_Control_Time_Form.innerForm_SetTime1
            'Global_value.Set_Control_Time_Form.cb_supply_time_area27.BackPictureBox1 = Global_value.Set_Control_Time_Form.innerForm_SetTime1

        ElseIf DSP_CH = PageView.SetTime2 Then
            Global_value.Set_Control_Time_Form.innerForm_SetTime2.Visible = True
            Global_value.Set_Control_Time_Form.innerForm_SetTime2.Location = New Point(0, 0)

            If Base_SettingValue.AreaSetting = False Then
             
                Global_value.Set_Control_Time_Form.cb_SupplyCheck_B.Enabled = False
                Global_value.Set_Control_Time_Form.cb_SupplyCheck_B.Checked = False
                Global_value.Set_Control_Time_Form.cb_SupplyCheck_B.CheckBoxBackColor = Color.Gray
                Global_value.Set_Control_Time_Form.label_supply_Meter_B.Enabled = False
                'Global_value.Set_Control_Time_Form.label_supply_Meter_B.TextColor = Color.Gray
                Global_value.Set_Control_Time_Form.cb_onlyWater_B.Enabled = False
                Global_value.Set_Control_Time_Form.cb_onlyWater_B.Checked = False
                Global_value.Set_Control_Time_Form.cb_onlyWater_B.CheckBoxBackColor = Color.Gray

                Global_value.Set_Control_Time_Form.PictureBox1.Visible = False
                Global_value.Set_Control_Time_Form.PictureBox2.Visible = False
            Else
                '   Global_value.Set_Control_Time_Form.innerForm_SetTime2.BackImage = My.Resources.img_SetControlTime_4
                Global_value.Set_Control_Time_Form.cb_SupplyCheck_B.Enabled = True
                Global_value.Set_Control_Time_Form.cb_SupplyCheck_B.Checked = cb_set_Time_SupplyMeter_Supply_B
                Global_value.Set_Control_Time_Form.cb_SupplyCheck_B.CheckBoxBackColor = Color.White
                Global_value.Set_Control_Time_Form.label_supply_Meter_B.Enabled = Global_value.Set_Control_Time_Form.cb_supply_AmountControl_2.Checked
                'Global_value.Set_Control_Time_Form.label_supply_Meter_B.TextColor = Color.Gray
                Global_value.Set_Control_Time_Form.cb_onlyWater_B.Enabled = True
                Global_value.Set_Control_Time_Form.cb_onlyWater_B.Checked = cb_set_Time_SupplyMeter_water_B
                Global_value.Set_Control_Time_Form.cb_onlyWater_B.CheckBoxBackColor = Color.White


                Global_value.Set_Control_Time_Form.PictureBox1.Visible = True
                Global_value.Set_Control_Time_Form.PictureBox2.Visible = True
            End If
        End If

    End Sub

    Private Sub DataSearchPageMove()
        '   Main.smart_form.Show(7)
        Data_Search.Show()
        Data_Search.SmartInnerForm1.Location = New Point(800, 0)
        Data_Search.SmartInnerForm2.Location = New Point(800, 0)
        Data_Search.SmartInnerForm3.Location = New Point(800, 0)
        Data_Search.SmartInnerForm4.Location = New Point(800, 0)
        Data_Search.SmartInnerForm5.Location = New Point(800, 0)
        Data_Search.SmartInnerForm1.Visible = False
        Data_Search.SmartInnerForm2.Visible = False
        Data_Search.SmartInnerForm3.Visible = False
        Data_Search.SmartInnerForm4.Visible = False
        Data_Search.SmartInnerForm5.Visible = False



        If DSP_CH = PageView.SensorGrapfView Then

            smart_draw3(Data_Search)
            Data_Search.SmartInnerForm1.Location = New Point(0, 0)
            Data_Search.SmartInnerForm1.Visible = True
        ElseIf DSP_CH = PageView.SupplyDataView Then
            Data_Search.SmartInnerForm2.Location = New Point(0, 0)
            Data_Search.SmartInnerForm2.Visible = True
        ElseIf DSP_CH = PageView.SupplyGrapfView Then

           
            Data_Search.SmartInnerForm3.Location = New Point(0, 0)
            Data_Search.SmartInnerForm3.Visible = True

    
        ElseIf DSP_CH = PageView.WarrningDataView Then
            Data_Search.SmartInnerForm4.Location = New Point(0, 0)
            Data_Search.SmartInnerForm4.Visible = True
        Else
            Data_Search.SmartInnerForm5.Location = New Point(0, 0)
            Data_Search.SmartInnerForm5.Visible = True
        End If




    End Sub
End Module

