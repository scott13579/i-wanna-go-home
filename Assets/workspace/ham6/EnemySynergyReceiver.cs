using System.Collections.Generic;
using UnityEngine;

public class EnemySynergyReceiver : MonoBehaviour
{
    private List<ISynergyEffect> appliedEffects = new();

    void Start()
    {
        var synergyManager = GameManager.Instance.LoadGamesynergyManager();
        if (synergyManager == null) return;

        foreach (var data in synergyManager.activeSynergies)
        {
            if (synergyManager.TryGetSynergyEffect(data.Synergy_Name, out var effect))
            {
                // 적 자신에게만 적용
                effect.ApplyToEnemy(this.gameObject, data.Synergy_Unit_Count);
                appliedEffects.Add(effect);
                
                //Debug.Log($"{gameObject.name} → 시너지 적용 시도 됨: {data.Synergy_Name} | 유닛 수: {data.Synergy_Unit_Count}");
            }
            else
            {
                //Debug.Log($"{gameObject.name} 에 적용될 {data.Synergy_Name} 시너지의 effect가 존재하지 않응");
            }
        }
    }

    public void ClearAll()
    {
        foreach (var effect in appliedEffects)
        {
            effect.Clear();
        }
        appliedEffects.Clear();
    }
}