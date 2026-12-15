using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioSettings : MonoBehaviour
{
    public AudioMixer audioMixer;

    public Slider masterSlider;
    public Slider bgmSlider;
    public Slider sfxSlider;

    void Start()
    {
        SetDefaultVolume(masterSlider, "MasterVolume", 50f);
        SetDefaultVolume(bgmSlider, "BGMVolume", 50f);
        SetDefaultVolume(sfxSlider, "SFXVolume", 50f);

        masterSlider.onValueChanged.AddListener(SetMasterVolume);
        bgmSlider.onValueChanged.AddListener(SetBGMVolume);
        sfxSlider.onValueChanged.AddListener(SetSFXVolume);
    }

    void SetDefaultVolume(Slider slider, string exposedName, float defaultValue)
    {
        float existingValue;

        if (audioMixer.GetFloat(exposedName, out existingValue))
        {
            slider.value = defaultValue;
            audioMixer.SetFloat(exposedName, Mathf.Lerp(-80f, 0f, defaultValue / 100.0f));
        }
    }

    public void SetMasterVolume(float value)
    {
        audioMixer.SetFloat("MasterVolume", Mathf.Lerp(-80f, 0f, value / 100.0f));
    }

    public void SetBGMVolume(float value)
    {
        audioMixer.SetFloat("BGMVolume", Mathf.Lerp(-80f, 0f, value / 100.0f));
    }

    public void SetSFXVolume(float value)
    {
        audioMixer.SetFloat("SFXVolume", Mathf.Lerp(-80f, 0f, value / 100.0f));
    }

    void Update()
    {
        float vol = 0;
        audioMixer.GetFloat("MasterVolume", out vol);
        Debug.Log($"MasterVolume:{vol}");
    }
}
