using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class CharacterSelectController : MonoBehaviour
{
    [SerializeField] private Button character1Button;

    private void Start()
    {
        character1Button.onClick.AddListener(() => OnCharacterSelected("Char1"));
    }

    private void OnCharacterSelected(string characterId)
    {
        // TODO: 선택한 캐릭터 정보 저장 등 추가 가능

        // 목적지 씬 설정
        SceneTransitionData.NextScene = "Game Scene";

        // 로딩 씬으로 이동
        SceneManager.LoadScene("Loading Scene");
    }
}