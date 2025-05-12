using UnityEngine;

public class RewardManager : MonoBehaviour {
    public static void GiveGameClearReward()
    {
        int data = GameManager.Instance.LoadGameProgressDataManager().GetKillCount();
        // Operating(data, ...);
        Debug.Log(data + " 지급(임시 > 킬수 = 돈)");
        PlayerGlobalDataManager.Instance.AddGem(data);
    }

    // public static void Operating(out int a, ...) {
    // }
}
