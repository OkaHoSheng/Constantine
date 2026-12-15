using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GuideScene_Text : MonoBehaviour
{
    [Header("UI 组件")]
    public TextMeshProUGUI guideText;          // 场景中用于显示文字的 TMP 文本
    public Button enterGameButton;  // 场景中用于进入主场景的 Button

    [Header("引导文本（逐行显示）")]
    [TextArea(2, 5)]
    public string[] lines;          // 在 Inspector 中填入每一行/每一段引导文本

    [Header("下一个场景名称")]
    public string nextSceneName = "MainScene"; // 这里改成你实际的主场景名称

    [Header("异步加载 UI（可选）")]
    public GameObject loadingPanel;           // 不填也可以
    public Slider loadingSlider;              // 不填也可以
    public TextMeshProUGUI loadingTextTMP;    // 不填也可以
    [Tooltip("加载到 100% 后，延迟多久再切场景（秒）")]
    public float activateDelay = 0.15f;

    [Header("打字机效果")]
    [Tooltip("单个字符的基础间隔时间（秒）")]
    public float charInterval = 0.05f;
    [Tooltip("打字机速度缓动曲线，X 为进度 0-1，Y 为间隔倍率")]
    public AnimationCurve typingEase = AnimationCurve.EaseInOut(0f, 1.2f, 1f, 0.8f);

    [Header("按钮缓动")]
    [Tooltip("按钮闪烁/缩放的强度，比如 0.08 表示 ±8%")]
    public float buttonPulseScale = 0.08f;
    [Tooltip("按钮闪烁速度")]
    public float buttonPulseSpeed = 2.2f;
    [Tooltip("按钮透明度闪烁的幅度（0-1），0 关闭透明度闪烁")]
    public float buttonAlphaPulse = 0.35f;

    private int currentIndex = -1;  // 当前显示到第几行
    private bool isTyping = false;  // 当前是否在逐字显示
    private Coroutine typingRoutine;
    private Coroutine buttonPulseRoutine;
    private CanvasGroup buttonCanvasGroup;
    private Vector3 buttonBaseScale;
    private bool isLoadingScene = false;

    void Start()
    {
        // 初始化：清空文字，隐藏按钮
        if (guideText != null)
        {
            guideText.text = "";
        }

        if (enterGameButton != null)
        {
            enterGameButton.gameObject.SetActive(false);
            enterGameButton.onClick.AddListener(OnEnterGameClicked);
            buttonCanvasGroup = enterGameButton.GetComponent<CanvasGroup>();
            if (buttonCanvasGroup == null)
            {
                buttonCanvasGroup = enterGameButton.gameObject.AddComponent<CanvasGroup>();
            }
            buttonBaseScale = enterGameButton.transform.localScale;
        }

        // 一开始先显示第一行
        ShowNextLine();
    }

    void Update()
    {
        // 鼠标左键 / 触摸点击屏幕
        if (Input.GetMouseButtonDown(0))
        {
            OnClickAdvance();
        }
    }

    /// <summary>
    /// 处理点击：仅在当前行完整显示后，才允许进入下一行
    /// </summary>
    private void OnClickAdvance()
    {
        // 点击时若仍在打字，直接忽略（保证“全部出来后”才能继续）
        if (isTyping)
        {
            return;
        }

        // 已经显示完所有行，等待玩家点按钮进入下一场景
        if (currentIndex >= lines.Length - 1)
        {
            return;
        }

        // 进入下一行
        ShowNextLine();
    }

    /// <summary>
    /// 显示下一行文本；当所有内容显示完后，显示按钮
    /// </summary>
    private void ShowNextLine()
    {
        // 递增索引
        currentIndex++;

        // 还有内容未显示
        if (currentIndex >= 0 && currentIndex < lines.Length)
        {
            // 停掉之前的打字协程（安全处理）
            if (typingRoutine != null)
            {
                StopCoroutine(typingRoutine);
            }

            // 开始逐字显示
            typingRoutine = StartCoroutine(TypeLine(lines[currentIndex]));
        }
        else
        {
            // 所有行都已经显示完毕，显示按钮
            if (enterGameButton != null)
            {
                enterGameButton.gameObject.SetActive(true);
                StartButtonPulse();
            }
        }
    }

    /// <summary>
    /// 打字机显示当前行，带缓动
    /// </summary>
    private IEnumerator TypeLine(string line)
    {
        isTyping = true;

        if (guideText != null)
        {
            guideText.text = "";
        }

        if (string.IsNullOrEmpty(line))
        {
            // 空行直接完成
            isTyping = false;
            yield break;
        }

        StringBuilder sb = new StringBuilder();
        int total = line.Length;

        for (int i = 0; i < total; i++)
        {
            sb.Append(line[i]);

            if (guideText != null)
            {
                guideText.text = sb.ToString();
            }

            // 计算缓动后的间隔
            float t = (float)i / Mathf.Max(1, total - 1); // 0 -> 1
            float ease = typingEase != null ? typingEase.Evaluate(t) : 1f;
            float wait = Mathf.Max(0.001f, charInterval * ease);

            yield return new WaitForSeconds(wait);
        }

        isTyping = false;

        // 如果这是最后一行，显示按钮
        if (currentIndex >= lines.Length - 1)
        {
            if (enterGameButton != null)
            {
                enterGameButton.gameObject.SetActive(true);
                StartButtonPulse();
            }
        }
    }

    /// <summary>
    /// 点击“进入主场景”按钮
    /// </summary>
    private void OnEnterGameClicked()
    {
        StopButtonPulse();

        if (isLoadingScene)
        {
            return;
        }

        if (string.IsNullOrEmpty(nextSceneName))
        {
            Debug.LogWarning("nextSceneName 未设置！");
            return;
        }

        StartCoroutine(LoadMainSceneAsync());
    }

    private IEnumerator LoadMainSceneAsync()
    {
        isLoadingScene = true;

        if (loadingPanel != null)
        {
            loadingPanel.SetActive(true);
        }

        AsyncOperation op = SceneManager.LoadSceneAsync(nextSceneName);
        op.allowSceneActivation = false;

        while (op.progress < 0.9f)
        {
            float p = Mathf.Clamp01(op.progress / 0.9f); // 0~1
            if (loadingSlider != null) loadingSlider.value = p;
            if (loadingTextTMP != null) loadingTextTMP.text = $"Loading... {(int)(p * 100f)}%";
            yield return null;
        }

        if (loadingSlider != null) loadingSlider.value = 1f;
        if (loadingTextTMP != null) loadingTextTMP.text = "Loading... 100%";

        if (activateDelay > 0f)
        {
            yield return new WaitForSeconds(activateDelay);
        }

        op.allowSceneActivation = true;
    }

    /// <summary>
    /// 开始按钮闪烁/缩放效果
    /// </summary>
    private void StartButtonPulse()
    {
        if (buttonPulseRoutine != null)
        {
            StopCoroutine(buttonPulseRoutine);
        }

        if (enterGameButton != null)
        {
            buttonPulseRoutine = StartCoroutine(PulseButton());
        }
    }

    /// <summary>
    /// 停止按钮闪烁/缩放效果
    /// </summary>
    private void StopButtonPulse()
    {
        if (buttonPulseRoutine != null)
        {
            StopCoroutine(buttonPulseRoutine);
            buttonPulseRoutine = null;
        }

        if (enterGameButton != null)
        {
            enterGameButton.transform.localScale = buttonBaseScale;
            if (buttonCanvasGroup != null)
            {
                buttonCanvasGroup.alpha = 1f;
            }
        }
    }

    /// <summary>
    /// 持续让按钮闪烁和轻微缩放
    /// </summary>
    private IEnumerator PulseButton()
    {
        float time = 0f;
        while (true)
        {
            time += Time.deltaTime * buttonPulseSpeed;
            float wave = Mathf.Sin(time);              // -1 ~ 1
            float scaleOffset = wave * buttonPulseScale;
            float alphaOffset = wave * buttonAlphaPulse;

            if (enterGameButton != null)
            {
                enterGameButton.transform.localScale = buttonBaseScale * (1f + scaleOffset);
            }

            if (buttonCanvasGroup != null && buttonAlphaPulse > 0f)
            {
                buttonCanvasGroup.alpha = Mathf.Clamp01(1f - alphaOffset);
            }

            yield return null;
        }
    }
}