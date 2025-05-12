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
    
    public List<SynergyData> activeSynergies = new ();

    private List<ISynergyEffect> activeEffects = new();
    
    public Dictionary<string, int> GetSynergyCounts()
    {
        return new Dictionary<string, int>(_counts);
    }
    
    public void Initialize()
    {
        synergyEffects["인사팀"] = new AttentionSeekerSynergyEffect();
        // 더 추가 가능
    }

    // Synergy_Name → 유니크 유닛 수
    private Dictionary<string,int> _counts = new Dictionary<string,int>();

    public void UpdateSynergies(GameProgressDataManager gameProgressDataManager)
    {
        // 1) 초기화: 모든 Synergy_Name 키를 0으로 세팅
        _counts.Clear();
        for (int i = 0; i < synergyList.synergyList.Count; i++)
        {
            string name = synergyList.synergyList[i].Synergy_Name;
            if (!_counts.ContainsKey(name))
                _counts.Add(name, 0);
            else
                _counts[name] = 0;
        }
        
        plusEnemyDatas.Clear();
        plusEnemyDatas.AddRange(gameProgressDataManager.LoadToPlacedEnemySO().enemyList);
        plusEnemyDatas.AddRange(gameProgressDataManager.LoadToDefaultEnemyDataSO().enemyList);
        
        // 2) 중복 ID 방지 및 Trait/Type 카운트
        var seenIds = new HashSet<int>();
        for (int i = 0; i < plusEnemyDatas.Count; i++)
        {
            EnemyData e = plusEnemyDatas[i];
            
            if (e.ID < 4000 || e.ID > 4300)
                continue; // 4000~5000 사이가 아니면 함수 종료
            
            if (e.ID >= 4100 && e.ID < 4200)
            {
                e.ID -= 100;
            }
            else if (e.ID >= 4200 && e.ID < 4300)
            {
                e.ID -= 200;
            }
            
            if (!seenIds.Add(e.ID)) 
                continue;
            
            if (_counts.ContainsKey(e.Enemy_Trait))
                _counts[e.Enemy_Trait]++;
            if (_counts.ContainsKey(e.Enemy_Type))
                _counts[e.Enemy_Type]++;
        }

        // 3) 발동 여부와 관계없이—현재 키별 유닛 수 출력
        Debug.Log("=== 현재 시너지 유닛 카운트 ===");
        foreach (KeyValuePair<string,int> kv in _counts)
        {
            Debug.Log(kv.Key + ": " + kv.Value + "개");
        }

        //시너지 적용전 초기화
        ClearAllEffects();
        activeSynergies.Clear();
        // 4) 각 키별로 적용할 최상위 단계 찾고 시너지 적용
        foreach (KeyValuePair<string,int> kv in _counts)
        {
            string key = kv.Key;
            int unitCount = kv.Value;

            SynergyData best = null;
            for (int j = 0; j < synergyList.synergyList.Count; j++)
            {
                SynergyData syn = synergyList.synergyList[j];
                if (syn.Synergy_Name != key) 
                    continue;

                // 조건 충족 & 더 높은 임계치인 경우 갱신
                if (unitCount >= syn.Synergy_Unit_Count)
                {
                    if (best == null || syn.Synergy_Unit_Count > best.Synergy_Unit_Count)
                        best = syn;
                }
            }

            // 적용할 단계가 있으면 효과 호출 및 리스트에 추가
            if (best != null)
            {
                activeSynergies.Add(best);
            }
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
            Debug.Log($"🧩 시너지 이름: {synergy.Synergy_Name} | " +
                      $"유닛 수: {synergy.Synergy_Unit_Count} | " +
                      $"적 효과: {synergy.Synergy_Effect_On_Enemy} | " +
                      $"플레이어 효과: {synergy.Synergy_Effect_On_Player}");
        }

        Debug.Log("======================================");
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