using StarterAssets;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class SanManager : MonoBehaviour
{
    [Header("正気度(San値)基本設定")]
    [Tooltip("ポストプロセスVolume（画面の暗転/ヴィネット制御用）")]
    [SerializeField] private Volume postProcessVolume;
    [Tooltip("現在のSan値 (1=正常, 0=ゲームオーバー)")]
    [SerializeField] private float currentSanValue = 1f;

    [Header("恐怖と回復の設定")]
    [Tooltip("水平検知半径：同じ階層で敵に接近した際の減少範囲")]
    [SerializeField] private float enemyDetectionRadius = 10f;
    [Tooltip("垂直検知高さ：階層差（上下移動）の判定しきい値")]
    [SerializeField] private float heightDetectionThreshold = 3.5f;

    [Tooltip("敵接近時のSan値減少速度")]
    [SerializeField] private float sanDecreaseSpeed = 0.3f;

    [Tooltip("安全な場所でのSan値自然回復速度")]
    [SerializeField] private float sanRestoreSpeed = 0.03f;

    [Header("プレイヤー参照")]
    [Tooltip("距離計算用のプレイヤーTransform")]
    [SerializeField] private Transform playerTransform;

    //ヴィネット効果
    private Vignette vignette;
    private bool isGameOver = false;

    private bool isSanityPaused = false;
    private bool isSanityLocked = false;

    //敵のリストをキャッシュ
    private List<Transform> enemies = new List<Transform>();

    void Start()
    {
        //プレイヤーが未設定の場合、Tagから自動取得
        if (playerTransform == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) playerTransform = playerObj.transform;
            else Debug.LogWarning("PlayerTransformが未設定で、Tag'Player'も見つかりません。距離検知が機能しません");
        }

        //Tag'Enemy'のオブジェクトを全取得
        GameObject[] enemyObjs = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (var obj in enemyObjs)
        {
            enemies.Add(obj.transform);
        }
        // 檢查是否有找到敵人
        if (enemies.Count == 0)
        {
            Debug.LogWarning("シーン内にTag'Enemy'のオブジェクトが見つかりません。San値は減少しません");
        }

        //Vignette（暗角）エフェクトの取得
        if (postProcessVolume != null && postProcessVolume.profile.TryGet(out vignette))
        {
            //開始時は正常
            vignette.intensity.value = 0f; 
            currentSanValue = 1f;
        }
        else
        {
            Debug.LogError("PostProcessVolumeまたはVignette見つかりません。Inspector確認してください");
        }
    }

    void Update()
    {
        //勝利確定またはゲームオーバー時は処理をスキップ
        if (isSanityLocked || isGameOver) return;
        if (vignette == null || playerTransform == null) return;

        //名前入力中などはSan値変化を一時停止
        if (isSanityPaused) return;

        bool isNearEnemy = CheckIfNearEnemy();

        if (isNearEnemy)
        {
            //San値減少
            ChangeSanValue(-sanDecreaseSpeed * Time.deltaTime);
        }
        else
        {
            //San値回復
            ChangeSanValue(sanRestoreSpeed * Time.deltaTime);
        }

        UpdateVignette();
    }

    public void LockSanity()
    {
        isSanityLocked = true;
        Debug.Log("プレイヤーは勝利保護状態です。San値は減少しません");
    }

    //名前入力中などにSan値減少を一時停止
    public void PauseSanityDrain()
    {
        isSanityPaused = true;
    }
    public void ResumeSanityDrain()
    {
        isSanityPaused = false;
    }

    //プレイヤーが敵の検知範囲内にいるかチェック
    private bool CheckIfNearEnemy()
    {
        foreach (var enemy in enemies)
        {
            if (enemy == null) continue;
            if (!enemy.gameObject.activeInHierarchy) continue;

            DemonInteractable demon = enemy.GetComponent<DemonInteractable>();
            if (demon != null && demon.IsDead)
            {
                //敵は既に倒されているため、無視する
                continue;
            }

            //高さチェック
            float heightDiff = Mathf.Abs(playerTransform.position.y - enemy.position.y);

            //階層が異なる場合は無視
            if (heightDiff > heightDetectionThreshold)
            {
                continue;
            }

            //水平距離チェック (X,Z軸)
            float horizontalDistance = Vector2.Distance(
                new Vector2(playerTransform.position.x, playerTransform.position.z),
                new Vector2(enemy.position.x, enemy.position.z)
            );

            if (horizontalDistance <= enemyDetectionRadius)
            {
                //いずれか一体でも範囲内にいれば「接近中」
                return true;
            }
        }

        return false;
    }

    private void UpdateVignette()
    {
        if (isSanityLocked) return;

        //San値が低いほど、ヴィネット強度を上げる
        float vignetteIntensity = 1f - currentSanValue;
        vignette.intensity.value = vignetteIntensity;

        //ゲームオーバー判定
        if (vignetteIntensity >= 1f) // 即 currentSanValue <= 0
        {
            TriggerGameOver();
        }
    }

    //ゲームオーバー判定
    private void TriggerGameOver()
    {
        if (isGameOver || isSanityLocked) return;

        isGameOver = true;
        Debug.Log("Game Over! San値が尽きました...");

        // TODO: 在这里添加GameOver的后续逻辑
        StartCoroutine(GameOverSequence());
    }

    //San値を回復させる
    ///<param name="amount">回復量</param>
    public void RestoreSan(float amount)
    {
        //ChangeSanValue使用（正の値を渡す）
        ChangeSanValue(amount);
    }

    //San値を減少させる
    ///<param name="amount">減少量</param>
    public void DecreaseSan(float amount)
    {
        //ChangeSanValue使用（負の値を渡す）
        ChangeSanValue(-amount);
        //即時減少の場合は画面表示をすぐに更新
        UpdateVignette();
    }

    //数値変更とリミット処理を一括管理
    private void ChangeSanValue(float amount)
    {
        if (isGameOver || isSanityLocked) return;

        currentSanValue += amount;
        currentSanValue = Mathf.Clamp01(currentSanValue);
    }

    private System.Collections.IEnumerator GameOverSequence()
    {
        Debug.Log("San値がゼロに...敗北シーンへ遷移...");

        //プレイヤーの移動停止
        playerTransform.GetComponent<ThirdPersonController>().enabled = false;

        //プレイヤーに絶望感を与えるための待機時間（ヴィネットが最大の状態）
        yield return new WaitForSecondsRealtime(1.5f);

        Time.timeScale = 1f;
        SceneManager.LoadScene("make");
    }

}
