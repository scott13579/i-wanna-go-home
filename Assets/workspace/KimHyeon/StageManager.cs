using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StageManager : MonoBehaviour
{
    // StageManager: 현재 스테이지의 진행 상황 추적(InProgress, Cleared, Shop 등) 

    private EnemySpawner enemySpawner;
    public int currentStage { get; set; }
    
    
    public void StartStage() // 해당 스테이지 시작
    {
        // 스테이지 초기화
        // SetState(StageState.Playing);


        // 적 생성
        enemySpawner = new EnemySpawner();
        enemySpawner.SpawnEnemies(this.currentStage);

        // 타이머 설정
    }


    public bool IsStageCleared()
    {
        // 적 전멸 여부 등으로 판단
        //return EnemyGenerator.Instance.AllEnemiesDefeated();
        return false;
    }
    public void EndStage(bool success)
    {
        // if (success)
        //     SetState(StageState.Completed);
        // else
        //     SetState(StageState.Failed);
        //
        // GameManager.Instance.OnStageEnd(currentStageState);
    } // 게임 종료 호출
}
