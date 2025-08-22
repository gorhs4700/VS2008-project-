
Module mscom0

    'Public Sub mscom2_recv(ByVal form As Main)
    '    Try
    '        If form.mscom2.BytesToRead >= 52 Then
    '            form.mscom2.Read(rx_buff, 0, form.mscom2.BytesToRead)
    '            Receive_Data2(form)
    '            If form.mscom2.IsOpen = True Then form.mscom2.DiscardInBuffer()
    '            form.mscom2.ReceivedBytesThreshold = 52
    '        Else

    '        End If

    '    Catch exp As Exception

    '        exp.ToString()
    '    End Try
    'End Sub

    Public Sub rs485_recv(ByVal form As Main)

        Dim data2(240) As Byte
        Dim check(2) As Byte
        Dim data3(240) As Byte
        Try
            If form.mscom3.BytesToRead > 7 Then
                form.mscom3.Read(data2, 0, form.mscom3.BytesToRead)
                form.mscom3.DiscardInBuffer()

                If data2(0) = 0 Then
                    For value As Integer = 1 To 239
                        data3(value - 1) = data2(value)
                    Next
                Else
                    data3 = data2
                End If

                Receive_rs485(data3, form)


                '     MessageBox.Show("ok")
            Else
                ' MessageBox.Show(form.mscom3.BytesToRead)
            End If

        Catch exp As Exception
            '  MessageBox.Show(exp.ToString())
            exp.ToString()
        End Try
    End Sub



    Public Sub Receive_rs485(ByRef data() As Byte, ByVal frm As Main)
        Dim check(2) As Byte
        Dim changeData As List(Of Integer) = New List(Of Integer)

        Dim arry As String = ""
        Dim convertData(2) As Byte
        check = fn_makeCRC16_byte(data, 6)
        Try
            If data(6) <> check(0) Or data(7) <> check(1) Then 'crc 체크
                Return
            End If


            Dim id As Byte = data(0)                      '센서이름        '양액기 id는 임의로 7
            Dim fun As Byte = data(1)                     '보내는 함수 이름
            Dim fun2 As Byte = data(2)                     '보내는 함수 이름

            If id = 12 Then
                If fun = 3 Then
                    slaveUIBit = True
                    sendData = fun2
                End If
                tx_send(id, fun, frm)
            End If
        Catch exp As Exception
            exp.ToString()
        End Try


    End Sub

    Private Function Temp_Cal(ByRef ADC As String, ByVal index As Integer) As Single

        Dim ad As Single = 0
        temp_Volt(index) = Convert.ToSingle(ADC) * temp_ADC2Volt(index) / 1000000 '무선환경센서1번 온도 현재전압
        ad = ((temp_Volt(index) / 3.3) * 218.75) - 66.875 '----------------------------

        Return ad

    End Function

    '습도값
    Private Function Humi_Cal(ByRef ADC As String, ByVal index As Integer) As Single
        Dim ad As Single = 0

        humidi_Volt(index) = Convert.ToSingle(ADC) * humidi_ADC2Volt(index) / 1000
        ad = ((humidi_Volt(index) / 3300) * 125) - 12.5

        Return ad
    End Function

    'CO2값 3.602
    Private Function CO2_Cal(ByRef ADC As String, ByVal index As Integer) As Single
        Dim ad As Single = 0

        co2_Volt(index) = Convert.ToSingle(ADC) * co2_ADC2Volt(index) / 1000000
        ad = ((co2_Volt(index) - 0.5) / 4) * 5000

        Return ad

    End Function



    Public Sub Receive_Data2(ByVal Line As String)
        Dim i As Integer, k As Integer, j(3) As Single
        Dim ZB_DA As String = ""

        Try

            
            'For i = 0 To 51
            '    ZB_DA += Chr(rx_buff(i))
            'Next i

            ' textTset8 = Line
            If Line.Substring(0, 3) = "+GP" Then
                Dim Data() As String = Line.Split(",")

                Select Case Data(2)
                    Case "0380"
                        Dim ZB_temp1Value As Single = Humi_Cal(Data(3), 0) + Global_value.Set_Config_Form.ud_rHumidity_correctionV_A.Value  '습도
                        ZB_temp1_A(0) = Format(ZB_temp1Value, "##0.0")
                        If ZB_temp1_A(0) >= 100 Then
                            ZB_temp1_A(0) = 99.9
                        End If

                        ZB_temp1_A(1) = Format(Temp_Cal(Data(4), 0) + Global_value.Set_Config_Form.ud_rTemp_correctionV_A.Value, "##0.0")
                        ZB_temp1_A(2) = Format(CO2_Cal(Data(5), 0) + (CO2_Cal(Data(5), 0) * MODULE1.ud_SensorCorrenction(9) * 0.01), "##00")            'co2

                        ex_cnt_A(1) = 0               '확장통신카운터
                        ex_rxd_bit_A(1) = 0           '확장통신
                        ex_rxd_bit_A(0) = 0   '통신에러카운터 초기화
                        ex_cnt_A(0) = 0

                    Case "0580"
                        '   Dim ZB_temp1Value As Single = Humi_Cal(Data(3), 0) + Global_value.Set_Config_Form.ud_rHumidity_correctionV_B.Value  '습도
                        ' ZB_temp1_B(0) = Format(ZB_temp1Value, "##0.0")
                        If ZB_temp1_B(0) >= 100 Then
                            ZB_temp1_B(0) = 99.9
                        End If

                        '      ZB_temp1_B(1) = Format(Temp_Cal(Data(4), 0) + Global_value.Set_Config_Form.ud_rTemp_correctionV_B.fValue, "##0.0")
                        '     ZB_temp1_B(2) = Format(CO2_Cal(Data(5), 0) + (CO2_Cal(Data(5), 0) * MODULE1.ud_SensorCorrenction(12) * 0.01), "##00")            'co2

                        ex_cnt_B(1) = 0               '확장통신카운터
                        ex_rxd_bit_B(1) = 0           '확장통신
                        ex_rxd_bit_B(0) = 0   '통신에러카운터 초기화
                        ex_cnt_B(0) = 0

                End Select

            ElseIf Line.Substring(0, 3) = "+DA" Then

                Dim Data() As String = Line.Split(",")

                Select Case Data(2)
                    Case "6"                                       '배액 ec ,ph



                        out_ec_A = Convert.ToSingle(Data(6))        '배지ec
                        out_ph_A = Convert.ToSingle(Data(7))      '배지ph
                        ul_cnt_A(0) = Convert.ToSingle(Data(8))    '배액량




                        ex_cnt_A(2) = 0               '확장통신카운터
                        ex_rxd_bit_A(2) = 0           '확장통신
                        ex_rxd_bit_A(0) = 0   '통신에러카운터 초기화
                        ex_cnt_A(0) = 0


                    Case "7"


                        ZB_BUF_EX_A(0) = Convert.ToSingle(Data(3))        '배지온도
                        ZB_BUF_EX_A(1) = Convert.ToSingle(Data(5))        '배지무게
                        ZB_BUF_EX_A(2) = Convert.ToSingle(Data(4))      '배지함수율


                        ex_cnt_A(3) = 0               '확장통신카운터
                        ex_rxd_bit_A(3) = 0           '확장통신

                        ex_rxd_bit_A(3) = 0           '확장통신
                        ex_rxd_bit_A(0) = 0   '통신에러카운터 초기화
                        ex_cnt_A(0) = 0


                    Case "8"
                        ZB_BUF_EX_A(0) = Convert.ToSingle(Data(3))        '배지온도
                        ZB_BUF_EX_A(1) = Convert.ToSingle(Data(5))        '배지무게
                        ZB_BUF_EX_A(2) = Convert.ToSingle(Data(4))       '배지함수율
                        out_ec_A = Convert.ToSingle(Data(6))         '배지ec
                        out_ph_A = Convert.ToSingle(Data(7))        '배지ph
                        ul_cnt_A(0) = Convert.ToSingle(Data(8))     '배액량


                        ex_cnt_A(2) = 0               '확장통신카운터
                        ex_rxd_bit_A(2) = 0           '확장통신
                        ex_cnt_A(3) = 0               '확장통신카운터
                        ex_rxd_bit_A(3) = 0           '확장통신
                        ex_rxd_bit_A(0) = 0   '통신에러카운터 초기화
                        ex_cnt_A(0) = 0

                        'Case "1001"                                       '배액 ec ,ph



                        '    out_ec_B = Convert.ToSingle(Data(6))        '배지ec
                        '    out_ph_B = Convert.ToSingle(Data(7))      '배지ph
                        '    ul_cnt_B(0) = Convert.ToSingle(Data(8))    '배액량




                        '    ex_cnt_B(2) = 0               '확장통신카운터
                        '    ex_rxd_bit_B(2) = 0           '확장통신

                        '    ex_rxd_bit_B(0) = 0   '통신에러카운터 초기화
                        '    ex_cnt_B(0) = 0

                        'Case "1002"


                        '    ZB_BUF_EX_B(0) = Convert.ToSingle(Data(3))        '배지온도
                        '    ZB_BUF_EX_B(1) = Convert.ToSingle(Data(5))        '배지무게
                        '    ZB_BUF_EX_B(2) = Convert.ToSingle(Data(4))      '배지함수율


                        '    ex_cnt_B(3) = 0               '확장통신카운터
                        '    ex_rxd_bit_B(3) = 0           '확장통신

                        '    ex_rxd_bit_B(3) = 0           '확장통신



                        'Case "1003"
                        '    ZB_BUF_EX_B(0) = Convert.ToSingle(Data(3))        '배지온도
                        '    ZB_BUF_EX_B(1) = Convert.ToSingle(Data(5))        '배지무게
                        '    ZB_BUF_EX_B(2) = Convert.ToSingle(Data(4))       '배지함수율
                        '    out_ec_B = Convert.ToSingle(Data(6))         '배지ec
                        '    out_ph_B = Convert.ToSingle(Data(7))        '배지ph
                        '    ul_cnt_B(0) = Convert.ToSingle(Data(8))     '배액량


                        '    ex_cnt_B(2) = 0               '확장통신카운터
                        '    ex_rxd_bit_B(2) = 0           '확장통신
                        '    ex_cnt_B(3) = 0               '확장통신카운터
                        '    ex_rxd_bit_B(3) = 0           '확장통신
                        '    ex_rxd_bit_B(0) = 0   '통신에러카운터 초기화
                        '    ex_cnt_B(0) = 0
                End Select

            End If







        Catch exp As Exception
            exp.ToString()

        End Try


    End Sub

    Sub Receive_Data1(ByVal Line As String)
        Dim i As Integer, k As Integer, j(3) As Single
        Dim ZB_DA As String = ""

        Try


            'For i = 0 To 51
            '    ZB_DA += Chr(rx_buff(i))
            'Next i


            Dim Data() As String = Line.Split(",")


            Select Case Data(0)



                Case "8"
                    ZB_BUF_EX_A(0) = Convert.ToSingle(Data(1))        '배지온도
                    ZB_BUF_EX_A(1) = Convert.ToSingle(Data(3))        '배지무게
                    ZB_BUF_EX_A(2) = Convert.ToSingle(Data(2))       '배지함수율
                    out_ec_A = Convert.ToSingle(Data(4))         '배지ec
                    out_ph_A = Convert.ToSingle(Data(5))        '배지ph
                    ul_cnt_A(0) = Convert.ToSingle(Data(6))     '배액량


                    ex_cnt_A(2) = 0               '확장통신카운터
                    ex_rxd_bit_A(2) = 0           '확장통신
                    ex_cnt_A(3) = 0               '확장통신카운터
                    ex_rxd_bit_A(3) = 0           '확장통신
                    ex_rxd_bit_A(0) = 0   '통신에러카운터 초기화
                    ex_cnt_A(0) = 0
                    'Case "1001"
                    '    ZB_BUF_EX_B(0) = Convert.ToSingle(Data(1))        '배지온도
                    '    ZB_BUF_EX_B(1) = Convert.ToSingle(Data(3))        '배지무게
                    '    ZB_BUF_EX_B(2) = Convert.ToSingle(Data(2))       '배지함수율
                    '    out_ec_B = Convert.ToSingle(Data(4))         '배지ec
                    '    out_ph_B = Convert.ToSingle(Data(5))        '배지ph
                    '    ul_cnt_B(0) = Convert.ToSingle(Data(6))     '배액량


                    '    ex_cnt_B(2) = 0               '확장통신카운터
                    '    ex_rxd_bit_B(2) = 0           '확장통신
                    '    ex_cnt_B(3) = 0               '확장통신카운터
                    '    ex_rxd_bit_B(3) = 0           '확장통신
                    '    ex_rxd_bit_B(0) = 0   '통신에러카운터 초기화
                    '    ex_cnt_B(0) = 0
            End Select
   








        Catch exp As Exception
            exp.ToString()

        End Try
    End Sub


    'Public Sub mscom0_recv(ByVal form As Main)
    '    Dim n As Integer = 0
    '    Try
    '        If form.mscom0.BytesToRead >= 100 Then
    '            form.mscom0.Read(rx_buff, 0, form.mscom0.BytesToRead)
    '            If form.mscom0.IsOpen = True Then form.mscom0.DiscardInBuffer()
    '            form.mscom0.ReceivedBytesThreshold = 100
    '            Receive_Data(n, form)

    '            If ok(0) = 1 Then
    '                rx_ert = 0
    '                ok(0) = 0
    '                rxd_led = 1
    '                rx_on = 1   '통신작동
    '                dataMov0(form) '데이터이동
    '                If main_st = 0 Then Exit Sub '#############
    '                dataWrite(form) '데이터전송
    '                If form.mscom0.IsOpen = True Then form.mscom0.DiscardInBuffer()
    '                form.mscom0.ReceivedBytesThreshold = 100
    '            End If
    '        Else
    '            If form.mscom0.IsOpen = True Then form.mscom0.DiscardInBuffer()
    '            form.mscom0.ReceivedBytesThreshold = 100
    '        End If

    '    Catch exp As Exception
    '        If form.mscom0.IsOpen = True Then form.mscom0.DiscardInBuffer()
    '    End Try

    'End Sub

    'Sub dataMov0(ByVal form As Main)

    '    rx_chk = rx_data(1)
    '    If rx_data(1) = 12 Then wda_rx(0) = 0 '관수데이터 
    '    If rx_data(1) = 12 Then rx_chk = 0 '관수데이터
    'End Sub
    'Sub chk_ss()
    '    sss2(0) = (sss1(0) * 10) \ 10
    '    sss2(1) = (sss1(0) * 10) Mod 10
    '    If sss2(0) < 0 Then
    '        sss2(0) = sss2(0) + 100
    '    End If
    'End Sub
    'Sub chk_ss1()
    '    sss2(0) = sss1(0) \ 10
    '    sss2(1) = sss1(0) Mod 10
    'End Sub
    'Sub chk_ss2()
    '    sss2(0) = (sss1(0) * 100) \ 100
    '    sss2(1) = (sss1(0) * 100) Mod 100
    'End Sub
    'Sub chk_ss3()
    '    sss2(0) = (sss1(0) * 100) \ 10
    '    sss2(1) = (sss1(0) * 100) Mod 10
    'End Sub
    'Sub chk_ss4()
    '    sss2(0) = sss1(0) \ 100
    '    sss2(1) = sss1(0) Mod 100
    'End Sub
    'Sub chk_ss5()
    '    Try
    '        If sss1(0) > 0 Then
    '            sss2(0) = (sss1(0) * 10) \ 100
    '            sss2(1) = (sss1(0) * 10) Mod 100
    '        Else
    '            sss2(0) = 0
    '            sss2(1) = 0
    '        End If
    '    Catch exp As Exception
    '        sss2(0) = 0
    '        sss2(1) = 0
    '    End Try
    'End Sub
    'Sub dataWrite(ByVal form As Main)

    '    Select Case rx_chk
    '        Case 0
    '            tx_da1(form)
    '            stso_bit(0) = rx_data(6)
    '        Case 1
    '            wda_rx(0) = 1
    '            tx_da2(form)
    '        Case 2
    '            wda_rx(0) = 2
    '            rx_da2(form)
    '            tx_da1(form)
    '        Case 3
    '            wda_rx(0) = 3
    '            tx_da3(form)
    '        Case 4
    '            wda_rx(0) = 4
    '            rx_da4(form)
    '            tx_da1(form)
    '        Case 5
    '            wda_rx(0) = 5
    '            tx_da5(form)
    '        Case 6
    '            wda_rx(0) = 6
    '            rx_da6(form)
    '            tx_da1(form)
    '        Case 7
    '            wda_rx(0) = 7
    '            tx_da7(form)
    '        Case 8
    '            wda_rx(0) = 8
    '            rx_da8(form)
    '            tx_da1(form)
    '    End Select
    'End Sub
    Sub rx_da2(ByVal form As Main)        '복합제어 설정수신
        Dim k As Integer
        '  If rx_data(97) = 81 Then
        '    S2CB1(0) = rx_data(6)                               '복합제어시간    [phg] 사용불가
        '    S2CB1(1) = rx_data(7)                               '
        '    S2CB1(2) = rx_data(8)                               '
        '    S2CB1(3) = rx_data(9)                               '
        '    S2CB1(4) = rx_data(10)                               '

        '    S2CB2(0) = rx_data(11)                               '복합제어시간
        '    S2CB2(1) = rx_data(12)                               '
        '    S2CB2(2) = rx_data(13)                               '
        '    S2CB2(3) = rx_data(14)                               '
        '    S2CB2(4) = rx_data(15)                               '

        '    S2CB3(0) = rx_data(16)                               '복합제어시간
        '    S2CB3(1) = rx_data(17)                               '
        '    S2CB3(2) = rx_data(18)                               '
        '    S2CB3(3) = rx_data(19)                               '

        '    S2CB4(0) = rx_data(20)                               '복합제어시간
        '    S2CB4(1) = rx_data(21)                               '
        '    S2CB4(2) = rx_data(22)                               '
        '    S2CB4(3) = rx_data(23)                               '

        '    S2CB5(0) = rx_data(24)                               '복합제어시간
        '    S2CB5(1) = rx_data(25)                               '
        '    S2CB5(2) = rx_data(26)                               '
        '    S2CB5(3) = rx_data(27)                               '

        '    S2CB6(0) = rx_data(28)                               '복합제어시간
        '    S2CB6(1) = rx_data(29)                               '
        '    S2CB6(2) = rx_data(30)                               '
        '    S2CB6(3) = rx_data(31)                               '
        '    ' S2CB6(4) = rx_data8(32)                               '복합제어시간
        '    S2CB6(5) = rx_data(32)                               '
        '    S2CB6(6) = rx_data(33)                               '
        '    S2CB6(7) = rx_data(34)                               '
        '    S2CB6(8) = rx_data(35)                               '
        '    ' S2CB6(9) = rx_data8(37)                               '

        '    S2CB7(0) = rx_data(36)                               '복합제어시간
        '    S2CB7(1) = rx_data(37)                               '
        '    S2CB7(2) = rx_data(38)                               '
        '    S2CB7(3) = rx_data(39)                               '
        '    ' S2CB7(4) = rx_data8(42)                               '복합제어시간
        '    S2CB7(5) = rx_data(40)                               '
        '    S2CB7(6) = rx_data(41)                               '
        '    S2CB7(7) = rx_data(42)                               '
        '    S2CB7(8) = rx_data(43)                               '
        '    ' S2CB7(9) = rx_data8(47)                               '

        '    S2CB8(0) = rx_data(44)                               '
        '    S2CB8(1) = rx_data(45)                               '
        '    S2CB8(2) = rx_data(46)

        '    S2CK13(0) = rx_data(47)
        '    S2CK13(1) = rx_data(48)
        '    S2CK13(2) = rx_data(49)
        '    S2CK13(3) = rx_data(50)

        '    S2CK14(0) = rx_data(51)
        '    S2CK14(1) = rx_data(52)
        '    S2CK14(2) = rx_data(53)
        '    S2CK14(3) = rx_data(54)
        '    S2CK14(4) = rx_data(55)
        '    S2CK14(5) = rx_data(56)

        '    S2CB1(5) = rx_data(57)      '(((((
        '    S2CB2(5) = rx_data(58)

        '    S2CB9(0) = rx_data(59)      '<<<<<<                            '
        '    S2CB9(1) = rx_data(60)                               '
        '    S2CB9(2) = rx_data(61)

        '    rx_chk = 0

        '    rx_bf2 = " "

        '    For k = 0 To 61              ' 시간
        '        rx_bf2 += Str(rx_data(k)) '0  15
        '    Next k
        '    rxdata_chk(0) = 1
        'Else
        '    rxdata_bf = "복합설정 수신실패 !!"
        'End If
    End Sub
    Sub rx_da4(ByVal form As Main)        ' 설정수신
        Dim x As Integer, y As Integer, k As Integer
        tap_no = rx_data(2)
        Try
            'If rx_data(97) = 82 Then
            '    radio_AreaSet_SupplyType = rx_data(6)                               '복합제어시간
            '    S0CK1(0) = rx_data(7)                               '
            '    S0CK1(1) = rx_data(8)                               '
            '    S0CK1(2) = rx_data(9)                               '
            '    S0LB0 = Val(rx_data(10))                               '
            '    S0ST_BT3 = rx_data(11)                               '복합제어시간
            '    radio_ControlMode(0) = rx_data(12)                               '
            '    'gs(tap_no).S0CK3(11) = rx_data(4)   [phg] 기존꺼와 상이함

            '    y = 13
            '    For x = 0 To 11
            '          zon(tap_no).gg(x).S0LB1(0) = rx_data(y) / 10 [phg] 기존꺼와 상이함
            '        y = y + 1
            '    Next x
            '    y = 25
            '    For x = 0 To 11
            '            zon(tap_no).gg(x).S0LB1(1) = rx_data(y) / 10 [phg] 기존꺼와 상이함
            '        y = y + 1
            '    Next x

            '    y = 37
            '    For x = 0 To 11
            '         zon(tap_no).gg(x).S0LB1(3) = rx_data(y) [phg] 기존꺼와 상이함
            '        y = y + 1
            '    Next x

            '    y = 49
            '    For x = 0 To 11
            '      zon(tap_no).gg(x).S0LB1(4) = rx_data(y) * 10 [phg] 기존꺼와 상이함
            '        y = y + 1
            '    Next x

            '    y = 61
            '    For x = 0 To 11
            '         zon(tap_no).gg(x).S0LB1(2) = rx_data(y) / 10 [phg] 기존꺼와 상이함
            '        y = y + 1
            '    Next x
            '    y = 73
            '    For x = 0 To 11
            '          zon(tap_no).gg(x).S0LB1(5) = rx_data(y) [phg] 기존꺼와 상이함
            '        y = y + 1
            '    Next x
            '    S0CK1(3) = rx_data(85)
            '    gs(tap_no).S0CK3(0) = rx_data(86)  [phg] 기존꺼와 상이함
            '    gs(tap_no).S0CK3(1) = rx_data(87)
            '    gs(tap_no).S0CK3(2) = rx_data(88)
            '    gs(tap_no).S0CK3(3) = rx_data(89)
            '    gs(tap_no).S0CK3(4) = rx_data(90)
            '    gs(tap_no).S0CK3(5) = rx_data(91)
            '    gs(tap_no).S0CK3(6) = rx_data(92)
            '    gs(tap_no).S0CK3(7) = rx_data(93)
            '    gs(tap_no).S0CK3(8) = rx_data(94)
            '    gs(tap_no).S0CK3(9) = rx_data(95)
            '    gs(tap_no).S0CK3(10) = rx_data(96)
            '    rx_chk = 0
            '    rx_bf2 = " "
            '    For k = 0 To 56              ' 시간
            '        rx_bf2 += Str(rx_data(k)) '0  15
            '    Next k
            '    rxdata_chk(1) = 1
            '    mu_st()
            'Else
            '    rxdata_bf = "제어설정 수신실패 !!"
            'End If
        Catch exp As Exception
            exp.ToString()
        End Try
    End Sub
    Sub rx_da6(ByVal form As Main)        ' 시간설정수신
        Dim x As Integer, y As Integer

        'If rx_data(97) = 83 Then
        '    y = 6
        '    For x = 0 To 21
        '        S1CB1(x) = rx_data(y)
        '        y = y + 1
        '    Next x
        '    y = 28
        '    For x = 0 To 21
        '        S1CB2(x) = rx_data(y)
        '        y = y + 1
        '    Next x
        '    y = 50
        '    For x = 0 To 21
        '        S1CB3(x) = rx_data(y)
        '        y = y + 1
        '    Next x
        '    y = 72
        '    For x = 0 To 21
        '        S1CB4(x) = rx_data(y)
        '        y = y + 1
        '    Next x
        '    rxdata_chk(2) = 1       '  
        'Else
        '    rxdata_bf = "시간설정 수신실패 !!"
        'End If
    End Sub
    Sub rx_da8(ByVal form As Main)        ' 경보설정수신

        'If rx_data(97) = 84 Then
        '    ST3CK1(0) = rx_data(6) '00  14
        '    ST3CK1(1) = rx_data(7) '00  14

        '    ST3CK2(0) = rx_data(8) '00  14
        '    ST3CK2(1) = rx_data(9) '00  14
        '    ST3CK2(2) = rx_data(10) '00  14

        '    ST3CK3(0) = rx_data(11) '00  14
        '    ST3CK3(1) = rx_data(12) '00  14
        '    ST3CK3(2) = rx_data(13) '00  14

        '    ST3CK4(0) = rx_data(14) '00  14
        '    ST3CK4(1) = rx_data(15) '00  14
        '    ST3CK4(2) = rx_data(16) '00  14

        '    ST3CK5(0) = rx_data(17) '00  14
        '    ST3CK5(1) = rx_data(18) '00  14
        '    ST3CK5(2) = rx_data(19) '00  14

        '    ST3CK6(0) = rx_data(20) '00  14
        '    ST3CK6(1) = rx_data(21) '00  14
        '    ST3CK6(2) = rx_data(22) '00  14

        '    ST3LT1(0) = rx_data(23) / 10
        '    ST3LT1(1) = rx_data(24) / 10
        '    ST3LT1(2) = rx_data(25)
        '    ST3LT1(3) = rx_data(26) / 10

        '    ST3LT1(4) = rx_data(27) / 10 '00  14
        '    ST3LT1(5) = rx_data(28) * 10  '00  14
        '    ST3LT1(6) = rx_data(29)  '00  14
        '    ST3LT1(7) = rx_data(30) '00  14
        '    ST3LT1(8) = rx_data(31) '00  14

        '    ST6CB(0) = rx_data(32) '00  14
        '    ST6CB(1) = rx_data(33)  '00  14
        '    ST6CB(2) = rx_data(34) '00  14
        '    ST6CB(3) = rx_data(35) '00  14
        '    ST6CB(4) = rx_data(36) '00  14
        '    ' ST6CB(5) = rx_data(37)  '00  14

        '    rxdata_chk(3) = 1       '  
        'Else
        '    rxdata_bf = "경보설정 수신실패 !!"
        'End If
    End Sub

    'Sub tx_da1(ByVal form As Main)
    '    Dim w_data(100) As Byte, i2 As Integer, n As Integer

    '    ' Try
    '    If zone = 0 Then
    '        n = 0
    '    Else
    '        n = zone - 1
    '    End If

    '    If gu_no = 0 Then
    '        i2 = 0
    '    Else
    '        i2 = (gu_no - 1)
    '    End If
    '    If s0_jhw = 0 Then
    '        n = 0
    '    End If
    '    If i2 > 11 Then i2 = 11

    '    MSCom_clear(form)
    '    w_data(0) = 8   ' 아이디
    '    w_data(1) = Val(wda_rx(0))      ' 쓰기 명령
    '    w_data(2) = 0       ' 상위 어드레스
    '    w_data(3) = 17       ' 하위 어드레스
    '    w_data(4) = ST0LT(2)      ' 상위 데이터 수
    '    w_data(5) = 17       ' 하위 데이터 수 

    '    sss1(0) = temp_c(1)           '현재일사량###########
    '    chk_ss1()
    '    w_data(6) = sss2(0)
    '    w_data(7) = sss2(1)

    '    sss1(0) = ilsa1_temp          '누적일사량###########
    '    chk_ss3()
    '    w_data(8) = sss2(0)
    '    w_data(9) = sss2(1)

    '    If temp_c(0) >= 1 Then
    '        sss1(0) = temp_c(0)         '토양온도###########
    '        chk_ss()
    '        w_data(10) = sss2(0)
    '        w_data(11) = sss2(1)
    '    Else
    '        w_data(10) = 0
    '        w_data(11) = 0
    '    End If
    '    If temp_c(2) >= 99.4 Then
    '        sss1(0) = 99
    '    Else
    '        sss1(0) = Format(temp_c(2), "##0")         '토양습도###########
    '    End If

    '    If temp_c(2) < 5 Then
    '        sss1(0) = 0
    '    End If
    '    w_data(12) = sss1(0)

    '    sss2(0) = ST1LT1(3) / 10        '분당유량###########
    '    w_data(13) = sss2(0)

    '    w_data(14) = er_bit         '관수중지
    '    w_data(15) = S0CK1(3)       '오늘운전중지
    '    w_data(16) = rest_bit             '리부팅비트


    '    sss1(0) = guon1_cnt                 '시간공급시###########
    '    chk_ss1()
    '    w_data(17) = sss2(0)
    '    w_data(18) = sss2(1)

    '    sss1(0) = guon4_cnt                 '유량공급시###########
    '    chk_ss1()
    '    w_data(19) = sss2(0)
    '    w_data(20) = sss2(1)

    '    w_data(21) = (((tms_per2 * tms_per) / 100) * tms_per1) / 100    '관수제한
    '    w_data(22) = ilsa_set1 * 10                 '설정일사
    '    w_data(23) = guon2_cnt              '최소
    '    w_data(24) = 55 'guon3_cnt              '최대시간

    '    If S0ST_BT1 = 1 Then
    '        w_data(25) = tms_ch1 + 1             '진행횟수
    '    Else
    '        w_data(25) = tms_ch1               '진행횟수
    '    End If
    '    sss1(0) = wat_all1                  '일관수량
    '    chk_ss2()
    '    w_data(26) = sss2(0)
    '    w_data(27) = sss2(1)

    '    sss1(0) = Val(Format(Val(wat_all2), "######0"))     '총관수량
    '    chk_ss4()
    '    w_data(30) = sss2(1)
    '    sss1(0) = sss2(0)
    '    chk_ss4()
    '    w_data(28) = sss2(0)
    '    w_data(29) = sss2(1)                '총관

    '    If ts_day >= 0 Or ts_day < 2550 Then
    '        sss1(0) = ts_day                   '경과일
    '        chk_ss1()
    '    Else
    '        sss2(0) = 0
    '        sss2(1) = 0
    '    End If
    '    w_data(31) = sss2(0)
    '    w_data(32) = sss2(1)
    '    w_data(33) = 55
    '    w_data(34) = ujjg                   '운전주기
    '    w_data(35) = ujbs                    '운전방식
    '    w_data(36) = 55
    '    w_data(37) = S0ST_BT1       '관수시작
    '    w_data(38) = S0ST_BT        '일시정지
    '    w_data(39) = gu_cnt         '3단계구분
    '    w_data(40) = gu_no          '구역구분
    '    w_data(41) = wat_gu         '관수구분,복합,시간수동
    '    w_data(42) = tms_on         '제어시간대
    '    sss1(0) = ilsa_day
    '    chk_ss1()
    '    w_data(43) = sss2(0)     '
    '    w_data(44) = sss2(1)        '
    '    w_data(45) = Arl_on(0)       'ec
    '    w_data(46) = Arl_on(1)         'ph
    '    w_data(47) = Arl_on(2)        '유량경보
    '    w_data(48) = Arl_on(3)       '저수위
    '    w_data(49) = Arl_on(5)     '

    '    sss1(0) = ((zon(n).gg(i2).S0LB1(1) * 100) / 100) * 10      'ph설정
    '    w_data(50) = sss1(0)        '
    '    sss1(0) = (((zon(n).gg(i2).S0LB1(0) - vnt_cp(1)) + vnt_cp(0))) * 10    'ec설정
    '    w_data(51) = sss1(0)
    '    If wda_rx(0) = 55 Then                 ' 쓰기 명령 = 55 Then
    '        w_data(52) = Mid(wda_rx(1), 1, 1)        '
    '        w_data(53) = Mid(wda_rx(1), 2, 2)       '
    '        w_data(54) = Mid(wda_rx(1), 5, 2)        '
    '        w_data(55) = Mid(wda_rx(1), 8, 2) '
    '        w_data(56) = Mid(wda_rx(1), 11, 2) '종료분
    '        w_data(57) = Mid(wda_rx(1), 14, 2) '관수시간
    '        w_data(58) = Mid(wda_rx(1), 16, 2) '회차당관수량
    '        w_data(59) = Mid(wda_rx(1), 18, 2) '
    '        If Mid(wda_rx(1), 20, 3) < 256 Then '1구역관수량
    '            w_data(60) = Mid(wda_rx(1), 20, 3) '1구역관수량
    '        End If
    '        If Val(Mid(wda_rx(1), 23, 3)) < 256 Then
    '            w_data(61) = Mid(wda_rx(1), 23, 3) '2구역관수량       '
    '        End If
    '        If Val(Mid(wda_rx(1), 26, 3)) < 256 Then
    '            w_data(62) = Mid(wda_rx(1), 26, 3) '3구역관수량'
    '        End If
    '        If Val(Mid(wda_rx(1), 29, 3)) < 256 Then
    '            w_data(63) = Mid(wda_rx(1), 29, 3) '4구역관수량'
    '        End If
    '        If Val(Mid(wda_rx(1), 32, 3)) < 256 Then
    '            w_data(64) = Mid(wda_rx(1), 32, 3) '5구역관수량'
    '        End If
    '        If Val(Mid(wda_rx(1), 35, 3)) < 256 Then
    '            w_data(65) = Mid(wda_rx(1), 35, 3) '6구역관수량'
    '        End If
    '        If Val(Mid(wda_rx(1), 38, 3)) < 256 Then
    '            w_data(66) = Mid(wda_rx(1), 38, 3) '7구역관수량'
    '        End If
    '        If Val(Mid(wda_rx(1), 41, 3)) < 256 Then
    '            w_data(67) = Mid(wda_rx(1), 41, 3) '8구역관수량'
    '        End If
    '        If Val(Mid(wda_rx(1), 44, 3)) < 256 Then
    '            w_data(68) = Mid(wda_rx(1), 44, 3) '9구역관수량'
    '        End If
    '        If Val(Mid(wda_rx(1), 47, 3)) < 256 Then
    '            w_data(69) = Mid(wda_rx(1), 47, 3) '10구역관수량'
    '        End If
    '        If Val(Mid(wda_rx(1), 50, 3)) < 256 Then
    '            w_data(70) = Mid(wda_rx(1), 50, 3) '11구역관수량'
    '        End If
    '        If Val(Mid(wda_rx(1), 53, 3)) < 256 Then
    '            w_data(71) = Mid(wda_rx(1), 53, 3) '12구역관수량'
    '        End If
    '        w_data(72) = Mid(wda_rx(1), 56, 2) '퇴수수'        '
    '        w_data(73) = Mid(wda_rx(1), 58, 2) '퇴수수'        '
    '    Else
    '        If temp_c(3) >= 0.1 And temp_c(3) < 10 Then
    '            sss1(0) = temp_c(3)            'temp_c(0)         'ec   ###########
    '            chk_ss2()
    '            w_data(52) = sss2(0)
    '            w_data(53) = sss2(1)
    '        Else
    '            w_data(52) = 0
    '            w_data(53) = 0
    '        End If
    '        If temp_c(4) >= 0.1 And temp_c(4) < 10 Then
    '            sss1(0) = temp_c(4)             'temp_c(0)         'ph   ###########
    '            chk_ss2()
    '            w_data(54) = sss2(0)
    '            w_data(55) = sss2(1)
    '        Else
    '            w_data(54) = 0
    '            w_data(55) = 0
    '        End If

    '        If temp_c(5) >= 0.1 And temp_c(5) < 10 Then
    '            sss1(0) = temp_c(5)             'temp_c(5)         '오ㅚ부EC   ###########
    '            chk_ss2()
    '            w_data(56) = sss2(0)
    '            w_data(57) = sss2(1)
    '        Else
    '            w_data(56) = 0
    '            w_data(57) = 0
    '        End If
    '        If out_ec >= 0.1 And out_ph < 15 Then
    '            sss1(0) = out_ph + ST2LT(8)          '               ' 배액ph   ###########
    '            chk_ss2()
    '            w_data(58) = sss2(0)
    '            w_data(59) = sss2(1)
    '        Else
    '            w_data(58) = 0
    '            w_data(59) = 0
    '        End If
    '        If out_ph >= 0.1 And out_ec < 15 Then
    '            sss1(0) = out_ec + ST2LT(7)         '               '배액 ec   ###########
    '            chk_ss2()
    '            w_data(60) = sss2(0)
    '            w_data(61) = sss2(1)
    '        Else
    '            w_data(60) = 0
    '            w_data(61) = 0
    '        End If

    '        Dim lode_x As Single = Format(Val(ZB_BUF(0) - 500), "#0")       '무게값
    '        If lode_x > 100 Then
    '            w_data(62) = lode_x \ 100
    '            w_data(63) = Format(lode_x Mod 100, "#0")
    '        Else
    '            w_data(62) = 0
    '            w_data(63) = 0
    '        End If
    '        sss1(0) = 345 'Val(Format(ul_cnt(1), "#0.0"))
    '        chk_ss5()
    '        w_data(64) = sss2(0)                 '무선-1습도########### /배액량  
    '        w_data(65) = sss2(1)
    '        w_data(66) = 0 'humi(4)

    '        w_data(67) = 0 'temp(0)     '토양온도
    '        w_data(68) = 0 'temp(1)
    '        w_data(69) = 0 'temp(2)
    '        w_data(70) = 0 'temp(3)
    '        w_data(71) = 0 'temp(4)           '
    '        w_data(72) = 55
    '        w_data(73) = 55
    '    End If
    '    Dim y As Integer = 30 + (S2CB8(0) * 10)
    '    w_data(74) = Val(Mid(cur.year, 2, 3))   '
    '    w_data(75) = Val(cur.month)      '
    '    w_data(76) = Val(cur.day)         '
    '    w_data(77) = Val(cur.hour)        '
    '    w_data(78) = Val(cur.min)       '
    '    w_data(79) = Val(cur.sec)    '

    '    w_data(80) = jg_gb         '양액/원수구분         '
    '    w_data(81) = S2CB7(8)           '일출,일몰구분     '
    '    sss1(0) = Format(DateAdd("n", +y, sun_st), "hhmm")                 '일출시각
    '    chk_ss1()
    '    w_data(82) = sss2(0)
    '    w_data(83) = sss2(1)
    '    '
    '    sss1(0) = sun_1ss                 '일몰시각
    '    chk_ss1()
    '    w_data(84) = sss2(0)
    '    w_data(85) = sss2(1)

    '    If vb_con0(1) >= 0 Then
    '        w_data(86) = vb_con0(1)          '
    '    Else
    '        w_data(86) = 0
    '    End If
    '    If vb_con(1) >= 0 Then
    '        w_data(87) = vb_con(1)          '
    '    Else
    '        w_data(87) = 0
    '    End If
    '    '
    '    If vb_con0(3) >= 0 Then
    '        w_data(88) = vb_con0(3)          '
    '    Else
    '        w_data(88) = 0
    '    End If
    '    If vb_con(3) >= 0 Then
    '        w_data(89) = vb_con(3)          '
    '    Else
    '        w_data(89) = 0
    '    End If
    '    If vb_con(5) >= 0 Then
    '        w_data(90) = vb_con(5)          '
    '    Else
    '        w_data(90) = 0
    '    End If '
    '    '
    '    w_data(91) = vnt_cp(1)        'ph
    '    w_data(92) = vnt_cp(0)        'ec
    '    w_data(93) = zone        '지역구분
    '    w_data(94) = Mid(wda_rx(2), 1, 1) ''            '퇴수수'      '       '

    '    w_data(95) = port_da(0)          '포트상태1
    '    w_data(96) = port_da(1)        '포트상태2
    '    w_data(97) = port_da(2)        '포트상태3

    '    CRC16_Check1(w_data, 98)
    '    w_data(98) = CRC16 \ 256
    '    w_data(99) = CRC16 Mod 256

    '    senData(w_data, form, 100)
    '    rxd_led = 2
    '    'wda_rx(0) = 0
    '    'Catch exp As Exception
    '    'End Try
    'End Sub


    'Sub tx_da2(ByVal form As Main)        '복합설정송신
    '    Dim w_data(100) As Byte
    '    Dim x As Integer
    '    'Try
    '    '    MSCom_clear(form)
    '    '    w_data(0) = 8   ' 아이디
    '    '    w_data(1) = wda_rx(0)      ' 쓰기 명령
    '    '    w_data(2) = 0       ' 상위 어드레스
    '    '    w_data(3) = 17       ' 하위 어드레스
    '    '    w_data(4) = 0       ' 상위 데이터 수
    '    '    w_data(5) = 17       ' 하위 데이터 수 

    '    '    w_data(6) = S2CB1(0)  '00  14
    '    '    w_data(7) = S2CB1(1) '00  14
    '    '    w_data(8) = S2CB1(2)  '00  14
    '    '    w_data(9) = S2CB1(3) '00  14
    '    '    w_data(10) = S2CB1(4) '00  14

    '    '    w_data(11) = S2CB2(0) '00  14
    '    '    w_data(12) = S2CB2(1) '00  14
    '    '    w_data(13) = S2CB2(2)  '00  14
    '    '    w_data(14) = S2CB2(3) '00  14
    '    '    w_data(15) = S2CB2(4)  '00  14

    '    '    w_data(16) = S2CB3(0) '00  14
    '    '    w_data(17) = S2CB3(1)  '00  14
    '    '    w_data(18) = S2CB3(2)  '00  14
    '    '    w_data(19) = S2CB3(3)  '00  14

    '    '    w_data(20) = S2CB4(0) '00  14
    '    '    w_data(21) = S2CB4(1)  '00  14
    '    '    w_data(22) = S2CB4(2)  '00  14
    '    '    w_data(23) = S2CB4(3)  '00  14

    '    '    w_data(24) = S2CB5(0)  '00  14
    '    '    w_data(25) = S2CB5(1)  '00  14
    '    '    w_data(26) = S2CB5(2)  '00  14
    '    '    w_data(27) = S2CB5(3)  '00  14

    '    '    w_data(28) = S2CB6(0)  '00  14
    '    '    w_data(29) = S2CB6(1)  '00  14
    '    '    w_data(30) = S2CB6(2)  '00  14
    '    '    w_data(31) = S2CB6(3)  '00  14
    '    '    w_data(32) = S2CB6(5)  '00  14
    '    '    w_data(33) = S2CB6(6)  '00  14
    '    '    w_data(34) = S2CB6(7)  '00  14
    '    '    w_data(35) = S2CB6(8)  '00  14

    '    '    w_data(36) = S2CB7(0)  '00  14
    '    '    w_data(37) = S2CB7(1)  '00  14
    '    '    w_data(38) = S2CB7(2)  '00  14
    '    '    w_data(39) = S2CB7(3)  '00  14
    '    '    w_data(40) = S2CB7(5)  '00  14
    '    '    w_data(41) = S2CB7(6)  '00  14
    '    '    w_data(42) = S2CB7(7) '00  14
    '    '    w_data(43) = S2CB7(8)  '00  1

    '    '    w_data(44) = S2CB8(0)  '00  14
    '    '    w_data(45) = S2CB8(1)  '00  14
    '    '    w_data(46) = S2CB8(2)  '00  14

    '    '    w_data(47) = S2CK13(0)
    '    '    w_data(48) = S2CK13(1)
    '    '    w_data(49) = S2CK13(2)
    '    '    w_data(50) = S2CK13(3)

    '    '    w_data(51) = S2CK14(0)
    '    '    w_data(52) = S2CK14(1)
    '    '    w_data(53) = S2CK14(2)
    '    '    w_data(54) = S2CK14(3)
    '    '    w_data(55) = S2CK14(4)
    '    '    w_data(56) = S2CK14(5)

    '    '    w_data(57) = S2CB1(5) '(((((
    '    '    w_data(58) = S2CB2(5)

    '    '    w_data(59) = S2CB9(0)  ' '<<<<<<     
    '    '    w_data(60) = S2CB9(1)  '00  14
    '    '    w_data(61) = S2CB9(2)  '00  14


    '    '    For x = 62 To 94
    '    '        w_data(x) = 55
    '    '    Next x

    '    '    w_data(95) = 55          '포트상태1
    '    '    w_data(96) = 55        '포트상태2
    '    '    w_data(97) = 81        '포트상태3

    '    '    CRC16_Check1(w_data, 98)
    '    '    w_data(98) = CRC16 \ 256
    '    '    w_data(99) = CRC16 Mod 256


    '    '    senData(w_data, form, 100)
    '    '    rxd_led = 2
    '    '    wda_rx(0) = 0
    '    'Catch exp As Exception
    '    'End Try
    'End Sub
    'Sub tx_da3(ByVal form As Main)  '기본설정송신
    '    Dim w_data(100) As Byte
    '    Dim x As Integer, y As Integer, n As Integer
    '    n = rx_data(2)
    '    'Try
    '    '    MSCom_clear(form)
    '    '    w_data(0) = 8   ' 아이디
    '    '    w_data(1) = wda_rx(0)      ' 쓰기 명령
    '    '    w_data(2) = 0       ' 상위 어드레스
    '    '    w_data(3) = 17       ' 하위 어드레스
    '    '    w_data(4) = gs(n).S0CK3(11)       ' 상위 데이터 수
    '    '    w_data(5) = 17       ' 하위 데이터 수 

    '    '    w_data(6) = S0RB3 '시간,유량선택
    '    '    w_data(7) = S0CK1(0) '산소,관수제한,자화기
    '    '    w_data(8) = S0CK1(1) '산소,관수제한,자화기
    '    '    w_data(9) = S0CK1(2) '산소,관수제한,자화기
    '    '    w_data(10) = Val(S0LB0)     '구간지연시간
    '    '    w_data(11) = S0ST_BT1  '버튼1회운전정지/작동
    '    '    w_data(12) = ujbs     '운전방식

    '    '    y = 13
    '    '    For x = 0 To 11
    '    '        w_data(y) = zon(n).gg(x).S0LB1(0) * 10
    '    '        y = y + 1
    '    '    Next x

    '    '    y = 25
    '    '    For x = 0 To 11
    '    '        w_data(y) = zon(n).gg(x).S0LB1(1) * 10
    '    '        y = y + 1
    '    '    Next x

    '    '    y = 37
    '    '    For x = 0 To 11
    '    '        w_data(y) = zon(n).gg(x).S0LB1(3)
    '    '        y = y + 1
    '    '    Next x

    '    '    y = 49
    '    '    For x = 0 To 11
    '    '        w_data(y) = zon(n).gg(x).S0LB1(4) / 10
    '    '        y = y + 1
    '    '    Next x

    '    '    y = 61
    '    '    For x = 0 To 11
    '    '        w_data(y) = zon(n).gg(x).S0LB1(2) * 10
    '    '        y = y + 1
    '    '    Next x

    '    '    y = 73
    '    '    For x = 0 To 11
    '    '        w_data(y) = zon(n).gg(x).S0LB1(5)
    '    '        y = y + 1
    '    '    Next x

    '    '    '
    '    '    w_data(85) = S0CK1(3)      '
    '    '    w_data(86) = gs(n).S0CK3(0)          '
    '    '    w_data(87) = gs(n).S0CK3(1)          '
    '    '    w_data(88) = gs(n).S0CK3(2)        '
    '    '    w_data(89) = gs(n).S0CK3(3)      '
    '    '    w_data(90) = gs(n).S0CK3(4)        '
    '    '    w_data(91) = gs(n).S0CK3(5)       '
    '    '    w_data(92) = gs(n).S0CK3(6)       '
    '    '    w_data(93) = gs(n).S0CK3(7)         '
    '    '    w_data(94) = gs(n).S0CK3(8)       '
    '    '    w_data(95) = gs(n).S0CK3(9)        '
    '    '    w_data(96) = gs(n).S0CK3(10)        '
    '    '    w_data(97) = 82       '

    '    '    CRC16_Check1(w_data, 98)
    '    '    w_data(98) = CRC16 \ 256
    '    '    w_data(99) = CRC16 Mod 256


    '    '    senData(w_data, form, 100)
    '    '    rxd_led = 2
    '    '    wda_rx(0) = 0
    '    'Catch exp As Exception
    '    'End Try
   
    '    Sub CRC16_Check1(ByVal input_msg() As Byte, ByVal Data_length As Byte)
    '        Dim i As Integer, uchCRCHi As Byte, uchCRCLo As Byte, uindex As Byte
    '        uchCRCHi = &HFF
    '        uchCRCLo = &HFF

    '        For i = 0 To Data_length - 1 Step 1
    '            uindex = uchCRCHi Xor input_msg(i)
    '            uchCRCHi = uchCRCLo Xor CRC_Table_Hi(uindex)
    '            uchCRCLo = CRC_Table_Low(uindex)
    '        Next i

    '        CRC16 = uchCRCHi * 256 + uchCRCLo
    '    End Sub

    '    Sub senData(ByVal s() As Byte, ByVal form As Main, ByVal t As Integer)
    '        form.mscom0.Write(s, 0, t)
    '        DoWait(2)
    '        If form.mscom0.IsOpen = True Then form.mscom0.DiscardInBuffer()
    '    End Sub
    '    '' 대기 시간 처리
    '    Private Sub DoWait(ByVal iSleep As Integer)
    '        For i As Integer = 0 To iSleep
    '            System.Threading.Thread.Sleep(0)
    '        Next i
    '    End Sub
    '    Sub MSCom_clear(ByVal form As Main)
    '        If form.mscom0.IsOpen = True Then form.mscom0.DiscardInBuffer()
    '    End Sub
    '    Public Sub Receive_Data(ByVal n As Integer, ByVal form As Main)

    '        Dim CRC_HI As Byte
    '        Dim CRC_LO As Byte
    '        Dim i As Integer ', j As Integer


    '        'For i = 0 To rx_no - 1
    '        '    If rx_buff(i) = &H8 Then
    '        '        For j = 0 To rx_no - 1
    '        '            rx_data(j) = rx_buff(i + j)
    '        '        Next
    '        '        GoTo aa_0
    '        '    Else

    '        '    End If
    '        'Next

    '        For i = 0 To 99
    '            rx_data(i) = rx_buff(i)
    '        Next
    'aa_0:
    '        If rx_data(0) = 8 And rx_data(3) = 17 Then
    '            CRC16_Check1(rx_data, 98)
    '            CRC_HI = CRC16 \ 256
    '            CRC_LO = CRC16 Mod 256
    '            If (CRC_HI = rx_data(98)) And (CRC_LO = rx_data(99)) Then
    '                ok(0) = 1
    '            Else
    '                ok(0) = 0
    '            End If
    '        Else
    '            ok(0) = 0
    '            If form.mscom0.IsOpen = True Then form.mscom0.DiscardInBuffer()
    '        End If

    '        For i = 0 To 99
    '            rx_buff(i) = 0
    '        Next
    '    End Sub
    'Public Sub mu_st()
    '    Dim k As Integer

    '    '   Try
    '    If ujbs = 2 Then 'Return
    '        If S0ST_BT3 = 1 Then
    '            If S0ST_BT1 = 1 Then Return
    '            gu_no = 0
    '            gu_cnt = 0
    '            ilsa1_temp = 0
    '            S0ST_BT1 = 1
    '            guon2_cnt = (S2CB4(0) * 5) + 5       '#################
    '            guon3_cnt = (S2CB5(0) * 10) + 10       '#################

    '        Else
    '            If S0ST_BT1 = 0 Then Return
    '            main_ebt = " 관수 대기"
    '            S0ST_BT1 = 0
    '            gu_no = 0
    '            gu_cnt = 0
    '            zone = 0
    '            gu_vbit = 0
    '            For k = 12 To 23             '구역밸브
    '                ST4_PT(k) = 0
    '            Next k

    '            For k = 0 To 11             '
    '                ST4_PT(k) = 0
    '            Next k
    '        End If
    '    End If
    '    'Catch exp As Exception
    '    '    exp.ToString()
    '    'End Try
    'End Sub

   



    Public Sub CRC_Hi_Input()
        Try
            CRC_Table_Hi(0) = &H0
            CRC_Table_Hi(1) = &HC1
            CRC_Table_Hi(2) = &H81
            CRC_Table_Hi(3) = &H40
            CRC_Table_Hi(4) = &H1
            CRC_Table_Hi(5) = &HC0
            CRC_Table_Hi(6) = &H80
            CRC_Table_Hi(7) = &H41
            CRC_Table_Hi(8) = &H1
            CRC_Table_Hi(9) = &HC0
            CRC_Table_Hi(10) = &H80
            CRC_Table_Hi(11) = &H41
            CRC_Table_Hi(12) = &H0
            CRC_Table_Hi(13) = &HC1
            CRC_Table_Hi(14) = &H81
            CRC_Table_Hi(15) = &H40
            CRC_Table_Hi(16) = &H1
            CRC_Table_Hi(17) = &HC0
            CRC_Table_Hi(18) = &H80
            CRC_Table_Hi(19) = &H41
            CRC_Table_Hi(20) = &H0
            CRC_Table_Hi(21) = &HC1
            CRC_Table_Hi(22) = &H81
            CRC_Table_Hi(23) = &H40
            CRC_Table_Hi(24) = &H0
            CRC_Table_Hi(25) = &HC1
            CRC_Table_Hi(26) = &H81
            CRC_Table_Hi(27) = &H40
            CRC_Table_Hi(28) = &H1
            CRC_Table_Hi(29) = &HC0
            CRC_Table_Hi(30) = &H80
            CRC_Table_Hi(31) = &H41
            CRC_Table_Hi(32) = &H1
            CRC_Table_Hi(33) = &HC0
            CRC_Table_Hi(34) = &H80
            CRC_Table_Hi(35) = &H41
            CRC_Table_Hi(36) = &H0
            CRC_Table_Hi(37) = &HC1
            CRC_Table_Hi(38) = &H81
            CRC_Table_Hi(39) = &H40
            CRC_Table_Hi(40) = &H0
            CRC_Table_Hi(41) = &HC1
            CRC_Table_Hi(42) = &H81
            CRC_Table_Hi(43) = &H40
            CRC_Table_Hi(44) = &H1
            CRC_Table_Hi(45) = &HC0
            CRC_Table_Hi(46) = &H80
            CRC_Table_Hi(47) = &H41
            CRC_Table_Hi(48) = &H0
            CRC_Table_Hi(49) = &HC1
            CRC_Table_Hi(50) = &H81
            CRC_Table_Hi(51) = &H40
            CRC_Table_Hi(52) = &H1
            CRC_Table_Hi(53) = &HC0
            CRC_Table_Hi(54) = &H80
            CRC_Table_Hi(55) = &H41
            CRC_Table_Hi(56) = &H1
            CRC_Table_Hi(57) = &HC0
            CRC_Table_Hi(58) = &H80
            CRC_Table_Hi(59) = &H41
            CRC_Table_Hi(60) = &H0
            CRC_Table_Hi(61) = &HC1
            CRC_Table_Hi(62) = &H81
            CRC_Table_Hi(63) = &H40
            CRC_Table_Hi(64) = &H1
            CRC_Table_Hi(65) = &HC0
            CRC_Table_Hi(66) = &H80
            CRC_Table_Hi(67) = &H41
            CRC_Table_Hi(68) = &H0
            CRC_Table_Hi(69) = &HC1
            CRC_Table_Hi(70) = &H81
            CRC_Table_Hi(71) = &H40
            CRC_Table_Hi(72) = &H0
            CRC_Table_Hi(73) = &HC1
            CRC_Table_Hi(74) = &H81
            CRC_Table_Hi(75) = &H40
            CRC_Table_Hi(76) = &H1
            CRC_Table_Hi(77) = &HC0
            CRC_Table_Hi(78) = &H80
            CRC_Table_Hi(79) = &H41
            CRC_Table_Hi(80) = &H0
            CRC_Table_Hi(81) = &HC1
            CRC_Table_Hi(82) = &H81
            CRC_Table_Hi(83) = &H40
            CRC_Table_Hi(84) = &H1
            CRC_Table_Hi(85) = &HC0
            CRC_Table_Hi(86) = &H80
            CRC_Table_Hi(87) = &H41
            CRC_Table_Hi(88) = &H1
            CRC_Table_Hi(89) = &HC0
            CRC_Table_Hi(90) = &H80
            CRC_Table_Hi(91) = &H41
            CRC_Table_Hi(92) = &H0
            CRC_Table_Hi(93) = &HC1
            CRC_Table_Hi(94) = &H81
            CRC_Table_Hi(95) = &H40
            CRC_Table_Hi(96) = &H0
            CRC_Table_Hi(97) = &HC1
            CRC_Table_Hi(98) = &H81
            CRC_Table_Hi(99) = &H40
            CRC_Table_Hi(100) = &H1
            CRC_Table_Hi(101) = &HC0
            CRC_Table_Hi(102) = &H80
            CRC_Table_Hi(103) = &H41
            CRC_Table_Hi(104) = &H1
            CRC_Table_Hi(105) = &HC0
            CRC_Table_Hi(106) = &H80
            CRC_Table_Hi(107) = &H41
            CRC_Table_Hi(108) = &H0
            CRC_Table_Hi(109) = &HC1
            CRC_Table_Hi(110) = &H81
            CRC_Table_Hi(111) = &H40
            CRC_Table_Hi(112) = &H1
            CRC_Table_Hi(113) = &HC0
            CRC_Table_Hi(114) = &H80
            CRC_Table_Hi(115) = &H41
            CRC_Table_Hi(116) = &H0
            CRC_Table_Hi(117) = &HC1
            CRC_Table_Hi(118) = &H81
            CRC_Table_Hi(119) = &H40
            CRC_Table_Hi(120) = &H0
            CRC_Table_Hi(121) = &HC1
            CRC_Table_Hi(122) = &H81
            CRC_Table_Hi(123) = &H40
            CRC_Table_Hi(124) = &H1
            CRC_Table_Hi(125) = &HC0
            CRC_Table_Hi(126) = &H80
            CRC_Table_Hi(127) = &H41
            CRC_Table_Hi(128) = &H1
            CRC_Table_Hi(129) = &HC0
            CRC_Table_Hi(130) = &H80
            CRC_Table_Hi(131) = &H41
            CRC_Table_Hi(132) = &H0
            CRC_Table_Hi(133) = &HC1
            CRC_Table_Hi(134) = &H81
            CRC_Table_Hi(135) = &H40
            CRC_Table_Hi(136) = &H0
            CRC_Table_Hi(137) = &HC1
            CRC_Table_Hi(138) = &H81
            CRC_Table_Hi(139) = &H40
            CRC_Table_Hi(140) = &H1
            CRC_Table_Hi(141) = &HC0
            CRC_Table_Hi(142) = &H80
            CRC_Table_Hi(143) = &H41
            CRC_Table_Hi(144) = &H0
            CRC_Table_Hi(145) = &HC1
            CRC_Table_Hi(146) = &H81
            CRC_Table_Hi(147) = &H40
            CRC_Table_Hi(148) = &H1
            CRC_Table_Hi(149) = &HC0
            CRC_Table_Hi(150) = &H80
            CRC_Table_Hi(151) = &H41
            CRC_Table_Hi(152) = &H1
            CRC_Table_Hi(153) = &HC0
            CRC_Table_Hi(154) = &H80
            CRC_Table_Hi(155) = &H41
            CRC_Table_Hi(156) = &H0
            CRC_Table_Hi(157) = &HC1
            CRC_Table_Hi(158) = &H81
            CRC_Table_Hi(159) = &H40
            CRC_Table_Hi(160) = &H0
            CRC_Table_Hi(161) = &HC1
            CRC_Table_Hi(162) = &H81
            CRC_Table_Hi(163) = &H40
            CRC_Table_Hi(164) = &H1
            CRC_Table_Hi(165) = &HC0
            CRC_Table_Hi(166) = &H80
            CRC_Table_Hi(167) = &H41
            CRC_Table_Hi(168) = &H1
            CRC_Table_Hi(169) = &HC0
            CRC_Table_Hi(170) = &H80
            CRC_Table_Hi(171) = &H41
            CRC_Table_Hi(172) = &H0
            CRC_Table_Hi(173) = &HC1
            CRC_Table_Hi(174) = &H81
            CRC_Table_Hi(175) = &H40
            CRC_Table_Hi(176) = &H1
            CRC_Table_Hi(177) = &HC0
            CRC_Table_Hi(178) = &H80
            CRC_Table_Hi(179) = &H41
            CRC_Table_Hi(180) = &H0
            CRC_Table_Hi(181) = &HC1
            CRC_Table_Hi(182) = &H81
            CRC_Table_Hi(183) = &H40
            CRC_Table_Hi(184) = &H0
            CRC_Table_Hi(185) = &HC1
            CRC_Table_Hi(186) = &H81
            CRC_Table_Hi(187) = &H40
            CRC_Table_Hi(188) = &H1
            CRC_Table_Hi(189) = &HC0
            CRC_Table_Hi(190) = &H80
            CRC_Table_Hi(191) = &H41
            CRC_Table_Hi(192) = &H0
            CRC_Table_Hi(193) = &HC1
            CRC_Table_Hi(194) = &H81
            CRC_Table_Hi(195) = &H40
            CRC_Table_Hi(196) = &H1
            CRC_Table_Hi(197) = &HC0
            CRC_Table_Hi(198) = &H80
            CRC_Table_Hi(199) = &H41
            CRC_Table_Hi(200) = &H1
            CRC_Table_Hi(201) = &HC0
            CRC_Table_Hi(202) = &H80
            CRC_Table_Hi(203) = &H41
            CRC_Table_Hi(204) = &H0
            CRC_Table_Hi(205) = &HC1
            CRC_Table_Hi(206) = &H81
            CRC_Table_Hi(207) = &H40
            CRC_Table_Hi(208) = &H1
            CRC_Table_Hi(209) = &HC0
            CRC_Table_Hi(210) = &H80
            CRC_Table_Hi(211) = &H41
            CRC_Table_Hi(212) = &H0
            CRC_Table_Hi(213) = &HC1
            CRC_Table_Hi(214) = &H81
            CRC_Table_Hi(215) = &H40
            CRC_Table_Hi(216) = &H0
            CRC_Table_Hi(217) = &HC1
            CRC_Table_Hi(218) = &H81
            CRC_Table_Hi(219) = &H40
            CRC_Table_Hi(220) = &H1
            CRC_Table_Hi(221) = &HC0
            CRC_Table_Hi(222) = &H80
            CRC_Table_Hi(223) = &H41
            CRC_Table_Hi(224) = &H1
            CRC_Table_Hi(225) = &HC0
            CRC_Table_Hi(226) = &H80
            CRC_Table_Hi(227) = &H41
            CRC_Table_Hi(228) = &H0
            CRC_Table_Hi(229) = &HC1
            CRC_Table_Hi(230) = &H81
            CRC_Table_Hi(231) = &H40
            CRC_Table_Hi(232) = &H0
            CRC_Table_Hi(233) = &HC1
            CRC_Table_Hi(234) = &H81
            CRC_Table_Hi(235) = &H40
            CRC_Table_Hi(236) = &H1
            CRC_Table_Hi(237) = &HC0
            CRC_Table_Hi(238) = &H80
            CRC_Table_Hi(239) = &H41
            CRC_Table_Hi(240) = &H0
            CRC_Table_Hi(241) = &HC1
            CRC_Table_Hi(242) = &H81
            CRC_Table_Hi(243) = &H40
            CRC_Table_Hi(244) = &H1
            CRC_Table_Hi(245) = &HC0
            CRC_Table_Hi(246) = &H80
            CRC_Table_Hi(247) = &H41
            CRC_Table_Hi(248) = &H1
            CRC_Table_Hi(249) = &HC0
            CRC_Table_Hi(250) = &H80
            CRC_Table_Hi(251) = &H41
            CRC_Table_Hi(252) = &H0
            CRC_Table_Hi(253) = &HC1
            CRC_Table_Hi(254) = &H81
            CRC_Table_Hi(255) = &H40
        Catch ex As Exception
        End Try

    End Sub

    Public Sub CRC_Low_Input()
        Try
            CRC_Table_Low(0) = &H0
            CRC_Table_Low(1) = &HC0
            CRC_Table_Low(2) = &HC1
            CRC_Table_Low(3) = &H1
            CRC_Table_Low(4) = &HC3
            CRC_Table_Low(5) = &H3
            CRC_Table_Low(6) = &H2
            CRC_Table_Low(7) = &HC2
            CRC_Table_Low(8) = &HC6
            CRC_Table_Low(9) = &H6
            CRC_Table_Low(10) = &H7
            CRC_Table_Low(11) = &HC7
            CRC_Table_Low(12) = &H5
            CRC_Table_Low(13) = &HC5
            CRC_Table_Low(14) = &HC4
            CRC_Table_Low(15) = &H4
            CRC_Table_Low(16) = &HCC
            CRC_Table_Low(17) = &HC
            CRC_Table_Low(18) = &HD
            CRC_Table_Low(19) = &HCD
            CRC_Table_Low(20) = &HF
            CRC_Table_Low(21) = &HCF
            CRC_Table_Low(22) = &HCE
            CRC_Table_Low(23) = &HE
            CRC_Table_Low(24) = &HA
            CRC_Table_Low(25) = &HCA
            CRC_Table_Low(26) = &HCB
            CRC_Table_Low(27) = &HB
            CRC_Table_Low(28) = &HC9
            CRC_Table_Low(29) = &H9
            CRC_Table_Low(30) = &H8
            CRC_Table_Low(31) = &HC8
            CRC_Table_Low(32) = &HD8
            CRC_Table_Low(33) = &H18
            CRC_Table_Low(34) = &H19
            CRC_Table_Low(35) = &HD9
            CRC_Table_Low(36) = &H1B
            CRC_Table_Low(37) = &HDB
            CRC_Table_Low(38) = &HDA
            CRC_Table_Low(39) = &H1A
            CRC_Table_Low(40) = &H1E
            CRC_Table_Low(41) = &HDE
            CRC_Table_Low(42) = &HDF
            CRC_Table_Low(43) = &H1F
            CRC_Table_Low(44) = &HDD
            CRC_Table_Low(45) = &H1D
            CRC_Table_Low(46) = &H1C
            CRC_Table_Low(47) = &HDC
            CRC_Table_Low(48) = &H14
            CRC_Table_Low(49) = &HD4
            CRC_Table_Low(50) = &HD5
            CRC_Table_Low(51) = &H15
            CRC_Table_Low(52) = &HD7
            CRC_Table_Low(53) = &H17
            CRC_Table_Low(54) = &H16
            CRC_Table_Low(55) = &HD6
            CRC_Table_Low(56) = &HD2
            CRC_Table_Low(57) = &H12
            CRC_Table_Low(58) = &H13
            CRC_Table_Low(59) = &HD3
            CRC_Table_Low(60) = &H11
            CRC_Table_Low(61) = &HD1
            CRC_Table_Low(62) = &HD0
            CRC_Table_Low(63) = &H10
            CRC_Table_Low(64) = &HF0
            CRC_Table_Low(65) = &H30
            CRC_Table_Low(66) = &H31
            CRC_Table_Low(67) = &HF1
            CRC_Table_Low(68) = &H33
            CRC_Table_Low(69) = &HF3
            CRC_Table_Low(70) = &HF2
            CRC_Table_Low(71) = &H32
            CRC_Table_Low(72) = &H36
            CRC_Table_Low(73) = &HF6
            CRC_Table_Low(74) = &HF7
            CRC_Table_Low(75) = &H37
            CRC_Table_Low(76) = &HF5
            CRC_Table_Low(77) = &H35
            CRC_Table_Low(78) = &H34
            CRC_Table_Low(79) = &HF4
            CRC_Table_Low(80) = &H3C
            CRC_Table_Low(81) = &HFC
            CRC_Table_Low(82) = &HFD
            CRC_Table_Low(83) = &H3D
            CRC_Table_Low(84) = &HFF
            CRC_Table_Low(85) = &H3F
            CRC_Table_Low(86) = &H3E
            CRC_Table_Low(87) = &HFE
            CRC_Table_Low(88) = &HFA
            CRC_Table_Low(89) = &H3A
            CRC_Table_Low(90) = &H3B
            CRC_Table_Low(91) = &HFB
            CRC_Table_Low(92) = &H39
            CRC_Table_Low(93) = &HF9
            CRC_Table_Low(94) = &HF8
            CRC_Table_Low(95) = &H38
            CRC_Table_Low(96) = &H28
            CRC_Table_Low(97) = &HE8
            CRC_Table_Low(98) = &HE9
            CRC_Table_Low(99) = &H29
            CRC_Table_Low(100) = &HEB
            CRC_Table_Low(101) = &H2B
            CRC_Table_Low(102) = &H2A
            CRC_Table_Low(103) = &HEA
            CRC_Table_Low(104) = &HEE
            CRC_Table_Low(105) = &H2E
            CRC_Table_Low(106) = &H2F
            CRC_Table_Low(107) = &HEF
            CRC_Table_Low(108) = &H2D
            CRC_Table_Low(109) = &HED
            CRC_Table_Low(110) = &HEC
            CRC_Table_Low(111) = &H2C
            CRC_Table_Low(112) = &HE4
            CRC_Table_Low(113) = &H24
            CRC_Table_Low(114) = &H25
            CRC_Table_Low(115) = &HE5
            CRC_Table_Low(116) = &H27
            CRC_Table_Low(117) = &HE7
            CRC_Table_Low(118) = &HE6
            CRC_Table_Low(119) = &H26
            CRC_Table_Low(120) = &H22
            CRC_Table_Low(121) = &HE2
            CRC_Table_Low(122) = &HE3
            CRC_Table_Low(123) = &H23
            CRC_Table_Low(124) = &HE1
            CRC_Table_Low(125) = &H21
            CRC_Table_Low(126) = &H20
            CRC_Table_Low(127) = &HE0
            CRC_Table_Low(128) = &HA0
            CRC_Table_Low(129) = &H60
            CRC_Table_Low(130) = &H61
            CRC_Table_Low(131) = &HA1
            CRC_Table_Low(132) = &H63
            CRC_Table_Low(133) = &HA3
            CRC_Table_Low(134) = &HA2
            CRC_Table_Low(135) = &H62
            CRC_Table_Low(136) = &H66
            CRC_Table_Low(137) = &HA6
            CRC_Table_Low(138) = &HA7
            CRC_Table_Low(139) = &H67
            CRC_Table_Low(140) = &HA5
            CRC_Table_Low(141) = &H65
            CRC_Table_Low(142) = &H64
            CRC_Table_Low(143) = &HA4
            CRC_Table_Low(144) = &H6C
            CRC_Table_Low(145) = &HAC
            CRC_Table_Low(146) = &HAD
            CRC_Table_Low(147) = &H6D
            CRC_Table_Low(148) = &HAF
            CRC_Table_Low(149) = &H6F
            CRC_Table_Low(150) = &H6E
            CRC_Table_Low(151) = &HAE
            CRC_Table_Low(152) = &HAA
            CRC_Table_Low(153) = &H6A
            CRC_Table_Low(154) = &H6B
            CRC_Table_Low(155) = &HAB
            CRC_Table_Low(156) = &H69
            CRC_Table_Low(157) = &HA9
            CRC_Table_Low(158) = &HA8
            CRC_Table_Low(159) = &H68
            CRC_Table_Low(160) = &H78
            CRC_Table_Low(161) = &HB8
            CRC_Table_Low(162) = &HB9
            CRC_Table_Low(163) = &H79
            CRC_Table_Low(164) = &HBB
            CRC_Table_Low(165) = &H7B
            CRC_Table_Low(166) = &H7A
            CRC_Table_Low(167) = &HBA
            CRC_Table_Low(168) = &HBE
            CRC_Table_Low(169) = &H7E
            CRC_Table_Low(170) = &H7F
            CRC_Table_Low(171) = &HBF
            CRC_Table_Low(172) = &H7D
            CRC_Table_Low(173) = &HBD
            CRC_Table_Low(174) = &HBC
            CRC_Table_Low(175) = &H7C
            CRC_Table_Low(176) = &HB4
            CRC_Table_Low(177) = &H74
            CRC_Table_Low(178) = &H75
            CRC_Table_Low(179) = &HB5
            CRC_Table_Low(180) = &H77
            CRC_Table_Low(181) = &HB7
            CRC_Table_Low(182) = &HB6
            CRC_Table_Low(183) = &H76
            CRC_Table_Low(184) = &H72
            CRC_Table_Low(185) = &HB2
            CRC_Table_Low(186) = &HB3
            CRC_Table_Low(187) = &H73
            CRC_Table_Low(188) = &HB1
            CRC_Table_Low(189) = &H71
            CRC_Table_Low(190) = &H70
            CRC_Table_Low(191) = &HB0
            CRC_Table_Low(192) = &H50
            CRC_Table_Low(193) = &H90
            CRC_Table_Low(194) = &H91
            CRC_Table_Low(195) = &H51
            CRC_Table_Low(196) = &H93
            CRC_Table_Low(197) = &H53
            CRC_Table_Low(198) = &H52
            CRC_Table_Low(199) = &H92
            CRC_Table_Low(200) = &H96
            CRC_Table_Low(201) = &H56
            CRC_Table_Low(202) = &H57
            CRC_Table_Low(203) = &H97
            CRC_Table_Low(204) = &H55
            CRC_Table_Low(205) = &H95
            CRC_Table_Low(206) = &H94
            CRC_Table_Low(207) = &H54
            CRC_Table_Low(208) = &H9C
            CRC_Table_Low(209) = &H5C
            CRC_Table_Low(210) = &H5D
            CRC_Table_Low(211) = &H9D
            CRC_Table_Low(212) = &H5F
            CRC_Table_Low(213) = &H9F
            CRC_Table_Low(214) = &H9E
            CRC_Table_Low(215) = &H5E
            CRC_Table_Low(216) = &H5A
            CRC_Table_Low(217) = &H9A
            CRC_Table_Low(218) = &H9B
            CRC_Table_Low(219) = &H5B
            CRC_Table_Low(220) = &H99
            CRC_Table_Low(221) = &H59
            CRC_Table_Low(222) = &H58
            CRC_Table_Low(223) = &H98
            CRC_Table_Low(224) = &H88
            CRC_Table_Low(225) = &H48
            CRC_Table_Low(226) = &H49
            CRC_Table_Low(227) = &H89
            CRC_Table_Low(228) = &H4B
            CRC_Table_Low(229) = &H8B
            CRC_Table_Low(230) = &H8A
            CRC_Table_Low(231) = &H4A
            CRC_Table_Low(232) = &H4E
            CRC_Table_Low(233) = &H8E
            CRC_Table_Low(234) = &H8F
            CRC_Table_Low(235) = &H4F
            CRC_Table_Low(236) = &H8D
            CRC_Table_Low(237) = &H4D
            CRC_Table_Low(238) = &H4C
            CRC_Table_Low(239) = &H8C
            CRC_Table_Low(240) = &H44
            CRC_Table_Low(241) = &H84
            CRC_Table_Low(242) = &H85
            CRC_Table_Low(243) = &H45
            CRC_Table_Low(244) = &H87
            CRC_Table_Low(245) = &H47
            CRC_Table_Low(246) = &H46
            CRC_Table_Low(247) = &H86
            CRC_Table_Low(248) = &H82
            CRC_Table_Low(249) = &H42
            CRC_Table_Low(250) = &H43
            CRC_Table_Low(251) = &H83
            CRC_Table_Low(252) = &H41
            CRC_Table_Low(253) = &H81
            CRC_Table_Low(254) = &H80
            CRC_Table_Low(255) = &H40
        Catch ex As Exception

        End Try
     
    End Sub
End Module
