using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StageManager : MonoBehaviour
{
    EnemySpawner enemySpawner;
    public int currentStage { get; set; }

    
    public void StartStage(GameProgressData gameProgressData) // 해당 스테이지 시작
    {
        // 프로그래스에 따라 적 생성, 적처치나 자원등 변동 관리

        // 적 생성
        enemySpawner = new EnemySpawner();
        enemySpawner.SpawnEnemies(currentStage);

        
    }

    public void EndStage(bool success) // TODO 플레이어 사망 시 패배 처리(false) 추가
    {
        GameManager.Instance.OnStageEnd(success);
    }


}
