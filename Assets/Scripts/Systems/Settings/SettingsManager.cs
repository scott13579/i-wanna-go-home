using Managers.Settings;
using Managers.Settings.Utilities;
using UnityEngine;

public class SettingsManager : PersistentMonoSingleton<SettingsManager>
{
    private SettingsData settingsData;
    public SettingsData Settings => settingsData;

    private void Awake()
    {
        Debug.Log(" TEST");
        settingsData = SettingsLoader.Load();
     
        AudioManager.Instance.Init(settingsData.audioSettings);
        GraphicsManager.Instance.Init(settingsData.graphicsSettings);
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