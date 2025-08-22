Module ViewerEvent
#Region "일시정지 버튼 이벤트"
    Sub PausetnEvent(ByVal status As String)

        If S0ST_BT1 = 1 Then
            If status = 1 Then
                Main.btn_Pause.ButtonDown()
                S0ST_BT = 1
                er_bit = 2
                sev_arm(Main)
                er_bit = 0
                ' S0SB3_0.Text = "정지 해제"
            Else
                Main.btn_Pause.ButtonUp()
                S0ST_BT = 0
                er_bit = 7
                sev_arm(Main)
                er_bit = 0

                '  S0SB3_0.Text = "일시정지/해제"
            End If
        Else
            If Main.btn_Pause.ButtonStatus = SmartX.SmartButton.BUTSTATUS.DOWN Then
                Main.btn_Pause.ButtonUp()
                S0ST_BT = 0
            End If
        End If
        rx_on = 0   '통신작동
    End Sub
#End Region
#Region "비상정지 버튼 이벤트"
    Sub StopBtnEvent(ByVal status As String)
        If status = "1" Then
            Main.btn_Emergency.ButtonDown()

            If S0ST_BT1 = 1 Then
                wt_end()            '====저장     
                S0ST_BT1 = 0
                S0ST_BT2 = 0
                ilsa1_temp = 0
                ilsa2_1_temp = 0
                ET_da(0) = 0
            End If
            zone = 0
            er_bit = 1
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
            sev_arm(Main)
        Else
            Main.btn_Emergency.ButtonUp()
            main_ebt = " 공급 대기중"
            soket_main_ebt = 0
            guon2_cnt = 2 ' [phg] 복합제어 최소 기본대기
            guon3_cnt = 120
            guon2_1_cnt = 2
            guon3_1_cnt = 120
            ST4_PT(2) = 0

            gu_no = 0
            Main.img_AreaPort.Visible = False                '~~~~~~
            If Arl_on(0) Or Arl_on(1) Or Arl_on(2) Or Arl_on(3) = 1 Or Arl_on(12) = 1 Or Arl_on(6) = 1 Then
                'If Arl_on(0) Or Arl_on(1) Or Arl_on(2) Or Arl_on(3) = 1 Or Arl_on(12) = 1 Then
                Arl_Count(6) = 0
                Arl_Count(5) = 0
                Arl_on(0) = 0
                Arl_on(1) = 0
                Arl_on(2) = 0
                Arl_on(3) = 0
                Arl_on(12) = 0
                Arl_on(6) = 0
                Arl_on(5) = 0
                ST4_PT(25) = 0
            End If
            Arl_on(4) = 0
            er_bit = 4
            sev_arm(Main)         '~~~~
            er_bit = 0

            If Main.btn_Pause.ButtonStatus = SmartX.SmartButton.BUTSTATUS.DOWN Then
                Main.btn_Pause.ButtonUp()
                S0ST_BT = 0
            End If
        End If
    End Sub
#End Region


#Region "기초사항설정 저장 이벤트"
    Sub BaseSettingEvent(ByVal status As String, ByVal data() As String)

    End Sub
#End Region



End Module