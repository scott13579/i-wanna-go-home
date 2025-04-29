using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyState : MonoBehaviour
{
    private Enemy _enemy;
    Material material;
    private GameObject dropMoney;
    
    private void Awake()
    {
        _enemy = GetComponent<Enemy>();
        material = GetComponentInChildren<SkinnedMeshRenderer>().material;
        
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
        material.color = Color.white;
        _enemy.OnDespawn();
        
        DropItem();
    }
    
    private void DropItem()
    {
        for (int i = 0; i < _enemy.gold_Drop; i++)
        {
            ItemSpawner.Instance.SpawnItem(ItemSpawner.ItemType.money,transform.position);
        }
    }
}
