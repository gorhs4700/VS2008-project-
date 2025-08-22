Imports System.IO

Public Module Funtion_FileIO

    Sub File_Save(ByVal form As Main, ByVal path As String, ByVal dataList As List(Of String))
        If form.filesave.Open() = True Then form.filesave.Close()

        form.filesave.FilePathName = "\flash disk\INI\" + path

        '  Dim aa As String = ""

        Dim test As String = ""

        For i As Integer = 0 To dataList.Count - 1
            test += dataList(i) + ","
        Next



        form.filesave.Open()
        form.filesave.StringType.Remove(0)
        form.filesave.StringType.Write(test)



        form.filesave.Close()

    End Sub


    Function File_Load(ByVal form As Main, ByVal path As String)

        Dim taget As String = ""
        Dim sdCard As String = "flash disk\\INI\\" & path '"flash disk\\test\\"  '"SD Card\\WSH\\SET\\"   '소스 디렉토리
        Dim flashMemory As String = "SD Card\\INI\\" & path '"SD Card\\WSH\\SET\\" '"flash disk\\run\\"   ' 복사될 디렉토리
        Dim sdFindFile As New System.IO.FileInfo(sdCard)
        Dim memoryFindFile As New System.IO.FileInfo(flashMemory)

        Try
            If sdFindFile.Exists = False Then
                Directory.CreateDirectory("flash disk\\INI\\")
                If memoryFindFile.Exists = False Then
                    Directory.CreateDirectory("SD Card\\INI\\")
                    Return ""
                End If
                taget = flashMemory
            Else
                taget = sdCard
            End If

            ' taget = sdCard



            If form.SmartFile1.Open() = True Then form.SmartFile1.Close()

            Dim data As String = ""

            form.SmartFile1.FilePathName = taget
            form.SmartFile1.Open()
            data = form.SmartFile1.StringType.Read(0)
         
            form.SmartFile1.Close()




            Return data

        Catch ex As Exception
            Return path & "/터짐"
        End Try


    End Function




    Sub FileLodeTest(ByVal form As Main, ByVal path As String)
        'Dim sdCard As String = "flash disk\\INI\\" & path '"flash disk\\test\\"  '"SD Card\\WSH\\SET\\"   '소스 디렉토리


        'Dim taget As String = ""


        'Dim sdFindFile As New System.IO.FileInfo(sdCard)






        'taget = sdCard


        'If form.fileSave.Open() = True Then form.fileSave.Close()

        'Dim data As String = ""


        'form.fileSave.FilePathName = taget
        'form.fileSave.Open()
        'data = form.fileSave.StringType.Read(0)

        'textTset10 = data & "/" & form.fileSave.StringType.GetCount()
        'form.fileSave.Close()
        'Return ""


        Dim taget As String = ""
        Dim sdCard As String = "flash disk\\INI\\" & path '"flash disk\\test\\"  '"SD Card\\WSH\\SET\\"   '소스 디렉토리
        Dim flashMemory As String = "SD Card\\INI\\" & path '"SD Card\\WSH\\SET\\" '"flash disk\\run\\"   ' 복사될 디렉토리
        Dim sdFindFile As New System.IO.FileInfo(sdCard)
        Dim memoryFindFile As New System.IO.FileInfo(flashMemory)

        Try
            If sdFindFile.Exists = False Then
                Directory.CreateDirectory("flash disk\\INI\\")
                If memoryFindFile.Exists = False Then
                    Directory.CreateDirectory("SD Card\\INI\\")

                End If
                taget = flashMemory
            Else
                taget = sdCard
            End If

            ' taget = sdCard



            If form.SmartFile1.Open() = True Then form.SmartFile1.Close()

            Dim data As String = ""

            form.SmartFile1.FilePathName = taget
            form.SmartFile1.Open()
            data = form.SmartFile1.StringType.Read(0)

        
            form.SmartFile1.Close()






        Catch ex As Exception

        End Try

    End Sub

End Module
