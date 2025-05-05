using UnityEngine;
using UnityEngine.UI;
using Managers.Settings;

public class SoundSettingsPanelController : MonoBehaviour
{
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Slider bgmSlider;

    private void Start()
    {
        var settings = SettingsManager.Instance.Settings.audioSettings;

        masterSlider.value = settings.masterVolume;
        sfxSlider.value = settings.sfxVolume;
        bgmSlider.value = settings.bgmVolume;

        masterSlider.onValueChanged.AddListener(OnMasterVolumeChanged);
        sfxSlider.onValueChanged.AddListener(OnSFXVolumeChanged);
        bgmSlider.onValueChanged.AddListener(OnBGMVolumeChanged);
    }

    private void OnMasterVolumeChanged(float value)
    {
        SettingsManager.Instance.SetMasterVolume(value);
    }

    private void OnSFXVolumeChanged(float value)
    {
        SettingsManager.Instance.Settings.audioSettings.SFXVolume = value;
        SettingsManager.Instance.SaveSettings();
    }

    private void OnBGMVolumeChanged(float value)
    {
        SettingsManager.Instance.Settings.audioSettings.BGMVolume = value;
        SettingsManager.Instance.SaveSettings();
    }

}