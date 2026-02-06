using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class LocalImageData : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler, IPointerExitHandler
{
    [SerializeField]
    internal Image imageIcon; // 파일의 속성에 따라 아이콘 출력
    [SerializeField]
    TextMeshProUGUI textDataName; // 파일의 이름 출력

    DataType dataType; // 파일의 속성

    string fileName; // 파일 이름
    internal string FileName => fileName; // 외부에서 확인하기 위한 Get 프로퍼티

    int maxFileNameLength = 10; // 파일 이름의 최대 길이

    DirectoryController directoryController;

    public Sprite folderIcon;

    public void Setup(DirectoryController controller, string fileName, DataType dataType)
    {
        directoryController = controller;

        // 만약 PanelData 오브젝트의 Image 컴포넌트를 삭제하지 않았으면 PanelData가 Get된다.
        //imageIcon = GetComponentInChildren<Image>();
        //textDataName = GetComponentInChildren<TextMeshProUGUI>();

        this.fileName = fileName;
        this.dataType = dataType;

        // 아이콘 이미지 설정
        if (dataType == DataType.Directory)
            imageIcon.sprite = folderIcon;
        //imageIcon.sprite = spriteIcons[(int)this.dataType];

        // 파일 이름 출력
        textDataName.text = this.fileName;
        // 파일 이름의 최대 길이 maxFileNameLength를 넘어가면 이름의 뒷부분을 잘라내고 ".." 추가
        if (fileName.Length >= maxFileNameLength)
        {
            textDataName.text = fileName.Substring(0, maxFileNameLength);
            textDataName.text += "..";
        }

        // 파일 이름 색상 설정 (폴더 = 노란색, 파일 = 한얀색 )
        SetTextColor();
    }

    void SetTextColor()
    {
        if (dataType == DataType.Directory)
        {
            textDataName.color = Color.yellow;
        }
        else
        {
            textDataName.color = Color.white;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        textDataName.color = Color.red;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        directoryController.UpdateInputs(fileName);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        SetTextColor();
    }
}
