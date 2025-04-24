using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterSelectManager : MonoBehaviour
{
    GameProgressDataManager currentGameProgressDataManager; // 이번 회차 데이터를 참조할 변수

    List<CharacterData> characterDataList;
   
    void Awake()
    {
        // 모든 캐릭터 정보 로드
        characterDataList = DataManager.Instance.SoContainer.characterData.characterList;
    }

    public void CharacterSelectShow(GameProgressDataManager gameProgressDataManager)
    {
        currentGameProgressDataManager = gameProgressDataManager;
        // 최초 캐릭터 선택 UI 표기


        string path = $"Prefabs/Select/Char Select Panel";
        GameObject prefab = Resources.Load<GameObject>(path);

        if (prefab == null)
        {
            Debug.LogWarning($"Detail popup prefab not found at path: {path}");
            return;
        }

        GameObject popup = Instantiate(prefab); // 부모 및 위치는 나중에 설정

        //var receiver = popup.GetComponent<IDetailPopup>();
        //if (receiver != null)
        //{
        //    receiver.SetData(detailData);
        //}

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
