using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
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
        Debug.Log("[DropZone] OnDrop 호출됨");
        
        if (dragContainer.dragSprite != null)
        {
            Debug.Log(
                $"드래그 중이었던 셀 인덱스: <color=orange>{dragContainer.dragIndex}</color>, " +
                $"타입: {dragContainer.type}, " +
                $"SO 접근 인덱스: <color=orange>{dragContainer.soIndex}</color>");


            // 드롭된 셀의 정보 확인
            var (dropIndex, dropType) = shopPanelController.ImageToFindIndexAndType(sourceType, this_Image);
            int dropSOIndex = shopPanelController.GetItemInventorySOIndex(dropType, this_Image);

            Debug.Log(
                $"드랍된 곳 셀 인덱스: <color=lime>{dropIndex}</color>, " +
                $"타입: {dropType}, " +
                $"SO 인덱스: <color=lime>{dropSOIndex}</color>");


            // 잠긴칸 확인
            if (!shopPanelController.UnlockCellCheck(dropType, dropIndex))
                return;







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
                Debug.Log($"드래그 시작 타입: {dragContainer.type}, 드랍 한 곳 타입: {dropType}");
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
            //무기의 경우
            //    A.무기so.weaponList의 범위를 벗어난곳(dropSOIndex가 범위를 초과함)에 있는 칸에 드랍할 경우(dragContainer.soIndex의 값이 있음)
            //    1.weaponList에 디폴트값을 dropSOIndex 인덱스까지 추가해서 리스트의 인덱스를 맞춤
            //    2.weaponList의 dropSOIndex인덱스에 드래그중인 값(dragContainer.soIndex)을 덮어씌우기
            //    3.기존의 dragContainer.soIndex의 값은 디폴트 값으로 변경

            //    B.무기so.weaponList의 범위안에 있는 디폴트값에 드랍할 경우 (dropSOIndex가 범위를 초과하지 않음, dropSOIndex의 값이 디폴트값, dragContainer.soIndex의 값이 있음)
            //    1.weaponList의 dropSOIndex인덱스에 드래그중인 값(dragContainer.soIndex)을 덮어씌우기
            //    2.기존의 dragContainer.soIndex의 값은 디폴트 값으로 변경

            //적의 경우
            //    A.적so.enemyList or 적배치so.enemyList의 범위를 벗어난곳(dropSOIndex가 범위를 초과함)에 있는 칸에 드랍할 경우(dragContainer.soIndex의 값이 있음)
            //    1.DragSourceType에 따라 맞는 enemyList에 디폴트 값을 dropSOIndex 인덱스까지 추가해서 리스트의 인덱스를 맞춤
            //    2.DragSourceType에 따라 맞는 enemyList의 dropSOIndex인덱스에 드래그중인 값(dragContainer.soIndex)을 덮어씌우기
            //    3.기존의 dragContainer.soIndex의 값은 디폴트 값으로 변경(DragSourceType에 따라 맞는 enemyList)

            //    B.적so.enemyList or 적배치so.enemyList의 범위안에 있는 디폴트값에 드랍할 경우(dropSOIndex가 범위를 초과하지 않음, dropSOIndex의 값이 디폴트값, dragContainer.soIndex의 값이 있음)
            //    1.DragSourceType에 따라 맞는 enemyList의 dropSOIndex인덱스에 드래그중인 값(dragContainer.soIndex)을 덮어씌우기
            //    2.기존의 dragContainer.soIndex의 값은 디폴트 값으로 변경(DragSourceType에 따라 맞는 enemyList)
            if (dragContainer.soIndex >= 0)
            {
                if (IsEnemyType(dragContainer.type) && IsEnemyType(dropType))
                {
                    var fromList = GetEnemyListByType(progressData, dragContainer.type);
                    var toList = GetEnemyListByType(progressData, dropType);

                    // drop 인덱스가 부족하면 확장
                    while (toList.Count <= dropSOIndex)
                        toList.Add(new EnemyData());

                    if (toList[dropSOIndex].ID == 0)
                    {
                       // EnemyData enemyDataClone = new EnemyData();
                        toList[dropSOIndex] = fromList[dragContainer.soIndex];

                        // 동일 리스트면 단순 이동
                        if (fromList == toList && dragContainer.soIndex != dropSOIndex)
                            fromList[dragContainer.soIndex] = new EnemyData();

                        // 서로 다른 리스트면 원래 자리 초기화
                        else if (fromList != toList)
                            fromList[dragContainer.soIndex] = new EnemyData();

                        Debug.Log("<color=cyan>적 이동 완료!</color>");
                    }
                }
                else if (dragContainer.type == DragSourceType.Weapon)
                {
                    var weaponList = progressData.LoadToInventoryWeaponSO().weaponList;

                    if (dropSOIndex >= weaponList.Count)
                    {
                        // A. 리스트 범위 벗어난 곳에 드롭
                        while (weaponList.Count <= dropSOIndex)
                        {
                            weaponList.Add(new WeaponData()); // 디폴트 값 추가
                        }
                    }

                    if (weaponList[dropSOIndex].ID == 0)
                    {
                        // A 또는 B. 빈칸인 경우 값 덮어쓰기
                        weaponList[dropSOIndex] = weaponList[dragContainer.soIndex];
                        weaponList[dragContainer.soIndex] = new WeaponData();
                        Debug.Log("<color=cyan>무기 빈칸 이동 완료!</color>");
                    }
                }
            }



            shopPanelController.ShopAllReload(); // UI 재로드



            // 시너지 데이터 갱신 및 UI 업데이트
            var synergyManager = GameManager.Instance.LoadGamesynergyManager();

            synergyManager.UpdateSynergies(progressData);

            var synergyCounts = synergyManager.GetSynergyCounts();
            var allSynergies = synergyManager.GetAllSynergiesForUI();

            Debug.Log("[DropZone] 🚨 UpdateSynergyUI 호출 직전!");
            var synergyUI = UIManager.Instance.GetComponentFromPanel<SynergySlotUIController>(UIPanelType.ShopPanel);
            if (synergyUI == null)
            {
                Debug.LogError("[DropZone] ❌ SynergySlotUIController is NULL");
            }
            else
            {
                Debug.Log("[DropZone] ✅ SynergySlotUIController is NOT NULL — 호출 시작");
                synergyUI.UpdateSynergyUI(allSynergies, synergyCounts);
                Debug.Log("[DropZone] 🟢 UpdateSynergyUI 호출 완료!");
            }
            synergyUI?.UpdateSynergyUI(allSynergies, synergyCounts);
            
            // 드래그 성공 사운드 재생
            AudioManager.Instance.PlaySFX(AudioClipType.ItemEquip);
        }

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
