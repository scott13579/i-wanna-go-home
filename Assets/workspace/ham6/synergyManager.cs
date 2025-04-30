using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class synergyManager
{
    /*[Header("프로젝트에 정의된 시너지 리스트")]
    public SynergyDataSO synergyList;
    
    [Header("현재 필드에 배치된 몬스터 리스트")]
    public List<EnemyData> plusEnemyDatas;
    
    private Dictionary<string,int> _counts = new Dictionary<string,int>();

    void UpdateSynergies()
    {
        _counts.Clear();
        foreach (var syn in synergyList.synergyList)
            _counts[syn.Synergy_Name] = 0;

        // 2) 중복 ID 방지용
        var seenIds = new HashSet<int>();

        // 3) 유니크 몬스터만 순회하면서 Trait·Type 모두 카운트
        foreach (var e in plusEnemyDatas)
        {
            if (!seenIds.Add(e.ID)) continue;

            // Enemy_Trait이 시너지로 정의돼 있으면 증가
            if (_counts.ContainsKey(e.Enemy_Trait))
                _counts[e.Enemy_Trait]++;

            // Enemy_Type도 마찬가지
            if (_counts.ContainsKey(e.Enemy_Type))
                _counts[e.Enemy_Type]++;
        }

        // 3) 발동 여부와 관계없이, 모든 시너지의 현재 카운트를 출력
        var countLines = synergyList.synergyList
            .Select(s => s.Synergy_Name)      // 모든 이름
            .Distinct()
            .Select(name => $"{name}: {_counts[name]}개");
        Debug.Log("=== 현재 시너지 유닛 카운트 ===\n" +
                  string.Join("\n", countLines));
        
        // 4) 이름별로 그룹핑해서 임계치 단계 처리
        var groups = synergyList.synergyList
            .GroupBy(syn => syn.Synergy_Name);

        foreach (var group in groups)
        {
            string name = group.Key;
            int unitCount = _counts[name];

            // 적용 가능한 단계만 필터 → threshold 내림차순 → 첫 번째
            var best = group
                .Where(syn => unitCount >= syn.Synergy_Unit_Count)
                .OrderByDescending(syn => syn.Synergy_Unit_Count)
                .FirstOrDefault();

            if (best != null)
                ApplyEffect(best, unitCount);
        }
    }

    private void ApplyEffect(SynergyData syn, int unitCount)
    {
        // 예시: 콘솔 로그로 확인
        Debug.Log($"[SYNERGY] {syn.Synergy_Name} 발동! " +
                  $"유닛 수: {unitCount} (기준: {syn.Synergy_Unit_Count})\n" +
                  $"- 적 대상 효과: {syn.Synergy_Effect_On_Enemy}\n" +
                  $"- 플레이어 효과: {syn.Synergy_Effect_On_Player}");

        // TODO: 실제 게임 로직에 따라
        // - syn.Synergy_Effect_On_Enemy 문자열을 파싱해서 Enemy에 적용
        // - syn.Synergy_Effect_On_Player 문자열을 파싱해서 Player에 적용
    }*/
    
    [Header("정의된 시너지 리스트")]
    public SynergyDataSO synergyList;

    [Header("현재 배치된 몬스터 리스트")]
    List<EnemyData> plusEnemyDatas = new List<EnemyData>();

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

        // 4) 각 키별로 적용할 최상위 단계 찾기
        var activeSynergies = new List<string>();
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
                ApplyEffect(best, unitCount);
                activeSynergies.Add(best.Synergy_Name
                                   + "(" + best.Synergy_Unit_Count + "단계)");
            }
        }

        // 5) 발동된 시너지 전체 출력
        if (activeSynergies.Count > 0)
        {
            string outMsg = "=== 발동된 시너지 === ";
            for (int i = 0; i < activeSynergies.Count; i++)
            {
                outMsg += activeSynergies[i];
                if (i < activeSynergies.Count - 1)
                    outMsg += ", ";
            }
            Debug.Log(outMsg);
        }
        else
        {
            Debug.Log("=== 발동된 시너지 없음 ===");
        }
    }

    void ApplyEffect(SynergyData syn, int unitCount)
    {
        Debug.Log(
            $"[SYNERGY] {syn.Synergy_Name}({syn.Synergy_Unit_Count}단계) 발동!\n" +
            $"- 유닛 수: {unitCount}\n" +
            $"- 적에게: {syn.Synergy_Effect_On_Enemy}\n" +
            $"- 플레이어에게: {syn.Synergy_Effect_On_Player}"
        );
        // TODO: 실제 게임 로직에 effect 파싱/적용
    }
}