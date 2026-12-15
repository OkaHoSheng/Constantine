using UnityEngine;
using Cinemachine;
using System.Collections;
using UnityEngine.UI;

public class CameraIntroController : MonoBehaviour
{

    public CinemachineVirtualCamera introCam;      // 远景相机
    public CinemachineVirtualCamera followCam;     // 跟随相机
    public CinemachineBrain cinemachineBrain;      // Cinemachine Brain（主相机上）
    
 
    public float introDelay = 3f;                  // 开场持续时间
    public bool autoStart = true;                  // 是否自动开始
    

    public MonoBehaviour[] playerControllers;      // 需要禁用的玩家控制脚本数组
    
    private bool hasStarted = false;
    private bool isTransitioning = true;           // 是否正在转换中

    [SerializeField] private Image panelTop;
    [SerializeField] private Image panelBottom;
    
    void Start()
    {
        // 自动查找 Cinemachine Brain（如果没有手动指定）
        if (cinemachineBrain == null)
        {
            cinemachineBrain = Camera.main.GetComponent<CinemachineBrain>();
            if (cinemachineBrain == null)
            {
                Debug.LogError("未找到 CinemachineBrain！请确保主相机上有 CinemachineBrain 组件。");
            }
        }
        
        // 初始化：远景相机优先级高
        introCam.Priority = 100;
        followCam.Priority = 10;
        
        // 禁用玩家控制
        SetPlayerControlEnabled(false);
        
        if (autoStart)
        {
            StartIntroSequence();
        }
    }
    

    public void StartIntroSequence()
    {
        if (!hasStarted)
        {
            hasStarted = true;
            StartCoroutine(IntroSequence());
        }
    }
    
    private IEnumerator IntroSequence()
    {
        // 等待开场时间
        yield return new WaitForSeconds(introDelay);
        
        // 切换到跟随相机
        SwitchToFollowCamera();
        
        // 等待相机混合完成
        yield return StartCoroutine(WaitForBlendComplete());
        
        // 相机切换完成，启用玩家控制
        isTransitioning = false;
        SetPlayerControlEnabled(true);
        
        Debug.Log("相机切换完成，玩家控制已启用");
    }
    
    /// <summary>
    /// 等待 Cinemachine 混合完成
    /// </summary>
    private IEnumerator WaitForBlendComplete()
    {
        if (cinemachineBrain == null)
        {
            // 如果没有 Brain，等待默认时间
            yield return new WaitForSeconds(2f);
            yield break;
        }

        
        
        // 等待一帧，确保混合已开始
        yield return null;
        
        // 持续检查是否还在混合中
        while (cinemachineBrain.IsBlending)
        {
            yield return null;
        }
        
        // 额外等待一小段时间确保完全稳定
        yield return new WaitForSeconds(0.1f);
    }
    
    /// <summary>
    /// 切换到跟随相机
    /// </summary>
    public void SwitchToFollowCamera()
    {
        introCam.Priority = 10;
        followCam.Priority = 100;

    }
    
    /// <summary>
    /// 启用/禁用玩家控制
    /// </summary>
    private void SetPlayerControlEnabled(bool enabled)
    {
        if (playerControllers != null && playerControllers.Length > 0)
        {
            foreach (var controller in playerControllers)
            {
                if (controller != null)
                {
                    controller.enabled = enabled;
                }
            }
            
            Debug.Log($"玩家控制已{(enabled ? "启用" : "禁用")}");
        }
    }
    
    /// <summary>
    /// 手动触发切换（例如按键跳过开场）
    /// </summary>
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && !hasStarted)
        {
            // 按空格键跳过开场
            StopAllCoroutines();
            hasStarted = true;
            StartCoroutine(SkipIntro());
        }
    }
    
    /// <summary>
    /// 跳过开场动画
    /// </summary>
    private IEnumerator SkipIntro()
    {
        SwitchToFollowCamera();
        
        // 等待混合完成
        yield return StartCoroutine(WaitForBlendComplete());
        
        // 启用玩家控制
        isTransitioning = false;
        SetPlayerControlEnabled(true);
        
        Debug.Log("跳过开场，玩家控制已启用");
    }
    
    /// <summary>
    /// 检查是否正在转换中
    /// </summary>
    public bool IsTransitioning()
    {
        return isTransitioning;
    }
}