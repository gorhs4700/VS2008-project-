Public Module EtcFuntion

    Enum NullCheckList
        text = 1
        checkBox = 2
        intValue = 3
        dateValue = 4
        listValue = 5
        doubleValue = 6
    End Enum


    Public Function String_Check(ByVal dataString As String, ByVal type As Integer)


        If dataString = "" Then

            Select Case type
                Case NullCheckList.text
                    Return ""
                Case NullCheckList.checkBox

                    Return Convert.ToBoolean(Boolean.FalseString)
                Case NullCheckList.intValue
                    Return 0
                Case NullCheckList.dateValue
                    Return System.DateTime.Now.Date

            End Select

        Else
            Select Case type
                Case NullCheckList.text
                    Return dataString
                Case NullCheckList.checkBox
                    Dim isValue As Boolean = Convert.ToBoolean(dataString)
                    Return isValue
                Case NullCheckList.intValue
                    Return Convert.ToInt32(dataString)
                Case NullCheckList.dateValue
                    Return Convert.ToDateTime(dataString)
                Case NullCheckList.doubleValue
                    Dim doubleValue As Double = Convert.ToDouble(dataString)
                    Return doubleValue


            End Select

        End If
        Return ""



    End Function

    Public Function sunCalc(ByRef time As String, ByRef addData As String, ByRef BA As Boolean) As String


        Dim value As String = ""

        Dim _time As Date = Convert.ToDateTime(time)
        Dim _addData As Integer = Convert.ToInt32(addData)
        Dim _ba As Integer = 1
        Dim hour As String = ""
        Dim min As String = ""

        If BA = False Then
            _ba = -1
        End If
        _addData = _addData * _ba
        _time = _time.AddMinutes(_addData)
        If _time.Hour < 10 Then
            hour = "0" + _time.Hour.ToString
        Else
            hour = _time.Hour.ToString
        End If

        If _time.Minute < 10 Then
            min = "0" + _time.Minute.ToString
        Else
            min = _time.Minute.ToString
        End If



        value = hour + ":" + min

        Return value

    End Function


    Public Function TimeCalc(ByRef time As Integer) As String


        Dim value As String = time.ToString
        Dim hour As String = ""
        Dim min As String = ""

        If value.Length = 4 Then
            hour = value.Substring(0, 2)
            min = value.Substring(2,2) 
        Else
            hour = value.Substring(0, 1)
            min = value.Substring(1, 2)
        End If

        Dim _hour As Integer = Convert.ToInt32(hour)
        Dim _min As Integer = Convert.ToInt32(min)
        '  Dim _time As Date = Convert.ToDateTime(time)


        

       
        If _hour < 10 Then
            hour = "0" + _hour.ToString
        End If

        If _min < 10 Then
            min = "0" + _min.ToString
        End If



        value = hour + ":" + min

        Return value

    End Function


End Module
