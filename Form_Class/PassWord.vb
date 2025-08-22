Public Class PassWord
    Private Sub pas_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.Top = 70
        Me.Left = 200

        Me.Size = New Size(380, 273)

    End Sub


    Private Sub Btn_PassWordChange_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_passwordChange.Click
        PasswordCheck()
    End Sub

    Private Sub Btn_Cancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_cancel.Click
        MyBase.Close()
        showForm = ShowMenu.none
    End Sub

    Private Sub text_nowPassword_GotFocus(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles text_nowPassword.GotFocus
        network_keybord.TargetInputObject = text_nowPassword
    End Sub

    Private Sub text_newPassword_GotFocus(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles text_newPassword.GotFocus
        'Set_Config_Form.network_keybord.Visible = True
        'Set_Config_Form.network_keybord.Location = New Point(520, 70)

        network_keybord.TargetInputObject = text_newPassword
    End Sub


    Private Sub network_keybord_OnXKeyClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles network_keybord.OnXKeyClick
        MyBase.Close()
        showForm = ShowMenu.none
    End Sub

    Private Sub network_keybord_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles network_keybord.KeyDown
        If e.KeyCode = Keys.Enter Then
            PasswordCheck()
        End If
    End Sub


    Sub PasswordCheck()

        Try
            If Me.text_nowPassword.Text = paswd Or Me.text_nowPassword.Text = adminPassword Then '같다면?
                If Me.text_newPassword.Text.Length = 4 Then
                    paswd = Me.text_newPassword.Text
                    PassWord_Save(Main)
                    MyBase.Close()
                    showForm = ShowMenu.none
                    Set_Config_Form.network_keybord.Visible = False
                Else

                    selectMsgBox = MsgBoxMenu.PasswordError
                    Dim form As Msg = New Msg
                    msgForm = form
                    showForm = ShowMenu.msg

                    msgForm.ShowDialog()
                    Me.text_nowPassword.Text = ""
                    Me.text_newPassword.Text = ""
                    Me.text_nowPassword.Focus()
                End If

            Else
                selectMsgBox = MsgBoxMenu.PasswordError
                Dim form As Msg = New Msg
                msgForm = form
                showForm = ShowMenu.msg

                msgForm.ShowDialog()
                Me.text_nowPassword.Text = ""
                Me.text_newPassword.Text = ""
                Me.text_nowPassword.Focus()
            End If
        Catch exp As Exception
            exp.ToString()
        End Try
    End Sub


    Public Sub CloseEvent()
        MyBase.Close()
        showForm = ShowMenu.none
    End Sub

End Class