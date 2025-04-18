using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RewardManager : MonoBehaviour
{
    public static void GiveStageClearReward(GameProgressDataManager gameProgressDataManager) // 게임 진행 데이터 보상
    {
        int rewardAmount = 100; // 예시
       // PlayerData.Instance.AddCoin(rewardAmount);
        Debug.Log($"Reward {rewardAmount} coins given.");

        gameProgressDataManager.AddCoin(rewardAmount);
    }

    public static void GiveGameClearReward() // 플레이어 글로벌 데이터 보상
    {
        int rewardAmount = 100; // 예시
                                // PlayerData.Instance.AddCoin(rewardAmount);
        Debug.Log($"Reward {rewardAmount} coins given.");

        PlayerGlobalDataManager.Instance.GemUpdate(rewardAmount); // 젬 획득

        // PlayerGlobalData.Instance.DifficultyUnlockLevelUpdate(1); // 난이도 획득 (알맞은곳에 이동 필요)
        // PlayerGlobalData.Instance.UnlockCharUpdate("Unlock Character Name"); // 해금된 캐릭터 이름 (알맞은곳에 이동 필요)
    }
}
