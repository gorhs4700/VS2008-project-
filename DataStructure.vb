Public Class DataStructure
    
    Dim _dataStartPoint As Integer
    Dim _dataEndPoint As Integer


    Sub New(ByVal dataStartPoint As Integer, ByVal dataEndPoint As Integer)
        _dataStartPoint = dataStartPoint
        _dataEndPoint = dataEndPoint
    End Sub


    


    Public ReadOnly Property DataStartPoint() As Integer
        Get
            Return _dataStartPoint
        End Get

    End Property


    Public ReadOnly Property DataEndPoint() As Integer
        Get
            Return _dataEndPoint
        End Get

    End Property


End Class
