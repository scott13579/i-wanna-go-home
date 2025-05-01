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
    
    float character_Attack_Power;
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
        character_Attack_Power = GameManager.Instance.gameProgressDataManager.LoadToDynamicCharacterData().Character_Attack_Power;
        
        //TODO : 웨펀데이터를 읽어오기
        _weaponData = DataManager.Instance.SoContainer.weaponData.weaponList[2];
        Init(_weaponData);
        //damage = Weapon_Attack_Multiplier;
        damage = Weapon_Attack_Multiplier * character_Attack_Power;
    }

    private void OnEnable()
    {
    }
    
    void OnDestroy()
    {
        
    }
}
