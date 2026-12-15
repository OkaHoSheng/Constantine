using UnityEngine;
using TMPro; // 修复 CS0234 错误：引入 TextMeshPro 的命名空间

public class InfoDisplayHelper : MonoBehaviour
{
    [Tooltip("面板上用于显示标题/名称的 TextMeshPro 组件。")]
    public TextMeshProUGUI titleText;

    [Tooltip("面板上用于显示信息的 TextMeshPro 组件。")]
    public TextMeshProUGUI messageText;

    /// <summary>
    /// 接收 InteractableObject 传递过来的名称/标题。
    /// 此方法通过 SendMessage 调用。
    /// </summary>
    /// <param name="title">要显示的名称。</param>
    public void SetTitle(string title)
    {
        if (titleText != null)
        {
            titleText.text = title;
        }
        else
        {
            Debug.LogWarning("InfoDisplayHelper: titleText 引用丢失。无法设置物品名称。");
        }
    }

    /// <summary>
    /// 接收 InteractableObject 传递过来的描述信息。
    /// 此方法通过 SendMessage 调用。
    /// </summary>
    /// <param name="message">要显示的内容。</param>
    public void SetMessage(string message)
    {
        if (messageText != null)
        {
            messageText.text = message;
        }
        else
        {
            Debug.LogError("InfoDisplayHelper: messageText 引用丢失。无法设置信息描述。");
        }
    }

    /// <summary>
    /// 关闭按钮调用此方法来销毁面板实例。
    /// </summary>
    public void ClosePanel()
    {
        // 销毁 Panel 自身，从而关闭 UI。
        Destroy(gameObject);
    }
}