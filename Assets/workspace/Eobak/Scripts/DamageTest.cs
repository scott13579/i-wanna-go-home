using System;
using System.Collections;
using System.Collections.Generic;
using DamageNumbersPro;
using UnityEngine;

public class DamageTest : MonoBehaviour
{
    private DamageNumber gold;
    public Transform pos;
    public int damage;
    
    private void Awake()
    {
        gold = Resources.Load<DamageNumber>("FontPrefabs/DamageNumber/Gold");
    }

    // Start is called before the first frame update
    void Start()
    {
        if (pos == null)
            pos.position = new Vector3(0, 0, 0);
    }

    public void DamageNumberSpawn()
    {
        DamageNumber damageNumber = gold.Spawn(pos.position, damage);
    }
}
