using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterSelectManager : MonoBehaviour
{
    GameProgressData currentGameProgressData; // 이번 회차 데이터를 참조할 변수

    public void CharacterSelectShow(GameProgressData gameProgressData)
    {
        currentGameProgressData = gameProgressData;
        // 최초 캐릭터 선택 UI 표기
       

    }

    
    public void CharacterSelect() // 캐릭터 선택 버튼
    {
        // currentGameProgressData 에 선택한 캐릭터 할당
    }

    //  gameProgressData.difficultyUnlockLevel 승천 난이도 지정


}
