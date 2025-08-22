Imports System
Imports System.IO


Public Class Data_Search

    Private Sub Data_Search_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim cc As String
        Try
            cc = Format(Now(), "yyMM")
            day_st = Format(Now(), "MMdd")
            Me.DateTimePicker2.Value = Format(Now(), "yyyy-MM-dd")




            Select Case DSP_CH
                Case PageView.SensorGrapfView
                    data_Read(cc)
                    smart_draw3(Me)
                    ST4_dsp0_Test()
                Case PageView.SupplyDataView
                    wat_Read(cc, day_st)
                    st44_dsp1_Test()
                Case PageView.SupplyGrapfView
                    wat_Read2(cc)

                Case PageView.WarrningDataView
                    cc = Format(Now(), "yyMMdd")
                    arm_Read(Me, cc)
                    ST4_dsp4()
                Case PageView.SettingDataView
                    setting_Read(cc, day_st)
                    setting_view()



            End Select


            'Select Case Me.ST4_01.SelectedIndex     '초기설정탭구분     
            '    Case 0
            '        data_Read(cc)
            '        smart_draw2(Me)
            '        ST4_dsp0()
            '    Case 1
            '        st44_dsp1()
            '    Case 2
            '        ST4_dsp2()                         '
            '    Case 3
            '        ST4_dsp4()
            'End Select
        Catch exp As Exception
            exp.ToString()
        End Try
    End Sub
    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        If zero_bit = 1 Then
            '   Me.DateTimePicker1.Value = Format(Now(), "yyyy-MM-dd")
            zero_bit = 0
        End If
    End Sub








    Public Sub ST4_dsp2() '메인시작시 1번만 호출함

        Try
            'Me.SmartDraw1.Visible = False
            'Me.SmartDraw1.Top = 303
            'Me.SmartDraw1.Left = 10
            'Me.SmartDraw1.Width = 557
            'Me.SmartDraw1.Height = 12
            'Me.SmartDraw1.BackDraw.SetFontCfg(11, Color.Yellow)
            'j = 1
            'For i = 0 To 30
            '    Me.SmartDraw1.BackDraw.TextOut((i * j) + 2, 0, i + 1.ToString())
            '    j = 18
            'Next

            'ST4_dsp3()
            'Me.SmartDraw1.Visible = True
        Catch exp As Exception
            exp.ToString()
        End Try
    End Sub















    Public Sub ST4_dsp3() '메인시호출함
        Dim i As Integer, s(1) As Integer, a As Integer

        Dim sbar() As SmartX.SmartProgressBar = {SBar_1, SBar_2, SBar_3, SBar_4, SBar_5, SBar_6, SBar_7, SBar_8, SBar_9, SBar_10, SBar_11, SBar_12, SBar_13, SBar_14, SBar_15, SBar_16, SBar_17, SBar_18, SBar_19, SBar_20, SBar_21, SBar_22, SBar_23, SBar_24, SBar_25, SBar_26, SBar_27, SBar_28, SBar_29, SBar_30, SBar_31}
        Dim sml() As SmartX.SmartLabel = {Sml_1, Sml_2, Sml_3, Sml_4, Sml_5, Sml_6, Sml_7, Sml_8, Sml_9, Sml_10, Sml_11, Sml_12, Sml_13, Sml_14, Sml_15, Sml_16, Sml_17, Sml_18, Sml_19, Sml_20, Sml_21, Sml_22, Sml_23, Sml_24, Sml_25, Sml_26, Sml_27, Sml_28, Sml_29, Sml_30, Sml_31}

        a = Val(Format(Me.DateTimePicker4.Value, "dd"))

        '  SmartInnerForm3.Visible = False

        Try
            For i = 0 To 30
                s(0) = Val(da_Buf(i).fai(0))

                If Val(da_Buf(i).fai(1)) = 0 Then
                    sbar(i).Maximum = 50
                    '   Else
                    '      sbar(i).Maximum = 300
                End If

                sbar(i).Value = s(0)
                sml(i).Text = Format(Val(s(0)), "#0")


            Next i


            If Val(da_Buf(a - 1).fai(1)) = 0 Then
                '   label_unit.Text = "톤"
                SmartInnerForm3.BackImage = My.Resources.img_SupplyGraph1
                'Else
                '    SmartInnerForm3.BackImage = My.Resources.img_SupplyGraph2
            End If


            s(0) = 0
            s(0) = Val(da_Buf(a - 1).fai(0))

            ' SmartInnerForm3.Visible = True

        Catch exp As Exception
            exp.ToString()
        End Try
    End Sub



    Public Sub ST4_dsp4() '
        Dim i As Integer
        ListView4.Items.Clear()
        If armCount < 1 Then
            Return
        End If



        Try
            Me.ListView4.Visible = False
            For i = 0 To armCount - 1

                Dim item As ListViewItem = New ListViewItem

                item.Text = (i + 1).ToString


                ListView4.Items.Insert(i, item)

                If i Mod 2 = 0 Then

                    ListView4.Items(i).BackColor = Color.FromArgb(192, 224, 255)

                Else
                    ListView4.Items(i).BackColor = Color.FromArgb(192, 255, 192)

                End If

                ListView4.Items(i).ForeColor = Color.Red
                ListView4.Font = New System.Drawing.Font("Tahoma", 10, System.Drawing.FontStyle.Bold)

                ListView4.Items.Item(i).SubItems.Add(Mid(Arl_buff(i), 1, 17))

                Select Case Val(Mid(Arl_buff(i), 18, 2))
                    Case 0 : ListView4.Items.Item(i).SubItems.Add("---")
                    Case 1 : ListView4.Items.Item(i).SubItems.Add("발생")
                End Select


                If Val(Mid(Arl_buff(i), 20, 2)) = 0 Then
                    If Val(Mid(Arl_buff(i), 28, 2)) = 1 Then
                        ListView4.Items.Item(i).SubItems.Add("값 차이 경보")
                    Else
                        ListView4.Items.Item(i).SubItems.Add("---")
                    End If
                ElseIf Val(Mid(Arl_buff(i), 20, 2)) = 1 Then
                    ListView4.Items.Item(i).SubItems.Add("발생")
                End If

                'Select Case Val(Mid(Arl_buff(i), 20, 2))
                '    Case 0 : ListView4.Items.Item(i).SubItems.Add("---")
                '    Case 1 : ListView4.Items.Item(i).SubItems.Add("발생")
                'End Select 
                Select Case Val(Mid(Arl_buff(i), 22, 2))  '공급유량 경보
                    Case 0 : ListView4.Items.Item(i).SubItems.Add("---")
                    Case 1 : ListView4.Items.Item(i).SubItems.Add("발생")
                End Select

                Select Case Val(Mid(Arl_buff(i), 28, 2)) ' 유량센서 경보
                    Case 0 : ListView4.Items.Item(i).SubItems.Add("---")
                    Case 1 : ListView4.Items.Item(i).SubItems.Add("발생")
                End Select

                Select Case Val(Mid(Arl_buff(i), 24, 2))
                    Case 0 : ListView4.Items.Item(i).SubItems.Add("---")
                    Case 1 : ListView4.Items.Item(i).SubItems.Add("발생")
                End Select
                Select Case Val(Mid(Arl_buff(i), 26, 2))
                    Case 0 : ListView4.Items.Item(i).SubItems.Add("---")
                    Case 1 : ListView4.Items.Item(i).SubItems.Add("비상정지 버튼")
                    Case 2 : ListView4.Items.Item(i).SubItems.Add("일시정지 버튼")
                    Case 3 : ListView4.Items.Item(i).SubItems.Add("Booting(부팅)")
                    Case 4 : ListView4.Items.Item(i).SubItems.Add("비상정지 해제")
                    Case 5 : ListView4.Items.Item(i).SubItems.Add("오늘공급중지")
                    Case 6 : ListView4.Items.Item(i).SubItems.Add("오늘공급중지 해제")
                    Case 7 : ListView4.Items.Item(i).SubItems.Add("일시정지 해제")
                    Case 8 : ListView4.Items.Item(i).SubItems.Add("공급중지")
                    Case 9 : ListView4.Items.Item(i).SubItems.Add("비상정지(부팅)")
                End Select

            Next i

            Me.ListView4.Visible = True
        Catch exp As Exception
            MsgBox(exp.ToString)
            exp.ToString()
        End Try

    End Sub

    Public Sub data_Read(ByVal cc As String)     '그래프저장읽기
        Dim astr As String, zz As String, target As String
        Dim ns As Integer, j As Integer, t As Integer, x As Integer

        zz = Format(Me.DateTimePicker2.Value, "MMdd")

        Try

            For j = 0 To 144
                For t = 0 To 5
                    gf_Buf(j).fAi(t) = 0
                    gf_Buf(j).flg = False
                Next t
            Next j

            If Me.Sav_ini3.Open() = True Then Me.Sav_ini3.Close()
            Me.Sav_ini3.FilePathName = SYS2 & cc & "\\" & zz
            If Me.Sav_ini3.Open() = True Then
                If Me.Sav_ini3.StringType.GetCount() > 1 Then
                    x = Me.Sav_ini3.StringType.GetCount()
                    For j = 0 To x - 1

                        astr = Me.Sav_ini3.StringType.Read(Convert.ToInt32(j))
                        astr = astr.Trim()
                        ns = geTim(Mid(astr, 1, 4))  '시,분
                        If ns > -1 Then
                            gf_Buf(ns).fAi(0) = Mid(astr, 5, 5) '온도
                            gf_Buf(ns).fAi(1) = Mid(astr, 10, 4) '일사
                            gf_Buf(ns).fAi(2) = Mid(astr, 14, 4) '습도
                            gf_Buf(ns).fAi(3) = Mid(astr, 18, 4) 'ph
                            gf_Buf(ns).fAi(4) = Mid(astr, 22, 4) 'ec
                            gf_Buf(0).fAi(5) = Mid(astr, 26, 5) '누적일사
                            gf_Buf(ns).fAi(6) = Mid(astr, 31, 6) '경보자료
                            gf_Buf(ns).fAi(7) = Mid(astr, 37, 4) '일출자료        [phg] 180125 수정
                            gf_Buf(ns).fAi(8) = Mid(astr, 41, 4) '일몰자료           [phg] 180125 수정
                            gf_Buf(ns).fAi(9) = Mid(astr, 45, 4) '증산량
                            gf_Buf(ns).fAi(10) = Mid(astr, 49, 4) '제어용 증산량    [phg] 180124 추가
                            gf_Buf(ns).fAi(11) = Mid(astr, 53, 4) '일누적 증산량    [phg] 180124 추가
                            gf_Buf(0).fAi(12) = Mid(astr, 53, 4) '일누적 증산량     [phg] 180125 추가
                            gf_Buf(0).fAi(13) = Mid(astr, 37, 4) '일출     [phg] 180125 추가
                            gf_Buf(0).fAi(14) = Mid(astr, 41, 4) '일몰     [phg] 180125 추가
                            gf_Buf(ns).flg = True      '정상data    


                        End If
                    Next j
                End If
            Else
                target = SYS2 & cc
                Directory.CreateDirectory(target)
            End If




            Me.Sav_ini3.Close()



        Catch exp As Exception
            exp.ToString()
        End Try
    End Sub






    Public Function geTim3(ByVal s As String)
        Dim i As Integer, ret As Integer = 0

        For i = 0 To 144        '6ea(10분)*24시간=144ea
            If s = tCode(i) Then Return (i) '즉시리턴
        Next i
        ret = -1 '잘못된data
        Return (ret)
    End Function

    Public Sub wat_Read(ByVal cc As String, ByVal k As String)     '데이터저장읽기
        Dim j As Integer, t As Integer, x As Integer, z As Integer
        Dim astr As String, target As String

        Dim str(60) As String

        For j = 0 To 60
            For t = 0 To 30
                da_Buf(j).fai(t) = 0
            Next t
        Next j

        Try

            If Me.Sav_ini3.Open() = True Then Me.Sav_ini3.Close()
            Me.Sav_ini3.FilePathName = DATAPATH & cc & "\\" & k

            If Me.Sav_ini3.Open() = True Then
                x = Me.Sav_ini3.StringType.GetCount()
                z = x
                If x >= 60 Then
                    x = 60
                    x_cnt = 60
                Else
                    x_cnt = x
                End If
                If x > 0 Then

                    For j = 0 To x - 1
                        astr = Me.Sav_ini3.StringType.Read(z - 1)

                        str = astr.Split(",")

                        If str.Count < 3 Then
                            astr = astr.Trim()
                            str = astr.Split("@")
                        End If


                        da_Buf(j).supplyType = str(0)        '공급방식
                        da_Buf(j).startTime = str(1)       ' 시작시간
                        da_Buf(j).StopTime = str(2)       ' 종료시간
                        da_Buf(j).supplyTime = Convert.ToInt32(str(3))          '물준시간
                        da_Buf(j).supplyAmount = Math.Round(Convert.ToDouble(str(4)), 1)         '누적수량
                        da_Buf(j).watherAmout(0) = Math.Round(Convert.ToDouble(str(5)), 1)          '유량1
                        da_Buf(j).watherAmout(1) = Math.Round(Convert.ToDouble(str(6)), 1)         '유량2
                        da_Buf(j).watherAmout(2) = Math.Round(Convert.ToDouble(str(7)), 1)          '유량3
                        da_Buf(j).watherAmout(3) = Math.Round(Convert.ToDouble(str(8)), 1)         '유량4
                        da_Buf(j).watherAmout(4) = Math.Round(Convert.ToDouble(str(9)), 1)          '유량5
                        da_Buf(j).watherAmout(5) = Math.Round(Convert.ToDouble(str(10)), 1)       '유량6
                        da_Buf(j).watherAmout(6) = Math.Round(Convert.ToDouble(str(11)), 1)       '유량7
                        da_Buf(j).watherAmout(7) = Math.Round(Convert.ToDouble(str(12)), 1)       '유량8
                        da_Buf(j).watherAmout(8) = Math.Round(Convert.ToDouble(str(13)), 1)      '유량9
                        da_Buf(j).watherAmout(9) = Math.Round(Convert.ToDouble(str(14)), 1)       '유량10
                        da_Buf(j).watherAmout(10) = Math.Round(Convert.ToDouble(str(15)), 1)      '유량11
                        da_Buf(j).watherAmout(11) = Math.Round(Convert.ToDouble(str(16)), 1)      '유량12
                        da_Buf(j).watherTime(0) = Convert.ToInt32(str(17))         '시간1
                        da_Buf(j).watherTime(1) = Convert.ToInt32(str(18))        '시간2
                        da_Buf(j).watherTime(2) = Convert.ToInt32(str(19))         '시간3
                        da_Buf(j).watherTime(3) = Convert.ToInt32(str(20))        '시간4
                        da_Buf(j).watherTime(4) = Convert.ToInt32(str(21))         '시간5
                        da_Buf(j).watherTime(5) = Convert.ToInt32(str(22))      '시간6
                        da_Buf(j).watherTime(6) = Convert.ToInt32(str(23))       '시간7
                        da_Buf(j).watherTime(7) = Convert.ToInt32(str(24))       '시간8
                        da_Buf(j).watherTime(8) = Convert.ToInt32(str(25))      '시간9
                        da_Buf(j).watherTime(9) = Convert.ToInt32(str(26))       '시간10
                        da_Buf(j).watherTime(10) = Convert.ToInt32(str(27))      '시간11
                        da_Buf(j).watherTime(11) = Convert.ToInt32(str(28))       '시간12
                        da_Buf(j).outWather = str(29)       '퇴수량

                        If str(30) = "" Then               '지역구분
                            da_Buf(j).areaType = "0"
                        Else
                            da_Buf(j).areaType = str(30)
                        End If
                        If str(31) = "" Then               '유량계유무
                            da_Buf(j).flowMeterCheck = "1"
                        Else
                            da_Buf(j).flowMeterCheck = str(31)
                        End If
                        If str(32) = "" Then            '공급방식/유량
                            da_Buf(j).selfControlCheck = "0"
                        Else
                            da_Buf(j).selfControlCheck = str(32)
                        End If

                        If str(33) = "" Then            '유량 /시간 체크
                            da_Buf(j).viewTypeCheck = "0"
                        Else
                            da_Buf(j).viewTypeCheck = str(33)
                        End If




                        '  da_Buf(j).etc = str(34) ' ec,ph,etc ....
                        z = z - 1
                    Next j
                End If
            Else
                target = DATAPATH & cc
                Directory.CreateDirectory(target)
            End If

            Me.Sav_ini3.Close()

        Catch exp As Exception
            Me.Sav_ini3.Close()
            'textTset4 = "5/물 불러오기 오류남."

            exp.ToString()
        End Try

    End Sub


    'Public Sub wat_Read(ByVal cc As String, ByVal k As String)     '데이터저장읽기
    '    Dim j As Integer, t As Integer, x As Integer, z As Integer
    '    Dim astr As String, target As String

    '    Dim str(60) As String

    '    For j = 0 To 60
    '        For t = 0 To 30
    '            da_Buf(j).fai(t) = 0
    '        Next t
    '    Next j

    '    Try

    '        If Me.Sav_ini3.Open() = True Then Me.Sav_ini3.Close()
    '        Me.Sav_ini3.FilePathName = DATAPATH & cc & "\\" & k

    '        If Me.Sav_ini3.Open() = True Then
    '            x = Me.Sav_ini3.GetCount
    '            z = x
    '            If x >= 60 Then
    '                x = 60
    '                x_cnt = 60
    '            Else
    '                x_cnt = x
    '            End If
    '            If x > 0 Then

    '                For j = 0 To x
    '                    astr = Me.Sav_ini3.ReadString(Convert.ToInt32(z - 1))

    '                    str = astr.Split(",")

    '                    da_Buf(j).fai(0) = Mid(astr, 1, 1) '    공급방식
    '                    da_Buf(j).fai(1) = Mid(astr, 2, 5) '    시작시간
    '                    da_Buf(j).fai(2) = Mid(astr, 8, 5) '    종료시간
    '                    da_Buf(j).fai(3) = Val(Mid(astr, 13, 3))  '물준시간
    '                    da_Buf(j).fai(4) = Val(Mid(astr, 16, 4)) '누적수량
    '                    da_Buf(j).fai(5) = Val(Mid(astr, 20, 3))  '1
    '                    da_Buf(j).fai(6) = Val(Mid(astr, 23, 3)) '2
    '                    da_Buf(j).fai(7) = Val(Mid(astr, 26, 3))  '3
    '                    da_Buf(j).fai(8) = Val(Mid(astr, 29, 3)) '4
    '                    da_Buf(j).fai(9) = Val(Mid(astr, 32, 3))  '5
    '                    da_Buf(j).fai(10) = Val(Mid(astr, 35, 3)) '6
    '                    da_Buf(j).fai(11) = Val(Mid(astr, 38, 3))  '7
    '                    da_Buf(j).fai(12) = Val(Mid(astr, 41, 3))  '8
    '                    da_Buf(j).fai(13) = Val(Mid(astr, 44, 3)) '9
    '                    da_Buf(j).fai(14) = Val(Mid(astr, 47, 3))  '10
    '                    da_Buf(j).fai(15) = Val(Mid(astr, 50, 3)) '11
    '                    da_Buf(j).fai(16) = Val(Mid(astr, 53, 3)) '12
    '                    da_Buf(j).fai(17) = Val(Mid(astr, 56, 4)) '12
    '                    da_Buf(x).fai(18) = Mid(astr, 60, 108)   '설정ec/ph/do
    '                    If Mid(astr, 168, 1) = "" Then
    '                        da_Buf(j).fai(19) = "0"
    '                    Else
    '                        da_Buf(j).fai(19) = Mid(astr, 168, 1)   '지역구분
    '                    End If
    '                    If Mid(astr, 169, 1) = "" Then
    '                        da_Buf(j).fai(20) = "1"
    '                    Else
    '                        da_Buf(j).fai(20) = Mid(astr, 169, 1)   '시간/유량 구분
    '                    End If
    '                    If Mid(astr, 170, 1) = "" Then
    '                        da_Buf(j).fai(21) = "0"
    '                    Else
    '                        da_Buf(j).fai(21) = Mid(astr, 170, 1)
    '                    End If


    '                    z = z - 1
    '                Next j
    '            End If
    '        Else
    '            target = DATAPATH & cc
    '            Directory.CreateDirectory(target)
    '        End If

    '        Me.Sav_ini3.Close()

    '    Catch exp As Exception

    '        exp.ToString()
    '    End Try

    'End Sub
    Public Sub wat_Read2(ByVal cc As String)     '1달 공급량데이터저장읽기
        Dim j As Integer, x As Integer, i As Integer
        Dim astr As String, target As String, a As String

        Try
            For j = 0 To 30
                da_Buf(j).fai(0) = 0
                da_Buf(j).fai(1) = 1
            Next j

            For i = 0 To 30
                a = Format(Val(i + 1), "00")
                If Me.Sav_ini3.Open() = True Then Me.Sav_ini3.Close()
                Me.Sav_ini3.FilePathName = DATAPATH2 & cc & "\\" & a

                If Me.Sav_ini3.Open() = True Then
                    x = Me.Sav_ini3.StringType.GetCount()
                    If x > 0 Then
                        astr = Me.Sav_ini3.StringType.Read(Convert.ToInt32(0))
                        da_Buf(i).fai(0) = Mid(astr, 1, 5) '
                        da_Buf(i).fai(1) = Mid(astr, 6, 1) '  [phg] 180125 수정 
                    End If
                Else
                    target = DATAPATH2 & cc
                    Directory.CreateDirectory(target)
                End If

                Me.Sav_ini3.Close()
            Next i

            Me.Sav_ini3.Close()

        Catch exp As Exception
            exp.ToString()
        End Try

    End Sub


    Public Sub setting_Read(ByVal cc As String, ByVal k As String)     '데이터저장읽기
        Dim j As Integer, x As Integer, z As Integer
        Dim astr As String, target As String

        Dim str(100) As String
        Dim str2(3) As String
        Dim str3(6) As String
        Dim str4(3) As String



        Try

            If Me.Sav_ini3.Open() = True Then Me.Sav_ini3.Close()
            Me.Sav_ini3.FilePathName = SYS5 & cc & "\\" & k

            If Me.Sav_ini3.Open() = True Then

                x = Me.Sav_ini3.StringType.GetCount()
                z = x
                If x >= 100 Then
                    x = 100
                    x_cnt = 100
                Else
                    x_cnt = x
                End If
                If x > 0 Then

                    For j = 0 To x - 1
                        astr = Me.Sav_ini3.StringType.Read(Convert.ToInt32(z - 1))
                        astr = astr.Trim()
                        str = astr.Split(",")




                        setting_Buf(j).datetime = str(0)        '공급방식
                        setting_Buf(j).controlMod = str(1)        '
                        setting_Buf(j).supplyType = str(2)        '공급방식

                        For i = 0 To 11
                            setting_Buf(j).supplyData(i) = str(3 + i)

                            str2 = str(3 + i).Split("/")
                            setting_Buf(j).ec(i) = str2(0)
                            setting_Buf(j).ph(i) = str2(1)
                            setting_Buf(j).amount(i) = str2(2)

                        Next


                        setting_Buf(j).areaCount = str(15)        '공급할구역체크수


                        str3 = str(16).Split("@")                '경보사용
                        For i = 0 To 5
                            setting_Buf(j).errorData(i) = str3(i)
                        Next

                        str4 = str(17).Split("@")                 '그룹제어사용유무 및 그룹수
                        For i = 0 To 2
                            setting_Buf(j).gropData(i) = str4(i)
                        Next










                        '  da_Buf(j).etc = str(34) ' ec,ph,etc ....
                        z = z - 1
                    Next j
                End If
            Else

                target = SYS5 & cc
                Directory.CreateDirectory(target)
            End If

            Me.Sav_ini3.Close()

        Catch exp As Exception
            Me.Sav_ini3.Close()


            exp.ToString()
        End Try

    End Sub















#Region "테스트용"

    Public Sub ST4_dsp0_Test() '센서조회그래프 디스플레이
        Dim i As Integer, gwCnt As Integer
        Dim y1 As Double, y2 As Double, x As Integer
        '토양온도
        Try

            Me.SmartDraw3.Visible = False

            Me.SmartDraw3.Erase()
            Me.SmartDraw3.SetFont(18, Color.Yellow)
            ' Me.SmartDraw3.TextOut(220, 340, "누적일사=" & Format(Val(gf_Buf(0).fAi(5)), "#0.00" & "mj"))            '누적일사
            ' Me.SmartDraw3.TextOut(120, 340, "일출=" & Format(Val(gf_Buf(0).fAi(7)), "#0:00"))            '일출
            ' Me.SmartDraw3.TextOut(370, 340, "일몰=" & Format(Val(gf_Buf(0).fAi(8)), "#0:00"))            '일출

            Me.label_sunRize.Text = Format(Val(gf_Buf(0).fAi(13)), "#0:00")
            Me.label_sunSet.Text = Format(Val(gf_Buf(0).fAi(14)), "#0:00")
            Me.label_Solar.Text = Format(Val(gf_Buf(0).fAi(5)), "#0.0")
            '  Me.label_ET.Text = Format(Val(gf_Buf(0).fAi(12)), "#0")




            If cb_Medium_Temp.Checked = True Then '온도
                x = 0
                gwCnt = 4
                Me.SmartDraw3.SetPenStyle(Color.FromArgb(244, 87, 18), 1)

                For i = 1 To 144
                    If (Val(gf_Buf(i - 1).fAi(0))) >= -10 And (Val(gf_Buf(i).fAi(0))) >= -10 Then
                        If gf_Buf(i).flg And gf_Buf(i - 1).flg Then
                            y1 = 313 - (Val(gf_Buf(i - 1).fAi(0)) * 5)
                            y2 = 313 - (Val(gf_Buf(i).fAi(0)) * 5)
                            Me.SmartDraw3.Line(50 + x, y1, 54 + x, y2)
                        End If
                    End If


                    x = x + gwCnt
                Next i
            End If
            If cb_Solar.Checked = True Then '일사
                '일사량
                x = 0
                gwCnt = 4
                Me.SmartDraw3.SetPenStyle(Color.FromArgb(189, 196, 0), 1)

                For i = 1 To 144
                    If gf_Buf(i).flg And gf_Buf(i - 1).flg Then
                        y1 = 363 - (Val(gf_Buf(i - 1).fAi(1)) * 5) / 25
                        y2 = 363 - (Val(gf_Buf(i).fAi(1)) * 5) / 25
                        Me.SmartDraw3.Line(50 + x, y1, 54 + x, y2)

                    End If
                    x = x + gwCnt
                Next i
            End If
            If cb_Medium_Wather.Checked = True Then '습도
                x = 0
                gwCnt = 4
                Me.SmartDraw3.SetPenStyle(Color.FromArgb(6, 175, 149), 1)

                For i = 1 To 144

                    If (Val(gf_Buf(i - 1).fAi(2) - 30)) >= 0 And (Val(gf_Buf(i).fAi(2) - 30)) >= 0 Then
                        If gf_Buf(i).flg And gf_Buf(i - 1).flg Then
                            y1 = 363 - (Val(gf_Buf(i - 1).fAi(2) - 30) * 5)
                            y2 = 363 - (Val(gf_Buf(i).fAi(2) - 30) * 5)

                            Me.SmartDraw3.Line(50 + x, y1, 54 + x, y2)

                        End If
                    End If

                    x = x + gwCnt
                Next i
            End If
            If cb_pH.Checked = True Then  'ph
                x = 0
                gwCnt = 4
                Me.SmartDraw3.SetPenStyle(Color.FromArgb(196, 195, 195), 1)

                For i = 1 To 144
                    If Val(gf_Buf(i).fAi(3)) > 3 And Val(gf_Buf(i - 1).fAi(3)) > 3 Then
                        If gf_Buf(i).flg And gf_Buf(i - 1).flg Then
                            y1 = 363 - (Val(gf_Buf(i - 1).fAi(3) - 3) * 50)
                            y2 = 363 - (Val(gf_Buf(i).fAi(3) - 3) * 50)
                            Me.SmartDraw3.Line(50 + x, y1, 54 + x, y2)
                        End If
                    End If
                    x = x + gwCnt
                Next i
            End If

            If cb_EC.Checked = True Then 'ec
                x = 0
                gwCnt = 4
                Me.SmartDraw3.SetPenStyle(Color.FromArgb(126, 196, 17), 1)

                For i = 1 To 144
                    If gf_Buf(i).flg And gf_Buf(i - 1).flg Then
                        y1 = 363 - (Val(gf_Buf(i - 1).fAi(4)) * 50)
                        y2 = 363 - (Val(gf_Buf(i).fAi(4)) * 50)
                        Me.SmartDraw3.Line(50 + x, y1, 54 + x, y2)
                    End If
                    x = x + gwCnt
                Next i
            End If



            'If cb_ET.Checked = True Then            ' 증산량
            '    x = 0
            '    gwCnt = 4
            '    Me.SmartDraw3.SetPenStyle(Color.FromArgb(254, 81, 215), 1)

            '    For i = 1 To 144
            '        If gf_Buf(i).flg And gf_Buf(i - 1).flg Then
            '            y1 = 363 - (Val(gf_Buf(i - 1).fAi(11)) * 5) / 50
            '            y2 = 363 - (Val(gf_Buf(i).fAi(11)) * 5) / 50
            '            Me.SmartDraw3.Line(50 + x, y1, 54 + x, y2)
            '        End If
            '        x = x + gwCnt
            '    Next i
            'End If

            If cb_sunRize.Checked = True Then
                Me.SmartDraw3.SetPenStyle(Color.Red, 1)         '일출
                For i = 1 To 144
                    If gf_Buf(i).flg And gf_Buf(i - 1).flg Then
                        y1 = 50 + ((Val(gf_Buf(i).fAi(7)) / 100) * 24)
                        Me.SmartDraw3.Line(y1, 5, y1, 363)
                    End If
                Next i
            End If
            If cb_sunSet.Checked = True Then
                Me.SmartDraw3.SetPenStyle(Color.FromArgb(66, 191, 237), 1)         '일몰
                For i = 1 To 144
                    If gf_Buf(i).flg And gf_Buf(i - 1).flg Then
                        y1 = 50 + ((Val(gf_Buf(i).fAi(8)) / 100) * 24)
                        Me.SmartDraw3.Line(y1, 5, y1, 363)
                    End If
                Next i
            End If
            Me.SmartDraw3.Visible = True
        Catch exp As Exception
            exp.ToString()
        End Try
    End Sub





    Public Sub st44_dsp1_Test()

        Dim k As Integer, k1 As Integer, k2 As Integer
        Dim gu As String, ga As String = ""
        Dim autoCheck As String = ""
        Me.ListView3.Items.Clear()

        label_SupplyCount.Text = ""
        label_SupplyTime.Text = ""
        label_SupplyAmout.Text = ""
        label_SupplyArea1.Text = ""
        label_SupplyArea2.Text = ""
        label_SupplyArea3.Text = ""
        label_SupplyArea4.Text = ""
        label_SupplyArea5.Text = ""
        label_SupplyArea6.Text = ""
        label_SupplyArea7.Text = ""
        label_SupplyArea8.Text = ""
        label_SupplyArea9.Text = ""
        label_SupplyArea10.Text = ""
        label_SupplyArea11.Text = ""
        label_SupplyArea12.Text = ""

        ' clr_dsp()
        Try
            gu = ""

            k2 = x_cnt

            If x_cnt < 1 Then
                Return
            End If
            st44_dsp12_Test()
            '  Me.ListView3.Visible = False
            For k = 0 To (x_cnt - 1)
                'i = i + 1

                ' MsgBox(k & "/" & x_cnt)

                Dim item As ListViewItem = New ListViewItem

                item.Text = (k + 1).ToString

                ListView3.Items.Insert(k, item)

                If k Mod 2 = 0 Then

                    ListView3.Items(k).BackColor = Color.FromArgb(192, 224, 255)
                    'ListView3.Items(k).BackColor = Color.FromArgb(192, 194, 189)
                Else
                    ListView3.Items(k).BackColor = Color.FromArgb(192, 255, 192)
                    '     ListView3.Items(k).BackColor = Color.FromArgb(156, 153, 148)
                End If

                ListView3.Items(k).ForeColor = Color.Blue

                Select Case Val(da_Buf(k).areaType)
                    Case 0 : gu = "1그룹"
                    Case 1 : gu = "1그룹"
                    Case 2 : gu = "2그룹"
                    Case 3 : gu = "1,2그룹"
                    Case 4 : gu = "AB"
                    Case 5 : gu = "BC"

                End Select

                Select Case Val(da_Buf(k).selfControlCheck)
                    Case 0 : autoCheck = "A"
                    Case 1 : autoCheck = "M"
                    Case 2 : autoCheck = ""
                End Select


                If Val(da_Buf(k).selfControlCheck) <> 2 Then
                    ' Me.ListView3.Items.Item(k).SubItems.Add(da_Buf(k).supplyType)
                    Select Case Val(da_Buf(k).supplyType)
                        Case 0 : Me.ListView3.Items.Item(k).SubItems.Add("복합/" & autoCheck)
                        Case 1 : Me.ListView3.Items.Item(k).SubItems.Add("시간/" & autoCheck)
                        Case 2 : Me.ListView3.Items.Item(k).SubItems.Add("수동")
                        Case 3 : Me.ListView3.Items.Item(k).SubItems.Add("엽면")
                    End Select
                Else
                    Me.ListView3.Items.Item(k).SubItems.Add("외부버튼")
                End If


                Me.ListView3.Items.Item(k).SubItems.Add(gu)




                Me.ListView3.Items.Item(k).SubItems.Add(da_Buf(k).startTime.ToString)
                Me.ListView3.Items.Item(k).SubItems.Add(da_Buf(k).StopTime.ToString)



                Me.ListView3.Items.Item(k).SubItems.Add(da_Buf(k).supplyTime & "분")

                'If da_Buf(k).fai(20) = "0" Then
                Me.ListView3.Items.Item(k).SubItems.Add(da_Buf(k).supplyAmount & "0ℓ")
                '  Else
                ' Me.ListView3.Items.Item(k).SubItems.Add("--")
                'End If


                For k1 = 0 To 11
                    If da_Buf(k).viewTypeCheck = "0" Then
                        Me.ListView3.Items.Item(k).SubItems.Add(da_Buf(k).watherAmout(k1) & "0ℓ")
                    Else
                        If da_Buf(k).flowMeterCheck = "0" Then
                            Me.ListView3.Items.Item(k).SubItems.Add(da_Buf(k).watherAmout(k1) & "0ℓ")
                        Else
                            Me.ListView3.Items.Item(k).SubItems.Add(da_Buf(k).watherTime(k1) & "초")
                        End If
                    End If

                Next k1

            Next k




            ' Me.listView1.Items.Item(20).SubItems(1).Text = "퇴수"
            ' Me.listView1.Items.Item(20).SubItems(3).Text = "총관수"
            Me.ListView3.EndUpdate()
            ' Me.ListView3.Visible = True
        Catch exp As Exception
            MsgBox(da_Buf(2).startTime.ToString)
            exp.ToString()
        End Try
        Exit Sub
    End Sub











    Public Sub st44_dsp12_Test()
        Dim i As Integer, w(16) As Single
        Dim k As Integer
        Dim value As Integer
        Dim value2 As String


        'Dim listViewItemCount As Integer = 0
        ''
        'Dim lastItem As ListViewItem = New ListViewItem

        '' lastItem.Text = "Total" '(listViewItemCount + 1).ToString

        ' Me.ListView3.Items.Insert(listViewItemCount, lastItem)
        'ListView3.Items(listViewItemCount).BackColor = Color.FromArgb(255, 255, 192)
        'ListView3.Items(listViewItemCount).ForeColor = Color.Red







        Try

            '   Me.ListView3.Visible = False
            'Me.S4LB_1.Text = "0" & " ton"
            If x_cnt > 0 Then
                'Me.listView1.Items.Item(20).SubItems(2).Text = Val(da_Buf(x_cnt - 1).fai(17).ToString) / 100 & " t"


                For i = 0 To (x_cnt - 1)
                    w(0) = w(0) + Val(da_Buf(i).supplyTime)
                    w(1) = w(1) + Val(da_Buf(i).supplyAmount)
                Next i


                If da_Buf(x_cnt - 1).viewTypeCheck = "0" Then
                    For k = 0 To 11
                        For i = 0 To (x_cnt - 1)
                            w(2 + k) = w(2 + k) + Val(da_Buf(i).watherAmout(k))
                        Next
                    Next
                    value = 100
                    value2 = "t"
                Else
                    For k = 0 To 11
                        For i = 0 To (x_cnt - 1)
                            w(2 + k) = w(2 + k) + Val(da_Buf(i).watherTime(k))
                        Next
                    Next
                    value = 60
                    value2 = "분"
                End If



                label_SupplyCount.Text = x_cnt & " 회"
                label_SupplyTime.Text = w(0).ToString & "분"




                If da_Buf(0).fai(20) = "0" Then

                Else

                End If

                label_SupplyAmout.Text = Math.Round((w(1) / 100), 0).ToString & "t"
                label_SupplyArea1.Text = Math.Round((w(2) / value), 0).ToString & value2
                label_SupplyArea2.Text = Math.Round((w(3) / value), 0).ToString & value2
                label_SupplyArea3.Text = Math.Round((w(4) / value), 0).ToString & value2
                label_SupplyArea4.Text = Math.Round((w(5) / value), 0).ToString & value2
                label_SupplyArea5.Text = Math.Round((w(6) / value), 0).ToString & value2
                label_SupplyArea6.Text = Math.Round((w(7) / value), 0).ToString & value2
                label_SupplyArea7.Text = Math.Round((w(8) / value), 0).ToString & value2
                label_SupplyArea8.Text = Math.Round((w(9) / value), 0).ToString & value2
                label_SupplyArea9.Text = Math.Round((w(10) / value), 0).ToString & value2
                label_SupplyArea10.Text = Math.Round((w(11) / value), 0).ToString & value2
                label_SupplyArea11.Text = Math.Round((w(12) / value), 0).ToString & value2
                label_SupplyArea12.Text = Math.Round((w(13) / value), 0).ToString & value2



                'ListView3.Items(listViewItemCount).SubItems.Add("공급횟수")
                'ListView3.Items(listViewItemCount).SubItems.Add(x_cnt & " 회")
                'ListView3.Items(listViewItemCount).SubItems.Add("총관수")
                'ListView3.Items(listViewItemCount).SubItems.Add(w(3).ToString & "분")




                '    For a As Integer = 4 To 16
                '        ListView3.Items(listViewItemCount).SubItems.Add((w(a) / 100).ToString & "t")
                '        'ListView3.Columns(listViewItemCount).Width = 100
                '    Next
                'Else
                '    For a As Integer = 4 To 16
                '        ListView3.Items(listViewItemCount).SubItems.Add(Format((w(a) / 60), "#0") & "분")
                '    Next
                'End If




                'ListView3.Items(listViewItemCount).SubItems.Add((w(4) / 100).ToString & "t")

                'ListView3.Items(listViewItemCount).SubItems.Add((w(5) / 100).ToString & "t")
                'ListView3.Items(listViewItemCount).SubItems.Add((w(6) / 100).ToString & "t")
                'ListView3.Items(listViewItemCount).SubItems.Add((w(7) / 100).ToString & "t")
                'ListView3.Items(listViewItemCount).SubItems.Add((w(8) / 100).ToString & "t")
                'ListView3.Items(listViewItemCount).SubItems.Add((w(9) / 100).ToString & "t")
                'ListView3.Items(listViewItemCount).SubItems.Add((w(10) / 100).ToString & "t")
                'ListView3.Items(listViewItemCount).SubItems.Add((w(11) / 100).ToString & "t")
                'ListView3.Items(listViewItemCount).SubItems.Add((w(12) / 100).ToString & "t")
                'ListView3.Items(listViewItemCount).SubItems.Add((w(13) / 100).ToString & "t")
                'ListView3.Items(listViewItemCount).SubItems.Add((w(14) / 100).ToString & "t")
                'ListView3.Items(listViewItemCount).SubItems.Add((w(15) / 100).ToString & "t")
                'ListView3.Items(listViewItemCount).SubItems.Add((w(16) / 100).ToString & "t")


            End If
            'Me.ListView3.Visible = True
        Catch exp As Exception
            exp.ToString()
        End Try

    End Sub

#End Region



    Public Sub setting_view()
        Dim i As Integer
        Dim k As Integer, k1 As Integer, k2 As Integer
        Dim gu As String, ga As String = ""
        Dim autoCheck As String = ""
        Me.ListView1.Items.Clear()



        ' clr_dsp()
        Try
            gu = ""

            k2 = x_cnt

            If x_cnt < 1 Then
                Return
            End If

            '  Me.ListView3.Visible = False
            For k = 0 To (x_cnt - 1)
                'i = i + 1

                ' MsgBox(k & "/" & x_cnt)

                Dim item As ListViewItem = New ListViewItem

                item.Text = (k + 1).ToString

                ListView1.Items.Insert(k, item)

                If k Mod 2 = 0 Then

                    ListView1.Items(k).BackColor = Color.FromArgb(192, 224, 255)
                    'ListView3.Items(k).BackColor = Color.FromArgb(192, 194, 189)
                Else
                    ListView1.Items(k).BackColor = Color.FromArgb(192, 255, 192)
                    '     ListView3.Items(k).BackColor = Color.FromArgb(156, 153, 148)
                End If

                ListView1.Items(k).ForeColor = Color.Blue


                Me.ListView1.Items.Item(k).SubItems.Add(setting_Buf(k).datetime)

                If setting_Buf(k).controlMod = "0" Then
                    Me.ListView1.Items.Item(k).SubItems.Add("복합")
                ElseIf setting_Buf(k).controlMod = 1 Then
                    Me.ListView1.Items.Item(k).SubItems.Add("시간")
                Else
                    Me.ListView1.Items.Item(k).SubItems.Add("수동")
                End If

                If setting_Buf(k).supplyType = "0" Then
                    Me.ListView1.Items.Item(k).SubItems.Add("유량")
                Else
                    Me.ListView1.Items.Item(k).SubItems.Add("시간")
                End If

                For i = 0 To 11
                    Me.ListView1.Items.Item(k).SubItems.Add(setting_Buf(k).supplyData(i))
                Next

                If setting_Buf(k).controlMod = "0" Then
                    Me.ListView1.Items.Item(k).SubItems.Add(setting_Buf(k).areaCount)
                Else
                    Me.ListView1.Items.Item(k).SubItems.Add(setting_Buf(k).areaCount)
                End If

                For i = 0 To 5
                    If setting_Buf(k).errorData(i) = "1" Then
                        Me.ListView1.Items.Item(k).SubItems.Add("X")
                    Else
                        Me.ListView1.Items.Item(k).SubItems.Add("O")
                    End If

                Next

                If Convert.ToBoolean(setting_Buf(k).gropData(0)) = False Then
                    Me.ListView1.Items.Item(k).SubItems.Add("X" + "/" + setting_Buf(k).gropData(1) + "/" + setting_Buf(k).gropData(2))
                Else
                    Me.ListView1.Items.Item(k).SubItems.Add("O" + "/" + setting_Buf(k).gropData(1) + "/" + setting_Buf(k).gropData(2))
                End If





            Next k




            ' Me.listView1.Items.Item(20).SubItems(1).Text = "퇴수"
            ' Me.listView1.Items.Item(20).SubItems(3).Text = "총관수"
            Me.ListView1.EndUpdate()
            ' Me.ListView3.Visible = True
        Catch exp As Exception
            MsgBox(da_Buf(2).startTime.ToString)
            exp.ToString()
        End Try
        Exit Sub
    End Sub






    Private Sub btn_SupplyData_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_SupplyData.Click, btn_SupplyData3.Click, btn_SupplyData4.Click, btn_SupplyData5.Click

        PageMove(PageView.SupplyDataView)
        Dim cc As String = Format(Me.DateTimePicker3.Value, "yyMM")
        day_st = Format(Me.DateTimePicker3.Value, "MMdd")

        wat_Read(cc, day_st)
        st44_dsp1_Test()

    End Sub

    Private Sub btn_sensorGraph2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_sensorGraph2.Click, btn_sensorGraph3.Click, btn_sensorGraph4.Click, btn_sensorGraph5.Click
        PageMove(PageView.SensorGrapfView)


        Dim cc As String = Format(Me.DateTimePicker2.Value, "yyMM")
        day_st = Format(Me.DateTimePicker2.Value, "MMdd")
        data_Read(cc)
        ST4_dsp0_Test()
    End Sub

    Private Sub btn_SupplyGraph_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_SupplyGraph.Click, btn_SupplyGraph2.Click, btn_SupplyGraph4.Click, btn_SupplyGraph5.Click
        'SupplyGraph_Display()
        PageMove(PageView.SupplyGrapfView)



        Dim cc As String = Format(Me.DateTimePicker4.Value, "yyMM")
        day_st = Format(Me.DateTimePicker4.Value, "MMdd")

        wat_Read2(cc)
        ST4_dsp3()
    End Sub

    Sub SupplyGraph_Display()
        Sml_1.SendToBack()
        Sml_2.SendToBack()
        Sml_3.SendToBack()
        Sml_4.SendToBack()
        Sml_5.SendToBack()
        Sml_6.SendToBack()
        Sml_7.SendToBack()
        Sml_8.SendToBack()
        Sml_9.SendToBack()
        Sml_10.SendToBack()
        Sml_11.SendToBack()
        Sml_12.SendToBack()
        Sml_13.SendToBack()
        Sml_14.SendToBack()
        Sml_15.SendToBack()
        Sml_16.SendToBack()
        Sml_17.SendToBack()
        Sml_18.SendToBack()
        Sml_19.SendToBack()
        Sml_20.SendToBack()
        Sml_21.SendToBack()
        Sml_22.SendToBack()
        Sml_23.SendToBack()
        Sml_24.SendToBack()
        Sml_25.SendToBack()
        Sml_26.SendToBack()
        Sml_27.SendToBack()
        Sml_28.SendToBack()
        Sml_29.SendToBack()
        Sml_30.SendToBack()
        Sml_31.SendToBack()
        SBar_1.SendToBack()
        SBar_2.SendToBack()
        SBar_3.SendToBack()
        SBar_4.SendToBack()
        SBar_5.SendToBack()
        SBar_6.SendToBack()
        SBar_7.SendToBack()
        SBar_8.SendToBack()
        SBar_9.SendToBack()
        SBar_10.SendToBack()
        SBar_11.SendToBack()
        SBar_12.SendToBack()
        SBar_13.SendToBack()
        SBar_14.SendToBack()
        SBar_15.SendToBack()
        SBar_16.SendToBack()
        SBar_17.SendToBack()
        SBar_18.SendToBack()
        SBar_19.SendToBack()
        SBar_20.SendToBack()
        SBar_21.SendToBack()
        SBar_22.SendToBack()
        SBar_23.SendToBack()
        SBar_24.SendToBack()
        SBar_25.SendToBack()
        SBar_26.SendToBack()
        SBar_27.SendToBack()
        SBar_28.SendToBack()
        SBar_29.SendToBack()
        SBar_30.SendToBack()
        SBar_31.SendToBack()

    End Sub

    Private Sub btn_WarrningData_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_WarrningData.Click, btn_WarrningData2.Click, btn_WarrningData3.Click, btn_WarrningData5.Click
        PageMove(PageView.WarrningDataView)



        Dim cc As String = Format(Me.DateTimePicker5.Value, "yyMMdd")
        day_st = Format(Me.DateTimePicker5.Value, "MMdd")

        arm_Read(Me, cc)
        ST4_dsp4()



    End Sub

    Private Sub btn_left1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_left1.Click, btn_left2.Click, btn_left4.Click, btn_left5.Click
        Dim cc As String
        Dim DT As Date
        Select Case DSP_CH
            Case PageView.SensorGrapfView
                DT = Me.DateTimePicker2.Value
                Me.DateTimePicker2.Value = DT.AddDays(-1)
                cc = Format(Me.DateTimePicker2.Value, "yyMM")
                day_st = Format(Me.DateTimePicker2.Value, "MMdd")

                data_Read(cc)
                ST4_dsp0_Test()
            Case PageView.SupplyDataView
                DT = Me.DateTimePicker3.Value
                Me.DateTimePicker3.Value = DT.AddDays(-1)
                cc = Format(Me.DateTimePicker3.Value, "yyMM")
                day_st = Format(Me.DateTimePicker3.Value, "MMdd")

                wat_Read(cc, day_st)
                st44_dsp1_Test()
            Case PageView.SupplyGrapfView

            Case PageView.WarrningDataView
                DT = Me.DateTimePicker5.Value
                Me.DateTimePicker5.Value = DT.AddDays(-1)
                cc = Format(Me.DateTimePicker5.Value, "yyMMdd")
                day_st = Format(Me.DateTimePicker5.Value, "MMdd")
                arm_Read(Me, cc)
                ST4_dsp4()
            Case PageView.SettingDataView
                DT = Me.DateTimePicker6.Value
                Me.DateTimePicker6.Value = DT.AddDays(-1)
                cc = Format(Me.DateTimePicker6.Value, "yyMM")
                day_st = Format(Me.DateTimePicker6.Value, "MMdd")

                setting_Read(cc, day_st)
                setting_view()

        End Select

    End Sub

    Private Sub btn_right_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_right1.Click, btn_right2.Click, btn_right4.Click, btn_right5.Click
        Dim cc As String
        Dim DT As Date



        Select Case DSP_CH
            Case PageView.SensorGrapfView
                DT = Me.DateTimePicker2.Value
                Me.DateTimePicker2.Value = DT.AddDays(1)
                cc = Format(Me.DateTimePicker2.Value, "yyMM")
                day_st = Format(Me.DateTimePicker2.Value, "MMdd")


                data_Read(cc)
                ST4_dsp0_Test()
            Case PageView.SupplyDataView
                DT = Me.DateTimePicker3.Value
                Me.DateTimePicker3.Value = DT.AddDays(1)
                cc = Format(Me.DateTimePicker3.Value, "yyMM")
                day_st = Format(Me.DateTimePicker3.Value, "MMdd")

                wat_Read(cc, day_st)
                st44_dsp1_Test()
            Case PageView.WarrningDataView
                DT = Me.DateTimePicker5.Value
                Me.DateTimePicker5.Value = DT.AddDays(1)
                cc = Format(Me.DateTimePicker5.Value, "yyMMdd")
                day_st = Format(Me.DateTimePicker5.Value, "MMdd")
                arm_Read(Me, cc)
                ST4_dsp4()
            Case PageView.SettingDataView
                DT = Me.DateTimePicker6.Value
                Me.DateTimePicker6.Value = DT.AddDays(1)
                cc = Format(Me.DateTimePicker6.Value, "yyMM")
                day_st = Format(Me.DateTimePicker6.Value, "MMdd")

                setting_Read(cc, day_st)
                setting_view()
        End Select
    End Sub

    Private Sub btn_refresh1_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_refresh1.Click, btn_refresh2.Click, btn_refresh3.Click, btn_refresh4.Click, btn_refresh5.Click
        Dim cc As String
        Dim DT As Date

        Select Case DSP_CH
            Case PageView.SensorGrapfView
                DT = Me.DateTimePicker2.Value
                cc = Format(Me.DateTimePicker2.Value, "yyMM")
                day_st = Format(Me.DateTimePicker2.Value, "MMdd")

                data_Read(cc)
                ST4_dsp0_Test()
            Case PageView.SupplyDataView
                DT = Me.DateTimePicker3.Value
                cc = Format(Me.DateTimePicker3.Value, "yyMM")
                day_st = Format(Me.DateTimePicker3.Value, "MMdd")

                wat_Read(cc, day_st)
                st44_dsp1_Test()
            Case PageView.SupplyGrapfView
                DT = Me.DateTimePicker4.Value
                cc = Format(Me.DateTimePicker4.Value, "yyMM")
                day_st = Format(Me.DateTimePicker4.Value, "MMdd")
                wat_Read2(cc)

                ST4_dsp3()
            Case PageView.WarrningDataView
                DT = Me.DateTimePicker5.Value
                cc = Format(Me.DateTimePicker5.Value, "yyMMdd")
                day_st = Format(Me.DateTimePicker5.Value, "MMdd")
                arm_Read(Me, cc)
                ST4_dsp4()


            Case PageView.SettingDataView
                DT = Me.DateTimePicker6.Value
                cc = Format(Me.DateTimePicker6.Value, "yyMM")
                day_st = Format(Me.DateTimePicker6.Value, "MMdd")

                setting_Read(cc, day_st)
                setting_view()
        End Select
    End Sub


    Private Sub btn_main1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_main1.Click, btn_main2.Click, btn_main3.Click, btn_main4.Click, btn_main5.Click
        PageMove(PageView.SensorGrapfView)
        PageMove(PageView.MainDrive)
    End Sub

    Private Sub cb_Medium_Temp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cb_Medium_Temp.Click, cb_Medium_Wather.Click, cb_Solar.Click, cb_EC.Click, cb_pH.Click, cb_sunRize.Click, cb_sunSet.Click
        ST4_dsp0_Test()
    End Sub


    Public Sub New()

        ' 이 호출은 Windows Form 디자이너에 필요합니다.
        InitializeComponent()

        ' InitializeComponent() 호출 뒤에 초기화 코드를 추가하십시오.

    End Sub

    Private Sub btn_left3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_left3.Click
        Dim cc As String
        Dim DT As Date
        DT = Me.DateTimePicker4.Value
        Me.DateTimePicker4.Value = DT.AddMonths(-1)
        cc = Format(Me.DateTimePicker4.Value, "yyMM")
        day_st = Format(Me.DateTimePicker4.Value, "MMdd")
        wat_Read2(cc)
        ST4_dsp3()
    End Sub

    Private Sub btn_right3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_right3.Click
        Dim cc As String
        Dim DT As Date
        DT = Me.DateTimePicker4.Value
        Me.DateTimePicker4.Value = DT.AddMonths(1)
        cc = Format(Me.DateTimePicker4.Value, "yyMM")
        day_st = Format(Me.DateTimePicker4.Value, "MMdd")
        wat_Read2(cc)
        ST4_dsp3()
    End Sub





    Private Sub btn_setting_DoubleClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_setting.DoubleClick
        PageMove(PageView.SettingDataView)

        Dim cc As String = Format(Me.DateTimePicker6.Value, "yyMM")

        day_st = Format(Me.DateTimePicker6.Value, "MMdd")

        setting_Read(cc, day_st)

        setting_view()
    End Sub
End Class