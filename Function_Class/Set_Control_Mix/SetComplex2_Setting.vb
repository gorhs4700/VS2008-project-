Public Module SetComplex2_Setting
    Dim dataList As List(Of String) = New List(Of String)
    Dim _dataform As Set_Control_Mix
    Dim Data As String = ""


    Dim lengthCount As Integer = 0




    Sub dataSave(ByVal form As Set_Control_Mix)

        _dataform = form

        SetComplex2_LocalCheckBoxValueSetting()
        SetComplex2_LocalLabelValueSetting()

        dataList.Add(cb_SetComplex2_Sun_Local.ToString)   ' 일출 일몰 적용

        dataList.Add(label_SetComplex2_Sun_Local(0))
        dataList.Add(label_SetComplex2_Sun_Local(1))

        If cb_SetComplex2_Sun_Local = True Then
            dataList.Add(DateTypeCheange(MODULE1.label_SetComplex2_time1(0)))
            '   dataList.Add(DateTypeCheange(MODULE1.label_SetComplex2_time1(1)))
        Else

            dataList.Add(label_SetComplex2_time1_Local(0))
            '  dataList.Add(_dataform.label_eTime3_2.Text)
        End If

        '1시간대
        dataList.Add(cb_SetComplex2_1_Local(0).ToString)
        dataList.Add(label_SetComplex2_time1_Local(3))
        dataList.Add(label_SetComplex2_time1_Local(2))
        dataList.Add(label_SetComplex2_time1_Local(4))

        dataList.Add(label_SetComplex2_time1_Local(5))
        dataList.Add(cb_SetComplex2_1_Local(1).ToString)

        dataList.Add(cb_SetComplex2_time1_Local(0).ToString)
        dataList.Add(cb_SetComplex2_time1_Local(1).ToString)
        dataList.Add(cb_SetComplex2_time1_Local(2).ToString)
        dataList.Add(cb_SetComplex2_time1_Local(3).ToString)
        dataList.Add(cb_SetComplex2_time1_Local(4).ToString)
        dataList.Add(cb_SetComplex2_time1_Local(5).ToString)
        dataList.Add(cb_SetComplex2_time1_Local(6).ToString)
        dataList.Add(cb_SetComplex2_time1_Local(7).ToString)
        dataList.Add(cb_SetComplex2_time1_Local(8).ToString)
        dataList.Add(cb_SetComplex2_time1_Local(9).ToString)
        dataList.Add(cb_SetComplex2_time1_Local(10).ToString)
        dataList.Add(cb_SetComplex2_time1_Local(11).ToString)

        '2시간대
        dataList.Add(label_SetComplex2_time2_Local(0))

        dataList.Add(cb_SetComplex2_2_Local(0).ToString)
        dataList.Add(label_SetComplex2_time2_Local(3))
        dataList.Add(label_SetComplex2_time2_Local(2))
        dataList.Add(label_SetComplex2_time2_Local(4))

        dataList.Add(label_SetComplex2_time2_Local(5))
        dataList.Add(cb_SetComplex1_2_Local(1).ToString)

        dataList.Add(cb_SetComplex2_time2_Local(0).ToString)
        dataList.Add(cb_SetComplex2_time2_Local(1).ToString)
        dataList.Add(cb_SetComplex2_time2_Local(2).ToString)
        dataList.Add(cb_SetComplex2_time2_Local(3).ToString)
        dataList.Add(cb_SetComplex2_time2_Local(4).ToString)
        dataList.Add(cb_SetComplex2_time2_Local(5).ToString)
        dataList.Add(cb_SetComplex2_time2_Local(6).ToString)
        dataList.Add(cb_SetComplex2_time2_Local(7).ToString)
        dataList.Add(cb_SetComplex2_time2_Local(8).ToString)
        dataList.Add(cb_SetComplex2_time2_Local(9).ToString)
        dataList.Add(cb_SetComplex2_time2_Local(10).ToString)
        dataList.Add(cb_SetComplex2_time2_Local(11).ToString)

        '3시간대

        dataList.Add(label_SetComplex2_time3_Local(0))

        If cb_SetComplex2_Sun_Local = True Then
            dataList.Add(DateTypeCheange(MODULE1.label_SetComplex2_time3(1)))
        Else
            dataList.Add(label_SetComplex2_time3_Local(1))
        End If

        dataList.Add(cb_SetComplex2_3_Local(0).ToString)
        dataList.Add(label_SetComplex2_time3_Local(3))
        dataList.Add(label_SetComplex2_time3_Local(2))
        dataList.Add(label_SetComplex2_time3_Local(4))

        dataList.Add(label_SetComplex2_time3_Local(5))
        dataList.Add(cb_SetComplex2_3_Local(1).ToString)

        dataList.Add(cb_SetComplex2_time3_Local(0).ToString)
        dataList.Add(cb_SetComplex2_time3_Local(1).ToString)
        dataList.Add(cb_SetComplex2_time3_Local(2).ToString)
        dataList.Add(cb_SetComplex2_time3_Local(3).ToString)
        dataList.Add(cb_SetComplex2_time3_Local(4).ToString)
        dataList.Add(cb_SetComplex2_time3_Local(5).ToString)
        dataList.Add(cb_SetComplex2_time3_Local(6).ToString)
        dataList.Add(cb_SetComplex2_time3_Local(7).ToString)
        dataList.Add(cb_SetComplex2_time3_Local(8).ToString)
        dataList.Add(cb_SetComplex2_time3_Local(9).ToString)
        dataList.Add(cb_SetComplex2_time3_Local(10).ToString)
        dataList.Add(cb_SetComplex2_time3_Local(11).ToString)



        dataList.Add(cb_SetComplex2_Sunrize_L.ToString)
        dataList.Add(cb_SetComplex2_Sunset_L.ToString)
        dataList.Add(cb_mix_start_2_Local.ToString)



        Funtion_FileIO.File_Save(Main, "SetComplex2.ini", dataList)

        dataList.Clear()

    End Sub

    Private Sub SetComplex2_LocalCheckBoxValueSetting()

        '복합제어 1지역
        MODULE1.cb_SetComplex2_Sun = cb_SetComplex2_Sun_Local '복합 2지역 일출 일몰 적용

        MODULE1.cb_SetComplex2_1(0) = cb_SetComplex2_1_Local(0) ' 복합 2지역 1시간대 강제공급 체크
        MODULE1.cb_SetComplex2_1(1) = cb_SetComplex2_1_Local(1) ' 복합 2지역 1시간대 공급량 조절 적용 체크

        MODULE1.cb_SetComplex2_2(0) = cb_SetComplex2_2_Local(0) ' 복합 2지역 1시간대 강제공급 체크
        MODULE1.cb_SetComplex2_2(1) = cb_SetComplex2_2_Local(1) ' 복합 2지역 1시간대 공급량 조절 적용 체크

        MODULE1.cb_SetComplex2_3(0) = cb_SetComplex2_3_Local(0) ' 복합 2지역 1시간대 강제공급 체크
        MODULE1.cb_SetComplex2_3(1) = cb_SetComplex2_3_Local(1) ' 복합 2지역 1시간대 공급량 조절 적용 체크


        MODULE1.cb_SetComplex2_time1(0) = cb_SetComplex2_time1_Local(0) '복합 2지역 1시간대 1구역 공급 체크
        MODULE1.cb_SetComplex2_time1(1) = cb_SetComplex2_time1_Local(1) '복합 2지역 1시간대 2구역 공급 체크
        MODULE1.cb_SetComplex2_time1(2) = cb_SetComplex2_time1_Local(2)  '복합 2지역 1시간대 3구역 공급 체크
        MODULE1.cb_SetComplex2_time1(3) = cb_SetComplex2_time1_Local(3) '복합 2지역 1시간대 4구역 공급 체크
        MODULE1.cb_SetComplex2_time1(4) = cb_SetComplex2_time1_Local(4)  '복합 2지역 1시간대 5구역 공급 체크
        MODULE1.cb_SetComplex2_time1(5) = cb_SetComplex2_time1_Local(5) '복합 2지역 1시간대 6구역 공급 체크
        MODULE1.cb_SetComplex2_time1(6) = cb_SetComplex2_time1_Local(6) '복합 2지역 1시간대 7구역 공급 체크
        MODULE1.cb_SetComplex2_time1(7) = cb_SetComplex2_time1_Local(7) '복합 2지역 1시간대 8구역 공급 체크
        MODULE1.cb_SetComplex2_time1(8) = cb_SetComplex2_time1_Local(8) '복합 2지역 1시간대 9구역 공급 체크
        MODULE1.cb_SetComplex2_time1(9) = cb_SetComplex2_time1_Local(9) '복합 2지역 1시간대 10구역 공급 체크
        MODULE1.cb_SetComplex2_time1(10) = cb_SetComplex2_time1_Local(10) '복합 2지역 1시간대 11구역 공급 체크
        MODULE1.cb_SetComplex2_time1(11) = cb_SetComplex2_time1_Local(11) '복합 2지역 1시간대 12구역 공급 체크

        MODULE1.cb_SetComplex2_time2(0) = cb_SetComplex2_time2_Local(0) '복합 2지역 1시간대 1구역 공급 체크
        MODULE1.cb_SetComplex2_time2(1) = cb_SetComplex2_time2_Local(1) '복합 2지역 1시간대 2구역 공급 체크
        MODULE1.cb_SetComplex2_time2(2) = cb_SetComplex2_time2_Local(2) '복합 2지역 1시간대 3구역 공급 체크
        MODULE1.cb_SetComplex2_time2(3) = cb_SetComplex2_time2_Local(3) '복합 2지역 1시간대 4구역 공급 체크
        MODULE1.cb_SetComplex2_time2(4) = cb_SetComplex2_time2_Local(4) '복합 2지역 1시간대 5구역 공급 체크
        MODULE1.cb_SetComplex2_time2(5) = cb_SetComplex2_time2_Local(5) '복합 2지역 1시간대 6구역 공급 체크
        MODULE1.cb_SetComplex2_time2(6) = cb_SetComplex2_time2_Local(6) '복합 2지역 1시간대 7구역 공급 체크
        MODULE1.cb_SetComplex2_time2(7) = cb_SetComplex2_time2_Local(7) '복합 2지역 1시간대 8구역 공급 체크
        MODULE1.cb_SetComplex2_time2(8) = cb_SetComplex2_time2_Local(8) '복합 2지역 1시간대 9구역 공급 체크
        MODULE1.cb_SetComplex2_time2(9) = cb_SetComplex2_time2_Local(9) '복합 2지역 1시간대 10구역 공급 체크
        MODULE1.cb_SetComplex2_time2(10) = cb_SetComplex2_time2_Local(10) '복합 2지역 1시간대 11구역 공급 체크
        MODULE1.cb_SetComplex2_time2(11) = cb_SetComplex2_time2_Local(11) '복합 2지역 1시간대 12구역 공급 체크

        MODULE1.cb_SetComplex2_time3(0) = cb_SetComplex2_time3_Local(0) '복합 2지역 1시간대 1구역 공급 체크
        MODULE1.cb_SetComplex2_time3(1) = cb_SetComplex2_time3_Local(1) '복합 2지역 1시간대 2구역 공급 체크
        MODULE1.cb_SetComplex2_time3(2) = cb_SetComplex2_time3_Local(2) '복합 2지역 1시간대 3구역 공급 체크
        MODULE1.cb_SetComplex2_time3(3) = cb_SetComplex2_time3_Local(3) '복합 2지역 1시간대 4구역 공급 체크
        MODULE1.cb_SetComplex2_time3(4) = cb_SetComplex2_time3_Local(4) '복합 2지역 1시간대 5구역 공급 체크
        MODULE1.cb_SetComplex2_time3(5) = cb_SetComplex2_time3_Local(5) '복합 2지역 1시간대 6구역 공급 체크
        MODULE1.cb_SetComplex2_time3(6) = cb_SetComplex2_time3_Local(6) '복합 2지역 1시간대 7구역 공급 체크
        MODULE1.cb_SetComplex2_time3(7) = cb_SetComplex2_time3_Local(7) '복합 2지역 1시간대 8구역 공급 체크
        MODULE1.cb_SetComplex2_time3(8) = cb_SetComplex2_time3_Local(8) '복합 2지역 1시간대 9구역 공급 체크
        MODULE1.cb_SetComplex2_time3(9) = cb_SetComplex2_time3_Local(9) ''복합 2지역 1시간대 10구역 공급 체크
        MODULE1.cb_SetComplex2_time3(10) = cb_SetComplex2_time3_Local(10) '복합 2지역 1시간대 11구역 공급 체크
        MODULE1.cb_SetComplex2_time3(11) = cb_SetComplex2_time3_Local(11) '복합 2지역 1시간대 12구역 공급 체크

        cb_SetComplex2_Sunrize = cb_SetComplex2_Sunrize_L
        cb_SetComplex2_Sunset = cb_SetComplex2_Sunset_L
        MODULE1.cb_mix_start_2 = cb_mix_start_2_Local
    End Sub

    Private Sub SetComplex2_LocalLabelValueSetting()

        MODULE1.label_SetComplex2_Sun(0) = Convert.ToInt32(label_SetComplex2_Sun_Local(0)) '일출 몇분후 시작
        MODULE1.label_SetComplex2_Sun(1) = Convert.ToInt32(label_SetComplex2_Sun_Local(1)) ' 일몰 몇분 전 종료

        If cb_SetComplex2_Sun_Local = True Then
            MODULE1.label_SetComplex2_time1(0) = MODULE1.label_SetComplex2_time1(0) ' 1시간대 시작시간
            'MODULE1.label_SetComplex2_time1(1) = MODULE1.label_SetComplex2_time1(1) ' 1시간대 종료시간
        Else

            MODULE1.label_SetComplex2_time1(0) = Convert.ToInt32(label_SetComplex2_time1_Local(0).Replace(":", "")) ' 1시간대 시작시간
            'MODULE1.label_SetComplex2_time1(1) = Convert.ToInt32(_dataform.label_eTime3_2.Text.Replace(":", "")) ' 1시간대 종료시간
        End If

        MODULE1.label_SetComplex2_time1(2) = Convert.ToInt32(label_SetComplex2_time1_Local(2)) ' 1시간대 누적일사량
        MODULE1.label_SetComplex2_time1(3) = Convert.ToInt32(label_SetComplex2_time1_Local(3)) ' 1시간대 기본대기
        MODULE1.label_SetComplex2_time1(4) = Convert.ToInt32(label_SetComplex2_time1_Local(4)) ' 1시간대 강제공급
        MODULE1.label_SetComplex2_time1(5) = Convert.ToInt32(label_SetComplex2_time1_Local(5)) ' 1시간대 공급량 조절

        MODULE1.label_SetComplex2_time2(0) = Convert.ToInt32(label_SetComplex2_time2_Local(0).Replace(":", "")) ' 2시간대 시작시간
        ' MODULE1.label_SetComplex1_time2(1) = Convert.ToInt32(_dataform.label_eTime2.Text.Replace(":", "")) ' 2시간대 종료시간
        MODULE1.label_SetComplex2_time2(2) = Convert.ToInt32(label_SetComplex2_time2_Local(2)) ' 2시간대 누적일사량
        MODULE1.label_SetComplex2_time2(3) = Convert.ToInt32(label_SetComplex2_time2_Local(3)) ' 2시간대 기본대기
        MODULE1.label_SetComplex2_time2(4) = Convert.ToInt32(label_SetComplex2_time2_Local(4)) ' 2시간대 강제공급
        MODULE1.label_SetComplex2_time2(5) = Convert.ToInt32(label_SetComplex2_time2_Local(5)) ' 2시간대 공급량 조절

        MODULE1.label_SetComplex2_time3(0) = Convert.ToInt32(label_SetComplex2_time3_Local(0).Replace(":", "")) ' 3시간대 시작시간
        If _dataform.cb_sunStandard.Checked = True Then
            MODULE1.label_SetComplex2_time3(1) = MODULE1.label_SetComplex2_time3(1)
        Else
            MODULE1.label_SetComplex2_time3(1) = Convert.ToInt32(label_SetComplex2_time3_Local(1).Replace(":", "")) ' 3시간대 종료시간
        End If

        MODULE1.label_SetComplex2_time3(2) = Convert.ToInt32(label_SetComplex2_time3_Local(2)) ' 3시간대 누적일사량
        MODULE1.label_SetComplex2_time3(3) = Convert.ToInt32(label_SetComplex2_time3_Local(3)) ' 3시간대 기본대기
        MODULE1.label_SetComplex2_time3(4) = Convert.ToInt32(label_SetComplex2_time3_Local(4)) ' 3시간대 강제공급
        MODULE1.label_SetComplex2_time3(5) = Convert.ToInt32(label_SetComplex2_time3_Local(5)) ' 3시간대 공급량 조절

    End Sub

End Module
