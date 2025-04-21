using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public string enemyName;

    public void Init(string name)
    {
        enemyName = name;
        // 여기서 ScriptableObject 로부터 데이터 초기화할 수도 있음
    }

    public void OnSpawn()
    {
        gameObject.SetActive(true);
        // 체력 초기화 등
    }

    public void OnDespawn()
    {
        gameObject.SetActive(false);
    }
}
