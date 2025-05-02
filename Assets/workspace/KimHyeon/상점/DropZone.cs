using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DropZone : MonoBehaviour, IDropHandler
{
    ShopPanelController shopPanelController;

    DragContainer dragContainer;

    [SerializeField] ShopManager.SourceType sourceType;
    [SerializeField] Image this_Image;

    public void Init(ShopPanelController shopPanelController)
    {
        this.shopPanelController = shopPanelController;
        dragContainer = shopPanelController.dragContainer;
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (dragContainer.dragSprite != null)
        {
            Debug.Log(
                $"드래그 중이었던 셀 인덱스: <color=orange>{dragContainer.dragIndex}</color>, " +
                $"타입: {dragContainer.type}, " +
                $"SO 접근 인덱스: <color=orange>{dragContainer.soIndex}</color>");
        }

        // 드롭된 셀의 정보 확인
        var (dropIndex, dropType) = shopPanelController.ImageToFindIndexAndType(sourceType, this_Image);
        int dropSOIndex = shopPanelController.GetItemInventorySOIndex(dropType, this_Image);

        Debug.Log(
            $"드랍된 곳 셀 인덱스: <color=lime>{dropIndex}</color>, " +
            $"타입: {dropType}, " +
            $"SO 인덱스: <color=lime>{dropSOIndex}</color>");


        // 타입 비교 (Enemy와 PlacedEnemy 간 교환 허용)
        bool isSameType = dragContainer.type == dropType ||
                         (IsEnemyType(dragContainer.type) && IsEnemyType(dropType));

        if (!isSameType)
        {
            Debug.Log($"<color=yellow>타입이 다릅니다!</color>");
            return;
        }


        // 진행 데이터 접근
        var progressData = shopPanelController.GetGameProgressDataManager();

        // 스왑
        if (IsEnemyType(dragContainer.type) && IsEnemyType(dropType))
        {
            var enemyListA = GetEnemyListByType(progressData, dragContainer.type);
            var enemyListB = GetEnemyListByType(progressData, dropType);

            if (ValidIndex(enemyListA, dragContainer.soIndex) && ValidIndex(enemyListB, dropSOIndex))
            {
                // 서로 다른 리스트 간 교환
                (enemyListA[dragContainer.soIndex], enemyListB[dropSOIndex]) =
                    (enemyListB[dropSOIndex], enemyListA[dragContainer.soIndex]);
                Debug.Log("<color=green>적 데이터 교환 완료!</color>");
            }
        }
        else
        {
            // 아이템 또는 무기 같은 동일 리스트 내부 처리
            switch (dragContainer.type)
            {
                case DragSourceType.Item:
                    var itemList = progressData.LoadToInventoryItemSO().itemList;
                    if (ValidIndex(itemList, dragContainer.soIndex) && ValidIndex(itemList, dropSOIndex))
                    {
                        Swap(itemList, dragContainer.soIndex, dropSOIndex);
                    }
                    break;

                case DragSourceType.Weapon:
                    var weaponList = progressData.LoadToInventoryWeaponSO().weaponList;
                    if (ValidIndex(weaponList, dragContainer.soIndex) && ValidIndex(weaponList, dropSOIndex))
                    {
                        Swap(weaponList, dragContainer.soIndex, dropSOIndex);
                    }
                    break;
            }
        }

        // 빈칸 이동

        shopPanelController.ShopDynamicDataShowInit(); // UI 재로드
    }

    // 유효한 인덱스인지 검사
    private bool ValidIndex<T>(List<T> list, int index)
    {
        return index >= 0 && index < list.Count;
    }

    // 스왑 함수
    private void Swap<T>(List<T> list, int i, int j)
    {
        (list[i], list[j]) = (list[j], list[i]);
        Debug.Log("<color=green>위치 교체 완료!</color>");
    }

    private bool IsEnemyType(DragSourceType type)
    {
        return type == DragSourceType.Enemy || type == DragSourceType.PlacedEnemy;
    }

    private List<EnemyData> GetEnemyListByType(GameProgressDataManager progressData, DragSourceType type)
    {
        return type == DragSourceType.Enemy
            ? progressData.LoadToInventoryEnemySO().enemyList
            : progressData.LoadToPlacedEnemySO().enemyList;
    }
}
