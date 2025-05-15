using System;
using System.Collections;
using UnityEngine;

public class WeaponAttack : MonoBehaviour
{
    [Header("공격 설정")]
    public float attackRange    = 10f;
    public float attackCooldown = 1f;
    
    [SerializeField] float windupDuration = 0.2f;    // 초기 위치로 이동하는 시간
    [SerializeField] float windDownDuration = 0.2f;  // 마지막 위치로 복귀하는 시간
    [SerializeField] float swingDuration = 0.3f; // 휘두름 지속시간 (초)
    [SerializeField] float swingAngle = 180f;   // 총 휘두름 각도 (도)
    
    private ClosestEnemyTracker _tracker;
    private WeaponData _weaponData;
    private WeaponState _weapon_State;
    
    [SerializeField]private float handRadius;
    [SerializeField]private Vector3 dir;
    
    private Transform handChild;
    private Transform batChild;
    
    // 최초 로컬 기준 Rest 위치·회전 저장
    [SerializeField]
    Vector3  restLocalPos;
    [SerializeField]
    Quaternion restLocalRot;
    
    Collider weaponCollider;
    
    private float weaponReach;
    
    private Vector3 initialLocalPos;  // 스피어의 시작 로컬 위치
    private bool isAttacking = false; // 공격 중인지 플래그

    void Awake()
    {
        
    }
    
    void Start()
    {
        _tracker = transform.GetComponent<ClosestEnemyTracker>();
        _weapon_State = transform.GetComponent<WeaponState>();
        
        _weaponData = transform.GetComponent<Weapon>()._weaponData;
        weaponReach = GetComponentInChildren<BoxCollider>().size.z;
        
        
        handChild = transform.GetChild(0);
        batChild = handChild.GetChild(0);
        
        weaponCollider = batChild.GetComponent<Collider>();
        
        restLocalPos = transform.localPosition;
        restLocalRot = transform.localRotation;
        // 최초 위치(로컬) 저장
        initialLocalPos = transform.localPosition;

        attackRange = transform.GetComponent<Weapon>().attackRange;
        attackCooldown = transform.GetComponent<Weapon>().attackCooldown;
    }

    void Update()
    {
        //cooldownTimer -= Time.deltaTime;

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
        
        batChild.transform.tag = "Weapon";
        
        weaponCollider.enabled = false;
        yield return new WaitForFixedUpdate(); // 물리 프레임 한 틱 기다리기
        weaponCollider.enabled = true;

        Vector3 ownerPos = transform.position;
        // 공격 방향 계산
        dir = target.position - ownerPos;
        dir.y = 0;
        dir = dir.normalized;
        Vector3 attackPos = ownerPos + dir * attackRange;
        
        // 플레이어와 타겟 간 거리 계산
        float distanceToTarget = dir.magnitude;
        handRadius = Vector3.Distance(transform.position, target.position) - weaponReach/2;
        
        if (_weaponData.Weapon_Subcategory == "찌르기 근거리")
        {
            // ▶ 1) 앞으로 이동
            while (Vector3.Distance(handChild.position, attackPos) > 0.01f)
            {
                handChild.position = Vector3.MoveTowards(handChild.position, attackPos, 25 * attackCooldown * Time.deltaTime);
                //Debug.Log("앞으로 이동");
                yield return null;
            }

            // ▶ 3) 부모 기준 원위치(world) 계산 후 복귀
            while (Vector3.Distance(handChild.localPosition, Vector3.zero) > 0.01f)
            {
                batChild.transform.tag = "Untagged";
                handChild.localPosition = Vector3.MoveTowards(handChild.localPosition, new Vector3(0,0,0), 50 * attackCooldown * Time.deltaTime);
                //Debug.Log("계산 후 복귀");
                yield return null;
            }
        }
        else if (_weaponData.Weapon_Subcategory == "휘두르기 근거리")
        {
            // 스윙 시작 각도(시작 방향) 계산
            float startAngle = -swingAngle / 2f;
            Vector3 startDir = Quaternion.Euler(0, startAngle, 0) * dir;
            
            // 손 시작 위치 세팅
            Vector3 targetPosHand = transform.position + startDir * handRadius;
            Quaternion targetRot = Quaternion.LookRotation(startDir);

            yield return StartCoroutine(SwingSequence(targetPosHand, targetRot));
        }
        else if (_weaponData.Weapon_Subcategory == "투사체 원거리")
        {
            GameObject projectileGO = ProjectileSpawner.Instance.SpawnProjectile(_weaponData, transform.position);

            if (projectileGO != null)
            {
                Bullet proj = projectileGO.GetComponent<Bullet>();
                if (proj)
                {
                    proj.SetTarget(attackPos); //이동 목표 위치 설정
                }
            }
        }
        
        
        _weapon_State.currentState = WeaponState.State.Searching;

        // ▶ 5) 쿨다운
        yield return new WaitForSeconds(1f / attackCooldown);
        
        isAttacking = false;
    }
    
    IEnumerator SwingSequence(Vector3 windupPos, Quaternion windupRot)
    {
        // 0) 현재 위치 저장 (복귀용)
        Vector3 restPos = Vector3.zero;
        Quaternion restRot = transform.rotation;
        // 1) Windup (로컬 공간에서 준비)
        yield return StartCoroutine(WindupLocal());

        // ──────────────────────────────────────────────
        // 2) Swing (로컬 회전만)
        yield return StartCoroutine(SwingLocal());

        // ──────────────────────────────────────────────
        // 3) Recover (원위치 복귀)
        yield return StartCoroutine(RecoverLocal());

        // ──────────────────────────────────────────────
        
        /*
        // 1) Wind-up: 원위치 -> windupPos
        yield return Windup(windupPos, windupRot);
        // 2) Swing: windupPos -> 휘두름
        yield return Swing();
        batChild.transform.tag = "Untagged";
        // 3) Recover: 마지막 위치 -> restPos
        yield return Recover(restPos, restRot);
        */

    }

    #region MyRegion
    IEnumerator WindupLocal()
    {
        float elapsed = 0f;
        Vector3 startPos  = transform.localPosition;       // 로컬 시작 위치
        Quaternion startRot = transform.localRotation;     // 로컬 시작 회전

        // 월드 목표 위치 → 로컬 목표 위치로 변환
        Vector3 targetWorldPos = transform.position + dir * handRadius;
        Vector3 targetLocalPos = transform.InverseTransformPoint(targetWorldPos);

        // 휘두름 시작 각도 만큼 로컬 회전 계산
        float startAngle = -swingAngle / 2f;
        Quaternion targetLocalRot = Quaternion.Euler(0, startAngle, 0) * restLocalRot;

        while (elapsed < windupDuration)
        {
            float t = elapsed / windupDuration;
            transform.localPosition = Vector3.Lerp(startPos,  targetLocalPos, t);
            transform.localRotation = Quaternion.Slerp(startRot, targetLocalRot, t);

            elapsed += Time.deltaTime;
            yield return null;
        }

        // 오차 보정
        transform.localPosition = targetLocalPos;
        transform.localRotation = targetLocalRot;
    }

    IEnumerator SwingLocal()
    {
        float elapsed = 0f;
        Quaternion startRot = transform.localRotation;
        // 로컬 축 Y로 swingAngle 만큼 더 회전
        Quaternion endRot = Quaternion.Euler(0, swingAngle, 0) * startRot;

        // 스윙 VFX
        ParticleManager.Instance.Play(ParticleType.Swinging, transform.position, Quaternion.identity);
        
        while (elapsed < swingDuration)
        {
            float t = elapsed / swingDuration;
            transform.localRotation = Quaternion.Slerp(startRot, endRot, t);

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localRotation = endRot;
    }

    IEnumerator RecoverLocal()
    {
        float elapsed = 0f;
        Vector3 startPos = transform.localPosition;
        Quaternion startRot = transform.localRotation;

        while (elapsed < windDownDuration)
        {
            float t = elapsed / windDownDuration;
            transform.localPosition = Vector3.Lerp(startPos, restLocalPos, t);
            transform.localRotation = Quaternion.Slerp(startRot, restLocalRot, t);

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = restLocalPos;
        transform.localRotation = restLocalRot;
    }
    #endregion
    
    #region
    IEnumerator Windup(Vector3 targetPos, Quaternion targetRot)
    {
        float elapsed = 0f;
        Vector3 startPos = handChild.position;
        Quaternion startRot = handChild.rotation;

        while (elapsed < windupDuration)
        {
            float t = elapsed / windupDuration;
            handChild.position = Vector3.Lerp(startPos, targetPos, t);
            handChild.rotation = Quaternion.Slerp(startRot, targetRot, t);

            elapsed += Time.deltaTime;
            yield return null;
        }

        handChild.position = targetPos;
        handChild.rotation = targetRot;
    }

    IEnumerator Swing()
    {
        float elapsed = 0f;
        Vector3 center = transform.position;

        while (elapsed < swingDuration)
        {
            float t = elapsed / swingDuration;
            float angle = Mathf.Lerp(-swingAngle / 2f, swingAngle / 2f, t);

            Vector3 swingDir = Quaternion.Euler(0, angle, 0) * dir;
            handChild.position = center + swingDir * handRadius;
            handChild.rotation = Quaternion.LookRotation(swingDir);

            elapsed += Time.deltaTime;
            yield return null;
        }
    }

    IEnumerator Recover(Vector3 targetPos, Quaternion targetRot)
    {
        float elapsed = 0f;
        Vector3 startPos = handChild.localPosition;
        Quaternion startRot = handChild.rotation;

        while (elapsed < windDownDuration)
        {
            float t = elapsed / windDownDuration;
            handChild.localPosition = Vector3.Lerp(startPos, targetPos, t);
            handChild.rotation = Quaternion.Slerp(startRot, targetRot, t);

            elapsed += Time.deltaTime;
            yield return null;
        }

        handChild.localPosition = targetPos;
        handChild.rotation = targetRot;
    }
    #endregion
    
    void OnDrawGizmosSelected()
    {
        if (dir == Vector3.zero) return;
        if (handRadius <= 0f) return;

        Gizmos.color = Color.green;
        int segments = 20;
        Vector3 center = transform.position;

        for (int i = 0; i < segments; i++)
        {
            float a1 = -swingAngle / 2f + swingAngle * (float)i / segments;
            float a2 = -swingAngle / 2f + swingAngle * (float)(i + 1) / segments;
            Vector3 p1 = center + (Quaternion.Euler(0, a1, 0) * dir) * handRadius;
            Vector3 p2 = center + (Quaternion.Euler(0, a2, 0) * dir) * handRadius;
            Gizmos.DrawLine(p1, p2);
        }
    }
    
    
}