Imports System.Runtime.InteropServices
Imports System
Imports System.IO
Module S0SAV
    <StructLayout(LayoutKind.Sequential)> _
       Public Structure EXPSTRUCT

        Dim iIntType As Integer
        Dim bBoolType As Boolean
        Dim lLongType As Long
        Dim dDoubleType As Double
        '   문자열인 경우 문자의 최대길이를 미리 정의합니다.
        <MarshalAs(UnmanagedType.ByValTStr, sizeConst:=2500)> _
        Dim sStringType As String
    End Structure



#Region "Sub 복합제어화면"




    Public Sub power_Read(ByVal FRM As Main)     '정전시대비 읽기
        Dim k As Integer, n As Integer '
        Dim cc As String
        Try
            cc = Format(Now(), "yyMM")
            'If Main.filesave.Open() = True Then Main.filesave.Close()
            FRM.filesave.FilePathName = SYS1 & cc & ".ini"
            If FRM.filesave.Open() = True Then
                For k = 0 To 20
                    bf1(k) = FRM.filesave.StringType.Read(Convert.ToInt32(k))
                Next k

                wat_all1 = Val(bf1(1))      '일관수량
                wat_all2 = Val(bf1(2))      '누적관수량
                ilsa1_temp = Val(bf1(4))    '누적일사량
                ilsa_day = Val(bf1(6))    '    '일누적일사량
                to_day = bf1(7)             '
                day_cnt = bf1(8)            '@@@@@
                tms_ch1 = Val(bf1(0))       '진행횟수
                guon2_cnt = 10
                n = 0
                For k = 0 To 11
                    old_sv(k) = Val(bf1(9).Substring(n + 0, 2))         'ec작동값구역구분
                    old_sph(k) = Val(bf1(10).Substring(n + 0, 2))         'ec작동값구역구분
                    n = n + 2
                Next k
                wt_int = bf1(11)
                ul_cnt_A(0) = bf1(12)
                tms_ch2 = Val(bf1(13))       '진행횟수
                cb_todayWatherStop = Val(bf1(14))
                ET_da(0) = Val(bf1(15))
                ET_da(1) = Val(bf1(16))
                WatherTotalCount = Val(bf1(17))
                dateCheck = Convert.ToDateTime(bf1(18))
                supplyInterval = Val(bf1(19))
                supplyInterval_End = Val(bf1(20))
                If supplyInterval <> 0 Then
                    fewday_stop = True
                Else
                    fewday_stop = False
                End If

            Else
                wat_all1 = 0     '일관수량
                wat_all2 = 0     '누적관수량
                ilsa1_temp = 0    '누적일사량
                ilsa_day = 0    '    '일누적일사량
                to_day = 0             '
                day_cnt = 0            '@@@@@
                tms_ch1 = 0       '진행횟수
                guon2_cnt = 10
                For k = 0 To 11
                    old_sv(k) = 12        'ec작동값구역구분
                    old_sph(k) = 10         'ph작동값구역구분
                Next k
                wt_int = 0
                ul_cnt_A(0) = 0
                tms_ch2 = 0       '진행횟수
                cb_todayWatherStop = 0
                ET_da(0) = 0
                ET_da(1) = 0
                WatherTotalCount = 0
                dateCheck = Now.Date
                supplyInterval = 0
                fewday_stop = False
                supplyInterval_End = 0
            End If
            FRM.filesave.Close()
        Catch exp As Exception
            exp.ToString()
        End Try
    End Sub

    Public Sub sev_power(ByVal FRM As Main) '정전시대비 저장\\\
        Dim cc As String, target As String
        Dim k As Integer, s1(20) As String
        '   파일에 읽기 및 쓰기 할 구조체를 정의 합니다.
        Try
            cc = Format(Now(), "yyMM")
            s1(0) = Format(tms_ch1, "#0")
            s1(1) = Format(wat_all1, "###0.00")
            s1(2) = Format(wat_all2, "#######0.0")
            s1(3) = Format(old_sv(0), "#0")            '
            s1(4) = Format(ilsa1_temp, "###0")
            s1(5) = Format(old_sv(1), "#0")            '
            s1(6) = Format(Val(ilsa_day), "#0.00")      '일누적일사량
            s1(7) = Format(Now(), "MMdd")
            s1(8) = Format(day_cnt, "#0")        '@@@@
            For k = 0 To 11
                s1(9) += Format(old_sv(k), "00")        '\\\
                s1(10) += Format(old_sph(k), "00")
            Next k
            s1(11) = Format(wt_int, "###0")        '@@@@
            s1(12) = Format(ul_cnt_A(0), "###0")        '@@@@ul_cnt(0)
            s1(13) = Format(tms_ch2, "#0")
            s1(14) = Format(cb_todayWatherStop, "#0")
            s1(15) = Format(ET_da(0), "#0") '제어용 증산
            s1(16) = Format(ET_da(1), "#0.0") '일증산량
            s1(17) = Format(WatherTotalCount, "00000") '일증산량
            s1(18) = dateCheck  '일증산량초기화 체크
            s1(19) = Format(supplyInterval, "#00")  '몇일간격 데이터
            s1(20) = Format(supplyInterval_End, "#00")  '몇일간격 데이터

            bootCheck = True

            '  If FRM.filesave.Open() = True Then FRM.filesave.Close()
            Main.filesave.FilePathName = SYS1 & cc & ".ini"
            ' 설정된 파일을 오픈합니다.
            If Main.filesave.Open() = True Then


                If Main.filesave.StringType.GetCount = 0 Then
                    For k = 0 To 20
                        Main.filesave.StringType.Write(s1(k))
                    Next k
                Else
                    For k = 0 To 20
                        Main.filesave.StringType.Write(s1(k), k, SmartX.SmartFile.WriteMode.Overwrite)
                    Next k
                End If

                

            Else
                target = SYS1
                Directory.CreateDirectory(target)
                Main.filesave.FilePathName = SYS1 & cc & ".ini"
                If Main.filesave.Open() = True Then

                    If Main.filesave.StringType.GetCount = 0 Then
                        For k = 0 To 20
                            Main.filesave.StringType.Write(s1(k))
                        Next k
                    Else
                        For k = 0 To 20
                            Main.filesave.StringType.Write(s1(k), k, SmartX.SmartFile.WriteMode.Overwrite)
                        Next k
                    End If

                   

                End If
            End If



            Main.filesave.Close()
        Catch exp As Exception
            exp.ToString()
        End Try
    End Sub

    Public Sub sev_wat(ByVal FRM As Main) '관수시간 저장
        Dim k As Integer, s1(1) As String, x As Integer
        '    파일에 읽기 및 쓰기 할 구조체를 정의 합니다.
        Dim aa As String
        Dim bb As String

        Dim cc As String, zz As String
        Dim n As Integer = zone
        Dim target As String
        Dim supplyData As String





        wda_rx(1) = "00000000000000000000000000000000000000000000000000000000000000000000"
        wda_rx(2) = "0"
        Try

            zz = Format(Now(), "yyMM\\")
            cc = Format(Now(), "MMdd")
            aa = Format(Now(), "yy-M-d") & " " & hor1
            bb = Format(Now(), "yy-M-d") & " " & st_time

            If Val(aa) > Val(bb) Then
                aa = Format(Now(), "yy-M-d") & " " & st_time
                bb = Format(Now(), "yy-M-d") & " " & hor1
            End If

            k = Val(DateDiff("n", bb, aa))

            If k < 0 Then
                k = 1440 + k
            End If

            WatherTotalCount = WatherTotalCount + k
            s1(0) = Format(Val(wat_gu), "0") & "@"
            If st_time = "0" Then
                s1(0) += " -: -" & "@"
                k = 0
            Else
                s1(0) += st_time & "@"
            End If

            s1(0) += hor1 & "@"   'stop_time& ","

            s1(0) += Format(Val(k), "000") & "@"
            oneSupplyAmount = Format(Val(k), "000")
            s1(0) += Convert.ToInt32(wat_so) & "@"

            For k = 1 To 12
                s1(0) += Format(Val(wat_mo(k)), "000") & "@"

            Next k

            For k = 1 To 12
                s1(0) += Format(Val(wat_time(k)), "000") & "@"
            Next k


            s1(0) += Format(Val(wat_bs), "0000") & "@"
            wda_rx(0) = 55

            wda_rx(2) = Format(Val(zone_gu), "0")





            s1(0) += Format(Val(zone_gu), "0") & "@"
            s1(0) += Format(Val(MODULE1.radio_SetBase(5)), "0") & "@"        '유량계유무
            s1(0) += Format(Val(selfSupply), "0") & "@"        '수동공급체크
            s1(0) += Format(Val(radio_AreaSet_SupplyType), "0") & "@"        '유량/시간 체크


            'For key1 As Integer = 1 To 12
            '    Dim key As String = "Area" + key1.ToString
            '    s1(0) += Format(areaSetDataList(key).ECValue.ToString, "0.0") & "@"       'ec
            'Next

            'For key2 = 1 To 12
            '    Dim key As String = "Area" + key2.ToString
            '    s1(0) += Format(areaSetDataList(key).PhValue.ToString, "0.0") & "@" 'ph
            'Next

            'For key3 = 1 To 12
            '    Dim key As String = "Area" + key3.ToString
            '    s1(0) += Format(areaSetDataList(key).PhValue.ToString, "0.0") & "@"     'do   [phg] 예비
            'Next


            wda_rx(1) = s1(0)


            ' If radio_AreaSet_SupplyType = 0 Then   '[phg180125 수정]
            supplyData = Format(wat_all1, "00.00") & Format(Val(radio_AreaSet_SupplyType), "0")
            'Else

            ' supplyData = Format(WatherTotalCount, "00000") & Format(Val(radio_AreaSet_SupplyType), "0")
            'End If




            FRM.fileSave2.FilePathName = DATAPATH2 & zz & Format(Now(), "dd")

            ' 설정된 파일을 오픈합니다.
            If FRM.filesave2.Open() = True Then
                FRM.filesave2.StringType.Remove(0)
                FRM.filesave2.StringType.Write(supplyData)
            Else

                target = DATAPATH2 & zz
                Directory.CreateDirectory(target)
                FRM.filesave2.FilePathName = DATAPATH2 & zz & Format(Now(), "dd")
                If FRM.filesave2.Open() = True Then
                    FRM.filesave2.StringType.Remove(0)
                    FRM.filesave2.StringType.Write(supplyData)
                Else

                End If
            End If




            FRM.fileSave3.FilePathName = DATAPATH & zz & cc

            Dim stringTest As String = DATAPATH & zz & cc
            ' 설정된 파일을 오픈합니다.

            If FRM.fileSave3.Open() = True Then
                FRM.fileSave3.StringType.Write(s1(0))
                x = FRM.fileSave3.StringType.GetCount()       'GetCount
                'textTset4 = "1/" + DATAPATH & zz & cc + "/" + stringTest.Length.ToString
                'tms_ch1 = tms_ch1 + 1
            Else
                target = DATAPATH & zz
                Directory.CreateDirectory(target)
                FRM.fileSave3.FilePathName = DATAPATH & zz & cc
                'textTset4 = "2/" + DATAPATH & zz & cc + "/" + stringTest.Length.ToString
                If FRM.fileSave3.Open() = True Then
                    FRM.fileSave3.StringType.Write(s1(0))
                    x = FRM.fileSave3.StringType.GetCount()                       ' tms_ch1 = tms_ch1 + 1
                    'textTset4 = "3/" + DATAPATH & zz & cc + "/" + stringTest.Length.ToString
                End If
            End If


            For k = 1 To 12
                wat_mo(k) = 0       '구역관수량리셋
                wat_time(k) = 0
            Next k


            wat_so = 0               '회차당관수량리셋
            selfSupply = 0          '복합/시간 제어 수동공급 
            ' zone_gu = 0
            FRM.fileSave3.Close()
            FRM.fileSave2.Close()

        Catch exp As Exception
            FRM.fileSave3.Close()
            FRM.fileSave2.Close()
            'textTset4 = "4/물 저장 오류남."
            'Main.fileSave.Close()
            ' MsgBox(exp.ToString)
            exp.ToString()
        End Try
    End Sub
    Public Sub data_sev(ByVal FRM As Main) '일사,온도 저장 그래프,경보
        Dim s1(8) As String
        Dim cc As String, zz As String
        Dim k As Integer
        Dim target As String

        '   파일에 읽기 및 쓰기 할 구조체를 정의 합니다.
        Try
            'wt_sv = wt_q(0)



            ts(1) = Val(Format(Val(temp_c(1)), "###0"))   '현재일사량###########
            ts(2) = Val(Format(Val(wt_sv_A), "##0"))    '토양습도

            If Val(Format(Val(temp_c(4)), "#0.0")) < 0 Then
                ts(3) = 0.0
            Else
                ts(3) = Val(Format(Val(temp_c(4)), "#0.0"))   '현재ph###########
            End If

            If Val(Format(Val(temp_c(3)), "#0.0")) < 0 Then
                ts(4) = 0.0
            Else
                ts(4) = Val(Format(Val(temp_c(3)), "#0.0"))   '현재ec###########
            End If

            ts(5) = Val(Format(Val(ilsa_day), "#0.00"))      '일누적일사량

            zz = Format(Now(), "yyMM\\")
            cc = Format(Now(), "MMdd")

            s1(0) = Format(Val(hor2), "0000")


            'temp_c(0) = -24
            If temp_c(0) >= 0 Then
                s1(0) += Format(Val(temp_c(0)), "000.0")    '토양온도
                ts(0) = Val(Format(Val(temp_c(0)), "000.0"))    '토양온도 
            Else
                s1(0) += Format(Val(temp_c(0)), "00.0")
                ts(0) = Val(Format(Val(temp_c(0)), "00.0"))    '토양온도
            End If

            s1(0) += Format(Val(ts(1)), "0000")
            s1(0) += Format(Val(ts(2)), "0000")
            s1(0) += Format(Val(ts(3)), "00.0")
            s1(0) += Format(Val(ts(4)), "00.0")
            s1(0) += Format(Val(ts(5)), "00.00")
            For k = 0 To 5
                s1(0) += Format(Val(Arl_on(k)), "0")        '경보저장
            Next k
            s1(0) += Format(Val(sun_1st), "0000")
            s1(0) += Format(DateAdd("n", 0, sunSet), "HHmm")
            s1(0) += Format(vpd_da(1), "0000")
            s1(0) += Format(ET_da(0), "0000")
            s1(0) += Format(ET_da(1), "0000")
            's1(0) += Val(Format(Val(wt_sv_B), "0000"))
            If temp_c_B >= 0 Then
                s1(0) += Format(Val(temp_c_B), "000.0")    '토양온도
            Else
                s1(0) += Format(Val(temp_c_B), "00.0")
            End If


            '  If FRM.filesave.Open() = True Then FRM.filesave.Close()
            FRM.filesave.FilePathName = SYS2 & zz & cc
            ' 설정된 파일을 오픈합니다.
            If Main.filesave.Open() = True Then
                Main.filesave.StringType.Write(s1(0))
            Else
                target = SYS2 & zz
                Directory.CreateDirectory(target)
                FRM.filesave.FilePathName = SYS2 & zz & cc
                If Main.filesave.Open() = True Then
                    Main.filesave.StringType.Write(s1(0))
                End If
            End If
            Main.filesave.Close()
            temp_cnt(1) = 0
            temp_b(1) = 0
        Catch exp As Exception
            exp.ToString()
        End Try
    End Sub


    Public Sub sev_arm(ByVal FRM As Main) '알람 저장
        Dim cc As String, target As String
        Dim s1(1) As String '
        '    파일에 읽기 및 쓰기 할 구조체를 정의 합니다.
        Try
            If Arl_on(4) = 1 Then Return
            Arl_on(4) = 1

            cc = Format(Now(), "yyMMdd")
            s1(0) = ""
            s1(0) += Format(Now(), "MM-dd    HH:mm:ss")
            s1(0) += Format(Val(Arl_on(0)), "00")
            s1(0) += Format(Val(Arl_on(1)), "00")
            s1(0) += Format(Val(Arl_on(2)), "00")
            s1(0) += Format(Val(Arl_on(3)), "00")
            s1(0) += Format(Val(er_bit), "00")
            s1(0) += Format(Val(Arl_on(12)), "00")
            s1(0) += Format(Val(Arl_on(6)), "00")
            'If Main.filesave.Open() = True Then Main.filesave.Close()
            Main.filesave.FilePathName = SYS3 & cc
            '  설정된 파일을 오픈합니다.
            If Main.filesave.Open() = True Then
                Main.filesave.StringType.Write(s1(0))
            Else
                target = SYS3
                Directory.CreateDirectory(target)
                Main.filesave.FilePathName = SYS3 & cc
                If Main.filesave.Open() = True Then
                    Main.filesave.StringType.Write(s1(0))
                End If
            End If
            Main.filesave.Close()
        Catch exp As Exception
            exp.ToString()
        End Try
    End Sub

    Public Sub sev_arm2(ByVal FRM As Main) '알람 저장
        Dim cc As String, target As String
        Dim s1(1) As String '
        '  파일에 읽기 및 쓰기 할 구조체를 정의 합니다.
        Try



            cc = Format(Now(), "yyMMdd")
            s1(0) = ""
            s1(0) += Format(Now(), "MM-dd    HH:mm:ss")
            s1(0) += Format(Val(Arl_on(0)), "00")
            s1(0) += Format(Val(Arl_on(1)), "00")
            s1(0) += Format(Val(Arl_on(2)), "00")
            s1(0) += Format(Val(Arl_on(3)), "00")
            s1(0) += Format(Val(today_watherStopBit), "00")
            s1(0) += Format(Val(Arl_on(12)), "00")
            s1(0) += Format(Val(Arl_on(6)), "00")
            'If Main.filesave.Open() = True Then Main.filesave.Close()
            Main.filesave.FilePathName = SYS3 & cc
            ' 설정된 파일을 오픈합니다.
            If Main.filesave.Open() = True Then
                Main.filesave.StringType.Write(s1(0))
            Else
                target = SYS3
                Directory.CreateDirectory(target)
                Main.filesave.FilePathName = SYS3 & cc
                If Main.filesave.Open() = True Then
                    Main.filesave.StringType.Write(s1(0))
                End If
            End If
            Main.filesave.Close()
        Catch exp As Exception
            exp.ToString()
        End Try
    End Sub


    Public Sub arm_Read(ByVal FRM As Data_Search, ByVal cc As String)     '알람저장읽기

        Dim astr As String
        Dim j As Integer, x As Integer, k As Integer

        Try
            'For j = 0 To 40
            'Arl_buff(j) = "-"
            'Next j

            If FRM.Sav_ini3.Open() = True Then FRM.Sav_ini3.Close()

            FRM.Sav_ini3.FilePathName = SYS3 & cc

            If FRM.Sav_ini3.Open() = True Then
                x = FRM.Sav_ini3.StringType.GetCount()
                k = x
                If x > 100 Then
                    armCount = 100
                Else
                    armCount = x
                End If
                For j = 0 To x - 1

                    '  astr = FRM.Sav_ini3.StringType.Read(Convert.ToInt32(k - 1))
                    astr = FRM.Sav_ini3.StringType.Read(k - 1)
                    astr = astr.Trim()

                    Arl_buff(j) = astr
                    k = k - 1

                Next j
            End If

            FRM.Sav_ini3.Close()
        Catch exp As Exception

            exp.ToString()
        End Try
    End Sub
    Public Sub data_sev3(ByVal FRM As Main) '시스템상태저장
        Dim s1(1) As String, target As String
        Dim cc As String

        '  파일에 읽기 및 쓰기 할 구조체를 정의 합니다.
        Try
            cc = Format(Now(), "dd") & ".000"
            s1(0) = Format(Val(cur.hour & cur.min), "0000")
            s1(0) += Format(Val(rest_bit), "0")                                  '리부팅  
            s1(0) += Format(Val(er_bit), "0")                                     '관수중지
            s1(0) += Format(Val(S0CK1(3)), "0")                                  '오늘운전중지
            '   s1(0) += Format(Val(ujjg), "0")   '                                 '운전주기
            s1(0) += Format(Val(radio_ControlMode(0)), "0")   '                                  '운전방식
            s1(0) += Format(Val(S0ST_BT1), "0")                              '관수시작
            s1(0) += Format(Val(S0ST_BT), "0")                               '일시정지
            s1(0) += Format(Val(tms_ch1), "00")                               '진행횟수
            s1(0) += Format(Val(gu_no), "00")                                 '구역구분

            ' If FRM.filesave.Open() = True Then FRM.filesave.Close()
            FRM.filesave.FilePathName = SYS4 & cc
            ' 설정된 파일을 오픈합니다.
            If Main.filesave.Open() = True Then
                Main.filesave.StringType.Remove(0)
                Main.filesave.StringType.Write(s1(0))
            Else
                target = SYS4
                Directory.CreateDirectory(target)
                Main.filesave.FilePathName = SYS4 & cc
                If Main.filesave.Open() = True Then
                    Main.filesave.StringType.Remove(0)
                    Main.filesave.StringType.Write(s1(0))
                End If
            End If
            Main.filesave.Close()
        Catch exp As Exception
            exp.ToString()
        End Try
    End Sub

    Public Sub start_bak()  '

        Try
            Dim SourceDir As String = "SD Card\\YWSH\\SET\\"  '"flash disk\\run\\"                                            '소스 디렉토리
            Dim TargetDir As String = "flash disk\\run\\YSET\\"   '"SD Card\\WSH\\SET\\"                                                    ' 복사될 디렉토리
            Dim arryFileName(System.IO.Directory.GetFiles(SourceDir).Length) As String  '소스 디렉토리의 파일수 만큼 배열을 잡아둔다
            Dim tmpFileInfo As System.IO.FileInfo
            Dim cntFileCount As Integer = 0

            For Each FileFullName As String In System.IO.Directory.GetFiles(SourceDir)         '소스 디렉토리의 파일을 가져온다
                tmpFileInfo = New System.IO.FileInfo(FileFullName)
                arryFileName(cntFileCount) = tmpFileInfo.Name                                              '가져온 경로와 파일명에서 파일명만 추출

                '소스 디렉토리에서 추출한 파일을 타겟 디렉토리로 복사
                System.IO.File.Copy(SourceDir + "\" + arryFileName(cntFileCount), TargetDir + "\" + arryFileName(cntFileCount), True)
                cntFileCount = cntFileCount + 1
            Next

        Catch exp As Exception
            exp.ToString()
        End Try
    End Sub


    Public Sub CheckData_Save(ByVal FRM As Main)

        Dim target As String

        ' 파일에 읽기 및 쓰기 할 구조체를 정의 합니다.
        Try

            If FRM.filesave.Open() = True Then FRM.filesave.Close()
            FRM.filesave.FilePathName = SYS1 & "WatchDogCheck.ini"
            ' 설정된 파일을 오픈합니다.
            If Main.filesave.Open() = True Then
                Main.filesave.StringType.Remove(0)
                Main.filesave.StringType.Write("1")
            Else
                target = fileCheck
                Directory.CreateDirectory(target)
                FRM.filesave.FilePathName = SYS1 & "WatchDogCheck.ini"
                If Main.filesave.Open() = True Then
                    Main.filesave.StringType.Remove(0)
                    Main.filesave.StringType.Write("1")
                End If
            End If
            Main.filesave.Close()

        Catch exp As Exception
            exp.ToString()
        End Try
    End Sub


    Public Sub PassWord_Save(ByVal FRM As Main)

        Dim target As String

        '   파일에 읽기 및 쓰기 할 구조체를 정의 합니다.
        Try
            If FRM.filesave.Open() = True Then FRM.filesave.Close()
            FRM.filesave.FilePathName = fileCheck & "password.ini"
            ' 설정된 파일을 오픈합니다.
            If Main.filesave.Open() = True Then
                Main.filesave.StringType.Remove(0)
                Main.filesave.StringType.Write(paswd)
            Else
                target = fileCheck
                Directory.CreateDirectory(target)
                FRM.filesave.FilePathName = fileCheck & "password.ini"
                If Main.filesave.Open() = True Then
                    Main.filesave.StringType.Remove(0)
                    Main.filesave.StringType.Write(paswd)
                End If
            End If
            Main.filesave.Close()

        Catch exp As Exception
            exp.ToString()
        End Try
    End Sub


    Public Sub PassWord_Read(ByVal FRM As Main)     '데이터저장읽기
        Dim target As String

        Try

            If FRM.filesave.Open() = True Then FRM.filesave.Close()
            FRM.filesave.FilePathName = fileCheck & "password.ini"

            If FRM.filesave.Open() = True Then
                paswd = FRM.filesave.StringType.Read(0)

                If paswd = "" Then
                    paswd = "0000"
                End If


            Else
                target = fileCheck
                Directory.CreateDirectory(target)
                FRM.filesave.FilePathName = fileCheck & "password.ini"
                If Main.filesave.Open() = True Then
                    paswd = "0000"
                End If

            End If

            Main.filesave.Close()

        Catch exp As Exception

            exp.ToString()
        End Try


    End Sub
#End Region

    Public Sub SettingData_Save()

        Dim cc As String, target As String, zz As String
        Dim s1(1) As String '



        '  파일에 읽기 및 쓰기 할 구조체를 정의 합니다.
        Try
            Dim mixTime1 As Integer = 0
            Dim mixTime2 As Integer = 0
            Dim mixTime3 As Integer = 0
            Dim mixTime1_2 As Integer = 0
            Dim time1 As Integer = 0
            Dim self As Integer = 0


            For j = 0 To 11
                If MODULE1.cb_SetComplex1_time1(j) = True Then
                    mixTime1 += 1
                End If

                If MODULE1.cb_SetComplex1_time2(j) = True Then
                    mixTime2 += 1
                End If

                If MODULE1.cb_SetComplex1_time3(j) = True Then
                    mixTime3 += 1
                End If

                If MODULE1.cb_SetComplex2_time1(j) = True Then
                    mixTime1_2 += 1
                End If

                If MODULE1.cb_Set_Time_Supply_Area(j) = True Then
                    time1 += 1
                End If

                If MODULE1.cb_ControlMode(j) = True Then
                    self += 1
                End If
            Next


            zz = Format(Now(), "yyMM\\")
            cc = Format(Now(), "MMdd")
            s1(0) = ""

            s1(0) += Format(Now(), "MM-dd    HH:mm:ss") + ","         '시간

            s1(0) += MODULE1.radio_ControlMode(0).ToString() + ","         '제어방식
            s1(0) += MODULE1.radio_AreaSet_SupplyType.ToString() + ","         '공급단위

            For i = 1 To 12
                Dim key As String = "Area" + i.ToString

                s1(0) += Math.Round(MODULE1.areaSetDataList(key).ECValue, 1).ToString() + "/"
                s1(0) += Math.Round(MODULE1.areaSetDataList(key).PhValue, 1).ToString() + "/"

                If MODULE1.radio_AreaSet_SupplyType = 0 Then
                    s1(0) += MODULE1.areaSetDataList(key).SupplyAmount.ToString() + ","

                Else
                    s1(0) += MODULE1.areaSetDataList(key).SupplyTime.ToString() + ","
                End If


            Next

            If MODULE1.radio_ControlMode(0) = 0 Then
                s1(0) += mixTime1.ToString() + "/" + mixTime2.ToString + "/" + mixTime3.ToString() + "/" + mixTime1_2.ToString() + ","
            ElseIf MODULE1.radio_ControlMode(0) = 1 Then
                s1(0) += time1.ToString() + ","
                testtest = 1
            Else
                s1(0) += self.ToString() + ","
                testtest = 2
            End If


            For k = 0 To 5
                s1(0) += MODULE1.radio_SetAlert(k).ToString + "@"
            Next

            s1(0) += ","

            s1(0) += Base_SettingValue.AreaSetting.ToString + "@" + Base_SettingValue.Area2.ToString + "@" + Base_SettingValue.Area3.ToString + ","         '그룹제어




            Dim stringTest As String = SYS5 & zz & cc
            Main.fileSave3.FilePathName = stringTest
            ' 설정된 파일을 오픈합니다.

            If Main.filesave3.Open() = True Then
                Main.filesave3.StringType.Remove(0)
                Main.filesave3.StringType.Write(s1(0))
                '  x = Main.fileSave3.GetCount
                'textTset4 = "1/" + DATAPATH & zz & cc + "/" + stringTest.Length.ToString
                'tms_ch1 = tms_ch1 + 1
            Else
                target = SYS5 & zz
                Directory.CreateDirectory(target)
                Main.filesave3.FilePathName = SYS5 & zz & cc
                'textTset4 = "2/" + DATAPATH & zz & cc + "/" + stringTest.Length.ToString
                If Main.filesave3.Open() = True Then
                    Main.filesave3.StringType.Remove(0)
                    Main.filesave3.StringType.Write(s1(0))
                    '  x = Main.fileSave3.GetCount
                    ' tms_ch1 = tms_ch1 + 1
                    'textTset4 = "3/" + DATAPATH & zz & cc + "/" + stringTest.Length.ToString
                End If
            End If



            Main.fileSave3.Close()
        Catch exp As Exception
            textTset4 = "저장오류"
            Main.fileSave3.Close()
            exp.ToString()
        End Try
    End Sub


    Public Sub SolarDataSave()
        Dim target As String
        Dim s1 As String '



        '  파일에 읽기 및 쓰기 할 구조체를 정의 합니다.
        Try
            Dim mixTime1 As Integer = 0
            Dim mixTime2 As Integer = 0
            Dim mixTime3 As Integer = 0
            Dim mixTime1_2 As Integer = 0
            Dim time1 As Integer = 0
            Dim self As Integer = 0



            s1 = ""

            s1 += Format(Now().AddDays(-1), "yyyyMMdd") + "/" + Format(ilsa_day, "0.00") + "/" + Format(wat_all1, "0.00")





            ' textTset10 = s1 'Format(Now(), "yyyyMMdd") & "/" & ilsa_day.ToString & "/" & wat_all1.ToString


            Main.fileSave4.FilePathName = SYS6

            Dim stringTest As String = SYS6
            ' 설정된 파일을 오픈합니다.

            If Main.fileSave4.Open() = True Then
                ' Main.filesave3.StringType.Remove(0)
                Main.fileSave4.StringType.Write(s1)
                '  x = Main.fileSave3.GetCount
                'textTset4 = "1/" + DATAPATH & zz & cc + "/" + stringTest.Length.ToString
                'tms_ch1 = tms_ch1 + 1
            Else
                target = "SD Card\\YSET\\DATA0"
                Directory.CreateDirectory(target)
                Main.fileSave4.FilePathName = SYS6
                'textTset4 = "2/" + DATAPATH & zz & cc + "/" + stringTest.Length.ToString
                If Main.fileSave4.Open() = True Then
                    'Main.filesave3.StringType.Remove(0)
                    Main.fileSave4.StringType.Write(s1)
                    '  x = Main.fileSave3.GetCount
                    ' tms_ch1 = tms_ch1 + 1
                    'textTset4 = "3/" + DATAPATH & zz & cc + "/" + stringTest.Length.ToString
                End If
            End If

            textTset5 = Date.Now.ToString + "/" + ilsa_day.ToString + "/" + wat_all1.ToString

            Main.fileSave4.Close()
        Catch exp As Exception
            textTset5 = "에러발생"
            Main.fileSave4.Close()
            exp.ToString()
        End Try
    End Sub

    Public Sub ErrorDataSave(ByRef value As Integer)
        Dim cc As String, target As String, zz As String
        Dim s1(1) As String '



        '파일에 읽기 및 쓰기 할 구조체를 정의 합니다.
        Try
            Dim mixTime1 As Integer = 0
            Dim mixTime2 As Integer = 0
            Dim mixTime3 As Integer = 0
            Dim mixTime1_2 As Integer = 0
            Dim time1 As Integer = 0
            Dim self As Integer = 0

            Main.SmartMemory1.MemoryStatusInformationUpdate()

            s1(0) += Format(Now(), "yyyyMMdd-HH:mm") + "/ 프로그램 램 사용량:" + Main.SmartMemory1.UseProgramMemoryPercent.ToString("0.00") + _
             "%/ 스토리지 램 사용량:" + Main.SmartMemory1.UseStorageMemoryPercent.ToString("0.00") + _
             "%/ cpu 사용량" + Main.SmartMemory1.GetCPUUsage.ToString() + "%"





            Main.fileSave3.FilePathName = SYS7

            Dim stringTest As String = SYS7
            ' 설정된 파일을 오픈합니다.

            If Main.fileSave3.Open() = True Then
                Main.fileSave3.StringType.Write(s1(0))
                '  x = Main.fileSave3.GetCount
                'textTset4 = "1/" + DATAPATH & zz & cc + "/" + stringTest.Length.ToString
                'tms_ch1 = tms_ch1 + 1
            Else
                target = "flash disk\\YSET\\DATA0"
                Directory.CreateDirectory(target)
                Main.fileSave3.FilePathName = SYS7
                'textTset4 = "2/" + DATAPATH & zz & cc + "/" + stringTest.Length.ToString
                If Main.fileSave3.Open() = True Then
                    Main.fileSave3.StringType.Write(s1(0))
                    '  x = Main.fileSave3.GetCount
                    ' tms_ch1 = tms_ch1 + 1
                    'textTset4 = "3/" + DATAPATH & zz & cc + "/" + stringTest.Length.ToString
                End If
            End If



            Main.fileSave3.Close()
        Catch exp As Exception
            textTset4 = "저장오류"
            Main.fileSave3.Close()
            exp.ToString()
        End Try
    End Sub


    Public Sub HardCheck()
        Dim target As String
        Dim s1(1) As String '



        ' 파일에 읽기 및 쓰기 할 구조체를 정의 합니다.
        Try


            Main.SmartMemory1.MemoryStatusInformationUpdate()

            s1(0) = ""

            s1(0) += Format(Now(), "yyyyMMdd-HH:mm") + "/ 프로그램 램 사용량:" + Main.SmartMemory1.UseProgramMemoryPercent.ToString("0.00") + _
            "%/ 스토리지 램 사용량:" + Main.SmartMemory1.UseStorageMemoryPercent.ToString("0.00") + _
            "%/ cpu 사용량" + Main.SmartMemory1.GetCPUUsage.ToString() + "%"








            Main.fileSave3.FilePathName = SYS8

            Dim stringTest As String = SYS8
            ' 설정된 파일을 오픈합니다.

            If Main.fileSave3.Open() = True Then
                Main.fileSave3.StringType.Write(s1(0))
                '  x = Main.fileSave3.GetCount
                'textTset4 = "1/" + DATAPATH & zz & cc + "/" + stringTest.Length.ToString
                'tms_ch1 = tms_ch1 + 1
            Else
                target = "flash disk\\YSET\\DATA0"
                Directory.CreateDirectory(target)
                Main.fileSave3.FilePathName = SYS8
                'textTset4 = "2/" + DATAPATH & zz & cc + "/" + stringTest.Length.ToString
                If Main.fileSave3.Open() = True Then
                    Main.fileSave3.StringType.Write(s1(0))
                    '  x = Main.fileSave3.GetCount
                    ' tms_ch1 = tms_ch1 + 1
                    'textTset4 = "3/" + DATAPATH & zz & cc + "/" + stringTest.Length.ToString
                End If
            End If



            Main.fileSave3.Close()
        Catch exp As Exception
            textTset4 = "저장오류"
            Main.fileSave3.Close()
            exp.ToString()
        End Try
    End Sub


End Module


