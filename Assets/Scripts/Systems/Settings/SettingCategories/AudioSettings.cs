using System;
using UnityEngine;

[System.Serializable]
public class AudioSettings
{
    public float masterVolume = 1f;
    public float bgmVolume = 1f;
    public float sfxVolume = 1f;
    public float particleVolume = 1f;   // 파티클 전용 볼륨
    public bool muteAll = false;
    
    public const string SaveKey = "AudioSettings";

    public event Action<AudioSettings> OnSettingsChanged;
    
    // 저장
    public void Save()
    {
        var json = JsonUtility.ToJson(this);
        PlayerPrefs.SetString(SaveKey, json);
        PlayerPrefs.Save();
    }
    
    // 불러오기 (없으면 기본값)
    public static AudioSettings Load()
    {
        if (PlayerPrefs.HasKey(SaveKey))
        {
            string json = PlayerPrefs.GetString(SaveKey);
            return JsonUtility.FromJson<AudioSettings>(json);
        }

        return new AudioSettings(); // 기본값
    }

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
    
    // 🔧 변경 시 자동 이벤트 발생
    public void SetMasterVolume(float value)
    {
        masterVolume = value;
        OnSettingsChanged?.Invoke(this);
    }

    public void SetBGMVolume(float value)
    {
        bgmVolume = value;
        OnSettingsChanged?.Invoke(this);
    }

    public void SetSFXVolume(float value)
    {
        sfxVolume = value;
        OnSettingsChanged?.Invoke(this);
    }

    public void SetParticleVolume(float value)
    {
        particleVolume = value;
        OnSettingsChanged?.Invoke(this);
    }

    public void SetMuteAll(bool value)
    {
        muteAll = value;
        OnSettingsChanged?.Invoke(this);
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