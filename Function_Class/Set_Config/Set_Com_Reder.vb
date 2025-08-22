Public Module Set_Com_Reder
    Dim dataPointList As Dictionary(Of String, Integer) = New Dictionary(Of String, Integer)
    Dim dataList() As String
    Dim _dataform As Set_Config






    Sub Set_Com_Init()

        dataPointList.Add("radio_FarmserverY", 0) '서버연결여부
        dataPointList.Add("radio_WellsysServerY", 1) '서버연결여부

        dataPointList.Add("radio_serverN", 2)
        dataPointList.Add("radio_R", 3) '원격작동
        dataPointList.Add("radio_MR", 4)
        dataPointList.Add("radio_N", 5)
        dataPointList.Add("ud_COM", 6)
        dataPointList.Add("label_deviceIp", 7)
        dataPointList.Add("label_deviceSerialNumber", 8)
        dataPointList.Add("label_devicePort", 9)
        dataPointList.Add("label_deviceServer", 10)

        dataPointList.Add("cb_password", 11)

        dataPointList.Add("label_deviceGateway", 12)
        dataPointList.Add("radio_EtcServerY", 13) '서버연결여부
        dataPointList.Add("label_etcip", 14)
        dataPointList.Add("label_etcport", 15)


    End Sub


    Sub DataLoad(ByVal form As Set_Config, ByVal path As String)

        _dataform = form
        Dim data As String = Funtion_FileIO.File_Load(Main, path)
        If data = "" Then
            loadError = loadError & ",s5"
            Return
        End If
        dataList = data.Split(",")


        Try
            Set_Com_Init()

            Set_Com_LocalRadioValueLoad()
            Set_Com_LocalUpDownButtonValueLoad()
            Set_Com_ServerValueLoad()
            Set_Com_CheckBoxValueLoad()

            Dim SetComPageEvent As SetComPageEvent = New SetComPageEvent()


        Catch ex As Exception
            loadError = loadError & ",s5"
        End Try





    End Sub


    Private Sub Set_Com_LocalRadioValueLoad()

        '서버연결 여부 0
        If EtcFuntion.String_Check(DataValue("radio_FarmserverY"), NullCheckList.checkBox) = True Then
            MODULE1.radio_SetCom(0) = 0
        ElseIf EtcFuntion.String_Check(DataValue("radio_WellsysServerY"), NullCheckList.checkBox) = True Then
            MODULE1.radio_SetCom(0) = 1
        ElseIf EtcFuntion.String_Check(DataValue("radio_EtcServerY"), NullCheckList.checkBox) = True Then
            MODULE1.radio_SetCom(0) = 2
        Else
            MODULE1.radio_SetCom(0) = 3
        End If

        '원격 작동
        If EtcFuntion.String_Check(DataValue("radio_R"), NullCheckList.checkBox) = True Then
            MODULE1.radio_SetCom(1) = 0
        ElseIf EtcFuntion.String_Check(DataValue("radio_MR"), NullCheckList.checkBox) = True Then
            MODULE1.radio_SetCom(1) = 1
        Else
            MODULE1.radio_SetCom(1) = 2
        End If

    End Sub

    Private Sub Set_Com_LocalUpDownButtonValueLoad()
        MODULE1.ud_SetCom(0) = EtcFuntion.String_Check(DataValue("ud_COM"), NullCheckList.intValue)
    End Sub

    Private Sub Set_Com_ServerValueLoad()
        MODULE1.deviceIp = EtcFuntion.String_Check(DataValue("label_deviceIp"), NullCheckList.text)
        MODULE1.deviceSerialNumber = EtcFuntion.String_Check(DataValue("label_deviceSerialNumber"), NullCheckList.text)
        MODULE1.devicePort = EtcFuntion.String_Check(DataValue("label_devicePort"), NullCheckList.text)
        MODULE1.deviceServerIP = EtcFuntion.String_Check(DataValue("label_deviceServer"), NullCheckList.text)
        MODULE1.deviceGateway = EtcFuntion.String_Check(DataValue("label_deviceGateway"), NullCheckList.text)
        MODULE1.deviceEtcIP = EtcFuntion.String_Check(DataValue("label_etcip"), NullCheckList.text)
        MODULE1.deviceEtcPort = EtcFuntion.String_Check(DataValue("label_etcport"), NullCheckList.text)
        my_id = MODULE1.deviceSerialNumber
    End Sub



    Private Sub Set_Com_CheckBoxValueLoad()
        cb_SetCom(0) = EtcFuntion.String_Check(DataValue("cb_password"), NullCheckList.checkBox)

    End Sub

    Function DataValue(ByVal key As String) As String
        If dataList.Length - 2 >= dataPointList(key) Then
            Return dataList(dataPointList(key))
        End If
        Return ""
    End Function
    Sub Radio_Check(ByRef radiobtn As SmartX.SmartRadioButton, ByRef isCheck As Boolean)

        If isCheck = True Then
            radiobtn.Checked = True

        End If

    End Sub
End Module
