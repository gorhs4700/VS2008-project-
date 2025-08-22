Module AreaSet_Funtion

    ' Dim areaSetDataList As Dictionary(Of String, AreaSet_DataStructure) = New Dictionary(Of String, AreaSet_DataStructure)
    Dim controlList As Dictionary(Of String, AreaSet_DataStructure) = New Dictionary(Of String, AreaSet_DataStructure)
    Dim areaPoint As Integer = 0
    Dim areaPosition As Integer = 0

    Dim isSupplySetting As Boolean = False

    Dim _formData As Set_Drive

    Public Property AreaPositionValue() As Integer
        Get
            Return areaPosition
        End Get
        Set(ByVal value As Integer)
            areaPosition = value
        End Set
    End Property

    Public ReadOnly Property ControlListValue() As Dictionary(Of String, AreaSet_DataStructure)
        Get
            Return controlList
        End Get
    End Property

    'Public ReadOnly Property AreaSetDataListValue() As Dictionary(Of String, AreaSet_DataStructure)
    '    Get
    '        Return areaSetDataList
    '    End Get
    'End Property

    Public Property SupplySettin() As Boolean
        Get
            Return isSupplySetting
        End Get
        Set(ByVal value As Boolean)
            isSupplySetting = value
        End Set
    End Property


    Sub Init(ByRef formData As Set_Drive)

        _formData = formData

  
        AreaSetDataInit()
        ControlInit()




    End Sub

    Sub AreaSetDataInit()
        MODULE1.areaSetDataList.Add("Area1", New AreaSet_DataStructure(Convert.ToBoolean(_formData.cb_ec_ALine_Check.Checked), _
                                                         Convert.ToBoolean(_formData.cb_ec_BLine_Check.Checked), _
                                                         Convert.ToBoolean(_formData.cb_ph_DLine_Check.Checked), _
                                                         Convert.ToBoolean(_formData.cb_ec_ELine_Check.Checked), _
                                                         Convert.ToDouble(_formData.label_EC_area1.Text), _
                                                         Convert.ToBoolean(_formData.cb_ph_CLine_Check.Checked), _
                                                         Convert.ToBoolean(_formData.cb_ec_DLine_Check.Checked), _
                                                         Convert.ToDouble(_formData.label_pH_area1.Text), _
                                                         Convert.ToInt32(_formData.label_Supply_area1.Text), _
                                                         _formData.ud_SupplySetting_PortCount.Value, _
                                                         _formData.ud_SupplySetting_OneSupply.Value, _
                                                        _formData.ud_SupplySetting_AllAreaSupply.Value, _
                                                        Convert.ToBoolean(_formData.cb_ReadyTime.Checked), _
                                                        Convert.ToInt32(_formData.ud_ReadyTime.Value), _
                                                        0, _
                                                        Convert.ToBoolean(_formData.cb_Wash.Checked), _
                                                        Convert.ToInt32(_formData.ud_WashTime.Value), _
                                                        Convert.ToInt32(_formData.ud_WashAmount.Value)))






        MODULE1.areaSetDataList.Add("Area2", New AreaSet_DataStructure(Convert.ToBoolean(_formData.cb_ec_ALine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ec_BLine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ph_DLine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ec_ELine_Check.Checked), _
                                                               Convert.ToDouble(_formData.label_EC_area2.Text), _
                                                               Convert.ToBoolean(_formData.cb_ph_CLine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ec_DLine_Check.Checked), _
                                                               Convert.ToDouble(_formData.label_pH_area2.Text), _
                                                               Convert.ToInt32(_formData.label_Supply_area2.Text), _
                                                               _formData.ud_SupplySetting_PortCount.Value, _
                                                               _formData.ud_SupplySetting_OneSupply.Value, _
                                                              _formData.ud_SupplySetting_AllAreaSupply.Value, _
                                                              Convert.ToBoolean(_formData.cb_ReadyTime.Checked), _
                                                              Convert.ToInt32(_formData.ud_ReadyTime.Value), _
                                                              0, _
                                                              Convert.ToBoolean(_formData.cb_Wash.Checked), _
                                                                  Convert.ToInt32(_formData.ud_WashTime.Value), _
                                                        Convert.ToInt32(_formData.ud_WashAmount.Value)))
                                                           


        MODULE1.areaSetDataList.Add("Area3", New AreaSet_DataStructure(Convert.ToBoolean(_formData.cb_ec_ALine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ec_BLine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ph_DLine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ec_ELine_Check.Checked), _
                                                               Convert.ToDouble(_formData.label_EC_area3.Text), _
                                                               Convert.ToBoolean(_formData.cb_ph_CLine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ec_DLine_Check.Checked), _
                                                               Convert.ToDouble(_formData.label_pH_area3.Text), _
                                                               Convert.ToInt32(_formData.label_Supply_area3.Text), _
                                                               _formData.ud_SupplySetting_PortCount.Value, _
                                                               _formData.ud_SupplySetting_OneSupply.Value, _
                                                              _formData.ud_SupplySetting_AllAreaSupply.Value, _
                                                              Convert.ToBoolean(_formData.cb_ReadyTime.Checked), _
                                                              Convert.ToInt32(_formData.ud_ReadyTime.Value), _
                                                              0, _
                                                              Convert.ToBoolean(_formData.cb_Wash.Checked), _
                                                                  Convert.ToInt32(_formData.ud_WashTime.Value), _
                                                        Convert.ToInt32(_formData.ud_WashAmount.Value)))



        MODULE1.areaSetDataList.Add("Area4", New AreaSet_DataStructure(Convert.ToBoolean(_formData.cb_ec_ALine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ec_BLine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ph_DLine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ec_ELine_Check.Checked), _
                                                               Convert.ToDouble(_formData.label_EC_area4.Text), _
                                                               Convert.ToBoolean(_formData.cb_ph_CLine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ec_DLine_Check.Checked), _
                                                               Convert.ToDouble(_formData.label_pH_area4.Text), _
                                                               Convert.ToInt32(_formData.label_Supply_area4.Text), _
                                                               _formData.ud_SupplySetting_PortCount.Value, _
                                                               _formData.ud_SupplySetting_OneSupply.Value, _
                                                              _formData.ud_SupplySetting_AllAreaSupply.Value, _
                                                              Convert.ToBoolean(_formData.cb_ReadyTime.Checked), _
                                                              Convert.ToInt32(_formData.ud_ReadyTime.Value), _
                                                              0, _
                                                              Convert.ToBoolean(_formData.cb_Wash.Checked), _
                                                                 Convert.ToInt32(_formData.ud_WashTime.Value), _
                                                        Convert.ToInt32(_formData.ud_WashAmount.Value)))


        MODULE1.areaSetDataList.Add("Area5", New AreaSet_DataStructure(Convert.ToBoolean(_formData.cb_ec_ALine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ec_BLine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ph_DLine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ec_ELine_Check.Checked), _
                                                               Convert.ToDouble(_formData.label_EC_area5.Text), _
                                                               Convert.ToBoolean(_formData.cb_ph_CLine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ec_DLine_Check.Checked), _
                                                               Convert.ToDouble(_formData.label_pH_area5.Text), _
                                                               Convert.ToInt32(_formData.label_Supply_area5.Text), _
                                                               _formData.ud_SupplySetting_PortCount.Value, _
                                                               _formData.ud_SupplySetting_OneSupply.Value, _
                                                              _formData.ud_SupplySetting_AllAreaSupply.Value, _
                                                              Convert.ToBoolean(_formData.cb_ReadyTime.Checked), _
                                                              Convert.ToInt32(_formData.ud_ReadyTime.Value), _
                                                             0, _
                                                              Convert.ToBoolean(_formData.cb_Wash.Checked), _
                                                                  Convert.ToInt32(_formData.ud_WashTime.Value), _
                                                        Convert.ToInt32(_formData.ud_WashAmount.Value)))


        MODULE1.areaSetDataList.Add("Area6", New AreaSet_DataStructure(Convert.ToBoolean(_formData.cb_ec_ALine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ec_BLine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ph_DLine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ec_ELine_Check.Checked), _
                                                               Convert.ToDouble(_formData.label_EC_area6.Text), _
                                                               Convert.ToBoolean(_formData.cb_ph_CLine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ec_DLine_Check.Checked), _
                                                               Convert.ToDouble(_formData.label_pH_area6.Text), _
                                                               Convert.ToInt32(_formData.label_Supply_area6.Text), _
                                                               _formData.ud_SupplySetting_PortCount.Value, _
                                                               _formData.ud_SupplySetting_OneSupply.Value, _
                                                              _formData.ud_SupplySetting_AllAreaSupply.Value, _
                                                              Convert.ToBoolean(_formData.cb_ReadyTime.Checked), _
                                                              Convert.ToInt32(_formData.ud_ReadyTime.Value), _
                                                              0, _
                                                              Convert.ToBoolean(_formData.cb_Wash.Checked), _
                                                                  Convert.ToInt32(_formData.ud_WashTime.Value), _
                                                        Convert.ToInt32(_formData.ud_WashAmount.Value)))


        MODULE1.areaSetDataList.Add("Area7", New AreaSet_DataStructure(Convert.ToBoolean(_formData.cb_ec_ALine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ec_BLine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ph_DLine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ec_ELine_Check.Checked), _
                                                               Convert.ToDouble(_formData.label_EC_area7.Text), _
                                                               Convert.ToBoolean(_formData.cb_ph_CLine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ec_DLine_Check.Checked), _
                                                               Convert.ToDouble(_formData.label_pH_area7.Text), _
                                                               Convert.ToInt32(_formData.label_Supply_area7.Text), _
                                                               _formData.ud_SupplySetting_PortCount.Value, _
                                                               _formData.ud_SupplySetting_OneSupply.Value, _
                                                              _formData.ud_SupplySetting_AllAreaSupply.Value, _
                                                              Convert.ToBoolean(_formData.cb_ReadyTime.Checked), _
                                                              Convert.ToInt32(_formData.ud_ReadyTime.Value), _
                                                              0, _
                                                              Convert.ToBoolean(_formData.cb_Wash.Checked), _
                                                                 Convert.ToInt32(_formData.ud_WashTime.Value), _
                                                        Convert.ToInt32(_formData.ud_WashAmount.Value)))

        MODULE1.areaSetDataList.Add("Area8", New AreaSet_DataStructure(Convert.ToBoolean(_formData.cb_ec_ALine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ec_BLine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ph_DLine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ec_ELine_Check.Checked), _
                                                               Convert.ToDouble(_formData.label_EC_area8.Text), _
                                                               Convert.ToBoolean(_formData.cb_ph_CLine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ec_DLine_Check.Checked), _
                                                               Convert.ToDouble(_formData.label_pH_area8.Text), _
                                                               Convert.ToInt32(_formData.label_Supply_area8.Text), _
                                                               _formData.ud_SupplySetting_PortCount.Value, _
                                                               _formData.ud_SupplySetting_OneSupply.Value, _
                                                              _formData.ud_SupplySetting_AllAreaSupply.Value, _
                                                              Convert.ToBoolean(_formData.cb_ReadyTime.Checked), _
                                                              Convert.ToInt32(_formData.ud_ReadyTime.Value), _
                                                              0, _
                                                              Convert.ToBoolean(_formData.cb_Wash.Checked), _
                                                                  Convert.ToInt32(_formData.ud_WashTime.Value), _
                                                        Convert.ToInt32(_formData.ud_WashAmount.Value)))

        MODULE1.areaSetDataList.Add("Area9", New AreaSet_DataStructure(Convert.ToBoolean(_formData.cb_ec_ALine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ec_BLine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ph_DLine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ec_ELine_Check.Checked), _
                                                               Convert.ToDouble(_formData.label_EC_area9.Text), _
                                                               Convert.ToBoolean(_formData.cb_ph_CLine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ec_DLine_Check.Checked), _
                                                               Convert.ToDouble(_formData.label_pH_area9.Text), _
                                                               Convert.ToInt32(_formData.label_Supply_area9.Text), _
                                                               _formData.ud_SupplySetting_PortCount.Value, _
                                                               _formData.ud_SupplySetting_OneSupply.Value, _
                                                              _formData.ud_SupplySetting_AllAreaSupply.Value, _
                                                              Convert.ToBoolean(_formData.cb_ReadyTime.Checked), _
                                                              Convert.ToInt32(_formData.ud_ReadyTime.Value), _
                                                              0, _
                                                              Convert.ToBoolean(_formData.cb_Wash.Checked), _
                                                                  Convert.ToInt32(_formData.ud_WashTime.Value), _
                                                        Convert.ToInt32(_formData.ud_WashAmount.Value)))

        MODULE1.areaSetDataList.Add("Area10", New AreaSet_DataStructure(Convert.ToBoolean(_formData.cb_ec_ALine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ec_BLine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ph_DLine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ec_ELine_Check.Checked), _
                                                               Convert.ToDouble(_formData.label_EC_area10.Text), _
                                                               Convert.ToBoolean(_formData.cb_ph_CLine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ec_DLine_Check.Checked), _
                                                               Convert.ToDouble(_formData.label_pH_area10.Text), _
                                                               Convert.ToInt32(_formData.label_Supply_area10.Text), _
                                                               _formData.ud_SupplySetting_PortCount.Value, _
                                                               _formData.ud_SupplySetting_OneSupply.Value, _
                                                              _formData.ud_SupplySetting_AllAreaSupply.Value, _
                                                              Convert.ToBoolean(_formData.cb_ReadyTime.Checked), _
                                                              Convert.ToInt32(_formData.ud_ReadyTime.Value), _
                                                              0, _
                                                              Convert.ToBoolean(_formData.cb_Wash.Checked), _
                                                                  Convert.ToInt32(_formData.ud_WashTime.Value), _
                                                        Convert.ToInt32(_formData.ud_WashAmount.Value)))


        MODULE1.areaSetDataList.Add("Area11", New AreaSet_DataStructure(Convert.ToBoolean(_formData.cb_ec_ALine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ec_BLine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ph_DLine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ec_ELine_Check.Checked), _
                                                               Convert.ToDouble(_formData.label_EC_area11.Text), _
                                                               Convert.ToBoolean(_formData.cb_ph_CLine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ec_DLine_Check.Checked), _
                                                               Convert.ToDouble(_formData.label_pH_area11.Text), _
                                                               Convert.ToInt32(_formData.label_Supply_area11.Text), _
                                                               _formData.ud_SupplySetting_PortCount.Value, _
                                                               _formData.ud_SupplySetting_OneSupply.Value, _
                                                              _formData.ud_SupplySetting_AllAreaSupply.Value, _
                                                              Convert.ToBoolean(_formData.cb_ReadyTime.Checked), _
                                                              Convert.ToInt32(_formData.ud_ReadyTime.Value), _
                                                              0, _
                                                              Convert.ToBoolean(_formData.cb_Wash.Checked), _
                                                                  Convert.ToInt32(_formData.ud_WashTime.Value), _
                                                        Convert.ToInt32(_formData.ud_WashAmount.Value)))


        MODULE1.areaSetDataList.Add("Area12", New AreaSet_DataStructure(Convert.ToBoolean(_formData.cb_ec_ALine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ec_BLine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ph_DLine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ec_ELine_Check.Checked), _
                                                               Convert.ToDouble(_formData.label_EC_area12.Text), _
                                                               Convert.ToBoolean(_formData.cb_ph_CLine_Check.Checked), _
                                                               Convert.ToBoolean(_formData.cb_ec_DLine_Check.Checked), _
                                                               Convert.ToDouble(_formData.label_pH_area12.Text), _
                                                               Convert.ToInt32(_formData.label_Supply_area12.Text), _
                                                               _formData.ud_SupplySetting_PortCount.Value, _
                                                               _formData.ud_SupplySetting_OneSupply.Value, _
                                                              _formData.ud_SupplySetting_AllAreaSupply.Value, _
                                                              Convert.ToBoolean(_formData.cb_ReadyTime.Checked), _
                                                              Convert.ToInt32(_formData.ud_ReadyTime.Value), _
                                                              0, _
                                                              Convert.ToBoolean(_formData.cb_Wash.Checked), _
                                                                  Convert.ToInt32(_formData.ud_WashTime.Value), _
                                                        Convert.ToInt32(_formData.ud_WashAmount.Value)))





        '_formData.innerForm_AreaSet.BackImage = My.Resources.img_AreaSet1

        '        DisplayChangeSetting(False)

        


        areaPoint = 0
    End Sub

    Sub ControlInit()
        controlList.Add("Area1", New AreaSet_DataStructure(_formData.label_EC_area1, _
                                                            Convert.ToBoolean(_formData.cb_ec_ALine_Check.Checked), _
                                                            Convert.ToBoolean(_formData.cb_ec_BLine_Check.Checked), _
                                                           Convert.ToBoolean(_formData.cb_ph_DLine_Check.Checked), _
                                                            Convert.ToBoolean(_formData.cb_ec_ELine_Check.Checked), _
                                                            _formData.ud_ecValue_Setting.Value, _
                                                            _formData.label_pH_area1, _
                                                             Convert.ToBoolean(_formData.cb_ph_CLine_Check.Checked), _
                                                             Convert.ToBoolean(_formData.cb_ec_DLine_Check.Checked), _
                                                            _formData.ud_phValue_Setting.Value, _
                                                            _formData.label_Supply_area1, _
                                                            _formData.ud_SupplyTime.Value, _
                                                            _formData.ud_SupplySetting_AllAreaSupply.Value, _
                                                            _formData.ud_SupplySetting_PortCount.Value, _
                                                            _formData.ud_SupplySetting_OneSupply.Value, _
                                                            Convert.ToBoolean(_formData.cb_ReadyTime.Checked), _
                                                            _formData.ud_ReadyTime.Value, _
                                                            0, _
                                                           Convert.ToBoolean(_formData.cb_Wash.Checked), _
                                                            _formData.ud_WashTime.Value, _
                                                            _formData.ud_WashAmount.Value))

        controlList.Add("Area2", New AreaSet_DataStructure(_formData.label_EC_area2, _
                                                            Convert.ToBoolean(_formData.cb_ec_ALine_Check.Checked), _
                                                            Convert.ToBoolean(_formData.cb_ec_BLine_Check.Checked), _
                                                           Convert.ToBoolean(_formData.cb_ph_DLine_Check.Checked), _
                                                            Convert.ToBoolean(_formData.cb_ec_ELine_Check.Checked), _
                                                            _formData.ud_ecValue_Setting.Value, _
                                                            _formData.label_pH_area2, _
                                                             Convert.ToBoolean(_formData.cb_ph_CLine_Check.Checked), _
                                                             Convert.ToBoolean(_formData.cb_ec_DLine_Check.Checked), _
                                                            _formData.ud_phValue_Setting.Value, _
                                                            _formData.label_Supply_area2, _
                                                            _formData.ud_SupplyTime.Value, _
                                                            _formData.ud_SupplySetting_AllAreaSupply.Value, _
                                                            _formData.ud_SupplySetting_PortCount.Value, _
                                                            _formData.ud_SupplySetting_OneSupply.Value, _
                                                            Convert.ToBoolean(_formData.cb_ReadyTime.Checked), _
                                                            _formData.ud_ReadyTime.Value, _
                                                            0, _
                                                           Convert.ToBoolean(_formData.cb_Wash.Checked), _
                                                            _formData.ud_WashTime.Value, _
                                                            _formData.ud_WashAmount.Value))


        controlList.Add("Area3", New AreaSet_DataStructure(_formData.label_EC_area3, _
                                                            Convert.ToBoolean(_formData.cb_ec_ALine_Check.Checked), _
                                                            Convert.ToBoolean(_formData.cb_ec_BLine_Check.Checked), _
                                                           Convert.ToBoolean(_formData.cb_ph_DLine_Check.Checked), _
                                                            Convert.ToBoolean(_formData.cb_ec_ELine_Check.Checked), _
                                                            _formData.ud_ecValue_Setting.Value, _
                                                            _formData.label_pH_area3, _
                                                             Convert.ToBoolean(_formData.cb_ph_CLine_Check.Checked), _
                                                             Convert.ToBoolean(_formData.cb_ec_DLine_Check.Checked), _
                                                            _formData.ud_phValue_Setting.Value, _
                                                            _formData.label_Supply_area3, _
                                                            _formData.ud_SupplyTime.Value, _
                                                            _formData.ud_SupplySetting_AllAreaSupply.Value, _
                                                            _formData.ud_SupplySetting_PortCount.Value, _
                                                            _formData.ud_SupplySetting_OneSupply.Value, _
                                                            Convert.ToBoolean(_formData.cb_ReadyTime.Checked), _
                                                            _formData.ud_ReadyTime.Value, _
                                                            0, _
                                                           Convert.ToBoolean(_formData.cb_Wash.Checked), _
                                                             _formData.ud_WashTime.Value, _
                                                            _formData.ud_WashAmount.Value))


        controlList.Add("Area4", New AreaSet_DataStructure(_formData.label_EC_area4, _
                                                            Convert.ToBoolean(_formData.cb_ec_ALine_Check.Checked), _
                                                            Convert.ToBoolean(_formData.cb_ec_BLine_Check.Checked), _
                                                           Convert.ToBoolean(_formData.cb_ph_DLine_Check.Checked), _
                                                            Convert.ToBoolean(_formData.cb_ec_ELine_Check.Checked), _
                                                            _formData.ud_ecValue_Setting.Value, _
                                                            _formData.label_pH_area4, _
                                                             Convert.ToBoolean(_formData.cb_ph_CLine_Check.Checked), _
                                                             Convert.ToBoolean(_formData.cb_ec_DLine_Check.Checked), _
                                                            _formData.ud_phValue_Setting.Value, _
                                                            _formData.label_Supply_area4, _
                                                            _formData.ud_SupplyTime.Value, _
                                                            _formData.ud_SupplySetting_AllAreaSupply.Value, _
                                                            _formData.ud_SupplySetting_PortCount.Value, _
                                                            _formData.ud_SupplySetting_OneSupply.Value, _
                                                            Convert.ToBoolean(_formData.cb_ReadyTime.Checked), _
                                                            _formData.ud_ReadyTime.Value, _
                                                            0, _
                                                           Convert.ToBoolean(_formData.cb_Wash.Checked), _
                                                            _formData.ud_WashTime.Value, _
                                                            _formData.ud_WashAmount.Value))

        controlList.Add("Area5", New AreaSet_DataStructure(_formData.label_EC_area5, _
                                                            Convert.ToBoolean(_formData.cb_ec_ALine_Check.Checked), _
                                                            Convert.ToBoolean(_formData.cb_ec_BLine_Check.Checked), _
                                                           Convert.ToBoolean(_formData.cb_ph_DLine_Check.Checked), _
                                                            Convert.ToBoolean(_formData.cb_ec_ELine_Check.Checked), _
                                                            _formData.ud_ecValue_Setting.Value, _
                                                            _formData.label_pH_area5, _
                                                             Convert.ToBoolean(_formData.cb_ph_CLine_Check.Checked), _
                                                             Convert.ToBoolean(_formData.cb_ec_DLine_Check.Checked), _
                                                            _formData.ud_phValue_Setting.Value, _
                                                            _formData.label_Supply_area5, _
                                                            _formData.ud_SupplyTime.Value, _
                                                            _formData.ud_SupplySetting_AllAreaSupply.Value, _
                                                            _formData.ud_SupplySetting_PortCount.Value, _
                                                            _formData.ud_SupplySetting_OneSupply.Value, _
                                                            Convert.ToBoolean(_formData.cb_ReadyTime.Checked), _
                                                            _formData.ud_ReadyTime.Value, _
                                                            0, _
                                                           Convert.ToBoolean(_formData.cb_Wash.Checked), _
                                                             _formData.ud_WashTime.Value, _
                                                            _formData.ud_WashAmount.Value))

        controlList.Add("Area6", New AreaSet_DataStructure(_formData.label_EC_area6, _
                                                            Convert.ToBoolean(_formData.cb_ec_ALine_Check.Checked), _
                                                            Convert.ToBoolean(_formData.cb_ec_BLine_Check.Checked), _
                                                           Convert.ToBoolean(_formData.cb_ph_DLine_Check.Checked), _
                                                            Convert.ToBoolean(_formData.cb_ec_ELine_Check.Checked), _
                                                            _formData.ud_ecValue_Setting.Value, _
                                                            _formData.label_pH_area6, _
                                                             Convert.ToBoolean(_formData.cb_ph_CLine_Check.Checked), _
                                                             Convert.ToBoolean(_formData.cb_ec_DLine_Check.Checked), _
                                                            _formData.ud_phValue_Setting.Value, _
                                                            _formData.label_Supply_area6, _
                                                            _formData.ud_SupplyTime.Value, _
                                                            _formData.ud_SupplySetting_AllAreaSupply.Value, _
                                                            _formData.ud_SupplySetting_PortCount.Value, _
                                                            _formData.ud_SupplySetting_OneSupply.Value, _
                                                            Convert.ToBoolean(_formData.cb_ReadyTime.Checked), _
                                                            _formData.ud_ReadyTime.Value, _
                                                            0, _
                                                           Convert.ToBoolean(_formData.cb_Wash.Checked), _
                                                            _formData.ud_WashTime.Value, _
                                                            _formData.ud_WashAmount.Value))

        controlList.Add("Area7", New AreaSet_DataStructure(_formData.label_EC_area7, _
                                                            Convert.ToBoolean(_formData.cb_ec_ALine_Check.Checked), _
                                                            Convert.ToBoolean(_formData.cb_ec_BLine_Check.Checked), _
                                                           Convert.ToBoolean(_formData.cb_ph_DLine_Check.Checked), _
                                                            Convert.ToBoolean(_formData.cb_ec_ELine_Check.Checked), _
                                                            _formData.ud_ecValue_Setting.Value, _
                                                            _formData.label_pH_area7, _
                                                             Convert.ToBoolean(_formData.cb_ph_CLine_Check.Checked), _
                                                             Convert.ToBoolean(_formData.cb_ec_DLine_Check.Checked), _
                                                            _formData.ud_phValue_Setting.Value, _
                                                            _formData.label_Supply_area7, _
                                                            _formData.ud_SupplyTime.Value, _
                                                            _formData.ud_SupplySetting_AllAreaSupply.Value, _
                                                            _formData.ud_SupplySetting_PortCount.Value, _
                                                            _formData.ud_SupplySetting_OneSupply.Value, _
                                                            Convert.ToBoolean(_formData.cb_ReadyTime.Checked), _
                                                            _formData.ud_ReadyTime.Value, _
                                                            0, _
                                                           Convert.ToBoolean(_formData.cb_Wash.Checked), _
                                                             _formData.ud_WashTime.Value, _
                                                            _formData.ud_WashAmount.Value))

        controlList.Add("Area8", New AreaSet_DataStructure(_formData.label_EC_area8, _
                                                            Convert.ToBoolean(_formData.cb_ec_ALine_Check.Checked), _
                                                            Convert.ToBoolean(_formData.cb_ec_BLine_Check.Checked), _
                                                           Convert.ToBoolean(_formData.cb_ph_DLine_Check.Checked), _
                                                            Convert.ToBoolean(_formData.cb_ec_ELine_Check.Checked), _
                                                            _formData.ud_ecValue_Setting.Value, _
                                                            _formData.label_pH_area8, _
                                                             Convert.ToBoolean(_formData.cb_ph_CLine_Check.Checked), _
                                                             Convert.ToBoolean(_formData.cb_ec_DLine_Check.Checked), _
                                                            _formData.ud_phValue_Setting.Value, _
                                                            _formData.label_Supply_area8, _
                                                            _formData.ud_SupplyTime.Value, _
                                                            _formData.ud_SupplySetting_AllAreaSupply.Value, _
                                                            _formData.ud_SupplySetting_PortCount.Value, _
                                                            _formData.ud_SupplySetting_OneSupply.Value, _
                                                            Convert.ToBoolean(_formData.cb_ReadyTime.Checked), _
                                                            _formData.ud_ReadyTime.Value, _
                                                            0, _
                                                           Convert.ToBoolean(_formData.cb_Wash.Checked), _
                                                             _formData.ud_WashTime.Value, _
                                                            _formData.ud_WashAmount.Value))

        controlList.Add("Area9", New AreaSet_DataStructure(_formData.label_EC_area9, _
                                                            Convert.ToBoolean(_formData.cb_ec_ALine_Check.Checked), _
                                                            Convert.ToBoolean(_formData.cb_ec_BLine_Check.Checked), _
                                                           Convert.ToBoolean(_formData.cb_ph_DLine_Check.Checked), _
                                                            Convert.ToBoolean(_formData.cb_ec_ELine_Check.Checked), _
                                                            _formData.ud_ecValue_Setting.Value, _
                                                            _formData.label_pH_area9, _
                                                             Convert.ToBoolean(_formData.cb_ph_CLine_Check.Checked), _
                                                             Convert.ToBoolean(_formData.cb_ec_DLine_Check.Checked), _
                                                            _formData.ud_phValue_Setting.Value, _
                                                            _formData.label_Supply_area9, _
                                                            _formData.ud_SupplyTime.Value, _
                                                            _formData.ud_SupplySetting_AllAreaSupply.Value, _
                                                            _formData.ud_SupplySetting_PortCount.Value, _
                                                            _formData.ud_SupplySetting_OneSupply.Value, _
                                                            Convert.ToBoolean(_formData.cb_ReadyTime.Checked), _
                                                            _formData.ud_ReadyTime.Value, _
                                                            0, _
                                                           Convert.ToBoolean(_formData.cb_Wash.Checked), _
                                                             _formData.ud_WashTime.Value, _
                                                            _formData.ud_WashAmount.Value))

        controlList.Add("Area10", New AreaSet_DataStructure(_formData.label_EC_area10, _
                                                            Convert.ToBoolean(_formData.cb_ec_ALine_Check.Checked), _
                                                            Convert.ToBoolean(_formData.cb_ec_BLine_Check.Checked), _
                                                           Convert.ToBoolean(_formData.cb_ph_DLine_Check.Checked), _
                                                            Convert.ToBoolean(_formData.cb_ec_ELine_Check.Checked), _
                                                            _formData.ud_ecValue_Setting.Value, _
                                                            _formData.label_pH_area10, _
                                                             Convert.ToBoolean(_formData.cb_ph_CLine_Check.Checked), _
                                                             Convert.ToBoolean(_formData.cb_ec_DLine_Check.Checked), _
                                                            _formData.ud_phValue_Setting.Value, _
                                                            _formData.label_Supply_area10, _
                                                            _formData.ud_SupplyTime.Value, _
                                                            _formData.ud_SupplySetting_AllAreaSupply.Value, _
                                                            _formData.ud_SupplySetting_PortCount.Value, _
                                                            _formData.ud_SupplySetting_OneSupply.Value, _
                                                            Convert.ToBoolean(_formData.cb_ReadyTime.Checked), _
                                                            _formData.ud_ReadyTime.Value, _
                                                            0, _
                                                           Convert.ToBoolean(_formData.cb_Wash.Checked), _
                                                             _formData.ud_WashTime.Value, _
                                                            _formData.ud_WashAmount.Value))

        controlList.Add("Area11", New AreaSet_DataStructure(_formData.label_EC_area11, _
                                                            Convert.ToBoolean(_formData.cb_ec_ALine_Check.Checked), _
                                                            Convert.ToBoolean(_formData.cb_ec_BLine_Check.Checked), _
                                                           Convert.ToBoolean(_formData.cb_ph_DLine_Check.Checked), _
                                                            Convert.ToBoolean(_formData.cb_ec_ELine_Check.Checked), _
                                                            _formData.ud_ecValue_Setting.Value, _
                                                            _formData.label_pH_area11, _
                                                             Convert.ToBoolean(_formData.cb_ph_CLine_Check.Checked), _
                                                             Convert.ToBoolean(_formData.cb_ec_DLine_Check.Checked), _
                                                            _formData.ud_phValue_Setting.Value, _
                                                            _formData.label_Supply_area11, _
                                                            _formData.ud_SupplyTime.Value, _
                                                            _formData.ud_SupplySetting_AllAreaSupply.Value, _
                                                            _formData.ud_SupplySetting_PortCount.Value, _
                                                            _formData.ud_SupplySetting_OneSupply.Value, _
                                                            Convert.ToBoolean(_formData.cb_ReadyTime.Checked), _
                                                            _formData.ud_ReadyTime.Value, _
                                                            0, _
                                                           Convert.ToBoolean(_formData.cb_Wash.Checked), _
                                                             _formData.ud_WashTime.Value, _
                                                            _formData.ud_WashAmount.Value))

        controlList.Add("Area12", New AreaSet_DataStructure(_formData.label_EC_area12, _
                                                            Convert.ToBoolean(_formData.cb_ec_ALine_Check.Checked), _
                                                            Convert.ToBoolean(_formData.cb_ec_BLine_Check.Checked), _
                                                           Convert.ToBoolean(_formData.cb_ph_DLine_Check.Checked), _
                                                            Convert.ToBoolean(_formData.cb_ec_ELine_Check.Checked), _
                                                            _formData.ud_ecValue_Setting.Value, _
                                                            _formData.label_pH_area12, _
                                                             Convert.ToBoolean(_formData.cb_ph_CLine_Check.Checked), _
                                                             Convert.ToBoolean(_formData.cb_ec_DLine_Check.Checked), _
                                                            _formData.ud_phValue_Setting.Value, _
                                                            _formData.label_Supply_area12, _
                                                            _formData.ud_SupplyTime.Value, _
                                                            _formData.ud_SupplySetting_AllAreaSupply.Value, _
                                                            _formData.ud_SupplySetting_PortCount.Value, _
                                                            _formData.ud_SupplySetting_OneSupply.Value, _
                                                            Convert.ToBoolean(_formData.cb_ReadyTime.Checked), _
                                                            _formData.ud_ReadyTime.Value, _
                                                            0, _
                                                           Convert.ToBoolean(_formData.cb_Wash.Checked), _
                                                             _formData.ud_WashTime.Value, _
                                                            _formData.ud_WashAmount.Value))

       



       
    End Sub




    'Sub DisplayChangeSetting(ByRef displayState As Boolean)


    '    _formData.label_area.Visible = displayState




    '    _formData.cb_ec_ALine_Check.Visible = displayState
    '    _formData.cb_ec_BLine_Check.Visible = displayState
    '    _formData.cb_ph_DLine_Check.Visible = displayState
    '    _formData.cb_ec_ELine_Check.Visible = displayState
    '    _formData.ud_ecValue_Setting.Visible = displayState

    '    _formData.cb_ec_ALine_Check.BackPictureBox1 = _formData.innerForm_AreaSet
    '    _formData.cb_ec_BLine_Check.BackPictureBox1 = _formData.innerForm_AreaSet
    '    _formData.cb_ph_DLine_Check.BackPictureBox1 = _formData.innerForm_AreaSet
    '    _formData.cb_ec_ELine_Check.BackPictureBox1 = _formData.innerForm_AreaSet



    '    _formData.cb_ph_CLine_Check.Visible = displayState
    '    _formData.cb_ec_DLine_Check.Visible = displayState
    '    _formData.ud_phValue_Setting.Visible = displayState

    '    _formData.cb_ph_CLine_Check.BackPictureBox1 = _formData.innerForm_AreaSet
    '    _formData.cb_ec_DLine_Check.BackPictureBox1 = _formData.innerForm_AreaSet


    '    If _formData.radio_MeterSupply.Checked = True Then
    '        _formData.ud_SupplySetting_AllAreaSupply.Visible = displayState
    '        _formData.ud_SupplyTime.Visible = False
    '        _formData.ud_SupplySetting_PortCount.Enabled = True
    '        _formData.ud_SupplySetting_OneSupply.Enabled = True
    '        _formData.ud_SupplySetting_PortCount.TextColor = Color.Red
    '        _formData.ud_SupplySetting_OneSupply.TextColor = Color.Red
    '    Else

    '        _formData.ud_SupplySetting_AllAreaSupply.Visible = False
    '        _formData.ud_SupplyTime.Visible = displayState
    '        _formData.ud_SupplySetting_PortCount.Enabled = False
    '        _formData.ud_SupplySetting_OneSupply.Enabled = False
    '        _formData.ud_SupplySetting_PortCount.TextColor = Color.Gray
    '        _formData.ud_SupplySetting_OneSupply.TextColor = Color.Gray
    '    End If

    '    _formData.ud_SupplySetting_PortCount.Visible = displayState
    '    _formData.ud_SupplySetting_OneSupply.Visible = displayState



    '    _formData.ud_SupplySetting_PortCount.Visible = displayState
    '    _formData.ud_SupplySetting_OneSupply.Visible = displayState



    '    _formData.cb_ReadyTime.Visible = displayState
    '    _formData.ud_ReadyTime.Visible = displayState
    '    _formData.cb_OnlyWather.Visible = displayState

    '    _formData.cb_ReadyTime.BackPictureBox1 = _formData.innerForm_AreaSet
    '    _formData.cb_OnlyWather.BackPictureBox1 = _formData.innerForm_AreaSet

    '    _formData.cb_Wash.Visible = displayState
    '    _formData.ud_WashTime.Visible = displayState


    '    _formData.cb_Wash.BackPictureBox1 = _formData.innerForm_AreaSet




    '    _formData.label_supplyValue2.Visible = displayState
    '    _formData.label_WatherStop.Visible = displayState

    '    _formData.label_supplyValue2.BackPictureBox1 = _formData.innerForm_AreaSet
    '    _formData.label_area.BackPictureBox1 = _formData.innerForm_AreaSet




    'End Sub




    Sub DisplayChange(ByRef area As Integer)
        Try
            Dim key As String = "Area" + area.ToString



            _formData.label_area.Text = area.ToString

            _formData.cb_ec_ALine_Check.Checked = controlList(key).Cb_ec_aline   ' ec
            _formData.cb_ec_BLine_Check.Checked = controlList(key).Cb_ec_bline
            _formData.cb_ec_DLine_Check.Checked = controlList(key).Cb_ec_dline
            _formData.cb_ec_ELine_Check.Checked = controlList(key).Cb_ec_eline
            _formData.ud_ecValue_Setting.Value = Format(controlList(key).Ud_EC, "#0.0")

            _formData.cb_ph_CLine_Check.Checked = controlList(key).Cb_ph_Cline ' ph
            _formData.cb_ph_DLine_Check.Checked = controlList(key).Cb_ph_Dline
            _formData.ud_phValue_Setting.Value = Format(controlList(key).Ud_Ph, "#0.0")


            _formData.ud_SupplyTime.Value = controlList(key).Ud_supplyTime  ' 공급시간


            _formData.ud_SupplySetting_PortCount.Value = controlList(key).Ud_supplyPort     '작물 수량
            _formData.ud_SupplySetting_OneSupply.Value = controlList(key).Ud_oneSupply  ' 1주 1회공급수량
            _formData.ud_SupplySetting_AllAreaSupply.Value = controlList(key).Ud_supplyAmount   '총 공급량



            _formData.cb_ReadyTime.Checked = controlList(key).Cb_isReady

            If _formData.cb_ReadyTime.Checked = True Then
                _formData.ud_ReadyTime.Enabled = True
                _formData.ud_ReadyTime.TextColor = Color.Red
            Else
                _formData.ud_ReadyTime.Enabled = False
                _formData.ud_ReadyTime.TextColor = Color.Gray
            End If

            _formData.ud_ReadyTime.Value = controlList(key).Ud_ReadyTime
            '_formData.cb_OnlyWather.Checked = controlList(key).Cb_isOnlyWather



            _formData.cb_Wash.Checked = controlList(key).Cb_isWash


            If _formData.cb_Wash.Checked = True Then
                _formData.ud_WashTime.Enabled = True
                _formData.ud_WashTime.TextColor = Color.Red
                _formData.ud_WashAmount.Enabled = True
                _formData.ud_WashAmount.TextColor = Color.Red
                '_formData.ud_WashTime.BackPictureBox1 =  

            Else
                _formData.ud_WashTime.Enabled = False
                _formData.ud_WashTime.TextColor = Color.Gray
                _formData.ud_WashAmount.Enabled = False
                _formData.ud_WashAmount.TextColor = Color.Gray
            End If

            _formData.ud_WashTime.Value = controlList(key).Ud_WashTime
            '   textTset8 = controlList(key).Ud_WashAmount.ToString
            _formData.ud_WashAmount.Value = controlList(key).Ud_WashAmount


            areaPoint = 1
        Catch ex As Exception

        End Try
        '_formData.innerForm_AreaSet.BackImage = My.Resources.img_AreaSet2
        ' DisplayChangeSetting(True)
       

    End Sub





    Sub Data_Apply()

        Dim key As String = "Area" + _formData.label_area.Text


        controlList(key).Cb_ec_aline = _formData.cb_ec_ALine_Check.Checked
        controlList(key).Cb_ec_bline = _formData.cb_ec_BLine_Check.Checked
        controlList(key).Cb_ec_dline = _formData.cb_ec_DLine_Check.Checked
        controlList(key).Cb_ec_eline = _formData.cb_ec_ELine_Check.Checked
        controlList(key).Ud_EC = _formData.ud_ecValue_Setting.Value


        controlList(key).Label_ecValue.Text = _formData.ud_ecValue_Setting.Value.ToString

        

        controlList(key).Cb_ph_Cline = _formData.cb_ph_CLine_Check.Checked
        controlList(key).Cb_ph_Dline = _formData.cb_ph_DLine_Check.Checked
        controlList(key).Ud_Ph = _formData.ud_phValue_Setting.Value


        controlList(key).Label_phValue.Text = _formData.ud_phValue_Setting.Value.ToString


        controlList(key).Ud_supplyTime = _formData.ud_SupplyTime.Value

        controlList(key).Ud_supplyPort = _formData.ud_SupplySetting_PortCount.Value
        controlList(key).Ud_oneSupply = _formData.ud_SupplySetting_OneSupply.Value
        controlList(key).Ud_supplyAmount = _formData.ud_SupplySetting_AllAreaSupply.Value


 

        If Global_value.Set_Drive_Form.radio_MeterSupply.Checked = True Then
            controlList(key).Label_supply.Text = _formData.ud_SupplySetting_AllAreaSupply.Value
        Else
            controlList(key).Label_supply.Text = _formData.ud_SupplyTime.Value
        End If


        controlList(key).Cb_isReady = _formData.cb_ReadyTime.Checked
        controlList(key).Ud_ReadyTime = _formData.ud_ReadyTime.Value
        controlList(key).Cb_isOnlyWather = 0

      

        controlList(key).Cb_isWash = _formData.cb_Wash.Checked
        controlList(key).Ud_WashTime = _formData.ud_WashTime.Value

        controlList(key).Ud_WashAmount = _formData.ud_WashAmount.Value
    



        


        '  DisplayChangeSetting(False)
        '_formData.innerForm_AreaSet.BackImage = My.Resources.img_AreaSet1


        areaPoint = 0
    End Sub




    


    Sub SameConfig1_Setting()

        Dim form As InjectionMasterPro.Set_Drive = Global_value.Set_Drive_Form

        Dim img() As PictureBox = {form.pb_wash_1, form.pb_wash_2, form.pb_wash_3, form.pb_wash_4, form.pb_wash_5, form.pb_wash_6, form.pb_wash_7, form.pb_wash_8, form.pb_wash_9, form.pb_wash_10, form.pb_wash_11, form.pb_wash_12}
        Dim img2() As PictureBox = {form.pb_ready_1, form.pb_ready_2, form.pb_ready_3, form.pb_ready_4, form.pb_ready_5, form.pb_ready_6, form.pb_ready_7, form.pb_ready_8, form.pb_ready_9, form.pb_ready_10, form.pb_ready_11, form.pb_ready_12}

        For i As Integer = 2 To 12
            Dim key As String = "Area" + i.ToString
            controlList(key).Cb_ec_aline = controlList("Area1").Cb_ec_aline
            controlList(key).Cb_ec_bline = controlList("Area1").Cb_ec_bline
            controlList(key).Cb_ec_dline = controlList("Area1").Cb_ec_dline
            controlList(key).Cb_ec_eline = controlList("Area1").Cb_ec_eline
            controlList(key).Ud_EC = controlList("Area1").Ud_EC

            controlList(key).Cb_ph_Cline = controlList("Area1").Cb_ph_Cline
            controlList(key).Cb_ph_Dline = controlList("Area1").Cb_ph_Dline
            controlList(key).Ud_Ph = controlList("Area1").Ud_Ph

            controlList(key).Ud_supplyTime = controlList("Area1").Ud_supplyTime

            controlList(key).Ud_supplyPort = controlList("Area1").Ud_supplyPort
            controlList(key).Ud_oneSupply = controlList("Area1").Ud_oneSupply
            controlList(key).Ud_supplyAmount = controlList("Area1").Ud_supplyAmount

            controlList(key).Cb_isReady = controlList("Area1").Cb_isReady
            controlList(key).Ud_ReadyTime = controlList("Area1").Ud_ReadyTime
            controlList(key).Cb_isOnlyWather = controlList("Area1").Cb_isOnlyWather

            controlList(key).Cb_isWash = controlList("Area1").Cb_isWash
            controlList(key).Ud_WashTime = controlList("Area1").Ud_WashTime
            controlList(key).Ud_WashAmount = controlList("Area1").Ud_WashAmount
     


            controlList(key).Label_ecValue.Text = controlList("Area1").Label_ecValue.Text
            controlList(key).Label_phValue.Text = controlList("Area1").Label_phValue.Text
            controlList(key).Label_supply.Text = controlList("Area1").Label_supply.Text

         
     

        Next


        For i As Integer = 2 To areaCount()
            img(i - 1).Visible = controlList("Area1").Cb_isWash
            img2(i - 1).Visible = controlList("Area1").Cb_isReady
        Next

        For j As Integer = areaCount() + 1 To 12
            img(j - 1).Visible = False
            img2(j - 1).Visible = False
        Next

        Global_value.Set_Drive_Form.ud_ecValue_Setting.Value = Format(controlList("Area1").Ud_EC, "#0.0")
        Global_value.Set_Drive_Form.cb_ec_ALine_Check.Checked = controlList("Area1").Cb_ec_aline
        Global_value.Set_Drive_Form.cb_ec_BLine_Check.Checked = controlList("Area1").Cb_ec_bline
        Global_value.Set_Drive_Form.cb_ec_DLine_Check.Checked = controlList("Area1").Cb_ec_dline
        Global_value.Set_Drive_Form.cb_ec_ELine_Check.Checked = controlList("Area1").Cb_ec_eline

        Global_value.Set_Drive_Form.ud_phValue_Setting.Value = Format(controlList("Area1").Ud_Ph, "#0.0")
        Global_value.Set_Drive_Form.cb_ph_CLine_Check.Checked = controlList("Area1").Cb_ph_Cline
        Global_value.Set_Drive_Form.cb_ph_DLine_Check.Checked = controlList("Area1").Cb_ph_Dline

        Global_value.Set_Drive_Form.ud_SupplyTime.Value = controlList("Area1").Ud_supplyTime
        Global_value.Set_Drive_Form.ud_SupplySetting_PortCount.Value = controlList("Area1").Ud_supplyPort
        Global_value.Set_Drive_Form.ud_SupplySetting_OneSupply.Value = controlList("Area1").Ud_oneSupply
        Global_value.Set_Drive_Form.ud_SupplySetting_AllAreaSupply.Value = controlList("Area1").Ud_supplyAmount

        Global_value.Set_Drive_Form.cb_ReadyTime.Checked = controlList("Area1").Cb_isReady
        Global_value.Set_Drive_Form.ud_ReadyTime.Value = controlList("Area1").Ud_ReadyTime
        'Global_value.Set_Drive_Form.cb_OnlyWather.Checked = controlList("Area1").Cb_isOnlyWather

        Global_value.Set_Drive_Form.cb_Wash.Checked = controlList("Area1").Cb_isWash
        Global_value.Set_Drive_Form.ud_WashTime.Value = controlList("Area1").Ud_WashTime
        Global_value.Set_Drive_Form.ud_WashAmount.Value = controlList("Area1").Ud_WashAmount


    End Sub


    Sub SameConfig2_Setting()


        Dim key As String = "Area" + _formData.label_area.Text

        Dim dif As Integer = Convert.ToInt32(_formData.label_area.Text) - 1

        Dim key2 As String = "Area" + dif.ToString

        Dim form As InjectionMasterPro.Set_Drive = Global_value.Set_Drive_Form

        Dim img() As PictureBox = {form.pb_wash_1, form.pb_wash_2, form.pb_wash_3, form.pb_wash_4, form.pb_wash_5, form.pb_wash_6, form.pb_wash_7, form.pb_wash_8, form.pb_wash_9, form.pb_wash_10, form.pb_wash_11, form.pb_wash_12}
        Dim img2() As PictureBox = {form.pb_ready_1, form.pb_ready_2, form.pb_ready_3, form.pb_ready_4, form.pb_ready_5, form.pb_ready_6, form.pb_ready_7, form.pb_ready_8, form.pb_ready_9, form.pb_ready_10, form.pb_ready_11, form.pb_ready_12}


  
        controlList(key).Cb_ec_aline = controlList(key2).Cb_ec_aline
        controlList(key).Cb_ec_bline = controlList(key2).Cb_ec_bline
        controlList(key).Cb_ec_dline = controlList(key2).Cb_ec_dline
        controlList(key).Cb_ec_eline = controlList(key2).Cb_ec_eline
        controlList(key).Ud_EC = controlList(key2).Ud_EC

        controlList(key).Cb_ph_Cline = controlList(key2).Cb_ph_Cline
        controlList(key).Cb_ph_Dline = controlList(key2).Cb_ph_Dline
        controlList(key).Ud_Ph = controlList(key2).Ud_Ph

        controlList(key).Ud_supplyTime = controlList(key2).Ud_supplyTime

        controlList(key).Ud_supplyPort = controlList(key2).Ud_supplyPort
        controlList(key).Ud_oneSupply = controlList(key2).Ud_oneSupply
        controlList(key).Ud_supplyAmount = controlList(key2).Ud_supplyAmount

        controlList(key).Cb_isReady = controlList(key2).Cb_isReady
        controlList(key).Ud_ReadyTime = controlList(key2).Ud_ReadyTime
        controlList(key).Cb_isOnlyWather = controlList(key2).Cb_isOnlyWather

        controlList(key).Cb_isWash = controlList(key2).Cb_isWash
        controlList(key).Ud_WashTime = controlList(key2).Ud_WashTime
        controlList(key).Ud_WashAmount = controlList(key2).Ud_WashAmount



        controlList(key).Label_ecValue.Text = controlList(key2).Label_ecValue.Text
        controlList(key).Label_phValue.Text = controlList(key2).Label_phValue.Text
        controlList(key).Label_supply.Text = controlList(key2).Label_supply.Text

        img(dif).Visible = controlList(key2).Cb_isWash
        img2(dif).Visible = controlList(key2).Cb_isReady

        Global_value.Set_Drive_Form.ud_ecValue_Setting.Value = Format(controlList(key2).Ud_EC, "#0.0")
        Global_value.Set_Drive_Form.cb_ec_ALine_Check.Checked = controlList(key2).Cb_ec_aline
        Global_value.Set_Drive_Form.cb_ec_BLine_Check.Checked = controlList(key2).Cb_ec_bline
        Global_value.Set_Drive_Form.cb_ec_DLine_Check.Checked = controlList(key2).Cb_ec_dline
        Global_value.Set_Drive_Form.cb_ec_ELine_Check.Checked = controlList(key2).Cb_ec_eline

        Global_value.Set_Drive_Form.ud_phValue_Setting.Value = Format(controlList(key2).Ud_Ph, "#0.0")
        Global_value.Set_Drive_Form.cb_ph_CLine_Check.Checked = controlList(key2).Cb_ph_Cline
        Global_value.Set_Drive_Form.cb_ph_DLine_Check.Checked = controlList(key2).Cb_ph_Dline

        Global_value.Set_Drive_Form.ud_SupplyTime.Value = controlList(key2).Ud_supplyTime
        Global_value.Set_Drive_Form.ud_SupplySetting_PortCount.Value = controlList(key2).Ud_supplyPort
        Global_value.Set_Drive_Form.ud_SupplySetting_OneSupply.Value = controlList(key2).Ud_oneSupply
        Global_value.Set_Drive_Form.ud_SupplySetting_AllAreaSupply.Value = controlList(key2).Ud_supplyAmount

        Global_value.Set_Drive_Form.cb_ReadyTime.Checked = controlList(key2).Cb_isReady
        Global_value.Set_Drive_Form.ud_ReadyTime.Value = controlList(key2).Ud_ReadyTime
        'Global_value.Set_Drive_Form.cb_OnlyWather.Checked = controlList("Area1").Cb_isOnlyWather

        Global_value.Set_Drive_Form.cb_Wash.Checked = controlList(key2).Cb_isWash
        Global_value.Set_Drive_Form.ud_WashTime.Value = controlList(key2).Ud_WashTime
        Global_value.Set_Drive_Form.ud_WashAmount.Value = controlList(key2).Ud_WashAmount


    End Sub


    Sub SupplyTypeChange(ByRef type As Integer)

        Dim key As String = "Area"

        If type = 1 Then
            For i As Integer = 1 To 12
                ControlListValue(key + i.ToString).Label_supply.Text = controlList(key + i.ToString).Ud_supplyAmount
            Next
        ElseIf type = 2 Then
            For i As Integer = 1 To 12
                ControlListValue(key + i.ToString).Label_supply.Text = controlList(key + i.ToString).Ud_supplyTime
            Next
        Else
                Return
        End If



        '  If areaPoint = 1 Then

        If _formData.radio_MeterSupply.Checked = True Then
            _formData.ud_SupplySetting_AllAreaSupply.Visible = True
            _formData.ud_SupplyTime.Visible = False
            _formData.ud_SupplySetting_PortCount.Visible = True
            _formData.ud_SupplySetting_OneSupply.Visible = True


            _formData.ud_WashTime.Visible = False
            _formData.ud_WashAmount.Visible = True
            _formData.ud_WashAmount.BackGround = _formData.innerForm_AreaSet

            
        Else

            _formData.ud_SupplySetting_AllAreaSupply.Visible = False
            _formData.ud_SupplyTime.Visible = True
            _formData.ud_SupplySetting_PortCount.Visible = False
            _formData.ud_SupplySetting_OneSupply.Visible = False

            _formData.ud_WashTime.Visible = True
            _formData.ud_WashAmount.Visible = False
            _formData.ud_WashTime.BackGround = _formData.innerForm_AreaSet

        End If
        '     End If
       


    End Sub


    Function IntConverter(ByRef text As String) As Integer

        If text = "" Then
            Return 0
        End If
        Return Convert.ToInt32(text)


    End Function


    Sub Radio_Check(ByRef radiobtn As SmartX.SmartRadioButton, ByRef isCheck As Boolean)

        If isCheck = True Then
            radiobtn.Checked = True

        End If
    End Sub

End Module




