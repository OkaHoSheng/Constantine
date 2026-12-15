using UnityEngine;
using System.Collections;
using System.Linq;

[RequireComponent(typeof(AudioSource))]

public class DoorController : MonoBehaviour
{
    // UI Prefabをロードするためのプライベート変数
    private GameObject _hintUIPrefab;

    // インスタンス化されたUIを格納するためのプライベート変数
    private GameObject _hintUIInstance = null;

    [Header("回転設定")]
    [Tooltip("ドアの回転角度（絶対値）。")]
    public float openAngleMagnitude = 90f;
    [Tooltip("ドアの回転にかかる時間（秒）。")]
    public float rotationDuration = 0.5f;

    [Header("プレイヤー設定")]
    [Tooltip("ドアをトリガーするオブジェクトのタグ。通常は 'Player' です。")]
    public string playerTag = "Player";
    [Tooltip("ドアを開けるためのキー。")]
    public KeyCode openKey = KeyCode.E;

    [Header("UI設定")]
    [Tooltip("提示UI的本地偏移位置。")]
    public Vector3 hintUIOffset = new Vector3(-1f, 1.5f, 0.3f);



    // --- プライベート変数 ---
    private Quaternion initialLocalRotation;
    private bool isRotating = false;
    private bool playerInRange = false;
    private Collider playerCollider = null;

    [Header("音效設定")]
    public AudioClip openDoorClip;     // 開門音效
    public AudioClip closeDoorClip;    // 關門音效
    public AudioSource audioSource;    // AudioSource（自動取得可）

    /// <summary>
    /// エディターでコンポーネントが構成されるときに呼び出されます：2つ目のBoxColliderをTriggerとして自動作成・設定します。
    /// </summary>
    void Reset()
    {
        BoxCollider[] colliders = GetComponents<BoxCollider>();
        bool hasTrigger = colliders.Any(c => c.isTrigger == true);

        if (!hasTrigger)
        {
            BoxCollider triggerCollider = gameObject.AddComponent<BoxCollider>();
            triggerCollider.isTrigger = true;

            // Triggerのデフォルトサイズを設定（ドアのサイズに合わせて調整可能）
            triggerCollider.size = new Vector3(2.5f, 2.5f, 1.5f);

            Debug.Log("BoxColliderをTriggerとして自動追加・設定しました。InspectorでCenterとSizeを調整してください。");
            if (colliders.Length >= 1 && colliders[0] != triggerCollider)
            {
                Debug.Log("既存のCollider (Is Trigger = false) が物理的なブロックに使用されていることを確認してください。");
            }
        }
    }


    void Start()
    {
        // 初始化门的原始旋转
        initialLocalRotation = transform.localRotation;

        // 检查 Trigger Collider
        if (!GetComponents<BoxCollider>().Any(c => c.isTrigger))
        {
            Debug.LogError("オブジェクトに 'Is Trigger' に設定されたBoxColliderが見つかりません。ドアのインタラクション機能は動作しません！");
        }

        // 自动获取 AudioSource 组件
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            Debug.LogError("AudioSource が見つかりません。開門・閉門音効が再生されません。");

        // 加载 UI Prefab
       // _hintUIPrefab = Resources.Load<GameObject>("UI/HintUI_Normal");

        if (_hintUIPrefab == null)
            Debug.LogError("UI Prefab 'UI/HintUI_Normal' をロードできませんでした。パスを確認してください。");
    }


    /// <summary>
    /// キー入力とドアの状態を継続的にチェックします。
    /// </summary>
    void Update()
    {
        // 1. 条件チェック：プレイヤーが範囲内、ドアが回転中でない、指定されたキーが押されている、プレイヤーColliderが存在する
        if (playerInRange && !isRotating && Input.GetKeyDown(openKey) && playerCollider != null)
        {
            if (Quaternion.Angle(transform.localRotation, initialLocalRotation) < 1f)
            {
                AttemptToOpenDoor(playerCollider);
            }
        }
    }


    /// <summary>
    /// オブジェクトがトリガーに入ったときに呼び出されます（2つのUIヒントをインスタンス化）。
    /// </summary>
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            playerInRange = true;
            playerCollider = other;

            // 残っている可能性のある古いインスタンスを破棄
            if (_hintUIInstance != null)
            {
                Destroy(_hintUIInstance);
                _hintUIInstance = null;
            }

            // UIをインスタンス化
            if (_hintUIPrefab != null)
            {
                _hintUIInstance = Instantiate(_hintUIPrefab, this.transform);
                _hintUIInstance.transform.localPosition = hintUIOffset;
                _hintUIInstance.SetActive(true);
            }
        }
    }

    /// <summary>
    /// オブジェクトがトリガーを退出したときに呼び出されます（2つのUIを破棄）。
    /// </summary>
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            playerInRange = false;
            playerCollider = null;

            // UIインスタンスを破棄
            if (_hintUIInstance != null)
            {
                Destroy(_hintUIInstance);
                _hintUIInstance = null;
            }

            // 自動でドアを閉めるロジック
            if (!isRotating)
            {
                float angleDifference = Quaternion.Angle(transform.localRotation, initialLocalRotation);

                if (angleDifference > 1f)
                {
                    StartCoroutine(RotateDoorSmoothly(initialLocalRotation));
                }
            }
        }
    }

    /// <summary>
    /// クリーンアップ：DoorControllerが破棄されるときに、作成されたUIインスタンスを破棄します。
    /// </summary>
    void OnDestroy()
    {
        if (_hintUIInstance != null)
        {
            Destroy(_hintUIInstance);
            _hintUIInstance = null;
        }
    }

    //---------------------------------------------------------

    /// <summary>
    /// ドアを開けるコアロジック：方向を計算して回転を開始します。
    /// </summary>
    private void AttemptToOpenDoor(Collider player)
    {
        // 玩家朝向与门的方向进行点积判断
        Vector3 doorForward = transform.forward;
        Vector3 playerForward = player.transform.forward;
        
        // 计算玩家朝向与门朝向的点积
        float dotProduct = Vector3.Dot(doorForward, playerForward);

        // 根据玩家面朝方向决定开门方向（往玩家看的方向里面开）
        float finalRotationAngle = (dotProduct > 0) ? openAngleMagnitude : -openAngleMagnitude;

        if (Mathf.Abs(finalRotationAngle) >= 179f)
        {
            Debug.LogWarning("ドアの回転角度が180度以上のため、回転をブロックしました。");
            return;
        }

        // ⭐ 開門音效 ⭐
        if (audioSource != null && openDoorClip != null)
        {
            audioSource.PlayOneShot(openDoorClip);
        }

        Quaternion dynamicOpenRotation = initialLocalRotation * Quaternion.Euler(0, finalRotationAngle, 0);

        StartCoroutine(RotateDoorSmoothly(dynamicOpenRotation));

    }

    /// <summary>
    /// ローカル回転を使用したドアの滑らかな回転コルーチン。
    /// </summary>
    private IEnumerator RotateDoorSmoothly(Quaternion targetLocalRotation)
    {
        isRotating = true;
        float timeElapsed = 0f;
        Quaternion startLocalRotation = transform.localRotation;

        while (timeElapsed < rotationDuration)
        {
            float t = timeElapsed / rotationDuration;
            t = t * t * (3f - 2f * t);

            transform.localRotation = Quaternion.Slerp(startLocalRotation, targetLocalRotation, t);

            timeElapsed += Time.deltaTime;
            yield return null;
        }

        transform.localRotation = targetLocalRotation;
        isRotating = false;

        // ⭐ 判定是否為關門，播放關門音效 ⭐
        if (Quaternion.Angle(targetLocalRotation, initialLocalRotation) < 0.1f)
        {
            if (audioSource != null && closeDoorClip != null)
                audioSource.PlayOneShot(closeDoorClip);
        }
    }
}