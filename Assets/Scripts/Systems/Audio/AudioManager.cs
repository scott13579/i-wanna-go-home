using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using Managers.Settings;
using Unity.VisualScripting;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

public class AudioManager : PersistentMonoSingleton<AudioManager>
{
    [SerializeField] private AudioMixerController mixerController;
    [SerializeField] private BackgroundSound bgmPlayer;
    [SerializeField] private SFXPlayer sfxPlayer;

    private Dictionary<AudioClipType, AudioClip> sfxClips = new();
    private AudioSettings audioSettings;
    private AudioSettings AudioSettings => SettingsManager.Instance.audioSettings;
    
    protected override void Awake()
    {
        base.Awake();

        if (mixerController == null)
        {
            mixerController = gameObject.AddComponent<AudioMixerController>();
        }

        // BGM Player 자동 생성
        if (bgmPlayer == null)
        {
            bgmPlayer = gameObject.AddComponent<BackgroundSound>();
            bgmPlayer.Init(mixerController);
        }

        // SFX Player 자동 생성
        if (sfxPlayer == null)
        {
            sfxPlayer = gameObject.AddComponent<SFXPlayer>();
            sfxPlayer.Init(mixerController);
        }

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    
    public void Init(AudioSettings settings)
    {
        audioSettings = settings;

        LoadSFXClips();
        ApplySettings(settings);

        settings.OnSettingsChanged += ApplySettings;
        
        if (sfxPlayer == null)
        {
            sfxPlayer = gameObject.AddComponent<SFXPlayer>();
            sfxPlayer.Init(mixerController);
        }
    }
    
    public void ApplySettings(AudioSettings settings)
    {
        mixerController.SetBGMVolume(settings.BGMVolume);
        mixerController.SetSFXVolume(settings.SFXVolume);
        mixerController.SetParticleVolume(settings.particleVolume);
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
        
        //LoadClip(AudioClipType.UIHover, "UI/Hover");   // Resources/Audio/SFX/UI/Hover.wav (또는 .mp3) 파일 필요
        LoadClip(AudioClipType.ButtonClick, "UI/ButtonClick"); // Resources/Audio/SFX/UI/Click.wav (또는 .mp3) 파일 필요
        LoadClip(AudioClipType.Buy, "UI/Buy");
        LoadClip(AudioClipType.ItemEquip, "UI/ItemEquip");
        LoadClip(AudioClipType.Sell, "UI/Sell");
        LoadClip(AudioClipType.Toggle, "UI/Toggle");
    }

    private void LoadClip(AudioClipType type, string path)
    {
        var clip = Resources.Load<AudioClip>($"Audio/SFX/{path}");
        if (clip != null)
            sfxClips[type] = clip;
        else
            Debug.LogWarning($"[AudioManager] AudioClip not found: {type} (path: Audio/SFX/{path})");
    }

    public void PlayBGM(string clipName)
    {
        if (bgmPlayer == null) return;
        bgmPlayer.Play(clipName);
    }
    public void StopBGM()
    {
        if (bgmPlayer == null) return;
        bgmPlayer.Stop();
    }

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
    
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        var audioSettings = SettingsManager.Instance.audioSettings;
        ApplySettings(audioSettings);
        
        string bgmName = scene.name switch
        {
            "Main Scene" => "Main",
            "Game Scene" => "Game",
            "Char Select Scene" => "CharSelect",
            "End Scene" => "EndGame",
            _ => null
        };

        if (!string.IsNullOrEmpty(bgmName))
            PlayBGM(bgmName);
        else
            StopBGM();
    }

}
