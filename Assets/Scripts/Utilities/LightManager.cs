using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightManager : MonoBehaviour
{
    [Header("灯光设置")]
    [Tooltip("场景中的所有灯光")]
    public List<Light> lights = new List<Light>();
    
    [Header("闪烁设置")]
    [Tooltip("是否启用闪烁效果")]
    public bool enableFlicker = true;
    
    [Tooltip("闪烁间隔时间（最小值，秒）")]
    public float minFlickerInterval = 3f;
    
    [Tooltip("闪烁间隔时间（最大值，秒）")]
    public float maxFlickerInterval = 8f;
    
    [Tooltip("闪烁持续时间（秒）")]
    public float flickerDuration = 0.2f;
    
    [Tooltip("闪烁时的亮度百分比（0-1）")]
    [Range(0f, 1f)]
    public float flickerIntensity = 0.1f;
    
    [Tooltip("每次随机闪烁的灯光数量百分比")]
    [Range(0f, 1f)]
    public float flickerPercentage = 0.3f;
    
    [Header("高级设置")]
    [Tooltip("是否使用随机闪烁效果")]
    public bool useRandomFlicker = true;
    
    [Tooltip("闪烁时是否完全关闭")]
    public bool turnOffCompletely = false;

    // 存储每个灯光的原始强度
    private Dictionary<Light, float> originalIntensities = new Dictionary<Light, float>();
    
    void Start()
    {
        // 如果没有手动添加灯光，自动查找场景中的所有灯光
        if (lights.Count == 0)
        {
            lights.AddRange(FindObjectsOfType<Light>());
        }
        
        // 保存所有灯光的原始强度
        foreach (Light light in lights)
        {
            if (light != null)
            {
                originalIntensities[light] = light.intensity;
            }
        }
        
        // 开始闪烁协程
        if (enableFlicker && lights.Count > 0)
        {
            StartCoroutine(FlickerRoutine());
        }
    }

    // 闪烁协程
    private IEnumerator FlickerRoutine()
    {
        while (enableFlicker)
        {
            // 等待随机时间间隔
            float waitTime = Random.Range(minFlickerInterval, maxFlickerInterval);
            yield return new WaitForSeconds(waitTime);
            
            // 选择要闪烁的灯光
            List<Light> lightsToFlicker = SelectLightsToFlicker();
            
            // 执行闪烁效果
            if (useRandomFlicker)
            {
                StartCoroutine(RandomFlicker(lightsToFlicker));
            }
            else
            {
                StartCoroutine(SimpleFlicker(lightsToFlicker));
            }
        }
    }
    
    // 选择要闪烁的灯光
    private List<Light> SelectLightsToFlicker()
    {
        List<Light> selectedLights = new List<Light>();
        int count = Mathf.Max(1, Mathf.RoundToInt(lights.Count * flickerPercentage));
        
        // 随机选择灯光
        List<Light> availableLights = new List<Light>(lights);
        for (int i = 0; i < count && availableLights.Count > 0; i++)
        {
            int randomIndex = Random.Range(0, availableLights.Count);
            if (availableLights[randomIndex] != null)
            {
                selectedLights.Add(availableLights[randomIndex]);
            }
            availableLights.RemoveAt(randomIndex);
        }
        
        return selectedLights;
    }
    
    // 简单闪烁效果
    private IEnumerator SimpleFlicker(List<Light> lightsToFlicker)
    {
        // 降低亮度或关闭
        foreach (Light light in lightsToFlicker)
        {
            if (light != null)
            {
                if (turnOffCompletely)
                {
                    light.intensity = 0f;
                }
                else
                {
                    light.intensity = originalIntensities[light] * flickerIntensity;
                }
            }
        }
        
        yield return new WaitForSeconds(flickerDuration);
        
        // 恢复原始亮度
        foreach (Light light in lightsToFlicker)
        {
            if (light != null && originalIntensities.ContainsKey(light))
            {
                light.intensity = originalIntensities[light];
            }
        }
    }
    
    // 随机闪烁效果（更恐怖）
    private IEnumerator RandomFlicker(List<Light> lightsToFlicker)
    {
        float elapsed = 0f;
        int flickerCount = Random.Range(2, 5); // 随机闪烁2-5次
        
        for (int i = 0; i < flickerCount; i++)
        {
            // 随机降低亮度
            foreach (Light light in lightsToFlicker)
            {
                if (light != null)
                {
                    float randomIntensity = Random.Range(flickerIntensity, 1f);
                    light.intensity = originalIntensities[light] * randomIntensity;
                }
            }
            
            yield return new WaitForSeconds(flickerDuration * 0.3f);
        }
        
        // 恢复原始亮度
        foreach (Light light in lightsToFlicker)
        {
            if (light != null && originalIntensities.ContainsKey(light))
            {
                light.intensity = originalIntensities[light];
            }
        }
    }
    
    // 手动触发所有灯光闪烁
    public void TriggerFlickerAll()
    {
        StartCoroutine(SimpleFlicker(lights));
    }
    
    // 手动触发特定灯光闪烁
    public void TriggerFlicker(Light light)
    {
        if (light != null)
        {
            List<Light> singleLight = new List<Light> { light };
            StartCoroutine(SimpleFlicker(singleLight));
        }
    }
    
    // 启用/禁用闪烁
    public void SetFlickerEnabled(bool enabled)
    {
        if (enabled && !enableFlicker)
        {
            enableFlicker = true;
            StartCoroutine(FlickerRoutine());
        }
        else
        {
            enableFlicker = false;
        }
    }
}
