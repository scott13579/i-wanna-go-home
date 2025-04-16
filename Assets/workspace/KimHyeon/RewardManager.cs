using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RewardManager : MonoBehaviour
{
    public static void GiveStageClearReward(GameProgressData gameProgressData) // 게임 진행 데이터 보상
    {
        int rewardAmount = 100; // 예시
       // PlayerData.Instance.AddCoin(rewardAmount);
        Debug.Log($"Reward {rewardAmount} coins given.");
    }

    public static void GiveGameClearReward() // 플레이어 글로벌 데이터 보상
    {
        int rewardAmount = 100; // 예시
                                // PlayerData.Instance.AddCoin(rewardAmount);
        Debug.Log($"Reward {rewardAmount} coins given.");
    }
}
