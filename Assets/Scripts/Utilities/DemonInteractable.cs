using UnityEngine;

public class DemonInteractable : InteractableBase
{
    [Header("名前入力UI")]
    [Tooltip("名前入力UIのプレハブ")]
    [SerializeField] private GameObject nameInputUIPrefab;

    [Header("悪魔の設定")]
    [Tooltip("悪魔の真名")]
    [SerializeField] private string demonTrueName = "Demon";
    [Tooltip("大文字・小文字を区別するか")]
    [SerializeField] private bool caseSensitive = false;

    [Header("ペナルティ設定")]
    [Tooltip("誤った名前を入力した際のSan値減少量 (0~1)。例：0.2 = 20%減少")]
    [Range(0f, 1f)]
    [SerializeField] private float wrongNameSanityPenalty = 0.2f;

    [Header("アニメーション")]
    [Tooltip("悪魔のアニメーション")]
    [SerializeField] private Animator demonAnimator;
    [Tooltip("死亡アニメーションのステート名")]
    [SerializeField] private string deathStateName = "Death";

    [Header("サウンド")]
    [SerializeField] private AudioClip deathSfx;
    [SerializeField] private AudioSource AudioSource;

    private GameObject nameInputUIInstance = null;
    private float previousTimeScale = 1f;

    // 死亡状態をSanManagerから参照するためのプロパティ
    private bool isDead = false;
    public bool IsDead => isDead;

    //SanManagerをキャッシュ
    private SanManager sanManagerCache;

    protected override void Start()
    {
        base.Start();
        //SanManagerのインスタンスを取得
        sanManagerCache = FindFirstObjectByType<SanManager>();
    }

    protected override void Update()
    {
        base.Update();
    }

    protected override void OnDestroy()
    {
        //インタラクション中に破棄された場合、ゲームの状態を強制復帰
        if (isInteracting)
        {
            Time.timeScale = previousTimeScale;
            isInteracting = false;
            if (sanManagerCache != null) sanManagerCache.ResumeSanityDrain();
        }

        //UIインスタンスのクリーンアップ
        if (nameInputUIInstance != null)
        {
            Destroy(nameInputUIInstance);
        }

        base.OnDestroy();
    }

    protected override void OnInteract()
    {
        if (isDead)
        {
            Debug.Log($"[{gameObject.name}] 悪魔はすでに消滅しています");
            return;
        }

        if (nameInputUIPrefab == null || mainCanvas == null)
        {
            Debug.LogWarning($"[{gameObject.name}] 名前入力UIを表示できません：PrefabまたはCanvasが不足しています");
            return;
        }

        //TimeScaleを記録し、ゲームを一時停止
        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;

        //入力中にプレイヤーが死亡するのを防ぐため、San値の自然減少を一時停止
        if (sanManagerCache != null)
        {
            sanManagerCache.PauseSanityDrain();
        }

        //UIを生成し、インタラクション状態を更新
        nameInputUIInstance = Instantiate(nameInputUIPrefab, mainCanvas.transform);
        isInteracting = true;

        //UI上のNameInputHelperコンポーネントを取得し、参照を設定
        MonoBehaviour nameInputHelper = nameInputUIInstance.GetComponent("NameInputHelper") as MonoBehaviour;
        if (nameInputHelper != null)
        {
            nameInputHelper.SendMessage("SetDemonInteractable", this, SendMessageOptions.DontRequireReceiver);
        }
        else
        {
            Debug.LogWarning($"[{gameObject.name}] 名前入力UIに NameInputHelper コンポーネントが見つかりません");
        }

        SetObjectLayerRecursive(originalLayerIndex);
        CleanupHintUI();
    }

    protected override void OnInteractEnd()
    {
        Time.timeScale = previousTimeScale;

        if (nameInputUIInstance != null)
        {
            Destroy(nameInputUIInstance);
            nameInputUIInstance = null;
        }

        //San値の自然減少を再開
        if (sanManagerCache != null)
        {
            sanManagerCache.ResumeSanityDrain();
        }

        base.OnInteractEnd();
    }

    //プレイヤーが入力した名前を検証する（UIから呼び出し）
    ///<param name="inputName">入力された文字列</param>
    public void ValidateName(string inputName)
    {
        if (isDead) return;

        inputName = inputName.Trim();

        if (string.IsNullOrEmpty(inputName))
        {
            Debug.Log($"[{gameObject.name}] 名前が空欄です");
            return;
        }

        bool isCorrect = caseSensitive
            ? inputName == demonTrueName
            : inputName.Equals(demonTrueName, System.StringComparison.OrdinalIgnoreCase);

        if (isCorrect)
        {
            OnCorrectName(inputName);
        }
        else
        {
            OnWrongName(inputName);
        }
    }

    private void OnCorrectName(string inputName)
    {
        Debug.Log($"[{gameObject.name}] 正解！悪魔を撃退しました！");
        OnInteractEnd();
        DemonDeath();
    }

    private void OnWrongName(string inputName)
    {
        Debug.Log($"[{gameObject.name}] 不正解：'{inputName}'");

        //San値にペナルティを適用
        if (sanManagerCache != null)
        {
            sanManagerCache.DecreaseSan(wrongNameSanityPenalty);
            Debug.Log($"入力ミス！San値が {wrongNameSanityPenalty * 100}%減少しました");
        }

        // UIのルートがロックされている可能性があるため、最初の子要素を揺らす
        if (nameInputUIInstance != null && nameInputUIInstance.transform.childCount > 0)
        {
            RectTransform targetPanel = nameInputUIInstance.transform.GetChild(0).GetComponent<RectTransform>();
            StartCoroutine(ShakeUIPanel(targetPanel, 0.3f, 25f));
        }
        else
        {
            OnInteractEnd();
        }

        //OnInteractEnd();
    }

    private void DemonDeath()
    {
        if (isDead) return;

        isDead = true;
        isInteracting = false;

        Debug.Log($"[{gameObject.name}] 悪魔消滅！");

        //グローバルな撃破カウントを加算
        if (EndLoadManager.Instance != null)
        {
            EndLoadManager.Instance.AddKillCount();
        }

        if (deathSfx != null)
        {
            if (AudioSource == null) AudioSource = GetComponent<AudioSource>();
            if (AudioSource != null)
                AudioSource.PlayOneShot(deathSfx);
            else
                //AudioSourceがない場合は指定位置で再生
                AudioSource.PlayClipAtPoint(deathSfx, transform.position);
        }

        if (demonAnimator != null && !string.IsNullOrEmpty(deathStateName))
        {
            //指定されたステートを再生
            demonAnimator.Play(deathStateName);

        }

        //アニメーションの完了を待つため、2秒後にオブジェクトを破棄
        Destroy(gameObject, 2f);
    }

    private System.Collections.IEnumerator ShakeUIPanel(RectTransform target, float duration, float magnitude)
    {
        if (target == null) { OnInteractEnd(); yield break; }

        Vector3 originalPos = target.localPosition;
        float elapsed = 0.0f;

        while (elapsed < duration)
        {
            //ランダムな位置を計算し、Time.unscaledDeltaTimeでポーズ中も動作させる
            target.localPosition = originalPos + (Vector3)(Random.insideUnitCircle * magnitude);
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        target.localPosition = originalPos;
        OnInteractEnd();
    }

}