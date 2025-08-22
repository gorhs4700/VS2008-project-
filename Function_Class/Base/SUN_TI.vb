Imports System.Math

Module SUN_TI

#Const PI = 3.1415926535898
    Public szTmp As String
    Public Function IsLeapYear(ByVal year As Integer)
        Return (((year Mod 4 = 0) And ((year Mod 100) <> 0)) Or (year Mod 400 = 0))
    End Function

    Public Function GetLastDay(ByVal uiYear As Integer, ByVal ucMonth As Integer)
        Select Case ucMonth
            Case 2
                If (uiYear Mod 4) = 0 Then
                    If (uiYear Mod 100 = 0) Then
                        If (uiYear Mod 400 = 0) Then
                            Return 29
                        End If
                        Return 28
                    End If
                    Return 29
                End If
                Return 28

            Case 4
            Case 6
            Case 9
            Case 11
            Case 30
        End Select

        Return 31

    End Function

    Public Function CalcJulianDay(ByVal uiYear As Integer, ByVal ucMonth As Integer, ByVal ucDay As Integer)
        Dim i As Integer
        Dim iJulDay As Integer
        iJulDay = 0
        For i = 1 To ucMonth - 1 Step 1
            iJulDay = iJulDay + GetLastDay(uiYear, i)
        Next i
        iJulDay += ucDay
        Return iJulDay
    End Function

    Public Function CalcGamma(ByVal iJulDay As Integer)
        Return (2.0 * PI / 365.0) * (iJulDay - 1)
    End Function

    Public Function CalcGamma2(ByVal iJulDay As Integer, ByVal hour As Integer)
        Return (2.0 * PI / 365.0) * (iJulDay - 1 + (hour / 24.0))
    End Function


    Public Function CalcEqofTime(ByVal gamma As Double)
        Return (229.18 * (0.000075 + 0.001868 * Cos(gamma) - 0.032077 * Sin(gamma) - 0.014615 * Cos(2 * gamma) - 0.040849 * Sin(2 * gamma)))
    End Function


    Public Function CalcSolarDec(ByVal gamma As Double)
        Return (0.006918 - 0.399912 * Cos(gamma) + 0.070257 * Sin(gamma) - 0.006758 * Cos(2 * gamma) + 0.000907 * Sin(2 * gamma))
    End Function

    Public Function DegreeToRadian(ByVal angleDeg As Double)
        Return (PI * angleDeg / 180.0)
    End Function

    Public Function RadianToDegree(ByVal angleRad As Double)
        Return (180 * angleRad / PI)
    End Function

    Public Function CalcHourAngle(ByVal latitude As Double, ByVal solarDec As Double, ByVal time As Double)
        Dim latRad As Double = DegreeToRadian(latitude)
        Dim hour_angle As Double = Acos(Cos(DegreeToRadian(90.833)) / (Cos(latRad) * Cos(solarDec)) - Tan(latRad) * Tan(solarDec))
        If (time) Then
            Return hour_angle
        Else
            Return -hour_angle
        End If



    End Function

    Public Function CalcSunriseGMT(ByVal iJulDay As Integer, ByVal latitude As Double, ByVal longitude As Double)
        Dim gamma As Double = CalcGamma(iJulDay)
        Dim eqTime As Double = CalcEqofTime(gamma)
        Dim solarDec As Double = CalcSolarDec(gamma)
        Dim hourAngle As Double = CalcHourAngle(latitude, solarDec, 1)
        Dim delta As Double = longitude - RadianToDegree(hourAngle)
        Dim timeDiff As Double = 4.0 * delta
        Dim timeGMT As Double = 720.0 + timeDiff - eqTime
        Dim gamma_sunrise As Double = CalcGamma2(iJulDay, timeGMT / 60.0)
        eqTime = CalcEqofTime(gamma_sunrise)
        solarDec = CalcSolarDec(gamma_sunrise)
        hourAngle = CalcHourAngle(latitude, solarDec, 1)
        delta = longitude - RadianToDegree(hourAngle)
        timeDiff = 4.0 * delta
        timeGMT = 720.0 + timeDiff - eqTime
        Return timeGMT
    End Function

    Public Function CalcSunsetGMT(ByVal iJulDay As Integer, ByVal latitude As Double, ByVal longitude As Double)
        Dim gamma As Double = CalcGamma(iJulDay + 1)
        Dim eqTime As Double = CalcEqofTime(gamma)
        Dim solarDec As Double = CalcSolarDec(gamma)
        Dim hourAngle As Double = CalcHourAngle(latitude, solarDec, 0)
        Dim delta As Double = longitude - RadianToDegree(hourAngle)
        Dim timeDiff As Double = 4.0 * delta
        Dim setTimeGMT As Double = 720.0 + timeDiff - eqTime

        Dim gamma_sunset As Double = CalcGamma2(iJulDay, setTimeGMT / 60.0)
        eqTime = CalcEqofTime(gamma_sunset)

        solarDec = CalcSolarDec(gamma_sunset)

        hourAngle = CalcHourAngle(latitude, solarDec, 0)
        delta = longitude - RadianToDegree(hourAngle)
        timeDiff = 4.0 * delta
        setTimeGMT = 720.0 + timeDiff - eqTime
        Return setTimeGMT
    End Function

    Public Function GetTimeString(ByVal minutes As Double, ByVal pszTimeString As String)
        On Error Resume Next
        Dim floatHour As Double = minutes / 60.0
        Dim hour As Double = Floor(floatHour)
        Dim floatMinute As Double = 60.0 * (floatHour - Floor(floatHour))
        Dim minute As Double = Floor(floatMinute)
        Dim floatSec As Double = 60.0 * (floatMinute - Floor(floatMinute))
        Dim second As Double = Floor(floatSec)

        szTmp = Str(hour) + ":" + Str(minute) + ":" + Str(second)

    End Function


    Public Function GetSunriseTime(ByVal year As Integer, ByVal month As Integer, ByVal day As Integer, ByVal latitude As Double, ByVal longitude As Double, ByVal zone As Integer, ByVal daySavings As Integer)
        longitude = longitude * -1
        Dim julday As Integer = CalcJulianDay(year, month, day)
        Dim timeLST As Double = CalcSunriseGMT(julday, latitude, longitude) - (60.0 * zone) + daySavings
        Return timeLST
    End Function

    Public Function GetSunsetTime(ByVal year As Integer, ByVal month As Integer, ByVal day As Integer, ByVal latitude As Double, ByVal longitude As Double, ByVal zone As Integer, ByVal daySavings As Integer)
        longitude = longitude * -1
        Dim julday As Integer = CalcJulianDay(year, month, day)
        Dim timeLST As Double = CalcSunsetGMT(julday, latitude, longitude) - (60.0 * zone) + daySavings
        Return timeLST
    End Function

    Public Sub sun()
     
        Dim latitude, longitude, lst As Double
        Dim Cyear, Cmonth, Cday As Integer
        Dim sunRizeData, sunSetData As Date
        On Error Resume Next
        Cyear = Val(cur.year)
        Cmonth = Val(cur.month)
        Cday = Val(cur.day)

        latitude = 37.34
        longitude = 127.4333333



        lst = GetSunriseTime(Cyear, Cmonth, Cday, latitude, longitude, -9, 0) 'year ,  month ,  day, 위도 , 경도, 타임존(시차), 0
        GetTimeString(lst, szTmp)

        sunRizeData = Convert.ToDateTime(szTmp)
        sunRize = Format(sunRizeData, "HH:mm")
        lst = GetSunsetTime(Cyear, Cmonth, Cday, latitude, longitude, -9, 0)
        GetTimeString(lst, szTmp)
        sunSetData = Convert.ToDateTime(szTmp)
        sunSet = Format(sunSetData, "HH:mm")



        'If sun_st Then
    End Sub




End Module
