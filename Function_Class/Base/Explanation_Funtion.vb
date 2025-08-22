Imports System.IO

Module Explanation_Funtion
    Sub Explanation_Data_Change()
        Global_value.Explanation_Form.lb_Total_Water_3day.Text = Global_value.Explanation_Form.lb_Total_Water_2day.Text
        Global_value.Explanation_Form.lb_Total_Water_2day.Text = Global_value.Explanation_Form.lb_Total_Water_1day.Text
        Global_value.Explanation_Form.lb_Total_Water_1day.Text = Global_value.Explanation_Form.lb_Total_Water_today.Text



    End Sub

    Sub Such_Solar(ByRef data As Date, ByRef data2 As Integer)

        Dim filepath As String = "SD Card\\YSET\\DATA0\\"
        Dim startDate As Date = data
        Dim endDate As Date = startDate.AddDays(data2 - 1)
        Dim dataArry(2) As String
        Dim startValue As Integer = Convert.ToInt32(Format(startDate.Date, "yyyyMMdd"))
        Dim endValue As Integer = Convert.ToInt32(Format(endDate.Date, "yyyyMMdd"))
        Dim value2 As Single = 0
        Dim value3 As Single = 0
        Dim count As Integer = 0

        Try

            Main.fileSave4.FilePathName = filepath + "data.ini"

            Main.fileSave4.Open()

            Dim idatacnt As Integer = Main.fileSave4.StringType.GetCount()  '.GetCount()

            Dim strData() As String = New String(idatacnt) {}

            Main.fileSave4.StringType.FillBuffer()
            For i = 0 To idatacnt - 1
                dataArry = Main.fileSave4.StringType.ReadBuffer(i).Split("/")
                If Convert.ToInt32(dataArry(0)) >= startValue Then


                    If Convert.ToInt32(dataArry(0)) <= endValue Then
                        count += 1
                        value2 = value2 + Convert.ToSingle(dataArry(1))
                        value3 = value3 + Convert.ToSingle(dataArry(2))
                    End If
                End If
            Next
         



            Main.filesave3.Close()
            If count = 0 Or idatacnt = 0 Then
                Global_value.Explanation_Form.lb_such_Solar.Text = "---"
                Global_value.Explanation_Form.lb_Such_Water.Text = "---"
            Else
                Global_value.Explanation_Form.lb_such_Solar.Text = Format(value2, "0.00")
                Global_value.Explanation_Form.lb_Such_Water.Text = Format(value3, "0.00")
            End If
            

        Catch ex As Exception
            Global_value.Explanation_Form.lb_such_Solar.Text = "---"
            Global_value.Explanation_Form.lb_Such_Water.Text = "---"
        End Try

    End Sub

    Public Sub Such_Grow()

        Try

            Dim startDate As Date = MODULE1.date_SetBase(0)
            Dim endDate As Date = MODULE1.date_SetBase(1)
            Dim now As Date = Date.Now
            Dim nowDay As Integer = Val(DateDiff("d", startDate, now))
            Dim endDay As Integer = Val(DateDiff("d", now, endDate))
            Dim startValue As Integer = Convert.ToInt32(Format(startDate.Date, "yyyyMMdd"))
            Dim endValue As Integer = Convert.ToInt32(Format(endDate.Date, "yyyyMMdd"))
            Dim dataArry(2) As String
            Dim value2 As Single = 0
            Dim value3 As Single = 0
            Dim dayValue As Integer = 0
            Dim filepath As String = "SD Card\\YSET\\DATA0\\"
            Dim count As Integer = 0


            Global_value.Explanation_Form.lb_grow_S_Y.Text = date_SetBase(0).Year
            Global_value.Explanation_Form.lb_grow_S_M.Text = Format(date_SetBase(0), "MM")
            Global_value.Explanation_Form.lb_grow_S_D.Text = Format(date_SetBase(0), "dd")
            Global_value.Explanation_Form.lb_grow_E_Y.Text = date_SetBase(1).Year
            Global_value.Explanation_Form.lb_grow_E_M.Text = Format(date_SetBase(1), "MM")
            Global_value.Explanation_Form.lb_grow_E_D.Text = Format(date_SetBase(1), "dd")

       
            If endDay < -100 Then
                Global_value.Explanation_Form.lb_grow_S.Text = "---"
                Global_value.Explanation_Form.lb_grow_E.Text = "---"
            ElseIf endDay < 0 Then
                Global_value.Explanation_Form.lb_grow_S.Text = nowDay.ToString
                Global_value.Explanation_Form.lb_grow_E.Text = "0"
            Else
                Global_value.Explanation_Form.lb_grow_S.Text = nowDay.ToString
                Global_value.Explanation_Form.lb_grow_E.Text = (endDay + 1).ToString
            End If

            Main.fileSave4.FilePathName = filepath + "data.ini"
            Main.fileSave4.Open()


            Dim idatacnt As Integer = Main.fileSave4.StringType.GetCount()      '.GetCount()

            Dim strData() As String = New String(idatacnt) {}
            Main.fileSave4.StringType.FillBuffer()

            For i = 0 To idatacnt - 1
                dataArry = Main.fileSave4.StringType.ReadBuffer(i).Split("/")
                dayValue = Convert.ToInt32(dataArry(0))

                If dayValue >= startValue Then
                    If Convert.ToInt32(dataArry(0)) <= endValue Then
                        count += 1
                        value2 = value2 + Convert.ToSingle(dataArry(1))
                        value3 = value3 + Convert.ToSingle(dataArry(2))

                    End If
                End If
            Next

            Main.fileSave4.Close()
            If count = 0 Or idatacnt = 0 Then
                Global_value.Explanation_Form.lb_grow_Solar.Text = "---"
                Global_value.Explanation_Form.lb_grow_Total_Water.Text = "---"
            Else
                Global_value.Explanation_Form.lb_grow_Solar.Text = Format(value2, "0.0")
                Global_value.Explanation_Form.lb_grow_Total_Water.Text = Format(value3, "0.0")
            End If
           

        Catch ex As Exception
            Global_value.Explanation_Form.lb_grow_Solar.Text = "---"
            Global_value.Explanation_Form.lb_grow_Total_Water.Text = "---"
        End Try
    End Sub


    Sub Such_Water()
        Try

            Dim dayValue As Integer = 0
            Dim startValue As Integer = Convert.ToInt32(Format(Date.Now.AddDays(-3), "yyyyMMdd"))
            Dim day2Value As Integer = Convert.ToInt32(Format(Date.Now.AddDays(-2), "yyyyMMdd"))
            Dim endValue As Integer = Convert.ToInt32(Format(Date.Now.AddDays(-1), "yyyyMMdd"))
            Dim filepath As String = "SD Card\\YSET\\DATA0\\"
            Dim dataArry(2) As String
            Dim count As Integer = 0

            Main.fileSave4.FilePathName = filepath + "data.ini"

            Main.fileSave4.Open()

            Dim idatacnt As Integer = Main.fileSave4.StringType.GetCount()
            Dim strData() As String = New String(idatacnt) {}

            Main.fileSave4.StringType.FillBuffer()

            For i = 0 To idatacnt - 1
                dataArry = Main.fileSave4.StringType.ReadBuffer(i).Split("/")
                dayValue = Convert.ToInt32(dataArry(0))
                If dayValue >= startValue Then

                    If Convert.ToInt32(dataArry(0)) <= endValue Then
                        count += 1
                        If startValue.ToString = dataArry(0) Then
                            Global_value.Explanation_Form.lb_Total_Water_3day.Text = Format(Convert.ToSingle(dataArry(2)), "0.00")
                        ElseIf day2Value.ToString = dataArry(0) Then
                            Global_value.Explanation_Form.lb_Total_Water_2day.Text = Format(Convert.ToSingle(dataArry(2)), "0.00")
                        ElseIf endValue.ToString = dataArry(0) Then
                            Global_value.Explanation_Form.lb_Total_Water_1day.Text = Format(Convert.ToSingle(dataArry(2)), "0.00")
                            Exit For
                        End If
                    End If


                End If
            Next

            If count = 0 Or idatacnt = 0 Then
                Global_value.Explanation_Form.lb_Total_Water_3day.Text = "---"
                Global_value.Explanation_Form.lb_Total_Water_2day.Text = "---"
                Global_value.Explanation_Form.lb_Total_Water_1day.Text = "---"
            End If

            Main.fileSave4.Close()

      

        Catch ex As Exception
            Global_value.Explanation_Form.lb_Total_Water_3day.Text = "---"
            Global_value.Explanation_Form.lb_Total_Water_2day.Text = "---"
            Global_value.Explanation_Form.lb_Total_Water_1day.Text = "---"
        End Try
    End Sub



End Module
