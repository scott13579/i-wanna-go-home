using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static ShopManager;

public class ShopItemLoader
{
    const int minRarity = 1;
    const int maxRarity = 5;

    // 최소/최대 Stage 정의
    const int minStageLevel = 1;
    const int maxStageLevel = 20;

    // 최소/최대 Shop Level 정의
    const int minShopLevel = 1;
    public const int maxShopLevel = 10;

    #region 아이템 & 무기 희귀도 별 최저 최대 확률 설정
    private static readonly Dictionary<int, float> StartProbability_Item = new()
{
    {1, 95f}, {2, 5f}, {3, 0f}, {4, 0f}, {5, 0f}   // 희귀도별 최저 상태 확률
};

    private static readonly Dictionary<int, float> EndProbability_Item = new()
{
    {1, 30f}, {2, 30f}, {3, 20f}, {4, 15f}, {5, 5f}   // 희귀도별 최고 상태 확률
};
    #endregion

    #region 적 희귀도 별 확률 설정
   
    public static readonly float[,] rarityChances = new float[10, 5]
{
    {1f,   0f,   0f,   0f,   0f},   // Lv1
    {1f,   0f,   0f,   0f,   0f},   // Lv2
    {0.75f,0.25f,0f,   0f,   0f},   // Lv3
    {0.55f,0.30f,0.15f,0f,   0f},   // Lv4
    {0.45f,0.33f,0.20f,0.02f,0f},   // Lv5
    {0.30f,0.40f,0.25f,0.05f,0f},   // Lv6
    {0.19f,0.30f,0.40f,0.10f,0.01f},// Lv7
    {0.17f,0.24f,0.32f,0.24f,0.03f},// Lv8
    {0.15f,0.18f,0.25f,0.30f,0.12f},// Lv9
    {0.05f,0.10f,0.20f,0.40f,0.25f} // Lv10
};



    #endregion

    #region 아이템 & 무기 실제 등장 목록 로더
    public static List<(SourceType sourceType, int index)> LoadShopBuyItemList(List<ItemData> itemDatas, List<WeaponData> weaponDatas, int listCount, int currentStage)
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


        LogProbability(currentStage, candidates);

        for (int n = 0; n < listCount; n++)
        {
            var selected = GetWeightedRandom_Item(candidates, currentStage);
           // Debug.Log($"가중치에 따른 랜덤 선택된 타입: {selected.sourceType}, 인덱스: {selected.index}");
            selectedItems.Add((selected.sourceType, selected.index));
        }

        return selectedItems;
    }

    // 후보 리스트에서 확률에 따라 가중치를 계산하여 랜덤으로 선택된 소스 타입과 인덱스를 반환
    private static (SourceType sourceType, int index) GetWeightedRandom_Item(List<(SourceType sourceType, int index, int rarity)> candidates, int currentFloor)
    {
        var finalProbability = CalculateInterpolatedProbability(currentFloor);

        List<float> weights = new();
        float totalWeight = 0f;

        foreach (var candidate in candidates)
        {
            float weight = finalProbability.TryGetValue(candidate.rarity, out var prob) ? prob : 0f;
            weights.Add(weight);
            totalWeight += weight;
        }

        float randomPoint = UnityEngine.Random.Range(0, totalWeight);

        for (int i = 0; i < candidates.Count; i++)
        {
            if (randomPoint < weights[i])
                return (candidates[i].sourceType, candidates[i].index);

            randomPoint -= weights[i];
        }

        return (candidates[0].sourceType, candidates[0].index); // fallback
    }
          
    // 층에 따른 진행도를 기반으로 희귀도별 확률을 선형 보간하여 계산
    private static Dictionary<int, float> CalculateInterpolatedProbability(int currentFloor)
    {
        float floorProgress = (maxStageLevel - currentFloor) / (float)(maxStageLevel - minStageLevel);

        var result = new Dictionary<int, float>();
        for (int rarity = minRarity; rarity <= maxRarity; rarity++)
        {
            result[rarity] = Mathf.Lerp(StartProbability_Item[rarity], EndProbability_Item[rarity], floorProgress);
        }
        return result;
    }

    // 확률 로그 출력
    private static void LogProbability(int currentFloor, List<(SourceType sourceType, int index, int rarity)> candidates)
    {
        var finalProbability = CalculateInterpolatedProbability(currentFloor);

        string log = $"[Floor {currentFloor}] 확률 분포:";

        for (int rarity = maxRarity; rarity >= minRarity; rarity--)
        {
            if (finalProbability.TryGetValue(rarity, out var value))
            {
                string color = rarity switch
                {
                    5 => "Orange",
                    4 => "#D3A1E0",
                    3 => "Cyan",
                    2 => "#90EE90",
                    1 => "White",
                    _ => "#FFFFFF"
                };
                log += $" <color={color}>레어도 {rarity}: {value:F2}%</color>";
            }
        }

        Debug.Log(log);
    }

    #endregion


    #region 적 실제 등장 목록 로더
    public static List<(SourceType sourceType, int index)> LoadShopBuyEnemyList(List<EnemyData> enemyDatasLimit, int listCount, int currentShopLevel)
    {
        List<(SourceType sourceType, int index)> selectedItems = new List<(SourceType sourceType, int index)>();
        List<(SourceType sourceType, int index, int rarity)> candidates = new List<(SourceType, int, int)>();

        for (int i = 0; i < enemyDatasLimit.Count; i++)
        {
            int id = enemyDatasLimit[i].ID;
            int starLevel = enemyDatasLimit[i].Enemy_StarLevel;

            // ID가 0이 아니고, 1성인 경우만 후보로 인정
            if (id != 0 && starLevel == 1)
            {
                candidates.Add((SourceType.Enemy, i, enemyDatasLimit[i].Enemy_Rarity));
            }
        }


        LogProbability_Enemy(currentShopLevel, candidates);

        for (int n = 0; n < listCount; n++)
        {
            if (candidates.Count == 0) break;

            var selected = GetWeightedRandom_Enemy(candidates, currentShopLevel);
           // Debug.Log($"가중치에 따른 랜덤 선택된 적 ID: {enemyDatasLimit[selected.index].ID}");
            selectedItems.Add((selected.sourceType, selected.index));

            candidates.RemoveAll(c => c.sourceType == selected.sourceType && c.index == selected.index);
        }

        return selectedItems;
    }

    static (SourceType sourceType, int index) GetWeightedRandom_Enemy(List<(SourceType sourceType, int index, int rarity)> candidates, int shopLevel)
    {
        // 1. 상점 레벨별 희귀도 확률 계산
        var finalProbability = GetProbabilityFromRarityTable(shopLevel);


        // 2. 후보에서 실제 존재하는 희귀도만 필터링하고 확률을 가중치로 사용
        var weightedCandidates = candidates
        .Where(c => finalProbability.ContainsKey(c.rarity))
        .Select(c => (c.sourceType, c.index, weight: finalProbability[c.rarity]))
        .ToList();

        if (weightedCandidates.Count == 0)
        {
            Debug.LogWarning("후보에 유효한 희귀도가 없습니다.");
            return (SourceType.Enemy, 0); // fallback
        }

        // 3. 전체 가중치 합 계산
        float totalWeight = weightedCandidates.Sum(c => c.weight);
        float rand = UnityEngine.Random.Range(0f, totalWeight);
        float cumulative = 0f;

        // 4. 가중치 기반 랜덤 선택
        foreach (var c in weightedCandidates)
        {
            cumulative += c.weight;
            if (rand < cumulative)
            {
                return (c.sourceType, c.index);
            }
        }

        Debug.LogWarning("예외");
        // 이론상 도달하지 않지만, fallback 처리
        return (weightedCandidates[0].sourceType, weightedCandidates[0].index);
    }

    private static Dictionary<int, float> GetProbabilityFromRarityTable(int shopLevel)
    {
        var result = new Dictionary<int, float>();

        int clampedLevel = Mathf.Clamp(shopLevel, 1, 10); // 1~10 제한
        int levelIndex = clampedLevel - 1;

        for (int rarity = 1; rarity <= 5; rarity++)
        {
            float chance = rarityChances[levelIndex, rarity - 1];
            result[rarity] = chance * 100f; // 기존 확률 방식에 맞게 %로 변환
        }

        return result;
    }

    private static void LogProbability_Enemy(int currentShopLevel, List<(SourceType sourceType, int index, int rarity)> candidates)
    {
        var finalProbability = GetProbabilityFromRarityTable(currentShopLevel);

        string log = $"[Shop Level {currentShopLevel}] 확률 분포:";

        for (int rarity = maxRarity; rarity >= minRarity; rarity--)
        {
            if (finalProbability.TryGetValue(rarity, out var value))
            {
                string color = rarity switch
                {
                    5 => "Orange",
                    4 => "#D3A1E0",
                    3 => "Cyan",
                    2 => "#90EE90",
                    1 => "White",
                    _ => "#FFFFFF"
                };
                log += $" <color={color}>레어도 {rarity}: {value:F2}%</color>";
            }
        }

        Debug.Log(log);
    }



    public static List<int> GetAvailableRaritiesFromChanceTable(int shopLevel)
    {
        List<int> result = new List<int>();
        int clampedLevel = Mathf.Clamp(shopLevel, 1, 10);
        int levelIndex = clampedLevel - 1;

        for (int rarity = 1; rarity <= 5; rarity++)
        {
            float chance = ShopItemLoader.rarityChances[levelIndex, rarity - 1];
            if (chance > 0f)
            {
                result.Add(rarity);
            }
        }

        return result;
    }
    #endregion

    // 희귀도별 최대 확률 제한
    //    private static readonly Dictionary<int, float> MaxProbability = new()
    //{
    //    {1, 100f}, {2, 50f}, {3, 50f}, {4, 30f}, {5, 10f}
    //};


    /* //확률 밀어내기 함수
     private static void AdjustProbabilityOverflow(Dictionary<int, float> probability)
     {
         const int maxIterations = 10;
         int iterations = 0;

         // 1차: 상위 레어도에서 바로 아래로 넘치기
         for (int rarity = 5; rarity >= 1; rarity--)
         {
             if (probability[rarity] > MaxProbability[rarity])
             {
                 float overflow = probability[rarity] - MaxProbability[rarity];
                 probability[rarity] = MaxProbability[rarity];

                 if (rarity - 1 >= minRarity)
                     probability[rarity - 1] += overflow;
             }
         }

         // 2차: 반복 검증
         bool adjusted;
         do
         {
             adjusted = false;

             for (int rarity = 5; rarity >= 1; rarity--)
             {
                 if (probability[rarity] > MaxProbability[rarity])
                 {
                     float overflow = probability[rarity] - MaxProbability[rarity];
                     probability[rarity] = MaxProbability[rarity];

                     if (rarity - 1 >= minRarity)
                     {
                         probability[rarity - 1] += overflow;
                         adjusted = true;
                     }
                 }
             }

             iterations++;
             if (iterations >= maxIterations)
             {
                 Debug.LogError("최대 반복 횟수에 도달했습니다. 확률 분포가 정상적으로 조정되지 않았을 수 있습니다.");
                 break;
             }

         } while (adjusted);
     }*/
}

//private static Dictionary<int, float> CalculateInterpolatedProbabilityByShopLevel(int shopLevel)
//{
//    // 예시: ShopLevel이 1~10이라면 0~1 범위로 정규화
//    float levelProgress = Mathf.Clamp01((shopLevel - minShopLevel) / (float)(maxShopLevel - minShopLevel));

//    var result = new Dictionary<int, float>();
//    for (int rarity = minRarity; rarity <= maxRarity; rarity++)
//    {
//        result[rarity] = Mathf.Lerp(StartProbability_Enemy[rarity], EndProbability_Enemy[rarity], levelProgress);
//    }

//    return result;
//}
