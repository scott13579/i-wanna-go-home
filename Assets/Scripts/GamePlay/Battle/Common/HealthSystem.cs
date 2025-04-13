using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class HealthSystem : MonoBehaviour
{
    // (HP, 데미지 처리, 사망 이벤트 등)

    public float maxHP = 100;
    private float currentHP;
    public UnityEvent onDeath;

    void Awake() => currentHP = maxHP;
    public void TakeDamage(float dmg)
    {
        currentHP -= dmg;
        if (currentHP <= 0) onDeath?.Invoke();
    }
}
