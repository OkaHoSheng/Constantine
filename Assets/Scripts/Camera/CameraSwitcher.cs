using UnityEngine;
using Cinemachine;

public class CameraSwitcher : MonoBehaviour
{
    [Header("Cameras")]
    [SerializeField] private CinemachineVirtualCamera defaultVcam;
    [SerializeField] private CinemachineVirtualCamera topViewVcam;

    private const int DefaultPriority = 10;
    private const int TopViewPriority = 999;

    [Header("Mission Goal")]
    [SerializeField] private GameObject missionGoal;
    
    public bool IsTopViewActive { get; private set; } = false;

    public void SwitchToTopView()
    {
        if (topViewVcam != null && defaultVcam != null && !IsTopViewActive)
        {
            topViewVcam.Priority = TopViewPriority;
            defaultVcam.Priority = DefaultPriority;
            IsTopViewActive = true;

            if (missionGoal != null)
            {
                missionGoal.SetActive(true);
            }

            Debug.Log("Switched to Top View and mission goal is now visible!");
        }
    }

    public void SwitchToDefaultView()
    {
        if (topViewVcam != null && defaultVcam != null && IsTopViewActive)
        {
            defaultVcam.Priority = TopViewPriority;
            topViewVcam.Priority = DefaultPriority;
            IsTopViewActive = false;

            if (missionGoal != null)
            {
                missionGoal.SetActive(false);
            }

            Debug.Log("Switched back to Default View (mission completed)");
        }
    }
}