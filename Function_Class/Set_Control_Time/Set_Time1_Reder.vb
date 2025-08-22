Public Module Set_Time1_Reder
    Dim dataPointList As Dictionary(Of String, Integer) = New Dictionary(Of String, Integer)
    Dim dataList() As String
    Dim _dataform As Set_Control_Time
    Dim index As Integer = 12


    Sub Set_Time1_Reder_Init()

        dataPointList.Add("cb_supply_area1", 0)
        dataPointList.Add("cb_supply_area2", 1)
        dataPointList.Add("cb_supply_area3", 2)
        dataPointList.Add("cb_supply_area4", 3)
        dataPointList.Add("cb_supply_area5", 4)
        dataPointList.Add("cb_supply_area6", 5)
        dataPointList.Add("cb_supply_area7", 6)
        dataPointList.Add("cb_supply_area8", 7)
        dataPointList.Add("cb_supply_area9", 8)
        dataPointList.Add("cb_supply_area10", 9)
        dataPointList.Add("cb_supply_area11", 10)
        dataPointList.Add("cb_supply_area12", 11)

        dataPointList.Add("cb_supply_AmountControl", 12)


        Dim data As Integer = 12
        For i As Integer = 1 To 20
            Dim value As String = "cb_supply_time_area" + i.ToString
            dataPointList.Add(value, IndexValue())
        Next

 

        For i As Integer = 1 To 20
            Dim value As String = "lable_supply_stime" + i.ToString
            dataPointList.Add(value, IndexValue())
        Next


    

        For i As Integer = 1 To 20
            Dim value As String = "lable_supply_Amount" + i.ToString
            dataPointList.Add(value, IndexValue())
        Next

        For i As Integer = 1 To 20
            Dim value As String = "cb_onlyWater" + i.ToString
            dataPointList.Add(value, IndexValue())
        Next
   
        For i As Integer = 1 To 20
            Dim value As String = "cb_supply_time_area" + i.ToString + "_2"
            dataPointList.Add(value, IndexValue())
        Next

        For i As Integer = 1 To 20
            Dim value As String = "lable_supply_Amount" + i.ToString + "_2"
            dataPointList.Add(value, IndexValue())
        Next

        For i As Integer = 1 To 20
            Dim value As String = "cb_onlyWater" + i.ToString + "_2"
            dataPointList.Add(value, IndexValue())
        Next

        data = 0


    End Sub


    Sub DataLoad(ByVal form As Set_Control_Time, ByVal path As String)

        _dataform = form
        Dim data As String = Funtion_FileIO.File_Load(Main, path)
        If data = "" Then
            loadError = loadError & ",t1"
            Return
        End If
        dataList = data.Split(",")
        '

        Try
            Set_Time1_Reder_Init()
            SetTime1_LocalLabelValueLoad()
            SetTime1_LocalCheckBoxValueLoad()

            _dataform.cb_supply_area1.Checked = EtcFuntion.String_Check(DataValue("cb_supply_area1"), NullCheckList.checkBox)
            _dataform.cb_supply_area2.Checked = EtcFuntion.String_Check(DataValue("cb_supply_area2"), NullCheckList.checkBox)
            _dataform.cb_supply_area3.Checked = EtcFuntion.String_Check(DataValue("cb_supply_area3"), NullCheckList.checkBox)
            _dataform.cb_supply_area4.Checked = EtcFuntion.String_Check(DataValue("cb_supply_area4"), NullCheckList.checkBox)
            _dataform.cb_supply_area5.Checked = EtcFuntion.String_Check(DataValue("cb_supply_area5"), NullCheckList.checkBox)
            _dataform.cb_supply_area6.Checked = EtcFuntion.String_Check(DataValue("cb_supply_area6"), NullCheckList.checkBox)
            _dataform.cb_supply_area7.Checked = EtcFuntion.String_Check(DataValue("cb_supply_area7"), NullCheckList.checkBox)
            _dataform.cb_supply_area8.Checked = EtcFuntion.String_Check(DataValue("cb_supply_area8"), NullCheckList.checkBox)
            _dataform.cb_supply_area9.Checked = EtcFuntion.String_Check(DataValue("cb_supply_area9"), NullCheckList.checkBox)
            _dataform.cb_supply_area10.Checked = EtcFuntion.String_Check(DataValue("cb_supply_area10"), NullCheckList.checkBox)
            _dataform.cb_supply_area11.Checked = EtcFuntion.String_Check(DataValue("cb_supply_area11"), NullCheckList.checkBox)
            _dataform.cb_supply_area12.Checked = EtcFuntion.String_Check(DataValue("cb_supply_area12"), NullCheckList.checkBox)

            _dataform.cb_supply_AmountControl.Checked = EtcFuntion.String_Check(DataValue("cb_supply_AmountControl"), NullCheckList.checkBox)


            _dataform.cb_supply_time_area1.Checked = EtcFuntion.String_Check(DataValue("cb_supply_time_area1"), NullCheckList.checkBox)
            _dataform.cb_supply_time_area2.Checked = EtcFuntion.String_Check(DataValue("cb_supply_time_area2"), NullCheckList.checkBox)
            _dataform.cb_supply_time_area3.Checked = EtcFuntion.String_Check(DataValue("cb_supply_time_area3"), NullCheckList.checkBox)
            _dataform.cb_supply_time_area4.Checked = EtcFuntion.String_Check(DataValue("cb_supply_time_area4"), NullCheckList.checkBox)
            _dataform.cb_supply_time_area5.Checked = EtcFuntion.String_Check(DataValue("cb_supply_time_area5"), NullCheckList.checkBox)
            _dataform.cb_supply_time_area6.Checked = EtcFuntion.String_Check(DataValue("cb_supply_time_area6"), NullCheckList.checkBox)
            _dataform.cb_supply_time_area7.Checked = EtcFuntion.String_Check(DataValue("cb_supply_time_area7"), NullCheckList.checkBox)
            _dataform.cb_supply_time_area8.Checked = EtcFuntion.String_Check(DataValue("cb_supply_time_area8"), NullCheckList.checkBox)
            _dataform.cb_supply_time_area9.Checked = EtcFuntion.String_Check(DataValue("cb_supply_time_area9"), NullCheckList.checkBox)
            _dataform.cb_supply_time_area10.Checked = EtcFuntion.String_Check(DataValue("cb_supply_time_area10"), NullCheckList.checkBox)
            _dataform.cb_supply_time_area11.Checked = EtcFuntion.String_Check(DataValue("cb_supply_time_area11"), NullCheckList.checkBox)
            _dataform.cb_supply_time_area12.Checked = EtcFuntion.String_Check(DataValue("cb_supply_time_area12"), NullCheckList.checkBox)
            _dataform.cb_supply_time_area13.Checked = EtcFuntion.String_Check(DataValue("cb_supply_time_area13"), NullCheckList.checkBox)
            _dataform.cb_supply_time_area14.Checked = EtcFuntion.String_Check(DataValue("cb_supply_time_area14"), NullCheckList.checkBox)
            _dataform.cb_supply_time_area15.Checked = EtcFuntion.String_Check(DataValue("cb_supply_time_area15"), NullCheckList.checkBox)
            _dataform.cb_supply_time_area16.Checked = EtcFuntion.String_Check(DataValue("cb_supply_time_area16"), NullCheckList.checkBox)
            _dataform.cb_supply_time_area17.Checked = EtcFuntion.String_Check(DataValue("cb_supply_time_area17"), NullCheckList.checkBox)
            _dataform.cb_supply_time_area18.Checked = EtcFuntion.String_Check(DataValue("cb_supply_time_area18"), NullCheckList.checkBox)
            _dataform.cb_supply_time_area19.Checked = EtcFuntion.String_Check(DataValue("cb_supply_time_area19"), NullCheckList.checkBox)
            _dataform.cb_supply_time_area20.Checked = EtcFuntion.String_Check(DataValue("cb_supply_time_area20"), NullCheckList.checkBox)
 

            _dataform.label_supply_stime1.Text = EtcFuntion.String_Check(DataValue("lable_supply_stime1"), NullCheckList.text)
            _dataform.label_supply_stime2.Text = EtcFuntion.String_Check(DataValue("lable_supply_stime2"), NullCheckList.text)
            _dataform.label_supply_stime3.Text = EtcFuntion.String_Check(DataValue("lable_supply_stime3"), NullCheckList.text)
            _dataform.label_supply_stime4.Text = EtcFuntion.String_Check(DataValue("lable_supply_stime4"), NullCheckList.text)
            _dataform.label_supply_stime5.Text = EtcFuntion.String_Check(DataValue("lable_supply_stime5"), NullCheckList.text)
            _dataform.label_supply_stime6.Text = EtcFuntion.String_Check(DataValue("lable_supply_stime6"), NullCheckList.text)
            _dataform.label_supply_stime7.Text = EtcFuntion.String_Check(DataValue("lable_supply_stime7"), NullCheckList.text)
            _dataform.label_supply_stime8.Text = EtcFuntion.String_Check(DataValue("lable_supply_stime8"), NullCheckList.text)
            _dataform.label_supply_stime9.Text = EtcFuntion.String_Check(DataValue("lable_supply_stime9"), NullCheckList.text)
            _dataform.label_supply_stime10.Text = EtcFuntion.String_Check(DataValue("lable_supply_stime10"), NullCheckList.text)
            _dataform.label_supply_stime11.Text = EtcFuntion.String_Check(DataValue("lable_supply_stime11"), NullCheckList.text)
            _dataform.label_supply_stime12.Text = EtcFuntion.String_Check(DataValue("lable_supply_stime12"), NullCheckList.text)
            _dataform.label_supply_stime13.Text = EtcFuntion.String_Check(DataValue("lable_supply_stime13"), NullCheckList.text)
            _dataform.label_supply_stime14.Text = EtcFuntion.String_Check(DataValue("lable_supply_stime14"), NullCheckList.text)
            _dataform.label_supply_stime15.Text = EtcFuntion.String_Check(DataValue("lable_supply_stime15"), NullCheckList.text)
            _dataform.label_supply_stime16.Text = EtcFuntion.String_Check(DataValue("lable_supply_stime16"), NullCheckList.text)
            _dataform.label_supply_stime17.Text = EtcFuntion.String_Check(DataValue("lable_supply_stime17"), NullCheckList.text)
            _dataform.label_supply_stime18.Text = EtcFuntion.String_Check(DataValue("lable_supply_stime18"), NullCheckList.text)
            _dataform.label_supply_stime19.Text = EtcFuntion.String_Check(DataValue("lable_supply_stime19"), NullCheckList.text)
            _dataform.label_supply_stime20.Text = EtcFuntion.String_Check(DataValue("lable_supply_stime20"), NullCheckList.text)
       

            _dataform.label_supply_Amount1.Text = EtcFuntion.String_Check(DataValue("lable_supply_Amount1"), NullCheckList.intValue)
            _dataform.label_supply_Amount2.Text = EtcFuntion.String_Check(DataValue("lable_supply_Amount2"), NullCheckList.intValue)
            _dataform.label_supply_Amount3.Text = EtcFuntion.String_Check(DataValue("lable_supply_Amount3"), NullCheckList.intValue)
            _dataform.label_supply_Amount4.Text = EtcFuntion.String_Check(DataValue("lable_supply_Amount4"), NullCheckList.intValue)
            _dataform.label_supply_Amount5.Text = EtcFuntion.String_Check(DataValue("lable_supply_Amount5"), NullCheckList.intValue)
            _dataform.label_supply_Amount6.Text = EtcFuntion.String_Check(DataValue("lable_supply_Amount6"), NullCheckList.intValue)
            _dataform.label_supply_Amount7.Text = EtcFuntion.String_Check(DataValue("lable_supply_Amount7"), NullCheckList.intValue)
            _dataform.label_supply_Amount8.Text = EtcFuntion.String_Check(DataValue("lable_supply_Amount8"), NullCheckList.intValue)
            _dataform.label_supply_Amount9.Text = EtcFuntion.String_Check(DataValue("lable_supply_Amount9"), NullCheckList.intValue)
            _dataform.label_supply_Amount10.Text = EtcFuntion.String_Check(DataValue("lable_supply_Amount10"), NullCheckList.intValue)
            _dataform.label_supply_Amount11.Text = EtcFuntion.String_Check(DataValue("lable_supply_Amount11"), NullCheckList.intValue)
            _dataform.label_supply_Amount12.Text = EtcFuntion.String_Check(DataValue("lable_supply_Amount12"), NullCheckList.intValue)
            _dataform.label_supply_Amount13.Text = EtcFuntion.String_Check(DataValue("lable_supply_Amount13"), NullCheckList.intValue)
            _dataform.label_supply_Amount14.Text = EtcFuntion.String_Check(DataValue("lable_supply_Amount14"), NullCheckList.intValue)
            _dataform.label_supply_Amount15.Text = EtcFuntion.String_Check(DataValue("lable_supply_Amount15"), NullCheckList.intValue)
            _dataform.label_supply_Amount16.Text = EtcFuntion.String_Check(DataValue("lable_supply_Amount16"), NullCheckList.intValue)
            _dataform.label_supply_Amount17.Text = EtcFuntion.String_Check(DataValue("lable_supply_Amount17"), NullCheckList.intValue)
            _dataform.label_supply_Amount18.Text = EtcFuntion.String_Check(DataValue("lable_supply_Amount18"), NullCheckList.intValue)
            _dataform.label_supply_Amount19.Text = EtcFuntion.String_Check(DataValue("lable_supply_Amount19"), NullCheckList.intValue)
            _dataform.label_supply_Amount20.Text = EtcFuntion.String_Check(DataValue("lable_supply_Amount20"), NullCheckList.intValue)
 

            _dataform.cb_onlyWater_1.Checked = EtcFuntion.String_Check(DataValue("cb_onlyWater1"), NullCheckList.checkBox)
            _dataform.cb_onlyWater_2.Checked = EtcFuntion.String_Check(DataValue("cb_onlyWater2"), NullCheckList.checkBox)
            _dataform.cb_onlyWater_3.Checked = EtcFuntion.String_Check(DataValue("cb_onlyWater3"), NullCheckList.checkBox)
            _dataform.cb_onlyWater_4.Checked = EtcFuntion.String_Check(DataValue("cb_onlyWater4"), NullCheckList.checkBox)
            _dataform.cb_onlyWater_5.Checked = EtcFuntion.String_Check(DataValue("cb_onlyWater5"), NullCheckList.checkBox)
            _dataform.cb_onlyWater_6.Checked = EtcFuntion.String_Check(DataValue("cb_onlyWater6"), NullCheckList.checkBox)
            _dataform.cb_onlyWater_7.Checked = EtcFuntion.String_Check(DataValue("cb_onlyWater7"), NullCheckList.checkBox)
            _dataform.cb_onlyWater_8.Checked = EtcFuntion.String_Check(DataValue("cb_onlyWater8"), NullCheckList.checkBox)
            _dataform.cb_onlyWater_9.Checked = EtcFuntion.String_Check(DataValue("cb_onlyWater9"), NullCheckList.checkBox)
            _dataform.cb_onlyWater_10.Checked = EtcFuntion.String_Check(DataValue("cb_onlyWater10"), NullCheckList.checkBox)
            _dataform.cb_onlyWater_11.Checked = EtcFuntion.String_Check(DataValue("cb_onlyWater11"), NullCheckList.checkBox)
            _dataform.cb_onlyWater_12.Checked = EtcFuntion.String_Check(DataValue("cb_onlyWater12"), NullCheckList.checkBox)
            _dataform.cb_onlyWater_13.Checked = EtcFuntion.String_Check(DataValue("cb_onlyWater13"), NullCheckList.checkBox)
            _dataform.cb_onlyWater_14.Checked = EtcFuntion.String_Check(DataValue("cb_onlyWater14"), NullCheckList.checkBox)
            _dataform.cb_onlyWater_15.Checked = EtcFuntion.String_Check(DataValue("cb_onlyWater15"), NullCheckList.checkBox)
            _dataform.cb_onlyWater_16.Checked = EtcFuntion.String_Check(DataValue("cb_onlyWater16"), NullCheckList.checkBox)
            _dataform.cb_onlyWater_17.Checked = EtcFuntion.String_Check(DataValue("cb_onlyWater17"), NullCheckList.checkBox)
            _dataform.cb_onlyWater_18.Checked = EtcFuntion.String_Check(DataValue("cb_onlyWater18"), NullCheckList.checkBox)
            _dataform.cb_onlyWater_19.Checked = EtcFuntion.String_Check(DataValue("cb_onlyWater19"), NullCheckList.checkBox)
            _dataform.cb_onlyWater_20.Checked = EtcFuntion.String_Check(DataValue("cb_onlyWater20"), NullCheckList.checkBox)
       
            
            _dataform.cb_supply_time_area1_2.Checked = EtcFuntion.String_Check(DataValue("cb_supply_time_area1_2"), NullCheckList.checkBox)
            _dataform.cb_supply_time_area2_2.Checked = EtcFuntion.String_Check(DataValue("cb_supply_time_area2_2"), NullCheckList.checkBox)
            _dataform.cb_supply_time_area3_2.Checked = EtcFuntion.String_Check(DataValue("cb_supply_time_area3_2"), NullCheckList.checkBox)
            _dataform.cb_supply_time_area4_2.Checked = EtcFuntion.String_Check(DataValue("cb_supply_time_area4_2"), NullCheckList.checkBox)
            _dataform.cb_supply_time_area5_2.Checked = EtcFuntion.String_Check(DataValue("cb_supply_time_area5_2"), NullCheckList.checkBox)
            _dataform.cb_supply_time_area6_2.Checked = EtcFuntion.String_Check(DataValue("cb_supply_time_area6_2"), NullCheckList.checkBox)
            _dataform.cb_supply_time_area7_2.Checked = EtcFuntion.String_Check(DataValue("cb_supply_time_area7_2"), NullCheckList.checkBox)
            _dataform.cb_supply_time_area8_2.Checked = EtcFuntion.String_Check(DataValue("cb_supply_time_area8_2"), NullCheckList.checkBox)
            _dataform.cb_supply_time_area9_2.Checked = EtcFuntion.String_Check(DataValue("cb_supply_time_area9_2"), NullCheckList.checkBox)
            _dataform.cb_supply_time_area10_2.Checked = EtcFuntion.String_Check(DataValue("cb_supply_time_area10_2"), NullCheckList.checkBox)
            _dataform.cb_supply_time_area11_2.Checked = EtcFuntion.String_Check(DataValue("cb_supply_time_area11_2"), NullCheckList.checkBox)
            _dataform.cb_supply_time_area12_2.Checked = EtcFuntion.String_Check(DataValue("cb_supply_time_area12_2"), NullCheckList.checkBox)
            _dataform.cb_supply_time_area13_2.Checked = EtcFuntion.String_Check(DataValue("cb_supply_time_area13_2"), NullCheckList.checkBox)
            _dataform.cb_supply_time_area14_2.Checked = EtcFuntion.String_Check(DataValue("cb_supply_time_area14_2"), NullCheckList.checkBox)
            _dataform.cb_supply_time_area15_2.Checked = EtcFuntion.String_Check(DataValue("cb_supply_time_area15_2"), NullCheckList.checkBox)
            _dataform.cb_supply_time_area16_2.Checked = EtcFuntion.String_Check(DataValue("cb_supply_time_area16_2"), NullCheckList.checkBox)
            _dataform.cb_supply_time_area17_2.Checked = EtcFuntion.String_Check(DataValue("cb_supply_time_area17_2"), NullCheckList.checkBox)
            _dataform.cb_supply_time_area18_2.Checked = EtcFuntion.String_Check(DataValue("cb_supply_time_area18_2"), NullCheckList.checkBox)
            _dataform.cb_supply_time_area19_2.Checked = EtcFuntion.String_Check(DataValue("cb_supply_time_area19_2"), NullCheckList.checkBox)
            _dataform.cb_supply_time_area20_2.Checked = EtcFuntion.String_Check(DataValue("cb_supply_time_area20_2"), NullCheckList.checkBox)

            _dataform.label_supply_Amount1_2.Text = EtcFuntion.String_Check(DataValue("lable_supply_Amount1_2"), NullCheckList.intValue)
            _dataform.label_supply_Amount2_2.Text = EtcFuntion.String_Check(DataValue("lable_supply_Amount2_2"), NullCheckList.intValue)
            _dataform.label_supply_Amount3_2.Text = EtcFuntion.String_Check(DataValue("lable_supply_Amount3_2"), NullCheckList.intValue)
            _dataform.label_supply_Amount4_2.Text = EtcFuntion.String_Check(DataValue("lable_supply_Amount4_2"), NullCheckList.intValue)
            _dataform.label_supply_Amount5_2.Text = EtcFuntion.String_Check(DataValue("lable_supply_Amount5_2"), NullCheckList.intValue)
            _dataform.label_supply_Amount6_2.Text = EtcFuntion.String_Check(DataValue("lable_supply_Amount6_2"), NullCheckList.intValue)
            _dataform.label_supply_Amount7_2.Text = EtcFuntion.String_Check(DataValue("lable_supply_Amount7_2"), NullCheckList.intValue)
            _dataform.label_supply_Amount8_2.Text = EtcFuntion.String_Check(DataValue("lable_supply_Amount8_2"), NullCheckList.intValue)
            _dataform.label_supply_Amount9_2.Text = EtcFuntion.String_Check(DataValue("lable_supply_Amount9_2"), NullCheckList.intValue)
            _dataform.label_supply_Amount10_2.Text = EtcFuntion.String_Check(DataValue("lable_supply_Amount10_2"), NullCheckList.intValue)
            _dataform.label_supply_Amount11_2.Text = EtcFuntion.String_Check(DataValue("lable_supply_Amount11_2"), NullCheckList.intValue)
            _dataform.label_supply_Amount12_2.Text = EtcFuntion.String_Check(DataValue("lable_supply_Amount12_2"), NullCheckList.intValue)
            _dataform.label_supply_Amount13_2.Text = EtcFuntion.String_Check(DataValue("lable_supply_Amount13_2"), NullCheckList.intValue)
            _dataform.label_supply_Amount14_2.Text = EtcFuntion.String_Check(DataValue("lable_supply_Amount14_2"), NullCheckList.intValue)
            _dataform.label_supply_Amount15_2.Text = EtcFuntion.String_Check(DataValue("lable_supply_Amount15_2"), NullCheckList.intValue)
            _dataform.label_supply_Amount16_2.Text = EtcFuntion.String_Check(DataValue("lable_supply_Amount16_2"), NullCheckList.intValue)
            _dataform.label_supply_Amount17_2.Text = EtcFuntion.String_Check(DataValue("lable_supply_Amount17_2"), NullCheckList.intValue)
            _dataform.label_supply_Amount18_2.Text = EtcFuntion.String_Check(DataValue("lable_supply_Amount18_2"), NullCheckList.intValue)
            _dataform.label_supply_Amount19_2.Text = EtcFuntion.String_Check(DataValue("lable_supply_Amount19_2"), NullCheckList.intValue)
            _dataform.label_supply_Amount20_2.Text = EtcFuntion.String_Check(DataValue("lable_supply_Amount20_2"), NullCheckList.intValue)


            _dataform.cb_onlyWater_1_2.Checked = EtcFuntion.String_Check(DataValue("cb_onlyWater1_2"), NullCheckList.checkBox)
            _dataform.cb_onlyWater_2_2.Checked = EtcFuntion.String_Check(DataValue("cb_onlyWater2_2"), NullCheckList.checkBox)
            _dataform.cb_onlyWater_3_2.Checked = EtcFuntion.String_Check(DataValue("cb_onlyWater3_2"), NullCheckList.checkBox)
            _dataform.cb_onlyWater_4_2.Checked = EtcFuntion.String_Check(DataValue("cb_onlyWater4_2"), NullCheckList.checkBox)
            _dataform.cb_onlyWater_5_2.Checked = EtcFuntion.String_Check(DataValue("cb_onlyWater5_2"), NullCheckList.checkBox)
            _dataform.cb_onlyWater_6_2.Checked = EtcFuntion.String_Check(DataValue("cb_onlyWater6_2"), NullCheckList.checkBox)
            _dataform.cb_onlyWater_7_2.Checked = EtcFuntion.String_Check(DataValue("cb_onlyWater7_2"), NullCheckList.checkBox)
            _dataform.cb_onlyWater_8_2.Checked = EtcFuntion.String_Check(DataValue("cb_onlyWater8_2"), NullCheckList.checkBox)
            _dataform.cb_onlyWater_9_2.Checked = EtcFuntion.String_Check(DataValue("cb_onlyWater9_2"), NullCheckList.checkBox)
            _dataform.cb_onlyWater_10_2.Checked = EtcFuntion.String_Check(DataValue("cb_onlyWater10_2"), NullCheckList.checkBox)
            _dataform.cb_onlyWater_11_2.Checked = EtcFuntion.String_Check(DataValue("cb_onlyWater11_2"), NullCheckList.checkBox)
            _dataform.cb_onlyWater_12_2.Checked = EtcFuntion.String_Check(DataValue("cb_onlyWater12_2"), NullCheckList.checkBox)
            _dataform.cb_onlyWater_13_2.Checked = EtcFuntion.String_Check(DataValue("cb_onlyWater13_2"), NullCheckList.checkBox)
            _dataform.cb_onlyWater_14_2.Checked = EtcFuntion.String_Check(DataValue("cb_onlyWater14_2"), NullCheckList.checkBox)
            _dataform.cb_onlyWater_15_2.Checked = EtcFuntion.String_Check(DataValue("cb_onlyWater15_2"), NullCheckList.checkBox)
            _dataform.cb_onlyWater_16_2.Checked = EtcFuntion.String_Check(DataValue("cb_onlyWater16_2"), NullCheckList.checkBox)
            _dataform.cb_onlyWater_17_2.Checked = EtcFuntion.String_Check(DataValue("cb_onlyWater17_2"), NullCheckList.checkBox)
            _dataform.cb_onlyWater_18_2.Checked = EtcFuntion.String_Check(DataValue("cb_onlyWater18_2"), NullCheckList.checkBox)
            _dataform.cb_onlyWater_19_2.Checked = EtcFuntion.String_Check(DataValue("cb_onlyWater19_2"), NullCheckList.checkBox)
            _dataform.cb_onlyWater_20_2.Checked = EtcFuntion.String_Check(DataValue("cb_onlyWater20_2"), NullCheckList.checkBox)


            _dataform.label_supply_Amount1.Enabled = _dataform.cb_supply_AmountControl.Checked
            _dataform.label_supply_Amount2.Enabled = _dataform.cb_supply_AmountControl.Checked
            _dataform.label_supply_Amount3.Enabled = _dataform.cb_supply_AmountControl.Checked
            _dataform.label_supply_Amount4.Enabled = _dataform.cb_supply_AmountControl.Checked
            _dataform.label_supply_Amount5.Enabled = _dataform.cb_supply_AmountControl.Checked
            _dataform.label_supply_Amount6.Enabled = _dataform.cb_supply_AmountControl.Checked
            _dataform.label_supply_Amount7.Enabled = _dataform.cb_supply_AmountControl.Checked
            _dataform.label_supply_Amount8.Enabled = _dataform.cb_supply_AmountControl.Checked
            _dataform.label_supply_Amount9.Enabled = _dataform.cb_supply_AmountControl.Checked
            _dataform.label_supply_Amount10.Enabled = _dataform.cb_supply_AmountControl.Checked
            _dataform.label_supply_Amount11.Enabled = _dataform.cb_supply_AmountControl.Checked
            _dataform.label_supply_Amount12.Enabled = _dataform.cb_supply_AmountControl.Checked
            _dataform.label_supply_Amount13.Enabled = _dataform.cb_supply_AmountControl.Checked
            _dataform.label_supply_Amount14.Enabled = _dataform.cb_supply_AmountControl.Checked
            _dataform.label_supply_Amount15.Enabled = _dataform.cb_supply_AmountControl.Checked
            _dataform.label_supply_Amount16.Enabled = _dataform.cb_supply_AmountControl.Checked
            _dataform.label_supply_Amount17.Enabled = _dataform.cb_supply_AmountControl.Checked
            _dataform.label_supply_Amount18.Enabled = _dataform.cb_supply_AmountControl.Checked
            _dataform.label_supply_Amount19.Enabled = _dataform.cb_supply_AmountControl.Checked
            _dataform.label_supply_Amount20.Enabled = _dataform.cb_supply_AmountControl.Checked



            _dataform.label_supply_Amount1_2.Enabled = _dataform.cb_supply_AmountControl.Checked
            _dataform.label_supply_Amount2_2.Enabled = _dataform.cb_supply_AmountControl.Checked
            _dataform.label_supply_Amount3_2.Enabled = _dataform.cb_supply_AmountControl.Checked
            _dataform.label_supply_Amount4_2.Enabled = _dataform.cb_supply_AmountControl.Checked
            _dataform.label_supply_Amount5_2.Enabled = _dataform.cb_supply_AmountControl.Checked
            _dataform.label_supply_Amount6_2.Enabled = _dataform.cb_supply_AmountControl.Checked
            _dataform.label_supply_Amount7_2.Enabled = _dataform.cb_supply_AmountControl.Checked
            _dataform.label_supply_Amount8_2.Enabled = _dataform.cb_supply_AmountControl.Checked
            _dataform.label_supply_Amount9_2.Enabled = _dataform.cb_supply_AmountControl.Checked
            _dataform.label_supply_Amount10_2.Enabled = _dataform.cb_supply_AmountControl.Checked
            _dataform.label_supply_Amount11_2.Enabled = _dataform.cb_supply_AmountControl.Checked
            _dataform.label_supply_Amount12_2.Enabled = _dataform.cb_supply_AmountControl.Checked
            _dataform.label_supply_Amount13_2.Enabled = _dataform.cb_supply_AmountControl.Checked
            _dataform.label_supply_Amount14_2.Enabled = _dataform.cb_supply_AmountControl.Checked
            _dataform.label_supply_Amount15_2.Enabled = _dataform.cb_supply_AmountControl.Checked
            _dataform.label_supply_Amount16_2.Enabled = _dataform.cb_supply_AmountControl.Checked
            _dataform.label_supply_Amount17_2.Enabled = _dataform.cb_supply_AmountControl.Checked
            _dataform.label_supply_Amount18_2.Enabled = _dataform.cb_supply_AmountControl.Checked
            _dataform.label_supply_Amount19_2.Enabled = _dataform.cb_supply_AmountControl.Checked
            _dataform.label_supply_Amount20_2.Enabled = _dataform.cb_supply_AmountControl.Checked



        Catch ex As Exception
            loadError = loadError & ",t1"
        End Try
        
    End Sub

    Private Sub SetTime1_LocalCheckBoxValueLoad()

        '시간제어 공급시간지정
        MODULE1.cb_Set_Time_Supply_Area(0) = EtcFuntion.String_Check(DataValue("cb_supply_area1"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_Supply_Area(1) = EtcFuntion.String_Check(DataValue("cb_supply_area2"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_Supply_Area(2) = EtcFuntion.String_Check(DataValue("cb_supply_area3"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_Supply_Area(3) = EtcFuntion.String_Check(DataValue("cb_supply_area4"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_Supply_Area(4) = EtcFuntion.String_Check(DataValue("cb_supply_area5"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_Supply_Area(5) = EtcFuntion.String_Check(DataValue("cb_supply_area6"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_Supply_Area(6) = EtcFuntion.String_Check(DataValue("cb_supply_area7"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_Supply_Area(7) = EtcFuntion.String_Check(DataValue("cb_supply_area8"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_Supply_Area(8) = EtcFuntion.String_Check(DataValue("cb_supply_area9"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_Supply_Area(9) = EtcFuntion.String_Check(DataValue("cb_supply_area10"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_Supply_Area(10) = EtcFuntion.String_Check(DataValue("cb_supply_area11"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_Supply_Area(11) = EtcFuntion.String_Check(DataValue("cb_supply_area12"), NullCheckList.checkBox)

        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(0) = EtcFuntion.String_Check(DataValue("cb_supply_time_area1"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(1) = EtcFuntion.String_Check(DataValue("cb_supply_time_area2"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(2) = EtcFuntion.String_Check(DataValue("cb_supply_time_area3"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(3) = EtcFuntion.String_Check(DataValue("cb_supply_time_area4"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(4) = EtcFuntion.String_Check(DataValue("cb_supply_time_area5"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(5) = EtcFuntion.String_Check(DataValue("cb_supply_time_area6"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(6) = EtcFuntion.String_Check(DataValue("cb_supply_time_area7"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(7) = EtcFuntion.String_Check(DataValue("cb_supply_time_area8"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(8) = EtcFuntion.String_Check(DataValue("cb_supply_time_area9"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(9) = EtcFuntion.String_Check(DataValue("cb_supply_time_area10"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(10) = EtcFuntion.String_Check(DataValue("cb_supply_time_area11"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(11) = EtcFuntion.String_Check(DataValue("cb_supply_time_area12"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(12) = EtcFuntion.String_Check(DataValue("cb_supply_time_area13"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(13) = EtcFuntion.String_Check(DataValue("cb_supply_time_area14"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(14) = EtcFuntion.String_Check(DataValue("cb_supply_time_area15"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(15) = EtcFuntion.String_Check(DataValue("cb_supply_time_area16"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(16) = EtcFuntion.String_Check(DataValue("cb_supply_time_area17"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(17) = EtcFuntion.String_Check(DataValue("cb_supply_time_area18"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(18) = EtcFuntion.String_Check(DataValue("cb_supply_time_area19"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting(19) = EtcFuntion.String_Check(DataValue("cb_supply_time_area20"), NullCheckList.checkBox)


        MODULE1.cb_Set_Time_Supply_SupplySettingCheck = EtcFuntion.String_Check(DataValue("cb_supply_AmountControl"), NullCheckList.checkBox)


        MODULE1.cb_Set_time_onlyWater(0) = EtcFuntion.String_Check(DataValue("cb_onlyWater1"), NullCheckList.checkBox)
        MODULE1.cb_Set_time_onlyWater(1) = EtcFuntion.String_Check(DataValue("cb_onlyWater2"), NullCheckList.checkBox)
        MODULE1.cb_Set_time_onlyWater(2) = EtcFuntion.String_Check(DataValue("cb_onlyWater3"), NullCheckList.checkBox)
        MODULE1.cb_Set_time_onlyWater(3) = EtcFuntion.String_Check(DataValue("cb_onlyWater4"), NullCheckList.checkBox)
        MODULE1.cb_Set_time_onlyWater(4) = EtcFuntion.String_Check(DataValue("cb_onlyWater5"), NullCheckList.checkBox)
        MODULE1.cb_Set_time_onlyWater(5) = EtcFuntion.String_Check(DataValue("cb_onlyWater6"), NullCheckList.checkBox)
        MODULE1.cb_Set_time_onlyWater(6) = EtcFuntion.String_Check(DataValue("cb_onlyWater7"), NullCheckList.checkBox)
        MODULE1.cb_Set_time_onlyWater(7) = EtcFuntion.String_Check(DataValue("cb_onlyWater8"), NullCheckList.checkBox)
        MODULE1.cb_Set_time_onlyWater(8) = EtcFuntion.String_Check(DataValue("cb_onlyWater9"), NullCheckList.checkBox)
        MODULE1.cb_Set_time_onlyWater(9) = EtcFuntion.String_Check(DataValue("cb_onlyWater10"), NullCheckList.checkBox)
        MODULE1.cb_Set_time_onlyWater(10) = EtcFuntion.String_Check(DataValue("cb_onlyWater11"), NullCheckList.checkBox)
        MODULE1.cb_Set_time_onlyWater(11) = EtcFuntion.String_Check(DataValue("cb_onlyWater12"), NullCheckList.checkBox)
        MODULE1.cb_Set_time_onlyWater(12) = EtcFuntion.String_Check(DataValue("cb_onlyWater13"), NullCheckList.checkBox)
        MODULE1.cb_Set_time_onlyWater(13) = EtcFuntion.String_Check(DataValue("cb_onlyWater14"), NullCheckList.checkBox)
        MODULE1.cb_Set_time_onlyWater(14) = EtcFuntion.String_Check(DataValue("cb_onlyWater15"), NullCheckList.checkBox)
        MODULE1.cb_Set_time_onlyWater(15) = EtcFuntion.String_Check(DataValue("cb_onlyWater16"), NullCheckList.checkBox)
        MODULE1.cb_Set_time_onlyWater(16) = EtcFuntion.String_Check(DataValue("cb_onlyWater17"), NullCheckList.checkBox)
        MODULE1.cb_Set_time_onlyWater(17) = EtcFuntion.String_Check(DataValue("cb_onlyWater18"), NullCheckList.checkBox)
        MODULE1.cb_Set_time_onlyWater(18) = EtcFuntion.String_Check(DataValue("cb_onlyWater19"), NullCheckList.checkBox)
        MODULE1.cb_Set_time_onlyWater(19) = EtcFuntion.String_Check(DataValue("cb_onlyWater20"), NullCheckList.checkBox)

        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(0) = EtcFuntion.String_Check(DataValue("cb_supply_time_area1_2"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(1) = EtcFuntion.String_Check(DataValue("cb_supply_time_area2_2"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(2) = EtcFuntion.String_Check(DataValue("cb_supply_time_area3_2"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(3) = EtcFuntion.String_Check(DataValue("cb_supply_time_area4_2"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(4) = EtcFuntion.String_Check(DataValue("cb_supply_time_area5_2"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(5) = EtcFuntion.String_Check(DataValue("cb_supply_time_area6_2"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(6) = EtcFuntion.String_Check(DataValue("cb_supply_time_area7_2"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(7) = EtcFuntion.String_Check(DataValue("cb_supply_time_area8_2"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(8) = EtcFuntion.String_Check(DataValue("cb_supply_time_area9_2"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(9) = EtcFuntion.String_Check(DataValue("cb_supply_time_area10_2"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(10) = EtcFuntion.String_Check(DataValue("cb_supply_time_area11_2"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(11) = EtcFuntion.String_Check(DataValue("cb_supply_time_area12_2"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(12) = EtcFuntion.String_Check(DataValue("cb_supply_time_area13_2"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(13) = EtcFuntion.String_Check(DataValue("cb_supply_time_area14_2"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(14) = EtcFuntion.String_Check(DataValue("cb_supply_time_area15_2"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(15) = EtcFuntion.String_Check(DataValue("cb_supply_time_area16_2"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(16) = EtcFuntion.String_Check(DataValue("cb_supply_time_area17_2"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(17) = EtcFuntion.String_Check(DataValue("cb_supply_time_area18_2"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(18) = EtcFuntion.String_Check(DataValue("cb_supply_time_area19_2"), NullCheckList.checkBox)
        MODULE1.cb_Set_Time_SupplyTime_CheckSetting_2(19) = EtcFuntion.String_Check(DataValue("cb_supply_time_area20_2"), NullCheckList.checkBox)


        MODULE1.cb_Set_time_onlyWater_2(0) = EtcFuntion.String_Check(DataValue("cb_onlyWater1_2"), NullCheckList.checkBox)
        MODULE1.cb_Set_time_onlyWater_2(1) = EtcFuntion.String_Check(DataValue("cb_onlyWater2_2"), NullCheckList.checkBox)
        MODULE1.cb_Set_time_onlyWater_2(2) = EtcFuntion.String_Check(DataValue("cb_onlyWater3_2"), NullCheckList.checkBox)
        MODULE1.cb_Set_time_onlyWater_2(3) = EtcFuntion.String_Check(DataValue("cb_onlyWater4_2"), NullCheckList.checkBox)
        MODULE1.cb_Set_time_onlyWater_2(4) = EtcFuntion.String_Check(DataValue("cb_onlyWater5_2"), NullCheckList.checkBox)
        MODULE1.cb_Set_time_onlyWater_2(5) = EtcFuntion.String_Check(DataValue("cb_onlyWater6_2"), NullCheckList.checkBox)
        MODULE1.cb_Set_time_onlyWater_2(6) = EtcFuntion.String_Check(DataValue("cb_onlyWater7_2"), NullCheckList.checkBox)
        MODULE1.cb_Set_time_onlyWater_2(7) = EtcFuntion.String_Check(DataValue("cb_onlyWater8_2"), NullCheckList.checkBox)
        MODULE1.cb_Set_time_onlyWater_2(8) = EtcFuntion.String_Check(DataValue("cb_onlyWater9_2"), NullCheckList.checkBox)
        MODULE1.cb_Set_time_onlyWater_2(9) = EtcFuntion.String_Check(DataValue("cb_onlyWater10_2"), NullCheckList.checkBox)
        MODULE1.cb_Set_time_onlyWater_2(10) = EtcFuntion.String_Check(DataValue("cb_onlyWater11_2"), NullCheckList.checkBox)
        MODULE1.cb_Set_time_onlyWater_2(11) = EtcFuntion.String_Check(DataValue("cb_onlyWater12_2"), NullCheckList.checkBox)
        MODULE1.cb_Set_time_onlyWater_2(12) = EtcFuntion.String_Check(DataValue("cb_onlyWater13_2"), NullCheckList.checkBox)
        MODULE1.cb_Set_time_onlyWater_2(13) = EtcFuntion.String_Check(DataValue("cb_onlyWater14_2"), NullCheckList.checkBox)
        MODULE1.cb_Set_time_onlyWater_2(14) = EtcFuntion.String_Check(DataValue("cb_onlyWater15_2"), NullCheckList.checkBox)
        MODULE1.cb_Set_time_onlyWater_2(15) = EtcFuntion.String_Check(DataValue("cb_onlyWater16_2"), NullCheckList.checkBox)
        MODULE1.cb_Set_time_onlyWater_2(16) = EtcFuntion.String_Check(DataValue("cb_onlyWater17_2"), NullCheckList.checkBox)
        MODULE1.cb_Set_time_onlyWater_2(17) = EtcFuntion.String_Check(DataValue("cb_onlyWater18_2"), NullCheckList.checkBox)
        MODULE1.cb_Set_time_onlyWater_2(18) = EtcFuntion.String_Check(DataValue("cb_onlyWater19_2"), NullCheckList.checkBox)
        MODULE1.cb_Set_time_onlyWater_2(19) = EtcFuntion.String_Check(DataValue("cb_onlyWater20_2"), NullCheckList.checkBox)



    End Sub


    Private Sub SetTime1_LocalLabelValueLoad()
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(0) = Convert.ToInt32(EtcFuntion.String_Check(DataValue("lable_supply_stime1"), NullCheckList.text).ToString.Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(1) = Convert.ToInt32(EtcFuntion.String_Check(DataValue("lable_supply_stime2"), NullCheckList.text).ToString.Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(2) = Convert.ToInt32(EtcFuntion.String_Check(DataValue("lable_supply_stime3"), NullCheckList.text).ToString.Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(3) = Convert.ToInt32(EtcFuntion.String_Check(DataValue("lable_supply_stime4"), NullCheckList.text).ToString.Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(4) = Convert.ToInt32(EtcFuntion.String_Check(DataValue("lable_supply_stime5"), NullCheckList.text).ToString.Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(5) = Convert.ToInt32(EtcFuntion.String_Check(DataValue("lable_supply_stime6"), NullCheckList.text).ToString.Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(6) = Convert.ToInt32(EtcFuntion.String_Check(DataValue("lable_supply_stime7"), NullCheckList.text).ToString.Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(7) = Convert.ToInt32(EtcFuntion.String_Check(DataValue("lable_supply_stime8"), NullCheckList.text).ToString.Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(8) = Convert.ToInt32(EtcFuntion.String_Check(DataValue("lable_supply_stime9"), NullCheckList.text).ToString.Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(9) = Convert.ToInt32(EtcFuntion.String_Check(DataValue("lable_supply_stime10"), NullCheckList.text).ToString.Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(10) = Convert.ToInt32(EtcFuntion.String_Check(DataValue("lable_supply_stime11"), NullCheckList.text).ToString.Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(11) = Convert.ToInt32(EtcFuntion.String_Check(DataValue("lable_supply_stime12"), NullCheckList.text).ToString.Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(12) = Convert.ToInt32(EtcFuntion.String_Check(DataValue("lable_supply_stime13"), NullCheckList.text).ToString.Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(13) = Convert.ToInt32(EtcFuntion.String_Check(DataValue("lable_supply_stime14"), NullCheckList.text).ToString.Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(14) = Convert.ToInt32(EtcFuntion.String_Check(DataValue("lable_supply_stime15"), NullCheckList.text).ToString.Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(15) = Convert.ToInt32(EtcFuntion.String_Check(DataValue("lable_supply_stime16"), NullCheckList.text).ToString.Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(16) = Convert.ToInt32(EtcFuntion.String_Check(DataValue("lable_supply_stime17"), NullCheckList.text).ToString.Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(17) = Convert.ToInt32(EtcFuntion.String_Check(DataValue("lable_supply_stime18"), NullCheckList.text).ToString.Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(18) = Convert.ToInt32(EtcFuntion.String_Check(DataValue("lable_supply_stime19"), NullCheckList.text).ToString.Replace(":", ""))
        MODULE1.label_Set_Time_SupplyTime_TimeSetting(19) = Convert.ToInt32(EtcFuntion.String_Check(DataValue("lable_supply_stime20"), NullCheckList.text).ToString.Replace(":", ""))




        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(0) = EtcFuntion.String_Check(DataValue("lable_supply_Amount1"), NullCheckList.intValue)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(1) = EtcFuntion.String_Check(DataValue("lable_supply_Amount2"), NullCheckList.intValue)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(2) = EtcFuntion.String_Check(DataValue("lable_supply_Amount3"), NullCheckList.intValue)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(3) = EtcFuntion.String_Check(DataValue("lable_supply_Amount4"), NullCheckList.intValue)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(4) = EtcFuntion.String_Check(DataValue("lable_supply_Amount5"), NullCheckList.intValue)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(5) = EtcFuntion.String_Check(DataValue("lable_supply_Amount6"), NullCheckList.intValue)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(6) = EtcFuntion.String_Check(DataValue("lable_supply_Amount7"), NullCheckList.intValue)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(7) = EtcFuntion.String_Check(DataValue("lable_supply_Amount8"), NullCheckList.intValue)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(8) = EtcFuntion.String_Check(DataValue("lable_supply_Amount9"), NullCheckList.intValue)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(9) = EtcFuntion.String_Check(DataValue("lable_supply_Amount10"), NullCheckList.intValue)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(10) = EtcFuntion.String_Check(DataValue("lable_supply_Amount11"), NullCheckList.intValue)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(11) = EtcFuntion.String_Check(DataValue("lable_supply_Amount12"), NullCheckList.intValue)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(12) = EtcFuntion.String_Check(DataValue("lable_supply_Amount13"), NullCheckList.intValue)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(13) = EtcFuntion.String_Check(DataValue("lable_supply_Amount14"), NullCheckList.intValue)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(14) = EtcFuntion.String_Check(DataValue("lable_supply_Amount15"), NullCheckList.intValue)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(15) = EtcFuntion.String_Check(DataValue("lable_supply_Amount16"), NullCheckList.intValue)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(16) = EtcFuntion.String_Check(DataValue("lable_supply_Amount17"), NullCheckList.intValue)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(17) = EtcFuntion.String_Check(DataValue("lable_supply_Amount18"), NullCheckList.intValue)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(18) = EtcFuntion.String_Check(DataValue("lable_supply_Amount19"), NullCheckList.intValue)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting(19) = EtcFuntion.String_Check(DataValue("lable_supply_Amount20"), NullCheckList.intValue)

        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(0) = EtcFuntion.String_Check(DataValue("lable_supply_Amount1_2"), NullCheckList.intValue)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(1) = EtcFuntion.String_Check(DataValue("lable_supply_Amount2_2"), NullCheckList.intValue)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(2) = EtcFuntion.String_Check(DataValue("lable_supply_Amount3_2"), NullCheckList.intValue)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(3) = EtcFuntion.String_Check(DataValue("lable_supply_Amount4_2"), NullCheckList.intValue)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(4) = EtcFuntion.String_Check(DataValue("lable_supply_Amount5_2"), NullCheckList.intValue)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(5) = EtcFuntion.String_Check(DataValue("lable_supply_Amount6_2"), NullCheckList.intValue)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(6) = EtcFuntion.String_Check(DataValue("lable_supply_Amount7_2"), NullCheckList.intValue)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(7) = EtcFuntion.String_Check(DataValue("lable_supply_Amount8_2"), NullCheckList.intValue)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(8) = EtcFuntion.String_Check(DataValue("lable_supply_Amount9_2"), NullCheckList.intValue)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(9) = EtcFuntion.String_Check(DataValue("lable_supply_Amount10_2"), NullCheckList.intValue)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(10) = EtcFuntion.String_Check(DataValue("lable_supply_Amount11_2"), NullCheckList.intValue)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(11) = EtcFuntion.String_Check(DataValue("lable_supply_Amount12_2"), NullCheckList.intValue)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(12) = EtcFuntion.String_Check(DataValue("lable_supply_Amount13_2"), NullCheckList.intValue)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(13) = EtcFuntion.String_Check(DataValue("lable_supply_Amount14_2"), NullCheckList.intValue)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(14) = EtcFuntion.String_Check(DataValue("lable_supply_Amount15_2"), NullCheckList.intValue)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(15) = EtcFuntion.String_Check(DataValue("lable_supply_Amount16_2"), NullCheckList.intValue)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(16) = EtcFuntion.String_Check(DataValue("lable_supply_Amount17_2"), NullCheckList.intValue)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(17) = EtcFuntion.String_Check(DataValue("lable_supply_Amount18_2"), NullCheckList.intValue)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(18) = EtcFuntion.String_Check(DataValue("lable_supply_Amount19_2"), NullCheckList.intValue)
        MODULE1.label_Set_Time_SupplyTime_AmonutSetting_2(19) = EtcFuntion.String_Check(DataValue("lable_supply_Amount20_2"), NullCheckList.intValue)



    End Sub


    Function DataValue(ByVal key As String) As String

        If dataList.Length - 2 >= dataPointList(key) Then
            Return dataList(dataPointList(key))
        End If
        Return ""
    End Function

    Function IndexValue() As Integer

        index += 1
        Return index

    End Function
End Module
