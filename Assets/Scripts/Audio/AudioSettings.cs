using System.Collections.Generic;
using UnityEngine;
using Managers.Settings;

public enum AudioClipType
{
    CharacterHit,
    CharacterDeath,
    WeaponAttack,
    EnemyAttack,
    EnemyHit,
    EnemyDeath,
    ItemPickup,
    CoinPickup
}

public class AudioSettings
{
    private Dictionary<AudioClipType, AudioClip> sfxClips = new();
    private BackgroundSound bgmPlayer;
    private SFXPlayer sfxPlayer;
    private AudioMixer mixer;

    public AudioSettings(AudioMixer mixer, BackgroundSound bgmPlayer, SFXPlayer sfxPlayer)
    {
        this.mixer = mixer;
        this.bgmPlayer = bgmPlayer;
        this.sfxPlayer = sfxPlayer;

        LoadSFXClips();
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
        {
            sfxClips[type] = clip;
        }
        else
        {
            Debug.LogWarning($"[AudioSettings] AudioClip not found: {type} (path: Audio/SFX/{path})");
        }
    }

    // BGM 관련
    public void PlayBGM(string clipName)
    {
        bgmPlayer.Play(clipName);
    }

    public void StopBGM()
    {
        bgmPlayer.Stop();
    }

    public void SetBGMVolume(float volume)
    {
        mixer.SetBGMVolume(volume);
    }

    // SFX 관련
    public void PlaySFX(AudioClipType clipType)
    {
        if (sfxClips.TryGetValue(clipType, out var clip))
        {
            sfxPlayer.PlaySFX(clip);
        }
        else
        {
            Debug.LogWarning($"[AudioSettings] SFX Clip not loaded for: {clipType}");
        }
    }

    public void SetSFXVolume(float volume)
    {
        mixer.SetSFXVolume(volume);
    }
    
    public void ApplyMuteSetting(bool mute)
    {
        if (mute)
        {
            SetBGMVolume(0f);
            SetSFXVolume(0f);
        }
        else
        {
            var settings = SettingsManager.Instance.Settings.soundSettings;
            SetBGMVolume(settings.bgmVolume);
            SetSFXVolume(settings.sfxVolume);
        }
    }

}
