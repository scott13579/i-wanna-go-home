using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NormalEnemy : EnemyBase
{
    public Transform player;

    public override bool CanSeePlayer()
    {
        return Vector3.Distance(transform.position, player.position) < 10f;
    }

    public override void MoveToPlayer()
    {
        transform.position = Vector3.MoveTowards(transform.position, player.position, 2f * Time.deltaTime);
    }

    public override bool IsInAttackRange()
    {
        return Vector3.Distance(transform.position, player.position) < 2f;
    }

    public override void AttackPlayer()
    {
        Debug.Log("일반 적 공격!");
    }
}
