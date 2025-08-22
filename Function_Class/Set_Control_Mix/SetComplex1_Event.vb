Imports DataComm
Imports System.Net
Imports System.Text

Public Module SetComplex1_Event

    Dim dataPointList As Dictionary(Of String, Integer) = New Dictionary(Of String, Integer)
    Dim dataList() As String
    Dim _dataform As Set_Control_Mix








    Sub DataLoad(ByVal form As Set_Control_Mix, ByVal data() As String)

        _dataform = form
        dataList = data


        Try

            SetComplex1_LocalCheckBoxValueSetting()

            SetComplex1_LocalLabelValueSetting()




            cb_SetComplex1_Sun_Local = Convert.ToBoolean(intChange(dataList(4)))  '일출,일몰
            label_SetComplex1_Sun_Local(0) = EtcFuntion.String_Check(dataList(5), NullCheckList.intValue)    '일출
            label_SetComplex1_Sun_Local(1) = EtcFuntion.String_Check(dataList(6), NullCheckList.intValue)    '일몰 적용시각
            label_SetComplex1_time1_Local(0) = dataList(7)
            label_SetComplex1_time2_Local(0) = dataList(8)
            label_SetComplex1_time3_Local(0) = dataList(9)
            label_SetComplex1_time3_Local(1) = dataList(10)

            label_SetComplex1_time1_Local(2) = dataList(11)
            label_SetComplex1_time1_Local(3) = dataList(12)
            label_SetComplex1_time1_Local(4) = dataList(13)
            cb_SetComplex1_1_Local(0) = Convert.ToBoolean(intChange(dataList(14)))
            label_SetComplex1_time1_Local(5) = dataList(15)
            cb_SetComplex1_1_Local(1) = Convert.ToBoolean(intChange(dataList(16)))


            label_SetComplex1_time2_Local(2) = dataList(17)
            label_SetComplex1_time2_Local(3) = dataList(18)
            label_SetComplex1_time2_Local(4) = dataList(19)
            cb_SetComplex1_2_Local(0) = Convert.ToBoolean(intChange(dataList(20)))
            label_SetComplex1_time2_Local(5) = dataList(21)
            cb_SetComplex1_2_Local(1) = Convert.ToBoolean(intChange(dataList(22)))

            label_SetComplex1_time3_Local(2) = dataList(23)
            label_SetComplex1_time3_Local(3) = dataList(24)
            label_SetComplex1_time3_Local(4) = dataList(25)
            cb_SetComplex1_3_Local(0) = Convert.ToBoolean(intChange(dataList(26)))
            label_SetComplex1_time3_Local(5) = dataList(27)
            cb_SetComplex1_3_Local(1) = Convert.ToBoolean(intChange(dataList(28)))



            cb_SetComplex1_time1_Local(0) = Convert.ToBoolean(intChange(dataList(29))) '
            cb_SetComplex1_time1_Local(1) = Convert.ToBoolean(intChange(dataList(30))) '
            cb_SetComplex1_time1_Local(2) = Convert.ToBoolean(intChange(dataList(31))) '
            cb_SetComplex1_time1_Local(3) = Convert.ToBoolean(intChange(dataList(32))) '
            cb_SetComplex1_time1_Local(4) = Convert.ToBoolean(intChange(dataList(33))) '
            cb_SetComplex1_time1_Local(5) = Convert.ToBoolean(intChange(dataList(34))) '
            cb_SetComplex1_time1_Local(6) = Convert.ToBoolean(intChange(dataList(35))) '
            cb_SetComplex1_time1_Local(7) = Convert.ToBoolean(intChange(dataList(36))) '
            cb_SetComplex1_time1_Local(8) = Convert.ToBoolean(intChange(dataList(37))) '
            cb_SetComplex1_time1_Local(9) = Convert.ToBoolean(intChange(dataList(38)))
            cb_SetComplex1_time1_Local(10) = Convert.ToBoolean(intChange(dataList(39)))
            cb_SetComplex1_time1_Local(11) = Convert.ToBoolean(intChange(dataList(40)))

            cb_SetComplex1_time2_Local(0) = Convert.ToBoolean(intChange(dataList(41))) ''
            cb_SetComplex1_time2_Local(1) = Convert.ToBoolean(intChange(dataList(42))) ''
            cb_SetComplex1_time2_Local(2) = Convert.ToBoolean(intChange(dataList(43))) ''
            cb_SetComplex1_time2_Local(3) = Convert.ToBoolean(intChange(dataList(44))) ''
            cb_SetComplex1_time2_Local(4) = Convert.ToBoolean(intChange(dataList(45))) ''
            cb_SetComplex1_time2_Local(5) = Convert.ToBoolean(intChange(dataList(46))) ''
            cb_SetComplex1_time2_Local(6) = Convert.ToBoolean(intChange(dataList(47))) ''
            cb_SetComplex1_time2_Local(7) = Convert.ToBoolean(intChange(dataList(48))) ''
            cb_SetComplex1_time2_Local(8) = Convert.ToBoolean(intChange(dataList(49))) ''
            cb_SetComplex1_time2_Local(9) = Convert.ToBoolean(intChange(dataList(50)))
            cb_SetComplex1_time2_Local(10) = Convert.ToBoolean(intChange(dataList(51)))
            cb_SetComplex1_time2_Local(11) = Convert.ToBoolean(intChange(dataList(52)))


            cb_SetComplex1_time3_Local(0) = Convert.ToBoolean(intChange(dataList(53))) ''
            cb_SetComplex1_time3_Local(1) = Convert.ToBoolean(intChange(dataList(54))) ''
            cb_SetComplex1_time3_Local(2) = Convert.ToBoolean(intChange(dataList(55))) ''
            cb_SetComplex1_time3_Local(3) = Convert.ToBoolean(intChange(dataList(56))) ''
            cb_SetComplex1_time3_Local(4) = Convert.ToBoolean(intChange(dataList(57))) ''
            cb_SetComplex1_time3_Local(5) = Convert.ToBoolean(intChange(dataList(58))) ''
            cb_SetComplex1_time3_Local(6) = Convert.ToBoolean(intChange(dataList(59))) ''
            cb_SetComplex1_time3_Local(7) = Convert.ToBoolean(intChange(dataList(60))) ''
            cb_SetComplex1_time3_Local(8) = Convert.ToBoolean(intChange(dataList(61))) ''
            cb_SetComplex1_time3_Local(9) = Convert.ToBoolean(intChange(dataList(62)))
            cb_SetComplex1_time3_Local(10) = Convert.ToBoolean(intChange(dataList(63)))
            cb_SetComplex1_time3_Local(11) = Convert.ToBoolean(intChange(dataList(64)))

            cb_SetComplex1_Sunrize_L = Convert.ToBoolean(intChange(dataList(65)))
            cb_SetComplex1_Sunset_L = Convert.ToBoolean(intChange(dataList(66)))
            cb_mix_start_Local = Convert.ToBoolean(intChange(dataList(67)))


            If _dataform.cb_MaxWait1.Checked = True Then
                CommonFuntion.FontChange(_dataform.label_maxMin1, Color.WhiteSmoke, True)
            Else
                CommonFuntion.FontChange(_dataform.label_maxMin1, Color.Gray, False)
            End If

            If _dataform.cb_supply1.Checked = True Then
                CommonFuntion.FontChange(_dataform.label_supply1, Color.GreenYellow, True)
            Else
                CommonFuntion.FontChange(_dataform.label_supply1, Color.Gray, False)
            End If

            If _dataform.cb_MaxWait2.Checked = True Then
                CommonFuntion.FontChange(_dataform.label_maxMin2, Color.WhiteSmoke, True)
            Else
                CommonFuntion.FontChange(_dataform.label_maxMin2, Color.Gray, False)
            End If

            If _dataform.cb_supply2.Checked = True Then
                CommonFuntion.FontChange(_dataform.label_supply2, Color.GreenYellow, True)
            Else
                CommonFuntion.FontChange(_dataform.label_supply2, Color.Gray, False)
            End If

            If _dataform.cb_MaxWait3.Checked = True Then
                CommonFuntion.FontChange(_dataform.label_maxMin3, Color.WhiteSmoke, True)
            Else
                CommonFuntion.FontChange(_dataform.label_maxMin3, Color.Gray, False)
            End If

            If _dataform.cb_supply3.Checked = True Then
                CommonFuntion.FontChange(_dataform.label_supply3, Color.GreenYellow, True)
            Else
                CommonFuntion.FontChange(_dataform.label_supply3, Color.Gray, False)
            End If

            _dataform.rd_A.Checked = True

            SetComplex1_Setting.dataSave(Global_value.Set_Control_Mix_Form)

            PageMove(PageView.SetComplex1)
            Viewer_SendToServer2("#SR" + "," + deviceIp + "," + "X" + my_id & "," + "#RO" + "," + "#M1" + "," + "1" + "," + "$")
        Catch ex As Exception
            Viewer_SendToServer2("#SR" + "," + deviceIp + "," + "X" + my_id & "," + "#RO" + "," + "#M1" + "," + "2" + "," + "$")
            loadError = loadError & ",m1"
        End Try





    End Sub


    Private Sub SetComplex1_LocalCheckBoxValueSetting()

        '복합제어 1지역
        MODULE1.cb_SetComplex1_Sun = Convert.ToBoolean(intChange(dataList(4))) '복합 1지역 일출 일몰 적용

        MODULE1.cb_SetComplex1_1(0) = Convert.ToBoolean(intChange(dataList(14))) ' 복합 1지역 1시간대 강제공급 체크
        MODULE1.cb_SetComplex1_1(1) = Convert.ToBoolean(intChange(dataList(16))) ' 복합 1지역 1시간대 공급량 조절 적용 체크


        MODULE1.cb_SetComplex1_2(1) = Convert.ToBoolean(intChange(dataList(20))) ' 복합 1지역 2시간대 강제공급 체크
        MODULE1.cb_SetComplex1_2(2) = Convert.ToBoolean(intChange(dataList(22))) ' 복합 1지역 2시간대 공급량 조절 적용 체크


        MODULE1.cb_SetComplex1_3(1) = Convert.ToBoolean(intChange(dataList(26))) ' 복합 1지역 3시간대 강제공급 체크
        MODULE1.cb_SetComplex1_3(2) = Convert.ToBoolean(intChange(dataList(28))) ' 복합 1지역 3시간대 공급량 조절 적용 체크

        MODULE1.cb_SetComplex1_time1(0) = Convert.ToBoolean(intChange(dataList(29))) '복합 1지역 1시간대 1구역 공급 체크
        MODULE1.cb_SetComplex1_time1(1) = Convert.ToBoolean(intChange(dataList(30))) ' 복합 1지역 1시간대 2구역 공급 체크
        MODULE1.cb_SetComplex1_time1(2) = Convert.ToBoolean(intChange(dataList(31))) '복합 1지역 1시간대 3구역 공급 체크
        MODULE1.cb_SetComplex1_time1(3) = Convert.ToBoolean(intChange(dataList(32))) '복합 1지역 1시간대 4구역 공급 체크
        MODULE1.cb_SetComplex1_time1(4) = Convert.ToBoolean(intChange(dataList(33))) '복합 1지역 1시간대 5구역 공급 체크
        MODULE1.cb_SetComplex1_time1(5) = Convert.ToBoolean(intChange(dataList(34))) '복합 1지역 1시간대 6구역 공급 체크
        MODULE1.cb_SetComplex1_time1(6) = Convert.ToBoolean(intChange(dataList(35))) '복합 1지역 1시간대 7구역 공급 체크
        MODULE1.cb_SetComplex1_time1(7) = Convert.ToBoolean(intChange(dataList(36))) '복합 1지역 1시간대 8구역 공급 체크
        MODULE1.cb_SetComplex1_time1(8) = Convert.ToBoolean(intChange(dataList(37))) '복합 1지역 1시간대 9구역 공급 체크
        MODULE1.cb_SetComplex1_time1(9) = Convert.ToBoolean(intChange(dataList(38))) '복합 1지역 1시간대 10구역 공급 체크
        MODULE1.cb_SetComplex1_time1(10) = Convert.ToBoolean(intChange(dataList(39))) '복합 1지역 1시간대 11구역 공급 체크
        MODULE1.cb_SetComplex1_time1(11) = Convert.ToBoolean(intChange(dataList(40))) '복합 1지역 1시간대 12구역 공급 체크

        MODULE1.cb_SetComplex1_time2(0) = Convert.ToBoolean(intChange(dataList(41))) '복합 1지역 2시간대 1구역 공급 체크
        MODULE1.cb_SetComplex1_time2(1) = Convert.ToBoolean(intChange(dataList(42))) '복합 1지역 2시간대 2구역 공급 체크
        MODULE1.cb_SetComplex1_time2(2) = Convert.ToBoolean(intChange(dataList(43))) '복합 1지역 2시간대 3구역 공급 체크
        MODULE1.cb_SetComplex1_time2(3) = Convert.ToBoolean(intChange(dataList(44))) '복합 1지역 2시간대 4구역 공급 체크
        MODULE1.cb_SetComplex1_time2(4) = Convert.ToBoolean(intChange(dataList(45))) '복합 1지역 2시간대 5구역 공급 체크
        MODULE1.cb_SetComplex1_time2(5) = Convert.ToBoolean(intChange(dataList(46))) '복합 1지역 2시간대 6구역 공급 체크
        MODULE1.cb_SetComplex1_time2(6) = Convert.ToBoolean(intChange(dataList(47))) '복합 1지역 2시간대 7구역 공급 체크
        MODULE1.cb_SetComplex1_time2(7) = Convert.ToBoolean(intChange(dataList(48))) '복합 1지역 2시간대 8구역 공급 체크
        MODULE1.cb_SetComplex1_time2(8) = Convert.ToBoolean(intChange(dataList(49))) '복합 1지역 2시간대 9구역 공급 체크
        MODULE1.cb_SetComplex1_time2(9) = Convert.ToBoolean(intChange(dataList(50))) '복합 1지역 2시간대 10구역 공급 체크
        MODULE1.cb_SetComplex1_time2(10) = Convert.ToBoolean(intChange(dataList(51))) '복합 1지역 2시간대 11구역 공급 체크
        MODULE1.cb_SetComplex1_time2(11) = Convert.ToBoolean(intChange(dataList(52))) '복합 1지역 2시간대 12구역 공급 체크


        MODULE1.cb_SetComplex1_time3(0) = Convert.ToBoolean(intChange(dataList(53))) '복합 1지역 3시간대 1구역 공급 체크
        MODULE1.cb_SetComplex1_time3(1) = Convert.ToBoolean(intChange(dataList(54))) '복합 1지역 3시간대 2구역 공급 체크
        MODULE1.cb_SetComplex1_time3(2) = Convert.ToBoolean(intChange(dataList(55))) '복합 1지역 3시간대 3구역 공급 체크
        MODULE1.cb_SetComplex1_time3(3) = Convert.ToBoolean(intChange(dataList(56))) '복합 1지역 3시간대 4구역 공급 체크
        MODULE1.cb_SetComplex1_time3(4) = Convert.ToBoolean(intChange(dataList(57))) '복합 1지역 3시간대 5구역 공급 체크
        MODULE1.cb_SetComplex1_time3(5) = Convert.ToBoolean(intChange(dataList(58))) '복합 1지역 3시간대 6구역 공급 체크
        MODULE1.cb_SetComplex1_time3(6) = Convert.ToBoolean(intChange(dataList(59))) '복합 1지역 3시간대 7구역 공급 체크
        MODULE1.cb_SetComplex1_time3(7) = Convert.ToBoolean(intChange(dataList(60))) '복합 1지역 3시간대 8구역 공급 체크
        MODULE1.cb_SetComplex1_time3(8) = Convert.ToBoolean(intChange(dataList(61))) '복합 1지역 3시간대 9구역 공급 체크
        MODULE1.cb_SetComplex1_time3(9) = Convert.ToBoolean(intChange(dataList(62))) '복합 1지역 3시간대 10구역 공급 체크
        MODULE1.cb_SetComplex1_time3(10) = Convert.ToBoolean(intChange(dataList(63))) '복합 1지역 3시간대 11구역 공급 체크
        MODULE1.cb_SetComplex1_time3(11) = Convert.ToBoolean(intChange(dataList(64))) '복합 1지역 3시간대 12구역 공급 체크

        MODULE1.cb_SetComplex1_Sunrize = Convert.ToBoolean(intChange(dataList(65)))
        MODULE1.cb_SetComplex1_Sunset = Convert.ToBoolean(intChange(dataList(66)))
        MODULE1.cb_mix_start = Convert.ToBoolean(intChange(dataList(67)))

    End Sub

    Private Sub SetComplex1_LocalLabelValueSetting()

        MODULE1.label_SetComplex1_Sun(0) = Convert.ToInt32(dataList(5)) '일출 몇분후 시작
        MODULE1.label_SetComplex1_Sun(1) = Convert.ToInt32(dataList(6)) ' 일몰 몇분 전 종료


        If cb_SetComplex1_Sun = True Then
            MODULE1.label_SetComplex1_time1(0) = MODULE1.label_SetComplex1_time1(0)
        Else

            MODULE1.label_SetComplex1_time1(0) = Convert.ToInt32(dataList(7).Replace(":", "")) ' 1시간대 시작시간
        End If

        '  MODULE1.label_SetComplex1_time1(1) = Convert.ToInt32(_dataform.label_eTime1.Text.Replace(":", "")) ' 1시간대 종료시간
        MODULE1.label_SetComplex1_time1(2) = Convert.ToInt32(dataList(11)) ' 1시간대 누적일사량
        MODULE1.label_SetComplex1_time1(3) = Convert.ToInt32(dataList(12)) ' 1시간대 기본대기
        MODULE1.label_SetComplex1_time1(4) = Convert.ToInt32(dataList(13)) ' 1시간대 강제공급
        MODULE1.label_SetComplex1_time1(5) = Convert.ToInt32(dataList(15))  ' 1시간대 공급량 조절

        MODULE1.label_SetComplex1_time2(0) = Convert.ToInt32(dataList(8).Replace(":", "")) ' 2시간대 시작시간
        ' MODULE1.label_SetComplex1_time2(1) = Convert.ToInt32(_dataform.label_eTime2.Text.Replace(":", "")) ' 2시간대 종료시간
        MODULE1.label_SetComplex1_time2(2) = Convert.ToInt32(dataList(17)) ' 2시간대 누적일사량
        MODULE1.label_SetComplex1_time2(3) = Convert.ToInt32(dataList(18)) ' 2시간대 기본대기
        MODULE1.label_SetComplex1_time2(4) = Convert.ToInt32(dataList(19)) ' 2시간대 강제공급
        MODULE1.label_SetComplex1_time2(5) = Convert.ToInt32(dataList(21))  ' 2시간대 공급량 조절

        MODULE1.label_SetComplex1_time3(0) = Convert.ToInt32(dataList(9).Replace(":", "")) ' 3시간대 시작시간
        If cb_SetComplex1_Sun = True Then
            MODULE1.label_SetComplex1_time3(1) = MODULE1.label_SetComplex1_time3(1)
        Else
            MODULE1.label_SetComplex1_time3(1) = Convert.ToInt32(dataList(10).Replace(":", "")) ' 3시간대 종료시간
        End If

        MODULE1.label_SetComplex1_time3(2) = Convert.ToInt32(dataList(23)) ' 3시간대 누적일사량
        MODULE1.label_SetComplex1_time3(3) = Convert.ToInt32(dataList(24)) ' 3시간대 기본대기
        MODULE1.label_SetComplex1_time3(4) = Convert.ToInt32(dataList(25)) ' 3시간대 강제공급
        MODULE1.label_SetComplex1_time3(5) = Convert.ToInt32(dataList(27))  ' 3시간대 공급량 조절



    End Sub
    Private Sub BaseSettingEtcSettingLoad()
        If MODULE1.radio_SetBase(3) = 0 And MODULE1.radio_SetBase(4) = 0 Then
            MODULE1.etc_SetBase = True
        Else
            MODULE1.etc_SetBase = False
        End If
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

    Sub DataSave(ByVal form As Set_Control_Mix, ByRef code As String)
        Dim s_msg As String
        Dim bRet As Boolean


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
        sendData += "#M1" & ","


        sendData += Convert.ToInt32(cb_SetComplex1_Sun) & ","

        sendData += label_SetComplex1_Sun(0) & ","
        sendData += label_SetComplex1_Sun(1) & ","

        sendData += DateTypeCheange(MODULE1.label_SetComplex1_time1(0)) & ","
    
        sendData += DateTypeCheange(label_SetComplex1_time2(0)) & ","
        sendData += DateTypeCheange(label_SetComplex1_time3(0)) & ","
        sendData += DateTypeCheange(label_SetComplex1_time3(1)) & ","



        sendData += label_SetComplex1_time1(2) & ","
        sendData += label_SetComplex1_time1(3) & ","
        sendData += label_SetComplex1_time1(4) & ","
        sendData += Convert.ToInt32(cb_SetComplex1_1(0)) & ","
        sendData += label_SetComplex1_time1(5) & ","
        sendData += Convert.ToInt32(cb_SetComplex1_1(1)) & ","

        sendData += label_SetComplex1_time2(2) & ","
        sendData += label_SetComplex1_time2(3) & ","
        sendData += label_SetComplex1_time2(4) & ","
        sendData += Convert.ToInt32(cb_SetComplex1_2(1)) & ","
        sendData += label_SetComplex1_time2(5) & ","
        sendData += Convert.ToInt32(cb_SetComplex1_2(2)) & ","

        sendData += label_SetComplex1_time3(2) & ","
        sendData += label_SetComplex1_time3(3) & ","
        sendData += label_SetComplex1_time3(4) & ","
        sendData += Convert.ToInt32(cb_SetComplex1_3(1)) & ","
        sendData += label_SetComplex1_time3(5) & ","
        sendData += Convert.ToInt32(cb_SetComplex1_3(2)) & ","

        sendData += Convert.ToInt32(cb_SetComplex1_time1(0)) & ","
        sendData += Convert.ToInt32(cb_SetComplex1_time1(1)) & ","
        sendData += Convert.ToInt32(cb_SetComplex1_time1(2)) & ","
        sendData += Convert.ToInt32(cb_SetComplex1_time1(3)) & ","
        sendData += Convert.ToInt32(cb_SetComplex1_time1(4)) & ","
        sendData += Convert.ToInt32(cb_SetComplex1_time1(5)) & ","
        sendData += Convert.ToInt32(cb_SetComplex1_time1(6)) & ","
        sendData += Convert.ToInt32(cb_SetComplex1_time1(7)) & ","
        sendData += Convert.ToInt32(cb_SetComplex1_time1(8)) & ","
        sendData += Convert.ToInt32(cb_SetComplex1_time1(9)) & ","
        sendData += Convert.ToInt32(cb_SetComplex1_time1(10)) & ","
        sendData += Convert.ToInt32(cb_SetComplex1_time1(11)) & ","

        sendData += Convert.ToInt32(cb_SetComplex1_time2(0)) & ","
        sendData += Convert.ToInt32(cb_SetComplex1_time2(1)) & ","
        sendData += Convert.ToInt32(cb_SetComplex1_time2(2)) & ","
        sendData += Convert.ToInt32(cb_SetComplex1_time2(3)) & ","
        sendData += Convert.ToInt32(cb_SetComplex1_time2(4)) & ","
        sendData += Convert.ToInt32(cb_SetComplex1_time2(5)) & ","
        sendData += Convert.ToInt32(cb_SetComplex1_time2(6)) & ","
        sendData += Convert.ToInt32(cb_SetComplex1_time2(7)) & ","
        sendData += Convert.ToInt32(cb_SetComplex1_time2(8)) & ","
        sendData += Convert.ToInt32(cb_SetComplex1_time2(9)) & ","
        sendData += Convert.ToInt32(cb_SetComplex1_time2(10)) & ","
        sendData += Convert.ToInt32(cb_SetComplex1_time2(11)) & ","


        sendData += Convert.ToInt32(cb_SetComplex1_time3(0)) & ","
        sendData += Convert.ToInt32(cb_SetComplex1_time3(1)) & ","
        sendData += Convert.ToInt32(cb_SetComplex1_time3(2)) & ","
        sendData += Convert.ToInt32(cb_SetComplex1_time3(3)) & ","
        sendData += Convert.ToInt32(cb_SetComplex1_time3(4)) & ","
        sendData += Convert.ToInt32(cb_SetComplex1_time3(5)) & ","
        sendData += Convert.ToInt32(cb_SetComplex1_time3(6)) & ","
        sendData += Convert.ToInt32(cb_SetComplex1_time3(7)) & ","
        sendData += Convert.ToInt32(cb_SetComplex1_time3(8)) & ","
        sendData += Convert.ToInt32(cb_SetComplex1_time3(9)) & ","
        sendData += Convert.ToInt32(cb_SetComplex1_time3(10)) & ","
        sendData += Convert.ToInt32(cb_SetComplex1_time3(11)) & ","

        sendData += Convert.ToInt32(cb_SetComplex1_Sunrize) & ","
        sendData += Convert.ToInt32(cb_SetComplex1_Sunset) & ","
        sendData += Convert.ToInt32(cb_mix_start) & ","





        Return sendData
    End Function

End Module




