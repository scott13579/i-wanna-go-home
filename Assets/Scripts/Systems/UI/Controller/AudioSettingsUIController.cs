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
        var audioSettings = SettingsManager.Instance.Settings.audioSettings;

        // 초기 값 반영
        masterSlider.value = audioSettings.masterVolume;
        bgmSlider.value = audioSettings.bgmVolume;
        uiSfxSlider.value = audioSettings.sfxVolume;
        particleSfxSlider.value = audioSettings.particleVolume;
        muteAllToggle.isOn = audioSettings.muteAll;

        // 슬라이더 이벤트 연결
        masterSlider.onValueChanged.AddListener(value =>
        {
            audioSettings.MasterVolume = value;
            SettingsManager.Instance.SaveSettings();
        });

        bgmSlider.onValueChanged.AddListener(value =>
        {
            audioSettings.BGMVolume = value;
            SettingsManager.Instance.SaveSettings();
        });

        uiSfxSlider.onValueChanged.AddListener(value =>
        {
            audioSettings.SFXVolume = value;
            SettingsManager.Instance.SaveSettings();
        });
        
        particleSfxSlider.onValueChanged.AddListener(value =>
        {
            audioSettings.particleVolume = value;
            SettingsManager.Instance.SaveSettings();
        });

        // 음소거 토글 이벤트
        muteAllToggle.onValueChanged.AddListener(isOn =>
        {
            audioSettings.MuteAll = isOn;
            SettingsManager.Instance.SaveSettings();
        });
    }
}