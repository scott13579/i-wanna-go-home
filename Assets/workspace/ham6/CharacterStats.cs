using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterStats
{
    public CharacterData BaseData; // 원본 데이터 참조

    public CharacterStats(CharacterData data)
    {
        BaseData = data;

        InitItemEffects();
    }
    
    private Dictionary<int, Action<ItemData>> _itemEffectMap;
    
    public void InitItemEffects()
    {
        _itemEffectMap = new Dictionary<int, Action<ItemData>>
        {
            { 
                2001, item => 
                    //Move_Speed += item.Item_Amount * 5f 
                    BaseData.Character_Move_Speed += 0.5f 
            },
            {
                2002, item =>
                {
                    BaseData.Character_Attack_Speed += 10f;
                    BaseData.Character_Move_Speed += 1f;
                    BaseData.Character_Health -= 2f;
                }
            },
            {
                2003, item =>
                {
                    BaseData.Character_Attack_Power += 10f;
                    BaseData.Character_Attack_Speed -= 3f;
                }
            },{
                2004, item =>
                {
                    BaseData.Character_Move_Speed -= 15f;
                    BaseData.Character_Health += 25f;
                }
            },
            // 더 추가 가능
        };
    }

    public void ApplyItemEffect(ItemData item)
    {
        if (item.ID < 2001 || item.ID > 2999)
        {
            Debug.Log($"{item.ID}의 범위가 벗어남");
            return;
        }

        if (_itemEffectMap.TryGetValue(item.ID, out var effect))
        {
            effect.Invoke(item);
            Debug.Log($"{item.ID}의 효과가 적용됨");
        }
        else
        {
            Debug.Log($"{item.ID}의 효과가 없음");
        }
    }
}
