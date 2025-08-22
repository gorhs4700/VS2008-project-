Public Class Msg

    Private Sub pas_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.Top = 145
        Me.Left = 270

        Me.Size = New Size(260, 165)
        Init()

    End Sub


    Sub Init()
        Me.btn_Close.Visible = False
        Me.btn_Yes.Visible = False
        Me.btn_No.Visible = False



        If selectMsgBox = MsgBoxMenu.WatherSupplyTotal Then
            Me.SmartInnerForm1.BackImage = My.Resources.관수총량초기화
            Me.btn_Yes.Visible = True
            Me.btn_No.Visible = True
        ElseIf selectMsgBox = MsgBoxMenu.TodaySupplyCount Then
            Me.SmartInnerForm1.BackImage = My.Resources.오늘공급횟수초기화
            Me.btn_Yes.Visible = True
            Me.btn_No.Visible = True
        ElseIf selectMsgBox = MsgBoxMenu.DataBackUp Then
            Me.SmartInnerForm1.BackImage = My.Resources.데이터백업완료
            Me.btn_Close.Visible = True
        ElseIf selectMsgBox = MsgBoxMenu.DataLoad Then
            Me.SmartInnerForm1.BackImage = My.Resources.현재설정값변경
            Me.btn_Yes.Visible = True
            Me.btn_No.Visible = True
        ElseIf selectMsgBox = MsgBoxMenu.InitSettingError Then
            Me.SmartInnerForm1.BackImage = My.Resources.초기데이터오류
            Me.btn_Close.Visible = True
        ElseIf selectMsgBox = MsgBoxMenu.PasswordError Then
            Me.SmartInnerForm1.BackImage = My.Resources.비밀번호입력오류
            Me.btn_Close.Visible = True
        ElseIf selectMsgBox = MsgBoxMenu.SupplyError Then
            Me.SmartInnerForm1.BackImage = My.Resources.공급중사용불가
            Me.btn_Close.Visible = True
        ElseIf selectMsgBox = MsgBoxMenu.BackUpError Then
            Me.SmartInnerForm1.BackImage = My.Resources.데이터백업실패
            Me.btn_Close.Visible = True
        ElseIf selectMsgBox = MsgBoxMenu.LoadError Then
            Me.SmartInnerForm1.BackImage = My.Resources.데이터로드실패
            Me.btn_Close.Visible = True
        ElseIf selectMsgBox = MsgBoxMenu.Save Then
            Me.SmartInnerForm1.BackImage = My.Resources.저장완료
            Me.btn_Close.Visible = True
        ElseIf selectMsgBox = MsgBoxMenu.TodayWatherStop Then
            Me.SmartInnerForm1.BackImage = My.Resources.오늘공급중지
            Me.btn_Close.Visible = True
        ElseIf selectMsgBox = MsgBoxMenu.TodayWatherStopCancle Then
            Me.SmartInnerForm1.BackImage = My.Resources.오늘공급중지해제
            Me.btn_Close.Visible = True
        End If
    End Sub


    Private Sub btn_Yes_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Yes.Click
        If selectMsgBox = MsgBoxMenu.WatherSupplyTotal Then
            WatherSupplyTotalEvent()
        ElseIf selectMsgBox = MsgBoxMenu.TodaySupplyCount Then
            TodaySupplyCountEvent()
        ElseIf selectMsgBox = MsgBoxMenu.DataLoad Then
            DataLoadEvent()
        End If


    End Sub

    Private Sub btn_No_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_No.Click
        Me.Close()
        showForm = ShowMenu.none
    End Sub


    Private Sub btn_Close_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Close.Click
        If selectMsgBox = MsgBoxMenu.TodayWatherStop Then

        ElseIf selectMsgBox = MsgBoxMenu.TodayWatherStopCancle Then

        End If

        Me.Close()
        showForm = ShowMenu.none
    End Sub


    Sub WatherSupplyTotalEvent()
        Try
            wat_all1 = 0
            Me.Close()
            showForm = ShowMenu.none
        Catch exp As Exception
        End Try
    End Sub
    Sub TodaySupplyCountEvent()

        Try
            tms_ch1 = 0
            tms_ch2 = 0  '[phg] 2지역 공급횟수 초기화 
            day_cnt = 0
            tms_on = 26

            Me.Close()
            showForm = ShowMenu.none
        Catch exp As Exception
            Me.Close()
        End Try
    End Sub

    Sub DataLoadEvent()


        Try
            Dim SourceDir As String = "SD Card\\INI\\"  '"flash disk\\test\\"  '"SD Card\\WSH\\SET\\"                                           '소스 디렉토리
            Dim TargetDir As String = "flash disk\\INI\\" '"SD Card\\WSH\\SET\\" '"flash disk\\run\\"      

            Dim arryFileName(System.IO.Directory.GetFiles(SourceDir).Length) As String  '소스 디렉토리의 파일수 만큼 배열을 잡아둔다
            Dim tmpFileInfo As System.IO.FileInfo
            Dim cntFileCount As Integer = 0


            For Each FileFullName As String In System.IO.Directory.GetFiles(SourceDir)         '소스 디렉토리의 파일을 가져온다
                tmpFileInfo = New System.IO.FileInfo(FileFullName)
                arryFileName(cntFileCount) = tmpFileInfo.Name                                              '가져온 경로와 파일명에서 파일명만 추출

                '소스 디렉토리에서 추출한 파일을 타겟 디렉토리로 복사
                System.IO.File.Copy(SourceDir + "\" + arryFileName(cntFileCount), TargetDir + "\" + arryFileName(cntFileCount), True)
                cntFileCount = cntFileCount + 1
            Next

            SmartX.SmartConfigs.RegistryAllSave()

            'Main.SmartConfigs1.RegistryAllSave()
            'SmartConfigs1.ReBoot()

            SmartX.SmartConfigs.ReBoot()

            Me.Close()
            showForm = ShowMenu.none

        Catch ex As System.IO.IOException
            Me.SmartInnerForm1.BackImage = My.Resources.데이터로드실패
            Me.btn_Close.Visible = True
            Me.btn_No.Visible = False
            Me.btn_Yes.Visible = False
        End Try

    End Sub

    Public Sub CloseEvent()

        MyBase.Close()
        showForm = ShowMenu.none
    End Sub

End Class