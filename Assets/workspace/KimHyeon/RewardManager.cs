using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RewardManager : MonoBehaviour
{
    public static void GiveStageClearReward()
    {
        int rewardAmount = 100; // 예시
       // PlayerData.Instance.AddCoin(rewardAmount);
        Debug.Log($"Reward {rewardAmount} coins given.");
    }

    public static void GiveGameClearReward()
    {
        int rewardAmount = 100; // 예시
                                // PlayerData.Instance.AddCoin(rewardAmount);
        Debug.Log($"Reward {rewardAmount} coins given.");
    }
}
