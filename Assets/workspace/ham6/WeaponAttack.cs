using System;
using System.Collections;
using UnityEngine;

public class WeaponAttack : MonoBehaviour
{
    [Header("공격 설정")]
    public float attackRange    = 10f;
    public float attackCooldown = 1f;
    public int   damage         = 20;
    
    private ClosestEnemyTracker _tracker;
    private Weapon _weapon;
    private WeaponState _weapon_State;
    public float cooldownTimer;
    
    [SerializeField]
    private Vector3 initialLocalPos;  // 스피어의 시작 로컬 위치
    private bool isAttacking = false; // 공격 중인지 플래그

    void Awake()
    {
        _tracker = transform.parent.GetComponent<ClosestEnemyTracker>();
        _weapon = GetComponent<Weapon>();
        _weapon_State = transform.parent.GetComponent<WeaponState>();
    }
    
    void Start()
    {
        // 최초 위치(로컬) 저장
        initialLocalPos = transform.localPosition;
    }

    void Update()
    {
        cooldownTimer -= Time.deltaTime;

        var target = _tracker.nearestEnemy;
        
        if (target && _tracker.isEnemyInAlertRange && !isAttacking)
        {
            _weapon_State.currentState = WeaponState.State.Attacking;
            StartCoroutine(AttackRoutine(target));
        }
    }

    private IEnumerator AttackRoutine(Transform target)
    {
        isAttacking = true;

        Vector3 ownerPos = transform.parent.position;
        // 공격 방향 계산
        Vector3 dir = (target.position - ownerPos).normalized;
        Vector3 attackPos = ownerPos + dir * attackRange;

        transform.tag = "Bullet";
        // ▶ 1) 앞으로 이동
        while (Vector3.Distance(transform.position, attackPos) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(transform.position, attackPos, 50 * Time.deltaTime);
            yield return null;
        }

        // ▶ 3) 부모 기준 원위치(world) 계산 후 복귀
        while (Vector3.Distance(transform.localPosition, initialLocalPos) > 0.01f)
        {
            transform.localPosition = Vector3.MoveTowards(transform.localPosition, initialLocalPos, 100 * Time.deltaTime);
            yield return null;
        }
        
        transform.tag = "Untagged";
        
        _weapon_State.currentState = WeaponState.State.Searching;

        // ▶ 5) 쿨다운
        yield return new WaitForSeconds(attackCooldown);
        
        isAttacking = false;
    }

    void OnDrawGizmosSelected()
    {
        // 공격 범위 시각화
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}