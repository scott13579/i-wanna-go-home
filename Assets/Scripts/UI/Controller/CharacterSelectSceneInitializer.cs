using System.Collections;
using UnityEngine;

public class CharacterSelectSceneInitializer : MonoBehaviour
{
    private IEnumerator Start()
    {
        yield return new WaitForSeconds(0.1f); // 약간 대기 (UIManager 패널 생성 기다림)

        CharacterSelectController controller = FindObjectOfType<CharacterSelectController>();
        CharacterSelectManager manager = FindObjectOfType<CharacterSelectManager>();

        if (controller != null && manager != null)
        {
            controller.Init(manager, manager.GetCharacterDataList());
        }
        else
        {
            Debug.LogError("[CharacterSelectSceneInitializer] CharacterSelectController 또는 CharacterSelectManager를 찾을 수 없습니다.");
        }
    }
}