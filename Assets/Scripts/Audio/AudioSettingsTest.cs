using UnityEngine;
using Managers.Settings; // SettingsManager 접근하려고

public class AudioSettingsTest : MonoBehaviour
{
    private void Start()
    {
        Debug.Log("AudioSettings 테스트 시작");

        // BGM 재생
        SettingsManager.Instance.AudioSettings.PlayBGM("TestBGM");

        // SFX 테스트
        // SettingsManager.Instance.AudioSettings.PlaySFX(AudioClipType.CharacterHit);

        // 볼륨 조절 테스트
        // SettingsManager.Instance.AudioSettings.SetBGMVolume(0.5f);
        // SettingsManager.Instance.AudioSettings.SetSFXVolume(0.5f);
        
        // Mute 테스트
        // SettingsManager.Instance.AudioSettings.ApplyMuteSetting(true);
        

    }

    public void TestSFX()
    {
        SettingsManager.Instance.AudioSettings.PlaySFX(AudioClipType.CharacterDeath);
    }
}