using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    public float damage;
    public int per;

    public string Weapon_Category;
    public string Weapon_Subcategory;
    
    public float Weapon_Attack_Multiplier;
    public float Weapon_Attack_Speed_Multiplier;
    public float Weapon_Range_Multiplier;
    public string Weapon_Effect;
    
    PlayerMover _playerMover;
    WeaponData _weaponData;
    
    public void Init(WeaponData weaponData)
    { 
        Weapon_Category = weaponData.Weapon_Category; 
        Weapon_Subcategory = weaponData.Weapon_Subcategory;
        Weapon_Attack_Multiplier = weaponData.Weapon_Attack_Multiplier;
        Weapon_Attack_Speed_Multiplier = weaponData.Weapon_Attack_Speed_Multiplier;
        Weapon_Range_Multiplier = weaponData.Weapon_Range_Multiplier;
        Weapon_Effect = weaponData.Weapon_Effect;
    }

    private void Start()
    {
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) _playerMover = p.transform.GetComponent<PlayerMover>();
        
        _weaponData = DataManager.Instance.SoContainer.weaponData.weaponList[2];
        Init(_weaponData);
        damage = Weapon_Attack_Multiplier;
        //damage = Weapon_Attack_Multiplier * _playerMover.Character_Attack_Power;
    }

    private void OnEnable()
    {
    }
    
    void OnDestroy()
    {
        
    }
}
