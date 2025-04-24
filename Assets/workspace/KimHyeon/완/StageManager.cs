using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StageManager : MonoBehaviour
{
    public int currentStage { get; set; }

    GameProgressDataManager currentGameProgressDataManager; // 이번 회차 데이터를 참조할 변수

    Timer timer; // 타이머 객체
    EnemySpawner enemySpawner;


    public void StartStage(GameProgressDataManager gameProgressDataManager) // 해당 스테이지 시작
    {
        currentGameProgressDataManager = gameProgressDataManager;

        timer = GameManager.Instance.CreateMonoManagerObject<Timer>("Timer");  // 해당 스테이지 타이머 생성
        timer.Init(this);

        // 프로그래스에 따라 적 생성

        // 적 생성
        enemySpawner = GameManager.Instance.CreateMonoManagerObject<EnemySpawner>("EnemySpawner");
        enemySpawner.SpawnEnemies(gameProgressDataManager, currentStage);

        
    }

    public void EndStage(bool success) // TODO 플레이어 사망 시 패배 처리(false) 추가
    {
        GameManager.Instance.DestroyMonoManager(ref timer); // 스테이지 타이머 제거
        GameManager.Instance.OnStageEnd(success);
    }


    // TODO 자원 획득 등으로 인한 currentGameProgressData 값 수정 함수 등 추가
}
