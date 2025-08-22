Imports System.IO
Imports System.Text
Imports System.Diagnostics
Imports System.Drawing

Module SenserSetting
    Sub File_Save()
        ' If Main.filesave.Open() = True Then Main.filesave.Close()



        Main.filesave.FilePathName = "\SD Card\INI\SensorSetting.ini"

        Dim str As String = ""

        str = EC_modOn.ToString + "," + EC_Low_Value.ToString + "," + EC_High_Value.ToString + "," + pH_modOn.ToString + "," + pH_Low_Value.ToString + "," + pH_High_Value.ToString

        Main.filesave.Open()
        Main.filesave.StringType.Remove(0)
        Main.filesave.StringType.Write(str)

        Main.filesave.Close()

    End Sub


    Sub File_Load()


        Try
            Dim sdCard As String = "\SD Card\INI\SensorSetting.ini" '"flash disk\\test\\"  '"SD Card\\WSH\\SET\\"   '소스 디렉토리

            Dim taget As String = ""


            Dim sdFindFile As New System.IO.FileInfo(sdCard)




            If sdFindFile.Exists = False Then
                Directory.CreateDirectory("SD Card\\INI\\")
                taget = sdCard
            Else
                taget = sdCard
            End If



            '  If Main.filesave.Open() = True Then Main.filesave.Close()

            Dim data As String = ""

            Main.filesave.FilePathName = taget
            Main.filesave.Open()
            data = Main.filesave.StringType.Read(0)
            Main.filesave.Close()



            Dim dataList() As String
            dataList = data.Split(",")
            EC_modOn = Convert.ToBoolean(dataList(0))
            EC_Low_Value = Math.Round(Convert.ToSingle(dataList(1)), 0)
            EC_High_Value = Math.Round(Convert.ToSingle(dataList(2)), 0)
            pH_modOn = Convert.ToBoolean(dataList(3))
            pH_Low_Value = Math.Round(Convert.ToSingle(dataList(4)), 0)
            pH_High_Value = Math.Round(Convert.ToSingle(dataList(5)), 0)


            Set_Config_Form.lb_ec_lowSetting.Text = EC_Low_Value
            Set_Config_Form.lb_ec_highSetting.Text = EC_High_Value
            Set_Config_Form.lb_ph_lowSetting.Text = pH_Low_Value
            Set_Config_Form.lb_ph_highSetting.Text = pH_High_Value


        Catch ex As Exception

        End Try


    End Sub

End Module
