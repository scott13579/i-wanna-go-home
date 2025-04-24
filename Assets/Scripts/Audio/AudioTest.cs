using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioTest : MonoBehaviour
{
    IEnumerator Start()
    {
        // 1. BGM 재생 (볼륨 0에서 시작)
        AudioManager.SetBGMVolume(0f);
        AudioManager.PlayBGM(AudioManager.testBGM);

        // 2. 볼륨을 0 → 1로 1초 동안 부드럽게 증가
        float duration = 1f;
        float time = 0f;
        while (time < duration)
        {
            time += Time.deltaTime;
            float volume = Mathf.Lerp(0f, 1f, time / duration);
            AudioManager.SetBGMVolume(volume);
            yield return null;
        }

        // 3. BGM 유지
        yield return new WaitForSeconds(3f);
        AudioManager.StopBGM();

        // 4. SFX n번 재생, 볼륨은 1 → 0.5 반복
        for (int i = 0; i < 10; i++)
        {
            float sfxVolume = (i % 2 == 0) ? 1f : 0.5f;
            AudioManager.SetSFXVolume(sfxVolume);
            AudioManager.PlaySFX(AudioManager.testSFX);
            yield return new WaitForSeconds(1f);
        }

        for (int i = 0; i < 3; i++)
        {
            float sfxVolume = 1f;
            AudioManager.SetSFXVolume(sfxVolume);
            AudioManager.PlaySFX(AudioManager.testSFX);
            AudioManager.PlaySFX(AudioManager.testSFX);
            yield return new WaitForSeconds(1f);
        }

        for (int i = 0; i < 3; i++)
        {
            float sfxVolume = 1f;
            AudioManager.SetSFXVolume(sfxVolume);
            AudioManager.PlaySFX(AudioManager.testSFX);
            AudioManager.PlaySFX(AudioManager.testSFX);
            AudioManager.PlaySFX(AudioManager.testSFX);
            yield return new WaitForSeconds(1f);
        }

        for (int i = 0; i < 3; i++)
        {
            float sfxVolume = 1f;
            AudioManager.SetSFXVolume(sfxVolume);
            AudioManager.PlaySFX(AudioManager.testSFX);
            AudioManager.PlaySFX(AudioManager.testSFX);
            AudioManager.PlaySFX(AudioManager.testSFX);
            AudioManager.PlaySFX(AudioManager.testSFX);
            AudioManager.PlaySFX(AudioManager.testSFX);
            yield return new WaitForSeconds(1f);
        }
    }
}
