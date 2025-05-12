using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using Managers.Settings;

public class AudioManager : PersistentMonoSingleton<AudioManager>
{
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private BackgroundSound bgmPlayer;
    [SerializeField] private SFXPlayer sfxPlayer;

    private Dictionary<AudioClipType, AudioClip> sfxClips = new();
    private AudioSettings audioSettings;

    public void Init(AudioSettings settings)
    {
        audioSettings = settings;

        LoadSFXClips();
        ApplySettings(settings);

        settings.OnSettingsChanged += ApplySettings;

        // sfxPlayer.Init(mixer);
    }

    private void ApplySettings(AudioSettings settings)
    {
        float bgm = settings.BGMVolume;
        float sfx = settings.SFXVolume;

        // mixer.SetBGMVolume(bgm);
        // mixer.SetSFXVolume(sfx);
        // mixer.SetParticleVolume(particle); 

        AudioListener.volume = settings.MasterVolume;
    }

    private void LoadSFXClips()
    {
        LoadClip(AudioClipType.CharacterHit, "Character/Hit");
        LoadClip(AudioClipType.CharacterDeath, "Character/Death");
        LoadClip(AudioClipType.WeaponAttack, "Weapon/Attack");
        LoadClip(AudioClipType.EnemyAttack, "Enemy/Attack");
        LoadClip(AudioClipType.EnemyHit, "Enemy/Hit");
        LoadClip(AudioClipType.EnemyDeath, "Enemy/Death");
        LoadClip(AudioClipType.ItemPickup, "Item/Pickup");
        LoadClip(AudioClipType.CoinPickup, "Item/CoinPickup");
    }

    private void LoadClip(AudioClipType type, string path)
    {
        var clip = Resources.Load<AudioClip>($"Audio/SFX/{path}");
        if (clip != null)
            sfxClips[type] = clip;
        else
            Debug.LogWarning($"[AudioManager] AudioClip not found: {type} (path: Audio/SFX/{path})");
    }

    public void PlayBGM(string clipName) => bgmPlayer.Play(clipName);
    public void StopBGM() => bgmPlayer.Stop();

    public void PlaySFX(AudioClipType clipType)
    {
        if (sfxClips.TryGetValue(clipType, out var clip))
            sfxPlayer.PlaySFX(clip);
        else
            Debug.LogWarning($"[AudioManager] SFX Clip not loaded for: {clipType}");
    }
    
    public void PlayParticleSFX(AudioClip clip)
    {
        if (audioSettings == null || audioSettings.muteAll || clip == null) return;

        float volume = audioSettings.masterVolume * audioSettings.particleVolume;
        sfxPlayer.PlaySFX(clip, volume);  // 오버로드된 버전 사용
    }

}
