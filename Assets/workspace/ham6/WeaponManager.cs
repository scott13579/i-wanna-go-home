using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponManager : PersistentMonoSingleton<WeaponManager>
{
    [SerializeField] public GameObject weaponSlotGroupPrefab;
    [SerializeField] private GameObject weaponSlotPrefab;
    [SerializeField] private float radius = 1f;
    
    [SerializeField]
    private List<GameObject> weaponSlots = new List<GameObject>();

    private void Start()
    {
        
    }

    public void CreateOrActivateSlotGroup()
    {
        if (!weaponSlotGroupPrefab)
        {
            weaponSlotGroupPrefab = Resources.Load<GameObject>($"Prefabs/InGame/Wepan");
            weaponSlotPrefab = Resources.Load<GameObject>($"Prefabs/InGame/WepanSlot");
            weaponSlotGroupPrefab = Instantiate(weaponSlotGroupPrefab);
        }
        else
        {
            weaponSlotGroupPrefab.SetActive(true);
        }
    }

    public void LoadWeaponData(GameProgressDataManager currentGameProgressDataManager)
    {
        WeaponDataSO inventoryWeaponDataSO = currentGameProgressDataManager.LoadToInventoryWeaponSO();
        
        for (int i = 0; i < inventoryWeaponDataSO.weaponList.Count; i++)
        {
            if (1000 < inventoryWeaponDataSO.weaponList[i].ID && inventoryWeaponDataSO.weaponList[i].ID < 2000)
            {
                AddSlot(inventoryWeaponDataSO.weaponList[i]);
            }
        }
    }

    public void AddSlot(WeaponData weaponData)
    {
        int count = weaponSlots.Count + 1;
        float angleStep = 360f / count;

        // 기존 슬롯들 다시 배치
        for (int i = 0; i < weaponSlots.Count; i++)
        {
            float angleDeg = angleStep * i;
            float rad = Mathf.Deg2Rad * angleDeg;

            Vector3 localPos = new Vector3(Mathf.Cos(rad), 0, Mathf.Sin(rad)) * radius;
            weaponSlots[i].transform.localPosition = localPos;

            // 바깥 방향을 바라보도록 회전
            weaponSlots[i].transform.rotation = Quaternion.LookRotation(weaponSlots[i].transform.position - transform.position);
        }

        // 새 슬롯 추가
        float newAngleDeg = angleStep * (count - 1);
        float newRad = Mathf.Deg2Rad * newAngleDeg;

        Vector3 newLocalPos = new Vector3(Mathf.Cos(newRad), 0, Mathf.Sin(newRad)) * radius;
        GameObject newSlot = Instantiate(weaponSlotPrefab, weaponSlotGroupPrefab.transform);
        newSlot.transform.localPosition = newLocalPos;

        // 바깥 방향 바라보기
        newSlot.transform.rotation = Quaternion.LookRotation(newSlot.transform.position - transform.position);

        Weapon weapon = newSlot.transform.GetComponent<Weapon>();
        weapon.Init(weaponData);
        GameObject weaponPrefab = Resources.Load<GameObject>($"Prefabs/Weapons/{weaponData.ID}");
        GameObject newWeapon = Instantiate(weaponPrefab, newSlot.transform.GetChild(0));
        
        weaponSlots.Add(newSlot);
    }
}
