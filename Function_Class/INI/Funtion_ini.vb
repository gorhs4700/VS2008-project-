Module Funtion_ini

    Private Declare Function GetPrivateProfileString Lib "kernel32" (ByVal lpAppName As String, _
   ByVal lpKeyName As String, _
   ByVal lpDefault As String, _
   ByVal lpReturnedString As String, _
   ByVal nSize As Integer, _
   ByVal lpFileName As String) As Integer


    Public Declare Function WritePrivateProfileString Lib "kernel32" Alias "WritePrivateProfileStringA" _
    (ByVal lpApplicationName As String, _
     ByVal lpKeyName As String, _
     ByVal lpString As String, _
     ByVal lpFileName As String) As Integer


    Dim dataValue As String = ""  ' ini 데이터 저장  변수



    Sub Save_ini(ByVal AppName As String, ByVal KeyName As String, ByVal KeyValue As String, ByVal Path As String)

        Call WritePrivateProfileString(AppName, KeyName, KeyValue, Path)

    End Sub



    Function Load_ini(ByVal AppName As String, ByVal KeyName As String, ByVal Path As String)


        Dim sb As String
        Dim intSize As Integer
        sb = Space(255)
        intSize = 255

        dataValue = GetPrivateProfileString(AppName, KeyName, "", sb, intSize, Path)

        Return dataValue
    End Function


End Module
