using System.Collections.Generic;
using UnityEngine;


public class UIManager : Singleton<UIManager>
{
   
    [SerializeField]
    private Dictionary<string, GameObject> uiPanelsDict = new Dictionary<string, GameObject>();

    [Header("Default Panel")]
    [SerializeField]
    private string startPanelName = "MainMenuPanel";


    private GameObject currentPanel = null;



    protected override void Awake()
    {
        
        base.Awake();

        if (GetInstance() == this)
        {
            RegisterAllPanels();
        }
    }

    private void Start()
    {
        if (uiPanelsDict.Count > 0)
        {
            ShowPanel(startPanelName);
        }
    }


    private void RegisterAllPanels()
    {
        uiPanelsDict.Clear();
        // 遍历 UIManager 对象下的所有子对象
        foreach (Transform child in transform)
        {
            // 注册面板
            uiPanelsDict.Add(child.name, child.gameObject);

            // 默认全部隐藏（仅将面板组件SetActive(false)，不影响注册）
            child.gameObject.SetActive(false);
        }

    }

    public void ShowPanel(string panelName)
    {
       
        if (!uiPanelsDict.ContainsKey(panelName))
        {
            
            return;
        }

        GameObject targetPanel = uiPanelsDict[panelName];

        
        if (currentPanel == targetPanel)
        {
            return;
        }

       
        if (currentPanel != null)
        {
            currentPanel.SetActive(false);
        }
        
        targetPanel.SetActive(true);
        currentPanel = targetPanel;

        
    }


    public void HideCurrentPanel()
    {
        if (currentPanel != null)
        {
            currentPanel.SetActive(false);
            currentPanel = null;
            Debug.Log("[UIManager] 当前面板已关闭。");
        }
    }
}