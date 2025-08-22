Module MQTT_Funtion
    Public wCRCTable As UInt16() = New UInt16(255) {&H0, &HC0C1, &HC181, &H140, &HC301, &H3C0, &H280, &HC241, &HC601, &H6C0, &H780, &HC741, &H500, &HC5C1, &HC481, _
                                                     &H440, &HCC01, &HCC0, &HD80, &HCD41, &HF00, &HCFC1, &HCE81, &HE40, &HA00, &HCAC1, &HCB81, &HB40, &HC901, &H9C0, _
                                                     &H880, &HC841, &HD801, &H18C0, &H1980, &HD941, &H1B00, &HDBC1, &HDA81, &H1A40, &H1E00, &HDEC1, &HDF81, &H1F40, _
                                                     &HDD01, &H1DC0, &H1C80, &HDC41, &H1400, &HD4C1, &HD581, &H1540, &HD701, &H17C0, &H1680, &HD641, &HD201, &H12C0, _
                                                     &H1380, &HD341, &H1100, &HD1C1, &HD081, &H1040, &HF001, &H30C0, &H3180, &HF141, &H3300, &HF3C1, &HF281, &H3240, _
                                                     &H3600, &HF6C1, &HF781, &H3740, &HF501, &H35C0, &H3480, &HF441, &H3C00, &HFCC1, &HFD81, &H3D40, &HFF01, &H3FC0, _
                                                     &H3E80, &HFE41, &HFA01, &H3AC0, &H3B80, &HFB41, &H3900, &HF9C1, &HF881, &H3840, &H2800, &HE8C1, &HE981, &H2940, _
                                                     &HEB01, &H2BC0, &H2A80, &HEA41, &HEE01, &H2EC0, &H2F80, &HEF41, &H2D00, &HEDC1, &HEC81, &H2C40, &HE401, &H24C0, _
                                                     &H2580, &HE541, &H2700, &HE7C1, &HE681, &H2640, &H2200, &HE2C1, &HE381, &H2340, &HE101, &H21C0, &H2080, &HE041, _
                                                     &HA001, &H60C0, &H6180, &HA141, &H6300, &HA3C1, &HA281, &H6240, &H6600, &HA6C1, &HA781, &H6740, &HA501, &H65C0, _
                                                     &H6480, &HA441, &H6C00, &HACC1, &HAD81, &H6D40, &HAF01, &H6FC0, &H6E80, &HAE41, &HAA01, &H6AC0, &H6B80, &HAB41, _
                                                     &H6900, &HA9C1, &HA881, &H6840, &H7800, &HB8C1, &HB981, &H7940, &HBB01, &H7BC0, &H7A80, &HBA41, &HBE01, &H7EC0, _
                                                     &H7F80, &HBF41, &H7D00, &HBDC1, &HBC81, &H7C40, &HB401, &H74C0, &H7580, &HB541, &H7700, &HB7C1, &HB681, &H7640, _
                                                     &H7200, &HB2C1, &HB381, &H7340, &HB101, &H71C0, &H7080, &HB041, &H5000, &H90C1, &H9181, &H5140, &H9301, &H53C0, _
                                                     &H5280, &H9241, &H9601, &H56C0, &H5780, &H9741, &H5500, &H95C1, &H9481, &H5440, &H9C01, &H5CC0, &H5D80, &H9D41, _
                                                     &H5F00, &H9FC1, &H9E81, &H5E40, &H5A00, &H9AC1, &H9B81, &H5B40, &H9901, &H59C0, &H5880, &H9841, &H8801, &H48C0, _
                                                     &H4980, &H8941, &H4B00, &H8BC1, &H8A81, &H4A40, &H4E00, &H8EC1, &H8F81, &H4F40, &H8D01, &H4DC0, &H4C80, &H8C41, _
                                                     &H4400, &H84C1, &H8581, &H4540, &H8701, &H47C0, &H4680, &H8641, &H8201, &H42C0, &H4380, &H8341, &H4100, &H81C1, &H8081, &H4040}

    Public Function fn_makeCRC16_byte(ByVal bytes As Byte(), ByVal ilen As Integer) As Byte()
        Dim icrc As Integer = &HFFFF

        For i As Integer = 0 To ilen - 1

            icrc = CUShort(icrc >> 8) Xor wCRCTable((icrc Xor bytes(i)) And &HFF)
        Next

        Dim ret As Byte() = BitConverter.GetBytes(icrc)
        Return ret

    End Function


    Sub tx_send(ByVal _id As Integer, ByVal _fuc As Integer, ByRef frm As Main)
        If frm.mscom3.IsOpen = True Then
            Dim data(100) As Byte
            Dim data3(2) As Byte
            Dim multipliedValue As Integer ' = CInt(temp_c(3) * 100) ' 1.25 * 100 = 125
            Dim temp1 As Integer
            Dim temp2 As Integer
            Dim temp3 As Integer
            Dim temp4 As Integer

            Dim solar As String = Format(Val(temp_c(1)), "#0.0")
            Dim solar_cotrol As String = Format(Val(ilsa1_temp), "#0.0")
            Dim solar_day As String = Format(Val(ilsa_day), "#0.0")

            If solar.Length = 3 Then
                solar = solar.Substring(0, 2)
            Else
                solar = solar.Substring(0, 3)
            End If
            data(0) = Convert.ToByte(_id And &HFF)  '_id.ToString 'Convert.ToByte(_i)  'id
            data(1) = Convert.ToByte(Asc(","))  '"," '콤마
            data(2) = Convert.ToByte(_fuc And &HF)  'id
            data(3) = Convert.ToByte(Asc(","))  '"," '콤마
            data(4) = Convert.ToByte(Asc(S0ST_BT1)) 'Convert.ToByte(S0ST_BT1.ToString("X4"), 16)  '
            data(5) = Convert.ToByte(Asc(","))  '"," '콤마
            ' MessageBox.Show("ok1")

            If Arl_on(3) = 1 Then
                data(6) = Convert.ToByte(Asc("5"))
            ElseIf Arl_on(2) = 1 Then
                data(6) = Convert.ToByte(Asc("4"))
            ElseIf Arl_on(1) = 1 And Arl_on(0) = 1 Then
                data(6) = Convert.ToByte(Asc("3"))
            ElseIf Arl_on(1) = 1 Then
                data(6) = Convert.ToByte(Asc("2"))
            ElseIf Arl_on(0) = 1 Then
                data(6) = Convert.ToByte(Asc("1"))
            Else
                data(6) = Convert.ToByte(Asc("0"))
            End If

            data(7) = Convert.ToByte(Asc(","))  '"," '콤마
            'MessageBox.Show("ok2")
            If temp_c(3) >= 0.1 And temp_c(3) < 10 Then
                multipliedValue = CInt(temp_c(3) * 100)     'ec   ###########
                temp1 = multipliedValue \ 100
                data(8) = Convert.ToByte(Asc(temp1)) 'Convert.ToByte(temp1.ToString("X4"), 16)      Convert.ToByte(Asc(qq))' 
                data(9) = Convert.ToByte(Asc("."))  '

                temp2 = (multipliedValue \ 10) Mod 10
                data(10) = Convert.ToByte(Asc(temp2)) '  Convert.ToByte(temp2.ToString("X4"), 16)
                temp3 = multipliedValue Mod 10
                data(11) = Convert.ToByte(Asc(temp3)) ' Convert.ToByte(temp3.ToString("X4"), 16)
                data(12) = Convert.ToByte(Asc(","))  '"," '콤마

            Else
                data(8) = Convert.ToByte(Asc("0")) 'Convert.ToByte(0.ToString("X4"), 16)
                data(9) = Convert.ToByte(Asc("."))
                data(10) = Convert.ToByte(Asc("0")) 'Convert.ToByte(0.ToString("X4"), 16)
                data(11) = Convert.ToByte(Asc("0")) 'Convert.ToByte(0.ToString("X4"), 16)
                data(12) = Convert.ToByte(Asc(","))  '"," '콤마
            End If
            If temp_c(4) >= 0.1 And temp_c(4) < 10 Then
                'temp_c(0)         'ph   ###########
                multipliedValue = CInt(temp_c(4) * 100)    'ph   ###########
                temp1 = multipliedValue \ 100
                data(13) = Convert.ToByte(Asc(temp1)) ' Convert.ToByte(temp1.ToString("X4"), 16)
                data(14) = Convert.ToByte(Asc("."))
                temp2 = (multipliedValue \ 10) Mod 10
                data(15) = Convert.ToByte(Asc(temp2)) ' Convert.ToByte(temp2.ToString("X4"), 16)
                temp3 = multipliedValue Mod 10
                data(16) = Convert.ToByte(Asc(temp3)) ' Convert.ToByte(temp3.ToString("X4"), 16)
                data(17) = Convert.ToByte(Asc(","))  '"," '콤마
            Else
                data(13) = Convert.ToByte(Asc("0")) ' Convert.ToByte(0.ToString("X4"), 16)
                data(14) = Convert.ToByte(Asc("."))
                data(15) = Convert.ToByte(Asc("0")) ' Convert.ToByte(0.ToString("X4"), 16)
                data(16) = Convert.ToByte(Asc("0")) ' Convert.ToByte(0.ToString("X4"), 16)
                data(17) = Convert.ToByte(Asc(","))  '"," '콤마
            End If
            ' MessageBox.Show("ok3")
            multipliedValue = CInt(dsp_ec * 10)     '설정 ec
            temp1 = (multipliedValue \ 10) Mod 10
            data(18) = Convert.ToByte(Asc(temp1)) 'Convert.ToByte(temp1.ToString("X4"), 16)
            data(19) = Convert.ToByte(Asc("."))

            temp2 = multipliedValue Mod 10
            data(20) = Convert.ToByte(Asc(temp2)) 'Convert.ToByte(temp2.ToString("X4"), 16)
            data(21) = Convert.ToByte(Asc(","))  '"," '콤마


            multipliedValue = CInt(dsp_ph * 10)     '설정 ph
            temp1 = (multipliedValue \ 10) Mod 10
            data(22) = Convert.ToByte(Asc(temp1)) 'Convert.ToByte(temp1.ToString("X4"), 16)
            data(23) = Convert.ToByte(Asc("."))

            temp2 = multipliedValue Mod 10
            data(24) = Convert.ToByte(Asc(temp2)) 'Convert.ToByte(temp2.ToString("X4"), 16)
            data(25) = Convert.ToByte(Asc(","))  '"," '콤마


            temp1 = (tms_ch1 \ 10) Mod 10       '공급회수
            data(26) = Convert.ToByte(Asc(temp1)) 'Convert.ToByte(temp1.ToString("X4"), 16)
            temp2 = tms_ch1 Mod 10
            data(27) = Convert.ToByte(Asc(temp2)) 'Convert.ToByte(temp2.ToString("X4"), 16)
            data(28) = Convert.ToByte(Asc(","))  '"," '콤마


            temp1 = (gu_no \ 10) Mod 10       '공급구역
            data(29) = Convert.ToByte(Asc(temp1)) 'Convert.ToByte(temp1.ToString("X4"), 16)
            temp2 = gu_no Mod 10
            data(30) = Convert.ToByte(Asc(temp2)) 'Convert.ToByte(temp2.ToString("X4"), 16)
            data(31) = Convert.ToByte(Asc(","))  '"," '콤마


            temp1 = solar \ 100       '현재일사
            data(32) = Convert.ToByte(Asc(temp1)) 'Convert.ToByte(temp1.ToString("X4"), 16)
            temp2 = (solar \ 10) Mod 10
            data(33) = Convert.ToByte(Asc(temp2)) 'Convert.ToByte(temp2.ToString("X4"), 16)
            temp3 = solar Mod 10
            data(34) = Convert.ToByte(Asc(temp3)) 'Convert.ToByte(temp3.ToString("X4"), 16)
            data(35) = Convert.ToByte(Asc("0")) 'Convert.ToByte(0.ToString("X4"), 16)
            data(36) = Convert.ToByte(Asc(","))  '"," '콤마


            data(37) = Convert.ToByte(Asc(radio_ControlMode(0))) ' Convert.ToByte(radio_ControlMode(0).ToString("X4"), 16) 'radio_ControlMode(0) '공급방식
            data(38) = Convert.ToByte(Asc(","))  '"," '콤마

            temp1 = ilsa_set1 \ 100       '설정누적일사
            data(39) = Convert.ToByte(Asc(temp1)) ' Convert.ToByte(temp1.ToString("X4"), 16)
            temp2 = (ilsa_set1 \ 10) Mod 10
            data(40) = Convert.ToByte(Asc(temp2)) ' Convert.ToByte(temp2.ToString("X4"), 16)
            temp3 = ilsa_set1 Mod 10
            data(41) = Convert.ToByte(Asc(temp3)) ' Convert.ToByte(temp3.ToString("X4"), 16)
            data(42) = Convert.ToByte(Asc(","))  '"," '콤마


            temp1 = ilsa_set1 \ 100       '설정일사
            data(43) = Convert.ToByte(Asc(temp1)) ' Convert.ToByte(temp1.ToString("X4"), 16)
            temp2 = (ilsa_set1 \ 10) Mod 10
            data(44) = Convert.ToByte(Asc(temp2)) ' Convert.ToByte(temp2.ToString("X4"), 16)
            temp3 = ilsa_set1 Mod 10
            data(45) = Convert.ToByte(Asc(temp3)) ' Convert.ToByte(temp3.ToString("X4"), 16)
            data(46) = Convert.ToByte(Asc(","))  '"," '콤마


            temp1 = sbar_value \ 1000       '공급상태
            data(47) = Convert.ToByte(Asc(temp1)) ' Convert.ToByte(temp1.ToString("X4"), 16)
            temp2 = (sbar_value \ 100) Mod 100
            data(48) = Convert.ToByte(Asc(temp2)) ' Convert.ToByte(temp2.ToString("X4"), 16)
            temp3 = (sbar_value \ 10) Mod 10
            data(49) = Convert.ToByte(Asc(temp3)) ' Convert.ToByte(temp3.ToString("X4"), 16)
            temp4 = sbar_value Mod 10
            data(50) = Convert.ToByte(Asc(temp4)) ' Convert.ToByte(temp3.ToString("X4"), 16)
            data(51) = Convert.ToByte(Asc(","))  '"," '콤마



            '오늘공급중지
            data(52) = Convert.ToByte(Asc(cb_todayWatherStop)) ' Convert.ToByte(cb_todayWatherStop.ToString("X4"), 16)
            data(53) = Convert.ToByte(Asc(","))  '"," '콤마

            '강우상태
            data(54) = Convert.ToByte(Asc(cb_todayWatherStop)) ' Convert.ToByte(cb_todayWatherStop.ToString("X4"), 16)
            data(55) = Convert.ToByte(Asc(","))  '"," '콤마

            CRC16_Check1(data, 56)
            data(56) = CRC16 \ 256
            data(57) = Convert.ToByte(Asc(","))  '"," '콤마
            data(58) = CRC16 Mod 256
            data(59) = Convert.ToByte(Asc(","))  '"," '콤마
            frm.mscom3.Write(data, 0, 60)

        End If
    End Sub
    Sub CRC16_Check1(ByVal input_msg() As Byte, ByVal Data_length As Byte)
        Dim i As Integer, uchCRCHi As Byte, uchCRCLo As Byte, uindex As Byte
        uchCRCHi = &HFF
        uchCRCLo = &HFF

        For i = 0 To Data_length - 1 Step 1
            uindex = uchCRCHi Xor input_msg(i)
            uchCRCHi = uchCRCLo Xor CRC_Table_Hi(uindex)
            uchCRCLo = CRC_Table_Low(uindex)
        Next i

        CRC16 = uchCRCHi * 256 + uchCRCLo
    End Sub

    Public Sub StopEvent(ByRef frm As Main)
        Dim k As Integer, n As Integer

        If main_st = 0 Then Exit Sub '#############


        If S0ST_BT1 = 1 Then
            wt_end()            '====저장     
            S0ST_BT1 = 0
            S0ST_BT2 = 0
            ilsa1_temp = 0
            ilsa2_1_temp = 0
            ET_da(0) = 0
        ElseIf S0ST_BT1 = 0 Then
            Return
        End If

        zone = 0


        gu_no = 0
        gu_cnt = 0
        guon1_cnt = 0
        guon4_cnt = 0
        S0ST_BT = 0
        For k = 0 To 24             '구역밸브
            ST4_PT(k) = 0
        Next k
        ST4_PT(26) = 0
        gu_vbit = 0
        Arl_on(4) = 0



        main_ebt = " 공급 대기중"
        soket_main_ebt = 0
        guon2_cnt = 2 ' [phg] 복합제어 최소 기본대기
        guon3_cnt = 120
        guon2_1_cnt = 2
        guon3_1_cnt = 120
        ST4_PT(2) = 0
        vb_bit = 1

        gu_no = 0
        frm.img_AreaPort.Visible = False                '~~~~~~
        If Arl_on(0) Or Arl_on(1) Or Arl_on(2) Or Arl_on(3) = 1 Or Arl_on(6) = 1 Or Arl_on(12) = 1 Then
            ' If Arl_on(0) Or Arl_on(1) Or Arl_on(2) Or Arl_on(3) = 1 Or Arl_on(12) = 1 Then
            Arl_Count(6) = 0
            Arl_Count(5) = 0
            Arl_on(0) = 0
            Arl_on(1) = 0
            Arl_on(2) = 0
            Arl_on(3) = 0
            Arl_on(12) = 0
            Arl_on(5) = 0
            Arl_on(6) = 0
            ST4_PT(25) = 0
        End If
        Arl_on(4) = 0
        sev_arm(frm)
        '~~~~
        er_bit = 0




    End Sub
    Sub AreaClear()
        For k = 0 To 11
            cb_ControlMode(k) = False
        Next
    End Sub

    Sub Supply_AreaSetting(ByRef level As Integer, ByRef startArea As Integer, ByRef stopArea As Integer)




        If level = 1 Then
            If MODULE1.cb_SetBaseAreaControl = False Then
                For k = 0 To MODULE1.ud_SetBase(1) - 1
                    cb_ControlMode(k) = True
                Next
            Else
                For k = 0 To MODULE1.ud_SetBase(1) - 1
                    cb_ControlMode(k) = True
                Next

                For i = MODULE1.ud_SetBase(1) To MODULE1.ud_SetBase(1) + MODULE1.ud_SetBase(2) - 1
                    cb_ControlMode(i) = True
                Next
            End If
        Else
            For i = 0 To 11
                cb_ControlMode(i) = False
            Next

            For i = startArea - 1 To stopArea - 1
                cb_ControlMode(i) = True
            Next


        End If

    End Sub
    Public Sub Supply_Event(ByRef frm As Main)

        Dim k As Integer, n As Integer
        Dim check1 As Integer = 0
        Dim check2 As Integer = 0
        If radio_SetCom(1) = 0 Then Exit Sub
        Try

            If main_st = 0 Then
                Exit Sub '#############
            End If

            If Arl_on(0) Or Arl_on(1) Or Arl_on(2) Or Arl_on(3) = 1 Or Arl_on(6) = 1 Then
                Return
            End If


            If S0ST_BT1 = 1 Then
                Return '|||
            End If

            S0ST_BT1 = 1

            If MODULE1.cb_SetBaseAreaControl = False Then
                S0ST_BT2 = 0
            Else
                S0ST_BT2 = 3
            End If
            gu_no = 0

            If Not tms_on2 = 0 Then n = tms_on2 - 1
            If tms_on2 = 4 Then n = 0
            PageMove(PageView.MainDrive)

            frm.Timer2.Enabled = True

            rx_on = 0   '통신작동
        Catch exp As Exception
            exp.ToString()
        End Try

    End Sub
End Module
