// using UnityEngine;
// using UnityEngine.Audio;
//
// public static class AudioMixerExtensions
// {
//     public static void SetBGMVolume(this AudioMixer mixer, float volume)
//     {
//         mixer.SetFloat("BGM", Mathf.Log10(Mathf.Clamp(volume, 0.0001f, 1f)) * 20f);
//     }
//
//     public static void SetSFXVolume(this AudioMixer mixer, float volume)
//     {
//         mixer.SetFloat("SFX", Mathf.Log10(Mathf.Clamp(volume, 0.0001f, 1f)) * 20f);
//     }
// }