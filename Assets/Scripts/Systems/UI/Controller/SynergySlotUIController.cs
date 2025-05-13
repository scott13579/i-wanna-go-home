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
        Debug.Log($"[SynergySlotUI] ✅ 함수 진입 성공! 오브젝트 이름: {gameObject.name}");

        // 전달된 synergyCounts 키 출력 (한글인지 확인용)
        Debug.Log($"[Check] synergyCounts 키 목록:");
        foreach (var kv in synergyCounts)
        {
            Debug.Log($"[Check] synergyCounts 키: {kv.Key} → 값: {kv.Value}");
        }

        // 전달된 전체 SynergyData 목록 확인
        Debug.Log($"[SynergySlotUI] 🔍 allSynergies.Count = {allSynergies.Count}");
        foreach (var syn in allSynergies)
        {
            Debug.Log($"[SynergySlotUI] SynergyData: {syn.Synergy_Name}, 조건: {syn.Synergy_Unit_Count}");
        }

        // 기존 슬롯 제거
        foreach (var slot in spawnedSlots)
            Destroy(slot);
        spawnedSlots.Clear();

        // 시너지들을 그룹화하여 정렬 (Synergy_Name 기준)
        var synergyGroups = allSynergies
            .GroupBy(s => s.Synergy_Name)
            .ToDictionary(g => g.Key, g => g.OrderBy(s => s.Synergy_Unit_Count).ToList());

        Debug.Log($"[SynergySlotUI] 🔍 Grouping 완료됨. 그룹 수: {synergyGroups.Count}");

        foreach (var kv in synergyCounts
                     .Where(kv => kv.Value >= 1)
                     .OrderByDescending(kv => kv.Value)
                     .ThenBy(kv => kv.Key))
        {
            string synergyName = kv.Key;
            int currentCount = kv.Value;

            if (!synergyGroups.TryGetValue(synergyName, out var levels))
            {
                Debug.LogWarning($"[SynergySlotUI] ⚠ {synergyName}에 해당하는 시너지 조건을 찾을 수 없습니다.");
                continue;
            }

            Debug.Log($"[SynergySlotUI] {synergyName} → levels.Count: {levels.Count}");
            if (levels == null || !levels.Any())
            {
                Debug.LogError($"[SynergySlotUI] ❌ {synergyName}의 조건 리스트(levels)가 비어 있음!");
                continue;
            }

            var nextLevel = levels.FirstOrDefault(l => currentCount < l.Synergy_Unit_Count);
            int requiredCount = nextLevel != null
                ? nextLevel.Synergy_Unit_Count
                : levels.Last().Synergy_Unit_Count;

            Debug.Log($"[SynergySlotUI] 🎯 슬롯 생성 준비: {synergyName} - 현재: {currentCount}, 다음 조건: {requiredCount}");

            GameObject go = Instantiate(synergySlotPrefab, slotParent);
            var slotUI = go.GetComponent<SynergySlotCell>();
            slotUI.SetCell(synergyName, currentCount, requiredCount);
            spawnedSlots.Add(go);

            Debug.Log($"[SynergySlotUI] 🟢 슬롯 생성 완료: {synergyName}");
        }
    }
}
