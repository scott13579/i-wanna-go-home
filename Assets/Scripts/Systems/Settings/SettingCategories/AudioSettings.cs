using System;

public class AudioSettings
{
    public float masterVolume = 1f;
    public float bgmVolume = 1f;
    public float sfxVolume = 1f;
    public float particleVolume = 1f;   // 파티클 전용 볼륨
    public bool muteAll = false;

    public event Action<AudioSettings> OnSettingsChanged;

    public float MasterVolume
    {
        get => muteAll ? 0f : masterVolume;
        set
        {
            masterVolume = value;
            OnSettingsChanged?.Invoke(this);
        }
    }

    public float BGMVolume
    {
        get => muteAll ? 0f : bgmVolume;
        set
        {
            bgmVolume = value;
            OnSettingsChanged?.Invoke(this);
        }
    }

    public float SFXVolume
    {
        get => muteAll ? 0f : sfxVolume;
        set
        {
            sfxVolume = value;
            OnSettingsChanged?.Invoke(this);
        }
    }

    public bool MuteAll
    {
        get => muteAll;
        set
        {
            muteAll = value;
            OnSettingsChanged?.Invoke(this);
        }
    }

    public void Apply(AudioSettings other)
    {
        masterVolume = other.masterVolume;
        bgmVolume = other.bgmVolume;
        sfxVolume = other.sfxVolume;
        muteAll = other.muteAll;
        OnSettingsChanged?.Invoke(this);
    }
}