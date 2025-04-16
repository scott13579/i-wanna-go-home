using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameEndHandler : MonoBehaviour
{
    public void SaveRewardAndQuit() // 회차 종료
    {
        // 플레이어 글로벌 데이터 보상
        RewardManager.GiveGameClearReward();


        // 플레이어 글로벌 데이터 저장
        Debug.Log("Game Over. Saving rewards...");
        PlayerGlobalData.Instance.SaveData();


        // TODO 게임 클리어 씬 전환
        // SceneLoader.Instance.LoadScene();
    }
}
