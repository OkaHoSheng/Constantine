using System.Collections;
using TMPro;
using UnityEngine;

public class DeathScene : MonoBehaviour
{
    [SerializeField] private TMP_Text _title;
    [SerializeField] private GameObject _pressAnyButton;
    [SerializeField] private TMP_Text _pressAnyButtonText;
    [SerializeField, TextArea] private string _overrideTitleText;
    [SerializeField] private float _revealDuration = 3f;
    [SerializeField] private float _blinkInterval = 0.6f;

    [Header("下一步切换")]
    [SerializeField] private GameObject _start2Group;  // Start2 的组群对象
    [SerializeField] private GameObject _currentPanel; // 当前面板（如果为空则失活自身）

    private bool _isTitleRevealing;
    private Coroutine _blinkRoutine;
    private bool _canPressAnyKey;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _canPressAnyKey = false;

        if (_pressAnyButton != null)
        {
            _pressAnyButton.SetActive(false);
        }

        // 确保 Start2 组群初始为隐藏状态
        if (_start2Group != null)
        {
            _start2Group.SetActive(false);
        }

        ShowTitle();
    }

    void Update()
    {
        // 当可以按键且检测到任意输入时
        if (_canPressAnyKey && Input.anyKeyDown)
        {
            OnAnyKeyPressed();
        }
    }

    public void ShowTitle()
    {
        if (_isTitleRevealing || _title == null)
        {
            return;
        }

        _isTitleRevealing = true;
        StartCoroutine(RevealTitle());
    }

    private IEnumerator RevealTitle()
    {
        // 准备文本内容
        string finalText = string.IsNullOrEmpty(_overrideTitleText) ? _title.text : _overrideTitleText;
        _title.text = finalText;
        _title.maxVisibleCharacters = 0;
        _title.ForceMeshUpdate();

        int totalCharacters = _title.textInfo.characterCount;
        if (totalCharacters == 0)
        {
            _isTitleRevealing = false;
            yield break;
        }

        float duration = _revealDuration <= 0f ? 3f : _revealDuration;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float eased = Mathf.SmoothStep(0f, 1f, t);
            int visible = Mathf.Clamp(Mathf.FloorToInt(eased * totalCharacters), 0, totalCharacters);
            _title.maxVisibleCharacters = visible;
            yield return null;
        }

        _title.maxVisibleCharacters = totalCharacters;
        _isTitleRevealing = false;

        if (_pressAnyButton != null)
        {
            _pressAnyButton.SetActive(true);
            if (_blinkRoutine != null)
            {
                StopCoroutine(_blinkRoutine);
            }
            _blinkRoutine = StartCoroutine(BlinkPressAnyButton());
        }

        yield return new WaitForSeconds(0.2f);
        // 允许按任意键继续
        if (_start2Group != null)
        {
            _start2Group.SetActive(true);
        }

    }

    private IEnumerator BlinkPressAnyButton()
    {
        TMP_Text targetText = _pressAnyButtonText != null
            ? _pressAnyButtonText
            : _pressAnyButton != null ? _pressAnyButton.GetComponentInChildren<TMP_Text>() : null;

        if (targetText == null)
        {
            yield break;
        }

        Color baseColor = targetText.color;
        float minAlpha = 0.1f;
        float maxAlpha = baseColor.a;
        float halfCycle = Mathf.Max(0.05f, _blinkInterval * 0.5f);

        while (true)
        {
            // 淡出
            yield return FadeAlpha(targetText, maxAlpha, minAlpha, halfCycle);
            // 淡入
            yield return FadeAlpha(targetText, minAlpha, maxAlpha, halfCycle);
        }
    }

    private IEnumerator FadeAlpha(TMP_Text text, float from, float to, float duration)
    {
        float elapsed = 0f;
        Color c = text.color;
        duration = Mathf.Max(0.01f, duration);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            c.a = Mathf.Lerp(from, to, t);
            text.color = c;
            yield return null;
        }

        c.a = to;
        text.color = c;
    }

    // 处理按任意键后的切换逻辑
    private void OnAnyKeyPressed()
    {
        _canPressAnyKey = false; // 防止重复触发

        // 停止闪烁协程
        if (_blinkRoutine != null)
        {
            StopCoroutine(_blinkRoutine);
            _blinkRoutine = null;
        }

        // 激活 Start2 组群
        if (_start2Group != null)
        {
            _start2Group.SetActive(true);
        }

        // 失活当前面板
        if (_currentPanel != null)
        {
            _currentPanel.SetActive(false);
        }
        else
        {
            // 如果未指定 _currentPanel，则失活自身
            gameObject.SetActive(false);
        }
    }

    private void OnDisable()
    {
        if (_blinkRoutine != null)
        {
            StopCoroutine(_blinkRoutine);
            _blinkRoutine = null;
        }

        if (_pressAnyButton != null)
        {
            _pressAnyButton.SetActive(false);
        }

        _isTitleRevealing = false;
        _canPressAnyKey = false;
    }
}
