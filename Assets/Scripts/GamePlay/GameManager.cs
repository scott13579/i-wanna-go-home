using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoSingleton<GameManager>
{
    // 게임 상태 관리: 시작/일시정지/게임 오버 등
    // GameManager: 전체 게임 상태 관리(Playing, Paused, GameOver 등)

    public enum GameState { MainMenu, Playing, Paused, GameOver }
    public GameState currentState { get; private set; }
    public int currentStage { get; private set; }

    private void Start()
    {
        SetState(GameState.MainMenu);
    }

    public void SetState(GameState newState)
    {
        currentState = newState;

        switch (newState)
        {
            case GameState.MainMenu: // 	메인화면 대기 상태
                // 기본 초기화
                Time.timeScale = 1f;
                break;

            case GameState.Playing: // 라운드 진행 중
                // 타이머, 적 소환, 게임 정상 흐름
                                    // StageManager.Instance.StartRound(CurrentStage);
                Time.timeScale = 1f;
                break;

            case GameState.Paused:  // 게임 일시정지
                Time.timeScale = 0f; 
              //  UIManager.Instance.OpenPauseMenu();
                break;

            case GameState.GameOver: // 게임 끝
               // Time.timeScale = 0f;
                // GameEndHandler.Instance.SaveRewardAndQuit(); //저장, 결과 화면
                break;
        }

        Debug.Log($"Game state changed to: {newState}");
    }

    public void TogglePause() // 일시정지 토글
    {
        if (currentState == GameState.Playing)
            SetState(GameState.Paused);
        else if (currentState == GameState.Paused)
            SetState(GameState.Playing);
    }

    public void StartNextStage() // 다음 스테이지 시작
    {
        currentStage++;
        SetState(GameState.Playing);
        StageManager.Instance.StartStage(currentStage);
    }


    public void OnStageEnd()
    {
        // 보상 처리, 게임 상태 업데이트 등
        //   RewardManager.Instance.GiveReward();
        SetState(GameState.GameOver);
    }

    
}



/*
 * 적 생성
public class EnemyGenerator : Singleton<EnemyGenerator>
{
    public void SpawnEnemies(int stageNumber)
    {
        // 스테이지 번호에 따라 적 종류와 수 결정
        Debug.Log($"Spawn enemies for stage {stageNumber}");
        // Instantiate(enemyPrefab) ...
    }
}



라운드 타이머

public class Timer : Singleton<Timer>
{
    public float roundDuration = 60f;
    private float timeLeft;
    private bool isRunning = false;

    public void StartTimer()
    {
        timeLeft = roundDuration;
        isRunning = true;
    }

    public void StopTimer()
    {
        isRunning = false;
    }

    private void Update()
    {
        if (!isRunning) return;

        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            StageManager.Instance.CompleteRound();
        }
    }
}

게임 종료 및 보상 저장
public class GameEndHandler : Singleton<GameEndHandler>
{
    public void SaveRewardAndQuit()
    {
        // 플레이어 코인 저장
        Debug.Log("Game Over. Saving rewards...");
        // SavePlayerData()

        // 게임 종료 처리
        UIManager.Instance.ShowGameOverScreen();
    }
}


 라운드 보상 처리
public class RewardManager : Singleton<RewardManager>
{
    public void GiveReward()
    {
        int rewardAmount = 100; // 예시
        PlayerData.Instance.AddCoin(rewardAmount);
        Debug.Log($"Reward {rewardAmount} coins given.");
    }
}


재화 저장 예시
public class PlayerData : Singleton<PlayerData>
{
    public int coin = 0;

    public void AddCoin(int amount)
    {
        coin += amount;
        SaveData();
    }

    private void SaveData()
    {
        PlayerPrefs.SetInt("Coin", coin);
        PlayerPrefs.Save();
    }
}

 */