Public Module AreaSet_Setting
    Dim dataList As List(Of String) = New List(Of String)
    Dim _dataform As Set_Drive
    Dim Data As String = ""


    Dim lengthCount As Integer = 0




    Sub dataSave(ByVal form As Set_Drive)

        _dataform = form

        AreaSet_LocalRadioButtonValueSetting()
        AreaSetDataSetting()
        dataList.Add(_dataform.radio_MeterSupply.Checked.ToString)
        dataList.Add(_dataform.radio_TimeSupply.Checked.ToString)

        For i As Integer = 1 To 12
            Dim key As String = "Area" + i.ToString

            dataList.Add(MODULE1.areaSetDataList(key).ECAline)
            dataList.Add(MODULE1.areaSetDataList(key).ECBline)
            dataList.Add(MODULE1.areaSetDataList(key).ECDline)
            dataList.Add(MODULE1.areaSetDataList(key).ECEline)
            dataList.Add(MODULE1.areaSetDataList(key).ECValue)

            dataList.Add(MODULE1.areaSetDataList(key).PhCline)
            dataList.Add(MODULE1.areaSetDataList(key).PhDline)
            dataList.Add(MODULE1.areaSetDataList(key).PhValue)

            dataList.Add(MODULE1.areaSetDataList(key).SupplyTime)

            dataList.Add(MODULE1.areaSetDataList(key).SupplyPort)
            dataList.Add(MODULE1.areaSetDataList(key).OneSupply)
            dataList.Add(MODULE1.areaSetDataList(key).SupplyAmount)

            dataList.Add(MODULE1.areaSetDataList(key).IsReady)
            dataList.Add(MODULE1.areaSetDataList(key).ReadyTime)
            dataList.Add(0)


            dataList.Add(MODULE1.areaSetDataList(key).IsWash)
            dataList.Add(MODULE1.areaSetDataList(key).WashTime)
            dataList.Add(MODULE1.areaSetDataList(key).WashAmount)


        

        Next














        Funtion_FileIO.File_Save(Main, "AreaSet.ini", dataList)

        dataList.Clear()

    End Sub




    Private Sub AreaSet_LocalRadioButtonValueSetting()
        If _dataform.radio_MeterSupply.Checked = True Then
            MODULE1.radio_AreaSet_SupplyType = 0
        Else
            MODULE1.radio_AreaSet_SupplyType = 1
        End If
    End Sub

    Private Sub AreaSetDataSetting()
        For i As Integer = 1 To 12
            Dim key As String = "Area" + i.ToString

            MODULE1.areaSetDataList(key).ECAline = ControlListValue(key).Cb_ec_aline
            MODULE1.areaSetDataList(key).ECBline = ControlListValue(key).Cb_ec_bline
            MODULE1.areaSetDataList(key).ECDline = ControlListValue(key).Cb_ec_dline
            MODULE1.areaSetDataList(key).ECEline = ControlListValue(key).Cb_ec_eline
            MODULE1.areaSetDataList(key).ECValue = ControlListValue(key).Ud_EC

            MODULE1.areaSetDataList(key).PhCline = ControlListValue(key).Cb_ph_Cline
            MODULE1.areaSetDataList(key).PhDline = ControlListValue(key).Cb_ph_Dline
            MODULE1.areaSetDataList(key).PhValue = ControlListValue(key).Ud_Ph

            MODULE1.areaSetDataList(key).SupplyTime = ControlListValue(key).Ud_supplyTime

            MODULE1.areaSetDataList(key).SupplyPort = ControlListValue(key).Ud_supplyPort
            MODULE1.areaSetDataList(key).OneSupply = ControlListValue(key).Ud_oneSupply
            MODULE1.areaSetDataList(key).SupplyAmount = ControlListValue(key).Ud_supplyAmount

            MODULE1.areaSetDataList(key).IsReady = ControlListValue(key).Cb_isReady
            MODULE1.areaSetDataList(key).ReadyTime = ControlListValue(key).Ud_ReadyTime
            MODULE1.areaSetDataList(key).IsOnlyWather = 0


            MODULE1.areaSetDataList(key).IsWash = ControlListValue(key).Cb_isWash
            MODULE1.areaSetDataList(key).WashTime = ControlListValue(key).Ud_WashTime
            MODULE1.areaSetDataList(key).WashAmount = ControlListValue(key).Ud_WashAmount

        Next
    End Sub



   
End Module

