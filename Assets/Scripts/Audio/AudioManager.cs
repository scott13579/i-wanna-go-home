// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
// using UnityEngine.Audio;
//
// public class AudioManager : PersistentMonoSingleton<AudioManager> {
//     public const string testBGM = "TestBGM";
//     public const string testSFX = "TestSFX";
//
//     private static AudioMixer mixer;
//     private static BackgroundSound bgmPlayer;
//     private static GameObject root;
//     private static SFXPlayer sfxPlayer;
//
//     static AudioManager() {
//         root = new GameObject("SoundManagerRoot");
//
//         mixer = root.AddComponent<AudioMixer>();
//         bgmPlayer = root.AddComponent<BackgroundSound>();
//         bgmPlayer.Init(mixer); // AudioMixer 연결
//
//         sfxPlayer = root.AddComponent<SFXPlayer>();
//         sfxPlayer.Init(mixer);
//     }
//
//
//     // BGM
//     public static void PlayBGM(string clipName) {
//         bgmPlayer.Play(clipName);
//     }
//
//     public static void StopBGM(float fadeTime = 1f) {   
//         bgmPlayer.Stop();
//     }
//
//     // SFX
//     public static void PlaySFX(string clipName, float fadeTime = 1f) {
//         AudioClip clip = Resources.Load<AudioClip>($"Audio/SFX/{clipName}");
//         if (clip == null) {
//             Debug.LogWarning($"SFX Clip not found: {clipName}");
//             return;
//         }
//
//         sfxPlayer.PlaySFX(clip);
//     }
//
//     // 볼륨 조절
//     public static void SetBGMVolume(float value) {
//         mixer.SetBGMVolume(value);
//     }
//
//     public static void SetSFXVolume(float value) {
//         mixer.SetSFXVolume(value);
//     }
//
//
// }
