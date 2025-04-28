using UnityEngine;

namespace Managers.Settings.Utilities
{
    public static class SettingsLoader
    {
        private const string SettingsKey = "GameSettings";

        public static SettingsData Load()
        {
            if (PlayerPrefs.HasKey(SettingsKey))
            {
                string json = PlayerPrefs.GetString(SettingsKey);
                return JsonUtility.FromJson<SettingsData>(json);
            }
            else
            {
                return new SettingsData();
            }
        }
    }
}
