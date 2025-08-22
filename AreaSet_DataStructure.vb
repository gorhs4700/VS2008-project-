Public Class AreaSet_DataStructure


    Dim _ecAline As Boolean
    Dim _ecBline As Boolean
    Dim _ecDline As Boolean
    Dim _ecEline As Boolean
    Dim _ecValue As Double

    Dim _phCline As Boolean
    Dim _phDline As Boolean
    Dim _phValue As Double


    Dim _supplyTime As Integer


    Dim _supplyPort As Integer
    Dim _oneSupply As Integer
    Dim _supplyAmount As Integer


    Dim _isReady As Boolean
    Dim _readyTime As Integer
    Dim _isOnlyWather As Boolean


    Dim _isWash As Boolean
    Dim _washTime As Integer
    Dim _washAmount As Integer
 


    
    


    Dim _label_ecValue As SmartX.SmartLabel
    Dim _cb_ec_aline As Boolean
    Dim _cb_ec_bline As Boolean
    Dim _cb_ec_dline As Boolean
    Dim _cb_ec_eline As Boolean
    Dim _ud_EC As Single

    Dim _label_phValue As SmartX.SmartLabel
    Dim _cb_ph_cline As Boolean
    Dim _cb_ph_dline As Boolean
    Dim _ud_Ph As Single


    Dim _label_supply As SmartX.SmartLabel

    Dim _ud_supplyTime As Integer
    Dim _ud_supplyAmout As Integer
    Dim _ud_supplyPort As Integer
    Dim _ud_oneSupply As Integer




    Dim _cb_isReady As Boolean
    Dim _ud_ReadyTime As Integer
    Dim _cb_isOnlyWather As Boolean


    Dim _cb_isWash As Boolean
    Dim _ud_WashTime As Integer
    Dim _ud_WashyAmount As Integer












    Sub New(ByRef ecAline As Boolean, _
            ByRef ecBline As Boolean, _
            ByRef ecDline As Boolean, _
            ByRef ecEline As Boolean, _
            ByRef ecValue As Double, _
            ByRef phCline As Boolean, _
            ByRef phDline As Boolean, _
            ByRef phValue As Double, _
            ByRef supplyTime As Integer, _
            ByRef supplyPort As Integer, _
            ByRef oneSupply As Integer, _
            ByRef supplyAmount As Integer, _
            ByRef isReady As Boolean, _
            ByRef readyTime As Integer, _
            ByRef isOnlyWather As Boolean, _
            ByRef isWash As Boolean, _
            ByRef washTime As Integer, _
            ByRef washAmount As Integer)



        _ecAline = ecAline
        _ecBline = ecBline
        _ecDline = ecDline
        _ecEline = ecEline
        _ecValue = ecValue
        _phCline = phCline
        _phDline = phDline
        _phValue = phValue
        _supplyTime = supplyTime
        _supplyPort = supplyPort
        _oneSupply = oneSupply
        _supplyAmount = supplyAmount
        _isReady = isReady
        _readyTime = readyTime
        _isOnlyWather = isOnlyWather
        _isWash = isWash
        _washTime = washTime
        _washAmount = washAmount





    End Sub


    Sub New(ByRef label_ecValue As SmartX.SmartLabel, _
            ByRef cb_ec_aline As Boolean, _
            ByRef cb_ec_bline As Boolean, _
            ByRef cb_ec_dline As Boolean, _
            ByRef cb_ec_eline As Boolean, _
            ByRef ud_EC As Single, _
            ByRef label_phValue As SmartX.SmartLabel, _
            ByRef cb_ph_cline As Boolean, _
            ByRef cb_ph_dline As Boolean, _
            ByRef ud_Ph As Single, _
            ByRef label_supply As SmartX.SmartLabel, _
            ByRef ud_supplyTime As Integer, _
            ByRef ud_supplyAmount As Integer, _
            ByRef ud_supplyPort As Integer, _
            ByRef ud_oneSupply As Integer, _
            ByRef cb_isReady As Boolean, _
            ByRef ud_ReadyTime As Integer, _
            ByRef cd_isOnlyWather As Boolean, _
            ByRef cb_isWash As Boolean, _
            ByRef ud_WashTime As Integer, _
            ByRef ud_WashAmount As Integer)

        _label_ecValue = label_ecValue
        _cb_ec_aline = cb_ec_aline
        _cb_ec_bline = cb_ec_bline
        _cb_ec_dline = cb_ec_dline
        _cb_ec_eline = cb_ec_eline
        _ud_EC = ud_EC
        _label_phValue = label_phValue
        _cb_ph_cline = cb_ph_cline
        _cb_ph_dline = cb_ph_dline
        _ud_Ph = ud_Ph
        _label_supply = label_supply
        _ud_supplyTime = ud_supplyTime
        _ud_supplyAmout = ud_supplyAmount
        _ud_supplyPort = ud_supplyPort
        _ud_oneSupply = ud_oneSupply
        _cb_isReady = cb_isReady
        _ud_ReadyTime = ud_ReadyTime
        _cb_isOnlyWather = cd_isOnlyWather
        _cb_isWash = cb_isWash
        _ud_WashTime = ud_WashTime
        _ud_WashyAmount = ud_WashAmount





    End Sub


    Public Property ECAline() As Boolean
        Get
            Return _ecAline
        End Get
        Set(ByVal value As Boolean)
            _ecAline = value
        End Set
    End Property

    Public Property ECBline() As Boolean
        Get
            Return _ecBline
        End Get
        Set(ByVal value As Boolean)
            _ecBline = value
        End Set
    End Property


    Public Property ECDline() As Boolean
        Get
            Return _ecDline
        End Get
        Set(ByVal value As Boolean)
            _ecDline = value
        End Set
    End Property


    Public Property ECEline() As Boolean
        Get
            Return _ecEline
        End Get
        Set(ByVal value As Boolean)
            _ecEline = value
        End Set
    End Property


    Public Property ECValue() As Double
        Get
            Return _ecValue
        End Get
        Set(ByVal value As Double)
            _ecValue = value
        End Set
    End Property

    Public Property PhCline() As Boolean
        Get
            Return _phCline
        End Get
        Set(ByVal value As Boolean)
            _phCline = value
        End Set
    End Property

    Public Property PhDline() As Boolean
        Get
            Return _phDline
        End Get
        Set(ByVal value As Boolean)
            _phDline = value
        End Set
    End Property

    Public Property PhValue() As Double
        Get
            Return _phValue
        End Get
        Set(ByVal value As Double)
            _phValue = value
        End Set
    End Property


    Public Property SupplyTime() As Integer
        Get
            Return _supplyTime
        End Get
        Set(ByVal value As Integer)
            _supplyTime = value
        End Set
    End Property

    Public Property SupplyPort() As Integer
        Get
            Return _supplyPort
        End Get
        Set(ByVal value As Integer)
            _supplyPort = value
        End Set
    End Property


    Public Property OneSupply() As Integer
        Get
            Return _oneSupply
        End Get
        Set(ByVal value As Integer)
            _oneSupply = value
        End Set
    End Property


    Public Property SupplyAmount() As Integer
        Get
            Return _supplyAmount
        End Get
        Set(ByVal value As Integer)
            _supplyAmount = value
        End Set
    End Property


    Public Property IsReady() As Boolean
        Get
            Return _isReady
        End Get
        Set(ByVal value As Boolean)
            _isReady = value
        End Set
    End Property

    Public Property ReadyTime() As Integer
        Get
            Return _readyTime
        End Get
        Set(ByVal value As Integer)
            _readyTime = value
        End Set
    End Property


    Public Property IsOnlyWather() As Boolean
        Get
            Return _isOnlyWather
        End Get
        Set(ByVal value As Boolean)
            _isOnlyWather = value
        End Set
    End Property


    Public Property IsWash() As Boolean
        Get
            Return _isWash
        End Get
        Set(ByVal value As Boolean)
            _isWash = value
        End Set
    End Property

    Public Property WashTime() As Integer
        Get
            Return _washTime
        End Get
        Set(ByVal value As Integer)
            _washTime = value
        End Set
    End Property

    Public Property WashAmount() As Integer
        Get
            Return _washAmount
        End Get
        Set(ByVal value As Integer)
            _washAmount = value
        End Set
    End Property


    Public Property Label_ecValue() As SmartX.SmartLabel
        Get
            Return _label_ecValue
        End Get
        Set(ByVal value As SmartX.SmartLabel)
            _label_ecValue = value
        End Set
    End Property

    Public Property Cb_ec_aline() As Boolean
        Get
            Return _cb_ec_aline
        End Get
        Set(ByVal value As Boolean)
            _cb_ec_aline = value
        End Set
    End Property

    Public Property Cb_ec_bline() As Boolean
        Get
            Return _cb_ec_bline
        End Get
        Set(ByVal value As Boolean)
            _cb_ec_bline = value
        End Set
    End Property

    Public Property Cb_ec_dline() As Boolean
        Get
            Return _cb_ec_dline
        End Get
        Set(ByVal value As Boolean)
            _cb_ec_dline = value
        End Set
    End Property

    Public Property Cb_ec_eline() As Boolean
        Get
            Return _cb_ec_eline
        End Get
        Set(ByVal value As Boolean)
            _cb_ec_eline = value
        End Set
    End Property

    Public Property Ud_EC() As Single
        Get
            Return _ud_EC
        End Get
        Set(ByVal value As Single)
            _ud_EC = value
        End Set
    End Property

    Public Property Label_phValue() As SmartX.SmartLabel
        Get
            Return _label_phValue
        End Get
        Set(ByVal value As SmartX.SmartLabel)
            _label_phValue = value
        End Set
    End Property

    Public Property Cb_ph_Cline() As Boolean
        Get
            Return _cb_ph_cline
        End Get
        Set(ByVal value As Boolean)
            _cb_ph_cline = value
        End Set
    End Property

    Public Property Cb_ph_Dline() As Boolean
        Get
            Return _cb_ph_dline
        End Get
        Set(ByVal value As Boolean)
            _cb_ph_dline = value
        End Set
    End Property

    Public Property Ud_Ph() As Single
        Get
            Return _ud_Ph
        End Get
        Set(ByVal value As Single)
            _ud_Ph = value
        End Set
    End Property


    Public Property Label_supply() As SmartX.SmartLabel
        Get
            Return _label_supply
        End Get
        Set(ByVal value As SmartX.SmartLabel)
            _label_supply = value
        End Set
    End Property

    Public Property Ud_supplyTime() As Integer
        Get
            Return _ud_supplyTime
        End Get
        Set(ByVal value As Integer)
            _ud_supplyTime = value
        End Set
    End Property

    Public Property Ud_supplyAmount() As Integer
        Get
            Return _ud_supplyAmout
        End Get
        Set(ByVal value As Integer)
            _ud_supplyAmout = value
        End Set
    End Property

    Public Property Ud_supplyPort() As Integer
        Get
            Return _ud_supplyPort
        End Get
        Set(ByVal value As Integer)
            _ud_supplyPort = value
        End Set
    End Property

    Public Property Ud_oneSupply() As Integer
        Get
            Return _ud_oneSupply
        End Get
        Set(ByVal value As Integer)
            _ud_oneSupply = value
        End Set
    End Property





    Public Property Cb_isReady() As Boolean
        Get
            Return _cb_isReady
        End Get
        Set(ByVal value As Boolean)
            _cb_isReady = value
        End Set
    End Property

    Public Property Ud_ReadyTime() As Integer
        Get
            Return _ud_ReadyTime
        End Get
        Set(ByVal value As Integer)
            _ud_ReadyTime = value
        End Set
    End Property

    Public Property Cb_isOnlyWather() As Boolean
        Get
            Return _cb_isOnlyWather
        End Get
        Set(ByVal value As Boolean)
            _cb_isOnlyWather = value
        End Set
    End Property



    Public Property Cb_isWash() As Boolean
        Get
            Return _cb_isWash
        End Get
        Set(ByVal value As Boolean)
            _cb_isWash = value
        End Set
    End Property

    Public Property Ud_WashTime() As Integer
        Get
            Return _ud_WashTime
        End Get
        Set(ByVal value As Integer)
            _ud_WashTime = value
        End Set
    End Property


    Public Property Ud_WashAmount() As Integer
        Get
            Return _ud_WashyAmount
        End Get
        Set(ByVal value As Integer)
            _ud_WashyAmount = value
        End Set
    End Property


End Class
