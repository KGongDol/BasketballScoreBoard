using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;

public class ImageLoader : MonoBehaviour
{
    [SerializeField]
    GameObject panelImageViewer; // 이미지 정보를 출력하는 Panel

    [SerializeField]
    Image imageDrawTextrue; // 파일이 나타내는 이미지 출력

    [SerializeField]
    TextMeshProUGUI textFileData; // Image UI 최대 크기

    float maxWidth = 500;
    float maxHeight = 500;

    private void OnEnable()
    {
        panelImageViewer.SetActive(false);
    }

    public void OnLoad(FileInfo file)
    {
        // 파일로부터 Bytes 데이터를 불러온다.
        byte[] byteTexture = File.ReadAllBytes(file.FullName);

        // byteTexture에 있는 byte 배열 정보를 바탕으로 Texture2D 이미지 파일 데이터 생성
        Texture2D texture2D = new Texture2D(0, 0);
        if (byteTexture.Length > 0)
            texture2D.LoadImage(byteTexture);

        // 이미지를 출력하는 Image UI의 크기 설정
        // 원본 텍스터의 width 크기가 Iamge UI의 최대 width 크기보다 크면

        if (texture2D.width > 1024 || texture2D.height > 1024)
            return;

        // 이미지 정보를 출력하는 Panel 활성화
        panelImageViewer.SetActive(true);

        if (texture2D.width > texture2D.height)
        {
            if (texture2D.width > maxWidth)
            {
                imageDrawTextrue.rectTransform.sizeDelta = new Vector2(maxWidth, maxWidth / texture2D.width * texture2D.height);
            }
            else
            {
                imageDrawTextrue.rectTransform.sizeDelta = new Vector2(texture2D.width, texture2D.height);
            }
        }
        else
        {
            if (texture2D.height > maxHeight) // 원본 텍스처의 height 크기가 Image UI의 최대 height 크기보다 크면
            {
                imageDrawTextrue.rectTransform.sizeDelta = new Vector2(maxHeight / texture2D.height * texture2D.width, maxHeight);
            }
            else
            {
                imageDrawTextrue.rectTransform.sizeDelta = new Vector2(texture2D.width, texture2D.height);
            }
        }

        // Texture2D -> Sprite 변환
        Sprite sprite = Sprite.Create(texture2D, new Rect(0, 0, texture2D.width, texture2D.height), new Vector2(0.5f, 0.5f));

        GetComponent<DirectoryController>().selectedSpr = sprite;

        // iamgeDrawTexture Image UI에 보여지는 이미지를 sprite로 설정
        imageDrawTextrue.sprite = sprite;

        // 이미지 파일 정보 출력
        textFileData.text = $"{file.Name} ({texture2D.width} x {texture2D.height}, {file.Length}Bytes)";

    }

    public void OffLoad()
    {
        // 이미지 정보를 출력하는 Panel 비활성화
        panelImageViewer.SetActive(false);
    }
}