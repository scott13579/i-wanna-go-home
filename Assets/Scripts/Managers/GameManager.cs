using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    // 게임 상태 관리: 시작/일시정지/게임 오버 등

    public enum GameState { MainMenu, Playing, Paused, GameOver }
    public GameState currentState { get; private set; }

    public void SetState(GameState newState)
    {
        currentState = newState;
        // Broadcast event or handle state logic
    }
}
