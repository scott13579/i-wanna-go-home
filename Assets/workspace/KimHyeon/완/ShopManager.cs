using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static ShopManager;

public class ShopManager : MonoBehaviour
{
    public int currentStage { get; set; }

    GameProgressDataManager currentGameProgressDataManager; // 이번 회차 데이터를 참조할 변수

    ShopPanelController shopPanelController;

 
    public void Init(ShopPanelController shopPanelController, int stageLevel)
    {
        this.shopPanelController = shopPanelController;
        currentStage = stageLevel;


        LoadBaseShopLists(); // 등장 가능 목록 설정
        LoadShopBuyItemList(shopPanelController.GetItemCellLength()); // 실제 등장할 목록 설정
        LoadShopBuyEnemyList(shopPanelController.GetEnemyCellLength()); // 실제 등장할 목록 설정

        this.shopPanelController.Init(this);
    }


    public void ShopOpen(GameProgressDataManager gameProgressDataManager)
    {
        currentGameProgressDataManager = gameProgressDataManager;

        // 상점 패널 열기        
        if (shopPanelController != null)
            shopPanelController.Open();


        // currentGameProgressData에 따라 자원, 현재 정보 표기
        // 상점 레벨에 따라 품목 결정
    }

    public void ShopClose()
    {
        // 상점 패널 닫기
        if (shopPanelController != null)
            shopPanelController.Close();

        GameManager.Instance.CloseShop();
    }




    #region 상점 패널 로드 관련

    // 정적 SO에서 아이템, 무기, 적 리스트 현재 스테이지에 맞춰서 로드하는 함수 -> 정적 SO에 접근해서 등록해야함
    [Header("상점 구매 가능 목록에 나올 수 있는 목록")]
    public List<ItemData> itemDatas = new List<ItemData>();
    public List<WeaponData> weaponDatas = new List<WeaponData>();
    public List<EnemyData> enemyDatas = new List<EnemyData>();
    public enum ShopDataType { Item, Enemy } // 패널 선택용
    public enum SourceType { Item, Weapon, Enemy } // 저장 타입 구분용

    // 실제 등장 가능 목록 타입과 인덱스
    public List<(SourceType sourceType, int index)> selectedShowItemsList;
    public List<(SourceType sourceType, int index)> selectedShowEnemysList;

    // 동적 SO에서 무기, 아이템, 적, 적배치 로드하는 함수 -> 접근가능하게만?



    // 층수별 허용 레어도 규칙 - n층부터 n층까지 등장 가능한 키값(아이템=레어도)
    Dictionary<Func<int, bool>, List<int>> floorRarityRules = new Dictionary<Func<int, bool>, List<int>>()
{
    { floor => floor >= 20, new List<int> { 1 } },
    { floor => floor >= 16 && floor <= 19, new List<int> { 1, 2 } },
    { floor => floor >= 13 && floor <= 15, new List<int> { 1, 2, 3 } },
    // 추가 규칙 추가 작성 가능
};

    

    void LoadBaseShopLists() // 구매 가능 목록 리스트 로드
    {
        // 현재 층수에 맞는 레어도 찾기
        List<int> allowedRarities = new List<int>();
        foreach (var rule in floorRarityRules)
        {
            Debug.Log($"Checking floor rule for stage {currentStage}: " +
              $"Key result = {rule.Key(currentStage)}, " +
              $"Value (allowed rarities) = {string.Join(", ", rule.Value)}");

            if (rule.Key(currentStage))
            {
                allowedRarities = rule.Value;
                break;
            }
        }

        if (allowedRarities.Count == 0)
        {
            Debug.LogWarning($"No rarity rule matched for floor {currentStage}");
        }

        Debug.Log($"아이템 등장 가능 목록 원본 개수: {DataManager.Instance.SoContainer.itemData.itemList.Count}");
        // 레어도 조건에 맞는 것들만 추가
        itemDatas = DataManager.Instance.SoContainer.itemData.itemList
             .Where(item => allowedRarities.Contains(item.Item_Rarity))
             .ToList();
        Debug.Log($"아이템 등장 가능 목록 개수: {itemDatas.Count}");

        weaponDatas = DataManager.Instance.SoContainer.weaponData.weaponList
             .Where(weapon => allowedRarities.Contains(weapon.Weapon_Rarity))
             .ToList();
        Debug.Log($"무기 등장 가능 목록 개수: {weaponDatas.Count}");


        enemyDatas = DataManager.Instance.SoContainer.enemyData.enemyList
             .Where(enemy => allowedRarities.Contains(enemy.Enemy_Rarity))
             .ToList();
        Debug.Log($"적 등장 가능 목록 개수: {enemyDatas.Count}");

    }


    public void LoadShopBuyItemList(int listCount)
    {
        List<(SourceType sourceType, int index)> selectedItems = new List<(SourceType sourceType, int index)>();
        List<(SourceType sourceType, int index, int rarity)> candidates = new List<(SourceType, int, int)>();

        for (int i = 0; i < itemDatas.Count; i++)
        {
            candidates.Add((SourceType.Item, i, itemDatas[i].Item_Rarity));
        }
        for (int i = 0; i < weaponDatas.Count; i++)
        {
            candidates.Add((SourceType.Weapon, i, weaponDatas[i].Weapon_Rarity));
        }

        for (int n = 0; n < listCount; n++)
        {
            var selected = GetWeightedRandom(candidates, currentStage);
            selectedItems.Add((selected.sourceType, selected.index));
        }

        selectedShowItemsList = selectedItems;
        Debug.Log($"아이템 패널 실제 등장 개수: {selectedShowItemsList.Count}");
    }

    public void LoadShopBuyEnemyList(int listCount)
    {
        List<(SourceType sourceType, int index)> selectedItems = new List<(SourceType sourceType, int index)>();
        List<(SourceType sourceType, int index, int rarity)> candidates = new List<(SourceType, int, int)>();

        for (int i = 0; i < enemyDatas.Count; i++)
        {
            candidates.Add((SourceType.Enemy, i, enemyDatas[i].Enemy_Rarity));
        }

        for (int n = 0; n < listCount; n++)
        {
            var selected = GetWeightedRandom(candidates, currentStage);
            selectedItems.Add((selected.sourceType, selected.index));
        }

        selectedShowEnemysList = selectedItems;
        Debug.Log($"적 패널 실제 등장 개수: {selectedShowEnemysList.Count}");
    }

    private (SourceType sourceType, int index) GetWeightedRandom(List<(SourceType sourceType, int index, int rarity)> candidates, int currentFloor)
    {
        // 1. 레어도 최대 확률 설정
        Dictionary<int, float> maxProbability = new Dictionary<int, float>()
    {
        {1, 100f},
        {2, 50f},
        {3, 50f},
        {4, 30f},
        {5, 10f},
    };

        // 2. 층에 따른 기본 진행도 (0 ~ 1)
        float rawProgress = (20 - currentFloor) / 19f;

        // 3. 진행도 커브 조정 (곡선 세기 설정)
        float curvePower = 1.5f; // <= 이 숫자만 조정하면 됨!
        float floorProgress = Mathf.Pow(rawProgress, curvePower);
        // curvePower > 1 : 후반에 급격히 확률 증가
        // curvePower < 1 : 초반부터 빠르게 확률 증가
        // curvePower == 1 : 선형(linear)

        // 4. 기본 기대 확률 설정
        Dictionary<int, float> expectedProbability = new Dictionary<int, float>();
        for (int rarity = 1; rarity <= 5; rarity++)
        {
            expectedProbability[rarity] = floorProgress * rarity * 10f;
        }

        // 5. 최대치 보정 + 초과분을 아래로 밀기
        Dictionary<int, float> finalProbability = new Dictionary<int, float>(expectedProbability);

        for (int rarity = 5; rarity >= 1; rarity--)
        {
            if (finalProbability[rarity] > maxProbability[rarity])
            {
                float overflow = finalProbability[rarity] - maxProbability[rarity];
                finalProbability[rarity] = maxProbability[rarity];

                if (rarity - 1 >= 1)
                    finalProbability[rarity - 1] += overflow;
            }
        }

        // 6. 디버그 출력 (현재 층수의 레어도별 확률 상태)
#if UNITY_EDITOR
        Debug.Log($"[Floor {currentFloor}] 확률 분포:");
        for (int rarity = 5; rarity >= 1; rarity--)
        {
            if (finalProbability.ContainsKey(rarity))
            {
                Debug.Log($" - 레어도 {rarity}: {finalProbability[rarity]:F2}%");
            }
        }
#endif

        // 7. 각 후보별 최종 weight 설정
        List<float> weights = new List<float>();
        float totalWeight = 0f;

        foreach (var candidate in candidates)
        {
            int rarity = candidate.rarity;
            float weight = finalProbability.ContainsKey(rarity) ? finalProbability[rarity] : 0f;
            weights.Add(weight);
            totalWeight += weight;
        }

        // 8. 랜덤 추첨
        float randomPoint = UnityEngine.Random.Range(0, totalWeight);

        for (int i = 0; i < candidates.Count; i++)
        {
            if (randomPoint < weights[i])
            {
                return (candidates[i].sourceType, candidates[i].index);
            }
            else
            {
                randomPoint -= weights[i];
            }
        }

        // 예외 처리 (이건 거의 발생 안 함)
        return (candidates[0].sourceType, candidates[0].index);
    }



    //public List<(SourceType sourceType, int index)> LoadShopBuyList(ShopDataType shopDataType, int listCount)
    //{
    //    List<(SourceType sourceType, int index)> selectedItems = new List<(SourceType sourceType, int index)>();

    //    if (shopDataType == ShopDataType.Item) // 아이템 패널 목록 
    //    {
    //        int totalCount = itemDatas.Count + weaponDatas.Count;

    //        for (int i = 0; i < listCount; i++)
    //        {
    //            int randomIndex = UnityEngine.Random.Range(0, totalCount);

    //            if (randomIndex < itemDatas.Count)
    //            {
    //                selectedItems.Add((SourceType.Item, randomIndex));
    //            }
    //            else
    //            {
    //                selectedItems.Add((SourceType.Weapon, randomIndex - itemDatas.Count));
    //            }
    //        }
    //    }
    //    else if (shopDataType == ShopDataType.Enemy)
    //    {
    //        for (int i = 0; i < listCount; i++)
    //        {
    //            int randomIndex = UnityEngine.Random.Range(0, enemyDatas.Count);
    //            selectedItems.Add((SourceType.Enemy, randomIndex));
    //        }
    //    }

    //    return selectedItems;
    //}


    #endregion




    // TODO 구매등으로 인한 currentGameProgressData 값 수정 함수 추가

    // 무기/아이템 구매 및 판매, 적 구매 및 판매, 무기 장착 및 적 배치, 팝업등 관리
}
