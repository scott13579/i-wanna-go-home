using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class AudioMixerController : MonoBehaviour {
    public UnityEngine.Audio.AudioMixer mixer;

    private const string BGM_PARAM = "BGMVolume";
    private const string SFX_PARAM = "SFXVolume";
    private const string PARTICLE_PARAM = "ParticleVolume";

    private void Awake() {
        if (mixer == null) {
            mixer = Resources.Load<UnityEngine.Audio.AudioMixer>("Audio/MainAudioMixer"); // Resources 폴더 안에 있는 .mixer 파일
            if (mixer == null)
                Debug.LogError("AudioMixer not found! Make sure 'MainAudioMixer.mixer' is in the Resources folder.");
        }
    }

    public void SetBGMVolume(float linearVolume) {
        float dB = Mathf.Log10(Mathf.Clamp(linearVolume, 0.0001f, 1f)) * 20;
        mixer.SetFloat(BGM_PARAM, dB);
    }

    public void SetSFXVolume(float linearVolume) {
        float dB = Mathf.Log10(Mathf.Clamp(linearVolume, 0.0001f, 1f)) * 20;
        mixer.SetFloat(SFX_PARAM, dB);
    }

    public float GetSFXVolume() {
        mixer.GetFloat(SFX_PARAM, out float dB);
        return Mathf.Pow(10, dB / 20);
    }
    
    public void SetParticleVolume(float linearVolume)
    {
        float dB = Mathf.Log10(Mathf.Clamp(linearVolume, 0.0001f, 1f)) * 20;
        mixer.SetFloat(PARTICLE_PARAM, dB);
    }

    public float GetParticleVolume()
    {
        mixer.GetFloat(PARTICLE_PARAM, out float dB);
        return Mathf.Pow(10, dB / 20);
    }

}
