using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
using System.IO;

public class DirectorySpawner : MonoBehaviour
{
    [SerializeField]
    TextMeshProUGUI textDirectoryName; // 현재 경로 이름을 나타내는 Text UI

    [SerializeField]
    Scrollbar verticalScrollbar;    // 폴더, 파일들이 배치되는 ScrollView의 스크롤바

    [SerializeField]
    GameObject panelDataPrefab;  // 현재 폴더에 존재하는 폴더, 파일의 파일명(Icon)을 나타내는 프리팝

    [SerializeField]
    Transform parentContent; // 생성되는 Text UI가 저장되는 부모 오브젝트(ScrollView의 Content)

    DirectoryController directoryController; // DirectoryController 주소 정보. Data 클래스에 전달

    List<LocalImageData> fileList; // 현재 폴더에 존재하는 파일 리스트

    float maxHeight = 160;
    float maxWidth = 160;

    public void Setup(DirectoryController controller)
    {
        directoryController = controller;

        // 현재 폴더에 존재하는 디렉토리, 파일 오브젝트 리스트
        fileList = new List<LocalImageData>();
    }

    /// <summary>
    /// 현재 경로에 존재하는 폴더, 파일의 Text UI 생성
    /// </summary>
    /// <param name="currentDirectory"></param>
    public void UpdateDirectory(DirectoryInfo currentDirectory)
    {
        // 기존에 생성되어 있는 데이터 정보 삭제
        for(int i =0; i < fileList.Count; ++i)
        {
            Destroy(fileList[i].gameObject);
        }

        fileList.Clear();

        // 현재 폴더 이름 출력
        textDirectoryName.text = currentDirectory.FullName;

        // Scrollbar value를 1로 설정해서 목록의 가장 위로 이동
        verticalScrollbar.value = 1;

        // 상위 폴더로 이동하기 위한 "..." 생성
        SpawnData("...", DataType.Directory);

        // 현재 폴더에 존재하는 모든 폴더 Text UI 생성 [Directorys]
        foreach(DirectoryInfo directory in currentDirectory.GetDirectories())
        {
            SpawnData(directory.Name, DataType.Directory);
        }

        // 현재 폴더에 존재하는 모든 파일 Text UI 생성 [Files]
        foreach(FileInfo file in currentDirectory.GetFiles())
        {
            if (file.FullName.Contains(".jpg") || file.FullName.Contains(".png") || file.FullName.Contains(".jpeg") 
                || file.FullName.Contains(".tiff") || file.FullName.Contains(".bmp") || file.FullName.Contains(".svg"))
            {
                byte[] byteTexture = File.ReadAllBytes(file.FullName);
                Texture2D texture2D = new Texture2D(0, 0);
                if (byteTexture.Length > 0)
                    texture2D.LoadImage(byteTexture);

                LocalImageData localImageData = SpawnData(file.Name, DataType.File);

                if(texture2D.width > texture2D.height)
                {
                    if (texture2D.width > maxWidth)
                    {
                        localImageData.imageIcon.rectTransform.sizeDelta = new Vector2(maxWidth, maxWidth / texture2D.width * texture2D.height);
                    }
                    else
                    {
                        localImageData.imageIcon.rectTransform.sizeDelta = new Vector2(texture2D.width, texture2D.height);
                    }
                }
                else
                {
                    if (texture2D.height > maxHeight) // 원본 텍스처의 height 크기가 Image UI의 최대 height 크기보다 크면
                    {
                        localImageData.imageIcon.rectTransform.sizeDelta = new Vector2(maxHeight / texture2D.height * texture2D.width, maxHeight);
                    }
                    else
                    {
                        localImageData.imageIcon.rectTransform.sizeDelta = new Vector2(texture2D.width, texture2D.height);
                    }
                }

                // Texture2D -> Sprite 변환
                Sprite sprite = Sprite.Create(texture2D, new Rect(0, 0, texture2D.width, texture2D.height), new Vector2(0.5f, 0.5f));

                localImageData.imageIcon.sprite = sprite;
            }
        }

        // 폴더, 파일 정보가 저장되어 있는 리스를 FileName 오름차순으로 정렬
        fileList.Sort((a,b) => a.FileName.CompareTo(b.FileName));

        // 정렬이 완료된 fileList를 기준으로 화면에 배치된 오브젝트도 재정렬
        // 상위 폴더로 이동하는 "..."는 제일 위에 위치
        for(int i = 0; i< fileList.Count; ++i)
        {
            fileList[i].transform.SetSiblingIndex(i);

            if(fileList[i].FileName.Equals("..."))
            {
                fileList[i].transform.SetAsFirstSibling();
            }
        }
    }


    public LocalImageData SpawnData(string fileName, DataType type)
    {
        GameObject clone = Instantiate(panelDataPrefab);

        // 생성한 Panel UI를 Content 자식으로 배치하고, 크기를 1로 설정
        clone.transform.SetParent(parentContent);
        clone.transform.localScale = Vector3.one;

        LocalImageData data = clone.GetComponent<LocalImageData>();
        data.Setup(directoryController ,fileName, type);

        // 파일 정렬, 삭제를 위해 리스트에 저장
        fileList.Add(data);

        return data;
    }
}
