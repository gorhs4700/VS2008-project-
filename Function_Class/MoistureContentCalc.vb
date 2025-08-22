Module MoistureContentCalc

    Public Sub MoistureCalc()
        '        MoistureConTent_MinSetting = Convert.ToInt32(Global_value.Set_Config_Form.label_minSetting.Text)

        Dim nowValue As Single = 0
        If radio_SetBase(12) = 1 Then 'tdr

            If Val(ZB_BUF(0)) - 460 < 0 Then
                nowValue = 0
            ElseIf Val(ZB_BUF(0)) - 460 > 1800 Then
                nowValue = 1000
            Else
                nowValue = Format((Val(ZB_BUF(0)) - 460) * 0.555, "#0")
            End If






            MoistureConTent_SenSer = nowValue   '현재 수분값
            Global_value.Set_Config_Form.label_NowSenSerValue.Text = MoistureConTent_SenSer
            MoistureConTent_Max = wt_int  ' ㅊ최대 수분값
            MoistureConTent_Min = MODULE1.ud_SensorCorrenction(6)  '최소 수분값
            ' MoistureConTent_Min = MoistureConTent_Max - MoistureConTent_MinSetting
        End If



        If cb_SetValve(1) = True And radio_SetBase(12) = 1 Then   '최대 수분값 자동갱신  

          

            'bbb = MoistureConTent_SenSer < MoistureConTent_Max - MoistureConTent_Min
            'MsgBox(MoistureConTent_SenSer + "/" + MoistureConTent_Max + "/" + MoistureConTent_Min)
            If (MoistureConTent_SenSer > MoistureConTent_Max) Then    ' 현재 수분 > 최대수분값
                If (MoistureConTent_Timer <> cur.min) Then     '30분체크 시작 + + + +
                    MoistureConTent_Count = MoistureConTent_Count + 1
                    MoistureConTent_Timer = cur.min
                End If
                If (MoistureConTent_Count = 15) Then
                    wt_int = MoistureConTent_SenSer ' 30분 넘으면 현재 수분이 최대 수분
                    MoistureConTent_Count = 0
                    ud_SensorCorrenction(1) = MoistureConTent_SenSer
                    Set_Config_Form.ud_MaxWatherValueSetting.Value = MoistureConTent_SenSer
                End If
            ElseIf (MoistureConTent_SenSer < MoistureConTent_Min) Then     '현재수분 < 최소 수분

                If (MoistureConTent_Timer <> cur.min) Then                    '15분 체크 +++++
                    MoistureConTent_Count = MoistureConTent_Count + 1
                    MoistureConTent_Timer = cur.min
                End If

                If (MoistureConTent_Count = 15) Then                    '15분 넘으면 최소 수분이 최대 수분
                    wt_int = MODULE1.ud_SensorCorrenction(6)
                    ud_SensorCorrenction(1) = MODULE1.ud_SensorCorrenction(6)
                    Set_Config_Form.ud_MaxWatherValueSetting.Value = MODULE1.ud_SensorCorrenction(6)
                    MODULE1.ud_SensorCorrenction(6) = MODULE1.ud_SensorCorrenction(6) - 10
                    Set_Config_Form.ud_MinWatherValueSetting.Value = MODULE1.ud_SensorCorrenction(6)
                    MoistureConTent_Count = 0
                End If
            Else

                MoistureConTent_Count = 0                      '아니면 끝
            End If

        End If




      

        If radio_SetBase(12) = 1 Then
            If MoistureConTent_SenSer >= MoistureConTent_Max Then

                Global_value.Set_Config_Form.label_NowMoistureConTent.Text = "99.9"
                wt_sv_A = 99.9
            ElseIf MoistureConTent_SenSer <= MoistureConTent_Min Then
                Global_value.Set_Config_Form.label_NowMoistureConTent.Text = "0"
                wt_sv_A = 0
            Else
                Global_value.Set_Config_Form.label_NowMoistureConTent.Text = Format(((MoistureConTent_SenSer - MoistureConTent_Min) / (MoistureConTent_Max - MoistureConTent_Min)) * 100, "#0.0")
                wt_sv_A = Format(((MoistureConTent_SenSer - MoistureConTent_Min) / (MoistureConTent_Max - MoistureConTent_Min)) * 100, "#0.0")
            End If
        ElseIf radio_SetBase(12) = 0 Then
            Global_value.Set_Config_Form.label_NowMoistureConTent.Text = ZB_BUF_EX_A(2)
            wt_sv_A = ZB_BUF_EX_A(2)
        End If

 
        'If cb_SetBase_B(2) = True Then
        '    wt_sv_B = ZB_BUF_EX_B(2)
        'End If




    End Sub



End Module
