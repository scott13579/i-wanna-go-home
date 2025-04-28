using Managers.Settings.Utilities;
using UnityEngine;

namespace Managers.Settings {
    public class SettingsManager : PersistentMonoSingleton<SettingsManager> {

        private SettingsData settingsData;
        public SettingsData Settings => settingsData;

        private void Awake() {
            LoadSettings();
        }

        private void LoadSettings() {
            settingsData = SettingsLoader.Load();
            ApplySettings();
        }

        private void ApplySettings() {
            AudioListener.volume = settingsData.soundSettings.masterVolume;
            // 그래픽 설정 적용도 여기 추가 가능
        }

        public void SaveSettings() {
            SettingsSaver.Save(settingsData);
        }

        // 예시 - 마스터 볼륨 바꿀 때
        public void SetMasterVolume(float volume) {
            settingsData.soundSettings.masterVolume = volume;
            AudioListener.volume = volume;
            SaveSettings();
        }
    }
}
