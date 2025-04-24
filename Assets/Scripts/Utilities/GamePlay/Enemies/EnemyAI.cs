using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("몬스터 설정")]
    public string monsterType;

    [Header("공통 파라미터")]
    public float chaseSpeed      = 3f;
    public float rotationSpeed   = 5f;

    [Header("Cautious/Shooter 전용")]
    public float minDistance = 0f;         
    private float maxChaseRange = Mathf.Infinity;

    [Header("Wander Settings")]
    [Tooltip("랜덤 워크 반경")]
    public float wanderRadius   = 5f;
    [Tooltip("목표 지점 변경 주기 (초)")]
    public float wanderInterval = 3f;

    private Transform player;
    private float wanderTimer;
    private Vector3 wanderTarget;
    private Enemy enemy;
    
    void Start()
    {
        enemy = GetComponent<Enemy>();
        monsterType = enemy.enemy_Type;
        
        FindPlayer();
        InitializeParameters();

        if (monsterType == "MonsterType.Wander")
        {
            wanderTimer = 0f;         // 즉시 목표 갱신
            PickNewWanderTarget();
        }
    }

    void Update()
    {
        if (monsterType == "MonsterType.Wander")
        {
            UpdateWander();
            return;
        }

        if (!IsPlayerAvailable()) return;

        float dist = GetDistanceToPlayer();
        //if (dist > detectionRadius) return;  // 탐지 범위 밖

        HandleRotationTowards(player.position);
        HandleMovement(dist);
    }

    #region ▶ 초기화 함수들
    private void FindPlayer()
    {
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
        else Debug.LogWarning("EnemyAI: 'Player' 태그 오브젝트를 찾지 못했습니다.");
    }

    private void InitializeParameters()
    {
        switch (monsterType)
        {
            case "인사팀":
                chaseSpeed      = enemy.move_Speed * 2;
                minDistance     = 0f;
                maxChaseRange   = Mathf.Infinity;
                break;

            case "법무팀":
                chaseSpeed      = enemy.move_Speed * 2;
                minDistance     = 15f;
                maxChaseRange   = Mathf.Infinity;
                break;
        }
    }
    #endregion

    #region ▶ 일반 이동 함수들
    private bool IsPlayerAvailable()
    {
        return player != null;
    }

    private float GetDistanceToPlayer()
    {
        return Vector3.Distance(transform.position, player.position);
    }

    private void HandleRotationTowards(Vector3 targetPos)
    {
        Vector3 dir = (targetPos - transform.position).normalized;
        if (dir.sqrMagnitude < 0.001f) return;

        Quaternion tgt = Quaternion.LookRotation(dir);
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            tgt,
            rotationSpeed * Time.deltaTime
        );
    }

    private void HandleMovement(float dist)
    {
        switch (monsterType)
        {
            case "인사팀":
                MoveTowards(player.position);
                break;

            case "법무팀":
                if (dist > minDistance) MoveTowards(player.position);
                else                    MoveTowardsAway(player.position);
                break;
        }
    }

    private void MoveTowards(Vector3 target)
    {
        transform.position = Vector3.MoveTowards(transform.position,
            target,
            chaseSpeed * Time.deltaTime
        );
    }

    private void MoveTowardsAway(Vector3 target)
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            target,
            -chaseSpeed * Time.deltaTime
        );
    }
    #endregion

    #region ▶ Wander 전용 함수들
    private void UpdateWander()
    {
        wanderTimer -= Time.deltaTime;
        if (wanderTimer <= 0f || Vector3.Distance(transform.position, wanderTarget) < 0.2f)
            PickNewWanderTarget();

        HandleRotationTowards(wanderTarget);
        MoveTowards(wanderTarget);
    }

    private void PickNewWanderTarget()
    {
        wanderTimer = wanderInterval;
        Vector2 rand = Random.insideUnitCircle * wanderRadius;
        wanderTarget = transform.position + new Vector3(rand.x, 0f, rand.y);
    }
    #endregion

    // 에디터 상 항상 시각화
    void OnDrawGizmos()
    {/*
        if (monsterType == MonsterType.Wander)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, wanderRadius);
        }
        else
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, detectionRadius);

            if (monsterType == MonsterType.Cautious || monsterType == MonsterType.Shooter)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireSphere(transform.position, minDistance);
            }
        }*/
    }
}
