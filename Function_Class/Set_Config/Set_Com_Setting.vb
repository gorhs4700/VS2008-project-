Public Module Set_Com_Setting
    Dim dataList As List(Of String) = New List(Of String)
    Dim _dataform As Set_Config
    Dim Data As String = ""







    Sub dataSave(ByVal form As Set_Config)

        _dataform = form

        Set_Com_LocalRadioValueSetting()
        Set_Com_LocalUpDownButtonValueSetting()


        Set_Com_SeverValueSetting()
        Set_Com_CheckBoxSetting()
        ServerSetting()


        If MODULE1.radio_SetCom(0) = 0 Then
            If AsyncSocket.isConnected = False Then bb()
        ElseIf MODULE1.radio_SetCom(0) = 1 Then
            If Main.SmartTCPClient1.IsConnect = False Then Viewer_Connect2()
        Else
            If AsyncSocket.isConnected = True Then AsyncSocket.Close()
            If Main.SmartTCPClient1.IsConnect = True Then Main.SmartTCPClient1.Close()
        End If




        dataList.Add(_dataform.radio_FarmserverY.Checked.ToString)
        dataList.Add(_dataform.radio_WellsysServerY.Checked.ToString)

        dataList.Add(_dataform.radio_serverN.Checked.ToString)


        dataList.Add(_dataform.radio_R.Checked.ToString)
        dataList.Add(_dataform.radio_MR.Checked.ToString)
        dataList.Add(_dataform.radio_N.Checked.ToString)

        dataList.Add(_dataform.ud_COM.Value.ToString)
        dataList.Add(_dataform.label_deviceIp.Text)
        dataList.Add(_dataform.label_deviceSerialNumber.Text)
        dataList.Add(_dataform.label_devicePort.Text)
        dataList.Add(_dataform.label_deviceServer.Text)
        dataList.Add(_dataform.cb_password.Checked)
        dataList.Add(_dataform.label_deviceGateWay.Text)
        dataList.Add(_dataform.radio_etcServer.Checked.ToString)
        dataList.Add(_dataform.txt_etcip.Text)
        dataList.Add(_dataform.txt_etcport.Text)

        Funtion_FileIO.File_Save(Main, "Set_Com.ini", dataList)

        dataList.Clear()

    End Sub


    Private Sub Set_Com_LocalRadioValueSetting()

        '서버연결 여부 0
        If _dataform.radio_FarmserverY.Checked = True Then
            MODULE1.radio_SetCom(0) = 0
        ElseIf _dataform.radio_WellsysServerY.Checked = True Then
            MODULE1.radio_SetCom(0) = 1
        ElseIf _dataform.radio_etcServer.Checked = True Then
            MODULE1.radio_SetCom(0) = 2
        Else
            MODULE1.radio_SetCom(0) = 3
            AsyncSocket.Close()
        End If

        '원격 작동
        If _dataform.radio_R.Checked = True Then
            MODULE1.radio_SetCom(1) = 0
        ElseIf _dataform.radio_MR.Checked = True Then
            MODULE1.radio_SetCom(1) = 1
        Else
            MODULE1.radio_SetCom(1) = 2
        End If

    End Sub

    Private Sub Set_Com_LocalUpDownButtonValueSetting()

        If _dataform.ud_COM.Value <> MODULE1.ud_SetCom(0) Then
            MODULE1.ud_SetCom(0) = _dataform.ud_COM.Value
            ComPortSetting()
        End If


    End Sub


    Sub ComPortSetting()
        If Main.SmartSerialPort1.IsOpen = True Then Main.SmartSerialPort1.Close()

        If cb_SetBase(0) = True Or cb_SetBase(1) = True Or cb_SetBase(2) = True And radio_SetBase(12) = 0 Then ' [phg] 기초사항설정 주변장치
            If Main.SmartSerialPort1.IsOpen = False Then
                If ud_SetCom(0) = 3 Then
                    Main.SmartSerialPort1.PortNo = SmartX.SmartSerialPort.COMPORTNO.COM3                  '포트 설정
                Else
                    Main.SmartSerialPort1.PortNo = SmartX.SmartSerialPort.COMPORTNO.COM2                  '포트 설정
                End If
                Main.SmartSerialPort1.Baud_Rate = SmartX.SmartSerialPort.BAUDRATE._38400bps     '보드레이트 설정
                Main.SmartSerialPort1.FrameBufferSize = 40000                                     '버퍼사이즈 설정
                Main.SmartSerialPort1.ReadTimeout = 20                                            'ReadTimeout 설정

                Main.SmartSerialPort1.ErrorCode_Location = SmartX.SmartSerialPort.ERRORCODELOCATION.HEADER    'Error 위치 설정
                Main.SmartSerialPort1.FrameSeparationType = SmartX.SmartSerialPort.FRAMESEPARATIONTYPES.STXANDETX 'NONEFRAME_READTIMEOUT 'FrameType 설정
                Main.SmartSerialPort1.RS485SoftwareDetection = False                                 '485 Software 설정
                Main.SmartSerialPort1.ReceiveFrameDebugMode = False                                  'Debug모드 설정
                Main.SmartSerialPort1.ErrorCheckMode = SmartX.SmartSerialPort.ERRORCHECK.NONE        'Error 모드 설정
                Main.SmartSerialPort1.ErrorCheckCodeType = SmartX.SmartSerialPort.ERRORCHECKCODETYPES.BINARY 'ErrorCode의 타입을 설정
                Main.SmartSerialPort1.ReceiveDetect = SmartX.SmartSerialPort.RECEIVEDETECTTYPE.EVENT_QUEUE    'Event, Polling 선택

                Try
                    If Main.SmartSerialPort1.IsOpen = False Then Main.SmartSerialPort1.Open()

                Catch __unusedIOException1__ As System.IO.IOException
                    '  SmartX.SmartMessageBox.Show("포트가 존재하지 않습니다.")
                    Main.SmartSerialPort1.Close()
                End Try

            End If
        Else
            If Main.SmartSerialPort1.IsOpen = True Then Main.SmartSerialPort1.Close()
        End If
    End Sub

    Private Sub Set_Com_SeverValueSetting()
        MODULE1.deviceIp = _dataform.label_deviceIp.Text.Replace(" ", "")
        MODULE1.deviceSerialNumber = _dataform.label_deviceSerialNumber.Text.Replace(" ", "")
        MODULE1.devicePort = _dataform.label_devicePort.Text.Replace(" ", "")
        MODULE1.deviceServerIP = _dataform.label_deviceServer.Text.Replace(" ", "")
        MODULE1.deviceGateway = _dataform.label_deviceGateWay.Text.Replace(" ", "")
        MODULE1.deviceEtcIP = _dataform.txt_etcip.Text.Replace(" ", "")
        MODULE1.deviceEtcPort = _dataform.txt_etcport.Text.Replace(" ", "")
        my_id = MODULE1.deviceSerialNumber
    End Sub


    Private Sub Set_Com_CheckBoxSetting()
        cb_SetCom(0) = _dataform.cb_password.Checked
    End Sub

    Private Sub ServerSetting()
        Try
            Main.SmartConfigs1.IPSettings.DHCPEnable = False
            Main.SmartConfigs1.IPSettings.DeviceIP = MODULE1.deviceIp
            Main.SmartConfigs1.IPSettings.GateWay = MODULE1.deviceGateway
            Main.SmartConfigs1.IPSettings.SubNetMask = "255.255.255.0"
            Main.SmartConfigs1.IPSettings.PrimaryDNS = "168.126.63.1" '
            SmartX.SmartConfigs.RegistryAllSave()
            'Main.SmartConfigs1.RegistryAllSave()
        Catch ex As Exception
            ex.ToString()
        End Try
        

    End Sub


End Module

