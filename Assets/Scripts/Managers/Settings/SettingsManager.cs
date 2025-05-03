using Managers.Settings;
using Managers.Settings.Utilities;
using UnityEngine;

public class SettingsManager : PersistentMonoSingleton<SettingsManager>
{
    private SettingsData settingsData;
    public SettingsData Settings => settingsData;

    private void Awake()
    {
        LoadSettings();
        InitAudioSettings();
        InitGraphicsSettings();
    }

    private void LoadSettings()
    {
        settingsData = SettingsLoader.Load();
    }

    private void InitAudioSettings()
    {
        var audioManager = AudioManager.Instance;
        audioManager.Init(settingsData.audioSettings);
    }

    private void InitGraphicsSettings()
    {
        var graphicsManager = GraphicsManager.Instance;
        graphicsManager.Init(settingsData.graphicsSettings);
    }

    public void SaveSettings()
    {
        SettingsSaver.Save(settingsData);
    }

    public void SetMasterVolume(float volume)
    {
        AudioListener.volume = volume;
        SaveSettings();
    }
}