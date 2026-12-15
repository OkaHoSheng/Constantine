using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Start2Controller : MonoBehaviour
{
    [SerializeField] private Button _startButton;
    [SerializeField] private Button _settingButton;
    [SerializeField] private Button _quitButton;
    [SerializeField] private AudioSource _uiAudioSource;
    [SerializeField] private AudioClip _hoverClip;
    [SerializeField] private float _hoverVolume = 1f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.None; // 解除鎖定
        Cursor.visible = true;                  // 顯示游標

        _startButton.onClick.AddListener(OnStartButtonClick);
        //_settingButton.onClick.AddListener(OnSettingButtonClick);
        _quitButton.onClick.AddListener(OnQuitButtonClick);

        // 为每个按钮添加悬停音效
        AddHoverSound(_startButton);
        //AddHoverSound(_settingButton);
        AddHoverSound(_quitButton);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnDisable()
    {
        _startButton.onClick.RemoveListener(OnStartButtonClick);
        //_settingButton.onClick.RemoveListener(OnSettingButtonClick);
        _quitButton.onClick.RemoveListener(OnQuitButtonClick);
    }

    // 为按钮添加悬停音效监听
    private void AddHoverSound(Button button)
    {
        if (button == null) return;

        // 获取或添加 EventTrigger 组件
        EventTrigger trigger = button.GetComponent<EventTrigger>();
        if (trigger == null)
        {
            trigger = button.gameObject.AddComponent<EventTrigger>();
        }

        // 创建 PointerEnter 事件
        EventTrigger.Entry entry = new EventTrigger.Entry
        {
            eventID = EventTriggerType.PointerEnter
        };
        entry.callback.AddListener((data) => { PlayHoverSound(); });
        trigger.triggers.Add(entry);
    }

    // 播放悬停音效
    private void PlayHoverSound()
    {
        if (_uiAudioSource == null || _hoverClip == null) return;
        _uiAudioSource.PlayOneShot(_hoverClip, _hoverVolume);
    }

    private void OnStartButtonClick()
    {
        //先去加载给玩家的游玩提示然后再去加载主场景
        SceneManager.LoadScene("PlayerGuide");
    }

    private void OnSettingButtonClick()
    {
        Debug.Log("未実装");
    }

    private void OnQuitButtonClick()
    {
        Debug.Log("QuitGame");
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
    Application.Quit();
#endif

    }
}
