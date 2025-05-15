// SynergySlotUIController.cs
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum SynergyType
{
    AttentionSeeker, 
    Brawler, 
    HRTeam,
    LegalTeam, 
    // 필요시 추가
}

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
            var synergyDataForIcon = levels.Last(); // 가장 높은 레벨 기준
            Sprite icon = LoadSynergyIconFromID(synergyDataForIcon.ID);

            GameObject go = Instantiate(synergySlotPrefab, slotParent);
            var slotUI = go.GetComponent<SynergySlotCell>();
            slotUI.SetCell(synergyName, currentCount, requiredCount, icon);
            spawnedSlots.Add(go);
        }
    }

    // ID → Enum 변환
    SynergyType? ConvertIdToSynergyType(int id)
    {
        if (System.Enum.IsDefined(typeof(SynergyType), id))
            return (SynergyType)id;
        else
            return null;
    }
    
    private static readonly Dictionary<int, SynergyType> idToTypeMap = new()
    {
        { 6011, SynergyType.AttentionSeeker },
        { 6012, SynergyType.AttentionSeeker },
        { 6013, SynergyType.AttentionSeeker },

        { 6008, SynergyType.Brawler },
        { 6009, SynergyType.Brawler },
        { 6010, SynergyType.Brawler },

        { 6001, SynergyType.HRTeam },
        { 6002, SynergyType.HRTeam },
        { 6003, SynergyType.HRTeam },

        { 6004, SynergyType.LegalTeam },
        { 6005, SynergyType.LegalTeam },
        { 6006, SynergyType.LegalTeam },
        { 6007, SynergyType.LegalTeam },
    };

    
    Sprite LoadSynergyIconFromID(int id)
    {
        if (idToTypeMap.TryGetValue(id, out SynergyType type))
        {
            return Resources.Load<Sprite>($"Sprites/SynergyIcons/{type}");
        }
        else
        {
            Debug.LogWarning($"[SynergyUI] Unknown ID {id} for synergy icon.");
            return null;
        }
    }

}