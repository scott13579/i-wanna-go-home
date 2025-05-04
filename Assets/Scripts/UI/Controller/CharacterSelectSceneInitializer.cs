using System.Collections;
using UnityEngine;

public class CharacterSelectSceneInitializer : MonoBehaviour
{
    private IEnumerator Start()
    {
        yield return new WaitForSeconds(0.1f); // 약간 대기 (UIManager 패널 생성 기다림)
         // 일정 시간을 기다리는 방식은 잘못된 방식. 아래처럼 생성된걸 비동기로 기다리는게 맞음
         // 테스트는 안해봐서 코드 적용 X
        // yield return UIManager.Instance; // 인스턴스 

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