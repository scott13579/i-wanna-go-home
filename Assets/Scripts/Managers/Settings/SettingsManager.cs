using Managers.Settings;
using Managers.Settings.Utilities;
using UnityEngine;

public class SettingsManager : PersistentMonoSingleton<SettingsManager>
{
    private SettingsData settingsData;
    public SettingsData Settings => settingsData;

    private AudioSettings audioSettings;
    public AudioSettings AudioSettings => audioSettings;

    private GraphicsSettingsController graphicsController;
    public GraphicsSettingsController GraphicsController => graphicsController;

    private void Awake()
    {
        LoadSettings();
        InitAudioSettings();
        InitGraphicsSettings();
        ApplySettings();

        // ──────────────────────────────
        // 🔽 main 브랜치에서 사용된 초기화 로직
        // settingsData = SettingsLoader.Load();
        // AudioManager.Instance.Init(settingsData.audioSettings);
        // GraphicsManager.Instance.Init(settingsData.graphicsSettings);
        // ──────────────────────────────
    }

    private void LoadSettings()
    {
        settingsData = SettingsLoader.Load();
    }

    private void InitAudioSettings()
    {
        var root = new GameObject("AudioSettingsRoot");
        var mixer = root.AddComponent<AudioMixer>();
        var bgmPlayer = root.AddComponent<BackgroundSound>();
        var sfxPlayer = root.AddComponent<SFXPlayer>();

        bgmPlayer.Init(mixer);
        sfxPlayer.Init(mixer);

        audioSettings = new AudioSettings(mixer, bgmPlayer, sfxPlayer);
    }

    private void InitGraphicsSettings()
    {
        graphicsController = new GraphicsSettingsController();
        graphicsController.ApplyAll();
    }

    private void ApplySettings()
    {
        // Audio
        AudioListener.volume = settingsData.soundSettings.masterVolume;
        audioSettings.SetBGMVolume(settingsData.soundSettings.bgmVolume);
        audioSettings.SetSFXVolume(settingsData.soundSettings.sfxVolume);
        audioSettings.ApplyMuteSetting(settingsData.soundSettings.muteAll);

        // Graphics
        graphicsController.ApplyAll();
    }

    public void SaveSettings()
    {
        SettingsSaver.Save(settingsData);
    }

    public void SetMasterVolume(float volume)
    {
        settingsData.soundSettings.masterVolume = volume;
        AudioListener.volume = volume;
        SaveSettings();
    }
}
