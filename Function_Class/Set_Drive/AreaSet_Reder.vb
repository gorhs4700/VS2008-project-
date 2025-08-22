Public Module AreaSet_Reder
    Dim dataPointList As Dictionary(Of String, Integer) = New Dictionary(Of String, Integer)
    Dim dataList() As String
    Dim _dataform As Set_Drive
    Dim index As Integer = 1


    Sub AreaSet_Reder_Init()

        dataPointList.Add("radio_MeterSupply", 0) '유량공급
        dataPointList.Add("radio_TimeSupply", 1) '시간공급



        For i As Integer = 1 To 12



            dataPointList.Add("ECAline" + i.ToString, IndexValue()) 'ec량
            dataPointList.Add("ECBline" + i.ToString, IndexValue()) 'ec량
            dataPointList.Add("ECDline" + i.ToString, IndexValue()) 'ec량
            dataPointList.Add("ECEline" + i.ToString, IndexValue()) 'ec량
            dataPointList.Add("ECValue" + i.ToString, IndexValue()) 'ec량

            dataPointList.Add("PhCline" + i.ToString, IndexValue()) 'ph량
            dataPointList.Add("PhDline" + i.ToString, IndexValue()) 'ph량
            dataPointList.Add("PhValue" + i.ToString, IndexValue()) 'ph량

            dataPointList.Add("SupplyTime" + i.ToString, IndexValue()) 'ph량

            dataPointList.Add("SupplyPort" + i.ToString, IndexValue()) 'ph량
            dataPointList.Add("OneSupply" + i.ToString, IndexValue()) 'ph량
            dataPointList.Add("SupplyAmount" + i.ToString, IndexValue()) 'ph량

            dataPointList.Add("IsReady" + i.ToString, IndexValue()) '공급량
            dataPointList.Add("ReadyTime" + i.ToString, IndexValue()) '준비시간
            dataPointList.Add("IsOnlyWather" + i.ToString, IndexValue()) '

            dataPointList.Add("IsWash" + i.ToString, IndexValue()) '원수 공급중지 여부
            dataPointList.Add("WashTime" + i.ToString, IndexValue()) '원수공급중지 시간
            dataPointList.Add("WashAmount" + i.ToString, IndexValue())
        Next


    End Sub



    Sub DataLoad(ByVal form As Set_Drive, ByVal path As String)


        Dim img() As PictureBox = {form.pb_ready_1, form.pb_ready_2, form.pb_ready_3, form.pb_ready_4, form.pb_ready_5, form.pb_ready_6, form.pb_ready_7, form.pb_ready_8, form.pb_ready_9, form.pb_ready_10, form.pb_ready_11, form.pb_ready_12}
        Dim img2() As PictureBox = {form.pb_wash_1, form.pb_wash_2, form.pb_wash_3, form.pb_wash_4, form.pb_wash_5, form.pb_wash_6, form.pb_wash_7, form.pb_wash_8, form.pb_wash_9, form.pb_wash_10, form.pb_wash_11, form.pb_wash_12}
        _dataform = form
        Dim data As String = Funtion_FileIO.File_Load(Main, path)
        If data = "" Then
            loadError = loadError & "d1"
            Return
        End If
        dataList = data.Split(",")

        Try
            AreaSet_Reder_Init()
            AreaSet_LocalRadioButtonValueSetting()
            AreaSetDataSetting()


            Radio_Check(_dataform.radio_MeterSupply, EtcFuntion.String_Check(DataValue("radio_MeterSupply"), NullCheckList.checkBox))
            Radio_Check(_dataform.radio_TimeSupply, EtcFuntion.String_Check(DataValue("radio_TimeSupply"), NullCheckList.checkBox))


            For i As Integer = 1 To 12
                Dim key As String = "Area" + i.ToString


                MODULE1.areaSetDataList(key).ECAline = EtcFuntion.String_Check(DataValue("ECAline" + i.ToString), NullCheckList.checkBox)

                MODULE1.areaSetDataList(key).ECBline = EtcFuntion.String_Check(DataValue("ECBline" + i.ToString), NullCheckList.checkBox)
                MODULE1.areaSetDataList(key).ECDline = EtcFuntion.String_Check(DataValue("ECDline" + i.ToString), NullCheckList.checkBox)
                MODULE1.areaSetDataList(key).ECEline = EtcFuntion.String_Check(DataValue("ECEline" + i.ToString), NullCheckList.checkBox)
                MODULE1.areaSetDataList(key).ECValue = EtcFuntion.String_Check(DataValue("ECValue" + i.ToString), NullCheckList.doubleValue)

                MODULE1.areaSetDataList(key).PhCline = EtcFuntion.String_Check(DataValue("PhCline" + i.ToString), NullCheckList.checkBox)
                MODULE1.areaSetDataList(key).PhDline = EtcFuntion.String_Check(DataValue("PhDline" + i.ToString), NullCheckList.checkBox)
                MODULE1.areaSetDataList(key).PhValue = EtcFuntion.String_Check(DataValue("PhValue" + i.ToString), NullCheckList.doubleValue)

                MODULE1.areaSetDataList(key).SupplyTime = EtcFuntion.String_Check(DataValue("SupplyTime" + i.ToString), NullCheckList.intValue)

                MODULE1.areaSetDataList(key).SupplyPort = EtcFuntion.String_Check(DataValue("SupplyPort" + i.ToString), NullCheckList.intValue)
                MODULE1.areaSetDataList(key).OneSupply = EtcFuntion.String_Check(DataValue("OneSupply" + i.ToString), NullCheckList.intValue)
                MODULE1.areaSetDataList(key).SupplyAmount = EtcFuntion.String_Check(DataValue("SupplyAmount" + i.ToString), NullCheckList.intValue)

                MODULE1.areaSetDataList(key).IsReady = EtcFuntion.String_Check(DataValue("IsReady" + i.ToString), NullCheckList.checkBox)
                MODULE1.areaSetDataList(key).ReadyTime = EtcFuntion.String_Check(DataValue("ReadyTime" + i.ToString), NullCheckList.intValue)
                'MODULE1.areaSetDataList(key).IsOnlyWather = EtcFuntion.String_Check(DataValue("IsOnlyWather" + i.ToString), NullCheckList.checkBox)


                MODULE1.areaSetDataList(key).IsWash = EtcFuntion.String_Check(DataValue("IsWash" + i.ToString), NullCheckList.checkBox)
                MODULE1.areaSetDataList(key).WashTime = EtcFuntion.String_Check(DataValue("WashTime" + i.ToString), NullCheckList.intValue)
                MODULE1.areaSetDataList(key).WashAmount = EtcFuntion.String_Check(DataValue("WashAmount" + i.ToString), NullCheckList.intValue)



                AreaSet_Funtion.ControlListValue(key).Label_ecValue.Text = Format(EtcFuntion.String_Check(DataValue("ECValue" + i.ToString), NullCheckList.doubleValue), "#0.0")
                AreaSet_Funtion.ControlListValue(key).Label_phValue.Text = Format(EtcFuntion.String_Check(DataValue("PhValue" + i.ToString), NullCheckList.doubleValue), "#0.0")


                If _dataform.radio_MeterSupply.Checked = True Then
                    AreaSet_Funtion.ControlListValue(key).Label_supply.Text = EtcFuntion.String_Check(DataValue("SupplyAmount" + i.ToString), NullCheckList.text)
                ElseIf _dataform.radio_TimeSupply.Checked = True Then
                    AreaSet_Funtion.ControlListValue(key).Label_supply.Text = EtcFuntion.String_Check(DataValue("SupplyTime" + i.ToString), NullCheckList.text)
                Else
                    AreaSet_Funtion.ControlListValue(key).Label_supply.Text = EtcFuntion.String_Check(DataValue("SupplyAmount" + i.ToString), NullCheckList.text)
                End If


                '   AreaSet_Funtion.ControlListValue(key).Cb_isReady.Checked = EtcFuntion.String_Check(DataValue("IsReady" + i.ToString), NullCheckList.checkBox)
                ' AreaSet_Funtion.ControlListValue(key).Cb_isWash.Checked = EtcFuntion.String_Check(DataValue("IsWash" + i.ToString), NullCheckList.checkBox)


                'img2(i - 1).Visible = MODULE1.areaSetDataList(key).IsWash
                'img(i - 1).Visible = MODULE1.areaSetDataList(key).ReadyTime



            Next


            'For i As Integer = 1 To areaCount()

            '    Dim key As String = "Area" + i.ToString

            '    img2(i - 1).Visible = MODULE1.areaSetDataList(key).IsWash
            '    img(i - 1).Visible = MODULE1.areaSetDataList(key).ReadyTime


            'Next

            'For j As Integer = areaCount() + 1 To 12



            '    img2(j - 1).Visible = False
            '    img(j - 1).Visible = False


            'Next



            Global_value.Set_Drive_Form.cb_ec_ALine_Check.Checked = ControlListValue("Area1").Cb_ec_aline
            Global_value.Set_Drive_Form.cb_ec_BLine_Check.Checked = ControlListValue("Area1").Cb_ec_bline
            Global_value.Set_Drive_Form.cb_ec_DLine_Check.Checked = ControlListValue("Area1").Cb_ec_dline
            Global_value.Set_Drive_Form.cb_ec_ELine_Check.Checked = ControlListValue("Area1").Cb_ec_eline
            Global_value.Set_Drive_Form.ud_ecValue_Setting.Value = ControlListValue("Area1").Ud_EC

            Global_value.Set_Drive_Form.cb_ph_CLine_Check.Checked = ControlListValue("Area1").Cb_ph_Cline
            Global_value.Set_Drive_Form.cb_ph_DLine_Check.Checked = ControlListValue("Area1").Cb_ph_Dline
            Global_value.Set_Drive_Form.ud_phValue_Setting.Value = ControlListValue("Area1").Ud_Ph

            Global_value.Set_Drive_Form.ud_SupplyTime.Value = ControlListValue("Area1").Ud_supplyTime

            Global_value.Set_Drive_Form.ud_SupplySetting_PortCount.Value = ControlListValue("Area1").Ud_supplyPort
            Global_value.Set_Drive_Form.ud_SupplySetting_OneSupply.Value = ControlListValue("Area1").Ud_oneSupply
            Global_value.Set_Drive_Form.ud_SupplySetting_AllAreaSupply.Value = ControlListValue("Area1").Ud_supplyAmount

            Global_value.Set_Drive_Form.cb_ReadyTime.Checked = ControlListValue("Area1").Cb_isReady
            Global_value.Set_Drive_Form.ud_ReadyTime.Value = ControlListValue("Area1").Ud_ReadyTime
            'Global_value.Set_Drive_Form.cb_OnlyWather.Checked = ControlListValue("Area1").Cb_isOnlyWather


            Global_value.Set_Drive_Form.cb_Wash.Checked = ControlListValue("Area1").Cb_isWash
            Global_value.Set_Drive_Form.ud_WashTime.Value = ControlListValue("Area1").Ud_WashTime
            Global_value.Set_Drive_Form.ud_WashTime.BackGround = Global_value.Set_Drive_Form.innerForm_AreaSet
            Global_value.Set_Drive_Form.ud_WashAmount.Value = ControlListValue("Area1").Ud_WashAmount
            Global_value.Set_Drive_Form.ud_WashAmount.BackGround = Global_value.Set_Drive_Form.innerForm_AreaSet
            Global_value.Set_Drive_Form.label_area.Text = "1"
        Catch ex As Exception
            loadError = loadError & "d1"
        End Try



        





    End Sub


    Sub Radio_Check(ByRef radiobtn As SmartX.SmartRadioButton, ByRef isCheck As Boolean)

        If isCheck = True Then
            radiobtn.Checked = True

        End If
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

    Private Sub AreaSet_LocalRadioButtonValueSetting()
        If EtcFuntion.String_Check(DataValue("radio_MeterSupply"), NullCheckList.checkBox) = True Then
            radio_AreaSet_SupplyType = 0

        Else
            radio_AreaSet_SupplyType = 1
        End If

    End Sub

    Private Sub AreaSetDataSetting()
        For i As Integer = 1 To 12
            Dim key As String = "Area" + i.ToString


            ControlListValue(key).Cb_ec_aline = EtcFuntion.String_Check(DataValue("ECAline" + i.ToString), NullCheckList.checkBox)

            ControlListValue(key).Cb_ec_bline = EtcFuntion.String_Check(DataValue("ECBline" + i.ToString), NullCheckList.checkBox)
            ControlListValue(key).Cb_ec_dline = EtcFuntion.String_Check(DataValue("ECDline" + i.ToString), NullCheckList.checkBox)
            ControlListValue(key).Cb_ec_eline = EtcFuntion.String_Check(DataValue("ECEline" + i.ToString), NullCheckList.checkBox)
            ControlListValue(key).Ud_EC = EtcFuntion.String_Check(DataValue("ECValue" + i.ToString), NullCheckList.doubleValue)

            ControlListValue(key).Cb_ph_Cline = EtcFuntion.String_Check(DataValue("PhCline" + i.ToString), NullCheckList.checkBox)
            ControlListValue(key).Cb_ph_Dline = EtcFuntion.String_Check(DataValue("PhDline" + i.ToString), NullCheckList.checkBox)
            ControlListValue(key).Ud_Ph = EtcFuntion.String_Check(DataValue("PhValue" + i.ToString), NullCheckList.doubleValue)

            ControlListValue(key).Ud_supplyTime = EtcFuntion.String_Check(DataValue("SupplyTime" + i.ToString), NullCheckList.intValue)

            ControlListValue(key).Ud_supplyPort = EtcFuntion.String_Check(DataValue("SupplyPort" + i.ToString), NullCheckList.intValue)
            ControlListValue(key).Ud_oneSupply = EtcFuntion.String_Check(DataValue("OneSupply" + i.ToString), NullCheckList.intValue)
            ControlListValue(key).Ud_supplyAmount = EtcFuntion.String_Check(DataValue("SupplyAmount" + i.ToString), NullCheckList.intValue)

            ControlListValue(key).Cb_isReady = EtcFuntion.String_Check(DataValue("IsReady" + i.ToString), NullCheckList.checkBox)
            ControlListValue(key).Ud_ReadyTime = EtcFuntion.String_Check(DataValue("ReadyTime" + i.ToString), NullCheckList.intValue)
            ' ControlListValue(key).Cb_isOnlyWather = EtcFuntion.String_Check(DataValue("IsOnlyWather" + i.ToString), NullCheckList.checkBox)


            ControlListValue(key).Cb_isWash = EtcFuntion.String_Check(DataValue("IsWash" + i.ToString), NullCheckList.checkBox)
            ControlListValue(key).Ud_WashTime = EtcFuntion.String_Check(DataValue("WashTime" + i.ToString), NullCheckList.intValue)
            ControlListValue(key).Ud_WashAmount = EtcFuntion.String_Check(DataValue("WashAmount" + i.ToString), NullCheckList.intValue)

        Next
    End Sub


End Module
