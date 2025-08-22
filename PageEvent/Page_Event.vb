Imports DataComm
Imports System.Net
Imports System.Text

Public Module Page_Event

    Dim dataPointList As Dictionary(Of String, Integer) = New Dictionary(Of String, Integer)
    Dim dataList() As String
    Dim _dataform As Set_Config








    Sub DataLoad(ByVal data() As String)





        Try
            PageMove(Convert.ToInt32(data(4)))

        Catch ex As Exception
            loadError = loadError & ",page"
        End Try





    End Sub

 
   
  

    Sub DataSave(ByRef pagenum As Integer)
        Dim s_msg As String





        s_msg = SendDataSetting(pagenum)

        cc_send(s_msg)



    End Sub



    Function SendDataSetting(ByRef num As Integer)
        Dim sendData As String
        sendData = "#" & "SR" & ","
        sendData += deviceIp & ","
        sendData += "X" + my_id & ","
        sendData += "#RC" & ","
        sendData += "#Page" & ","



        sendData += num.ToString & ","




        '     sendData += _dataform.label_deviceGateWay.Text & "," ' 배액환경센서 노드" 추후추가


        Return sendData
    End Function

End Module



