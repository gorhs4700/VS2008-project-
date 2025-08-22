Public Class Set_Foilar
    Private Sub Set_Foilar_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.Timer1_1.Enabled = True




    End Sub
    Private Sub SmartForm1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SmartForm1.Click
        PassWordCheck()


    End Sub
    'Private m_Val As New Random()
    Private Sub Timer1_1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1_1.Tick

        Try
            If DSP_CH < PageView.SetFoilar Then Return

            Me.SmartLabel30.Text = Format(Now(), "H:mm:ss")



            Me.SmartLabel1.Text = Format(Now(), "yyyy년MM월dd일")

            Me.SLR1_02.Text = "1그룹 공급횟수 " & tms_ch1 & "회"
            Me.SmartLabel2.Text = "2그룹 공급횟수 " & tms_ch2 & "회"
            If Arl_on(0) Or Arl_on(1) Or Arl_on(2) Or Arl_on(3) = 1 Or Arl_on(12) = 1 Or Arl_on(6) = 1 Then
                'If Arl_on(0) Or Arl_on(1) Or Arl_on(2) Or Arl_on(3) = 1 Or Arl_on(12) = 1 Then
                Me.SLR1_05.Visible = True
                If Arl_on(0) = 1 Then Me.SLR1_05.Text = " EC 경보"
                If Arl_on(1) = 1 Then Me.SLR1_05.Text = " PH 경보"
                If Arl_on(2) = 1 Then Me.SLR1_05.Text = "공급유량 경보"
                If Arl_on(3) = 1 Then Me.SLR1_05.Text = "저수위 경보"
                If Arl_on(12) = 1 Then Me.SLR1_05.Text = "PH값오차 경보"
                If Arl_on(6) = 1 Then Me.SLR1_05.Text = "유량센서 경보"
            Else
                Me.SLR1_05.Text = "경보"
                Me.SLR1_05.Visible = False
            End If

            If Arl_ph = 1 Then
                Me.SLR1_05.Text = " PH 점검"
            Else

            End If

            If ST4_PT(3) = 1 Then       '교반기 
                Me.SLR1_03.BackColor = Color.Lime       '1번 작동
                Me.SLR1_03.Visible = True
            Else
                Me.SLR1_03.Visible = False

            End If

            If m_Val >= 300 Then m_Val = 10 '스크린세이버
            m_Val = m_Val + 2
            If m_cnt >= 20 Then
                m_cnt = 0
                Me.SGBox1.Top = m_Val
                Me.SGBox1.Left = 4
            Else
                m_cnt = m_cnt + 1
            End If
            If S0ST_BT1 = 1 Then        '관수시작
                PageMove(PageView.MainDrive)
                PassWordCheck()

                ' Me.Timer1_1.Enabled = False
            End If

            'Me.SmartMemory1.MemoryStatusInformationUpdate()
            ' 프로그램 메모리의남은 용량을 표시 합니다.

            '  Me.mem.Text = Me.SmartMemory1.FreeProgramMemoryPercent.ToString("0.00") & "%"
        Catch exp As Exception
            exp.ToString()
        End Try
    End Sub


    Private Sub SGBox1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SGBox1.Click
        PassWordCheck()


    End Sub



    Private Sub SmartLabel30_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SmartLabel30.Click
        PassWordCheck()



    End Sub


    Private Sub PassWordCheck()
        If cb_SetCom(0) = True And passwordClickCheck = True Then

            Dim form As PassWord2 = New PassWord2
            passwordForm2 = form
            showForm = ShowMenu.password2
            passwordForm2.ShowDialog()
            passwordForm2.text_nowPassword.Text = ""
        Else
            PageMove(PageView.MainDrive)
        End If
    End Sub


End Class