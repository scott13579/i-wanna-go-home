using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RewardManager : MonoBehaviour
{
    public void GiveReward()
    {
        int rewardAmount = 100; // 예시
       // PlayerData.Instance.AddCoin(rewardAmount);
        Debug.Log($"Reward {rewardAmount} coins given.");
    }
}
