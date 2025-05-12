using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterStats
{
    public CharacterData BaseData; // 원본 데이터 참조
    public float Health;
    public float HP_Regen;
    public float Move_Speed;
    public float Attack_Speed;
    public float Attack_Power;
    public float Range;

    public CharacterStats(CharacterData data)
    {
        BaseData = data;

        // 기본값 세팅
        Health = data.Character_Health;
        HP_Regen = data.Character_HP_Regeneration;
        Move_Speed = data.Character_Move_Speed;
        Attack_Speed = data.Character_Attack_Speed;
        Attack_Power = data.Character_Attack_Power;
        Range = data.Character_Range;

        InitItemEffects();
    }
    
    private Dictionary<int, Action<ItemData>> _itemEffectMap;
    
    public void InitItemEffects()
    {
        _itemEffectMap = new Dictionary<int, Action<ItemData>>
        {
            { 
                2001, item => 
                    //Attack_Speed += item.Item_Amount * 5f 
                    Attack_Speed += 5f 
            },
            {
                2002, item =>
                {
                    Attack_Speed += 10f;
                    Move_Speed += 1f;
                    Health -= 2f;
                }
            },
            {
                2003, item =>
                {
                    Attack_Power += 10f;
                    Attack_Speed -= 3f;
                }
            },{
                2004, item =>
                {
                    Move_Speed -= 15f;
                    Health += 25f;
                }
            },
            // 더 추가 가능
        };
    }

    public void ApplyItemEffect(ItemData item)
    {
        if (item.ID < 2001 || item.ID > 2999)
            return;
        
        if (_itemEffectMap.TryGetValue(item.ID, out var effect))
            effect.Invoke(item);
        else
        {
            Debug.Log($"{item.ID}의 효과가 없음");
        }
    }
}
