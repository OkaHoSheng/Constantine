using UnityEngine;

public class InspectableObject : InteractableBase
{
    private const string INFO_PANEL_PATH = "UI/ObjectInfo";

    [Header("基本情報")]
    [Tooltip("アイテムの名前")]
    public string objectName = "アイテム";
    [TextArea(3, 10)]
    [Tooltip("アイテムを調べた際に表示されるデフォルト文")]
    public string objectDescription = "これは調べることができるオブジェクトです。";

    [Header("San値回復設定")]
    [Tooltip("チェックを入れると、このアイテムを調べた際にSan値が回復します")]
    public bool isSanityHealer = false;
    [Tooltip("回復するSan値の量 (0~1)。例：0.2 = 20%回復")]
    [Range(0f, 1f)]
    public float sanityHealAmount = 0.2f;

    [Header("回復制限 (消耗品とクールタイム)")]
    [Tooltip("一度きりの使い捨てアイテムにする場合はチェックを入れます")]
    public bool isOneTimeUse = false;
    [Tooltip("使い捨ての場合、使用後に表示される新しい説明文（空欄なら変更なし）")]
    [TextArea(3, 10)]
    public string usedDescriptionOverride;
    [Tooltip("再使用可能になるまでの待ち時間(秒)。0は即時再使用可能")]
    public float healCooldown = 0f;

    [Header("手がかり設定")]
    [Tooltip("このアイテムがストーリーの手がかりになる場合はチェックを入れます")]
    public bool isClue = false;
    [Range(0, 2)] public int clueDemonIndex = 0;
    [Range(0, 2)] public int clueIndex = 0;
    [TextArea(3, 10)]
    [Tooltip("手がかりとして記録する専用のテキスト（空欄ならobjectDescriptionを使用）")]
    public string clueOverrideContent;

    //内部キャッシュ用変数
    private GameObject infoPanelPrefab;
    private GameObject infoPanelInstance;
    private Panel_hint panelHintCache;
    private SanManager sanManagerCache;
    private bool hasHealedOnce = false;
    private float lastHealTime = -999f;

    protected override void Start()
    {
        base.Start();
        //UIプレハブをResourcesフォルダからロード
        infoPanelPrefab = Resources.Load<GameObject>(INFO_PANEL_PATH);
        //SanManagerをキャッシュ
        sanManagerCache = FindFirstObjectByType<SanManager>();
    }

    protected override void OnInteract()
    {
        //表示する説明文の決定（使い捨てアイテムの判定）
        string descriptionToShow = objectDescription;
        if (isOneTimeUse && hasHealedOnce && !string.IsNullOrEmpty(usedDescriptionOverride))
        {
            descriptionToShow = usedDescriptionOverride;
        }

        //UIの生成と表示処理
        if (infoPanelPrefab != null && mainCanvas != null)
        {
            isInteracting = true;

            //インタラクションヒントを即座に非表示にする
            CleanupHintUI();
            SetObjectLayerRecursive(originalLayerIndex);

            //パネルを生成してテキストをセット
            infoPanelInstance = Instantiate(infoPanelPrefab, mainCanvas.transform);
            var helper = infoPanelInstance.GetComponent<InfoDisplayHelper>();
            if (helper != null)
            {
                helper.SetTitle(objectName);
                helper.SetMessage(descriptionToShow);
            }
        }

        //San値回復ロジックの実行
        if (isSanityHealer)
        {
            TryHealSanity();
        }

        //手がかりの記録処理
        if (isClue) ReportClue();
    }

    //San値の回復を試みる
    private void TryHealSanity()
    {
        //一度きりの使用制限チェック
        if (isOneTimeUse && hasHealedOnce) return;

        //クールタイムのチェック
        if (healCooldown > 0 && Time.time < lastHealTime + healCooldown)
        {
            float remaining = (lastHealTime + healCooldown) - Time.time;
            Debug.Log($"[{objectName}] 回復クールタイム中。残り {remaining:F1} 秒");
            return;
        }

        //回復の実行
        if (sanManagerCache == null) sanManagerCache = FindFirstObjectByType<SanManager>();

        if (sanManagerCache != null)
        {
            sanManagerCache.RestoreSan(sanityHealAmount);
            hasHealedOnce = true;
            lastHealTime = Time.time;
            Debug.Log($"[{objectName}] San値が回復しました！");
        }
    }

    protected override void OnInteractEnd()
    {
        //UIパネルの破棄      
        if (infoPanelInstance != null)
        {
            Destroy(infoPanelInstance);
            infoPanelInstance = null;
        }
        //基底クラスの終了処理を呼び出し
        base.OnInteractEnd();
    }

    //手がかりを記録パネルへ送信する
    private void ReportClue()
    {
        if (panelHintCache == null)
            panelHintCache = FindFirstObjectByType<Panel_hint>();

        if (panelHintCache != null)
        {
            string finalClue = string.IsNullOrEmpty(clueOverrideContent) ? objectDescription : clueOverrideContent;
            panelHintCache.CollectClue(clueDemonIndex, clueIndex, finalClue);
        }
    }
}