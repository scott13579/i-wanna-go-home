using UnityEngine;

public interface ISynergyEffect
{
    void ApplyToPlayer(GameObject player, int unitCount);
    void ApplyToEnemy(GameObject enemy, int unitCount);
    void Clear(); // 효과 제거용
}