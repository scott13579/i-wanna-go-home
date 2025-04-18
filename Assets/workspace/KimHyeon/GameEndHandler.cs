using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameEndHandler : MonoBehaviour
{
    public void SaveRewardAndQuit() // 회차 종료
    {
        // 플레이어 글로벌 데이터 보상
        RewardManager.GiveGameClearReward();


        // TODO 게임 종료 씬 전환
        // SceneLoader.Instance.LoadScene();

        
    }

    public void RestartGameToSameCharacter()
    {
        // 동일 캐릭터로 재시작
        GameManager.Instance.RestartGameToSameCharacter();
    }

    public void RestartGameToCharacterSelect()
    {
        // 캐릭터 선택 부터 재시작
        GameManager.Instance.RestartGameToCharacterSelect();
    }
}
