using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    // (적 생성기, 웨이브 시스템)
    public void SpawnEnemies(int currentStage)
    {
        // TODO 플레이어가 등록한 적의 정보에 따라 (적정보 모음) 생성
        Debug.Log($"Spawn enemies for stage {currentStage}");
        // Instantiate(enemyPrefab) ...
    }

    void DefaultEnemySet()
    {
        // 스테이지 레벨에 따라 기본 적 세팅
    }

    void PlusEnemySet()
    {
        // 배치한 적 세팅
    }

    IEnumerable EnemySpawnSystem() // 주기별 적 스폰 기능
    {
        yield return null;
    }
}
