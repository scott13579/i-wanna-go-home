// TestRuntimeData.cs 파일 내용

using UnityEngine;

public class TestRuntimeLoadStaticData : MonoBehaviour
{
    [SerializeField] private DataManager dataManager; // 씬의 DataManager 오브젝트 참조

    void Start()
    {
        // DataManager의 Awake/Start에서 로딩이 완료된 후 이 스크립트의 Start가 실행됩니다.
        Debug.Log("[TestRuntimeData] 런타임 데이터 접근 테스트 시작");
        
        if (dataManager != null && dataManager.SoContainer != null)
        {
            // SoContainer를 통해 ItemDataSO에 접근
            if (dataManager.SoContainer.itemData != null && dataManager.SoContainer.itemData.itemList != null)
            {
                Debug.Log($"[TestRuntimeData] 로드된 아이템 개수: {dataManager.SoContainer.itemData.itemList.Count}");
                if (dataManager.SoContainer.itemData.itemList.Count > 0)
                {
                    // 로드된 첫 번째 아이템 데이터 출력 (클래스이므로 null 체크 필요)
                    ItemData firstItem = dataManager.SoContainer.itemData.itemList[0];
                    if (firstItem != null)
                    {
                        Debug.Log($"[TestRuntimeData] 첫 번째 아이템 정보: " +
                                  $"ID={firstItem.ID}, " +
                                  $"Item_Name={firstItem.Item_Name}, " +
                                  $"Item_Info={firstItem.Item_Info}, " +

                                  $"Item_Base_Price={firstItem.Item_Base_Price}, " +
                                  $"Item_Rarity={firstItem.Item_Rarity}, " +
                                  $"Item_Amount={firstItem.Item_Amount}, " +
                                  $"Item_Stat={firstItem.Item_Stat}, " +
                                  $"Item_Effect={firstItem.Item_Effect}");
                    }
                    else
                    {
                        Debug.LogWarning("[TestRuntimeData] 첫 번째 아이템이 null입니다.");
                    }
                }
            }
            else
            {
                Debug.LogWarning("[TestRuntimeData] ItemDataSO 또는 itemList가 DataManager에서 할당/로드되지 않았습니다.");
            }
        }
        else
        {
            Debug.LogError("[TestRuntimeData] DataManager 또는 SoContainer가 제대로 할당되지 않았습니다.");
        }

        Debug.Log("[TestRuntimeData] 런타임 데이터 접근 테스트 완료");
    }
}