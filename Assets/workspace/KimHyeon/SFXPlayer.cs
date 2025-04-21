using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class SFXPlayer : MonoBehaviour
{
    private Queue<AudioSource> pool = new Queue<AudioSource>();
    private Dictionary<string, int> currentPlayingCounts = new Dictionary<string, int>();
    private AudioMixerGroup outputGroup;
    private SoundMixer mixer;

    public int maxConcurrentPerClip = 3; // 동일한 사운드 최대 동시 재생 수

    public void Init(SoundMixer mixer)
    {
        this.mixer = mixer;
        outputGroup = mixer.mixer.FindMatchingGroups("SFX")[0];

        // 초기 풀 세팅
        for (int i = 0; i < 5; i++)
        {
            CreateNewSource();
        }
    }

    private AudioSource CreateNewSource()
    {
        GameObject go = new GameObject("PooledSFX");
        go.transform.parent = this.transform;
        AudioSource source = go.AddComponent<AudioSource>();
        source.outputAudioMixerGroup = outputGroup;
        return source;
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;

        string clipName = clip.name;

        // 중복 재생 제한
        if (!currentPlayingCounts.ContainsKey(clipName))
            currentPlayingCounts[clipName] = 0;

        if (currentPlayingCounts[clipName] >= maxConcurrentPerClip)
        {
            Debug.Log($"'{clipName}' is already playing {maxConcurrentPerClip} times. Skipping.");
            return;
        }

        currentPlayingCounts[clipName]++;

        AudioSource source = pool.Count > 0 ? pool.Dequeue() : CreateNewSource();
        source.clip = clip;
        source.volume = mixer.GetSFXVolume();
        source.Play();

        StartCoroutine(ReturnToPoolAfter(clip.length, source, clipName));
    }

    private IEnumerator ReturnToPoolAfter(float delay, AudioSource source, string clipName)
    {
        yield return new WaitForSeconds(delay);

        source.clip = null;
        pool.Enqueue(source);

        if (currentPlayingCounts.ContainsKey(clipName))
        {
            currentPlayingCounts[clipName] = Mathf.Max(0, currentPlayingCounts[clipName] - 1);
        }
    }
}
