using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static ShopManager;

public class ShopItemLoader
{
    const int minRarity = 1;
    const int maxRarity = 5;

    private static readonly Dictionary<int, float> StartProbability = new()
{
    {1, 95f}, {2, 5f}, {3, 0f}, {4, 0f}, {5, 0f}   // 희귀도별 20층 확률
};

    private static readonly Dictionary<int, float> EndProbability = new()
{
    {1, 30f}, {2, 30f}, {3, 20f}, {4, 15f}, {5, 5f}   // 희귀도별 1층 확률
};



    // 확률 로그를 출력했는지 여부를 추적할 변수
    private static HashSet<int> printedStages = new HashSet<int>();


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

        // 층별로 한 번만 로그 출력하도록 처리
        if (!printedStages.Contains(currentStage))
        {
            printedStages.Add(currentStage);
            LogProbability(currentStage, candidates);
        }

        for (int n = 0; n < listCount; n++)
        {
            var selected = GetWeightedRandom_Item(candidates, currentStage);
            Debug.Log($"가중치에 따른 랜덤 선택된 타입: {selected.sourceType}, 인덱스: {selected.index}");
            selectedItems.Add((selected.sourceType, selected.index));
        }

        return selectedItems;
    }

    public static List<(SourceType sourceType, int index)> LoadShopBuyEnemyList(List<EnemyData> enemyDatasLimit, int listCount, int currentShopLevel)
    {
        List<(SourceType sourceType, int index)> selectedItems = new List<(SourceType sourceType, int index)>();
        List<(SourceType sourceType, int index, int rarity)> candidates = new List<(SourceType, int, int)>();

        for (int i = 0; i < enemyDatasLimit.Count; i++)
        {
            candidates.Add((SourceType.Enemy, i, enemyDatasLimit[i].Enemy_Rarity));
        }

        // 층별로 한 번만 로그 출력하도록 처리
        if (!printedStages.Contains(currentShopLevel))
        {
            printedStages.Add(currentShopLevel);
            LogProbability_Enemy(currentShopLevel, candidates);
        }

        for (int n = 0; n < listCount; n++)
        {
            var selected = GetWeightedRandom_Enemy(candidates, currentShopLevel);
            Debug.Log($"가중치에 따른 랜덤 선택된 적 ID: {enemyDatasLimit[selected.index].ID}");
            selectedItems.Add((selected.sourceType, selected.index));
        }

        return selectedItems;
    }


   
    

    // 후보 리스트에서 확률에 따라 가중치를 계산하여 랜덤으로 선택된 소스 타입과 인덱스를 반환
    private static (SourceType sourceType, int index) GetWeightedRandom_Item(List<(SourceType sourceType, int index, int rarity)> candidates, int currentFloor)
    {
        var finalProbability = CalculateAdjustedProbability(currentFloor);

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

    // 주어진 층에 대한 선형 보간 확률 값을 반환
    private static Dictionary<int, float> CalculateAdjustedProbability(int currentFloor)
    {
        var finalProbability = CalculateInterpolatedProbability(currentFloor);
        //AdjustProbabilityOverflow(finalProbability);
        return finalProbability;
    }
      
    // 층에 따른 진행도를 기반으로 희귀도별 확률을 선형 보간하여 계산
    private static Dictionary<int, float> CalculateInterpolatedProbability(int currentFloor)
    {
        float floorProgress = Mathf.Pow((20 - currentFloor) / 19f, 1f); // Curve power = 1

        var result = new Dictionary<int, float>();
        for (int rarity = minRarity; rarity <= maxRarity; rarity++)
        {
            result[rarity] = Mathf.Lerp(StartProbability[rarity], EndProbability[rarity], floorProgress);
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





    static (SourceType sourceType, int index) GetWeightedRandom_Enemy(List<(SourceType sourceType, int index, int rarity)> candidates, int shopLevel)
    {
        // 1. 상점 레벨별 희귀도 가중치 테이블 (임의 예시)
        Dictionary<int, int> rarityWeights;
        switch (shopLevel)
        {
            case <= 1: rarityWeights = new() { { 1, 100 } }; break;
            case <= 3: rarityWeights = new() { { 1, 70 }, { 2, 30 } }; break;
            case <= 5: rarityWeights = new() { { 1, 50 }, { 2, 30 }, { 3, 20 } }; break;
            default: rarityWeights = new() { { 1, 40 }, { 2, 30 }, { 3, 20 }, { 4, 10 } }; break;
        }

        // 2. 후보에서 실제 존재하는 희귀도만 필터링
        var weightedCandidates = candidates
            .Where(c => rarityWeights.ContainsKey(c.rarity))
            .Select(c => (c.sourceType, c.index, weight: rarityWeights[c.rarity]))
            .ToList();

        if (weightedCandidates.Count == 0)
        {
            Debug.LogWarning("후보에 유효한 희귀도가 없습니다.");
            return (SourceType.Enemy, 0); // fallback
        }

        // 3. 전체 가중치 합 계산
        int totalWeight = weightedCandidates.Sum(c => c.weight);
        int rand = UnityEngine.Random.Range(0, totalWeight);
        int cumulative = 0;

        // 4. 가중치 기반 랜덤 선택
        foreach (var c in weightedCandidates)
        {
            cumulative += c.weight;
            if (rand < cumulative)
            {
                return (c.sourceType, c.index);
            }
        }

        // 이론상 도달하지 않지만, fallback 처리
        return (weightedCandidates[0].sourceType, weightedCandidates[0].index);
    }


    private static void LogProbability_Enemy(int currentShopLevel, List<(SourceType sourceType, int index, int rarity)> candidates)
    {
        var finalProbability = CalculateInterpolatedProbabilityByShopLevel(currentShopLevel); // 이 함수도 shop level 기준으로 작동해야 함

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

    // 최소/최대 Shop Level 정의
    const int minShopLevel = 1;
    const int maxShopLevel = 10;
    private static Dictionary<int, float> CalculateInterpolatedProbabilityByShopLevel(int shopLevel)
    {
        // 예시: ShopLevel이 1~10이라면 0~1 범위로 정규화
        float levelProgress = Mathf.Clamp01((shopLevel - minShopLevel) / (float)(maxShopLevel - minShopLevel));

        var result = new Dictionary<int, float>();
        for (int rarity = minRarity; rarity <= maxRarity; rarity++)
        {
            result[rarity] = Mathf.Lerp(StartProbability[rarity], EndProbability[rarity], levelProgress);
        }

        return result;
    }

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
