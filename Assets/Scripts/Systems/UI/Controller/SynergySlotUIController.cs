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
    [SerializeField] private GameObject synergyDividerPrefab; // 시너지 단계 구분선
    [SerializeField] private Transform slotParent;

    private readonly List<GameObject> spawnedSlots = new();
    // 전체 시너지 목록(allSynergies), 현재 유닛 수(counts)를 기반으로 UI 표시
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

        // 단계별로 그룹핑
        var groupedByStage = new Dictionary<int, List<(string name, int count, List<SynergyData> levels)>>();

        foreach (var kv in synergyCounts)
        {
            string name = kv.Key;
            int count = kv.Value;

            if (!synergyGroups.TryGetValue(name, out var levels)) continue;

            int stage = GetSynergyStage(levels, count);

            if (!groupedByStage.ContainsKey(stage))
                groupedByStage[stage] = new();

            groupedByStage[stage].Add((name, count, levels));
        }

        // 높은 단계부터 순서대로 출력 (3 → 2 → 1 → 0)
        var sortedStages = groupedByStage.OrderByDescending(kvp => kvp.Key).ToList();

        for (int i = 0; i < sortedStages.Count; i++)
        {
            int stage = sortedStages[i].Key;
            var entries = sortedStages[i].Value;

            // 첫 그룹이 아닌 경우에만 구분선 생성
            if (i != 0 && synergyDividerPrefab != null)
            {
                var divider = Instantiate(synergyDividerPrefab, slotParent);
                spawnedSlots.Add(divider);
            }

            foreach (var (synergyName, currentCount, levels) in entries)
            {
                if (levels == null || !levels.Any())
                    continue;

                var nextLevel = levels.FirstOrDefault(l => currentCount < l.Synergy_Unit_Count);
                int requiredCount = nextLevel != null
                    ? nextLevel.Synergy_Unit_Count
                    : levels.Last().Synergy_Unit_Count;

                var synergyDataForIcon = levels.Last(); // 가장 높은 레벨 기준
                Sprite icon = LoadSynergyIconFromID(synergyDataForIcon.ID);

                GameObject go = Instantiate(synergySlotPrefab, slotParent);
                var slotUI = go.GetComponent<SynergySlotCell>();
                slotUI.SetCell(synergyName, currentCount, requiredCount, icon, stage);
                spawnedSlots.Add(go);
            }
        }
    }


    private int GetSynergyStage(List<SynergyData> levels, int currentCount)
    {
        int stage = 0;
        foreach (var level in levels.OrderBy(s => s.Synergy_Unit_Count))
        {
            if (currentCount >= level.Synergy_Unit_Count)
                stage++;
        }
        return stage;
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
    
    private void OnEnable()
    {
        if (GameManager.Instance == null)
            return;

        var synergyManager = GameManager.Instance.LoadGamesynergyManager();
        var progressData = GameManager.Instance.LoadGameProgressDataManager();

        if (synergyManager == null || progressData == null)
            return;
        
        synergyManager.UpdateSynergies(progressData);

        var synergyCounts = synergyManager.GetSynergyCounts();
        var allSynergies = synergyManager.GetAllSynergiesForUI();

        UpdateSynergyUI(allSynergies, synergyCounts);
        Debug.Log("GamePanel 시너지 UI 초기화");
    }
    
    public void ForceRefreshSynergyUI()
    {
        var synergyManager = GameManager.Instance?.LoadGamesynergyManager();
        var progressData = GameManager.Instance?.LoadGameProgressDataManager();

        if (synergyManager == null || progressData == null) return;

        synergyManager.UpdateSynergies(progressData);

        var synergyCounts = synergyManager.GetSynergyCounts();
        var allSynergies = synergyManager.GetAllSynergiesForUI();

        UpdateSynergyUI(allSynergies, synergyCounts);
    }

}
