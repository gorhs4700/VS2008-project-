Public Class PassWord2
    Private Sub pas_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.Top = 70
        Me.Left = 200

        Me.Size = New Size(250, 288)
        network_keybord.Visible = True
    End Sub


    Private Sub Btn_PassWordChange_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_passwordChange.Click
        PassCheck()

    End Sub

    Private Sub text_nowPassword_GotFocus(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles text_nowPassword.GotFocus
        network_keybord.TargetInputObject = text_nowPassword
        network_keybord.Visible = True
    End Sub


    Private Sub network_keybord_OnXKeyClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles network_keybord.OnXKeyClick
        network_keybord.Visible = True
    End Sub

    Private Sub network_keybord_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles network_keybord.KeyDown

        If e.KeyCode = Keys.Enter Then
            PassCheck()
        End If

    End Sub


    Sub PassCheck()
        Try
            If Me.text_nowPassword.Text = paswd Or Me.text_nowPassword.Text = adminPassword Then '같다면?
                MyBase.Close()
                showForm = ShowMenu.none
                PageMove(PageView.MainDrive)

                passwordClickCheck = False
            Else



                Dim form As Msg = New Msg

                msgForm = form
                selectMsgBox = MsgBoxMenu.PasswordError
                showForm = ShowMenu.msg

                msgForm.ShowDialog()
                Me.text_nowPassword.Text = ""

            End If


        Catch exp As Exception
            exp.ToString()
        End Try
    End Sub
End Class