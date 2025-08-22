Imports DataComm
Imports System.Net
Imports System.Text

Public Module Set_Drive_Event

    Dim dataPointList As Dictionary(Of String, Integer) = New Dictionary(Of String, Integer)
    Dim dataList() As String
    Dim _dataform As Set_Drive








    Sub DataLoad(ByVal form As Set_Drive, ByVal data() As String)

        _dataform = form
        dataList = data


        Try

       





            _dataform.cb_todayWatherStopSetting.Checked = Convert.ToBoolean(intChange(dataList(4)))  '그룹분리제어 체크
            If _dataform.cb_todayWatherStopSetting.Checked = True Then
                cb_todayWatherStop = 1
                sev_power(Main)
                today_watherStopBit = 5
                sev_arm2(Main)

                soket_main_ebt = 7
            Else
                cb_todayWatherStop = 0
                sev_power(Main)
                main_ebt = "공급 대기중"
                soket_main_ebt = 0
                today_watherStopBit = 6
                sev_arm2(Main)
                today_watherStopBit = 0
                soket_main_ebt = 0
            End If





        

            PageMove(PageView.DriveMenu)
            Viewer_SendToServer2("#SR" + "," + deviceIp + "," + "X" + my_id & "," + "#RO" + "," + "#D0" + "," + "1" + "," + "$")
        Catch ex As Exception
            Viewer_SendToServer2("#SR" + "," + deviceIp + "," + "X" + my_id & "," + "#RO" + "," + "#D0" + "," + "2" + "," + "$")
            loadError = loadError & ",s1"
        End Try





    End Sub

   
    Sub Radio_Check(ByRef radiobtn As SmartX.SmartRadioButton, ByRef isCheck As Boolean)

        If isCheck = True Then
            radiobtn.Checked = True

        End If

    End Sub
    Function intChange(ByRef data As Integer)

        If data = Nothing Then
            Return 0
        Else
            Return Convert.ToInt32(data)
        End If


    End Function

    Sub DataSave(ByVal form As Set_Drive, ByRef code As String)
        Dim s_msg As String



        _dataform = form

        s_msg = SendDataSetting(code)

        Viewer_send(s_msg)



    End Sub



    Function SendDataSetting(ByRef code As String)
        Dim sendData As String
        sendData = code & ","
        sendData += deviceIp & ","
        sendData += "X" + my_id & ","
        sendData += "#RC" & ","
        sendData += "#D0" & ","
        sendData += Convert.ToInt32(_dataform.cb_todayWatherStopSetting.Checked) & ","






        Return sendData
    End Function

End Module



