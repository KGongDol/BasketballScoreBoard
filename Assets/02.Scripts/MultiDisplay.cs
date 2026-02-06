using UnityEngine;

public class MultiDisplay : MonoBehaviour
{
    internal static MultiDisplay instance;

    public MultiDisplay Instance
    {
        get
        {
            if (instance == null)
                instance = new MultiDisplay();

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

    void Start()
    {
        DetactDisplay();
    }

    internal void DetactDisplay()
    {
        for (int i = 0; i < Display.displays.Length; i++)
        {
            Display.displays[i].Activate();
        }
        ControlPanelManager.instance.RefreshDisplayBtns();
    }
}