Module Mix_Funtion
    Sub Mix_CheckBoxSetting(ByRef check As Boolean, ByRef form As Set_Control_Mix)
        Dim area1_CheckBox() As SmartX.SmartCheckBox = {form.cb_area1_1, form.cb_area1_2, form.cb_area1_3, form.cb_area1_4, form.cb_area1_5, form.cb_area1_6, form.cb_area1_7, form.cb_area1_8, form.cb_area1_9, form.cb_area1_10, form.cb_area1_11, form.cb_area1_12}
        Dim area2_CheckBox() As SmartX.SmartCheckBox = {form.cb_area2_1, form.cb_area2_2, form.cb_area2_3, form.cb_area2_4, form.cb_area2_5, form.cb_area2_6, form.cb_area2_7, form.cb_area2_8, form.cb_area2_9, form.cb_area2_10, form.cb_area2_11, form.cb_area2_12}
        Dim area3_CheckBox() As SmartX.SmartCheckBox = {form.cb_area3_1, form.cb_area3_2, form.cb_area3_3, form.cb_area3_4, form.cb_area3_5, form.cb_area3_6, form.cb_area3_7, form.cb_area3_8, form.cb_area3_9, form.cb_area3_10, form.cb_area3_11, form.cb_area3_12}

        Dim areaCount As Integer = Base_SettingValue.Area2 + Base_SettingValue.Area3
        Dim areaConut2 As Integer = Base_SettingValue.Area2
        Dim areaConut3 As Integer = Base_SettingValue.Area3


        If check = True Then
            For i As Integer = 0 To areaConut2 - 1
                CommonFuntion.CheckBoxChange2(area1_CheckBox(i), Color.White, True, cb_SetComplex1_time1_Local(i))
                CommonFuntion.CheckBoxChange2(area2_CheckBox(i), Color.White, True, cb_SetComplex1_time2_Local(i))
                CommonFuntion.CheckBoxChange2(area3_CheckBox(i), Color.White, True, cb_SetComplex1_time3_Local(i))
            Next

            For j As Integer = areaConut2 To areaCount - 1
                CommonFuntion.CheckBoxChange(area1_CheckBox(j), Color.Gray, False)
                CommonFuntion.CheckBoxChange(area2_CheckBox(j), Color.Gray, False)
                CommonFuntion.CheckBoxChange(area3_CheckBox(j), Color.Gray, False)
            Next

        ElseIf check = False Then
            For i As Integer = 0 To areaConut2 - 1
                CommonFuntion.CheckBoxChange(area1_CheckBox(i), Color.Gray, False)
                CommonFuntion.CheckBoxChange(area2_CheckBox(i), Color.Gray, False)
                CommonFuntion.CheckBoxChange(area3_CheckBox(i), Color.Gray, False)
            Next

            For j As Integer = areaConut2 To areaCount - 1
                CommonFuntion.CheckBoxChange2(area1_CheckBox(j), Color.White, True, cb_SetComplex2_time1_Local(j))
                CommonFuntion.CheckBoxChange2(area2_CheckBox(j), Color.White, True, cb_SetComplex2_time2_Local(j))
                CommonFuntion.CheckBoxChange2(area3_CheckBox(j), Color.White, True, cb_SetComplex2_time3_Local(j))
            Next
        End If

    End Sub


    Sub Mix_CheckBoxReset(ByRef form As Set_Control_Mix)
        Dim area1_CheckBox() As SmartX.SmartCheckBox = {Form.cb_area1_1, Form.cb_area1_2, Form.cb_area1_3, Form.cb_area1_4, Form.cb_area1_5, Form.cb_area1_6, Form.cb_area1_7, Form.cb_area1_8, Form.cb_area1_9, Form.cb_area1_10, Form.cb_area1_11, Form.cb_area1_12}
        Dim area2_CheckBox() As SmartX.SmartCheckBox = {Form.cb_area2_1, Form.cb_area2_2, Form.cb_area2_3, Form.cb_area2_4, Form.cb_area2_5, Form.cb_area2_6, Form.cb_area2_7, Form.cb_area2_8, Form.cb_area2_9, Form.cb_area2_10, Form.cb_area2_11, Form.cb_area2_12}
        Dim area3_CheckBox() As SmartX.SmartCheckBox = {Form.cb_area3_1, Form.cb_area3_2, Form.cb_area3_3, Form.cb_area3_4, Form.cb_area3_5, Form.cb_area3_6, Form.cb_area3_7, Form.cb_area3_8, Form.cb_area3_9, Form.cb_area3_10, Form.cb_area3_11, Form.cb_area3_12}

        Dim areaCount As Integer = Base_SettingValue.Area2 + Base_SettingValue.Area3
        Dim areaConut2 As Integer = Base_SettingValue.Area2
        Dim areaConut3 As Integer = Base_SettingValue.Area3

        For i As Integer = areaConut2 To 11
            cb_SetComplex1_time1(i) = False
            cb_SetComplex1_time2(i) = False
            cb_SetComplex1_time3(i) = False
            cb_SetComplex1_time1_Local(i) = False
            cb_SetComplex1_time2_Local(i) = False
            cb_SetComplex1_time3_Local(i) = False
        Next


        For j As Integer = 0 To areaConut2 - 1
            cb_SetComplex2_time1(j) = False
            cb_SetComplex2_time2(j) = False
            cb_SetComplex2_time3(j) = False
            cb_SetComplex2_time1_Local(j) = False
            cb_SetComplex2_time2_Local(j) = False
            cb_SetComplex2_time3_Local(j) = False
        Next

        For k As Integer = areaCount To 11
            cb_SetComplex2_time1(k) = False
            cb_SetComplex2_time2(k) = False
            cb_SetComplex2_time3(k) = False
            cb_SetComplex2_time1_Local(k) = False
            cb_SetComplex2_time2_Local(k) = False
            cb_SetComplex2_time3_Local(k) = False
        Next


    End Sub

End Module
