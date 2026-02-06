using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ScoreBoardManager : MonoBehaviour
{
    internal static ScoreBoardManager instance;

    internal MatchState matchState = MatchState.StandBy;
    internal TimeOut    timeOutState = TimeOut.None;

    [Header("경기 관련 UI")]
    public TextMeshProUGUI[] timerMatchTexts; // 경기 타이머 4자리 텍스트
    public TextMeshProUGUI[] shotClockTexts; // 샷클락 2자리 텍스트
    public TextMeshProUGUI[] timeOutTexts;  // 타임아웃 텍스트
    public TextMeshProUGUI quaterCountText; // 쿼터 카운트 텍스트
    public GameObject shotClockObj;
    public GameObject timeOutObj;

    [Header("팀A 관련 UI")]
    public TextMeshProUGUI teamA_Name_Text;
    public Image teamA_Logo_Image;
    public Image teamA_Background_Logo_Image;
    public TextMeshProUGUI[] teamA_Score_Texts;
    public TextMeshProUGUI[] teamA_Foul_Texts;
    public GameObject[] teamA_Foul_Gauge;
    public TextMeshProUGUI teamA_TOL_Count_Text;
    public GameObject[] teamA_Bonus_Gauge;

    [Header("팀B 관련 UI")]
    public TextMeshProUGUI teamB_Name_Text;
    public Image teamB_Logo_Image;
    public Image teamB_Background_Logo_Image;
    public TextMeshProUGUI[] teamB_Score_Texts;
    public TextMeshProUGUI[] teamB_Foul_Texts;
    public GameObject[] teamB_Foul_Gauge;
    public TextMeshProUGUI teamB_TOL_Count_Text;
    public GameObject[] teamB_Bonus_Gauge;

    internal string teamA_Name = "Home Team";
    internal int teamA_Score = 0;
    internal int teamA_Fouls = 0;
    internal int teamA_TOL = 3;

    internal string teamB_Name = "Away Team";
    internal int teamB_Score = 0;
    internal int teamB_Fouls = 0;
    internal int teamB_TOL = 3;

    internal Team match_Possesion; //  소유권
    internal float match_ShotClock_Timer = 24;
    internal bool match_GameClock_IsPlay = false;
    internal float match_GameClock = 0;
    internal float match_TimeOutClock = 0;
    internal int match_Quater = 1;

    public ScoreBoardManager Instance
    {
        get
        {
            if (instance == null)
                instance = new ScoreBoardManager();
         
            return instance;
        }
    }

    private void Awake()
    {
        Application.targetFrameRate = 60;

        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        BoardInitialize();
    }

    internal void BoardInitialize()
    {
        timeOutObj.SetActive(false);
        shotClockObj.SetActive(true);

        teamA_Name_Text.text = teamA_Name;
        teamB_Name_Text.text = teamB_Name;

        // 보너스초기화
        for (int i = 0; i < teamA_Bonus_Gauge.Length; i++)
            teamA_Bonus_Gauge[i].SetActive(false);

        for (int i = 0; i < teamB_Bonus_Gauge.Length; i++)
            teamB_Bonus_Gauge[i].SetActive(false);
    }

    private void Update()
    {
        // 타이머 함수
        MatchTimer();
        ShotClockTimer();
        TimeOutTimer();

        // GUI 상시 업데이트
        RefreshMatchTimeGUI();
        RefreshShotClockGUI();
        RefreshTimeOutGUI();

        RefreshTeamAScoreGUI();
        RefreshTeamATOLGUI();
        RefreshTeamAFoulGUI();

        RefreshTeamBScoreGUI();
        RefreshTeamBTOLGUI();
        RefreshTeamBFoulGUI();
        RefreshQuaterCountGUI();
    }

    void MatchTimer()
    {
        if (matchState != MatchState.Playing) // 경기 중이 아니라면 return
            return;

        // 타이머 감소
        if(match_GameClock > 0.0f)
        {
            match_GameClock -= Time.deltaTime;
        }
        else
        {
            // 경기 종료.
        }
    }

    void ShotClockTimer()
    {
        if (matchState != MatchState.Playing)
            return;

        //if (match_ShotClock == ShotClock.Pause)
        //    return;

        if(match_ShotClock_Timer > 0.0f)
        {
            shotClockObj.SetActive(true);
            timeOutObj.SetActive(false);
            
            match_ShotClock_Timer -= Time.deltaTime;
        }
        else
        {
            ControlPanelManager.instance.ResetShotClockBtnGUI();
            // 샷클락이 다 됐을 경우.

            // 경기 일시정지
            ControlPanelManager.instance.PlayMatch(MatchState.Pause);

            // 소유권 이전 표시
            if (match_Possesion == Team.TeamA)
            { 
                match_Possesion = Team.TeamB;
                ControlPanelManager.instance.SwitchPossesionBtnGUI(false);
                ControlPanelManager.instance.SwitchShotClockBtnGUI(true);
            }
            else
            { 
                match_Possesion = Team.TeamA;
                ControlPanelManager.instance.SwitchPossesionBtnGUI(true);
                ControlPanelManager.instance.SwitchShotClockBtnGUI(true);
            }

            // 샷클락 초기화
            match_ShotClock_Timer = 24;
        }
    }

    void TimeOutTimer()
    {
        if (matchState != MatchState.Pause)
            return;

        if (timeOutState != TimeOut.Playing)
            return;

        if(match_TimeOutClock > 0.0f)
        {
            shotClockObj.SetActive(false);
            timeOutObj.SetActive(true);

            match_TimeOutClock -= Time.deltaTime;
        }
    }

    void RefreshQuaterCountGUI()
    {
        quaterCountText.text = match_Quater.ToString();
    }

    void RefreshMatchTimeGUI()
    {
        // 매치 타이머 UI 새로고침
        int minutes = (int)(match_GameClock / 60);
        float seconds = match_GameClock % 60;
        if(minutes >= 1) // 경기시간이 1분 이상 남았을 경우
        {
            // 자리수 변환
            int minute10 = minutes / 10;
            int minute1  = minutes % 10;

            int seconds10 = (int)(seconds / 10);
            int seconds1  = (int)(seconds % 10);

            timerMatchTexts[0].text = minute10.ToString();
            timerMatchTexts[1].text = minute1.ToString();

            timerMatchTexts[2].text = seconds10.ToString();
            timerMatchTexts[3].text = seconds1.ToString();
        }
        else // 남은 경기시간이 1분 미만일 경우
        {
            seconds *= 100;
            // 자리수 변환
            int seconds10 = (int)(seconds / 1000);
            int seconds1 = (int)((seconds % 1000) / 100);

            // 소수점계산
            int floats10 = (int)(((seconds % 1000) % 100) / 10);
            int floats1 = (int)(seconds % 10);
            timerMatchTexts[0].text = seconds10.ToString();
            timerMatchTexts[1].text = seconds1.ToString();

            timerMatchTexts[2].text = floats10.ToString();
            timerMatchTexts[3].text = floats1.ToString();
        }
    }

    void RefreshShotClockGUI()
    {
        int shotClock10 = (int)(match_ShotClock_Timer / 10);
        int shotClock1 = (int)(match_ShotClock_Timer % 10);
        shotClockTexts[0].text = shotClock10.ToString();
        shotClockTexts[1].text = shotClock1.ToString();
    }

    void RefreshTimeOutGUI()
    {
        int min = (int)(match_TimeOutClock / 60);
        int min10 = (int)(min / 10);
        int mint1 = (int)(min % 10);
        int sec = (int)(match_TimeOutClock % 60);
        int sec10 = (int)(sec / 10);
        int sec1 = (int)(sec % 10);

        timeOutTexts[0].text = sec1.ToString();
        timeOutTexts[1].text = sec10.ToString();
        timeOutTexts[2].text = mint1.ToString();
        timeOutTexts[3].text = min10.ToString();
    }

    void RefreshTeamAScoreGUI()
    {
        int teamAScore100 = teamA_Score / 100;
        int teamAScore10  = (teamA_Score % 100) / 10;
        int teamAScore1 = teamA_Score % 10;

        teamA_Score_Texts[0].text = teamAScore100.ToString();
        teamA_Score_Texts[1].text = teamAScore10.ToString();
        teamA_Score_Texts[2].text = teamAScore1.ToString();
    }

    void RefreshTeamATOLGUI()
    {
        teamA_TOL_Count_Text.text = teamA_TOL.ToString();
    }

    void RefreshTeamAFoulGUI()
    {
        for (int i = 0; i < teamA_Foul_Gauge.Length; i++)
        {
            teamA_Foul_Gauge[i].SetActive(false);
        }

        for (int i=0; i < teamA_Fouls; i++)
        {
            if(i < 5)
                teamA_Foul_Gauge[i].SetActive(true);
        }

        int fouls10 = teamA_Fouls / 10;
        int fouls1 = teamA_Fouls % 10;
        teamA_Foul_Texts[0].text = fouls1.ToString();
        teamA_Foul_Texts[1].text = fouls10.ToString();
    }

    internal void RefreshTeamABonusGUI(int idx, bool isOn)
    {
        if (isOn)
            teamA_Bonus_Gauge[idx].SetActive(true);
        else
            teamA_Bonus_Gauge[idx].SetActive(false);
    }

    void RefreshTeamBScoreGUI()
    {
        int teamBScore100 = teamB_Score / 100;
        int teamBScore10 = (teamB_Score % 100) / 10;
        int teamBScore1 = teamB_Score % 10;

        teamB_Score_Texts[0].text = teamBScore100.ToString();
        teamB_Score_Texts[1].text = teamBScore10.ToString();
        teamB_Score_Texts[2].text = teamBScore1.ToString();
    }

    void RefreshTeamBTOLGUI()
    {
        teamB_TOL_Count_Text.text = teamB_TOL.ToString();
    }

    void RefreshTeamBFoulGUI()
    {
        for (int i = 0; i < teamB_Foul_Gauge.Length; i++)
        {
            teamB_Foul_Gauge[i].SetActive(false);
        }

        for (int i = 0; i < teamB_Fouls; i++)
        {
            if (i < 5)
                teamB_Foul_Gauge[i].SetActive(true);
        }
        int fouls10 = teamB_Fouls / 10;
        int fouls1 = teamB_Fouls % 10;
        teamB_Foul_Texts[0].text = fouls1.ToString();
        teamB_Foul_Texts[1].text = fouls10.ToString();
    }

    internal void RefreshTeamBBonusGUI(int idx, bool isOn)
    {
        if (isOn)
            teamB_Bonus_Gauge[idx].SetActive(true);
        else
            teamB_Bonus_Gauge[idx].SetActive(false);
    }

}