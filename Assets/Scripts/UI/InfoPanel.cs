using TMPro;
using UnityEngine;

public class InfoPanel : BasePanel
{
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI messageText;
    
    private const string _panelName = "InfoPanel";


    public void SetInfo(string title, string message)
    {
        titleText.text = title;
        messageText.text = message;
    }
}
