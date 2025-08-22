Imports DataComm
Imports System.Net
Imports System.Text

Public Module AreaSet_Event


    Dim dataPointList As Dictionary(Of String, Integer) = New Dictionary(Of String, Integer)
    Dim dataList() As String
    Dim _dataform As Set_Drive








    Sub DataLoad(ByVal form As Set_Drive, ByVal data() As String)

        _dataform = form
        dataList = data


        Try







            AreaSet_LocalRadioButtonValueSetting()
            AreaSetDataSetting()


            If dataList(4) = "0" Then
                Radio_Check(_dataform.radio_MeterSupply, True)
                Radio_Check(_dataform.radio_TimeSupply, False)
                _dataform.innerForm_AreaSet.BackImage = My.Resources.img_AreaSet2
                SupplyTypeChange(1)
            Else
                Radio_Check(_dataform.radio_MeterSupply, False)
                Radio_Check(_dataform.radio_TimeSupply, True)

                If MODULE1.radio_SetBase(9) = 0 Then
                    'label_supplyValue1.Text = "공급시간(분)"
                    'label_supplyValue2.Text = "공급시간(분)"
                    _dataform.innerForm_AreaSet.BackImage = My.Resources.img_AreaSet3
                Else
                    _dataform.innerForm_AreaSet.BackImage = My.Resources.img_AreaSet1
                    'label_supplyValue1.Text = "공급시간(초)"
                    'label_supplyValue2.Text = "공급시간(초)"
                End If

                'label_WatherStop.Text = "초"


                SupplyTypeChange(2)

            End If




            For i As Integer = 1 To 12
                Dim key As String = "Area" + i.ToString
                Dim key2 As String = ""


                AreaSet_Funtion.ControlListValue(key).Label_ecValue.Text = ControlListValue(key).Ud_EC
                AreaSet_Funtion.ControlListValue(key).Label_phValue.Text = ControlListValue(key).Ud_Ph


                If _dataform.radio_MeterSupply.Checked = True Then
                    AreaSet_Funtion.ControlListValue(key).Label_supply.Text = ControlListValue(key).Ud_supplyAmount
                ElseIf _dataform.radio_TimeSupply.Checked = True Then
                    AreaSet_Funtion.ControlListValue(key).Label_supply.Text = ControlListValue(key).Ud_supplyTime
                Else
                    AreaSet_Funtion.ControlListValue(key).Label_supply.Text = ControlListValue(key).Ud_supplyAmount
                End If


                '   AreaSet_Funtion.ControlListValue(key).Cb_isReady.Checked = EtcFuntion.String_Check(DataValue("IsReady" + i.ToString), NullCheckList.checkBox)
                ' AreaSet_Funtion.ControlListValue(key).Cb_isWash.Checked = EtcFuntion.String_Check(DataValue("IsWash" + i.ToString), NullCheckList.checkBox)





            Next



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
            Global_value.Set_Drive_Form.ud_WashAmount.Value = ControlListValue("Area1").Ud_WashAmount


            Global_value.Set_Drive_Form.label_area.Text = "1"



            Data_Apply()
            AreaSet_Setting.dataSave(form)

            Viewer_SendToServer2("#SR" + "," + deviceIp + "," + "X" + my_id & "," + "#RO" + "," + "#D1" + "," + "1" + "," + "$")
        Catch ex As Exception
            Viewer_SendToServer2("#SR" + "," + deviceIp + "," + "X" + my_id & "," + "#RO" + "," + "#D1" + "," + "2" + "," + "$")
            loadError = loadError & ",d2"
        End Try





    End Sub


    Private Sub AreaSet_LocalRadioButtonValueSetting()

        MODULE1.radio_AreaSet_SupplyType = Convert.ToInt32(dataList(4))


    End Sub

    Private Sub AreaSetDataSetting()
        For i As Integer = 0 To 11
            Dim key As String = "Area" + (i + 1).ToString
            Dim count As Integer = 17 * i

            ControlListValue(key).Ud_EC = Convert.ToDouble(dataList(5 + count))

            ControlListValue(key).Cb_ec_aline = Convert.ToBoolean(intChange(dataList(6 + count)))

            ControlListValue(key).Cb_ec_bline = Convert.ToBoolean(intChange(dataList(7 + count)))

            ControlListValue(key).Cb_ec_dline = Convert.ToBoolean(intChange(dataList(8 + count)))

            ControlListValue(key).Cb_ec_eline = Convert.ToBoolean(intChange(dataList(9 + count)))

            ControlListValue(key).Ud_Ph = Convert.ToDouble(dataList(10 + count))

            ControlListValue(key).Cb_ph_Cline = Convert.ToBoolean(intChange(dataList(11 + count)))

            ControlListValue(key).Cb_ph_Dline = Convert.ToBoolean(intChange(dataList(12 + count)))

            ControlListValue(key).Ud_supplyAmount = Convert.ToInt32(dataList(13 + count))

            ControlListValue(key).Ud_supplyPort = Convert.ToInt32(dataList(14 + count))

            ControlListValue(key).Ud_oneSupply = Convert.ToInt32(dataList(15 + count))

            ControlListValue(key).Ud_supplyTime = Convert.ToInt32(dataList(16 + count))

            ControlListValue(key).Cb_isWash = Convert.ToBoolean(intChange(dataList(17 + count)))

            ControlListValue(key).Ud_WashAmount = Convert.ToInt32(dataList(18 + count))

            ControlListValue(key).Ud_WashTime = Convert.ToInt32(dataList(19 + count))

            ControlListValue(key).Cb_isReady = Convert.ToBoolean(intChange(dataList(20 + count)))

            ControlListValue(key).Ud_ReadyTime = Convert.ToInt32(dataList(21 + count))

            'MODULE1.areaSetDataList(key).ECValue = Convert.ToDouble(dataList(5 + count))

            'MODULE1.areaSetDataList(key).ECAline = Convert.ToBoolean(intChange(dataList(6 + count)))

            'MODULE1.areaSetDataList(key).ECBline = Convert.ToBoolean(intChange(dataList(7 + count)))

            'MODULE1.areaSetDataList(key).ECDline = Convert.ToBoolean(intChange(dataList(8 + count)))

            'MODULE1.areaSetDataList(key).ECEline = Convert.ToBoolean(intChange(dataList(9 + count)))

            'MODULE1.areaSetDataList(key).PhValue = Convert.ToDouble(dataList(10 + count))

            'MODULE1.areaSetDataList(key).PhCline = Convert.ToBoolean(intChange(dataList(11 + count)))

            'MODULE1.areaSetDataList(key).PhDline = Convert.ToBoolean(intChange(dataList(12 + count)))

            'MODULE1.areaSetDataList(key).SupplyAmount = Convert.ToInt32(dataList(13 + count))

            'MODULE1.areaSetDataList(key).SupplyPort = Convert.ToInt32(dataList(14 + count))

            'MODULE1.areaSetDataList(key).OneSupply = Convert.ToInt32(dataList(15 + count))

            'MODULE1.areaSetDataList(key).SupplyTime = Convert.ToInt32(dataList(16 + count))

            'MODULE1.areaSetDataList(key).IsWash = Convert.ToBoolean(intChange(dataList(17 + count)))

            'MODULE1.areaSetDataList(key).WashAmount = Convert.ToInt32(dataList(18 + count))

            'MODULE1.areaSetDataList(key).WashTime = Convert.ToInt32(dataList(19 + count))

            'MODULE1.areaSetDataList(key).IsReady = Convert.ToBoolean(intChange(dataList(20 + count)))

            'MODULE1.areaSetDataList(key).ReadyTime = Convert.ToInt32(dataList(21 + count))



        Next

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

    Sub DataSave(ByVal form As Set_Drive, ByRef code As String)
        Dim s_msg As String



        _dataform = form

        s_msg = SendDataSetting(code)

        Viewer_send(s_msg)



    End Sub



    Function SendDataSetting(ByRef code As String)
        Dim sendData As String
        sendData = code & ","
        sendData += deviceIp & ","
        sendData += "X" + my_id & ","
        sendData += "#RC" & ","
        sendData += "#D1" & ","

        If _dataform.radio_MeterSupply.Checked = True Then
            sendData += "0" & ","
        Else
            sendData += "1" & ","
        End If



        For i As Integer = 1 To 12
            Dim key As String = "Area" + i.ToString



            sendData += Math.Round(areaSetDataList(key).ECValue, 1) & ","
            sendData += Convert.ToInt32(areaSetDataList(key).ECAline) & ","
            sendData += Convert.ToInt32(areaSetDataList(key).ECBline) & ","
            sendData += Convert.ToInt32(areaSetDataList(key).ECDline) & ","
            sendData += Convert.ToInt32(areaSetDataList(key).ECEline) & ","
            sendData += Math.Round(areaSetDataList(key).PhValue, 1) & ","
            sendData += Convert.ToInt32(areaSetDataList(key).PhCline) & ","
            sendData += Convert.ToInt32(areaSetDataList(key).PhDline) & ","
            sendData += areaSetDataList(key).SupplyAmount & ","
            sendData += areaSetDataList(key).SupplyPort & ","
            sendData += areaSetDataList(key).OneSupply & ","
            sendData += areaSetDataList(key).SupplyTime & ","
            sendData += Convert.ToInt32(areaSetDataList(key).IsWash) & ","
            sendData += areaSetDataList(key).WashAmount & ","
            sendData += areaSetDataList(key).WashTime & ","
            sendData += Convert.ToInt32(areaSetDataList(key).IsReady) & ","
            sendData += areaSetDataList(key).ReadyTime & ","

        Next

        Return sendData
    End Function

End Module



