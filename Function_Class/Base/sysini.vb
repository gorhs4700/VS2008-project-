Imports System
Imports System.IO
Module sysini



#Region "Sub sys_ini(ByVal frm As Main)"

    Public Sub sys_ini(ByRef frm As Main)
        Try
            Dim i As Integer, j As Integer ', cc As String
            '  Dim bitmap As Bitmap


            For i = 0 To 60 '31 데이터조회
                da_Buf.Add(New data_BF1)
            Next i

            For i = 0 To 100
                setting_Buf.Add(New settingData)
            Next


            For j = 0 To 144
                gf_Buf.Add(New GRAPH_BF1)
            Next j

            For i = 0 To 144 '메인그래프데이터2
                uBuf.Add(New GRAPH_BF2)
            Next i
            For i = 0 To 11 '지역설정변수
                pp.Add(New pp_BF1)
            Next

            'pbTest1(0) = New PictureBox
            'bitmap = New Bitmap(My.Resources.img_shotGreen)
            'pbTest1(0).Image = bitmap

            'pbTest1(1) = New PictureBox
            'bitmap = New Bitmap(My.Resources.img_shotRed)
            'pbTest1(1).Image = bitmap

            'pbTest1(2) = New PictureBox
            'bitmap = New Bitmap(My.Resources.img_lightGreen)
            'pbTest1(2).Image = bitmap


            S0RB5 = 0     '구역선택

            frm.Timer1.Enabled = False




            power_Read(frm)         '정전시 저장데이터읽기
            setTcode()          '그래프그리기 [phg]
            gu_no = 0
            For i = 0 To 30             '
                ST4_PT(i) = 0
            Next i
            guon1_cnt = 30
            guon3_cnt = 30           '########################=30
            guon5_cnt = 0     '작동지연시간
            S0ST_BT1 = 0    '수동1회 정지
            sts_bit = 0
            tms_on = 26      '시간제어 시간대
            tms_on2 = 0      '복합제어 시간대
            wda_rx(1) = "000000000000000000000000000000000000000000000000000000000000000000000000"
            wda_rx(0) = "0"
            wda_rx(2) = "0"
            For i = 0 To 2
                port_da(i) = &H0
            Next i
            frm.label_Version_D.Text = "IM-1.47"   '버전 정보
            Global_value.Explanation_Form.label_Version_M.Text = "IM-1.47"   ' 버전 정보
            deviceVersion = "1.47"
            deviceIp = "192.168.0.20"
            deviceSerialNumber = "10005"
            devicePort = "9000"
            deviceServerIP = "192.168.0.2"
            deviceGateway = "192.168.0.1"
            deviceEtcIP = "192.168.0.3"
            deviceEtcPort = "9090"
            out_AverageCount = -1
            out_ecAverageValue = 0
            out_phAverageValue = 0
            testTime1 = 0
            agitatorTime = 0
            testTime3 = 0
            testTime4 = 0
            sok_err = 0

            mix_bit = 0
            mix_on = 0
            mix_off = 0
            mix_ch = 0
            coil_on = 0
            S0ST_BT1 = 0    '버튼1회운전정지/작동
            S0ST_BT2 = 0      '2지역/ 작동스타트

            p_cnt = 0      '평균값카운터


            areaSetDataList = New Dictionary(Of String, AreaSet_DataStructure)




            my_ip = ""         ' 
            my_id = ""          '아이디
            code = ""            '코드

            s_data = ""        '수신데이터
            power = 0            '

            SVC_ID = ""          '아이디
            rx_no = 0

            gu_vbit = 0     '구역출력
            test_bit1 = 0     '교반기테스터
            test_bit2 = 0
            test_bit3 = 0 '순환펌프/공급펌프
            test_cnt = 0

            out_ec_A = 0        '배지
            out_ph_A = 0        '배지


            humi_bit = 0     '수분평균값비트
            ilsa_q = 0      '누적일사값

            zero_bit = 0       '날자변경


            rsave = 0
            otx_bit = 0

            rx_ert = 0             '수신에라


            sok_err_cnt = 0
            sok_ok_cnt = 0


            sunRize = "05:00"  '일출시간
            sunSet = "17:00"  '일목시간
            sun_1st = 0  '시작시간
            sun_1ss = 0  '종료시간
            out_bit = 0  '외부입력체크
            out_cnt = 0  '외부입력체크


            pv_no = 0             '홍합/직접공급구분0=혼합
            zone_gu = 0             '공급지역저장


            bak_bit = 0 '3


            w_cnt = 0
            wt_sv_A = 99       '수분저장값

            wc_cnt = 0


            wt_PC = 0       '수분평균값카운터
            th_PC = 0       '온도평균값카운터



            loadError = ""
            selfSupply = 0  '복합, 시간 수동으로 물줄때 


            adminPassword = "...."
            passwordClickCheck = False

            frm.SmartConfigs1.IPSettings.DHCPEnable = False
            '  frm.SmartConfigs1.IPSettings.GateWay = "192.168.0.1"
            frm.SmartConfigs1.IPSettings.SubNetMask = "255.255.255.0"
            ' frm.SmartConfigs1.IPSettings.PrimaryDNS = "168.126.63.1" '

        Catch ex As Exception

        End Try
       

    End Sub
    Sub sys_in2()
        ' Dim i As Integer

        Try


            pay_lk = 0       '패스워드
            pay_cont = 0        '패스카운터
            up_bit = 0        '유랑펄스체크

            rest_bit = 1            '리부팅비트
            main_st = 0         '3ea
            jg_gb = 0           '양액원수구분
            day_cnt = 0         '일간운전 날자 
            day_bit = 0         '자정에 초기화
            vb_bit = 0          '양액체크
            yi_day = 0          '요일구분

            '복합제어변수
            ilsa_day = 0        '일누적일사량
            ilsa1_temp = 0       '누적일사량
            ilsa_set1 = 0       '설정일사량
            ilsa_set2 = 0       '시작설정일사량
            guon2_cnt = 0       '최소시간
            guon3_cnt = 0       '최대시간

            wat_all = 0         '관수체크
            wat_all1 = 0        '일관수량
            wat_all2 = 0        '총관수량
            wat_old2 = 0

            gu_no = 0           '구역번호
            gu_cnt = 0          '3단계구분
            guon1_cnt = 0       '구간지연
            guon4_cnt = 0     ' 관수유량체크
            tms_ch1 = 0     '1일작동횟수
            tms_ch2 = 0     '복합제어임시1일작동횟수
            '  tms_on = 0     '시간제어작동시간대
            tms_per = 100     '시간대제한
            tms_per1 = 100     '일자경과에따라제한
            tms_per2 = 100     '복합시간대따라제한
            tms_per3_A = 0     '복합배액ec에기준관수제한
            tms_per4_A = 0    '복합배액증상량에따라관수제한
            '   tms_per3_B = 0     '복합배액ec에기준관수제한
            '    tms_per4_B = 0    '복합배액증상량에따라관수제한


            ts_day = 0     '일자경과일"

            ''---------
            DSP_CH = 0        '화면구분


            S0RB4 = 0     '양액원수
            S0SB1 = 0     '요일날자선택
            S0RB5 = 0     '구역선택
            S0LB0 = 0    '구간지연시간
            s0_jhw = 0   '자화기조절
            S0ST_BT = 0    '버튼운전정지/작동
            S0ST_BT1 = 0    '버튼1회운전정지/작동    
            vnt_cp_A(0) = 0
            vnt_cp_A(1) = 0
            vnt_cp_B(0) = 0
            vnt_cp_B(1) = 0
            '관수시간 데이터 변수저장
            wat_gu = 0    '관수구분
            st_time = "0"      '시작시간
            stop_time = "0"    '종료시간
            wat_ro = 0     '관수량
            wat_so = 0     '회차당관수량
            wat_bs = 0     '퇴수량
            wat_old = 0     '10분이전관수량
            sev_bit = 0    '10분마다저장비트

            '데이터버퍼
            da_bit = "0" '1한번읽기비트
            day_st = "0" '선택날자
            x_cnt = 0 '데이터갯수
            rx_cont = 0
            main_ebt = " "
            '  mt_1 = ""
            For i As Integer = 0 To 22
                Arl_buff(i) = "0"    '경보데이터
            Next i
            For i As Integer = 0 To 7
                day_uw(i) = 0     '일간양액선택
                wk_uw(i) = 0     '주간양액선택
            Next i

            For i As Integer = 0 To 5
                vb_con(i) = 0      '양액 밸브작동 량
                humi(i) = 0
                temp(i) = 0
                old_set(i) = 0      '이전설정값
                oldv_bit(i) = 0      '지연처음
            Next i

            For i As Integer = 0 To 6
                temp_a(i) = 0      '실제값
                temp_b(i) = 0     '누적값
                temp_c(i) = 0     '보정값
                temp_d(i) = 0     '10번누적보정값
                temp_cnt(i) = 0
                old_th(i) = 0      '이전값
            Next i

            For i As Integer = 0 To 5
                on_cnt(i) = 0     '양액밸브
                off_cnt(i) = 0     '양액
                ts(5) = 0     '일사#####################################
            Next i

            For i As Integer = 0 To 10
                ok(i) = 0
                Arl_Count(i) = 0   '경보카운터
                Arl_on(i) = 0   '경보
            Next i

            For i As Integer = 0 To 12

                wat_mo(i) = 0     '구역관수량
                wat_time(i) = 0     '구역시간
                old_sv(i) = 0      'ec기억값
                old_sph(i) = 0      'ph기억값
            Next i

            old_vell(0) = 0
            old_vell2(0) = 0
            vel_cnt2(0) = 0
            S0CK1(2) = 0
            er_bit = 0
            zone_bit(0) = 1
            zone_bit(1) = 1
            zone_bit(2) = 1
            zone_bit(3) = 1
            humi_buf(0) = 0
            humi_buf(1) = 0
            ex_rxd_bit_A(0) = 0       '확장통신
            ex_rxd_bit_A(1) = 0
            ex_cnt_A(0) = 0       '확장통신카운터
            ex_cnt_A(1) = 0
            old_on(0) = 0
            old_on(3) = 0
            ZB_BUF(0) = "0"




            test_up_bit_Count = 0  '삭제예정
        Catch ex As Exception
            MsgBox("터짐")
        End Try
   


    End Sub
    Public Sub int_port(ByVal frm As Main)      '
        Try
            ' frm.S_GPIO_B.PortSelect = SmartX.SmartGPIO.PORTID.PORTB
            frm.S_GPIO_B.DirPin0 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_B.DirPin1 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_B.DirPin2 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_B.DirPin3 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_B.DirPin4 = SmartX.SmartGPIO.PINDIR.INPUT
            frm.S_GPIO_B.DirPin5 = SmartX.SmartGPIO.PINDIR.INPUT     '====
            frm.S_GPIO_B.DirPin6 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_B.DirPin7 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_B.Data0 = SmartX.SmartGPIO.PinStatus.Low  'False
            frm.S_GPIO_B.Data1 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_B.Data2 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_B.Data3 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_B.Data4 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_B.Data5 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_B.Data6 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_B.Data7 = SmartX.SmartGPIO.PinStatus.Low

            frm.S_GPIO_C.DirPin0 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_C.DirPin1 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_C.DirPin2 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_C.DirPin3 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_C.DirPin4 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_C.DirPin5 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_C.DirPin6 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_C.DirPin7 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_C.Data0 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_C.Data1 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_C.Data2 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_C.Data3 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_C.Data4 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_C.Data5 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_C.Data6 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_C.Data7 = SmartX.SmartGPIO.PinStatus.Low

            frm.S_GPIO_D.DirPin0 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_D.DirPin1 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_D.DirPin2 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_D.DirPin3 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_D.DirPin4 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_D.DirPin5 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_D.DirPin6 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_D.DirPin7 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_D.Data0 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_D.Data1 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_D.Data2 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_D.Data3 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_D.Data4 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_D.Data5 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_D.Data6 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_D.Data7 = SmartX.SmartGPIO.PinStatus.Low

            frm.S_GPIO_E.DirPin0 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_E.DirPin1 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_E.DirPin2 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_E.DirPin3 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_E.DirPin4 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_E.DirPin5 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_E.DirPin6 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_E.DirPin7 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_E.Data0 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_E.Data1 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_E.Data2 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_E.Data3 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_E.Data4 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_E.Data5 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_E.Data6 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_E.Data7 = SmartX.SmartGPIO.PinStatus.Low

            frm.S_GPIO_F.DirPin0 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_F.DirPin1 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_F.DirPin2 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_F.DirPin3 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_F.DirPin4 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_F.DirPin5 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_F.DirPin6 = SmartX.SmartGPIO.PINDIR.INPUT
            frm.S_GPIO_F.DirPin7 = SmartX.SmartGPIO.PINDIR.INPUT
            frm.S_GPIO_F.Data0 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_F.Data1 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_F.Data2 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_F.Data3 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_F.Data4 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_F.Data5 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_F.Data6 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_F.Data7 = SmartX.SmartGPIO.PinStatus.Low

            frm.S_GPIO_G.DirPin0 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_G.DirPin1 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_G.DirPin2 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_G.DirPin3 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_G.DirPin4 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_G.DirPin5 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_G.DirPin6 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_G.DirPin7 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_G.Data0 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_G.Data1 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_G.Data2 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_G.Data3 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_G.Data4 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_G.Data5 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_G.Data6 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_G.Data7 = SmartX.SmartGPIO.PinStatus.Low

            frm.S_GPIO_H.DirPin0 = SmartX.SmartGPIO.PINDIR.INPUT
            frm.S_GPIO_H.DirPin1 = SmartX.SmartGPIO.PINDIR.INPUT
            frm.S_GPIO_H.DirPin2 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_H.DirPin3 = SmartX.SmartGPIO.PINDIR.OUTPUT
            frm.S_GPIO_H.Data0 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_H.Data1 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_H.Data2 = SmartX.SmartGPIO.PinStatus.Low
            frm.S_GPIO_H.Data3 = SmartX.SmartGPIO.PinStatus.Low
        Catch ex As Exception

        End Try
     

    End Sub

    Public ms_Table() As Double = { _
                   4.85, 4.88, 4.92, 4.95, 4.98, 5.02, 5.05, 5.09, 5.12, 5.16, _
                   5.19, 5.23, 5.26, 5.3, 5.34, 5.37, 5.41, 5.45, 5.48, 5.52, _
                   5.56, 5.6, 5.64, 5.67, 5.71, 5.75, 5.79, 5.83, 5.87, 5.91, _
                   5.95, 5.99, 6.03, 6.07, 6.11, 6.15, 6.19, 6.24, 6.28, 6.32, _
                   6.36, 6.4, 6.45, 6.49, 6.53, 6.58, 6.62, 6.66, 6.71, 6.75, _
                   6.8, 6.84, 6.89, 6.93, 6.98, 7.03, 7.07, 7.12, 7.17, 7.21, _
                   7.26, 7.31, 7.36, 7.41, 7.46, 7.5, 7.55, 7.6, 7.65, 7.7, _
                   7.75, 7.8, 7.85, 7.91, 7.96, 8.01, 8.06, 8.11, 8.16, 8.22, _
                   8.27, 8.32, 8.38, 8.43, 8.49, 8.54, 8.6, 8.65, 8.71, 8.76, _
                   8.82, 8.88, 8.93, 8.99, 9.05, 9.11, 9.17, 9.22, 9.28, 9.34, _
                   9.4, 9.46, 9.52, 9.58, 9.64, 9.7, 9.77, 9.83, 9.89, 9.95, _
                   10.01, 10.08, 10.14, 10.21, 10.27, 10.34, 10.4, 10.46, 10.53, 10.59, _
                   10.66, 10.73, 10.8, 10.86, 10.93, 11.0, 11.07, 11.14, 11.21, 11.27, _
                   11.34, 11.42, 11.49, 11.56, 11.63, 11.7, 11.78, 11.85, 11.92, 11.99, _
                   12.07, 12.14, 12.22, 12.29, 12.37, 12.45, 12.52, 12.6, 12.67, 12.75, _
                   12.83, 12.91, 12.99, 13.07, 13.15, 13.23, 13.31, 13.39, 13.47, 13.55, _
                   13.63, 13.71, 13.8, 13.88, 13.97, 14.05, 14.14, 14.22, 14.31, 14.39, _
                   14.48, 14.56, 14.65, 14.74, 14.83, 14.92, 15.01, 15.1, 15.19, 15.28, _
                   15.37, 15.46, 15.55, 15.63, 15.72, 15.81, 15.9, 15.99, 16.08, 16.17, _
                   16.26, 16.36, 16.47, 16.57, 16.67, 16.78, 16.88, 16.98, 17.09, 17.19, _
                   17.29, 17.39, 17.5, 17.6, 17.71, 17.81, 17.91, 18.02, 18.12, 18.23, _
                   18.33, 18.44, 18.55, 18.66, 18.77, 18.88, 18.98, 19.09, 19.2, 19.31, _
                   19.42, 19.54, 19.65, 19.77, 19.88, 19.99, 20.11, 20.22, 20.34, 20.45, _
                   20.57, 20.69, 20.81, 20.93, 21.05, 21.17, 21.29, 21.41, 21.53, 21.65, _
                   21.77, 21.9, 22.03, 22.15, 22.28, 22.41, 22.53, 22.66, 22.79, 22.91, _
                   23.04, 23.17, 23.3, 23.44, 23.57, 23.7, 23.83, 23.97, 24.1, 24.23, _
                   24.37, 24.51, 24.64, 24.78, 24.92, 25.06, 25.2, 25.34, 25.48, 25.62, _
                   25.76, 25.91, 26.05, 26.2, 26.34, 26.49, 26.64, 26.78, 26.93, 27.07, _
                   27.22, 27.37, 27.53, 27.68, 27.84, 27.99, 28.14, 28.3, 28.45, 28.6, _
                   28.76, 28.92, 29.08, 29.24, 29.4, 29.56, 29.72, 29.88, 30.04, 30.2, _
                   30.36, 30.53, 30.69, 30.86, 31.03, 31.2, 31.37, 31.53, 31.7, 31.87, _
                   32.04, 32.22, 32.39, 32.57, 32.74, 32.92, 33.1, 33.27, 33.45, 33.62, _
                   33.8, 33.98, 34.17, 34.35, 34.54, 34.72, 34.9, 35.09, 35.27, 35.46, _
                   35.64, 35.83, 36.03, 36.22, 36.41, 36.6, 36.8, 36.99, 37.18, 37.38, _
                   37.57, 37.77, 37.97, 38.17, 38.37, 38.58, 38.78, 38.98, 39.18, 39.38, _
                   39.58, 39.79, 40.0, 40.22, 40.43, 40.64, 40.85, 41.06, 41.27, 41.48, _
                   41.69, 41.91, 42.13, 42.35, 42.57, 42.79, 43.01, 43.23, 43.45, 43.67, _
                   43.89, 44.12, 44.35, 44.58, 44.81, 45.04, 45.27, 45.5, 45.73, 45.96, _
                   46.19, 46.43, 46.67, 46.91, 47.15, 47.39, 47.63, 47.87, 48.11, 48.35, _
                   48.6, 48.85, 49.1, 49.35, 49.6, 49.85, 50.1, 50.35, 50.6, 50.85, _
                   51.1, 51.36, 51.63, 51.89, 52.15, 52.41, 52.67, 52.93, 53.19, 53.46, _
                   53.72, 53.99, 54.26, 54.54, 54.81, 55.08, 55.36, 55.63, 55.9, 56.18, _
                   56.45, 56.73, 57.02, 57.3, 57.59, 57.87, 58.16, 58.44, 58.72, 59.01, _
                   59.29, 59.59, 59.89, 60.18, 60.48, 60.78, 61.07, 61.37, 61.67, 61.96, _
                   62.26, 62.57, 62.88, 63.19, 63.5, 63.8, 64.11, 64.42, 64.73, 65.04, _
                   65.35, 65.67, 65.98, 66.3, 66.61, 66.93, 67.24, 67.56, 67.87, 68.19, _
                   68.5, 68.84, 69.18, 69.52, 69.86, 70.2, 70.54, 70.88, 71.22, 71.56, _
                   71.9, 72.25, 72.6, 72.95, 73.3, 73.65, 74.0, 74.35, 74.7, 75.05, _
                   75.4, 75.76, 76.12, 76.48, 76.84, 77.2, 77.56, 77.92, 78.28, 78.64, _
                   79.0, 79.38, 79.76, 80.14, 80.52, 80.9, 81.28, 81.66, 82.04, 82.42, _
                   82.8}

#End Region
End Module
