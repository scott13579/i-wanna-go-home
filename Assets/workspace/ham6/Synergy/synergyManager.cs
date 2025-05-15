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

    public void Initialize()
    {
        // ✅ 한글 이름 기준으로 시너지 효과 
        synergyEffects["관종"] = new AttentionSeekerSynergyEffect(); // 예시
        // 추가 시 synergyEffects["법무팀"] = new XXXSynergyEffect(); 등
    }

    public ISynergyEffect GetSynergyEffect(string synergyName)
    {
        return synergyEffects["synergyName"]; // 예시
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
        //plusEnemyDatas.AddRange(gameProgressDataManager.LoadToPlacedEnemySO().enemyList);
        //plusEnemyDatas.AddRange(gameProgressDataManager.LoadToDefaultEnemyDataSO().enemyList);

        foreach (var enemy in gameProgressDataManager.LoadToPlacedEnemySO().enemyList)
            plusEnemyDatas.Add(new EnemyData(enemy));

        foreach (var enemy in gameProgressDataManager.LoadToDefaultEnemyDataSO().enemyList)
            plusEnemyDatas.Add(new EnemyData(enemy));

        // 2) 중복 ID 제거 및 Trait/Type 카운트
        var seenIds = new HashSet<int>();
        foreach (var e in plusEnemyDatas)
        {
            if (e.ID < 4000 || e.ID > 4300)
                continue;

            int adjustedId = e.ID;
            if (adjustedId >= 4100 && adjustedId < 4200) adjustedId -= 100;
            else if (adjustedId >= 4200 && adjustedId < 4300) adjustedId -= 200;

            if (!seenIds.Add(adjustedId)) continue;

            //Trait와 Type을 그대로 시너지 이름으로 사용 (한글 기준)
            if (_counts.ContainsKey(e.Enemy_Trait))
                _counts[e.Enemy_Trait]++;

            if (_counts.ContainsKey(e.Enemy_Type))
                _counts[e.Enemy_Type]++;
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
        //LogSynergies();
        //LogActiveSynergies();
    }

    public void LogActiveSynergies()
    {
        if (activeSynergies == null || activeSynergies.Count == 0)
        {
            Debug.Log("현재 발동 중인 시너지가 없습니다.");
            return;
        }

        Debug.Log("=== 현재 발동 중인 시너지 목록 ===");
        foreach (var synergy in activeSynergies)
        {
            Debug.Log($"{synergy.Synergy_Name} | 조건: {synergy.Synergy_Unit_Count} | 효과: {synergy.Synergy_Effect_On_Player}");
        }
        Debug.Log("===================================");
    }

    public void LogSynergies()
    {
        Debug.Log("=== 현재 소유중인 시너지 목록 ===");
        foreach (var synergy in _counts)
        {
            Debug.Log($"{synergy.Key}, {synergy.Value}개 있음");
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
