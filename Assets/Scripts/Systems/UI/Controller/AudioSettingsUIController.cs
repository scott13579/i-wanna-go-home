using UnityEngine;
using UnityEngine.UI;

public class AudioSettingsUIController : MonoBehaviour
{
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Toggle muteAllToggle;

    private void Start()
    {
        var audioSettings = SettingsManager.Instance.Settings.audioSettings;

        // 초기 값 반영
        masterSlider.value = audioSettings.masterVolume;
        bgmSlider.value = audioSettings.bgmVolume;
        sfxSlider.value = audioSettings.sfxVolume;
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

        sfxSlider.onValueChanged.AddListener(value =>
        {
            audioSettings.SFXVolume = value;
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