using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    public float attackDamage;
    public float attackRange;
    public float attackCooldown;
    
    public WeaponData _weaponData;
    public CharacterData _characterData;
    
    public void Init(WeaponData weaponData)
    {
        _characterData = GameManager.Instance.LoadGameProgressDataManager().LoadToDynamicCharacterData();
        
        _weaponData = weaponData;
        attackDamage = _weaponData.Weapon_Attack_Multiplier * _characterData.Character_Attack_Power;

        if (weaponData.Weapon_Category == "근거리")
        {
            attackRange = (_weaponData.Weapon_Range_Multiplier + _characterData.Character_Range)/2;
        }
        else
        {
            attackRange = (_weaponData.Weapon_Range_Multiplier + _characterData.Character_Range);
        }
        
        attackCooldown = _weaponData.Weapon_Attack_Speed_Multiplier *
                         (1f + _characterData.Character_Attack_Speed / 100f);
    }

    private void Start()
    {
        
        //damage = Weapon_Attack_Multiplier;
        }

    private void OnEnable()
    {
    }
    
    void OnDestroy()
    {
        
    }
}
