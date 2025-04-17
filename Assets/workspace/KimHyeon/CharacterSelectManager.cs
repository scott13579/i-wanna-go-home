using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterSelectManager : MonoBehaviour
{
    GameProgressData currentGameProgressData;

    public void CharacterSelectShow(GameProgressData gameProgressData)
    {
        currentGameProgressData = gameProgressData;
        // 최초 캐릭터 선택 UI 표기


    }

    
    public void CharacterSelect() // 캐릭터 선택 버튼
    {
        // currentGameProgressData 에 선택한 캐릭터 할당
    }
}
