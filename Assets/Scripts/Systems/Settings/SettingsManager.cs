using Managers.Settings;
using Managers.Settings.Utilities;
using UnityEngine;

public class SettingsManager : PersistentMonoSingleton<SettingsManager>
{
    private SettingsData settingsData;
    public SettingsData Settings => settingsData;
    public AudioSettings audioSettings;

    private void Awake()
    {
        Debug.Log("SettingsManager Init");
        settingsData = SettingsLoader.Load();
        
        audioSettings = AudioSettings.Load();
        audioSettings.OnSettingsChanged += AudioManager.Instance.ApplySettings;

        AudioManager.Instance.Init(settingsData.audioSettings);
        GraphicsManager.Instance.Init(settingsData.graphicsSettings);
        GameplayManager.Instance.Init(settingsData.gameplaySettings);
        UISettingsManager.Instance.Init(settingsData.uiSettings);
    }

    public void SaveSettings()
    {
        Debug.Log("Saving AudioSettings...");

        SettingsSaver.Save(settingsData);
        audioSettings.Save();
        
        Debug.Log("Saved JSON: " + PlayerPrefs.GetString(AudioSettings.SaveKey));
    }

    public void SetMasterVolume(float volume)
    {
        AudioListener.volume = volume;
        SaveSettings();
    }
}
