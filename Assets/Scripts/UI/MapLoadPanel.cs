using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System; // System.Action を使用するために必要

public class MaoLoadPanel : MonoBehaviour
{
    [Header("地図選択ボタン")]
    public Button Map1;
    public Button Map2;
    public Button Map3;

    [Header("地図選択パネル")]
    public GameObject panel;

    [Header("固定常駐シーン名")]
    public string persistentSceneName = "PersistentScene";

    // 状態変数 (ステータス変数)
    private bool isShow = false;        // パネル表示状態
    private string currentMap = "";      // 現在実際にロードされているマップ
    private bool isLoading = false;      // 多重クリック防止ロック：マップ切り替え中かどうか
    private bool isFirstMapLoaded = false; // 最初のマップロードが完了したか

    private void Awake()
    {
        // 常駐シーン以外のシーンが既に存在するかチェックし、存在すれば最初のロードは完了と見なす
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            if (SceneManager.GetSceneAt(i).name != persistentSceneName)
            {
                isFirstMapLoaded = true;
                // 注意: currentMap は最初のアンロード後に正確に設定されるため、ここでは初期化しない
                break;
            }
        }
    }

    private void OnEnable()
    {
        Map1.onClick.RemoveAllListeners();
        Map2.onClick.RemoveAllListeners();
        Map3.onClick.RemoveAllListeners();

        Map1.onClick.AddListener(() => LoadMap("Map1"));
        Map2.onClick.AddListener(() => LoadMap("Map2"));
        Map3.onClick.AddListener(() => LoadMap("Map3"));
    }

    private void OnDisable()
    {
        // リスナーを削除
        Map1.onClick.RemoveAllListeners();
        Map2.onClick.RemoveAllListeners();
        Map3.onClick.RemoveAllListeners();
    }

    private void Update()
    {
        // ロード中の場合は、パネルの開閉を禁止する
        if (isLoading) return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (isShow)
                ResumeGame();
            else
                PauseGame();
        }
    }

    #region パネル制御 (パネルせいぎょ)
    public void PauseGame()
    {
        panel.SetActive(true);
        Time.timeScale = 0f;
        isShow = true;
        // マウスを解放
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void ResumeGame()
    {
        panel.SetActive(false);
        Time.timeScale = 1f;
        isShow = false;
        // マウスをロック
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
    #endregion

    #region 地図ロードロジック (ちずロードロジック)
    private void LoadMap(string mapName)
    {
        // 状態チェック
        if (isLoading) return;
        if (mapName == currentMap)
        {
            Debug.Log($"Map '{mapName}' は既に実行中です。ゲームに戻ります。");
            ResumeGame();
            return;
        }

        // ロードプロセス開始、ロックを設定し、時間を再開
        isLoading = true;
        Time.timeScale = 1f;

        // アンロード完了後に実行されるアクションを定義（LoadNewMapをラップ）
        System.Action postUnloadAction = () =>
        {
            LoadNewMap(mapName);
            if (!isFirstMapLoaded)
            {
                isFirstMapLoaded = true;
            }
        };

        // 1. 【最初のロード時の特殊処理】強制アンロード
        if (!isFirstMapLoaded)
        {
            // 起動時に存在した不可卸載のマップを無視してクリーンアップを試行
            UnloadAllNonPersistentScenes(mapName, postUnloadAction);
            return; // コールバックを待つ
        }

        // 2. 【通常時の処理】旧マップのアンロード
        if (!string.IsNullOrEmpty(currentMap))
        {
            Scene sceneToUnload = SceneManager.GetSceneByName(currentMap);

            // シーンが有効、ロード済み、かつ常駐シーンではないことを確認
            if (sceneToUnload.IsValid() && sceneToUnload.isLoaded && currentMap != persistentSceneName)
            {
                Debug.Log($"[System] 旧マップのアンロードを開始します: {currentMap}");
                AsyncOperation unloadOp = SceneManager.UnloadSceneAsync(currentMap);

                if (unloadOp != null)
                {
                    unloadOp.completed += (op) => postUnloadAction(); // コールバックを使用
                    return; // コールバックを待つ
                }
            }
        }

        // 3. 旧マップがない場合、またはアンロードがスキップされた場合、直接ロードアクションを実行
        postUnloadAction();
    }

    // 常駐シーン以外のすべてをアンロードする強制クリーンアップメソッド
    private void UnloadAllNonPersistentScenes(string newMapName, Action onCompleted)
    {
        int unloadCount = 0;

        // アンロード操作が完了したときに実行されるコールバックを作成
        Action checkComplete = () =>
        {
            unloadCount--;
            if (unloadCount <= 0)
            {
                // 全てのアンロード操作が完了したら、次のステップに進む
                onCompleted?.Invoke();
            }
        };

        bool foundUnloadable = false;

        // 後ろから前へ走査し、インデックス変更の影響を減らす
        for (int i = SceneManager.sceneCount - 1; i >= 0; i--)
        {
            Scene scene = SceneManager.GetSceneAt(i);

            // 常駐シーンまたは次のマップとしてロードするシーンはスキップ
            if (scene.name == persistentSceneName || scene.name == newMapName) continue;

            if (scene.isLoaded)
            {
                Debug.Log($"[System] 強制アンロード: {scene.name}");
                AsyncOperation unloadOp = SceneManager.UnloadSceneAsync(scene);

                if (unloadOp != null)
                {
                    foundUnloadable = true;
                    unloadCount++;
                    unloadOp.completed += (op) => checkComplete?.Invoke();
                }
            }
        }

        // 走査後、もしアンロード操作が一つもなかった場合、即座に次のステップに進む
        if (!foundUnloadable)
        {
            onCompleted?.Invoke();
        }
    }

    private void LoadNewMap(string mapName)
    {
        Debug.Log($"[System] 新マップのロードを開始します: {mapName}");
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(mapName, LoadSceneMode.Additive);

        if (asyncLoad == null)
        {
            Debug.LogError($"[Error] シーン '{mapName}' をロードできません。ビルド設定を確認してください！");
            isLoading = false;
            ResumeGame(); // エラー時はすぐに再開
            return;
        }

        asyncLoad.completed += (op) =>
        {
            Scene loadedScene = SceneManager.GetSceneByName(mapName);
            if (loadedScene.IsValid())
            {
                SceneManager.SetActiveScene(loadedScene);
                Debug.Log($"[System] シーン '{mapName}' がロードされ、アクティブに設定されました。");

                currentMap = mapName;
            }
            else
            {
                Debug.LogError($"[Error] シーンをロードしましたが、見つかりません: {mapName}");
            }

            // ロード完了処理
            isLoading = false;
            ResumeGame();
        };
    }
    #endregion
}