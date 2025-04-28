using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameEndHandler
{
    public void SaveRewardAndQuit(StageClearType stageClearType) // 회차 종료
    {
        // 플레이어 글로벌 데이터 보상
        RewardManager.GiveGameClearReward();

        switch(stageClearType) // TODO 각각의 경우에 처리
        {
            case StageClearType.GameWin:
                break;

            case StageClearType.Lose:
                break;
        }

        // TODO 게임 종료 씬 전환
        // SceneLoader.Instance.LoadScene();
        // TODO 클리어 결과창 - 처지 적 종류와 수, 플레이 타임, 보유 템, 스탯 등
        
        //PlayerGlobalDataManager.Instance.Save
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

    public void GoToTitle() // 메인 화면으로 돌아가기(게임 첫 화면)
    {
        GameManager.Instance.ThisGameIsOver();
    }
}
