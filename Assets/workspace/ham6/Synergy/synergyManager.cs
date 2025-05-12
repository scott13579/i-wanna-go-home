// synergyManager.cs
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class synergyManager
{
    [Header("정의된 시너지 리스트")]
    public SynergyDataSO synergyList;

    [Header("현재 배치된 몬스터 리스트")]
    List<EnemyData> plusEnemyDatas = new ();

    private Dictionary<string, ISynergyEffect> synergyEffects = new();
    private Dictionary<string, int> _counts = new Dictionary<string, int>();

    public List<SynergyData> activeSynergies = new ();
    private List<ISynergyEffect> activeEffects = new();

    // ✅ Trait/Type → 시너지 이름 매핑 테이블
    private readonly Dictionary<string, string> traitToSynergyMap = new()
    {
        { "관중", "AttentionSeeker" },
        { "싸움꾼", "Brawler" },
        { "법무팀", "LegalTeam" },
        { "인사팀", "HRTeam" }
    };

    public void Initialize()
    {
        synergyEffects["HRTeam"] = new AttentionSeekerSynergyEffect(); // 예시
        // 추가 시 synergyEffects["LegalTeam"] = new XXXSynergyEffect(); 등
    }

    public Dictionary<string, int> GetSynergyCounts()
    {
        return new Dictionary<string, int>(_counts);
    }

    public void UpdateSynergies(GameProgressDataManager gameProgressDataManager)
    {
        // 1) 초기화
        _counts.Clear();
        foreach (var synergy in synergyList.synergyList)
        {
            if (!_counts.ContainsKey(synergy.Synergy_Name))
                _counts.Add(synergy.Synergy_Name, 0);
        }

        plusEnemyDatas.Clear();
        plusEnemyDatas.AddRange(gameProgressDataManager.LoadToPlacedEnemySO().enemyList);
        plusEnemyDatas.AddRange(gameProgressDataManager.LoadToDefaultEnemyDataSO().enemyList);

        Debug.Log("=== 배치된 적 리스트 ===");
        foreach (var e in plusEnemyDatas)
        {
            Debug.Log($"[적] ID: {e.ID}, 이름: {e.Enemy_Name}, Trait: {e.Enemy_Trait}, Type: {e.Enemy_Type}");
        }

        // 2) 중복 ID 제거 및 Trait/Type 매핑 카운트
        var seenIds = new HashSet<int>();
        foreach (var e in plusEnemyDatas)
        {
            if (e.ID < 4000 || e.ID > 4300)
                continue;

            if (e.ID >= 4100 && e.ID < 4200) e.ID -= 100;
            else if (e.ID >= 4200 && e.ID < 4300) e.ID -= 200;

            if (!seenIds.Add(e.ID)) continue;

            // ✅ Trait 매핑
            if (traitToSynergyMap.TryGetValue(e.Enemy_Trait, out string traitMapped))
            {
                if (_counts.ContainsKey(traitMapped))
                    _counts[traitMapped]++;
            }

            // ✅ Type 매핑
            if (traitToSynergyMap.TryGetValue(e.Enemy_Type, out string typeMapped))
            {
                if (_counts.ContainsKey(typeMapped))
                    _counts[typeMapped]++;
            }
        }

        Debug.Log("=== 현재 시너지 유닛 카운트 ===");
        foreach (var kv in _counts)
        {
            Debug.Log($"[시너지 카운트] {kv.Key}: {kv.Value}개");
        }

        // 3) 시너지 효과 적용
        ClearAllEffects();
        activeSynergies.Clear();

        foreach (var kv in _counts)
        {
            string key = kv.Key;
            int unitCount = kv.Value;

            SynergyData best = null;
            foreach (var syn in synergyList.synergyList)
            {
                if (syn.Synergy_Name != key) continue;
                if (unitCount >= syn.Synergy_Unit_Count)
                {
                    if (best == null || syn.Synergy_Unit_Count > best.Synergy_Unit_Count)
                        best = syn;
                }
            }

            if (best != null)
                activeSynergies.Add(best);
        }

        LogActiveSynergies();
    }

    public void LogActiveSynergies()
    {
        if (activeSynergies == null || activeSynergies.Count == 0)
        {
            Debug.Log("🔍 현재 발동 중인 시너지가 없습니다.");
            return;
        }

        Debug.Log("=== 🔥 현재 발동 중인 시너지 목록 ===");
        foreach (var synergy in activeSynergies)
        {
            Debug.Log($"🧩 {synergy.Synergy_Name} | 조건: {synergy.Synergy_Unit_Count} | 효과: {synergy.Synergy_Effect_On_Player}");
        }
        Debug.Log("===================================");
    }

    public List<SynergyData> GetAllSynergiesForUI()
    {
        return synergyList.synergyList;
    }

    public bool TryGetSynergyEffect(string synergyName, out ISynergyEffect effect)
    {
        return synergyEffects.TryGetValue(synergyName, out effect);
    }

    public void ClearAllEffects()
    {
        foreach (var effect in activeEffects)
        {
            effect.Clear();
        }
        activeEffects.Clear();
    }
}
