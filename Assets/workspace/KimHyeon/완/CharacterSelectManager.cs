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

        // Canvas 찾기 (Hierarchy 상의 첫 번째 Canvas를 찾음) TODO 최초 DontDestroy인 캔버스가 있다면 해당 캔버스를 전달받아서 사용하는 방식이 좋을듯
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("Canvas not found in the scene.");
            return;
        }

        // Canvas의 자식으로 프리팹 생성
        GameObject popup = Instantiate(prefab, canvas.transform);

        // 위치 초기화 (원한다면 로컬 위치도 설정)
        popup.transform.localPosition = Vector3.zero;
        popup.transform.localScale = Vector3.one;

        CharacterSelectController characterSelectController = popup.GetComponent<CharacterSelectController>();

        characterSelectController.Init(this, characterDataList);

    }


    public void CharacterSelect(CharacterData characterData) // 캐릭터 선택 버튼
    {
        currentGameProgressDataManager.SetCharacter(characterData);

       // Debug.Log($"최종 선택한 캐릭터ID: {currentGameProgressDataManager.currentCharacterData.ID}");
       // Debug.Log($"캐릭터 선택 완료: {currentGameProgressDataManager.currentCharacterData.Character_Name}, 체력: {currentGameProgressDataManager.currentCharacterData.Character_Health}");
    }

    //  gameProgressData.difficultyUnlockLevel 승천 난이도 지정



    public void GameStart()
    {
        GameManager.Instance.OnNextStageStart(); //
    }
}
