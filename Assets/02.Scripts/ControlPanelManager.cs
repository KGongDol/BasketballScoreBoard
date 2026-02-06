using UnityEngine;
using UnityEngine.UI;
using TMPro;

public enum MatchState
{
    StandBy,
    Playing,
    Pause,
}

public enum Team
{
    TeamA,
    TeamB,
}

public enum TimeOut
{
    None,
    Playing,
    Pause,
}

public class ControlPanelManager : MonoBehaviour
{
    internal static ControlPanelManager instance;
    public ControlPanelManager Instance
    {
        get
        {
            if (instance == null)
                instance = new ControlPanelManager();

            return instance;
        }
    }

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // --------------------------------------------- GUI 변수들
    [Header("TeamA Parameters")]
    public TMP_InputField teamA_Name_InputField;
    public Image teamA_Logo_Image;
    public Button teamA_Logo_Button;
    // 점수
    public Button[] teamA_Score_Add_Btns;
    public Button[] teamA_Score_Sub_Btns;
    public TextMeshProUGUI[] teamA_Score_Texts;

    // 파울
    public Button teamA_Fouls_Add_Btn;
    public Button teamA_Fouls_Sub_Btn;
    public TextMeshProUGUI[] teamA_Fouls_Texts;

    // 보너스
    public Button teamA_Bonus_one;
    public Button teamA_Bonus_two;

    // TOL(타임아웃)
    public Button teamA_TOL_Add_Btn;
    public Button teamA_TOL_Sub_Btn;
    public TextMeshProUGUI[] teamA_TOL_Texts;

    [Header("TeamB Parameters")]
    public TMP_InputField teamB_Name_InputField;
    public Image teamB_Logo_Image;
    public Button teamB_Logo_Button;

    // 점수
    public Button[] teamB_Score_Add_Btns;
    public Button[] teamB_Score_Sub_Btns;
    public TextMeshProUGUI[] teamB_Score_Texts;

    // 파울
    public Button teamB_Fouls_Add_Btn;
    public Button teamB_Fouls_Sub_Btn;
    public TextMeshProUGUI[] teamB_Fouls_Texts;

    // 보너스
    public Button teamB_Bonus_one;
    public Button teamB_Bonus_two;

    // TOL(타임아웃)
    public Button teamB_TOL_Add_Btn;
    public Button teamB_TOL_Sub_Btn;
    public TextMeshProUGUI[] teamB_TOL_Texts;

    [Header("Match Parameters")]
    // 소유권
    public Button possesion_L_Btns;
    public Button possesion_R_Btns;

    // 샷클락
    public Button shotClock_14s_Btn;
    public Button shotClock_24s_Btn;
    public TextMeshProUGUI[] shotClock_Texts;

    // 5개 버튼 나열
    public Button nextQuaterBtn;
    public Button timeOutBtn;
    public Button playMatchBtn;
    public Button resetScoreBtn;
    public Button resetAllBtn;

    // 경기 시간
    public Button resetMatchTimeBtn;
    public Button playMatchTimeBtn;
    public TextMeshProUGUI[] matchTimeTexts;
    public Button add1MinMatchTime;
    public Button sub1MinMatchTime;

    // 타임 아웃
    public Button resetTimeOutBtn;
    public Button playTimeOutBtn;
    public TextMeshProUGUI[] timeOutTexts;
    public Button add1SecTimeOut;
    public Button sub1SecTimeOut;

    // QTR (쿼터)
    public Button subQTRBtn;
    public Button addQTRBtn;
    public TextMeshProUGUI QTRText;

    [Header("DetactDisplay")]
    public Button detactDisplayBtn;
    // --------------------------------------------- GUI 변수들

    // --------------------------------------------- 공개 변수들
    [Header("Public Parameters")]
    public GameObject displayBtn;
    public Transform displayContentTr;
    public GameObject imageLoaderPopup;
    public Camera scoreboardCam;
    public Sprite defaultTeamLogo;
    // --------------------------------------------- 공개 변수들

    // --------------------------------------------- 일반 변수들
    float reservMatchTime = 600; // 10분
    float reservTimeOut = 60; // 60초
    int reservShotClock = 24;
    // --------------------------------------------- 일반 변수들

    [Header("Team Sprite Parameters")]
    public Sprite[] bonusOneBtnSprs;
    public Sprite[] bonusTwoBtnSprs;

    [Header("Bottom Match Controller Sprite Parameters")]
    public Sprite[] possesionLBtnSprs;
    public Sprite[] possesionRBtnSprs;

    public Sprite[] shotClock14BtnSprs;
    public Sprite[] shotClock24BtnSprs;

    [Header("Right Match Controller Sprite Parameters")]
    public Sprite[] playMatchBtnSprs;
    public Sprite[] playTimeOutBtnSprs;

    [Header("Macro Match Controller Sprite Parameters")]
    public Sprite[] macroPlayMatchBtnSprs;



    void Start()
    {
        detactDisplayBtn.onClick.AddListener(() =>
        {
            MultiDisplay.instance.DetactDisplay();
            RefreshDisplayBtns();
        });

        TeamA_GUI_Setting();
        TeamB_GUI_Setting();
        Match_GUI_Setting();

        imageLoaderPopup.SetActive(false);
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Comma))
        {
            // Home팀 소유권 이전
            if (ScoreBoardManager.instance.matchState != MatchState.StandBy)
                PlayMatch(MatchState.Pause);
            ScoreBoardManager.instance.match_Possesion = Team.TeamA;
            SwitchPossesionBtnGUI(true);
            RefreshMatchGUI();
            RefreshTeamAGUI();
            RefreshTeamBGUI();
        }
        if (Input.GetKeyDown(KeyCode.Period))
        {
            // Away팀 소유권 이전
            if (ScoreBoardManager.instance.matchState != MatchState.StandBy)
                PlayMatch(MatchState.Pause);
            ScoreBoardManager.instance.match_Possesion = Team.TeamB;
            SwitchPossesionBtnGUI(false);
            RefreshMatchGUI();
            RefreshTeamAGUI();
            RefreshTeamBGUI();
        }

        if(Input.GetKeyDown(KeyCode.Space))
        {
            // 경기 플레이 & 일시정지
            PlayMatch();
            RefreshMatchGUI();
            RefreshTeamAGUI();
            RefreshTeamBGUI();
        }

        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            // 현재 소유권 팀 1점 증가
            if(ScoreBoardManager.instance.match_Possesion == Team.TeamA)
            {
                ScoreBoardManager.instance.teamA_Score++;
            }
            else
            {
                ScoreBoardManager.instance.teamB_Score++;
            }
            RefreshMatchGUI();
            RefreshTeamAGUI();
            RefreshTeamBGUI();
        }

        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            // 현재 소유권 팀 1점 감소
            if (ScoreBoardManager.instance.match_Possesion == Team.TeamA)
            {
                ScoreBoardManager.instance.teamA_Score--;
            }
            else
            {
                ScoreBoardManager.instance.teamB_Score--;
            }
            RefreshMatchGUI();
            RefreshTeamAGUI();
            RefreshTeamBGUI();
        }

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            // 현재 소유권 팀 1점 증가
            if (ScoreBoardManager.instance.match_Possesion == Team.TeamA)
            {
                ScoreBoardManager.instance.teamA_Score++;
            }
            else
            {
                ScoreBoardManager.instance.teamB_Score++;
            }
            RefreshMatchGUI();
            RefreshTeamAGUI();
            RefreshTeamBGUI();
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            // 현재 소유권 팀 2점 증가
            if (ScoreBoardManager.instance.match_Possesion == Team.TeamA)
            {
                ScoreBoardManager.instance.teamA_Score+=2;
            }
            else
            {
                ScoreBoardManager.instance.teamB_Score+=2;
            }
            RefreshMatchGUI();
            RefreshTeamAGUI();
            RefreshTeamBGUI();
        }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            // 현재 소유권 팀 3점 증가
            if (ScoreBoardManager.instance.match_Possesion == Team.TeamA)
            {
                ScoreBoardManager.instance.teamA_Score+=3;
            }
            else
            {
                ScoreBoardManager.instance.teamB_Score += 3;
            }
            RefreshMatchGUI();
            RefreshTeamAGUI();
            RefreshTeamBGUI();
        }
    }

    void TeamA_GUI_Setting()
    {
        teamA_Name_InputField.text = "Home Team";

        teamA_Name_InputField.onSubmit.AddListener(delegate
        {
            ScoreBoardManager.instance.teamA_Name = teamA_Name_InputField.text;
            ScoreBoardManager.instance.teamA_Name_Text.text = teamA_Name_InputField.text;
        });

        teamA_Logo_Button.onClick.AddListener(() =>
        {
            imageLoaderPopup.SetActive(true);
        });

        for (int i = 0; i < teamA_Score_Add_Btns.Length; i++)
        {
            int scoreAddBtnIdx = i;
            int scoreAddValue = i+1;
            teamA_Score_Add_Btns[scoreAddBtnIdx].onClick.AddListener(() =>
            {
                ScoreBoardManager.instance.teamA_Score += scoreAddValue;

                if (ScoreBoardManager.instance.teamA_Score > 999)
                    ScoreBoardManager.instance.teamA_Score = 0;

                RefreshTeamAGUI();
            });
        }

        for(int i =0; i < teamA_Score_Sub_Btns.Length; i++)
        {
            int scoreSubBtnIdx = i;
            int scoreSubValue = i+1;
            teamA_Score_Sub_Btns[scoreSubBtnIdx].onClick.AddListener(() =>
            {
                ScoreBoardManager.instance.teamA_Score -= scoreSubValue;

                if (ScoreBoardManager.instance.teamA_Score < 0)
                    ScoreBoardManager.instance.teamA_Score = 0;

                RefreshTeamAGUI();
            });
        }

        teamA_Fouls_Add_Btn.onClick.AddListener(() =>
        {
            ScoreBoardManager.instance.teamA_Fouls++;

            RefreshTeamAGUI();
        });

        teamA_Fouls_Sub_Btn.onClick.AddListener(() =>
        {
            ScoreBoardManager.instance.teamA_Fouls--;

            if (ScoreBoardManager.instance.teamA_Fouls < 0)
                ScoreBoardManager.instance.teamA_Fouls = 0;

            RefreshTeamAGUI();
        });

        teamA_Bonus_one.onClick.AddListener(() =>
        {
            if(!ScoreBoardManager.instance.teamA_Bonus_Gauge[0].activeSelf)
            { 
                ScoreBoardManager.instance.RefreshTeamABonusGUI(0, true);
                teamA_Bonus_one.image.sprite = bonusOneBtnSprs[1];
            }
            else
            { 
                ScoreBoardManager.instance.RefreshTeamABonusGUI(0, false);
                teamA_Bonus_one.image.sprite = bonusOneBtnSprs[0];
            }
        });

        teamA_Bonus_two.onClick.AddListener(() =>
        {
            if (!ScoreBoardManager.instance.teamA_Bonus_Gauge[1].activeSelf)
            { 
                ScoreBoardManager.instance.RefreshTeamABonusGUI(1, true);
                teamA_Bonus_two.image.sprite = bonusTwoBtnSprs[1];
            }
            else
            { 
                ScoreBoardManager.instance.RefreshTeamABonusGUI(1, false);
                teamA_Bonus_two.image.sprite = bonusTwoBtnSprs[0];
            }
        });

        teamA_TOL_Add_Btn.onClick.AddListener(() =>
        {
            ScoreBoardManager.instance.teamA_TOL++;

            if (ScoreBoardManager.instance.teamA_TOL > 9)
                ScoreBoardManager.instance.teamA_TOL = 0;

            RefreshTeamAGUI();
        });

        teamA_TOL_Sub_Btn.onClick.AddListener(() =>
        {
            ScoreBoardManager.instance.teamA_TOL--;

            if (ScoreBoardManager.instance.teamA_TOL < 0)
                ScoreBoardManager.instance.teamA_TOL = 0;

            RefreshTeamAGUI();
        });
    }

    void TeamB_GUI_Setting()
    {
        teamB_Name_InputField.text = "Away Team";

        teamB_Name_InputField.onSubmit.AddListener(delegate
        {
            ScoreBoardManager.instance.teamB_Name = teamB_Name_InputField.text;
            ScoreBoardManager.instance.teamB_Name_Text.text = teamB_Name_InputField.text;
        });

        teamB_Logo_Button.onClick.AddListener(() =>
        {
            imageLoaderPopup.SetActive(true);
        });

        for (int i = 0; i < teamB_Score_Add_Btns.Length; i++)
        {
            int scoreAddBtnIdx = i;
            int scoreAddValue = i+1;
            teamB_Score_Add_Btns[scoreAddBtnIdx].onClick.AddListener(() =>
            {
                ScoreBoardManager.instance.teamB_Score += scoreAddValue;

                if (ScoreBoardManager.instance.teamB_Score > 999)
                    ScoreBoardManager.instance.teamB_Score = 0;

                RefreshTeamBGUI();
            });
        }

        for (int i = 0; i < teamB_Score_Sub_Btns.Length; i++)
        {
            int scoreSubBtnIdx = i;
            int scoreSubValue = i+1;
            teamB_Score_Sub_Btns[scoreSubBtnIdx].onClick.AddListener(() =>
            {
                ScoreBoardManager.instance.teamB_Score -= scoreSubValue;

                if (ScoreBoardManager.instance.teamB_Score < 0)
                    ScoreBoardManager.instance.teamB_Score = 0;

                RefreshTeamBGUI();
            });
        }

        teamB_Fouls_Add_Btn.onClick.AddListener(() =>
        {
            ScoreBoardManager.instance.teamB_Fouls++;

            RefreshTeamBGUI();
        });

        teamB_Fouls_Sub_Btn.onClick.AddListener(() =>
        {
            ScoreBoardManager.instance.teamB_Fouls--;

            if (ScoreBoardManager.instance.teamB_Fouls < 0)
                ScoreBoardManager.instance.teamB_Fouls = 0;

            RefreshTeamBGUI();
        });

        teamB_Bonus_one.onClick.AddListener(() =>
        {
            if (!ScoreBoardManager.instance.teamB_Bonus_Gauge[0].activeSelf)
            {
                teamB_Bonus_one.image.sprite = bonusOneBtnSprs[1];
                ScoreBoardManager.instance.RefreshTeamBBonusGUI(0, true);
            }
            else
            {
                teamB_Bonus_one.image.sprite = bonusOneBtnSprs[0];
                ScoreBoardManager.instance.RefreshTeamBBonusGUI(0, false);
            }
        });

        teamB_Bonus_two.onClick.AddListener(() =>
        {
            if (!ScoreBoardManager.instance.teamB_Bonus_Gauge[1].activeSelf)
            {
                teamB_Bonus_two.image.sprite = bonusTwoBtnSprs[1];
                ScoreBoardManager.instance.RefreshTeamBBonusGUI(1, true);
            }
            else
            {
                teamB_Bonus_two.image.sprite = bonusTwoBtnSprs[0];
                ScoreBoardManager.instance.RefreshTeamBBonusGUI(1, false);
            }
        });

        teamB_TOL_Add_Btn.onClick.AddListener(() =>
        {
            ScoreBoardManager.instance.teamB_TOL++;

            if (ScoreBoardManager.instance.teamB_TOL > 9)
                ScoreBoardManager.instance.teamB_TOL = 0;

            RefreshTeamBGUI();
        });

        teamB_TOL_Sub_Btn.onClick.AddListener(() =>
        {
            ScoreBoardManager.instance.teamB_TOL--;

            if (ScoreBoardManager.instance.teamB_TOL < 0)
                ScoreBoardManager.instance.teamB_TOL = 0;

            RefreshTeamBGUI();
        });
    }

    void Match_GUI_Setting()
    {
        possesion_L_Btns.onClick.AddListener(() =>
        {
            if(ScoreBoardManager.instance.matchState != MatchState.StandBy)
                PlayMatch(MatchState.Pause);
            ScoreBoardManager.instance.match_Possesion = Team.TeamA;
            SwitchPossesionBtnGUI(true);
            RefreshMatchGUI();
        });
        possesion_R_Btns.onClick.AddListener(() =>
        {
            if (ScoreBoardManager.instance.matchState != MatchState.StandBy)
                PlayMatch(MatchState.Pause);
            ScoreBoardManager.instance.match_Possesion = Team.TeamB;
            SwitchPossesionBtnGUI(false);
            RefreshMatchGUI();
        });

        shotClock_14s_Btn.onClick.AddListener(() =>
        {
            reservShotClock = 14;
            ScoreBoardManager.instance.match_ShotClock_Timer = reservShotClock;
            SwitchShotClockBtnGUI(false);
            RefreshMatchGUI();
        });

        shotClock_24s_Btn.onClick.AddListener(() =>
        {
            reservShotClock = 24;
            ScoreBoardManager.instance.match_ShotClock_Timer = reservShotClock;
            shotClock_24s_Btn.image.sprite = shotClock24BtnSprs[1];
            SwitchShotClockBtnGUI(true);
            RefreshMatchGUI();
        });

        // -------------------------------------- 버튼 5개 나열된거!! -------------------------------------------
        nextQuaterBtn.onClick.AddListener(() =>
        {
            ScoreBoardManager.instance.match_Quater = ScoreBoardManager.instance.match_Quater + 1;

            if (ScoreBoardManager.instance.match_Quater > 4)
                ScoreBoardManager.instance.match_Quater = 1;
            QTRText.text = ScoreBoardManager.instance.match_Quater.ToString();

            NextQauter();
        });

        timeOutBtn.onClick.AddListener(()=>
        {
            // 타임아웃하면 일시정지
            if(ScoreBoardManager.instance.matchState != MatchState.StandBy)
                PlayTimeOut();
            RefreshMatchGUI();
        });

        playMatchBtn.onClick.AddListener(()=> 
        {
            PlayMatch();
            RefreshMatchGUI();
        });

        resetScoreBtn.onClick.AddListener(() => 
        {
            ScoreBoardManager.instance.teamA_Score = 0;
            ScoreBoardManager.instance.teamB_Score = 0;
            RefreshMatchGUI();
            RefreshTeamAGUI();
            RefreshTeamBGUI();
        });

        resetAllBtn.onClick.AddListener(() => 
        {
            // 앱을 종료하지 않고 새로운 경기를 할 경우...
            ScoreBoardManager.instance.teamA_Score = 0;
            ScoreBoardManager.instance.teamA_Fouls = 0;
            ScoreBoardManager.instance.teamA_TOL = 3;
            ScoreBoardManager.instance.teamA_Name = "Home Team";
            teamA_Name_InputField.text = "Home Team";
            teamA_Logo_Image.sprite = defaultTeamLogo;
            ScoreBoardManager.instance.teamA_Logo_Image.sprite = defaultTeamLogo;
            ScoreBoardManager.instance.teamA_Background_Logo_Image.sprite = defaultTeamLogo;

            ScoreBoardManager.instance.teamB_Score = 0;
            ScoreBoardManager.instance.teamB_Fouls = 0;
            ScoreBoardManager.instance.teamB_TOL = 3;
            ScoreBoardManager.instance.teamB_Name = "Away Team";
            teamB_Name_InputField.text = "Away Team";
            teamB_Logo_Image.sprite = defaultTeamLogo;

            ScoreBoardManager.instance.teamB_Logo_Image.sprite = defaultTeamLogo;
            ScoreBoardManager.instance.teamB_Background_Logo_Image.sprite = defaultTeamLogo;

            ScoreBoardManager.instance.match_ShotClock_Timer = 24;
            ScoreBoardManager.instance.match_Quater = 1;
            ScoreBoardManager.instance.match_TimeOutClock = 60;
            ScoreBoardManager.instance.match_GameClock = reservMatchTime;

            ScoreBoardManager.instance.matchState = MatchState.StandBy;
            ScoreBoardManager.instance.timeOutState = TimeOut.None;

            ScoreBoardManager.instance.BoardInitialize();
            SwitchTimeOutBtnGUI(false);
            PlayMatch(MatchState.StandBy);

            RefreshMatchGUI();
            RefreshTeamAGUI();
            RefreshTeamBGUI();
        });
        // -------------------------------------- 버튼 5개 나열된거!! -------------------------------------------

        resetMatchTimeBtn.onClick.AddListener(() =>
        {
            // 매치타임 초기화 버튼
            ResetMatchTime();
            RefreshMatchGUI();
        });

        playMatchTimeBtn.onClick.AddListener(() =>
        {
            PlayMatch();
            RefreshMatchGUI();
        });

        resetTimeOutBtn.onClick.AddListener(() =>
        {
            // 타임아웃 리셋 버튼
            ResetTimeOut();
            RefreshMatchGUI();
        });

        playTimeOutBtn.onClick.AddListener(() =>
        {
            if(ScoreBoardManager.instance.matchState != MatchState.StandBy)
                PlayTimeOut();
            RefreshMatchGUI();
        });

        addQTRBtn.onClick.AddListener(() =>
        {
            ScoreBoardManager.instance.match_Quater = ScoreBoardManager.instance.match_Quater + 1;

            if (ScoreBoardManager.instance.match_Quater > 4)
                ScoreBoardManager.instance.match_Quater = 1;
            QTRText.text = ScoreBoardManager.instance.match_Quater.ToString();

            // 넥스트 쿼터 함수
            NextQauter();

            RefreshMatchGUI();
        });

        subQTRBtn.onClick.AddListener(() =>
        {
            ScoreBoardManager.instance.match_Quater = ScoreBoardManager.instance.match_Quater - 1;

            if (ScoreBoardManager.instance.match_Quater < 1)
                ScoreBoardManager.instance.match_Quater = 1;
            QTRText.text = ScoreBoardManager.instance.match_Quater.ToString();

            // 넥스트 쿼터 함수
            NextQauter();

            RefreshMatchGUI();
        });

        sub1MinMatchTime.onClick.AddListener(() =>
        {
            reservMatchTime -= 60;
            if (reservMatchTime < 60)
                reservMatchTime = 60;
            RefreshMatchGUI();
        });

        add1MinMatchTime.onClick.AddListener(() =>
        {
            reservMatchTime += 60;
            if (reservMatchTime > 3600)
                reservMatchTime = 3600;
            RefreshMatchGUI();

        });

        sub1SecTimeOut.onClick.AddListener(() =>
        {
            reservTimeOut -= 1;
            if (reservTimeOut < 1)
                reservTimeOut = 1;
            RefreshMatchGUI();
        });

        add1SecTimeOut.onClick.AddListener(() =>
        {
            reservTimeOut += 1;
            if (reservTimeOut > 3600)
                reservTimeOut = 3600;
            RefreshMatchGUI();

        });

        // 앱 초기화
        ResetMatchTime();
        RefreshMatchGUI();
        RefreshTeamAGUI();
        RefreshTeamBGUI();
    }

    void NextQauter()
    {
        // 초기화할거 초기화
        ScoreBoardManager.instance.BoardInitialize();

        // 스코어보드의 경기시간 초기화
        ScoreBoardManager.instance.match_GameClock = reservMatchTime;

        // 스코어보드의 샷클락 초기화
        ScoreBoardManager.instance.match_ShotClock_Timer = reservShotClock;

        // 스코어보드의 타임아웃 초기화
        ScoreBoardManager.instance.match_TimeOutClock = reservTimeOut;

        // 스코어보드의 매치상태 스탠바이
        ScoreBoardManager.instance.matchState = MatchState.StandBy;

        // 스코어보드의 타임아웃상태 스탠바이
        ScoreBoardManager.instance.timeOutState = TimeOut.None;

        SwitchTimeOutBtnGUI(false);
        PlayMatch(MatchState.Pause);
    }

    void ResetMatchTime() // reservMatchTime만 초기화
    {
        if(PlayerPrefs.HasKey("ReservMatchTime"))
        {
            reservMatchTime = PlayerPrefs.GetFloat("ReservMatchTime");
        }
        else
        {
            reservMatchTime = 600; // 10분;
        }

        //ScoreBoardManager.instance.match_GameClock = reservMatchTime;
    }

    void ResetTimeOut()
    {
        if (PlayerPrefs.HasKey("ReservTimeOut"))
        {
            reservTimeOut = PlayerPrefs.GetFloat("ReservTimeOut");
        }
        else
        {
            reservTimeOut = 60; // 10분;
        }
    }

    void PlayMatch()
    {
        if (ScoreBoardManager.instance.matchState == MatchState.Playing)
        {
            ScoreBoardManager.instance.matchState = MatchState.Pause;
            ScoreBoardManager.instance.timeOutState = TimeOut.None;
            SwitchMacroPlayMatchBtnGUI(false);
        }
        else if (ScoreBoardManager.instance.matchState == MatchState.StandBy)
        {
            // 예약시간을 경기시간으로 넣어줌
            ScoreBoardManager.instance.match_GameClock = reservMatchTime;
            ScoreBoardManager.instance.matchState = MatchState.Playing;
            ScoreBoardManager.instance.timeOutState = TimeOut.None;
            ScoreBoardManager.instance.match_ShotClock_Timer = 24;
            SwitchShotClockBtnGUI(true);
            SwitchMacroPlayMatchBtnGUI(true);
            SwitchTimeOutBtnGUI(false);

            PlayerPrefs.SetFloat("ReservMatchTime", reservMatchTime);
        }
        else if (ScoreBoardManager.instance.matchState == MatchState.Pause)
        {
            ScoreBoardManager.instance.matchState = MatchState.Playing;
            ScoreBoardManager.instance.timeOutState = TimeOut.None;
            SwitchMacroPlayMatchBtnGUI(true);
            SwitchTimeOutBtnGUI(false);

            //ScoreBoardManager.instance.match_ShotClock_Timer = 24;
        }
    }

    internal void PlayMatch(MatchState state)
    {
        if(state == MatchState.StandBy)
        {
            ScoreBoardManager.instance.matchState = MatchState.StandBy;
            ScoreBoardManager.instance.timeOutState = TimeOut.None;
            ScoreBoardManager.instance.match_GameClock = 0;
            SwitchMacroPlayMatchBtnGUI(false);

        }
        else if(state == MatchState.Playing)
        {
            if(ScoreBoardManager.instance.matchState == MatchState.StandBy)
            {
                ScoreBoardManager.instance.match_GameClock = reservMatchTime;
                PlayerPrefs.SetFloat("ReservMatchTime", reservMatchTime);
            }

            ScoreBoardManager.instance.matchState = MatchState.Playing;
            ScoreBoardManager.instance.timeOutState = TimeOut.None;
            ScoreBoardManager.instance.match_ShotClock_Timer = 24;
            SwitchShotClockBtnGUI(true);
            SwitchMacroPlayMatchBtnGUI(true);
            SwitchTimeOutBtnGUI(false);
        }
        else if(state == MatchState.Pause)
        {
            ScoreBoardManager.instance.matchState = MatchState.Pause;
            ScoreBoardManager.instance.timeOutState = TimeOut.None;
            SwitchMacroPlayMatchBtnGUI(false);
        }
    }

    void PlayTimeOut() // 타임아웃 재생 (시간이 만료되면 TimeOut이 None으로 바뀐다. 혹은 경기진행을 누르면 TimeOut이 None으로 바뀐다.
    {
        if(ScoreBoardManager.instance.timeOutState == TimeOut.None)
        {
            if(ScoreBoardManager.instance.matchState != MatchState.StandBy)
                PlayMatch(MatchState.Pause);

            ScoreBoardManager.instance.timeOutState = TimeOut.Playing;

            ScoreBoardManager.instance.match_TimeOutClock = reservTimeOut;
            PlayerPrefs.SetFloat("ReservTimeOut", reservTimeOut);
            SwitchTimeOutBtnGUI(true);
        }
        else if(ScoreBoardManager.instance.timeOutState == TimeOut.Playing)
        {
            if (ScoreBoardManager.instance.matchState != MatchState.StandBy)
                PlayMatch(MatchState.Pause);

            ScoreBoardManager.instance.timeOutState = TimeOut.Pause;
            SwitchTimeOutBtnGUI(false);
        }
        else if(ScoreBoardManager.instance.timeOutState == TimeOut.Pause)
        {
            if (ScoreBoardManager.instance.matchState != MatchState.StandBy)
                PlayMatch(MatchState.Pause);

            ScoreBoardManager.instance.timeOutState = TimeOut.Playing;
            SwitchTimeOutBtnGUI(true);
        }
    }

    // 타임아웃이 끝나면 자동으로 경기진행이 되는가? (아니다. 타임아웃이 끝나면 선수들이 경기장으로 나올때까지 경기를 진행해선 안된다.)
    // 샷클락이   끝나면 자동으로 상대팀으로 넘어가게되며 샷클락이 진행되어야 하는가?
    void RefreshTeamAGUI()
    {
        int score100 = ScoreBoardManager.instance.teamA_Score / 100;
        int score10  = (ScoreBoardManager.instance.teamA_Score % 100) / 10;
        int score1   = ScoreBoardManager.instance.teamA_Score % 10;

        teamA_Score_Texts[0].text = score1.ToString();
        teamA_Score_Texts[1].text = score10.ToString();
        teamA_Score_Texts[2].text = score100.ToString();

        int foul10 = ScoreBoardManager.instance.teamA_Fouls / 10;
        int foul1  = ScoreBoardManager.instance.teamA_Fouls % 10;

        teamA_Fouls_Texts[0].text = foul1.ToString();
        teamA_Fouls_Texts[1].text = foul10.ToString();

        int tol10 = ScoreBoardManager.instance.teamA_TOL / 10;
        int tol1 = ScoreBoardManager.instance.teamA_TOL % 10;

        teamA_TOL_Texts[0].text = tol1.ToString();
        teamA_TOL_Texts[1].text = tol10.ToString();
    }

    void RefreshTeamBGUI()
    {
        int score100 = ScoreBoardManager.instance.teamB_Score / 100;
        int score10 = (ScoreBoardManager.instance.teamB_Score % 100) / 10;
        int score1 = ScoreBoardManager.instance.teamB_Score % 10;

        teamB_Score_Texts[0].text = score1.ToString();
        teamB_Score_Texts[1].text = score10.ToString();
        teamB_Score_Texts[2].text = score100.ToString();

        int foul10 = ScoreBoardManager.instance.teamB_Fouls / 10;
        int foul1 = ScoreBoardManager.instance.teamB_Fouls % 10;

        teamB_Fouls_Texts[0].text = foul1.ToString();
        teamB_Fouls_Texts[1].text = foul10.ToString();

        int tol10 = ScoreBoardManager.instance.teamB_TOL / 10;
        int tol1 = ScoreBoardManager.instance.teamB_TOL % 10;

        teamB_TOL_Texts[0].text = tol1.ToString();
        teamB_TOL_Texts[1].text = tol10.ToString();
    }

    void RefreshMatchGUI()
    {
        // Match Time
        int minutes = (int)(reservMatchTime / 60);
        int seconds = (int)(reservMatchTime % 60);
        int min10 = minutes / 10;
        int min1 = minutes % 10;
        int sec10 = seconds / 10;
        int sec1 = seconds % 10;
        matchTimeTexts[0].text = sec1.ToString();
        matchTimeTexts[1].text = sec10.ToString();
        matchTimeTexts[2].text = min1.ToString();
        matchTimeTexts[3].text = min10.ToString();

        // ShotClock
        int shotClock10 = reservShotClock / 10;
        int shotClock1  = reservShotClock % 10;

        shotClock_Texts[0].text = shotClock1.ToString();
        shotClock_Texts[1].text = shotClock10.ToString();

        // TimeOut
        int reservTimeOut_M = (int)reservTimeOut / 60;
        int reservTimeOut_S = (int)reservTimeOut % 60;

        int reservTimeOut_M10 = reservTimeOut_M / 10;
        int reservTimeOut_M1  = reservTimeOut_M % 10;

        int reservTimeOut_S10 = reservTimeOut_S / 10;
        int reservTimeOut_S1  = reservTimeOut_S % 10;

        timeOutTexts[0].text = reservTimeOut_S1.ToString();
        timeOutTexts[1].text = reservTimeOut_S10.ToString();
        timeOutTexts[2].text = reservTimeOut_M1.ToString();
        timeOutTexts[3].text = reservTimeOut_M10.ToString();

        // Quater
        QTRText.text = ScoreBoardManager.instance.match_Quater.ToString();
    }

    internal void RefreshDisplayBtns()
    {
        int childCount = displayContentTr.childCount;
        for(int i =0; i < childCount; i++)
        {
            Destroy(displayContentTr.GetChild(i).gameObject);
        }

        for(int i =0; i < Display.displays.Length; i++)
        {
            DisplayBtn displayNode = Instantiate(displayBtn, displayContentTr).GetComponent<DisplayBtn>();
            displayNode.idx = i;
            displayNode.GetComponentInChildren<TextMeshProUGUI>().text = "Display " + (i + 1);
        }
    }

    internal void ResetShotClockBtnGUI()
    {
        shotClock_14s_Btn.image.sprite = shotClock14BtnSprs[0];
        shotClock_24s_Btn.image.sprite = shotClock24BtnSprs[0];
    }

    internal void SwitchShotClockBtnGUI(bool is24)
    {
        if(is24)
        {
            shotClock_14s_Btn.image.sprite = shotClock14BtnSprs[0];
            shotClock_24s_Btn.image.sprite = shotClock24BtnSprs[1];
        }
        else
        {
            shotClock_14s_Btn.image.sprite = shotClock14BtnSprs[1];
            shotClock_24s_Btn.image.sprite = shotClock24BtnSprs[0];
        }
    }

    internal void SwitchPossesionBtnGUI(bool isLeft)
    {
        if(isLeft)
        {
            possesion_L_Btns.image.sprite = possesionLBtnSprs[1];
            possesion_R_Btns.image.sprite = possesionRBtnSprs[0];
        }
        else
        {
            possesion_L_Btns.image.sprite = possesionLBtnSprs[0];
            possesion_R_Btns.image.sprite = possesionRBtnSprs[1];
        }
    }

    internal void SwitchMacroPlayMatchBtnGUI(bool isPlay)
    {
        if(isPlay)
        {
            playMatchBtn.image.sprite = macroPlayMatchBtnSprs[1];
            playMatchTimeBtn.image.sprite = playMatchBtnSprs[1];
        }
        else
        {
            playMatchBtn.image.sprite = macroPlayMatchBtnSprs[0];
            playMatchTimeBtn.image.sprite = playMatchBtnSprs[0];
        }
    }

    internal void SwitchTimeOutBtnGUI(bool isPlay)
    {
        if (isPlay)
        {
            playTimeOutBtn.image.sprite = playTimeOutBtnSprs[1];
        }
        else
        {
            playTimeOutBtn.image.sprite = playTimeOutBtnSprs[0];
        }
    }

    internal void ChangeDisplay(int idx)
    {
        if (idx == 0)
            return;
        scoreboardCam.targetDisplay = idx;
    }
}