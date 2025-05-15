using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class SFXPlayer : MonoBehaviour
{
    private Queue<AudioSource> pool = new Queue<AudioSource>();
    private Dictionary<string, int> currentPlayingCounts = new Dictionary<string, int>();
    private AudioMixerGroup outputGroup;
    private AudioMixerController _mixerController;

    public int maxConcurrentPerClip = 3; // 동일한 사운드 최대 동시 재생 수

    // 초기화 메소드
    public void Init(AudioMixerController mixerController)
    {
        this._mixerController = mixerController;
        outputGroup = mixerController.mixer.FindMatchingGroups("SFX")[0];

        // 초기 풀 세팅 (5개 오브젝트 생성)
        for (int i = 0; i < 5; i++)
        {
            CreateNewSource();
        }
    }

    // 새로운 AudioSource 생성
    private AudioSource CreateNewSource()
    {
        GameObject go = new GameObject("PooledSFX");
        go.transform.parent = this.transform;
        AudioSource source = go.AddComponent<AudioSource>();
        source.outputAudioMixerGroup = outputGroup;
        pool.Enqueue(source);  // 풀에 추가
        return source;
    }

    // 사운드 재생
    public void PlaySFX(AudioClip clip, float pitch = 1f, bool spatial = false)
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

        // 풀에서 재사용 가능한 AudioSource를 찾기
        AudioSource source = pool.Count > 0 ? pool.Dequeue() : null;

        // 만약 풀에 여유 공간이 없다면 재생하지 않음
        if (source == null)
        {
            Debug.Log($"No available AudioSource in pool. '{clipName}' will not be played.");
            return;
        }

        source.clip = clip;
        source.volume = _mixerController.GetSFXVolume();
        
        if (clip.name == "ButtonClick")
            source.volume *= 2.5f;
        if (clip.name == "Buy")
            source.volume *= 7f;
        if (clip.name == "Sell")
            source.volume *= 7f;
        
        source.Play();

        // 사운드가 끝난 후 풀로 반환
        StartCoroutine(ReturnToPoolAfter(clip.length, source, clipName));
    }
    
    public void PlaySFX(AudioClip clip, float overrideVolume)
    {
        if (clip == null) return;

        AudioSource source = pool.Count > 0 ? pool.Dequeue() : null;
        if (source == null) return;
        
        source.clip = clip;
        source.volume = overrideVolume;
        if (clip.name == "ButtonClick")
            source.volume *= 2.5f;
        if (clip.name == "Buy")
            source.volume *= 7f;
        if (clip.name == "Sell")
            source.volume *= 7f;
        
        source.Play();

        StartCoroutine(ReturnToPoolAfter(clip.length, source, clip.name));
    }


    // 사운드가 끝난 후 풀에 반환
    private IEnumerator ReturnToPoolAfter(float delay, AudioSource source, string clipName)
    {
        yield return new WaitForSeconds(delay);

        // 사운드가 끝났으면, 풀로 돌아가거나 오브젝트 비활성화
        source.clip = null;

        // 풀로 반환
        pool.Enqueue(source);

        if (currentPlayingCounts.ContainsKey(clipName))
        {
            currentPlayingCounts[clipName] = Mathf.Max(0, currentPlayingCounts[clipName] - 1);
        }
    }
}
