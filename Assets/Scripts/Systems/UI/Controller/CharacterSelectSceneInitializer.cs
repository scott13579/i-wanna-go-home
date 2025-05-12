using System;
using System.Collections;
using UnityEngine;

public class CharacterSelectSceneInitializer : MonoBehaviour
{
    private IEnumerator Start()
    {
        // 1. 해금 데이터 불러오기 (최초 1회만 호출하면 됨)
        PlayerGlobalDataManager.Instance.LoadData();

        // 2. UIManager.Instance가 null이 아니게 될 때까지 기다림
        yield return new WaitUntil(() => UIManager.Instance != null);

        // 3. Controller & Manager 찾기
        try
        {
            CharacterSelectController controller = FindObjectOfType<CharacterSelectController>();
            CharacterSelectManager manager = FindObjectOfType<CharacterSelectManager>();

            if (controller != null && manager != null)
            {
                controller.Init(manager, manager.GetCharacterDataList());
            }
            else
            {
                Debug.LogError(
                    "[CharacterSelectSceneInitializer] CharacterSelectController 또는 CharacterSelectManager를 찾을 수 없습니다.");
            }
        }
        catch (Exception e)
        {
            Debug.LogError("예외처리");
        }
    }
}