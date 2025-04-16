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


    StageManager currentStageManager;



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
                
                Time.timeScale = 1f;
                break;

            case GameState.Playing: // 라운드 진행 중
                Time.timeScale = 1f;

                break;

            case GameState.Paused:  // 게임 일시정지
                Time.timeScale = 0f;

                break;

            case GameState.GameOver: // 게임 끝
                Time.timeScale = 0f;
             
                break;
        }

        Debug.Log($"Game state changed to: {currentState}");
    }

    public void TogglePause() // 일시정지 토글
    {
        if (currentState == GameState.Playing)
        {            
            SetState(GameState.Paused);
        }
          
        else if (currentState == GameState.Paused)
        {
            SetState(GameState.Playing);
        }
            
    }

    public void StartNextStage() // 다음 스테이지 시작(보류)
    {
        //currentStage++;
        //SetState(GameState.Playing);
        //StageManager.Instance.StartStage(currentStage);
    }

    void OnStageStart(int stageNum) // 스테이지 시작
    {
        currentStageManager = new StageManager(); // 해당 스테이지 매니저 생성

        currentStage = stageNum;
        currentStageManager.StartStage(currentStage); // 스테이지 시작

        SetState(GameState.Playing); // 게임 플레이중 상태 전환
    }

    public void OnStageEnd(StageManager.StageState stageState) // 스테이지 종료
    {
        SetState(GameState.GameOver); // 게임 종료됨 상태 전환

        StageEndSet(stageState);
    }

    void StageEndSet(StageManager.StageState stageState) // 스테이지 종료 세부처리
    {
        switch (stageState)
        {
            case StageManager.StageState.Completed:
                // 승리 시 구현
                // RewardManager.Instance.GiveReward();
                // GameEndHandler.Instance.SaveRewardAndQuit(); //저장, 결과 화면
                break;
            case StageManager.StageState.Failed:
                // 패배 시 구현
                // GameEndHandler.Instance.SaveRewardAndQuit(); //저장, 결과 화면
                break;
        }


        currentStageManager = null; // 스테이지 매니저 제거
    }
    
}



/*
 * 적 생성




라운드 타이머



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