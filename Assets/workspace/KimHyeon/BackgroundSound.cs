using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundSound : MonoBehaviour
{
    private AudioSource audioSource;

    public void Init(SoundMixer mixer)
    {
        Debug.Log(mixer);
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.outputAudioMixerGroup = mixer.mixer.FindMatchingGroups("BGM")[0];
        audioSource.loop = true;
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
