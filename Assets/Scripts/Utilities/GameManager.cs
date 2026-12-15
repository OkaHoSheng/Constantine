using UnityEngine;

public class GameManager:Singleton<GameManager>
{
    [Header("カメラ設定")]
    [Tooltip("スタート画面で使用するカメラ (Camera 1)")]
    public Camera startCamera;
    [Tooltip("ゲーム中に使用するカメラ (Game Camera)")]
    public Camera gameCamera;

    [Header("UI設定")]
    [Tooltip("スタート画面に表示されるUIのルートオブジェクト（例：CanvasまたはPanel）")]
    public GameObject startUI;

    [Header("プレイヤー設定")]
    [Tooltip("シーン内のプレイヤーオブジェクト。入力制御に使用されます。")]
    public GameObject playerObject;

    // プレイヤー制御スクリプトの参照を格納します。
    // 🚨 注意：以下の型と名前が、あなたのプレイヤー制御スクリプトと一致しているか確認してください！
    private MonoBehaviour playerMovementScript;
    private bool gameStarted = false;

    void Start()
    {
        // プレイヤーの移動制御スクリプトを取得しようとします (ThirdPersonController)
        // 注意：プレイヤーオブジェクトに "ThirdPersonController" という名前のスクリプトがアタッチされているか確認してください。
        playerMovementScript = playerObject.GetComponent("ThirdPersonController") as MonoBehaviour;

        if (playerMovementScript == null)
        {
            Debug.LogError("プレイヤー制御スクリプト 'ThirdPersonController' が見つかりませんでした。スクリプト名と型を確認してください。");
        }


        // 初期状態を設定：ゲームカメラとプレイヤー制御を無効化
        if (gameCamera != null) gameCamera.enabled = false;
        if (startCamera != null) startCamera.enabled = true;

        // プレイヤー制御を無効化
        SetPlayerControl(false);

        Debug.Log("ゲームはスタート画面の状態です。任意のキーを押してゲームを開始するのを待っています。");
    }

    void Update()
    {
        // 任意のキーが押されてゲームを開始するかチェック
        if (!gameStarted && Input.anyKeyDown)
        {
            StartGame();
        }
    }

    /// <summary>
    /// ゲームを開始します：カメラを切り替え、UIを非表示にし、プレイヤー制御を再開します。
    /// </summary>
    private void StartGame()
    {
        gameStarted = true;

        // カメラを切り替え
        if (startCamera != null) startCamera.enabled = false;
        if (gameCamera != null) gameCamera.enabled = true;

        // スタート画面のUIを非表示にします
        if (startUI != null)
        {
            startUI.SetActive(false);
        }

        // プレイヤー制御を再開
        SetPlayerControl(true);

        Debug.Log("任意のキーが押され、ゲームが開始されました。制御が再開されました。");

        // Destroy(gameObject); // このスクリプトまたはオブジェクトが不要な場合は破棄 
    }

    /// <summary>
    /// プレイヤーの移動スクリプトの有効化/無効化を制御します。
    /// </summary>
    /// <param name="enable">制御を有効にするかどうか。</param>
    public void SetPlayerControl(bool enable)
    {
        if (playerMovementScript != null)
        {
            // スクリプト全体を有効/無効にすることでプレイヤー入力を制御
            playerMovementScript.enabled = enable;
        }
        else if (playerObject != null)
        {
            // 代替案：制御スクリプトが見つからなかった場合、警告を発行
            Debug.LogWarning("プレイヤー制御スクリプト (ThirdPersonController) が見つかりませんでした。正確に入力を無効にできません。");
        }
    }
}