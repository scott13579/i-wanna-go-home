using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float damage;
    float character_Attack_Power;
    public float Weapon_Attack_Multiplier;
    private void Start()
    {
        
    }
    
    public void Init(WeaponData weaponData)
    {
        Weapon_Attack_Multiplier = weaponData.Weapon_Attack_Multiplier;
        character_Attack_Power = GameManager.Instance.LoadGameProgressDataManager().LoadToDynamicCharacterData().Character_Attack_Power;
        
        //damage = Weapon_Attack_Multiplier;
        damage = Weapon_Attack_Multiplier * character_Attack_Power;
    }
}
