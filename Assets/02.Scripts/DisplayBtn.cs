using UnityEngine;
using UnityEngine.UI;

public class DisplayBtn : MonoBehaviour
{
    internal int idx = -1;
    Button myBtn;
    
    void Start()
    {
        myBtn = GetComponent<Button>();

        myBtn.onClick.AddListener(() =>
        {
            ControlPanelManager.instance.ChangeDisplay(idx);
        });
    }
}
