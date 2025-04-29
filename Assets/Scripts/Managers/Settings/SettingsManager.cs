using Managers.Settings.Utilities;
using UnityEngine;

namespace Managers.Settings {
    public class SettingsManager : PersistentMonoSingleton<SettingsManager> {

        private SettingsData settingsData;
        public SettingsData Settings => settingsData;

        private AudioSettings audioSettings;
        public AudioSettings AudioSettings => audioSettings;

        private void Awake() {
            LoadSettings();
            InitAudioSettings();
            ApplySettings();
        }

        private void LoadSettings() {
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

        private void ApplySettings() {
            AudioListener.volume = settingsData.soundSettings.masterVolume;
            audioSettings.SetBGMVolume(settingsData.soundSettings.bgmVolume);
            audioSettings.SetSFXVolume(settingsData.soundSettings.sfxVolume);
            audioSettings.ApplyMuteSetting(settingsData.soundSettings.muteAll);
        }


        public void SaveSettings() {
            SettingsSaver.Save(settingsData);
        }

        public void SetMasterVolume(float volume) {
            settingsData.soundSettings.masterVolume = volume;
            AudioListener.volume = volume;
            SaveSettings();
        }
    }
}