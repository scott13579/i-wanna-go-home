using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterRuntimeData // 실제 게임시 변동되는 플레이어 런타임 데이터
{
    public string charName { get; private set; }
    public int currentHp { get; private set; }
    public int maxHp { get; private set; }
    public float attackPower { get; private set; }

    public CharacterRuntimeData(string charName, int maxHp, float attackPower)
    {
        this.charName = charName;
        this.maxHp = maxHp;
        this.attackPower = attackPower;
        this.currentHp = maxHp;
    }

    public void TakeDamage(int damage) // 피해 받기
    {
        currentHp = Mathf.Max(0, currentHp - damage);
    }

    public void Heal(int amount) // 회복
    {
        currentHp = Mathf.Min(maxHp, currentHp + amount);
    }

    public void UpdateAttackPower(float attackPowerPlus) // 캐릭터 공격력 증가
    {
        attackPower += attackPowerPlus;
    }

    public void SetMaxHp(int newMaxHp) // 최대 체력 증가
    {
        maxHp = newMaxHp;
        currentHp = Mathf.Min(currentHp, maxHp); // 현재 HP가 maxHp를 초과하지 않도록 설정
    }
}
