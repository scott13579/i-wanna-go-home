using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class SoundManager
{
    private static SoundMixer mixer;
    private static BackgroundSound bgmPlayer;
    private static GameObject root;

    static SoundManager()
    {
        root = new GameObject("SoundManagerRoot");
        GameObject.DontDestroyOnLoad(root);

        mixer = root.AddComponent<SoundMixer>();
        bgmPlayer = root.AddComponent<BackgroundSound>();
        bgmPlayer.Init(mixer); // AudioMixer 연결

        SoundTest();
    }

    static void SoundTest()
    {
        SetBGMVolume(1f);
        PlayBGM("TestBGM");
    }


    public static void PlaySFX(string clipName)
    {
        AudioClip clip = Resources.Load<AudioClip>($"Audio/SFX/{clipName}");
        if (clip == null)
        {
            Debug.LogWarning($"SFX Clip not found: {clipName}");
            return;
        }

        AudioSource.PlayClipAtPoint(clip, Vector3.zero, mixer.GetSFXVolume());
    }

    public static void PlayBGM(string clipName)
    {
        bgmPlayer.Play(clipName);
    }

    public static void StopBGM()
    {
        bgmPlayer.Stop();
    }

    public static void SetSFXVolume(float value)
    {
        mixer.SetSFXVolume(value);
    }

    public static void SetBGMVolume(float value)
    {
        mixer.SetBGMVolume(value);
    }
}
