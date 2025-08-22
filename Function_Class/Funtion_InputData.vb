Module Funtion_InputData


    Dim _dataForm As SmartX.SmartLabel
    Dim _oldDataForm As SmartX.SmartLabel
    Dim _hourText As String
    Dim _minuteText As String
    Dim _TimeText As String
    Dim _hour As Integer
    Dim _minute As Integer

    Dim _int As Integer
    Dim _float As Double
    Dim _isShow As Boolean


    Dim _labelType As Integer

    Dim _intMaxValue As Integer
    Dim _intMinValue As Integer

    Dim _timeMaxValue As String
    Dim _timeMinValue As String

    Dim _doubleMaxValue As Double
    Dim _doubleMinValue As Double



    Dim _mixControlTimeLabel(3) As SmartX.SmartLabel   ' 복합제어 1지역 라벨
    Dim _mixhourText(3) As String   '복합제어 1지역 시간대
    Dim _mixminuteText(3) As String ' 복합제어 1지역 분
    Dim _mixTimeText(3) As String ' 복합제어 시간대
    Dim _mixhour(3) As Integer   ' 복합제어 시간 (숫자)
    Dim _mixminute(3) As Integer '복합제어 분(숫자)


    Dim _timeSettingLable(2) As SmartX.SmartLabel  '시작, 종료 라벨
    Dim _timeSettingHourText(2) As String       '시작 , 종료 라벨
    Dim _timeSettingMinuteText(2) As String  '
    Dim _timeSettingText(2) As String
    Dim _timeSettingHour(2) As Integer
    Dim _timeSettingMinute(2) As Integer




    Dim _selectTime As Integer



    Enum LabelType
        Time = 0
        int = 1
        float = 2
        percent = 3
        bigInt = 4
        mixTime = 5
        timeControl = 6

    End Enum



    Public Sub INPUT_DATA_Setting(ByVal dataForm As SmartX.SmartLabel, ByVal type As Integer, ByRef minValue As String, ByRef maxValue As String, ByRef selectLabel As Integer)  '일반적인 라벨 컨트롤
        DataResult_Send()

        _dataForm = dataForm
        _labelType = type
        _isShow = False
        _selectTime = selectLabel


        Select Case _labelType
            Case LabelType.Time
                Time_Setting(minValue, maxValue)
            Case LabelType.int
                Int_Setting(minValue, maxValue)
            Case LabelType.float
                float_Setting(minValue, maxValue)
            Case LabelType.percent
                Int_Setting(minValue, maxValue)
            Case LabelType.bigInt
                Int_Setting(minValue, maxValue)
            Case Else

        End Select
    End Sub


    Public Sub MixControltime_Setting(ByRef time() As SmartX.SmartLabel, ByRef selectTime As Integer, ByRef type As Integer)   ' 복합제어 1지역 시간라벨

        DataResult_Send()

        _dataForm = time(selectTime)
        _labelType = type
        _isShow = False

        _mixControlTimeLabel = time
        _selectTime = selectTime

        MixTime_Setting()

    End Sub


    Public Sub TimeControl_INPUT_DATA_Setting(ByRef time() As SmartX.SmartLabel, ByRef selectTime As Integer, ByRef type As Integer) '시간제어 일정간격 1지역 시간라벨

        DataResult_Send()

        _dataForm = time(selectTime)
        _labelType = type
        _isShow = False

        _timeSettingLable = time
        _selectTime = selectTime

        TimeControlTime_Setting()

    End Sub



    Public Sub Time_Setting(ByRef time() As SmartX.SmartLabel, ByRef selectTime As Integer, ByRef type As Integer)
        DataResult_Send()

        _dataForm = time(selectTime)
        _labelType = type
        _isShow = False
    End Sub

    Public Sub Value_UP()
        If _dataForm Is Nothing Then
            Return
        End If

        Select Case _labelType
            Case LabelType.Time
                Time_Increase()
            Case LabelType.int
                Int_Increase()
            Case LabelType.float
                float_Increase()
            Case LabelType.percent
                Int_Increase()
            Case LabelType.bigInt
                BigInt_Increase()
            Case LabelType.mixTime
                MixTime_Increase()
            Case LabelType.timeControl
                TimeControlTime_Increase()
            Case Else

        End Select






    End Sub

    Public Sub Value_Down()
        If _dataForm Is Nothing Then
            Return
        End If

        Select Case _labelType
            Case LabelType.Time
                Time_Decrease()
            Case LabelType.int
                Int_Decrease()
            Case LabelType.float
                float_Decrease()
            Case LabelType.percent
                Int_Decrease()
            Case LabelType.bigInt
                BigInt_Decrease()
            Case LabelType.mixTime
                MixTime_Decrease()
            Case LabelType.timeControl
                TimeControlTime_Decrease()
            Case Else

        End Select





    End Sub




    Public Sub DataResult_Send()

        If _dataForm Is Nothing Then
            Return
        End If


        _dataForm.Show()
        _dataForm = Nothing

        _labelType = 99
        _selectTime = 99

    End Sub



    Sub Time_Setting(ByRef minValue As String, ByRef maxValue As String)

        _hourText = Left(_dataForm.Text, 2)
        _minuteText = Right(_dataForm.Text, 2)
        _TimeText = _dataForm.Text

        _hour = Convert.ToInt32(_hourText)
        _minute = Convert.ToInt32(_minuteText)

        _timeMaxValue = maxValue
        _timeMinValue = minValue

    End Sub

    Sub Time_Increase()

        If _hour = 23 Then
            If _minute = 50 Then
                Return
            End If

        End If

        If _timeMaxValue <> "" Then
            If Format(DateAdd("n", 0, _TimeText), "HHmm") >= Format(DateAdd("n", -10, _timeMaxValue), "HHmm") And _selectTime = 0 Then
                Return
            End If
        End If







        If _minute < 50 Then
            _minute += 10
        Else
            _minute = 0
            _hour += 1
        End If



        If _minute = 0 Then
            _minuteText = "0" + _minute.ToString
        Else
            _minuteText = _minute.ToString
        End If

        If _hour < 10 Then
            _hourText = "0" + _hour.ToString
        Else
            _hourText = _hour.ToString
        End If


        _dataForm.Text = _hourText + ":" + _minuteText
        '_dataForm.Text = Format(DateAdd("n", +10, _TimeText), "HHmm").Insert(2, ":")
        _TimeText = _dataForm.Text

    End Sub


    Sub Time_Decrease()
        If _hour = 0 Then
            If _minute = 10 Then
                Return
            End If
        End If

        If _timeMaxValue <> "" Then
            If Format(DateAdd("n", 0, _TimeText), "HHmm") <= Format(DateAdd("n", +10, _timeMinValue), "HHmm") And _selectTime = 1 Then
                Return
            End If
        End If


        If _minute > 0 Then
            _minute -= 10
        Else
            _minute = 50
            _hour -= 1
        End If



        If _minute = 0 Then
            _minuteText = "0" + _minute.ToString
        Else
            _minuteText = _minute.ToString
        End If

        If _hour < 10 Then
            _hourText = "0" + _hour.ToString
        Else
            _hourText = _hour.ToString
        End If


        _dataForm.Text = _hourText + ":" + _minuteText
        '_dataForm.Text = Format(DateAdd("n", -10, _TimeText), "HHmm").Insert(2, ":")
        _TimeText = _dataForm.Text
    End Sub


    Sub Int_Setting(ByRef minValue As String, ByRef maxValue As String)

        _intMinValue = Convert.ToInt32(minValue)
        _intMaxValue = Convert.ToInt32(maxValue)

        _int = Convert.ToInt32(_dataForm.Text)
    End Sub

    Sub Int_Increase()

        If _intMaxValue = _int Then
            Return
        Else
            _int += 1
        End If



        _dataForm.Text = _int.ToString()
    End Sub
    Sub Int_Decrease()

        If _intMinValue = _int Then
            Return
        Else
            _int -= 1
        End If



        _dataForm.Text = _int.ToString()
    End Sub


    Sub float_Setting(ByRef minValue As String, ByRef maxValue As String)
        _doubleMinValue = Convert.ToDouble(minValue)
        _doubleMaxValue = Convert.ToDouble(maxValue)

        _float = Convert.ToDouble(_dataForm.Text)
    End Sub

    Sub float_Increase()

        If Math.Round(_float, 1) >= _doubleMaxValue Then
            Return
        Else
            _float += 0.1
        End If


        _dataForm.Text = Math.Round(_float, 1).ToString()
    End Sub

    Sub float_Decrease()

        If Math.Round(_float, 1) = _doubleMinValue Then

            Return
        Else
            _float -= 0.1
        End If

        _dataForm.Text = Math.Round(_float, 1).ToString
    End Sub


    Sub Timer_Funtion(ByRef time As SmartX.SmartTimer)
        If _dataForm Is Nothing Then
            Return
        End If

        If _isShow = False Then

            _dataForm.Hide()
            time.Interval = 100
            _isShow = True
        ElseIf _isShow = True Then
            _dataForm.Show()
            time.Interval = 1000
            _isShow = False
        End If

    End Sub
    Sub Timer_Stop()
        If _dataForm Is Nothing Then
            Return
        End If

        _dataForm.Show()
    End Sub

    Sub BigInt_Increase()
        If _intMaxValue = _int Then
            Return
        Else
            _int += 10
            If _int > _intMaxValue Then
                _int = _intMaxValue
            End If
        End If


        _dataForm.Text = _int.ToString()
        If _dataForm.Name = "lb_sunrize_time" Then
            Global_value.Set_Control_Time_Form.lb_sunrize_calc.Text = sunCalc(Global_value.Set_Control_Time_Form.label_Sunrise_D_4.Text, _dataForm.Text, Global_value.Set_Control_Time_Form.cb_sunrize_BA.Checked)
        ElseIf _dataForm.Name = "lb_sunset_time" Then
            Global_value.Set_Control_Time_Form.lb_sunset_calc.Text = sunCalc(Global_value.Set_Control_Time_Form.label_Sunset_D_4.Text, _dataForm.Text, Global_value.Set_Control_Time_Form.cb_sunset_BA.Checked)
        End If
    End Sub
    Sub BigInt_Decrease()

        If _intMinValue = _int Then
            Return
        Else
            _int -= 10

            If _intMinValue > _int Then
                _int = _intMinValue
            End If
        End If

        _dataForm.Text = _int.ToString()
        If _dataForm.Name = "lb_sunrize_time" Then
            Global_value.Set_Control_Time_Form.lb_sunrize_calc.Text = sunCalc(Global_value.Set_Control_Time_Form.label_Sunrise_D_4.Text, _dataForm.Text, Global_value.Set_Control_Time_Form.cb_sunrize_BA.Checked)
        ElseIf _dataForm.Name = "lb_sunset_time" Then
            Global_value.Set_Control_Time_Form.lb_sunset_calc.Text = sunCalc(Global_value.Set_Control_Time_Form.label_Sunset_D_4.Text, _dataForm.Text, Global_value.Set_Control_Time_Form.cb_sunset_BA.Checked)
        End If
    End Sub

    Sub MixTime_Setting()
        For i As Integer = 0 To 3
            _mixhourText(i) = Left(_mixControlTimeLabel(i).Text, 2)
            _mixminuteText(i) = Right(_mixControlTimeLabel(i).Text, 2)
            _mixTimeText(i) = _mixControlTimeLabel(i).Text
            _mixhour(i) = Convert.ToInt32(_mixhourText(i))
            _mixminute(i) = Convert.ToInt32(_mixminuteText(i))
        Next


    End Sub

    Sub MixTime_Increase()


        If _mixhour(_selectTime) = 23 Then

            If _mixminute(_selectTime) = 50 Then
                Return
            End If


        End If


        Dim max As Integer = Format(DateAdd("n", -10, _mixTimeText(3)), "HHmm") 'Convert.ToInt32(_mixTimeText(3).Replace(":", ""))  '종료 시각
        Dim time1Max As Integer = Format(DateAdd("n", -10, _mixTimeText(1)), "HHmm")
        Dim time2Max As Integer = Format(DateAdd("n", -10, _mixTimeText(2)), "HHmm")




        Dim time1 As Integer = Convert.ToInt32(_mixTimeText(0).Replace(":", ""))
        Dim time2 As Integer = Convert.ToInt32(_mixTimeText(1).Replace(":", ""))
        Dim time3 As Integer = Convert.ToInt32(_mixTimeText(2).Replace(":", ""))
        Dim time4 As Integer = Convert.ToInt32(_mixTimeText(3).Replace(":", ""))


        Dim Maxtime As Integer = Convert.ToInt32(_mixTimeText(2).Replace(":", ""))   '마지막 시작 시간




        If _selectTime <> 3 And max <= Maxtime Then
            Dim timer1 As Integer = Format(DateAdd("n", +30, _mixTimeText(0)), "HHmm")
            Dim timer2 As Integer = Format(DateAdd("n", +20, _mixTimeText(1)), "HHmm")

            If _selectTime = 0 And time4 <= timer1 Then
                Return
            End If

            If _selectTime = 1 And time4 <= timer2 Then
                Return
            End If

            If _selectTime = 2 Then
                Return
            End If
        End If





        If _mixminute(_selectTime) < 50 Then
            _mixminute(_selectTime) += 10
        Else
            _mixminute(_selectTime) = 0
            _mixhour(_selectTime) += 1
        End If






        If _selectTime <> 3 Then
            If time1Max <= time1 And _selectTime <> 1 Then
                If _mixminute(1) < 50 Then
                    _mixminute(1) += 10
                Else
                    _mixminute(1) = 0
                    _mixhour(1) += 1
                End If

            End If

            If time2Max <= time2 And _selectTime <> 2 Then
                If _mixminute(2) < 50 Then
                    _mixminute(2) += 10
                Else
                    _mixminute(2) = 0
                    _mixhour(2) += 1
                End If
            End If
        End If



        For j As Integer = 0 To 3
            If _mixminute(j) < 10 Then
                _mixminuteText(j) = "0" + _mixminute(j).ToString
            Else
                _mixminuteText(j) = _mixminute(j).ToString
            End If

            If _mixhour(j) < 10 Then
                _mixhourText(j) = "0" + _mixhour(j).ToString
            Else
                _mixhourText(j) = _mixhour(j).ToString
            End If



            _mixControlTimeLabel(j).Text = _mixhourText(j) + ":" + _mixminuteText(j)
            _mixTimeText(j) = _mixControlTimeLabel(j).Text

        Next



        '_dataForm.Text = _mixhourText(_selectTime) + ":" + _mixminuteText(_selectTime)
        ''_dataForm.Text = Format(DateAdd("n", +10, _TimeText), "HHmm").Insert(2, ":")
        '_mixTimeText(_selectTime) = _dataForm.Text





    End Sub

    Sub MixTime_Decrease()

        If _mixhour(_selectTime) = 0 Then
            If _mixminute(_selectTime) = 10 Then
                Return
            End If
        End If
        Dim max As Integer = Format(DateAdd("n", +10, _mixTimeText(0)), "HHmm") 'Convert.ToInt32(_mixTimeText(3).Replace(":", ""))  '종료 시각
        ' Dim time1Max As Integer = Format(DateAdd("n", -10, _mixTimeText(1)), "HHmm")
        ' Dim time2Max As Integer = Format(DateAdd("n", -10, _mixTimeText(2)), "HHmm")




        Dim time1 As Integer = Convert.ToInt32(_mixTimeText(0).Replace(":", ""))
        Dim time2 As Integer = Convert.ToInt32(_mixTimeText(1).Replace(":", ""))
        Dim time3 As Integer = Convert.ToInt32(_mixTimeText(2).Replace(":", ""))
        Dim time4 As Integer = Convert.ToInt32(_mixTimeText(3).Replace(":", ""))


        Dim Maxtime As Integer = Convert.ToInt32(_mixTimeText(1).Replace(":", ""))   '마지막 시작 시간





        If Global_value.Set_Control_Mix_Form.cb_sunStandard.Checked = True Then
            If _selectTime = 1 And Format(DateAdd("n", +10, _mixTimeText(0)), "HHmm") >= time2 Then
                Return
            ElseIf _selectTime = 2 And Format(DateAdd("n", +20, _mixTimeText(0)), "HHmm") >= time3 Then
                Return
            End If

        End If




        If _selectTime <> 0 And max >= Maxtime Then

            Dim timer1 As Integer = Format(DateAdd("n", -20, _mixTimeText(2)), "HHmm")
            Dim timer2 As Integer = Format(DateAdd("n", -30, _mixTimeText(3)), "HHmm")



            If _selectTime = 3 And time1 >= timer2 Then
                Return
            End If

            If _selectTime = 2 And time1 >= timer1 Then
                Return
            End If

            If _selectTime = 1 Then
                Return
            End If


        End If



        If _mixminute(_selectTime) > 0 Then
            _mixminute(_selectTime) -= 10
        Else
            _mixminute(_selectTime) = 50
            _mixhour(_selectTime) -= 1
        End If







        If Format(DateAdd("n", +10, _mixTimeText(2)), "HHmm") >= time4 And _selectTime = 3 Then
            If max >= Format(DateAdd("n", -10, _mixTimeText(2)), "HHmm") Then
            Else
                If _mixminute(2) > 0 Then
                    _mixminute(2) -= 10
                Else
                    _mixminute(2) = 50
                    _mixhour(2) -= 1
                End If
            End If
        End If


        If Format(DateAdd("n", +10, _mixTimeText(1)), "HHmm") >= time3 Then
            If max >= Format(DateAdd("n", 0, _mixTimeText(1)), "HHmm") Then
            Else
                If _selectTime = 2 Or _selectTime = 3 Then
                    If _mixminute(1) > 0 Then
                        _mixminute(1) -= 10
                    Else
                        _mixminute(1) = 50
                        _mixhour(1) -= 1
                    End If
                End If
            End If
            
        End If

      


        For j As Integer = 0 To 3
            If _mixminute(j) < 10 Then
                _mixminuteText(j) = "0" + _mixminute(j).ToString
            Else
                _mixminuteText(j) = _mixminute(j).ToString
            End If

            If _mixhour(j) < 10 Then
                _mixhourText(j) = "0" + _mixhour(j).ToString
            Else
                _mixhourText(j) = _mixhour(j).ToString
            End If



            _mixControlTimeLabel(j).Text = _mixhourText(j) + ":" + _mixminuteText(j)
            _mixTimeText(j) = _mixControlTimeLabel(j).Text

        Next













    End Sub


    Sub TimeControlTime_Setting()
        For i As Integer = 0 To 1
            _timeSettingHourText(i) = Left(_timeSettingLable(i).Text, 2)
            _timeSettingMinuteText(i) = Right(_timeSettingLable(i).Text, 2)
            _timeSettingText(i) = _timeSettingLable(i).Text
            _timeSettingHour(i) = Convert.ToInt32(_timeSettingHourText(i))
            _timeSettingMinute(i) = Convert.ToInt32(_timeSettingMinuteText(i))
        Next


    End Sub

    Sub TimeControlTime_Increase()


        If _timeSettingHour(_selectTime) = 23 Then

            If _timeSettingMinute(_selectTime) = 50 Then
                Return
            End If


        End If


     



        Dim time1 As Integer = Convert.ToInt32(_timeSettingText(0).Replace(":", ""))
        Dim time2 As Integer = Convert.ToInt32(_timeSettingText(1).Replace(":", ""))







        If _selectTime = 0 Then
            Dim timer1 As Integer = Format(DateAdd("n", +10, _timeSettingText(0)), "HHmm")


            If time2 <= timer1 Then
                Return
            End If

        End If


        If _timeSettingMinute(_selectTime) < 50 Then
            _timeSettingMinute(_selectTime) += 10
        Else
            _timeSettingMinute(_selectTime) = 0
            _timeSettingHour(_selectTime) += 1
        End If


        For j As Integer = 0 To 1
            If _timeSettingMinute(j) = 0 Then
                _timeSettingMinuteText(j) = "0" + _timeSettingMinute(j).ToString
            Else
                _timeSettingMinuteText(j) = _timeSettingMinute(j).ToString
            End If

            If _timeSettingHour(j) < 10 Then
                _timeSettingHourText(j) = "0" + _timeSettingHour(j).ToString
            Else
                _timeSettingHourText(j) = _timeSettingHour(j).ToString
            End If



            _timeSettingLable(j).Text = _timeSettingHourText(j) + ":" + _timeSettingMinuteText(j)
            _timeSettingText(j) = _timeSettingLable(j).Text

        Next



        '_dataForm.Text = _mixhourText(_selectTime) + ":" + _mixminuteText(_selectTime)
        ''_dataForm.Text = Format(DateAdd("n", +10, _TimeText), "HHmm").Insert(2, ":")
        '_mixTimeText(_selectTime) = _dataForm.Text





    End Sub

    Sub TimeControlTime_Decrease()

        If _timeSettingHour(_selectTime) = 0 Then
            If _timeSettingMinute(_selectTime) = 10 Then
                Return
            End If
        End If
        Dim max As Integer = Format(DateAdd("n", +10, _timeSettingText(0)), "HHmm") 'Convert.ToInt32(_mixTimeText(3).Replace(":", ""))  '종료 시각
        ' Dim time1Max As Integer = Format(DateAdd("n", -10, _mixTimeText(1)), "HHmm")
        ' Dim time2Max As Integer = Format(DateAdd("n", -10, _mixTimeText(2)), "HHmm")




        Dim time1 As Integer = Convert.ToInt32(_timeSettingText(0).Replace(":", ""))
        Dim time2 As Integer = Convert.ToInt32(_timeSettingText(1).Replace(":", ""))
    


        Dim Maxtime As Integer = Convert.ToInt32(_timeSettingText(1).Replace(":", ""))   '마지막 시작 시간



        If _selectTime = 1 Then

            Dim timer1 As Integer = Format(DateAdd("n", -10, _timeSettingText(1)), "HHmm")
          


            If time1 >= timer1 Then
                Return
            End If



           


        End If






        If _timeSettingMinute(_selectTime) > 0 Then
            _timeSettingMinute(_selectTime) -= 10
        Else
            _timeSettingMinute(_selectTime) = 50
            _timeSettingHour(_selectTime) -= 1
        End If


        'If Format(DateAdd("n", +10, _timeSettingText(4)), "HHmm") >= time6 And _selectTime = 5 Then
        '    If max >= Format(DateAdd("n", -30, _timeSettingText(4)), "HHmm") Then
        '    Else
        '        If _timeSettingMinute(4) > 0 Then
        '            _timeSettingMinute(4) -= 10
        '        Else
        '            _timeSettingMinute(4) = 50
        '            _timeSettingHour(4) -= 1
        '        End If
        '    End If
        'End If
        'If Format(DateAdd("n", +10, _timeSettingText(3)), "HHmm") >= time5 Then
        '    If max >= Format(DateAdd("n", -20, _timeSettingText(3)), "HHmm") Then
        '    Else
        '        If _selectTime = 4 Or _selectTime = 5 Then
        '            If _timeSettingMinute(3) > 0 Then
        '                _timeSettingMinute(3) -= 10
        '            Else
        '                _timeSettingMinute(3) = 50
        '                _timeSettingHour(3) -= 1
        '            End If
        '        End If
        '    End If
        'End If


        'If Format(DateAdd("n", +10, _timeSettingText(2)), "HHmm") >= time4 Then
        '    If max >= Format(DateAdd("n", -10, _timeSettingText(2)), "HHmm") Then
        '    Else
        '        If _selectTime = 3 Or _selectTime = 4 Or _selectTime = 5 Then
        '            If _timeSettingMinute(2) > 0 Then
        '                _timeSettingMinute(2) -= 10
        '            Else
        '                _timeSettingMinute(2) = 50
        '                _timeSettingHour(2) -= 1
        '            End If
        '        End If
        '    End If
        'End If


        'If Format(DateAdd("n", +10, _timeSettingText(1)), "HHmm") >= time3 Then
        '    If max >= Format(DateAdd("n", 0, _timeSettingText(1)), "HHmm") Then
        '    Else
        '        If _selectTime = 2 Or _selectTime = 3 Or _selectTime = 4 Or _selectTime = 5 Then
        '            If _timeSettingMinute(1) > 0 Then
        '                _timeSettingMinute(1) -= 10
        '            Else
        '                _timeSettingMinute(1) = 50
        '                _timeSettingHour(1) -= 1
        '            End If
        '        End If
        '    End If
        'End If

        

        For j As Integer = 0 To 1
            If _timeSettingMinute(j) = 0 Then
                _timeSettingMinuteText(j) = "0" + _timeSettingMinute(j).ToString
            Else
                _timeSettingMinuteText(j) = _timeSettingMinute(j).ToString
            End If

            If _timeSettingHour(j) < 10 Then
                _timeSettingHourText(j) = "0" + _timeSettingHour(j).ToString
            Else
                _timeSettingHourText(j) = _timeSettingHour(j).ToString
            End If



            _timeSettingLable(j).Text = _timeSettingHourText(j) + ":" + _timeSettingMinuteText(j)
            _timeSettingText(j) = _timeSettingLable(j).Text

        Next













    End Sub


    Sub SaveEvent()
        selectMsgBox = MsgBoxMenu.Save
        showForm = ShowMenu.save
        Dim form As Msg = New Msg
        msgForm = form
        msgForm.ShowDialog()
    End Sub

    Sub SaveErrorEvent()
        selectMsgBox = MsgBoxMenu.SupplyError
        showForm = ShowMenu.msg
        Dim form As Msg = New Msg
        msgForm = form
        msgForm.ShowDialog()
    End Sub

    Sub SetComlex1_UIDataSave()
        If _dataForm Is Nothing Then
            Return
        End If





        Select Case _dataForm.Name
            Case "label_sunRiseTime"
                label_SetComplex1_Sun_Local(0) = Convert.ToInt32(_dataForm.Text)
            Case "label_sunSetTime"
                label_SetComplex1_Sun_Local(1) = Convert.ToInt32(_dataForm.Text)
            Case "label_sTime1"
                label_SetComplex1_time1_Local(0) = _dataForm.Text
            Case "label_solar1"
                label_SetComplex1_time1_Local(2) = _dataForm.Text
            Case "label_wait_Min1"
                label_SetComplex1_time1_Local(3) = _dataForm.Text
            Case "label_maxMin1"
                label_SetComplex1_time1_Local(4) = _dataForm.Text
            Case "label_supply1"
                label_SetComplex1_time1_Local(5) = _dataForm.Text
            Case "label_sTime2"
                label_SetComplex1_time2_Local(0) = _dataForm.Text
            Case "label_solar2"
                label_SetComplex1_time2_Local(2) = _dataForm.Text
            Case "label_wait_Min2"
                label_SetComplex1_time2_Local(3) = _dataForm.Text
            Case "label_maxMin2"
                label_SetComplex1_time2_Local(4) = _dataForm.Text
            Case "label_supply2"
                label_SetComplex1_time2_Local(5) = _dataForm.Text
            Case "label_sTime3"
                label_SetComplex1_time3_Local(0) = _dataForm.Text
            Case "label_eTime3"
                label_SetComplex1_time3_Local(1) = _dataForm.Text
            Case "label_solar3"
                label_SetComplex1_time3_Local(2) = _dataForm.Text
            Case "label_wait_Min3"
                label_SetComplex1_time3_Local(3) = _dataForm.Text
            Case "label_maxMin3"
                label_SetComplex1_time3_Local(4) = _dataForm.Text
            Case "label_supply3"
                label_SetComplex1_time3_Local(5) = _dataForm.Text
                'Case "label_WindPower_C"
                '    label_solar_ECControl_CUi(zone, 0) = Convert.ToSingle(_dataForm.Text)
                'Case "label_solar_time_C"
                '    label_solar_ECControl_CUi(zone, 1) = Convert.ToSingle(_dataForm.Text)
                'Case "label_EC_C"
                '    label_solar_ECControl_CUi(zone, 2) = Convert.ToSingle(_dataForm.Text)
                'Case "label_WindPower_S"
                '    label_solar_ECControl_SUi(zone, 0) = Convert.ToSingle(_dataForm.Text)
                'Case "label_solar_time_S"
                '    label_solar_ECControl_SUi(zone, 1) = Convert.ToSingle(_dataForm.Text)
                'Case "label_EC_S"
                '    label_solar_ECControl_SUi(zone, 2) = Convert.ToSingle(_dataForm.Text)
                'Case "label_WatherBase_ECSetting_Value_1"
                '    label_WatherBase_ECSettingUi(zone, 0) = Convert.ToSingle(_dataForm.Text)
                'Case "label_WatherBase_EC_Value_1"
                '    label_WatherBase_ECSettingUi(zone, 1) = Convert.ToSingle(_dataForm.Text)
                'Case "label_WatherBase_Supply_Value_1"
                '    label_WatherBase_ECSettingUi(zone, 2) = Convert.ToSingle(_dataForm.Text)
                'Case "label_WatherBase_ECSetting_Value_2"
                '    label_WatherBase_ECSettingUi(zone, 3) = Convert.ToSingle(_dataForm.Text)
                'Case "label_WatherBase_EC_Value_2"
                '    label_WatherBase_ECSettingUi(zone, 4) = Convert.ToSingle(_dataForm.Text)
                'Case "label_WatherBase_Supply_Value_2"
                '    label_WatherBase_ECSettingUi(zone, 5) = Convert.ToSingle(_dataForm.Text)
                'Case "label_1Day_MAX_Supply"
                '    label_OneDay_MAX_SupplyUi(zone, 0) = Convert.ToSingle(_dataForm.Text)
                'Case "label_badge_Start_time_A"
                '    label_Badge_lowUi(zone, 0) = Convert.ToSingle(_dataForm.Text)
                'Case "label_badge_End_time_A"
                '    label_Badge_lowUi(zone, 1) = Convert.ToSingle(_dataForm.Text)
                'Case "label_badge_Base_Amount_A"
                '    label_Badge_lowUi(zone, 2) = Convert.ToSingle(_dataForm.Text)
                'Case "label_badge_Base_Amount_C"
                '    label_Badge_highUi(zone, 0) = Convert.ToSingle(_dataForm.Text)
                'Case "label_Suppluy_scale_D_C"
                '    label_Badge_highUi(zone, 1) = Convert.ToSingle(_dataForm.Text)
                'Case "label_badge_Temperature_MAX"
                '    label_Badge_TemperatureUi(zone, 0) = Convert.ToSingle(_dataForm.Text)
                'Case "label_badge_Temperature_Min"
                '    label_Badge_TemperatureUi(zone, 1) = Convert.ToSingle(_dataForm.Text)
                'Case "label_Supply_scale_T_C_MAX"
                '    label_Badge_TemperatureUi(zone, 2) = Convert.ToSingle(_dataForm.Text)
                'Case "label_Supply_scale_T_C_Min"
                '    label_Badge_TemperatureUi(zone, 3) = Convert.ToSingle(_dataForm.Text)
        End Select
    End Sub


    Sub SetComlex2_UIDataSave()
        If _dataForm Is Nothing Then
            Return
        End If





        Select Case _dataForm.Name
            Case "label_sunRiseTime"
                label_SetComplex2_Sun_Local(0) = Convert.ToInt32(_dataForm.Text)
            Case "label_sunSetTime"
                label_SetComplex2_Sun_Local(1) = Convert.ToInt32(_dataForm.Text)
            Case "label_sTime1"
                label_SetComplex2_time1_Local(0) = _dataForm.Text
            Case "label_solar1"
                label_SetComplex2_time1_Local(2) = _dataForm.Text
            Case "label_wait_Min1"
                label_SetComplex2_time1_Local(3) = _dataForm.Text
            Case "label_maxMin1"
                label_SetComplex2_time1_Local(4) = _dataForm.Text
            Case "label_supply1"
                label_SetComplex2_time1_Local(5) = _dataForm.Text
            Case "label_sTime2"
                label_SetComplex2_time2_Local(0) = _dataForm.Text
            Case "label_solar2"
                label_SetComplex2_time2_Local(2) = _dataForm.Text
            Case "label_wait_Min2"
                label_SetComplex2_time2_Local(3) = _dataForm.Text
            Case "label_maxMin2"
                label_SetComplex2_time2_Local(4) = _dataForm.Text
            Case "label_supply2"
                label_SetComplex2_time2_Local(5) = _dataForm.Text
            Case "label_sTime3"
                label_SetComplex2_time3_Local(0) = _dataForm.Text
            Case "label_eTime3"
                label_SetComplex2_time3_Local(1) = _dataForm.Text
            Case "label_solar3"
                label_SetComplex2_time3_Local(2) = _dataForm.Text
            Case "label_wait_Min3"
                label_SetComplex2_time3_Local(3) = _dataForm.Text
            Case "label_maxMin3"
                label_SetComplex2_time3_Local(4) = _dataForm.Text
            Case "label_supply3"
                label_SetComplex2_time3_Local(5) = _dataForm.Text
                'Case "label_WindPower_C"
                '    label_solar_ECControl_CUi(zone, 0) = Convert.ToSingle(_dataForm.Text)
                'Case "label_solar_time_C"
                '    label_solar_ECControl_CUi(zone, 1) = Convert.ToSingle(_dataForm.Text)
                'Case "label_EC_C"
                '    label_solar_ECControl_CUi(zone, 2) = Convert.ToSingle(_dataForm.Text)
                'Case "label_WindPower_S"
                '    label_solar_ECControl_SUi(zone, 0) = Convert.ToSingle(_dataForm.Text)
                'Case "label_solar_time_S"
                '    label_solar_ECControl_SUi(zone, 1) = Convert.ToSingle(_dataForm.Text)
                'Case "label_EC_S"
                '    label_solar_ECControl_SUi(zone, 2) = Convert.ToSingle(_dataForm.Text)
                'Case "label_WatherBase_ECSetting_Value_1"
                '    label_WatherBase_ECSettingUi(zone, 0) = Convert.ToSingle(_dataForm.Text)
                'Case "label_WatherBase_EC_Value_1"
                '    label_WatherBase_ECSettingUi(zone, 1) = Convert.ToSingle(_dataForm.Text)
                'Case "label_WatherBase_Supply_Value_1"
                '    label_WatherBase_ECSettingUi(zone, 2) = Convert.ToSingle(_dataForm.Text)
                'Case "label_WatherBase_ECSetting_Value_2"
                '    label_WatherBase_ECSettingUi(zone, 3) = Convert.ToSingle(_dataForm.Text)
                'Case "label_WatherBase_EC_Value_2"
                '    label_WatherBase_ECSettingUi(zone, 4) = Convert.ToSingle(_dataForm.Text)
                'Case "label_WatherBase_Supply_Value_2"
                '    label_WatherBase_ECSettingUi(zone, 5) = Convert.ToSingle(_dataForm.Text)
                'Case "label_1Day_MAX_Supply"
                '    label_OneDay_MAX_SupplyUi(zone, 0) = Convert.ToSingle(_dataForm.Text)
                'Case "label_badge_Start_time_A"
                '    label_Badge_lowUi(zone, 0) = Convert.ToSingle(_dataForm.Text)
                'Case "label_badge_End_time_A"
                '    label_Badge_lowUi(zone, 1) = Convert.ToSingle(_dataForm.Text)
                'Case "label_badge_Base_Amount_A"
                '    label_Badge_lowUi(zone, 2) = Convert.ToSingle(_dataForm.Text)
                'Case "label_badge_Base_Amount_C"
                '    label_Badge_highUi(zone, 0) = Convert.ToSingle(_dataForm.Text)
                'Case "label_Suppluy_scale_D_C"
                '    label_Badge_highUi(zone, 1) = Convert.ToSingle(_dataForm.Text)
                'Case "label_badge_Temperature_MAX"
                '    label_Badge_TemperatureUi(zone, 0) = Convert.ToSingle(_dataForm.Text)
                'Case "label_badge_Temperature_Min"
                '    label_Badge_TemperatureUi(zone, 1) = Convert.ToSingle(_dataForm.Text)
                'Case "label_Supply_scale_T_C_MAX"
                '    label_Badge_TemperatureUi(zone, 2) = Convert.ToSingle(_dataForm.Text)
                'Case "label_Supply_scale_T_C_Min"
                '    label_Badge_TemperatureUi(zone, 3) = Convert.ToSingle(_dataForm.Text)



        End Select




    End Sub


End Module



