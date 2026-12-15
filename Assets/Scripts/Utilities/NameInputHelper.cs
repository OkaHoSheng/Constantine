using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

/// <summary>
/// 名字输入UI控制器 - 简化版
/// 挂载在 Resources/UI/NameType 预制体上
/// </summary>
public class NameInputHelper : MonoBehaviour
{
    [Header("UI组件")]
    [SerializeField] private TMP_InputField nameInputField;
    [SerializeField] private Button confirmButton;
    [SerializeField] private Button cancelButton;
    [SerializeField] private TextMeshProUGUI hintText;
    
    [Header("设置")]
    [SerializeField] private string hintMessage = "输入恶魔的真实名字：";
    [SerializeField] private bool autoCloseOnConfirm = false;

    private DemonInteractable demonInteractable;
    private PlayerInput playerInput;

    void Start()
    {
        // 初始化UI
        if (hintText != null) hintText.text = hintMessage;
        if (nameInputField != null)
        {
            nameInputField.Select();
            nameInputField.ActivateInputField();
            nameInputField.onSubmit.AddListener(_ => SubmitName());
        }
        
        // 绑定按钮
        if (confirmButton != null) confirmButton.onClick.AddListener(SubmitName);
        if (cancelButton != null) cancelButton.onClick.AddListener(CloseUI);
        
        // 暂停玩家输入
        playerInput = FindFirstObjectByType<PlayerInput>();
        if (playerInput != null) playerInput.enabled = false;
        
        // 显示鼠标
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    void OnDestroy()
    {
        // 恢复玩家输入
        if (playerInput != null) playerInput.enabled = true;
        
        // 恢复鼠标
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            CloseUI();
    }

    public void SetDemonInteractable(DemonInteractable demon)
    {
        demonInteractable = demon;
    }

    private void SubmitName()
    {
        if (nameInputField == null) return;
        
        string inputName = nameInputField.text;
        if (string.IsNullOrWhiteSpace(inputName))
        {
            ShowError("名字不能为空！");
            return;
        }

        if (demonInteractable != null)
        {
            demonInteractable.ValidateName(inputName);
            if (autoCloseOnConfirm) CloseUI();
        }
        else
        {
            CloseUI();
        }
    }

    private void CloseUI()
    {
        Destroy(gameObject);
    }

    private void ShowError(string msg)
    {
        if (hintText != null)
        {
            hintText.text = msg;
            hintText.color = Color.red;
            Invoke(nameof(ResetHint), 2f);
        }
    }

    private void ResetHint()
    {
        if (hintText != null)
        {
            hintText.text = hintMessage;
            hintText.color = Color.white;
        }
    }
}
