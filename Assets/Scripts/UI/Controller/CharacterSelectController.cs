using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CharacterSelectController : MonoBehaviour
{
    [SerializeField] private Button characterConfirmButton;

    [SerializeField] private Button[] characterSelectButtons;

    

    List<CharacterData> characterDataList = new List<CharacterData>();
    CharacterData selectCharacterData;

    CharacterSelectManager characterSelectManager;

    public void Init(CharacterSelectManager characterSelectManager, List<CharacterData> characterDatas)
    {
        this.characterSelectManager = characterSelectManager;
        this.characterDataList = characterDatas;
    }

    private void Start()
    {
        characterConfirmButton.onClick.AddListener(() => OnCharacterSelected(selectCharacterData));

        for (int i = 0; i < characterSelectButtons.Length; i++)
        {
            int index = i; // 클로저 문제 방지를 위한 지역 변수
            characterSelectButtons[i].onClick.AddListener(() =>
            {
                selectCharacterData = characterDataList[index];
                Debug.Log($"선택 캐릭터 이름: {selectCharacterData.Character_Name}"); // 필요 시 확인용 로그
            });
        }

        // TODO: characterDataList 의 데이터를 UI로 표시
    }

    private void OnCharacterSelected(CharacterData characterData)
    {
        characterSelectManager.CharacterSelect(characterData); // 확정 캐릭터 전달
        SceneLoader.Instance.LoadScene("Prototype Loading"); // 로딩씬(2차) 호출
    }
}