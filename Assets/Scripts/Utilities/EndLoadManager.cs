using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.UI;
using TMPro;

public class EndLoadManager : MonoBehaviour
{

    public static EndLoadManager Instance { get; private set; }

    public int _targetCount;
    public int _currentCount;

    [Header("勝利演出時間設定")]
    [Tooltip("白画面と文字が浮き上がるアニメ時間 (秒)")]
    public float fadeDuration = 2.0f;
    [Tooltip("アニメーション終了後、白画面で静止する時間 (秒)")]
    public float stayDuration = 1.5f;


    [Header("Debug用")]
    [Tooltip("デバッグ用チート機能の有効化")]
    public bool enableCheatKey = true;
    [Tooltip("デフォルトのPキーで即勝利")]
    public KeyCode cheatKey = KeyCode.P;

    [Header("演出用フォント")]
    public TMP_FontAsset victoryFont;
    [Header("演出テキスト設定")]
    [TextArea(3, 5)]
    [Tooltip("表示する勝利メッセージ")]
    [SerializeField] private string victoryMessage = "悪　霊　退　散\nMISSION CLEAR";

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        if (enableCheatKey && Input.GetKeyDown(cheatKey))
        {
            Debug.Log("デバッグ機能：強制勝利！");
            ForceWin();
        }
    }

    public void ForceWin()
    {
        //重複実行を避けるため、実行中の全コルーチン停止
        StopAllCoroutines();
        StartCoroutine(FinishGame());
    }

    public void AddKillCount()
    {
        _currentCount++;
        if (_currentCount == _targetCount)
        {
            StartCoroutine(FinishGame());
        }
    }

    private IEnumerator FinishGame()
    {

        Debug.Log("クリア！シーン遷移中...");

        //San値の減少を直ちにロック
        SanManager san = FindFirstObjectByType<SanManager>();
        if (san != null)
        {
            san.LockSanity();
        }

        //金色の文字色を設定
        Color victoryTextColor = new Color(0.72f, 0.56f, 0.2f, 0);

        //UIの動的生成
        GameObject canvasObj = new GameObject("VictoryCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;

        //ホワイトアウト用の背景
        GameObject imgObj = new GameObject("VictoryFadeImage");
        imgObj.transform.SetParent(canvasObj.transform, false);
        Image fadeImage = imgObj.AddComponent<Image>();
        fadeImage.color = new Color(1, 1, 1, 0);

        RectTransform imgRect = fadeImage.rectTransform;
        imgRect.anchorMin = Vector2.zero;
        imgRect.anchorMax = Vector2.one;
        imgRect.sizeDelta = Vector2.zero;

        //テキスト部分
        GameObject textObj = new GameObject("VictoryText");
        textObj.transform.SetParent(canvasObj.transform, false);
        TextMeshProUGUI vicText = textObj.AddComponent<TextMeshProUGUI>();

        if (victoryFont != null)
        {
            vicText.font = victoryFont;
        }
        else
        {
            Debug.LogError("Victory Fontが割り当てられていません！フォントを設定してください");
        }

        vicText.text = victoryMessage;
        vicText.fontSize = 80;
        vicText.alignment = TextAlignmentOptions.Center;
        //非推奨の警告を修正
        vicText.textWrappingMode = TextWrappingModes.NoWrap;
        vicText.color = victoryTextColor;

        RectTransform textRect = vicText.rectTransform;
        textRect.sizeDelta = new Vector2(1000, 300);

        //フェード演出
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / fadeDuration;

            //画面のホワイトアウト(背景をわずかに透かし、奥行きを出す)
            fadeImage.color = new Color(1, 1, 1, progress * 0.95f);
            //文字のフェードイン
            vicText.color = new Color(victoryTextColor.r, victoryTextColor.g, victoryTextColor.b, progress);

            //文字が浮かび上がるエフェクト
            textObj.transform.localPosition = new Vector3(0, -30 + (progress * 30), 0);
            textObj.transform.localScale = Vector3.one * (0.9f + (progress * 0.1f));

            yield return null;
        }

        //最終的な値を強制適用
        fadeImage.color = new Color(1, 1, 1, 0.95f);
        vicText.color = new Color(victoryTextColor.r, victoryTextColor.g, victoryTextColor.b, 1f);

        //静止展示
        Debug.Log("勝利演出中...");
        yield return new WaitForSeconds(stayDuration);

        //シーン遷移
        Debug.Log("演出終了");
        SceneManager.LoadScene("EndScene");

    }

}
