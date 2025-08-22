Module MODULE1
#Region "메세지 박스"
    Enum MsgBoxMenu

        WatherSupplyTotal = 0 '관수 총량 초기화
        TodaySupplyCount = 1 '오늘공급횟수
        InitSettingError = 2 '초기설정 에러
        PasswordError = 3 ' 패스워드에러
        DataBackUp = 4 ' 데이터 백업
        DataLoad = 5 ' 데이터불러오기
        SupplyError = 6 '공급중에러
        BackUpError = 7 '저장에러
        LoadError = 8 '로드 에러
        Save = 9 '저장
        TodayWatherStop = 10 '오늘 공급정지
        TodayWatherStopCancle = 11 '오늘 공급정지 해제
    End Enum


#End Region

#Region "폼 박스"
    Enum ShowMenu

        none = 0 '관수 총량 초기화
        password = 1 '오늘공급횟수
        password2 = 2 '초기설정 에러
        msg = 3
        save = 4

    End Enum


#End Region


#Region "RUNPATH"
    Public Const RUNPATH = "flash disk\\run\\YSET\\" '"SD Card\\WSH\\SET\\"
    Public Const DATAPATH = "SD Card\\YWSH\\DATA1\\"
    Public Const DATAPATH2 = "SD Card\\YWSH\\DATA3\\"
    Public Const SYS1 = "SD Card\\YWSH\\INI\\"
    Public Const SYS2 = "SD Card\\YWSH\\DATA2\\"
    Public Const SYS3 = "SD Card\\YWSH\\ARM\\"
    Public Const SYS4 = "SD Card\\YWSH\\dw_data\\"
    Public Const SYS5 = "SD Card\\YWSH\\Setting\\"
    Public Const SYS6 = "SD Card\\YSET\\DATA0\\data.ini"
    Public Const SYS7 = "SD Card\\error"
    Public Const SYS8 = "SD Card\\Hard"
    Public Const flash = "SD Card\\YWSH\\SET\\" '"flash disk\\run\\"
    Public Const fileCheck = "flash disk\\FileCheck\\" '"flash disk\\run\\"

#End Region


#Region "cur As TIME_BF"
    Structure TIME_BF
        Public year As String
        Public month As String
        Public day As String
        Public hour As String
        Public min As String
        Public sec As String
        Public yu As String
        Public yu1 As String

    End Structure
    Public cur As TIME_BF
#End Region
#Region "pp_BF1"
    Public Class pp_BF1
        Public ph_qp(200) As Single     '저장큐
        Public ec_qp(200) As Single       '저장큐
    End Class
#End Region

#Region "GRAPH_bf"
    Public Class GRAPH_BF2
        Public fAi(5) As String, flg As Boolean
    End Class

    Public Class GRAPH_BF1
        Public fAi(14) As String, flg As Boolean
    End Class
#End Region

#Region "data_bf"
    Public Class data_BF1
        Public fai(36) As String

        Public supplyType As String           '공급방식
        Public startTime As String            '시작시간
        Public StopTime As String             '종료시간
        Public supplyTime As Integer           '공급시간
        Public supplyAmount As Double           '공급량
        Public watherAmout(12) As Double       '구역간 공급유량
        Public watherTime(12) As Integer        '구역간 공급시간
        Public outWather As String            '퇴수량
        Public areaType As String            '퇴수량
        Public flowMeterCheck As String       '유량계체크
        Public selfControlCheck As String     '수동제어 체크
        Public viewTypeCheck As String ' 유량/시간 체크
        Public etc As String                  '기타

    End Class
    Public da_Buf As New List(Of data_BF1)
    Public setting_Buf As New List(Of settingData)
#End Region



#Region "settingdata_bf"
    Public Class settingData
        Public datetime As String          '시간
        Public controlMod As String        '제어방식
        Public supplyType As String        '공급단위
        Public ec(12) As String        'ec,ph, 공급량
        Public ph(12) As String        'ec,ph, 공급량
        Public amount(12) As String        'ec,ph, 공급량
        Public supplyData(12) As String        'ec,ph, 공급량
        Public areaCount As String         '공급할 구역 체크
        Public errorData(6) As String      '경보데이터
        Public gropData(3) As String       '그룹데이터
    End Class
    Public da_Buf1 As New List(Of data_BF1)
    Public settingData_Buf As New List(Of settingData)
#End Region

#Region "LIN_BF"
    'Public Class zone_BF
    '    Public S0LB1(6) As Single    'EC,PH,DO,관수량,구간세척시간
    '    Public S0LB2(6) As Integer ',체크박스6개

    'End Class
    'Public Class LIN_BF
    '    Public gg As New List(Of zone_BF)
    '    'Public S0LB1(6) As Single    'EC,PH,DO,관수량,구간세척시간
    '    'Public S0LB2(6) As Integer ',체크박스6개

    'End Class
    'Public zon As New List(Of LIN_BF)


    'Public Class LIN_BF1
    '    Public S1CK1(12) As Integer     '시간제어체크1-12
    '    Public S2CK1(12) As Integer     '복합제어체크1-12   
    '    Public S2CK2(12) As Integer     '복합제어체크1-12   
    '    Public S2CK3(12) As Integer     '복합제어체크1-12   
    '    Public S0CK3(12) As Integer    '수동1회작동구역


    'End Class
    'Public gs As New List(Of LIN_BF1)
#End Region


#Region "변수값 선언"
    '---------2지역 변수
    Public fu_cnt As Single '우성유량계
    Public ex_x(2) As Single       '누적일사량
    Public ilsa2_1_temp As Single       '누적일사량
    Public ilsa_set2_1 As Single     '2지역설정일사량
    Public tms_on2_1 As Integer     '복합제어작동시간대
    'Public tms_per2_1 As Integer     '복합제어에따라제한
    Public guon2_1_cnt As Integer     '최소시간
    Public guon3_1_cnt As Integer     '최대시간
    Public guon5_1_cnt As Integer     '작동버튼지연시간
    Public sok_err_cnt As Integer
    Public sok_err_cnt2 As Integer
    Public sok_tcp_err As Boolean = False
    Public sok_tcp_bit As Integer = 0
    Public sok_reconnectCheck As Boolean = False
    Public sok_ok_cnt As Integer

    '----------------------------
    Public sunRize As String   '일출시간
    Public sunSet As String   '일목시간
    Public sun_1st As Integer   '시작시간
    Public sun_1ss As Integer   '종료시간
    Public out_bit As Integer   '외부입력체크
    Public out_cnt As Integer   '외부입력체크
    '----------------------
    Public temp_x(5) As Integer
    Public pv_no As Integer              '홍합/직접공급구분0=혼합
    Public zone_gu As Integer              '공급지역저장
    Public zone_tx As String                 '공급구역
    Public m_Val As Integer
    Public m_cnt As Integer
    Public bak_bit As Integer

    Public ph_ds(12) As Single     '
    Public ec_ds(12) As Single       '
    Public u_cnt As String
    Public w_cnt As Integer
    Public wt_q(2000) As Single       '수분저장큐
    Public wt_sv_A As Single        '수분저장값
    '  Public wt_sv_B As Single        '수분저장값
    Public wt_int As Integer       '수분기준값
    Public wc_cnt As Integer

    Public wt_P(20) As Single       '수분평균값
    Public wt_PC As Integer       '수분평균값카운터
    Public th_P(10) As Single       '무선온도평균값
    Public th_PC As Integer        '온도평균값카운터

    'Public clpBtn(1) As PictureBox
    'Public pbTest1(2) As PictureBox     '양액통 이미지 
    'Public pbTest2(1) As PictureBox

    Public tm_150ms As Integer          '타이머     '===================
    Public tm_250ms As Integer          '타이머     '===================
    Public rx_ert As Integer              '수신에라

    Public hour3 As Integer
    Public sec_vn As Integer
    Public pay_lk As Integer = 0        '패스워드
    Public pay_cont As Integer = 0        '패스카운터
    Public up_bit As Integer = 0        '유랑펄스체크
    Public uuu As Integer           '임시작동방식
    Public rsave As Integer       '레지스트저장
    Public otx_bit As Integer
    Public rx_out(40) As String
    Public rx_out2(40) As String
    Public temp(6) As Integer        '확장온도
    Public humi(6) As Integer       '확장습도

    Public zero_bit As Integer        '날자변경
    Public ox_cnt As Integer       '온오프카운터
    Public ox_bit As Integer       '온오프비트

    Public old_set(5) As Integer       '이전설정
    Public oldv_bit(5) As Integer       '지연처음
    Public old_on(5) As Integer       '작동값
    Public old_sv(12) As Integer       'ec기억값
    Public old_sph(12) As Integer       'ph기억값
    Public old_tm(1) As Integer        '
    Public ph_q(20) As Single           '저장큐
    Public ec_q(20) As Single           '저장큐
    Public do_q(20) As Single       '저장큐

    Public main_ebt As String = ""   '메인화면 상태표시
    ' Public mt_1 As String       '임시

    Public jg_gb As Integer = 0         '양액원수구분
    Public day_cnt As Integer = 0       '일간운전 날자 
    Public day_bit As Integer = 0       '자정에 초기화
    Public vb_bit As Integer = 0        '양액체크
    Public vb_con0(5) As Integer      '양액 밸브작이전값
    Public vb_con(5) As Integer       '양액 밸브작동 량
    Public vb_r(5) As Integer       '양액 최저 량
    Public vb_f(5) As Integer       '양액 최고

    Public sts_bit As Integer       '일시정지체크
    Public yi_day As Integer = 0       '요일구분
    '복합제어변수
    Public ilsa_day As Single = 0       '일누적일사량
    Public ilsa1_temp As Single = 0       '누적일사량
    Public ilsa_set1 As Single = 0     '설정일사량
    Public ilsa_set2 As Integer = 0     '시작설정일사량

    Public humi_bit As Integer     '수분평균값비트
    Public humi_buf(2) As Integer      '수분평균값
    Public ilsa_q As Integer       '누적일사값


    Public wat_all As Single = 0   '관수체크
    Public wat_all1 As Single = 0    '일관수량
    Public wat_all2 As Single = 0      '총관수량

    Public temp_a(6) As Single      '실제값
    Public temp_b(6) As Single     '누적값

    Public temp_d(6) As Single     '10번누적보정값
    Public temp_cnt(7) As Integer
    Public old_th(6) As Single      '이전값
    Public ts_aa(6) As Integer
    Public out_ec_A As Single         '배지
    Public out_ph_A As Single         '배지
    Public out_ec_B As Single         '배지
    Public out_ph_B As Single         '배지




    Public rxd_led As Integer
    Public gu_no As Integer = 0     '구역번호
    Public gu_cnt As Integer = 0     '3단계구분

    Public guon4_cnt As Single = 0     '관수유량체크
    Public on_cnt(5) As Integer     '양액밸브
    Public off_cnt(5) As Integer     '양액

    Public tms_ch1 As Integer = 0     '시간제어1일작동횟수
    Public tms_ch2 As Integer = 0   '복합제어임시1일작동횟수
    Public tms_on As Integer     '시간제어작동시간대
    Public tms_on2 As Integer     '복합제어작동시간대
    Public tms_on_bit As Integer = 0     '복합제어작동시간대
    Public tms_on2_bit As Integer = 0     '복합제어작동시간대
    Public tms_per As Integer = 100     '시간대제한
    Public tms_per1 As Integer = 100   '시간에따라제한
    Public tms_per2 As Integer = 100    '복합제어에따라제한
    Public tms_per3_A As Integer = 0     '복합제어에따라제한
    Public tms_per4_A As Integer = 0      '복합배액증상량에따라관수제한
    Public tms_per5_A As Integer      '복합배지온도에따라관수제한
    Public tms_per6_A As Integer      '복합배지수분에따라관수제한
    'Public tms_per3_B As Integer = 0     '복합제어에따라제한
    'Public tms_per4_B As Integer = 0      '복합배액증상량에따라관수제한
    'Public tms_per5_B As Integer      '복합배지온도에따라관수제한
    'Public tms_per6_B As Integer      '복합배지수분에따라관수제한
    Public tms_per2_1 As Integer     '2그룹복합제어에따라제한
    Public ts_day As Integer = 0     '일자경과일

    'Public WGRSAStartNum As Integer
    ''---------
    ' Public DSP_CH As Integer        '화면구분
    'Public ujjg As Integer     '운전주기

    '시간,유량선택
    Public day_uw(7) As Integer     '일간양액선택
    Public wk_uw(7) As Integer     '주간양액선택
    Public S0RB4 As Integer = 0     '양액원수
    Public S0SB1 As Integer = 0     '요일날자선택
    Public S0RB5 As Integer = 0     '구역선택
    Public S0LB0 As Integer = 0   '구간지연시간
    Public s0_jhw As Integer = 0   '자화기조절
    Public S0CK1(4) As Integer    '체크박스 산소,관수제한,자화기,오늘운전중지
    Public S0ST_BT As Integer = 0   '버튼운전정지/작동

    ' Public S0CK3(12) As Integer    '수동1회작동구역
    Public bf As String
    Public bf1(20) As String
    Public S0ST_BT3 As Integer      'pc 1회작동시작

    '관수시간 데이터 변수저장
    Public wat_gu As Integer = 0     '관수구분
    Public st_time As String = "0"      '시작시간
    Public stop_time As String = "0"    '종료시간
    Public wat_ro As Integer = 0     '관수량
    Public wat_mo(12) As Single     '구역관수량
    Public wat_time(12) As Single     '구역관수시간
    Public wat_so As Single = 0     '회차당관수량
    Public wat_bs As Single = 0     '퇴수량
    Public wat_old As Integer = 0     '10분이전관수량
    Public sev_bit As Integer = 0    '10분마다저장비트
    Public wat_old2 As Integer = 0      '1분관수량
    Public wat_old3 As Integer     '1분관수량
    Public wat_tim(5) As Integer     '공급량대비 대기시간조절량
    '그래프그리기
    Public tCode(144) As Integer        'graph화면
    Public uBuf As New List(Of GRAPH_BF2) '109
    Public ts(5) As Single          '일사#####################################
    Public gf_Buf As New List(Of GRAPH_BF1)
    Public pp As New List(Of pp_BF1)
    '데이터버퍼
    Public da_bit As String = "0"         '1한번읽기비트
    Public day_st As String = "0"             '선택날자
    Public x_cnt As Integer = 0    '데이터갯수
    Public k_cnt As Integer     '공급시간대
    Public smt_on As Integer     '스마트리모트 체크
    Public stx_Data As String         '송신




    '   Public S2CK13(4) As Integer    '제어체크11-15
    'Public S2CK14(6) As Integer    '제어체크12-15




    '초기설정0재배환경
    'Public ST0CB(11) As String      '재배환경

    Public paswd As String      '비밀번호
    Public adminPassword As String      '비밀번호
    Public sub_txt(2) As String      '비밀번호
    '초기설정1관수량
    Public ST1LT1(11) As Single       '관수개수
    Public ST1LT2(11) As Integer       '정식일자
    Public ST1CB(11) As Integer      '적용양
    Public ST1CK(1) As Single       '적용여부

    '초기설정2보정





    'Arl_Count(0)
    '초기설정4밸브작동시간

    ' Public ST6CB(9) As Integer      '밸브작동대기시간
    Public vel_cnt(5) As Integer      '밸브조절시간
    Public vel_cnt2(5) As Integer      '밸브조절시간
    Public old_vell(5) As Single      '밸브작동이전값
    Public old_vell2(5) As Single      '밸브작동이전값
    Public old_bit(5) As Single      '밸브작동상하한비트


    '초기설정4 테스터화면
    Public ST4_PT(30) As Integer     '포트출력
    Public gu_vbit As Integer      '구역출력
    Public test_bit1 As Integer      '교반기테스터
    Public test_bit2 As Integer
    Public test_bit3 As Integer  '순환펌프/공급펌프
    Public test_bit3_1 As Integer  '순환펌프/공급펌프
    Public test_bit3_2 As Integer  '순환펌프/공급펌프
    Public test_cnt As Integer

    Public chkSel As Boolean        'checkBox.check->ing flg

    Public CRC_Table_Hi(255) As Byte
    Public CRC_Table_Low(255) As Byte
    Public CRC16, S_ADD As Long

    Public rx_cont As Integer = 0
    Public ok(10) As Integer
    Public rx_buff(255) As Byte
    Public rx_data(255) As Byte
    Public rs485_buff(255) As Byte
    Public rx_buff3(100) As Byte
    Public rx_data3(100) As Byte
    Public port_da(2) As Byte
    Public sss1(1) As Single
    Public sss2(1) As Integer


    Public psd_ec As Single         'ec전체현재값
    Public psd_ec_o As Single         'ec전체현재값
    Public psd_ph As Single          'ph전체평균값
    Public psd_ph_o As Single          'ph전체평균값
    'Public psd_do(3) As Integer      'do전체평균값
    Public psd_cnt(3) As Integer     '전체평균값 카운터
    Public ZB_temp1_A(5) As Single         '1번센서
    Public ZB_temp1_B(5) As Single         '1번센서





    Public tap_no As Integer        '시간제어 지역
    Public re_bit As Integer            '
    Public zone As Integer      '    지역구분
    Public zone_bit(3) As Integer  '    지역설정비트
    Public ecph_buff As String
    Public ec_bm As Single '
    Public ph_bm As Single '
    Public Arl_ph As Integer    '경보
    Public total_lod As Single      '    최대무게

    Public zb_no As Integer    '


    Public my_ip As String         ' 
    Public my_id As String        '아이디
    Public code As String             '코드
    Public ct_ch As Integer             '제어채널
    Public ch_da As String             '제어값
    Public s_data As String         '수신데이터
    Public power As Integer             '

    Public SVC_ID As String          '아이디
    Public rx_no As Integer

    '-------------------------------------------------------------------------------------------------

    '기초사항 설정 변수

    Public radio_SetBase(20) As Integer '기초사항 설정 라디오 전체
    Public cb_SetBase(5) As Boolean ' 기초사항 설정 체크박스 전체 A
    '    Public cb_SetBase_B(5) As Boolean ' 기초사항 설정 체크박스 전체 B
    Public ud_SetBase(5) As Integer ' 기초사항 설정 업다운 전체
    Public date_SetBase(5) As Date ' 기초사항 설정 데이트 전제
    Public combo_SetBase(5) As Integer ' 기초사항 설정 콤보 박스 전체
    Public etc_SetBase As Boolean  '기초사항 별도 사용 방법
    Public cb_SetBaseAreaControl As Boolean '구역분리
    Public supplyInterval As Integer = 0  '몇일 간격 공급 주기
    Public supplyInterval_End As Integer = 0  '간격 공급 주기 마지막 공급날짜계산
    Public fewday_stop As Boolean = False   '공급주기  비트


    '원수펌프 정지 , 양액밸브조절, 교반기 설정

    Public radio_SetValve(5) As Integer '원수펌프 일시정지, 양액밸브 작동기준 라디오 
    Public cb_SetValve(3) As Boolean  ' 교반기 사용 설정 체크박스
    ' Public ud_SetValve_Stop(2) As Integer ' 원수펌프 일시정지 업다운
    Public ud_SetValve_agitator(5) As Integer ' 교반기 설정 업다운

    Public ud_SetValve_Weight(1) As Single  ' 배지무게
    Public ud_SetValve_Wather(1) As Integer ' Tdr 방식

    '경보설정

    Public radio_SetAlert(7) As Integer    '경보설정 라디오 전체

    Public ud_SetAlert_pHWarning(3) As Single   ' ph이상공급 경보 업다운
    Public ud_SetAlert_ECWarning(3) As Single   ' ec이상공급 경보 업다운
    Public ud_SetAlert_fluxWarning(3) As Single '유량 이상공급 경보 업다운
    Public ud_SetAlert_ReStart(3) As Single  ' 공급중후 재작동 업다운
    Public ud_SetAlert_pHValueWarning(3) As Single 'ph값 차이 경보 업다운

    Public cb_SetAlert_pHWarning(3) As Boolean    ' ph이상공급 경보 체크
    Public cb_SetAlert_ECWarning(3) As Boolean   ' ec이상공급 경보 체크
    Public cb_SetAlert_LowWaterWarning(3) As Boolean  ' 저수위 경보 체크
    Public cb_SetAlert_fluxWarning(3) As Boolean '유량 이상공급 경보 체크

    Public cb_SetAlert_pHValueWarning(3) As Boolean 'ph값 차이 경보 체크

    ''초기설정3경보
    'Public ST3CK1(2) As Integer     '체크박스경보
    'Public ST3CK2(3) As Integer     '체크박스경보
    'Public ST3CK3(3) As Integer     '체크박스경보
    'Public ST3CK4(3) As Integer     '체크박스경보
    'Public ST3CK5(3) As Integer     '체크박스경보
    'Public ST3CK6(3) As Integer     '체크박스경보

    'Public ST3LT1(8) As Single    '경보로우
    'Public Arl_Count(12) As Integer    '경보카운터
    Public Arl_on(12) As Integer    '경보
    Public Arl_buff(100) As String    '경보데이터



    '센서보정

    Public ud_SensorCorrenction(13) As Single

    ' Public ST2LT(8) As Single       '센서보정


    '컴퓨터 설정 , 데이터 백업

    Public radio_SetCom(5) As Integer  ' 서버연결 여부 , 원격 작동
    Public ud_SetCom(2) As Integer '통신포트
    Public cb_SetCom(2) As Boolean ' 패스워드

    'Public ST0LT(2) As Integer      '통신포트


    '구역설정

    Public radio_AreaSet_SupplyType As Integer ' 유량,시간공급 설정
    'Public S0RB3 As Integer  '

    Public areaSetDataList As Dictionary(Of String, AreaSet_DataStructure)
    'LIN_BF

    '제어방식
    Public radio_ControlMode(4) As Integer '제어방식

    Public cb_ControlMode(15) As Boolean ' 수동제어 공급할 구역 선택
    Public cb_mix_start As Boolean '복합제어 시작공급방식
    Public cb_mix_start_2 As Boolean '복합제어 시작공급방식

    Public cb_mix_start_Local As Boolean '복합제어 시작공급방식
    Public cb_mix_start_2_Local As Boolean '복합제어 시작공급방식
    '복합제어 1지역 세부설정

    Public cb_SetComplex1_time1(15) As Boolean '복합설정 1지역 세부설정 1시간대 구역
    Public cb_SetComplex1_time2(15) As Boolean '복합설정 1지역 세부설정 2시간대 구역
    Public cb_SetComplex1_time3(15) As Boolean '복합설정 1지역 세부설정 3시간대 구역
    Public cb_SetComplex1_Sun As Boolean '일출일몰 적용
    Public cb_SetComplex1_1(5) As Boolean '1시간대 체크박스
    Public cb_SetComplex1_2(5) As Boolean ' 2시간대 체크박스
    Public cb_SetComplex1_3(5) As Boolean '3시간대 체크박스
    Public label_SetComplex1_Sun(5) As Integer '일출 일몰 적용시간
    Public label_SetComplex1_time1(10) As Double  ' 1시간대 기타설정(시간, 누적일사, 기본대기,강제공급)
    Public label_SetComplex1_time2(10) As Double ' 2시간대 기타설정
    Public label_SetComplex1_time3(10) As Double ' 3시간대 기타설정
    Public radio_SetComplex1 As String  '3시간대 체크박스


    Public cb_SetComplex1_time1_Local(15) As Boolean '복합설정 1지역 세부설정 1시간대 구역
    Public cb_SetComplex1_time2_Local(15) As Boolean '복합설정 1지역 세부설정 2시간대 구역
    Public cb_SetComplex1_time3_Local(15) As Boolean '복합설정 1지역 세부설정 3시간대 구역
    Public cb_SetComplex1_Sun_Local As Boolean '일출일몰 적용
    Public cb_SetComplex1_1_Local(5) As Boolean '1시간대 체크박스
    Public cb_SetComplex1_2_Local(5) As Boolean ' 2시간대 체크박스
    Public cb_SetComplex1_3_Local(5) As Boolean '3시간대 체크박스
    Public label_SetComplex1_Sun_Local(5) As String '일출 일몰 적용시간
    Public label_SetComplex1_time1_Local(10) As String  ' 1시간대 기타설정(시간, 누적일사, 기본대기,강제공급)
    Public label_SetComplex1_time2_Local(10) As String ' 2시간대 기타설정
    Public label_SetComplex1_time3_Local(10) As String ' 3시간대 기타설정


    ' Public pb_SetComplex1_Sun(2) As Integer '일출일몰 전 후
    ' Public pb_SetComplex1_Sun_Local(2) As Integer '일출일몰 전 후 저장되기전
    Public cb_SetComplex1_Sunrize As Boolean
    Public cb_SetComplex1_Sunset As Boolean
    Public cb_SetComplex1_Sunrize_L As Boolean
    Public cb_SetComplex1_Sunset_L As Boolean

    ' 복합제어 2지역 세부설정
    Public cb_SetComplex2_time1(15) As Boolean '복합설정 2지역 세부설정 1시간대 구역
    Public cb_SetComplex2_time2(15) As Boolean '복합설정 2지역 세부설정 2시간대 구역
    Public cb_SetComplex2_time3(15) As Boolean '복합설정 2지역 세부설정 3시간대 구역
    Public cb_SetComplex2_Sun As Boolean '일출일몰 적용
    Public cb_SetComplex2_1(5) As Boolean '1시간대 체크박스
    Public cb_SetComplex2_2(5) As Boolean ' 2시간대 체크박스
    Public cb_SetComplex2_3(5) As Boolean '3시간대 체크박스
    Public label_SetComplex2_Sun(5) As Integer '일출 일몰 적용시간
    Public label_SetComplex2_time1(10) As Double  ' 1시간대 기타설정(시간, 누적일사, 기본대기,강제공급)
    Public label_SetComplex2_time2(10) As Double ' 2시간대 기타설정
    Public label_SetComplex2_time3(10) As Double ' 3시간대 기타설정

    Public cb_SetComplex2_time1_Local(15) As Boolean '복합설정 2지역 세부설정 1시간대 구역
    Public cb_SetComplex2_time2_Local(15) As Boolean '복합설정 2지역 세부설정 2시간대 구역
    Public cb_SetComplex2_time3_Local(15) As Boolean '복합설정 2지역 세부설정 3시간대 구역
    Public cb_SetComplex2_Sun_Local As Boolean '일출일몰 적용
    Public cb_SetComplex2_1_Local(5) As Boolean '1시간대 체크박스
    Public cb_SetComplex2_2_Local(5) As Boolean ' 2시간대 체크박스
    Public cb_SetComplex2_3_Local(5) As Boolean '3시간대 체크박스
    Public label_SetComplex2_Sun_Local(5) As String '일출 일몰 적용시간
    Public label_SetComplex2_time1_Local(10) As String  ' 1시간대 기타설정(시간, 누적일사, 기본대기,강제공급)
    Public label_SetComplex2_time2_Local(10) As String ' 2시간대 기타설정
    Public label_SetComplex2_time3_Local(10) As String ' 3시간대 기타설정


    'Public pb_SetComplex2_Sun(2) As Integer '일출일몰 전 후
    'Public pb_SetComplex2_Sun_Local(2) As Integer '일출일몰 전 후 저장되기전
    Public cb_SetComplex2_Sunrize As Boolean
    Public cb_SetComplex2_Sunset As Boolean
    Public cb_SetComplex2_Sunrize_L As Boolean
    Public cb_SetComplex2_Sunset_L As Boolean


    '복합제어 고급기능설정

    Public cb_SetComplex3_A(10) As Boolean  '복합설정 고급기능설정 체크박스
    Public label_solar_ECControl_C_A(3) As Single  '복합설정 일사량 적용 ec조절(흐린날)
    Public label_solar_ECControl_S_A(3) As Single  '복합설정 일사량 적용 ec조절(맑은날)
    Public label_WatherBase_ECSetting_A(8) As Single  '복합설정 배액EC기준으로EC공급량 조절
    Public label_OneDay_MAX_Supply_A(2) As Single  '복합설정 1일 최대 공급횟수
    Public label_Badge_low_A(5) As Single  '복합설정 배지함수량이 낮을때 추가공급
    Public label_Badge_high_A(3) As Single  '복합설정 배지함수량이 높을때 추가공급
    Public label_Badge_Temperature_A(5) As Single  '복합설정 배지온도에 따라 공급량 비례조절
    Public label_ET_A(7) As Single  '복합설정 증산량 대비 공급량 조절


    Public cb_SetComplex3_B(10) As Boolean  '복합설정 고급기능설정 체크박스
    Public label_solar_ECControl_C_B(3) As Single  '복합설정 일사량 적용 ec조절(흐린날)
    Public label_solar_ECControl_S_B(3) As Single  '복합설정 일사량 적용 ec조절(맑은날)
    'Public label_WatherBase_ECSetting_B(8) As Single  '복합설정 배액EC기준으로EC공급량 조절
    Public label_OneDay_MAX_Supply_B(2) As Single  '복합설정 1일 최대 공급횟수
    'Public label_Badge_low_B(5) As Single  '복합설정 배지함수량이 낮을때 추가공급
    'Public label_Badge_high_B(3) As Single  '복합설정 배지함수량이 높을때 추가공급
    'Public label_Badge_Temperature_B(5) As Single  '복합설정 배지온도에 따라 공급량 비례조절
    'Public label_ET_B(7) As Single  '복합설정 증산량 대비 공급량 조절




    'Public S2CB1(5) As Integer     '복합제어 시간15^^^^^^
    'Public S2CB2(5) As Integer     '복합제어 분15^^^^^^
    'Public S2CB3(3) As Integer     '복합제어 일사설정
    'Public S2CB4(3) As Integer     '복합제어 최소시간
    'Public S2CB5(3) As Integer     '복합제어 최대시간
    'Public S2CB6(11) As Integer     '복합제어 지습,온설정
    'Public S2CB7(11) As Integer     '복합제어  과수제한,증감
    'Public S2CB8(3) As Integer     '복합제어 시간폭,일사,죄대제한
    'Public S2CB9(3) As Integer     '복합제어 공급조절

    Public cb_Set_Time_Supply_Area(15) As Boolean ' 시간제어 공급할 구역선택(시간지정)
    Public cb_Set_Time_Supply_SupplySettingCheck As Boolean ' 시간제어 공급량 조절 적용
    '시간제어  시간지정 공급 1

    Public cb_Set_Time_SupplyTime_CheckSetting(30) As Boolean ' 시간제어 공급시간 세팅(시간지정)
    Public label_Set_Time_SupplyTime_TimeSetting(30) As Integer ' 시간제어 공급시간 세팅(시간지정)
    Public label_Set_Time_SupplyTime_AmonutSetting(30) As Integer ' 시간제어 공급시간 세팅(시간지정)
    Public cb_Set_time_onlyWater(30) As Boolean
    Public cb_Set_Time_SupplyTime_CheckSetting_2(30) As Boolean ' 시간제어 공급시간 세팅(시간지정)
    Public label_Set_Time_SupplyTime_AmonutSetting_2(30) As Integer ' 시간제어 공급시간 세팅(시간지정)
    Public cb_Set_time_onlyWater_2(30) As Boolean

    '시간제어 일정간격 공급
    ' Public cb_Set_Time_SupplyMeter_Area(15) As Boolean ' 시간제어 공급할 구역선택(일정간격)
    ' Public cb_Set_Time_SupplyMeter_SupplySettingCheck As Boolean ' 시간제어 공급량 조절 적용(일정간격)
    Public label_Set_Time_SupplyMeter_StartTime As Integer  ' 시간제어 시작시간(일정간격)
    Public label_Set_Time_SupplyMeter_EndTime As Integer  ' 시간제어 종료시간(일정간격)
    Public label_Set_Time_SupplyMeter_StartTime_old As String  ' 시간제어 시작시간(일정간격)
    Public label_Set_Time_SupplyMeter_EndTime_old As String  ' 시간제어 종료시간(일정간격)
    Public label_Set_Time_SupplyMeter_SupplyTime As Integer  ' 시간제어 공급간격(일정간격)
    Public label_Set_Time_SupplyMeter_SupplyAmount_A As Integer  ' 시간제어 공급량 조절(일정간격)
    Public label_Set_Time_SupplyMeter_SupplyAmount_B As Integer  ' 시간제어 공급량 조절(일정간격)
    Public cb_set_Time_SupplyMeter_Supply_A As Boolean '시간제어 A공급체크(일정간격)
    Public cb_set_Time_SupplyMeter_Supply_B As Boolean '시간제어 B공급체크(일정간격)
    Public cb_set_Time_SupplyMeter_water_A As Boolean '시간제어 A공급체크(일정간격)
    Public cb_set_Time_SupplyMeter_water_B As Boolean '시간제어 B공급체크(일정간격)

    Public label_Set_Time_SupplyMeter_sunrize As Integer '시간제어 일출
    Public label_Set_Time_SupplyMeter_sunset As Integer '시간제어 일몰
    Public cb_Set_Time_SupplyMeter_sunrize As Boolean    '시간제어 일출 사용
    Public cb_Set_Time_SupplyMeter_sunset As Boolean '시간제어 일몰 사용
    Public cb_Set_Time_SupplyMeter_sunrize_BA As Boolean    '시간제어 일출 전후
    Public cb_Set_Time_SupplyMeter_sunset_BA As Boolean '시간제어 일몰 전후
    '시간세부설정
    'Public S1CB1(22) As Integer     '시간제어적용15
    'Public S1CB2(22) As Integer     '시간제어시간15
    'Public S1CB3(22) As Integer     '시간제어분15
    'Public S1CB4(22) As Integer     '시간제어관수제한15
    'Public S1CB5(22) As Integer     '시간제어공급지역15
    'Public S1CK2(12) As Integer     '시간제어체크1-12-15~22까지


    '기타라인 설정

    Public radio_Set_EtcLine_D As Integer 'd라인 사용선택
    Public radio_Set_EtcLine_E As Integer 'e라인 사용선택

    Public ud_Set_EtcLine_D(3) As Integer 'd라인 흡입,정지
    Public ud_Set_EtcLine_E(3) As Integer 'e라인 흡입,정지

    '171109
    Public S0ST_BT1 As Integer = 0     '버튼1회운전정지/작동
    Public S0ST_BT2 As Integer       '2지역/ 작동스타트




    Public p_cnt As Integer       '평균값카운터
    '  Public radio_ControlMode(0) As Integer     '운전방식
    Public temp_c(6) As Single     '보정값
    Public temp_c_B As Single     '배지온도 B그룹
    Public ilsa_q_cnt_A(1) As Integer      '누적일사값카운터
    Public ilsa_q_cnt_B(1) As Integer      '누적일사값카운터
    Public vnt_cp_A(2) As Single     'ec,ph제한
    Public vnt_cp_B(2) As Single     'ec,ph제한
    Public tm_1m As Integer             '1분
    Public tm_10m As Integer            '10분
    Public hor1 As String
    Public hor2 As Integer
    Public ul_cnt_A(1) As Single       '배액 량
    Public ul_cnt_B(1) As Single       '배액 량
    Public mix_bit As Integer     '교반기작동조건
    Public mix_on As Integer     '교반기작동시간
    Public mix_off As Integer      '교반기대기시간
    Public mix_ch As Integer      '교반기전환
    Public coil_on As Integer      '자작동

    Public stso_bit(5) As Integer       '일시정지비트
    Public wda_rx(50) As String       '송신임시데이터
    Public rx_chk As Integer           ' 읽기보내기구분
    Public rx_bf2 As String           ' 임시저장' 
    Public rxdata_chk(10) As Integer        '설정저장구분  
    Public rxdata_bf As String          '설정저장구분 
    Public rx_on As Integer     '통신작동
    Public er_bit As Integer     '관수중지
    Public today_watherStopBit As Integer '오늘공급중지
    Public rest_bit As Integer = 0     '리부팅비트
    Public to_day As String     '오늘날자
    Public sok_err As Integer
    Public main_st As Integer = 0 '3ea
    Public ex_rxd_bit_A(4) As Integer       '확장통신
    Public ex_rxd_bit_B(4) As Integer       '확장통신
    Public ex_cnt_A(3) As Integer       '확장통신카운터
    Public ex_cnt_B(3) As Integer       '확장통신카운터
    Public ZB_BUF(1) As String    '무섬지그비데이터
    Public ZB_BUF_EX_A(2) As Single    '배지무게센서 지그비 데이터   0 온도 1 무게 2 함수량
    'Public ZB_BUF_EX_B(2) As Single    '배지무게센서 지그비 데이터   0 온도 1 무게 2 함수량
    Public ZB_ID(1) As String    '무섬지그비아이디
    Public guon1_cnt As Integer = 0     '구간지연
    Public guon2_cnt As Integer = 0     '최소시간
    Public guon3_cnt As Integer = 0   '최대시간
    Public guon5_cnt As Integer     '작동버튼지연시간
    Public Arl_Count(12) As Single    '경보카운터

    Public areaSupplyChangeCheck As Boolean = False '2지역 체크
    Public onLoad As Boolean = False

    Public isAlamClearCheck As Boolean = False

    Public deviceIp As String
    Public deviceSerialNumber As String
    Public devicePort As String
    Public deviceServerIP As String
    Public deviceGateway As String
    Public deviceEtcIP As String
    Public deviceEtcPort As String
    Public deviceVersion As String



    Public testTime1 As Integer
    Public agitatorTime As Integer
    Public testTime3 As Integer
    Public testTime4 As Integer

    Public loadError As String
    Public cb_todayWatherStop As Integer

    Public vpd_da(5) As Single   '증산량
    Public ET_da(3) As Single


    Public day_ET_da As Single '일 증산량 계산전
    Public SideAreaIndexValue As Double  '작물에 따른 옆면적지수 기본값

    Public out_ecAverage(10) As Single
    Public out_ecAverageValue As Single
    Public out_phAverage(10) As Single
    Public out_phAverageValue As Single
    Public out_AverageCount As Integer

    Public armCount As Integer
    Public WatherTotalCount As Integer
    Public TestCount As Integer
    Public selfSupply As Integer
    Public dateCheck As Date
    Public count2 As Integer
    Public oneSupplyAmount As Single



    Public test_up_bit As Integer        '유랑펄스체크 테스트용

    Public test_up_bit_Count As Integer        '유랑펄스체크 테스트 체크



    Public MoistureConTent_Max As Single
    '  Public MoistureConTent_Min As Single
    Public MoistureConTent_Min As Single

    Public MoistureConTent_Now As Single
    Public MoistureConTent_SenSer As Single
    Public MoistureConTent_Timer As String
    Public MoistureConTent_Count As Integer


    Public selectMsgBox As Integer
    Public showForm As Integer
    Public passwordClickCheck As Boolean


    Public textTset As Single
    Public textTset2 As Single
    Public textTset3 As String
    Public textTset4 As String
    Public textTset5 As String
    Public textTset6 As String
    Public textTset7 As String
    Public textTset8 As String
    Public textTset9 As String
    Public textTset10 As String
    Public textTset11 As String
    Public textTset12 As Integer
    Public textTset13 As String
    Public timeCount As Integer
    Public testCount11 As Integer = 0

    Public severCheck As Integer
    Public senserCheck_A As Integer
    Public senserCheck_B As Integer
    Public supplyUnit As Integer
    Public supplyTypeCode As Integer
    Public soket_main_ebt As Integer
    Public sbar_max As Integer
    Public sbar_value As Integer
    Public sok_err2 As Integer = 0

    Public Testoldv_bit(5) As Integer       '지연처음
    Public Testold_th(6) As Single      '이전값
    Public Testold_tm(1) As Integer
    Public Testold_set(5) As Integer       '이전설정
    Public Testvel_cnt(5) As Integer      '밸브조절시간
    Public firstCount As Integer = 0 '뷰어 초기 이벤트 카운터

    Public fluxCount As Integer = 0  '현재 유량계 카운팅 변수
    Public oldfluxCount As Integer = 0  '물 다준후 유량계 카운팅 변수

    'Public flux_add As Single = 0 '유량계 더해주는변수 테스트


    Public testtest As Integer = 0
    Public old_min As String = ""

    '--------------------------------------------
    Public RcvData As String = ""   '배지무게 센서 데이터
    Public temp_ADC2Volt() As Single = {2.484, 2.484, 2.484, 2.484} '무선환경센서 ADC->전압 변환 계수
    Public humidi_ADC2Volt() As Single = {2.484, 2.484, 2.484, 2.484} '무선환경센서 ADC->전압 변환 계수
    Public co2_ADC2Volt() As Single = {3.671, 3.671, 3.671, 3.671} '무선환경센서 ADC->전압 변환 계수
    Public temp_Volt(4) As Single '무선환경센서 온도센서 전압
    Public humidi_Volt(4) As Single '무선환경센서 온도센서 전압
    Public co2_Volt(4) As Single '무선환경센서 온도센서 전압

    Public onlyWather1 As Boolean = False
    Public onlyWather2 As Boolean = False

    Public cyclePumpCount As Integer = 0
    Public supplyPumpCount As Integer = 0
    Public waterPumpCount As Integer = 0

    Public bootCheck As Boolean = False




#End Region



#Region "ec ph 센서 보정"
    Public EC_Time_Count As Integer
    Public pH_Time_Count As Integer
   
    Public EC_ADC_Value As Single = 0
    Public EC_Low_Value As Single = 0
    Public EC_High_Value As Single = 0
    Public EC_ADC_Error As Boolean = False
    Public pH_ADC_Value As Single = 0
    Public pH_Low_Value As Single = 0
    Public pH_High_Value As Single = 0
    Public Ph_ADC_Error As Boolean = False
    Public EC_modOn As Boolean = False
    Public pH_modOn As Boolean = False


#End Region
    Public Com_Time_Count As Integer



    Public viewerBit As Boolean = False
    Public slaveUIBit As Boolean = False
    Public sendData As String = ""
    Public dsp_ec As Single
    Public dsp_ph As Single

End Module



