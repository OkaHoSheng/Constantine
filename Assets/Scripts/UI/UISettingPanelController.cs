using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using UnityEngine.InputSystem;

/// <summary>
/// 设置/暂停面板控制器
/// 按 ESC 打开/关闭
/// </summary>
public class UISettingPanelController : MonoBehaviour
{
    [Header("面板")]
    [SerializeField] private GameObject settingPanel;

    [Header("按钮")]
    [SerializeField] private Button btnResume;
    [SerializeField] private Button btnQuit;

    [Header("音频设置")]
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private string volumeParameter = "MasterVolume";

    private bool isPaused;
    private PlayerInput playerInput;

    public static bool IsPaused { get; private set; }

    private void Start()
    {
        playerInput = FindFirstObjectByType<PlayerInput>();

        // 绑定按钮
        if (btnResume != null) btnResume.onClick.AddListener(ResumeGame);
        if (btnQuit != null) btnQuit.onClick.AddListener(QuitGame);

        // 绑定音量滑块
        if (volumeSlider != null)
        {
            volumeSlider.onValueChanged.AddListener(SetVolume);
            // 初始化滑块值
            if (audioMixer != null && audioMixer.GetFloat(volumeParameter, out float vol))
                volumeSlider.value = Mathf.Pow(10f, vol / 20f);
        }

        // 初始隐藏
        if (settingPanel != null) settingPanel.SetActive(false);
    }

    private void OnDestroy()
    {
        if (btnResume != null) btnResume.onClick.RemoveListener(ResumeGame);
        if (btnQuit != null) btnQuit.onClick.RemoveListener(QuitGame);
        if (volumeSlider != null) volumeSlider.onValueChanged.RemoveListener(SetVolume);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // 如果 Panel_hint 打开，不响应
            if (Panel_hint.IsPanelOpen) return;

            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void PauseGame()
    {
        if (settingPanel != null) settingPanel.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
        IsPaused = true;

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        if (playerInput != null) playerInput.enabled = false;
    }

    public void ResumeGame()
    {
        if (settingPanel != null) settingPanel.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
        IsPaused = false;

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        if (playerInput != null) playerInput.enabled = true;
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void SetVolume(float value)
    {
        if (audioMixer != null)
        {
            // 将 0-1 的滑块值转换为分贝 (-80 到 0)
            float db = value > 0.001f ? Mathf.Log10(value) * 20f : -80f;
            audioMixer.SetFloat(volumeParameter, db);
        }
    }
}
