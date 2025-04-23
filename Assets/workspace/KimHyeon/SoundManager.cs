using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public static class SoundManager
{
    public const string testBGM = "TestBGM";
    public const string testSFX = "TestSFX";

    private static SoundMixer mixer;
    private static BackgroundSound bgmPlayer;
    private static GameObject root;
    private static SFXPlayer sfxPlayer;

    static SoundManager()
    {
        root = new GameObject("SoundManagerRoot");
        GameObject.DontDestroyOnLoad(root);

        mixer = root.AddComponent<SoundMixer>();
        bgmPlayer = root.AddComponent<BackgroundSound>();
        bgmPlayer.Init(mixer); // AudioMixer 연결

        sfxPlayer = root.AddComponent<SFXPlayer>();
        sfxPlayer.Init(mixer);
    }


    // BGM
    public static void PlayBGM(string clipName)
    {
        bgmPlayer.Play(clipName);
    }

    public static void StopBGM()
    {
        bgmPlayer.Stop();
    }

    // SFX
    public static void PlaySFX(string clipName)
    {
        AudioClip clip = Resources.Load<AudioClip>($"Audio/SFX/{clipName}");
        if (clip == null)
        {
            Debug.LogWarning($"SFX Clip not found: {clipName}");
            return;
        }

        sfxPlayer.PlaySFX(clip);
    }

    // 볼륨 조절
    public static void SetBGMVolume(float value)
    {
        mixer.SetBGMVolume(value);
    }

    public static void SetSFXVolume(float value)
    {
        mixer.SetSFXVolume(value);
    }

    
}
