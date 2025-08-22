Module smt_draw
    Private m_iChartDataSource As Integer
    Private m_rdVal As New Random()
    '-----------------------------계기
    Private m_degree As Double = -135
    Private m_degree2 As Double = -135

    Private m_settingDegree As Double = -135
    Private m_settingDegree2 As Double = -135


    Private gageSW As Integer = 0
    ' 회전 이미지
    Private imgRotate As Bitmap
    Private imgRotat2 As Bitmap

    ' 배경 이미지
    Private imgBackResult As Bitmap
    Private imgBackResult2 As Bitmap
    Private imgTest As Bitmap



    Private rendomNumber As Integer

    Dim oldPhValue As String = ""
    Dim oldeCVahue As String = ""
    Dim oldECSettingVahue As String = ""
    Dim oldPhSettingVahue As String = ""


    Public Sub smart_draw(ByVal FRM As Main) '그래프 디스플레이

        'Dim chartRefreshType As SmartX.SmartDraw.CHARTREFRESH = SmartX.SmartDraw.CHARTREFRESH.LEFTSCROLL
        'Dim chartchPenStyle() As SmartX.SmartDraw. '.CHARTPENSTYLE
        'Dim iDataChNum As Integer = 1
        'Dim iOffsetXOrg As Integer = 0
        'Dim iPenwidth As Integer

        'Try

        '    'Chart의 가로 그리드 그리기
        '    Dim j As Integer = 1
        '    Dim i As Integer = 1


        '    'Chart의 세로 그리드 그리기

        '    iPenwidth = 1

        '    m_iChartDataSource = 3
        '    iDataChNum = 4
        '    chartchPenStyle = New SmartX.SmartDraw.CHARTPENSTYLE(3) {}
        '    chartchPenStyle(0).m_chColor = Color.White
        '    chartchPenStyle(0).m_iPenWidth = iPenwidth

        '    chartchPenStyle(1).m_chColor = Color.White
        '    chartchPenStyle(1).m_iPenWidth = iPenwidth

        '    chartchPenStyle(2).m_chColor = Color.Red
        '    chartchPenStyle(2).m_iPenWidth = iPenwidth

        '    chartchPenStyle(3).m_chColor = Color.GreenYellow
        '    chartchPenStyle(3).m_iPenWidth = iPenwidth

        '    chartRefreshType = SmartX.SmartDraw.CHARTREFRESH.LEFTSCROLL
        '    iOffsetXOrg = 20



        ' 채널(계열에) 따른 선의 색상및 두께를 지정합니다. 

        'Catch exp As Exception
        '    exp.ToString()
        'End Try

    End Sub

    Public Sub data_mov(ByVal FRM As Main) '10분마다 자료 이동
        Dim ns As Integer

        Try
            ns = geTim(hor2)  '시,분

            If ns > -1 Then
                gf_Buf(ns).fAi(0) = ts(0) '온도
                gf_Buf(ns).fAi(1) = ts(1)  '일사
                gf_Buf(ns).fAi(2) = ts(2) '습도
                gf_Buf(ns).fAi(3) = ts(3)  'ph
                gf_Buf(ns).fAi(4) = ts(4) 'ec   
                gf_Buf(ns).fAi(5) = ts(5) '누적일사  
                gf_Buf(ns).flg = True '정상data
            End If
        Catch exp As Exception
            exp.ToString()
        End Try
    End Sub


    Public Sub setTcode() '메인시작시 1번만 호출함
        Dim i As Integer

        For i = 0 To 23
            tCode(i * 6 + 0) = Format(i, "00") + "00"
            tCode(i * 6 + 1) = Format(i, "00") + "10"
            tCode(i * 6 + 2) = Format(i, "00") + "20"
            tCode(i * 6 + 3) = Format(i, "00") + "30"
            tCode(i * 6 + 4) = Format(i, "00") + "40"
            tCode(i * 6 + 5) = Format(i, "00") + "50"
        Next
    End Sub

    Public Function geTim(ByVal s As String)
        Dim i As Integer, ret As Integer = 0

        For i = 0 To 144        '6ea(10분)*24시간=144ea
            If s = tCode(i) Then Return (i) '즉시리턴
        Next i
        ret = -1 '잘못된data
        Return (ret)
    End Function

  


    Public Sub smart_draw3(ByVal FRM As Data_Search) '센서조회그래프 
        Try

            FRM.SmartDraw3.Top = 15
            FRM.SmartDraw3.Left = 100
            FRM.SmartDraw3.Width = 685
            FRM.SmartDraw3.Height = 383
            FRM.SmartDraw3.BackLayer.SetPenStyle(Color.FromArgb(50, 50, 50), 1)
            FRM.SmartDraw3.BackLayer.SetFont(12, Color.White)
            'FRM.SmartDraw2.BackDraw.TextOut(250, 2, "")
            'Chart의 가로 그리드 그리기
            Dim j As Integer = 0
            Dim i As Integer = 1
            Dim t As Integer = 0
            Dim f As Integer = 0

            For i = 1 To 24
                FRM.SmartDraw3.BackLayer.Line((24 * i) + 50, 5, (24 * i) + 50, 363)
                FRM.SmartDraw3.BackLayer.TextOut((24 * i) + 48, 373, i.ToString())
                j = j + 18
                FRM.SmartDraw3.BackLayer.TextOut(48, 373, 0.ToString())           '기본값0시
            Next
            'Chart의 세로 그리드 그리기
            j = -10
            t = 30
            For i = 1 To 8
                FRM.SmartDraw3.BackLayer.Line(50, 413 - (i * 50), 626, 413 - (i * 50))
                FRM.SmartDraw3.BackLayer.SetFont(11, Color.Red)
                FRM.SmartDraw3.BackLayer.TextOut(18, 401 - (i * 50), j.ToString() & " ℃")
                FRM.SmartDraw3.BackLayer.SetFont(11, Color.SkyBlue)
                FRM.SmartDraw3.BackLayer.TextOut(18, 413 - (i * 50), t.ToString() & " %")
                j = j + 10
                t = t + 10
            Next

            j = 0

            t = 3
            For i = 1 To 8
                FRM.SmartDraw3.BackLayer.SetFont(11, Color.GreenYellow)
                FRM.SmartDraw3.BackLayer.TextOut(630, 401 - (i * 50), t.ToString() & "pH" & " / " & (t - 3).ToString & "ds/m")
                FRM.SmartDraw3.BackLayer.SetFont(11, Color.Yellow)
                FRM.SmartDraw3.BackLayer.TextOut(630, 413 - (i * 50), j.ToString() & " w/m2")
               
                j = j + 250
                t = t + 1

            Next

            'For i = 1 To 7
            '    FRM.SmartDraw3.BackDraw.SetFontCfg(11, Color.FromArgb(254, 81, 215))
            '    FRM.SmartDraw3.BackDraw.TextOut(630, 391 - (i * 50), f.ToString() & " ml")
            '    f = f + 500
            'Next

            FRM.SmartDraw3.BackLayer.SetPenStyle(Color.SkyBlue, 1)
            FRM.SmartDraw3.BackLayer.Line(50, 5, 50, 363)
            FRM.SmartDraw3.BackLayer.Line(50, 363, 626, 363)



        Catch exp As Exception
            exp.ToString()
        End Try
    End Sub


    Public Sub GageMove(ByVal FRM As Main) '
        Try
            If main_st = 0 Then Return

            If oldeCVahue <> FRM.label_EC.Text Or oldECSettingVahue <> FRM.label_setEC.Text Then
                ECGageMove(FRM)
                oldeCVahue = FRM.label_EC.Text
                oldECSettingVahue = FRM.label_setEC.Text
            End If

            If oldPhValue <> FRM.label_PH.Text Or oldPhSettingVahue <> FRM.label_setPH.Text Then
                PHGageMove(FRM)
                oldPhValue = FRM.label_PH.Text
                oldPhSettingVahue = FRM.label_setPH.Text
            End If
        Catch exp As Exception
            exp.ToString()
        End Try
    End Sub
    Sub ECGageMove(ByVal FRM As Main)
        imgBackResult = New Bitmap(My.Resources.ECGague)

        Try
            Dim ec As Integer = Format(Val(temp_c(3)), "#0.0") * 10
            Dim settingECValue As Integer = Format(Val(FRM.label_setEC.Text), "#0.0") * 10


            If settingECValue < 0 Then
                m_settingDegree = -135
            ElseIf settingECValue >= 60 Then
                m_settingDegree = -406
            Else
                m_settingDegree = -(settingECValue * 4.5) + -135
            End If


            If ec < 0 Then
                m_degree = -135
            ElseIf ec >= 60 Then
                m_degree = -406
            Else
                m_degree = -(ec * 4.5) + -135
            End If

        
            FRM.EC_Gage.ImageRotation(imgRotat2, imgBackResult, 85, 85, 0, 0, m_settingDegree)
            FRM.EC_Gage.Image = imgBackResult
            FRM.EC_Gage.ImageRotation(imgRotate, imgBackResult, 85, 85, 0, 0, m_degree)
            FRM.EC_Gage.Image = imgBackResult
            'FRM.EC_Gage.ImageRotation(imgTest, 85, 85, 0, 0, 0)
            ' 배경 이미지 그리기
            'FRM.EC_Gage.ImageDraw(imgBackResult, 0, 0)

        Catch exp As Exception
            exp.ToString()
        End Try
    End Sub

    Sub PHGageMove(ByVal FRM As Main)
        imgBackResult2 = New Bitmap(My.Resources.PhGague)

        Try
           

            Dim ph As Integer = Format(Val(temp_c(4)), "#0.0") * 10
            Dim settingPhValue As Integer = Format(Val(FRM.label_setPH.Text), "#0.0") * 10



            If settingPhValue < 30 Then
                m_settingDegree2 = -135
            ElseIf settingPhValue >= 90 Then
                m_settingDegree2 = -406
            Else
                m_settingDegree2 = -((settingPhValue - 30) * 4.5) + -135
            End If


            If ph < 30 Then
                m_degree2 = -135
            ElseIf ph >= 90 Then
                m_degree2 = -406
            Else
                m_degree2 = -((ph - 30) * 4.5) - 135
            End If



            FRM.pH_Gage.ImageRotation(imgRotat2, imgBackResult2, 85, 85, 0, 0, m_settingDegree2)
            FRM.pH_Gage.Image = imgBackResult2
            FRM.pH_Gage.ImageRotation(imgRotate, imgBackResult2, 85, 85, 0, 0, m_degree2)
            FRM.pH_Gage.Image = imgBackResult2
            ' FRM.pH_Gage.ImageRotation(imgTest, 85, 85, 0, 0, 0)

            '  FRM.pH_Gage.ImageDraw(imgBackResult2, 0, 0)
        Catch exp As Exception

            exp.ToString()
        End Try
    End Sub
    '게이지 초기화
    Public Sub init_Gage(ByVal FRM As Main)

        Try
            imgBackResult = New Bitmap(My.Resources.ECGague)
            imgRotate = New Bitmap(My.Resources.GagueT)
            imgBackResult2 = New Bitmap(My.Resources.PhGague)
            imgRotat2 = New Bitmap(My.Resources.GagueR)
            'imgTest = New Bitmap(My.Resources.Gague)

            ' SmartDraw의사이즈를 배경 이미지의 사이즈로 지정
            'FRM.EC_Gage.Width = My.Resources.GagueT.Width
            'FRM.EC_Gage.Height = My.Resources.GagueT.Height

            FRM.EC_Gage.ImageRotation(imgRotate, imgBackResult, 85, 85, 0, 0, m_degree)

            FRM.pH_Gage.ImageRotation(imgRotate, imgBackResult2, 85, 85, 0, 0, m_degree2)


            ' 배경 이미지 그리기
            '  FRM.EC_Gage.ImageDraw(imgBackResult, 0, 0)


            ' FRM.pH_Gage.ImageDraw(imgBackResult2, 0, 0)
        Catch ex As Exception

        End Try

    End Sub
End Module
