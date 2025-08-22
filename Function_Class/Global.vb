Module Global_value
    Public DSP_CH As Integer = 0       '화면구분
    'Public Mainform As Main

    Dim form1 As New Set_Config '= New Set_Config()
    Dim form2 As New Set_Drive ' = New Set_Drive()
    Dim form3 As New Set_Control_Mix '= New Set_Control_Mix()
    Dim form4 As New Set_Control_Time ' = New Set_Control_Time()
    Dim form5 As New Set_Foilar '= New Set_Foilar()
    Dim form6 As New Explanation '= New Explanation()
    Dim form7 As New Data_Search
    'Public form1 As New Set_Config
    'Public form2 As New Set_Drive
    'Public form3 As New Set_Control_Mix
    'Public form4 As New Set_Control_Time
    'Public form5 As New Set_Foilar
    'Public form6 As New Explanation

    'Dim form1 As New Set_Config '= New Set_Config()
    'Dim form2 As New Set_Drive ' = New Set_Drive()
    'Dim form3 As New Set_Control_Mix '= New Set_Control_Mix()
    'Dim form4 As New Set_Control_Time ' = New Set_Control_Time()
    'Dim form5 As New Set_Foilar '= New Set_Foilar()
    'Dim form6 As New Explanation '= New Explanation()

    Public passwordForm As New PassWord '= New PassWord()
    Public passwordForm2 As New PassWord2 '= New PassWord2()
    Public msgForm As New Msg '= New Msg()




#Region "Set_Config 폼"
    Public Property Set_Config_Form() As Set_Config
        Get
            Return form1
        End Get
        Set(ByVal value As Set_Config)
            form1 = value
        End Set
    End Property

#End Region


#Region "Set_Drive 폼"
    Public Property Set_Drive_Form() As Set_Drive
        Get
            Return form2
        End Get
        Set(ByVal value As Set_Drive)
            form2 = value
        End Set
    End Property

#End Region

#Region "Set_Control_Mix 폼"
    Public Property Set_Control_Mix_Form() As Set_Control_Mix
        Get
            Return form3
        End Get
        Set(ByVal value As Set_Control_Mix)

        End Set
    End Property

#End Region

#Region "Set_Control_Time 폼"
    Public Property Set_Control_Time_Form() As Set_Control_Time
        Get
            Return form4
        End Get
        Set(ByVal value As Set_Control_Time)

        End Set
    End Property

#End Region

#Region "Screen_Saver 폼"
    Public Property Set_Foilar_Form() As Set_Foilar
        Get
            Return form5
        End Get
        Set(ByVal value As Set_Foilar)
            form5 = value

        End Set
    End Property

#End Region


#Region "Explanation 폼"
    Public Property Explanation_Form() As Explanation
        Get
            Return form6
        End Get
        Set(ByVal value As Explanation)
            form6 = value
        End Set
    End Property
#End Region


#Region "Explanation 폼"
    Public Property Data_Search_Form() As Data_Search
        Get
            Return form7
        End Get
        Set(ByVal value As Data_Search)

        End Set
    End Property
#End Region


    '#Region "일사량"
    '    Public Property Insolation() As Double
    '        Get
    '            Return insolationValue
    '        End Get
    '        Set(ByVal value As Double)
    '            insolationValue = value
    '        End Set
    '    End Property
    '#End Region

    '#Region "공급후누적 일사량"
    '    Public Property SupplyAfterinsolation() As Double
    '        Get
    '            Return supplyAfterinsolationValue
    '        End Get
    '        Set(ByVal value As Double)
    '            supplyAfterinsolationValue = value
    '        End Set
    '    End Property
    '#End Region

    '#Region "오늘누적 일사량"
    '    Public Property ToDayinsolation() As Double
    '        Get
    '            Return toDayinsolationValue
    '        End Get
    '        Set(ByVal value As Double)
    '            toDayinsolationValue = value
    '        End Set
    '    End Property
    '#End Region

    '#Region "정식후누적 일사량"
    '    Public Property JAfterinsolation() As Double
    '        Get
    '            Return jAfterinsolationValue
    '        End Get
    '        Set(ByVal value As Double)
    '            jAfterinsolationValue = value
    '        End Set
    '    End Property
    '#End Region



    '#Region "온도"
    '    Public Property Temperature() As Double
    '        Get
    '            Return temperatureValue
    '        End Get
    '        Set(ByVal value As Double)
    '            temperatureValue = value
    '        End Set
    '    End Property
    '#End Region

    '#Region "습도"
    '    Public Property Humidity() As Double
    '        Get
    '            Return humidityValue
    '        End Get
    '        Set(ByVal value As Double)
    '            humidityValue = value
    '        End Set
    '    End Property
    '#End Region

    '#Region "이산화탄소"
    '    Public Property Co2() As Double
    '        Get
    '            Return co2Value
    '        End Get
    '        Set(ByVal value As Double)
    '            co2Value = value
    '        End Set
    '    End Property
    '#End Region

    '#Region "설정 EC 값"
    '    Public Property SettingEC() As Double
    '        Get
    '            Return settingECValue
    '        End Get
    '        Set(ByVal value As Double)
    '            settingECValue = value
    '        End Set
    '    End Property
    '#End Region

    '#Region "현재 EC 값"
    '    Public Property EC() As Double
    '        Get
    '            Return ECValue
    '        End Get
    '        Set(ByVal value As Double)
    '            ECValue = value
    '        End Set
    '    End Property
    '#End Region

    '#Region "보조 EC 값"
    '    Public Property AssistEC() As Double
    '        Get
    '            Return assistECValue
    '        End Get
    '        Set(ByVal value As Double)
    '            assistECValue = value
    '        End Set
    '    End Property
    '#End Region

    '#Region "설정 pH 값"
    '    Public Property SettingpH() As Double
    '        Get
    '            Return settingpHValue
    '        End Get
    '        Set(ByVal value As Double)
    '            settingpHValue = value
    '        End Set
    '    End Property
    '#End Region

    '#Region "현재 pH 값"
    '    Public Property pH() As Double
    '        Get
    '            Return pHValue
    '        End Get
    '        Set(ByVal value As Double)
    '            pHValue = value
    '        End Set
    '    End Property
    '#End Region

    '#Region "보조 pH 값"
    '    Public Property AssistpH() As Double
    '        Get
    '            Return assistpHValue
    '        End Get
    '        Set(ByVal value As Double)
    '            assistpHValue = value
    '        End Set
    '    End Property
    '#End Region

    '#Region "오늘 공급횟수"
    '    Public Property ToDaySupplyCount()
    '        Get
    '            Return toDaySupplyCountValue
    '        End Get
    '        Set(ByVal value)
    '            toDaySupplyCountValue = value
    '        End Set
    '    End Property
    '#End Region

    '#Region "오늘 관수량"
    '    Public Property ToDaySupply()
    '        Get
    '            Return toDaySupplyValue
    '        End Get
    '        Set(ByVal value)
    '            toDaySupplyValue = value
    '        End Set
    '    End Property
    '#End Region

    '#Region "현재 분당유량"
    '    Public Property MinPerQuantity()
    '        Get
    '            Return minPerQuantityValue
    '        End Get
    '        Set(ByVal value)
    '            minPerQuantityValue = value
    '        End Set
    '    End Property
    '#End Region

    '#Region "양액교반기"
    '    Public Property Agitator()
    '        Get
    '            Return agitatorValue
    '        End Get
    '        Set(ByVal value)
    '            agitatorValue = value
    '        End Set
    '    End Property
    '#End Region



    '#Region "통신상태"
    '    Public Property CommonStatus() As Double
    '        Get
    '            Return commonStatusValue
    '        End Get
    '        Set(ByVal value As Double)
    '            commonStatusValue = value
    '        End Set
    '    End Property
    '#End Region

    '#Region "pH상태"
    '    Public Property PHStatus() As Double
    '        Get
    '            Return pHStatusValue
    '        End Get
    '        Set(ByVal value As Double)
    '            pHStatusValue = value
    '        End Set
    '    End Property
    '#End Region

    '#Region "설정일사"
    '    Public Property IsolationSetting() As Double
    '        Get
    '            Return insolationSettingValue
    '        End Get
    '        Set(ByVal value As Double)
    '            insolationSettingValue = value
    '        End Set
    '    End Property
    '#End Region

    '#Region "운전방식"
    '    Public Property DrivingMode() As Double
    '        Get
    '            Return drivingModeValue
    '        End Get
    '        Set(ByVal value As Double)
    '            drivingModeValue = value
    '        End Set
    '    End Property
    '#End Region

    '#Region "경과일수"
    '    Public Property DayCount() As Double
    '        Get
    '            Return dayCountValue
    '        End Get
    '        Set(ByVal value As Double)
    '            dayCountValue = value
    '        End Set
    '    End Property
    '#End Region

    '#Region "제어방식"
    '    Public Property ControlMode() As Double
    '        Get
    '            Return controlModeValue
    '        End Get
    '        Set(ByVal value As Double)
    '            controlModeValue = value
    '        End Set
    '    End Property
    '#End Region

    '#Region "관수총량"
    '    Public Property TotalWater() As Double
    '        Get
    '            Return totalWaterValue
    '        End Get
    '        Set(ByVal value As Double)
    '            totalWaterValue = value
    '        End Set
    '    End Property
    '#End Region

    '#Region "관수제한"
    '    Public Property LimitWater() As Double
    '        Get
    '            Return limitWaterValue
    '        End Get
    '        Set(ByVal value As Double)
    '            limitWaterValue = value
    '        End Set
    '    End Property
    '#End Region


    '#Region "배지환경온도"
    '    Public Property MediumTemp()
    '        Get
    '            Return mediumTempValue
    '        End Get
    '        Set(ByVal value)
    '            mediumTempValue = value
    '        End Set
    '    End Property
    '#End Region

    '#Region "배지환경 함수량"
    '    Public Property Moisture()
    '        Get
    '            Return moistureValue
    '        End Get
    '        Set(ByVal value)
    '            moistureValue = value
    '        End Set
    '    End Property

    '#End Region

    '#Region "배액환경 EC"
    '    Public Property OutEC()
    '        Get
    '            Return outECValue
    '        End Get
    '        Set(ByVal value)
    '            outECValue = value
    '        End Set
    '    End Property
    '#End Region

    '#Region "배액환경 pH"
    '    Public Property OutpH()
    '        Get
    '            Return outpHValue
    '        End Get
    '        Set(ByVal value)
    '            outpHValue = value
    '        End Set
    '    End Property
    '#End Region

    '#Region "배액환경 수량"
    '    Public Property OutWater()
    '        Get
    '            Return outWaterValue
    '        End Get
    '        Set(ByVal value)
    '            outWaterValue = value
    '        End Set
    '    End Property
    '#End Region




End Module

