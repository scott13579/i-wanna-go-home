// SynergySlotUIController.cs
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SynergySlotUIController : MonoBehaviour
{
    [SerializeField] private GameObject synergySlotPrefab;
    [SerializeField] private Transform slotParent;

    private readonly List<GameObject> spawnedSlots = new();

    // 🔹 전체 시너지 목록(allSynergies), 현재 유닛 수(counts)를 기반으로 UI 표시
    public void UpdateSynergyUI(List<SynergyData> allSynergies, Dictionary<string, int> synergyCounts)
    {
        // 기존 슬롯 제거
        foreach (var slot in spawnedSlots)
            Destroy(slot);
        spawnedSlots.Clear();

        // 시너지들을 그룹화하여 정렬 (Synergy_Name 기준)
        var synergyGroups = allSynergies
            .GroupBy(s => s.Synergy_Name)
            .ToDictionary(g => g.Key, g => g.OrderBy(s => s.Synergy_Unit_Count).ToList());

        foreach (var kv in synergyCounts
                     .Where(kv => kv.Value >= 1)
                     .OrderByDescending(kv => kv.Value)
                     .ThenBy(kv => kv.Key))
        {
            string synergyName = kv.Key;
            int currentCount = kv.Value;

            if (!synergyGroups.TryGetValue(synergyName, out var levels))
                continue;

            if (levels == null || !levels.Any())
                continue;

            var nextLevel = levels.FirstOrDefault(l => currentCount < l.Synergy_Unit_Count);
            int requiredCount = nextLevel != null
                ? nextLevel.Synergy_Unit_Count
                : levels.Last().Synergy_Unit_Count;

            // 슬롯 생성
            GameObject go = Instantiate(synergySlotPrefab, slotParent);
            var slotUI = go.GetComponent<SynergySlotCell>();
            slotUI.SetCell(synergyName, currentCount, requiredCount);
            spawnedSlots.Add(go);
        }
    }
}