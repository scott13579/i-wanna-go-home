using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_State : MonoBehaviour
{
    private Enemy _enemy;
    Material material;
    private GameObject dropMoney;
    
    private void Awake()
    {
        _enemy = GetComponent<Enemy>();
        material = GetComponentInChildren<SkinnedMeshRenderer>().sharedMaterial;
        dropMoney = Resources.Load<GameObject>($"Prefabs/InGame/Money");
    }

    public void hit()
    {
        StartCoroutine(OnDamage());
    }

    IEnumerator OnDamage()
    {
        material.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        material.color = Color.white;
    }

    public void Dead()
    {
        _enemy.OnDespawn();
        DropItem();
    }
    
    private void DropItem()
    {
        // 드랍 위치 설정
        Vector3 basePos = transform.position;

        // 퍼지는 범위 설정 (예: 반지름 1.5 안쪽 랜덤)
        
        
        if (dropMoney != null)
        {
            for (int i = 0; i < _enemy.gold_Drop; i++)
            {
                Vector2 randomOffset = Random.insideUnitCircle * 1.5f; // (X, Z) 평면 기준

                Vector3 spawnPos = basePos + new Vector3(randomOffset.x, 0, randomOffset.y);
                
                Instantiate(dropMoney, spawnPos, Quaternion.identity);
            }
        }
        else
        {
            Debug.LogWarning("Drop Prefab이 로드되지 않았습니다!");
        }
    }
}
