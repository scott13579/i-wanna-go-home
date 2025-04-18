using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterSelectManager : MonoBehaviour
{
    GameProgressDataManager currentGameProgressDataManager; // 이번 회차 데이터를 참조할 변수

    public void CharacterSelectShow(GameProgressDataManager gameProgressDataManager)
    {
        currentGameProgressDataManager = gameProgressDataManager;
        // 최초 캐릭터 선택 UI 표기
       

    }

    
    public void CharacterSelect() // 캐릭터 선택 버튼
    {
        //CharacterDataSO selectedCharacter = ...; // 선택된 캐릭터 ScriptableObject

        //// GameProgressData에 캐릭터 세팅
        //currentGameProgressData.SetCharacter(selectedCharacter);

        //Debug.Log($"캐릭터 선택 완료: {selectedCharacter.characterName}");
    }

    //  gameProgressData.difficultyUnlockLevel 승천 난이도 지정



    public void GameStart()
    {
        GameManager.Instance.OnNextStageStart(); //
    }
}
