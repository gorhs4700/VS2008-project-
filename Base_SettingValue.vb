Public Module Base_SettingValue
    Dim areaSettingValue As Boolean

    Dim area2_1Value As Integer
    Dim area2_2Value As Integer
    Dim aLine As LineType
    Dim bLine As LineType
    Dim cLine As LineType
    Dim dLine As LineType
    Dim eLine As LineType





    Enum LineType
        ec = 0
        ph = 1
        Etc = 2
        notUsed = 3
    End Enum

    Public Function areaCount() As Integer
        If MODULE1.cb_SetBaseAreaControl = False Then
            Return area2_1Value
        Else
            Return area2_1Value + area2_2Value

        End If
    End Function


    Public Property AreaSetting()
        Get
            Return areaSettingValue
        End Get
        Set(ByVal value)
            areaSettingValue = value
        End Set
    End Property




    Public Property Area2() As Integer
        Get
            Return area2_1Value
        End Get
        Set(ByVal value As Integer)
            area2_1Value = value
        End Set
    End Property

    Public Property Area3() As Integer
        Get
            Return area2_2Value
        End Get
        Set(ByVal value As Integer)
            area2_2Value = value
        End Set
    End Property

    Public Property ALineValue() As LineType
        Get
            Return aLine
        End Get
        Set(ByVal value As LineType)
            aLine = value
        End Set
    End Property

    Public Property BLineValue() As LineType
        Get
            Return bLine
        End Get
        Set(ByVal value As LineType)
            bLine = value
        End Set
    End Property



    Public Property CLineValue() As LineType
        Get
            Return cLine
        End Get
        Set(ByVal value As LineType)
            cLine = value
        End Set
    End Property



    Public Property DLineValue() As LineType
        Get
            Return dLine
        End Get
        Set(ByVal value As LineType)
            dLine = value
        End Set
    End Property


    Public Property ELineValue() As LineType
        Get
            Return eLine
        End Get
        Set(ByVal value As LineType)
            eLine = value
        End Set
    End Property




End Module
