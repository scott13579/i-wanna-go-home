using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon_State : MonoBehaviour
{
    public enum State
    {
        Searching,      // 1) 몬스터 탐색 중
        Attacking      // 3) 찌른 채 머무름
    }
    
    private ClosestEnemyTracker _tracker;
    private Weapon _weapon;
    
    public State currentState = State.Searching;
    
    void Awake()
    {
        _tracker = GetComponent<ClosestEnemyTracker>();
        _weapon = GetComponentInChildren<Weapon>();
    }

    void Start()
    {
        
    }

    void Update()
    {
    }
}
