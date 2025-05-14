using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float damage;
    float character_Attack_Power;
    float Weapon_Attack_Multiplier;
    
    [SerializeField]
    int pierceCount = 0; //관통력
    
    private Vector3 targetPos;
    private float speed = 50f;
    
    private void Update()
    {
        // 타깃까지 이동
        if (Vector3.Distance(transform.position, targetPos) > 0.1f)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);
        }
        else
        {
            // 도착하면 비활성화 (풀링 대응)
            gameObject.SetActive(false);
        }
    }
    
    public void Init(WeaponData weaponData,int pierce)
    {
        Weapon_Attack_Multiplier = weaponData.Weapon_Attack_Multiplier;
        character_Attack_Power = GameManager.Instance.LoadGameProgressDataManager().LoadToDynamicCharacterData().Character_Attack_Power;
        
        //damage = Weapon_Attack_Multiplier;
        damage = Weapon_Attack_Multiplier * character_Attack_Power;
        
        pierceCount = pierce;
    }
    
    public void SetTarget(Vector3 target)
    {
        targetPos = target;
        transform.LookAt(target); // 타겟 방향 바라보기
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            pierceCount--;

            if (pierceCount <= 0)
            {
                gameObject.SetActive(false);
            }
        }
    }
}
