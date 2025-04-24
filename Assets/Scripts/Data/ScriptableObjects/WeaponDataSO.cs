using UnityEngine;
using System.Collections.Generic;

// 무기 데이터를 관리하는 ScriptableObject 클래스
[CreateAssetMenu(fileName = "WeaponData", menuName = "ScriptableObjects/WeaponData")]
public class WeaponDataSO : ScriptableObject
{
    public List<WeaponData> weaponList = new List<WeaponData>();

    // ID로 무기를 찾는 메서드
    public WeaponData FindWeapon(int id)
    {
        if (weaponList == null)
        {
            Debug.LogWarning("[WeaponDataSO] Weapon list is null when trying to find weapon with ID: " + id);
            return null;
        }

        return weaponList.Find(weapon => weapon.ID == id);
    }
}