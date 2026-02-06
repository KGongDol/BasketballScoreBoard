using UnityEngine;
using UnityEngine.UI;
using System;
using System.IO;

public class DirectoryController : MonoBehaviour
{
    public Button closeBtn;
    public Button homeBtn;
    public Button awayBtn;

    [SerializeField]
    FileLoaderSystem fileLoaderSystem; // 확장자별 파일 처리 시스템 (Load & Play)

    DirectoryInfo defaultDirectroy; // 기본폴더 (바탕화면)
    DirectoryInfo currentDirectory; // 현재폴더
    DirectorySpawner directorySpawner; // 현재 경로에 있는 폴더, 파일 정보 생성/삭제 제어

    internal Sprite selectedSpr;

    private void OnEnable()
    {
        selectedSpr = null;
    }

    private void Awake()
    {
        // 프로그램이 최상단에 활성화 상태가 아니어도 플레이
        Application.runInBackground = true;

        directorySpawner = GetComponent<DirectorySpawner>();
        directorySpawner.Setup(this);

        // 최초 경로를 바탕화면으로 설정
        // Environment.GetFolderPath() : 윈도우에 존재하는 폴더 경로를 얻어오는 메소드
        // Environment.SpecialFolder : 윈도우에 존재하는 특수 폴더 열거형
        string desktopFolder = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

        if(PlayerPrefs.HasKey("LastPath"))
        {
            desktopFolder = PlayerPrefs.GetString("LastPath");
        }

        defaultDirectroy = new DirectoryInfo(desktopFolder);
        currentDirectory = new DirectoryInfo(desktopFolder);

        // 현재 폴더에 존재하는 디렉토리, 파일 생성
        UpdateDirectory(currentDirectory);

        closeBtn.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });

        homeBtn.onClick.AddListener(() =>
        {
            ControlPanelManager.instance.teamA_Logo_Image.sprite = selectedSpr;
            ScoreBoardManager.instance.teamA_Logo_Image.sprite = selectedSpr;
            ScoreBoardManager.instance.teamA_Background_Logo_Image.sprite = selectedSpr;
            gameObject.SetActive(false);
        });

        awayBtn.onClick.AddListener(() =>
        {
            ControlPanelManager.instance.teamB_Logo_Image.sprite = selectedSpr;
            ScoreBoardManager.instance.teamB_Logo_Image.sprite = selectedSpr;
            ScoreBoardManager.instance.teamB_Background_Logo_Image.sprite = selectedSpr;

            gameObject.SetActive(false);
        });
    }

    private void Update()
    {
        if(selectedSpr != null)
        {
            homeBtn.interactable = true;
            awayBtn.interactable = true;
        }
        else
        {
            homeBtn.interactable = false;
            awayBtn.interactable = false;
        }

        if(Input.GetKeyDown(KeyCode.Escape))
        {
            UpdateDirectory(defaultDirectroy);
        }

        if(Input.GetKeyDown(KeyCode.Backspace))
        {
            MoveToParentFolder(currentDirectory);
        }
    }

    /// <summary>
    /// 현재 폴더 정보 업데이트
    /// </summary>
    /// <param name="directory"></param>
    void UpdateDirectory(DirectoryInfo directory)
    {
        // 현재 경로 설정
        currentDirectory = directory;
        
        PlayerPrefs.SetString("LastPath", currentDirectory.FullName);

        // 현재 폴더에 존재하는 모든 폴더, 파일 PanelData 생성
        directorySpawner.UpdateDirectory(currentDirectory);

        // 현재 폴더 이름 출력
        //Debug.Log($"현재 폴더명: {currentDirectory.Name}");

        //// 현재 폴더에 존재하는 모든 폴더 이름 출력
        //foreach(DirectoryInfo dir in currentDirectory.GetDirectories())
        //{
        //    Debug.Log(dir.Name);
        //}

        //// 현재 폴더에 존재하는 모든 파일 이름 출력
        //foreach(FileInfo file in currentDirectory.GetFiles())
        //{
        //    Debug.Log(file.Name);
        //}
    }

    /// <summary>
    /// 상위 폴더로 이동
    /// </summary>
    /// <param name="directory"></param>
    void MoveToParentFolder(DirectoryInfo directory)
    {
        // 상위폴더가 없으면 종료
        if (directory.Parent == null) return;

        UpdateDirectory(directory.Parent);
    }

    public void UpdateInputs(string data)
    {
        // 1. 선택한 목록(data)이 "..."이면 상위 폴더로 이동
        if(data.Equals("..."))
        {
            MoveToParentFolder(currentDirectory);

            return;
        }

        // 2. 선택한 목록(data)이 폴더이면 선택한 폴더 내부로 이동
        foreach(DirectoryInfo directory in currentDirectory.GetDirectories())
        {
            if(data.Equals(directory.Name))
            {
                UpdateDirectory(directory);

                return;
            }
        }

        // 3. 선택한 목록(data)이 파일이면 확장자에 따라 처리
        foreach(FileInfo file in currentDirectory.GetFiles())
        {
            if(data.Equals(file.Name))
            {
                //Debug.Log($"선택한 파일의 이름: {file.FullName }");

                fileLoaderSystem.LoadFile(file);
            }
        }
    }
}
