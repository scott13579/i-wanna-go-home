using UnityEngine;

namespace Managers.Settings.Utilities
{
    public static class SettingsSaver
    {
        private const string SettingsKey = "GameSettings";

        public static void Save(SettingsData settingsData)
        {
            string json = JsonUtility.ToJson(settingsData);
            PlayerPrefs.SetString(SettingsKey, json);
            PlayerPrefs.Save();
        }
    }
}
