using System.Collections.Generic;
using UnityEngine;

public class SynergyUIController : MonoBehaviour
{
    [SerializeField] private GameObject synergySlotPrefab;
    [SerializeField] private Transform slotParent;

    private readonly List<GameObject> spawnedSlots = new();

    public void UpdateSynergyUI(List<SynergyData> activeSynergies, Dictionary<string, int> synergyCounts)
    {
        // 기존 슬롯 제거
        foreach (var slot in spawnedSlots)
            Destroy(slot);
        spawnedSlots.Clear();

        // 시너지 하나도 없으면 패널 비활성화
        gameObject.SetActive(activeSynergies.Count > 0);
        if (activeSynergies.Count == 0) return;

        // 새 슬롯 생성
        foreach (var synergy in activeSynergies)
        {
            GameObject go = Instantiate(synergySlotPrefab, slotParent);
            var slotUI = go.GetComponent<SynergySlotCell>();

            int currentCount = synergyCounts.TryGetValue(synergy.Synergy_Name, out int count) ? count : 0;

            slotUI.SetCell(
                synergy.Synergy_Name,
                currentCount,
                synergy.Synergy_Unit_Count,
                null // 추후 아이콘 추가 시 연결
            );

            spawnedSlots.Add(go);
        }
    }
}
