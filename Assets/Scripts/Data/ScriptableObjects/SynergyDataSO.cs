using UnityEngine;
using System.Collections.Generic;

// 시너지 데이터를 관리하는 ScriptableObject 클래스
[CreateAssetMenu(fileName = "SynergyData", menuName = "ScriptableObjects/SynergyData")]
public class SynergyDataSO : ScriptableObject
{
    public List<SynergyData> synergyList = new List<SynergyData>();

    // ID로 시너지를 찾는 메서드
    public SynergyData FindSynergy(int id)
    {
        if (synergyList == null)
        {
            Debug.LogWarning("[SynergyDataSO] Synergy list is null when trying to find synergy with ID: " + id);
            return null;
        }

        return synergyList.Find(synergy => synergy.ID == id);
    }
}