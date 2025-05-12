using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundSound : MonoBehaviour
{
    //DEPRECATED: Use AudioManager instead
    private AudioSource audioSource;

    public void Init(AudioMixerController mixerController)
    {
        Debug.Log(mixerController);
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.outputAudioMixerGroup = mixerController.mixer.FindMatchingGroups("BGM")[0];
        audioSource.loop = true;
        audioSource.volume = 0.2f;
    }

    public void Play(string bgmClipName)
    {
        AudioClip clip = Resources.Load<AudioClip>($"Audio/BGM/{bgmClipName}");
        if (clip == null)
        {
            Debug.LogWarning($"BGM Clip not found: {bgmClipName}");
            return;
        }

        audioSource.clip = clip;
        audioSource.Play();
    }

    public void Stop()
    {
        audioSource.Stop();
    }
}
