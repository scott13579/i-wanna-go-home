using System.Collections.Generic;
using UnityEngine;

public class SynergyTestController : MonoBehaviour
{
    public SynergyUIController synergyUIController;

    // 강제로 배치할 테스트 몬스터
    [SerializeField] private EnemyData testEnemy1;
    [SerializeField] private EnemyData testEnemy2;

    private List<EnemyData> testEnemyList = new();

    public void AddEnemy1()
    {
        testEnemyList.Add(testEnemy1);
        Debug.Log("🟢 Enemy1 추가됨");
    }

    public void RemoveEnemy1()
    {
        testEnemyList.Remove(testEnemy1);
        Debug.Log("🔴 Enemy1 제거됨");
    }

    public void UpdateSynergy()
    {
        LogCurrentEnemyCount();
        
        // GameProgressDataManager의 리턴값을 대신 사용한다고 가정
        var gameProgress = GameManager.Instance.gameProgressDataManager;

        // 가짜 리스트를 주입하기 위해 LoadToPlacedEnemySO()나 enemyList를 직접 바꿔야 할 수 있음
        gameProgress.OverrideEnemyList(testEnemyList); // ← 이건 네가 구현 필요

        GameManager.Instance.synergyManager.UpdateSynergies(gameProgress);

        synergyUIController.UpdateSynergyUI(
            GameManager.Instance.synergyManager.activeSynergies,
            GameManager.Instance.synergyManager.GetSynergyCounts()
        );

        Debug.Log("🔁 시너지 갱신됨");
    }
    
    public void LogCurrentEnemyCount()
    {
        Debug.Log($"🧾 현재 등록된 Enemy 수: {testEnemyList.Count}마리");

        // 선택적으로 목록 전체 출력도 가능
        foreach (var enemy in testEnemyList)
        {
            Debug.Log($"- ID: {enemy.ID}, Name: {enemy.Enemy_Name}, Trait: {enemy.Enemy_Trait}, Type: {enemy.Enemy_Type}");
        }
    }
}

