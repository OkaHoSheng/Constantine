using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 优化版线索面板：
/// 1. 强化了 Start 初始化，确保 IsPanelOpen 和鼠标状态在运行瞬间同步。
/// 2. 默认选中索引 0，防止 UI 元素在初次打开前处于“无引用”或隐藏状态。
/// </summary>
public class Panel_hint : MonoBehaviour
{
    public const int ClueCount = 3;

    [Header("基础")]
    public GameObject panelRoot;
    public KeyCode toggleKey = KeyCode.Tab;

    [Header("按钮高亮")]
    public Color selectedButtonColor = new Color(1f, 0.92f, 0.3f);
    public Color normalButtonColor = Color.white;
    public Color selectedTextColor = new Color(1f, 0.92f, 0.3f);
    public Color normalTextColor = Color.white;

    [Header("揭示按钮动画")]
    public float pulseScale = 1.1f;
    public float pulseSpeed = 2f;

    [Serializable]
    public class DemonEntry
    {
        public string displayName; // 真名

        [Header("UI")]
        public Button selectButton;
        public TextMeshProUGUI buttonLabel;
        public TextMeshProUGUI[] clueSlots = new TextMeshProUGUI[ClueCount];
        public Button revealButton;

        // 运行时数据
        [HideInInspector] public string[] clues = new string[ClueCount];
        [HideInInspector] public bool[] collected = new bool[ClueCount];
        [HideInInspector] public bool revealed = false;
    }

    [Header("恶魔列表（索引 0/1/2 对应）")]
    public List<DemonEntry> demons = new List<DemonEntry>();

    private int currentIndex = 0; // 默认改为 0，避免 -1 导致初始化逻辑跳过
    private Coroutine pulseCoroutine;

    /// <summary>全局标志：面板是否打开（其他系统检查此标志来决定是否允许交互）</summary>
    public static bool IsPanelOpen { get; private set; }

    private void Start()
    {
        // --- 核心修复：强制状态同步 ---
        IsPanelOpen = false;
        if (panelRoot != null) panelRoot.SetActive(false);

        // 初始锁定鼠标（防止干扰交互系统）
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        // 初始化恶魔运行时数据
        InitializeData();

        // 绑定所有按钮事件
        BindButtonEvents();

        // 关键：在面板关闭的状态下，也要先执行一次选择逻辑，确保 UI 文本和颜色正确
        if (demons.Count > 0)
        {
            SelectDemon(0);
        }
    }

    private void InitializeData()
    {
        foreach (var d in demons)
        {
            d.clues = new string[ClueCount];
            d.collected = new bool[ClueCount];
            d.revealed = false;
        }
    }

    private void BindButtonEvents()
    {
        for (int i = 0; i < demons.Count; i++)
        {
            int idx = i;
            // 恶魔切换按钮
            if (demons[i].selectButton != null)
            {
                demons[i].selectButton.onClick.RemoveAllListeners();
                demons[i].selectButton.onClick.AddListener(() => SelectDemon(idx));
            }

            // 揭示真名按钮
            if (demons[i].revealButton != null)
            {
                demons[i].revealButton.onClick.RemoveAllListeners();
                demons[i].revealButton.onClick.AddListener(() => RevealName(idx));
            }
        }
    }

    private void Update()
    {
        // 检测 Tab 键
        if (Input.GetKeyDown(toggleKey))
            TogglePanel();

        // ESC 关闭面板
        if (IsPanelOpen && Input.GetKeyDown(KeyCode.Escape))
            TogglePanel();
    }

    public void CollectClue(int demonIndex, int clueIndex, string clueText)
    {
        if (demonIndex < 0 || demonIndex >= demons.Count) return;
        if (clueIndex < 0 || clueIndex >= ClueCount) return;

        var entry = demons[demonIndex];
        entry.collected[clueIndex] = true;
        entry.clues[clueIndex] = clueText;

        // 如果当前正在查看这个恶魔，刷新显示
        if (demonIndex == currentIndex)
        {
            RefreshClueArea(entry);
            RefreshRevealButton(entry);
        }
    }

    public void RevealName(int demonIndex)
    {
        if (demonIndex < 0 || demonIndex >= demons.Count) return;
        var entry = demons[demonIndex];
        entry.revealed = true;
        RefreshNameArea(entry);
        RefreshRevealButton(entry);
    }

    private void TogglePanel()
    {
        if (panelRoot == null) return;

        IsPanelOpen = !panelRoot.activeSelf;
        panelRoot.SetActive(IsPanelOpen);

        // 处理鼠标状态
        Cursor.visible = IsPanelOpen;
        Cursor.lockState = IsPanelOpen ? CursorLockMode.None : CursorLockMode.Locked;

        if (IsPanelOpen)
        {
            // 面板打开时执行的逻辑
            HideAllInteractionHints();
            RefreshAllDemonUI();
            UpdateDemonUIVisibility();
        }
    }

    private void SelectDemon(int index)
    {
        if (index < 0 || index >= demons.Count) return;
        currentIndex = index;

        RefreshAllDemonUI();
        UpdateDemonUIVisibility();
    }

    private void RefreshAllDemonUI()
    {
        for (int i = 0; i < demons.Count; i++)
        {
            bool selected = (i == currentIndex);
            ApplyButtonHighlight(demons[i], selected);
            RefreshNameArea(demons[i]);

            if (selected)
            {
                RefreshClueArea(demons[i]);
                RefreshRevealButton(demons[i]);
            }
        }
    }

    private void ApplyButtonHighlight(DemonEntry entry, bool selected)
    {
        if (entry.selectButton != null)
        {
            var colors = entry.selectButton.colors;
            colors.normalColor = selected ? selectedButtonColor : normalButtonColor;
            colors.highlightedColor = colors.normalColor;
            colors.selectedColor = colors.normalColor; // 额外同步 selected 状态
            entry.selectButton.colors = colors;
        }

        if (entry.buttonLabel != null)
            entry.buttonLabel.color = selected ? selectedTextColor : normalTextColor;
    }

    private void RefreshClueArea(DemonEntry entry)
    {
        if (entry.clueSlots == null) return;
        for (int i = 0; i < entry.clueSlots.Length; i++)
        {
            if (entry.clueSlots[i] == null) continue;
            bool hasClue = entry.collected[i];
            entry.clueSlots[i].text = hasClue ? entry.clues[i] : "？？？";
        }
    }

    private void RefreshNameArea(DemonEntry entry)
    {
        if (entry.buttonLabel == null) return;
        entry.buttonLabel.text = entry.revealed ? entry.displayName : "？？？";
    }

    private void RefreshRevealButton(DemonEntry entry)
    {
        if (entry.revealButton == null) return;

        bool canReveal = AllCollected(entry) && !entry.revealed;
        // 只有当前选中的恶魔才处理揭示按钮的逻辑
        bool shouldShow = (demons.IndexOf(entry) == currentIndex) && canReveal;

        if (shouldShow)
        {
            entry.revealButton.gameObject.SetActive(true);
            StartRevealButtonAnimation(entry.revealButton);
        }
        else
        {
            entry.revealButton.gameObject.SetActive(false);
            // 如果是当前正在脉冲的按钮被隐藏了，停止动画
            StopRevealButtonAnimation();
        }
    }

    private void StartRevealButtonAnimation(Button btn)
    {
        StopRevealButtonAnimation();
        var rt = btn.GetComponent<RectTransform>();
        if (rt != null)
        {
            pulseCoroutine = StartCoroutine(RevealButtonAnimation(rt));
        }
    }

    private void StopRevealButtonAnimation()
    {
        if (pulseCoroutine != null)
        {
            StopCoroutine(pulseCoroutine);
            pulseCoroutine = null;
        }
    }

    private IEnumerator RevealButtonAnimation(RectTransform rt)
    {
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * 4f;
            rt.localScale = Vector3.one * EaseOutBack(Mathf.Clamp01(t));
            yield return null;
        }

        while (true)
        {
            float scale = 1f + (pulseScale - 1f) * (Mathf.Sin(Time.time * pulseSpeed * Mathf.PI) * 0.5f + 0.5f);
            rt.localScale = Vector3.one * scale;
            yield return null;
        }
    }

    private float EaseOutBack(float t)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        return 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);
    }

    private bool AllCollected(DemonEntry entry)
    {
        foreach (bool b in entry.collected) if (!b) return false;
        return true;
    }

    private void UpdateDemonUIVisibility()
    {
        for (int i = 0; i < demons.Count; i++)
        {
            bool active = (i == currentIndex);

            // 显隐该恶魔的线索槽
            foreach (var slot in demons[i].clueSlots)
            {
                if (slot != null) slot.gameObject.SetActive(active);
            }

            // 显隐揭示按钮（已经在 RefreshRevealButton 处理过部分逻辑，这里做二次保险）
            if (!active && demons[i].revealButton != null)
            {
                demons[i].revealButton.gameObject.SetActive(false);
            }
        }
    }

    private void HideAllInteractionHints()
    {
        var interactables = FindObjectsByType<InteractableBase>(FindObjectsSortMode.None);
        foreach (var obj in interactables)
        {
            obj.ForceCleanupHintUI();
        }
    }
}