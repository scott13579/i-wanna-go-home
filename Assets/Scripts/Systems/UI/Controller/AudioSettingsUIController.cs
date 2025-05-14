using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class AudioSettingsUIController : MonoBehaviour
{
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Slider uiSfxSlider;
    [SerializeField] private Slider particleSfxSlider;
    [SerializeField] private Toggle muteAllToggle;

    private void Start()
    {
        var audioSettings = SettingsManager.Instance.audioSettings;
        
        uiSfxSlider.maxValue = 1f;
        particleSfxSlider.maxValue = 0.5f;

        // 초기 값 반영
        masterSlider.value = audioSettings.masterVolume;
        bgmSlider.value = audioSettings.bgmVolume;
        uiSfxSlider.value = audioSettings.sfxVolume;
        particleSfxSlider.value = audioSettings.particleVolume;
        muteAllToggle.isOn = audioSettings.muteAll;

        // 슬라이더 이벤트 연결
        masterSlider.onValueChanged.AddListener(value =>
        {
            var settings = SettingsManager.Instance.audioSettings;
            settings.SetMasterVolume(value); 
            SettingsManager.Instance.SaveSettings();
        });

        bgmSlider.onValueChanged.AddListener(value =>
        {
            var settings = SettingsManager.Instance.audioSettings;
            settings.SetBGMVolume(value); 
            SettingsManager.Instance.SaveSettings();
        });

        uiSfxSlider.onValueChanged.AddListener(value =>
        {
            var settings = SettingsManager.Instance.audioSettings;
            settings.SetSFXVolume(value); 
            SettingsManager.Instance.SaveSettings();
        });

        particleSfxSlider.onValueChanged.AddListener(value =>
        {
            var settings = SettingsManager.Instance.audioSettings;
            settings.SetParticleVolume(value); 
            SettingsManager.Instance.SaveSettings();
        });

        muteAllToggle.onValueChanged.AddListener(isOn =>
        {
            var settings = SettingsManager.Instance.audioSettings;
            settings.SetMuteAll(isOn);
            SettingsManager.Instance.SaveSettings();
        });
    }
}