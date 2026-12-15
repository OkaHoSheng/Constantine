using UnityEngine;
using TMPro;

public abstract class InteractableBase : MonoBehaviour
{
    protected const string PLAYER_TAG = "Player";
    protected const string OUTLINE_LAYER_NAME = "Outline";
    private const string HINT_UI_PATH = "UI/HUD";

    //静的参照：一度に1つのオブジェクトのみにフォーカスを当てる
    protected static InteractableBase currentFocus = null;

    [Header("インタラクション設定")]
    [Tooltip("キーボードのインタラクトキー")]
    [SerializeField] protected KeyCode interactKey = KeyCode.E;

    //コントローラーのAボタン(Xbox) / Oボタン(PS)のボタン番号
    protected const KeyCode ControllerButton = KeyCode.JoystickButton0;

    [Header("トリガー設定")]
    [SerializeField] protected Vector3 triggerSize = new Vector3(3f, 3f, 3f);

    protected int originalLayerIndex;
    protected int outlineLayerIndex = -1;
    protected Canvas mainCanvas;
    protected GameObject interactionHintPrefab;
    protected GameObject interactionHintInstance = null;

    protected bool playerInRange = false;
    protected bool isInteracting = false;

    protected virtual void Reset()
    {
        if (GetComponent<Collider>() == null || !GetComponent<Collider>().isTrigger)
        {
            BoxCollider triggerCollider = gameObject.AddComponent<BoxCollider>();
            triggerCollider.isTrigger = true;
            triggerCollider.size = triggerSize;
        }
    }

    protected virtual void Start() => InitializeBase();

    protected virtual void InitializeBase()
    {
        outlineLayerIndex = LayerMask.NameToLayer(OUTLINE_LAYER_NAME);
        originalLayerIndex = gameObject.layer;
        mainCanvas = FindObjectOfType<Canvas>();
        LoadHintUIPrefab();
    }

    protected virtual void Update()
    {
        if (Panel_hint.IsPanelOpen || isInteracting)
        {
            if (currentFocus == this) currentFocus = null;
            UpdateVisuals(false);
            if (isInteracting && Input.GetKeyDown(interactKey) && !IsInputFieldFocused()) HandleInteraction();
            return;
        }

        if (playerInRange)
        {
            // 距离检测逻辑：如果自己比当前的 currentFocus 更近，则抢占焦点
            float myDist = Vector3.Distance(transform.position, Camera.main.transform.position);
            if (currentFocus == null || myDist < Vector3.Distance(currentFocus.transform.position, Camera.main.transform.position))
            {
                currentFocus = this;
            }

            // 只有自己是焦点时才显示
            bool isClosest = (currentFocus == this);
            UpdateVisuals(isClosest);

            //インタラクト開始判定（EキーまたはコントローラーA/Oボタン）
            if (isClosest && (Input.GetKeyDown(interactKey) || Input.GetKeyDown(ControllerButton)) && !IsInputFieldFocused())
            {
                HandleInteraction();
            }
        }
    }

    protected void UpdateVisuals(bool show)
    {
        if (show)
        {
            if (interactionHintInstance == null) ShowHintUI();
            else if (!interactionHintInstance.activeSelf) interactionHintInstance.SetActive(true);
            if (outlineLayerIndex != -1) SetObjectLayerRecursive(outlineLayerIndex);
        }
        else
        {
            if (interactionHintInstance != null && interactionHintInstance.activeSelf) interactionHintInstance.SetActive(false);
            SetObjectLayerRecursive(originalLayerIndex);
        }
    }

    protected virtual bool IsInputFieldFocused()
    {
        var current = UnityEngine.EventSystems.EventSystem.current;
        return current != null && current.currentSelectedGameObject != null &&
               (current.currentSelectedGameObject.GetComponent<TMP_InputField>() != null ||
                current.currentSelectedGameObject.GetComponent<UnityEngine.UI.InputField>() != null);
    }

    protected virtual void OnDestroy()
    {
        if (currentFocus == this) currentFocus = null;
        CleanupHintUI();
    }

    protected virtual void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(PLAYER_TAG)) playerInRange = true;
    }

    protected virtual void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(PLAYER_TAG))
        {
            playerInRange = false;
            if (currentFocus == this) currentFocus = null;
            UpdateVisuals(false);
            if (isInteracting) OnInteractEnd();
        }
    }

    protected abstract void OnInteract();
    protected virtual void HandleInteraction()
    {
        if (!isInteracting)
        {
            // 暂停时间
            Time.timeScale = 0f;
            OnInteract();
        }
        else
        {
            OnInteractEnd();
        }
    }
    protected virtual void OnInteractEnd()
    {
        isInteracting = false;
        // 恢复时间
        Time.timeScale = 1f;

        if (playerInRange && !Panel_hint.IsPanelOpen)
        {
            UpdateVisuals(true);
        }
    }

    protected virtual void ShowHintUI()
    {
        if (Panel_hint.IsPanelOpen || isInteracting || interactionHintInstance != null || interactionHintPrefab == null || mainCanvas == null) return;
        interactionHintInstance = Instantiate(interactionHintPrefab, mainCanvas.transform);
    }

    protected virtual void CleanupHintUI()
    {
        if (interactionHintInstance != null) { Destroy(interactionHintInstance); interactionHintInstance = null; }
    }

    protected void SetObjectLayerRecursive(int newLayer)
    {
        gameObject.layer = newLayer;
        foreach (Transform child in transform) SetLayerToChild(child, newLayer);
    }

    private void SetLayerToChild(Transform parent, int newLayer)
    {
        parent.gameObject.layer = newLayer;
        foreach (Transform child in parent) SetLayerToChild(child, newLayer);
    }

    protected virtual void LoadHintUIPrefab() => interactionHintPrefab = Resources.Load<GameObject>(HINT_UI_PATH);


    public void ForceCleanupHintUI()
    {
        if (currentFocus == this) currentFocus = null;
        UpdateVisuals(false);
        CleanupHintUI();
    }
}