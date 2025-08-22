Imports DataComm
Imports System.Net
Imports System.Text

Public Module Set_Time1_Event

    Dim dataPointList As Dictionary(Of String, Integer) = New Dictionary(Of String, Integer)
    Dim dataList() As String
    Dim _dataform As Set_Control_Time








    Sub DataLoad(ByVal form As Set_Control_Time, ByVal data() As String)

        _dataform = form
        dataList = data


        Try

            SetTime1_LocalCheckBoxValueSetting()
            SetTime1_LocalLabelValueSetting()


            _dataform.cb_supply_area1.Checked = Convert.ToBoolean(intChange(dataList(4)))
            _dataform.cb_supply_area2.Checked = Convert.ToBoolean(intChange(dataList(5)))
            _dataform.cb_supply_area3.Checked = Convert.ToBoolean(intChange(dataList(6)))
            _dataform.cb_supply_area4.Checked = Convert.ToBoolean(intChange(dataList(7)))
            _dataform.cb_supply_area5.Checked = Convert.ToBoolean(intChange(dataList(8)))
            _dataform.cb_supply_area6.Checked = Convert.ToBoolean(intChange(dataList(9)))
            _dataform.cb_supply_area7.Checked = Convert.ToBoolean(intChange(dataList(10)))
            _dataform.cb_supply_area8.Checked = Convert.ToBoolean(intChange(dataList(11)))
            _dataform.cb_supply_area9.Checked = Convert.ToBoolean(intChange(dataList(12)))
            _dataform.cb_supply_area10.Checked = Convert.ToBoolean(intChange(dataList(13)))
            _dataform.cb_supply_area11.Checked = Convert.ToBoolean(intChange(dataList(14)))
            _dataform.cb_supply_area12.Checked = Convert.ToBoolean(intChange(dataList(15)))

            _dataform.cb_supply_AmountControl.Checked = Convert.ToBoolean(intChange(dataList(16)))

            _dataform.label_supply_stime1.Text = dataList(17)
            _dataform.label_supply_stime2.Text = dataList(18)
            _dataform.label_supply_stime3.Text = dataList(19)
            _dataform.label_supply_stime4.Text = dataList(20)
            _dataform.label_supply_stime5.Text = dataList(21)
            _dataform.label_supply_stime6.Text = dataList(22)
            _dataform.label_supply_stime7.Text = dataList(23)
            _dataform.label_supply_stime8.Text = dataList(24)
            _dataform.label_supply_stime9.Text = dataList(25)
            _dataform.label_supply_stime10.Text = dataList(26)
            _dataform.label_supply_stime11.Text = dataList(27)
            _dataform.label_supply_stime12.Text = dataList(28)
            _dataform.label_supply_stime13.Text = dataList(29)
            _dataform.label_supply_stime14.Text = dataList(30)
            _dataform.label_supply_stime15.Text = dataList(31)
            _dataform.label_supply_stime16.Text = dataList(32)
            _dataform.label_supply_stime17.Text = dataList(33)
            _dataform.label_supply_stime18.Text = dataList(34)
            _dataform.label_supply_stime19.Text = dataList(35)
            _dataform.label_supply_stime20.Text = dataList(36)

            _dataform.cb_supply_time_area1.Checked = Convert.ToBoolean(intChange(dataList(37)))
            _dataform.cb_supply_time_area2.Checked = Convert.ToBoolean(intChange(dataList(38)))
            _dataform.cb_supply_time_area3.Checked = Convert.ToBoolean(intChange(dataList(39)))
            _dataform.cb_supply_time_area4.Checked = Convert.ToBoolean(intChange(dataList(40)))
            _dataform.cb_supply_time_area5.Checked = Convert.ToBoolean(intChange(dataList(41)))
            _dataform.cb_supply_time_area6.Checked = Convert.ToBoolean(intChange(dataList(42)))
            _dataform.cb_supply_time_area7.Checked = Convert.ToBoolean(intChange(dataList(43)))
            _dataform.cb_supply_time_area8.Checked = Convert.ToBoolean(intChange(dataList(44)))
            _dataform.cb_supply_time_area9.Checked = Convert.ToBoolean(intChange(dataList(45)))
            _dataform.cb_supply_time_area10.Checked = Convert.ToBoolean(intChange(dataList(46)))
            _dataform.cb_supply_time_area11.Checked = Convert.ToBoolean(intChange(dataList(47)))
            _dataform.cb_supply_time_area12.Checked = Convert.ToBoolean(intChange(dataList(48)))
            _dataform.cb_supply_time_area13.Checked = Convert.ToBoolean(intChange(dataList(49)))
            _dataform.cb_supply_time_area14.Checked = Convert.ToBoolean(intChange(dataList(50)))
            _dataform.cb_supply_time_area15.Checked = Convert.ToBoolean(intChange(dataList(51)))
            _dataform.cb_supply_time_area16.Checked = Convert.ToBoolean(intChange(dataList(52)))
            _dataform.cb_supply_time_area17.Checked = Convert.ToBoolean(intChange(dataList(53)))
            _dataform.cb_supply_time_area18.Checked = Convert.ToBoolean(intChange(dataList(54)))
            _dataform.cb_supply_time_area19.Checked = Convert.ToBoolean(intChange(dataList(55)))
            _dataform.cb_supply_time_area20.Checked = Convert.ToBoolean(intChange(dataList(56)))
            
            _dataform.label_supply_Amount1.Text = dataList(57)
            _dataform.label_supply_Amount2.Text = dataList(58)
            _dataform.label_supply_Amount3.Text = dataList(59)
            _dataform.label_supply_Amount4.Text = dataList(60)
            _dataform.label_supply_Amount5.Text = dataList(61)
            _dataform.label_supply_Amount6.Text = dataList(62)
            _dataform.label_supply_Amount7.Text = dataList(63)
            _dataform.label_supply_Amount8.Text = dataList(64)
            _dataform.label_supply_Amount9.Text = dataList(65)
            _dataform.label_supply_Amount10.Text = dataList(66)
            _dataform.label_supply_Amount11.Text = dataList(67)
            _dataform.label_supply_Amount12.Text = dataList(68)
            _dataform.label_supply_Amount13.Text = dataList(69)
            _dataform.label_supply_Amount14.Text = dataList(70)
            _dataform.label_supply_Amount15.Text = dataList(71)
            _dataform.label_supply_Amount16.Text = dataList(72)
            _dataform.label_supply_Amount17.Text = dataList(73)
            _dataform.label_supply_Amount18.Text = dataList(74)
            _dataform.label_supply_Amount19.Text = dataList(75)
            _dataform.label_supply_Amount20.Text = dataList(76)
      
            _dataform.cb_onlyWater_1.Checked = Convert.ToBoolean(intChange(dataList(77)))
            _dataform.cb_onlyWater_2.Checked = Convert.ToBoolean(intChange(dataList(78)))
            _dataform.cb_onlyWater_3.Checked = Convert.ToBoolean(intChange(dataList(79)))
            _dataform.cb_onlyWater_4.Checked = Convert.ToBoolean(intChange(dataList(80)))
            _dataform.cb_onlyWater_5.Checked = Convert.ToBoolean(intChange(dataList(81)))
            _dataform.cb_onlyWater_6.Checked = Convert.ToBoolean(intChange(dataList(82)))
            _dataform.cb_onlyWater_7.Checked = Convert.ToBoolean(intChange(dataList(83)))
            _dataform.cb_onlyWater_8.Checked = Convert.ToBoolean(intChange(dataList(84)))
            _dataform.cb_onlyWater_9.Checked = Convert.ToBoolean(intChange(dataList(85)))
            _dataform.cb_onlyWater_10.Checked = Convert.ToBoolean(intChange(dataList(86)))
            _dataform.cb_onlyWater_11.Checked = Convert.ToBoolean(intChange(dataList(87)))
            _dataform.cb_onlyWater_12.Checked = Convert.ToBoolean(intChange(dataList(88)))
            _dataform.cb_onlyWater_13.Checked = Convert.ToBoolean(intChange(dataList(89)))
            _dataform.cb_onlyWater_14.Checked = Convert.ToBoolean(intChange(dataList(90)))
            _dataform.cb_onlyWater_15.Checked = Convert.ToBoolean(intChange(dataList(91)))
            _dataform.cb_onlyWater_16.Checked = Convert.ToBoolean(intChange(dataList(92)))
            _dataform.cb_onlyWater_17.Checked = Convert.ToBoolean(intChange(dataList(93)))
            _dataform.cb_onlyWater_18.Checked = Convert.ToBoolean(intChange(dataList(94)))
            _dataform.cb_onlyWater_19.Checked = Convert.ToBoolean(intChange(dataList(95)))
            _dataform.cb_onlyWater_20.Checked = Convert.ToBoolean(intChange(dataList(96)))

            _dataform.cb_supply_time_area1_2.Checked = Convert.ToBoolean(intChange(dataList(97)))
            _dataform.cb_supply_time_area2_2.Checked = Convert.ToBoolean(intChange(dataList(98)))
            _dataform.cb_supply_time_area3_2.Checked = Convert.ToBoolean(intChange(dataList(99)))
            _dataform.cb_supply_time_area4_2.Checked = Convert.ToBoolean(intChange(dataList(100)))
            _dataform.cb_supply_time_area5_2.Checked = Convert.ToBoolean(intChange(dataList(101)))
            _dataform.cb_supply_time_area6_2.Checked = Convert.ToBoolean(intChange(dataList(102)))
            _dataform.cb_supply_time_area7_2.Checked = Convert.ToBoolean(intChange(dataList(103)))
            _dataform.cb_supply_time_area8_2.Checked = Convert.ToBoolean(intChange(dataList(104)))
            _dataform.cb_supply_time_area9_2.Checked = Convert.ToBoolean(intChange(dataList(105)))
            _dataform.cb_supply_time_area10_2.Checked = Convert.ToBoolean(intChange(dataList(106)))
            _dataform.cb_supply_time_area11_2.Checked = Convert.ToBoolean(intChange(dataList(107)))
            _dataform.cb_supply_time_area12_2.Checked = Convert.ToBoolean(intChange(dataList(108)))
            _dataform.cb_supply_time_area13_2.Checked = Convert.ToBoolean(intChange(dataList(109)))
            _dataform.cb_supply_time_area14_2.Checked = Convert.ToBoolean(intChange(dataList(110)))
            _dataform.cb_supply_time_area15_2.Checked = Convert.ToBoolean(intChange(dataList(111)))
            _dataform.cb_supply_time_area16_2.Checked = Convert.ToBoolean(intChange(dataList(112)))
            _dataform.cb_supply_time_area17_2.Checked = Convert.ToBoolean(intChange(dataList(113)))
            _dataform.cb_supply_time_area18_2.Checked = Convert.ToBoolean(intChange(dataList(114)))
            _dataform.cb_supply_time_area19_2.Checked = Convert.ToBoolean(intChange(dataList(115)))
            _dataform.cb_supply_time_area20_2.Checked = Convert.ToBoolean(intChange(dataList(116)))

            _dataform.label_supply_Amount1_2.Text = dataList(117)
            _dataform.label_supply_Amount2_2.Text = dataList(118)
            _dataform.label_supply_Amount3_2.Text = dataList(119)
            _dataform.label_supply_Amount4_2.Text = dataList(120)
            _dataform.label_supply_Amount5_2.Text = dataList(121)
            _dataform.label_supply_Amount6_2.Text = dataList(122)
            _dataform.label_supply_Amount7_2.Text = dataList(123)
            _dataform.label_supply_Amount8_2.Text = dataList(124)
            _dataform.label_supply_Amount9_2.Text = dataList(125)
            _dataform.label_supply_Amount10_2.Text = dataList(126)
            _dataform.label_supply_Amount11_2.Text = dataList(127)
            _dataform.label_supply_Amount12_2.Text = dataList(128)
            _dataform.label_supply_Amount13_2.Text = dataList(129)
            _dataform.label_supply_Amount14_2.Text = dataList(130)
            _dataform.label_supply_Amount15_2.Text = dataList(131)
            _dataform.label_supply_Amount16_2.Text = dataList(132)
            _dataform.label_supply_Amount17_2.Text = dataList(133)
            _dataform.label_supply_Amount18_2.Text = dataList(134)
            _dataform.label_supply_Amount19_2.Text = dataList(135)
            _dataform.label_supply_Amount20_2.Text = dataList(136)

            _dataform.cb_onlyWater_1_2.Checked = Convert.ToBoolean(intChange(dataList(137)))
            _dataform.cb_onlyWater_2_2.Checked = Convert.ToBoolean(intChange(dataList(138)))
            _dataform.cb_onlyWater_3_2.Checked = Convert.ToBoolean(intChange(dataList(139)))
            _dataform.cb_onlyWater_4_2.Checked = Convert.ToBoolean(intChange(dataList(140)))
            _dataform.cb_onlyWater_5_2.Checked = Convert.ToBoolean(intChange(dataList(141)))
            _dataform.cb_onlyWater_6_2.Checked = Convert.ToBoolean(intChange(dataList(142)))
            _dataform.cb_onlyWater_7_2.Checked = Convert.ToBoolean(intChange(dataList(143)))
            _dataform.cb_onlyWater_8_2.Checked = Convert.ToBoolean(intChange(dataList(144)))
            _dataform.cb_onlyWater_9_2.Checked = Convert.ToBoolean(intChange(dataList(145)))
            _dataform.cb_onlyWater_10_2.Checked = Convert.ToBoolean(intChange(dataList(146)))
            _dataform.cb_onlyWater_11_2.Checked = Convert.ToBoolean(intChange(dataList(147)))
            _dataform.cb_onlyWater_12_2.Checked = Convert.ToBoolean(intChange(dataList(148)))
            _dataform.cb_onlyWater_13_2.Checked = Convert.ToBoolean(intChange(dataList(149)))
            _dataform.cb_onlyWater_14_2.Checked = Convert.ToBoolean(intChange(dataList(150)))
            _dataform.cb_onlyWater_15_2.Checked = Convert.ToBoolean(intChange(dataList(151)))
            _dataform.cb_onlyWater_16_2.Checked = Convert.ToBoolean(intChange(dataList(152)))
            _dataform.cb_onlyWater_17_2.Checked = Convert.ToBoolean(intChange(dataList(153)))
            _dataform.cb_onlyWater_18_2.Checked = Convert.ToBoolean(intChange(dataList(154)))
            _dataform.cb_onlyWater_19_2.Checked = Convert.ToBoolean(intChange(dataList(155)))
            _dataform.cb_onlyWater_20_2.Checked = Convert.ToBoolean(intChange(dataList(156)))
          



            Set_Time1_Setting.dataSave(Global_value.Set_Control_Time_Form)

            PageMove(PageView.SetTime1)
            Viewer_SendToServer2("#SR" + "," + deviceIp + "," + "X" + my_id & ","  + "#RO" + "," + "#T1" + "," + "1" + "," + "$")
        Catch ex As Exception
            Viewer_SendToServer2("#SR" + "," + deviceIp + "," + "X" + my_id & "," + "#RO" + "," + "#T1" + "," + "2" + "," + "$")
            loadError = loadError & ",t1"
        End Try





    End Sub


   


    Private Sub SetTime1_LocalCheckBoxValueSetting()

        '시간제어 공급시간지정
        MODULE1.cb_Set_Time_Supply_Area(0) = Convert.ToBoolean(intChange(dataList(4))) '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(1) = Convert.ToBoolean(intChange(dataList(5))) '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(2) = Convert.ToBoolean(intChange(dataList(6))) '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(3) = Convert.ToBoolean(intChange(dataList(7))) '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(4) = Convert.ToBoolean(intChange(dataList(8))) '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(5) = Convert.ToBoolean(intChange(dataList(9))) '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(6) = Convert.ToBoolean(intChange(dataList(10))) '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(7) = Convert.ToBoolean(intChange(dataList(11))) '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(8) = Convert.ToBoolean(intChange(dataList(12))) '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(9) = Convert.ToBoolean(intChange(dataList(13))) '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(10) = Convert.ToBoolean(intChange(dataList(14))) '공급할 구역
        MODULE1.cb_Set_Time_Supply_Area(11) = Convert.ToBoolean(intChange(dataList(15))) '공급할 구역

        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(0) = Convert.ToBoolean(intChange(dataList(37)))
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(1) = Convert.ToBoolean(intChange(dataList(38)))
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(2) = Convert.ToBoolean(intChange(dataList(39)))
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(3) = Convert.ToBoolean(intChange(dataList(40)))
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(4) = Convert.ToBoolean(intChange(dataList(41)))
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(5) = Convert.ToBoolean(intChange(dataList(42)))
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(6) = Convert.ToBoolean(intChange(dataList(43)))
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(7) = Convert.ToBoolean(intChange(dataList(44)))
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(8) = Convert.ToBoolean(intChange(dataList(45)))
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(9) = Convert.ToBoolean(intChange(dataList(46)))
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(10) = Convert.ToBoolean(intChange(dataList(47)))
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(11) = Convert.ToBoolean(intChange(dataList(48)))
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(12) = Convert.ToBoolean(intChange(dataList(49)))
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(13) = Convert.ToBoolean(intChange(dataList(50)))
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(14) = Convert.ToBoolean(intChange(dataList(51)))
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(15) = Convert.ToBoolean(intChange(dataList(52)))
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(16) = Convert.ToBoolean(intChange(dataList(53)))
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(17) = Convert.ToBoolean(intChange(dataList(54)))
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(18) = Convert.ToBoolean(intChange(dataList(55)))
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(19) = Convert.ToBoolean(intChange(dataList(56)))


        MODULE1.cb_Set_time_onlyWater(0) = Convert.ToBoolean(intChange(dataList(77)))
        MODULE1.cb_Set_time_onlyWater(1) = Convert.ToBoolean(intChange(dataList(78)))
        MODULE1.cb_Set_time_onlyWater(2) = Convert.ToBoolean(intChange(dataList(79)))
        MODULE1.cb_Set_time_onlyWater(3) = Convert.ToBoolean(intChange(dataList(80)))
        MODULE1.cb_Set_time_onlyWater(4) = Convert.ToBoolean(intChange(dataList(81)))
        MODULE1.cb_Set_time_onlyWater(5) = Convert.ToBoolean(intChange(dataList(82)))
        MODULE1.cb_Set_time_onlyWater(6) = Convert.ToBoolean(intChange(dataList(83)))
        MODULE1.cb_Set_time_onlyWater(7) = Convert.ToBoolean(intChange(dataList(84)))
        MODULE1.cb_Set_time_onlyWater(8) = Convert.ToBoolean(intChange(dataList(85)))
        MODULE1.cb_Set_time_onlyWater(9) = Convert.ToBoolean(intChange(dataList(86)))
        MODULE1.cb_Set_time_onlyWater(10) = Convert.ToBoolean(intChange(dataList(87)))
        MODULE1.cb_Set_time_onlyWater(11) = Convert.ToBoolean(intChange(dataList(88)))
        MODULE1.cb_Set_time_onlyWater(12) = Convert.ToBoolean(intChange(dataList(89)))
        MODULE1.cb_Set_time_onlyWater(13) = Convert.ToBoolean(intChange(dataList(90)))
        MODULE1.cb_Set_time_onlyWater(14) = Convert.ToBoolean(intChange(dataList(91)))
        MODULE1.cb_Set_time_onlyWater(15) = Convert.ToBoolean(intChange(dataList(92)))
        MODULE1.cb_Set_time_onlyWater(16) = Convert.ToBoolean(intChange(dataList(93)))
        MODULE1.cb_Set_time_onlyWater(17) = Convert.ToBoolean(intChange(dataList(94)))
        MODULE1.cb_Set_time_onlyWater(18) = Convert.ToBoolean(intChange(dataList(95)))
        MODULE1.cb_Set_time_onlyWater(19) = Convert.ToBoolean(intChange(dataList(96)))



        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(0) = Convert.ToBoolean(intChange(dataList(97)))
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(1) = Convert.ToBoolean(intChange(dataList(98)))
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(2) = Convert.ToBoolean(intChange(dataList(99)))
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(3) = Convert.ToBoolean(intChange(dataList(100)))
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(4) = Convert.ToBoolean(intChange(dataList(101)))
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(5) = Convert.ToBoolean(intChange(dataList(102)))
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(6) = Convert.ToBoolean(intChange(dataList(103)))
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(7) = Convert.ToBoolean(intChange(dataList(104)))
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(8) = Convert.ToBoolean(intChange(dataList(105)))
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(9) = Convert.ToBoolean(intChange(dataList(106)))
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(10) = Convert.ToBoolean(intChange(dataList(107)))
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(11) = Convert.ToBoolean(intChange(dataList(108)))
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(12) = Convert.ToBoolean(intChange(dataList(109)))
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(13) = Convert.ToBoolean(intChange(dataList(110)))
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(14) = Convert.ToBoolean(intChange(dataList(111)))
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(15) = Convert.ToBoolean(intChange(dataList(112)))
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(16) = Convert.ToBoolean(intChange(dataList(113)))
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(17) = Convert.ToBoolean(intChange(dataList(114)))
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(18) = Convert.ToBoolean(intChange(dataList(115)))
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(19) = Convert.ToBoolean(intChange(dataList(116)))


        MODULE1.cb_Set_time_onlyWater_2(0) = Convert.ToBoolean(intChange(dataList(137)))
        MODULE1.cb_Set_time_onlyWater_2(1) = Convert.ToBoolean(intChange(dataList(138)))
        MODULE1.cb_Set_time_onlyWater_2(2) = Convert.ToBoolean(intChange(dataList(139)))
        MODULE1.cb_Set_time_onlyWater_2(3) = Convert.ToBoolean(intChange(dataList(140)))
        MODULE1.cb_Set_time_onlyWater_2(4) = Convert.ToBoolean(intChange(dataList(141)))
        MODULE1.cb_Set_time_onlyWater_2(5) = Convert.ToBoolean(intChange(dataList(142)))
        MODULE1.cb_Set_time_onlyWater_2(6) = Convert.ToBoolean(intChange(dataList(143)))
        MODULE1.cb_Set_time_onlyWater_2(7) = Convert.ToBoolean(intChange(dataList(144)))
        MODULE1.cb_Set_time_onlyWater_2(8) = Convert.ToBoolean(intChange(dataList(145)))
        MODULE1.cb_Set_time_onlyWater_2(9) = Convert.ToBoolean(intChange(dataList(146)))
        MODULE1.cb_Set_time_onlyWater_2(10) = Convert.ToBoolean(intChange(dataList(147)))
        MODULE1.cb_Set_time_onlyWater_2(11) = Convert.ToBoolean(intChange(dataList(148)))
        MODULE1.cb_Set_time_onlyWater_2(12) = Convert.ToBoolean(intChange(dataList(149)))
        MODULE1.cb_Set_time_onlyWater_2(13) = Convert.ToBoolean(intChange(dataList(150)))
        MODULE1.cb_Set_time_onlyWater_2(14) = Convert.ToBoolean(intChange(dataList(151)))
        MODULE1.cb_Set_time_onlyWater_2(15) = Convert.ToBoolean(intChange(dataList(152)))
        MODULE1.cb_Set_time_onlyWater_2(16) = Convert.ToBoolean(intChange(dataList(153)))
        MODULE1.cb_Set_time_onlyWater_2(17) = Convert.ToBoolean(intChange(dataList(154)))
        MODULE1.cb_Set_time_onlyWater_2(18) = Convert.ToBoolean(intChange(dataList(155)))
        MODULE1.cb_Set_time_onlyWater_2(19) = Convert.ToBoolean(intChange(dataList(156)))


        MODULE1.cb_Set_Time_Supply_SupplySettingCheck = Convert.ToBoolean(intChange(dataList(16)))


    End Sub

    Private Sub SetTime1_LocalLabelValueSetting()

        MODULE1.label_Set_Time_SupplyTime_TimeSetting(0) = Convert.ToInt32(dataList(17).Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(1) = Convert.ToInt32(dataList(18).Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(2) = Convert.ToInt32(dataList(19).Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(3) = Convert.ToInt32(dataList(20).Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(4) = Convert.ToInt32(dataList(21).Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(5) = Convert.ToInt32(dataList(22).Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(6) = Convert.ToInt32(dataList(23).Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(7) = Convert.ToInt32(dataList(24).Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(8) = Convert.ToInt32(dataList(25).Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(9) = Convert.ToInt32(dataList(26).Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(10) = Convert.ToInt32(dataList(27).Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(11) = Convert.ToInt32(dataList(28).Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(12) = Convert.ToInt32(dataList(29).Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(13) = Convert.ToInt32(dataList(30).Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(14) = Convert.ToInt32(dataList(31).Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(15) = Convert.ToInt32(dataList(32).Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(16) = Convert.ToInt32(dataList(33).Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(17) = Convert.ToInt32(dataList(34).Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(18) = Convert.ToInt32(dataList(35).Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(19) = Convert.ToInt32(dataList(36).Replace(":", ""))
    



        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(0) = Convert.ToInt32(dataList(57))
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(1) = Convert.ToInt32(dataList(58))
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(2) = Convert.ToInt32(dataList(59))
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(3) = Convert.ToInt32(dataList(60))
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(4) = Convert.ToInt32(dataList(61))
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(5) = Convert.ToInt32(dataList(62))
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(6) = Convert.ToInt32(dataList(63))
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(7) = Convert.ToInt32(dataList(64))
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(8) = Convert.ToInt32(dataList(65))
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(9) = Convert.ToInt32(dataList(66))
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(10) = Convert.ToInt32(dataList(67))
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(11) = Convert.ToInt32(dataList(68))
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(12) = Convert.ToInt32(dataList(69))
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(13) = Convert.ToInt32(dataList(70))
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(14) = Convert.ToInt32(dataList(71))
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(15) = Convert.ToInt32(dataList(72))
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(16) = Convert.ToInt32(dataList(73))
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(17) = Convert.ToInt32(dataList(74))
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(18) = Convert.ToInt32(dataList(75))
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(19) = Convert.ToInt32(dataList(76))

        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(0) = Convert.ToInt32(dataList(117))
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(1) = Convert.ToInt32(dataList(118))
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(2) = Convert.ToInt32(dataList(119))
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(3) = Convert.ToInt32(dataList(120))
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(4) = Convert.ToInt32(dataList(121))
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(5) = Convert.ToInt32(dataList(122))
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(6) = Convert.ToInt32(dataList(123))
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(7) = Convert.ToInt32(dataList(124))
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(8) = Convert.ToInt32(dataList(125))
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(9) = Convert.ToInt32(dataList(126))
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(10) = Convert.ToInt32(dataList(127))
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(11) = Convert.ToInt32(dataList(128))
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(12) = Convert.ToInt32(dataList(129))
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(13) = Convert.ToInt32(dataList(130))
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(14) = Convert.ToInt32(dataList(131))
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(15) = Convert.ToInt32(dataList(132))
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(16) = Convert.ToInt32(dataList(133))
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(17) = Convert.ToInt32(dataList(134))
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(18) = Convert.ToInt32(dataList(135))
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(19) = Convert.ToInt32(dataList(136))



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

    Sub DataSave(ByVal form As Set_Control_Time, ByVal code As String)
        Dim s_msg As String



        _dataform = form

        s_msg = SendDataSetting(code)

        Viewer_send(s_msg)



    End Sub



    Function SendDataSetting(ByVal code As String)
        Dim sendData As String
        sendData = code & ","
        sendData += deviceIp & ","
        sendData += "X" + my_id & ","
        sendData += "#RC" & ","
        sendData += "#T1" & ","


        sendData += Convert.ToInt32(_dataform.cb_supply_area1.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_area2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_area3.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_area4.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_area5.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_area6.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_area7.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_area8.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_area9.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_area10.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_area11.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_area12.Checked) & ","

        sendData += Convert.ToInt32(_dataform.cb_supply_AmountControl.Checked) & ","

        sendData += _dataform.label_supply_stime1.Text & ","
        sendData += _dataform.label_supply_stime2.Text & ","
        sendData += _dataform.label_supply_stime3.Text & ","
        sendData += _dataform.label_supply_stime4.Text & ","
        sendData += _dataform.label_supply_stime5.Text & ","
        sendData += _dataform.label_supply_stime6.Text & ","
        sendData += _dataform.label_supply_stime7.Text & ","
        sendData += _dataform.label_supply_stime8.Text & ","
        sendData += _dataform.label_supply_stime9.Text & ","
        sendData += _dataform.label_supply_stime10.Text & ","
        sendData += _dataform.label_supply_stime11.Text & ","
        sendData += _dataform.label_supply_stime12.Text & ","
        sendData += _dataform.label_supply_stime13.Text & ","
        sendData += _dataform.label_supply_stime14.Text & ","
        sendData += _dataform.label_supply_stime15.Text & ","
        sendData += _dataform.label_supply_stime16.Text & ","
        sendData += _dataform.label_supply_stime17.Text & ","
        sendData += _dataform.label_supply_stime18.Text & ","
        sendData += _dataform.label_supply_stime19.Text & ","
        sendData += _dataform.label_supply_stime20.Text & ","

        sendData += Convert.ToInt32(_dataform.cb_supply_time_area1.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_time_area2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_time_area3.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_time_area4.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_time_area5.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_time_area6.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_time_area7.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_time_area8.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_time_area9.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_time_area10.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_time_area11.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_time_area12.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_time_area13.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_time_area14.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_time_area15.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_time_area16.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_time_area17.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_time_area18.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_time_area19.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_time_area20.Checked) & ","

        sendData += _dataform.label_supply_Amount1.Text & ","
        sendData += _dataform.label_supply_Amount2.Text & ","
        sendData += _dataform.label_supply_Amount3.Text & ","
        sendData += _dataform.label_supply_Amount4.Text & ","
        sendData += _dataform.label_supply_Amount5.Text & ","
        sendData += _dataform.label_supply_Amount6.Text & ","
        sendData += _dataform.label_supply_Amount7.Text & ","
        sendData += _dataform.label_supply_Amount8.Text & ","
        sendData += _dataform.label_supply_Amount9.Text & ","
        sendData += _dataform.label_supply_Amount10.Text & ","
        sendData += _dataform.label_supply_Amount11.Text & ","
        sendData += _dataform.label_supply_Amount12.Text & ","
        sendData += _dataform.label_supply_Amount13.Text & ","
        sendData += _dataform.label_supply_Amount14.Text & ","
        sendData += _dataform.label_supply_Amount15.Text & ","
        sendData += _dataform.label_supply_Amount16.Text & ","
        sendData += _dataform.label_supply_Amount17.Text & ","
        sendData += _dataform.label_supply_Amount18.Text & ","
        sendData += _dataform.label_supply_Amount19.Text & ","
        sendData += _dataform.label_supply_Amount20.Text & ","

        sendData += Convert.ToInt32(_dataform.cb_onlyWater_1.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_onlyWater_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_onlyWater_3.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_onlyWater_4.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_onlyWater_5.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_onlyWater_6.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_onlyWater_7.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_onlyWater_8.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_onlyWater_9.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_onlyWater_10.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_onlyWater_11.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_onlyWater_12.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_onlyWater_13.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_onlyWater_14.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_onlyWater_15.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_onlyWater_16.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_onlyWater_17.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_onlyWater_18.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_onlyWater_19.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_onlyWater_20.Checked) & ","

        sendData += Convert.ToInt32(_dataform.cb_supply_time_area1_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_time_area2_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_time_area3_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_time_area4_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_time_area5_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_time_area6_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_time_area7_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_time_area8_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_time_area9_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_time_area10_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_time_area11_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_time_area12_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_time_area13_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_time_area14_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_time_area15_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_time_area16_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_time_area17_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_time_area18_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_time_area19_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_supply_time_area20_2.Checked) & ","

        sendData += _dataform.label_supply_Amount1_2.Text & ","
        sendData += _dataform.label_supply_Amount2_2.Text & ","
        sendData += _dataform.label_supply_Amount3_2.Text & ","
        sendData += _dataform.label_supply_Amount4_2.Text & ","
        sendData += _dataform.label_supply_Amount5_2.Text & ","
        sendData += _dataform.label_supply_Amount6_2.Text & ","
        sendData += _dataform.label_supply_Amount7_2.Text & ","
        sendData += _dataform.label_supply_Amount8_2.Text & ","
        sendData += _dataform.label_supply_Amount9_2.Text & ","
        sendData += _dataform.label_supply_Amount10_2.Text & ","
        sendData += _dataform.label_supply_Amount11_2.Text & ","
        sendData += _dataform.label_supply_Amount12_2.Text & ","
        sendData += _dataform.label_supply_Amount13_2.Text & ","
        sendData += _dataform.label_supply_Amount14_2.Text & ","
        sendData += _dataform.label_supply_Amount15_2.Text & ","
        sendData += _dataform.label_supply_Amount16_2.Text & ","
        sendData += _dataform.label_supply_Amount17_2.Text & ","
        sendData += _dataform.label_supply_Amount18_2.Text & ","
        sendData += _dataform.label_supply_Amount19_2.Text & ","
        sendData += _dataform.label_supply_Amount20_2.Text & ","

        sendData += Convert.ToInt32(_dataform.cb_onlyWater_1_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_onlyWater_2_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_onlyWater_3_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_onlyWater_4_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_onlyWater_5_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_onlyWater_6_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_onlyWater_7_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_onlyWater_8_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_onlyWater_9_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_onlyWater_10_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_onlyWater_11_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_onlyWater_12_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_onlyWater_13_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_onlyWater_14_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_onlyWater_15_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_onlyWater_16_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_onlyWater_17_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_onlyWater_18_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_onlyWater_19_2.Checked) & ","
        sendData += Convert.ToInt32(_dataform.cb_onlyWater_20_2.Checked) & ","


        Return sendData
    End Function

End Module



