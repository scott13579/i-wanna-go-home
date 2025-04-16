using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StageManager : MonoBehaviour
{
    // StageManager: 현재 스테이지의 진행 상황 추적(InProgress, Cleared, Shop 등) 

    EnemySpawner enemySpawner;
    public int currentStage { get; set; }
    
    
    public void StartStage() // 해당 스테이지 시작
    {

        // 적 생성
        enemySpawner = new EnemySpawner();
        enemySpawner.SpawnEnemies(this.currentStage);

        
    }

    public void EndStage(bool success)
    {
        GameManager.Instance.OnStageEnd(success);
    }




    public bool IsStageCleared() // TODO 스테이지 클리어 조건
    {
        // 적 전멸 여부 등으로 판단
        //return EnemyGenerator.Instance.AllEnemiesDefeated();
        return false;
    }
}
