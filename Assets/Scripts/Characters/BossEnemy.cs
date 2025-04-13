using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossEnemy : EnemyBase
{
    public Transform player;
    public GameObject skillEffect;

    public override bool CanSeePlayer()
    {
        return Vector3.Distance(transform.position, player.position) < 20f;
    }

    public override void MoveToPlayer()
    {
        transform.position = Vector3.MoveTowards(transform.position, player.position, 1.5f * Time.deltaTime);
    }

    public override bool IsInAttackRange()
    {
        return Vector3.Distance(transform.position, player.position) < 3f;
    }

    public override void AttackPlayer()
    {
        Debug.Log("보스 강력한 스킬 발동!");
        Instantiate(skillEffect, transform.position, Quaternion.identity);
    }


    public void MakeInvincible(bool isOn)
    {
        // 무적 처리
    }

    public void ChangePhase()
    {
        // 페이즈 전환 처리
    }
}
