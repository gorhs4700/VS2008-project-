Public Class Explanation

    Private Sub btn_back7_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_back7.Click
        PageMove(PageView.SetMenu)
    End Sub



    Private Sub SmartButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        PageMove(PageView.DeviceSettingInfo)
    End Sub


    Private Sub btn_ViewData2_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_ViewData2.Click
        PageMove(PageView.SensorGrapfView)
    End Sub

    Private Sub btn_Setting2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Setting2.Click
        PageMove(PageView.SetMenu)
    End Sub

    Private Sub btn_DrivingSetting2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_DrivingSetting2.Click
        PageMove(PageView.DriveMenu)
    End Sub

    Private Sub btn_DrivingMonitor2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_DrivingMonitor2.Click
        PageMove(PageView.MainDrive)
    End Sub

    Private Sub btn_Off2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Off2.Click
        If Main.SmartTimer2.IsStart = True Then Main.SmartTimer2.Stop()
        Main.SmartTimer2.TimeCount = 600
        Main.SmartTimer2.Start()
        Main.Timer2.Enabled = True
        pay_cont = 0
        ' passwordClickChecik = True
    End Sub

    Private Sub label_Version_M_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label_Version_M.Click
        'If SmartLabel1.Visible = False Then
        '    SmartLabel1.Visible = True
        '    SmartLabel2.Visible = True
        'Else
        '    SmartLabel1.Visible = False
        '    SmartLabel2.Visible = False
        'End If
    End Sub



    Private Sub SmartLabel7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub btn_reset_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_reset.Click
        Try
            If S0ST_BT1 = 0 Then    '공급중
                selectMsgBox = MsgBoxMenu.TodaySupplyCount
                showForm = ShowMenu.msg
                Dim form As Msg = New Msg
                msgForm = form
                msgForm.ShowDialog()

            Else
                selectMsgBox = MsgBoxMenu.SupplyError
                showForm = ShowMenu.msg
                Dim form As Msg = New Msg
                msgForm = form
                msgForm.ShowDialog()

            End If
        Catch exp As Exception
        End Try
    End Sub

    Private Sub SmartButton1_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SmartButton1.Click
        Dim baseDate As Date = date_Such.Value
        Dim daydata As Integer = ud_ELine_inhale_StartTime.Value
        Such_Solar(baseDate, daydata)
    End Sub


End Class