using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("공통 파라미터")]
    public float chaseSpeed      = 3f;
    public float rotationSpeed   = 5f;

    [Header("Cautious/Shooter 전용")]
    public float minDistance = 0f;

    [Header("Wander Settings")]
    [Tooltip("랜덤 워크 반경")]
    public float wanderRadius   = 5f;
    [Tooltip("목표 지점 변경 주기 (초)")]
    public float wanderInterval = 3f;

    private Transform player;
    private float wanderTimer;
    private Vector3 wanderTarget;
    private Enemy enemy;

    private Rigidbody rb;
    
    Animator animator;
    
    void Start()
    {
        FindPlayer();
        InitializeParameters();

        if (enemy.enemy_Type == "MonsterType.Wander")
        {
            wanderTimer = 0f;         // 즉시 목표 갱신
            PickNewWanderTarget();
        }
    }

    void FixedUpdate()
    {
        if (enemy.enemy_Type == "MonsterType.Wander")
        {
            UpdateWander();
            return;
        }

        if (!IsPlayerAvailable()) return;

        float dist = GetDistanceToPlayer();
        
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
        enemy = GetComponent<Enemy>();
        rb = GetComponent<Rigidbody>();
        animator = GetComponentInChildren<Animator>();
        
        chaseSpeed = enemy.move_Speed;
        
        switch (enemy.enemy_Type)
        {
            case "인사팀":
                minDistance     = 0f;
                break;

            case "법무팀":
                minDistance     = 15f;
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
        Vector3 targetDir = targetPos - transform.position;
        

        // Y축은 고정하고 XZ 평면상의 방향만 사용
        targetDir.y = 0;

        // 거리가 너무 가까우면 리턴
        if (targetDir.sqrMagnitude < 0.001f) return;

        animator.SetFloat("Speed_f", targetDir.sqrMagnitude);
        
        Quaternion targetRotation = Quaternion.LookRotation(targetDir);
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }

    private void HandleMovement(float dist)
    {
        switch (enemy.enemy_Type)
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
        // Y축 고정
        target.y = rb.position.y;

        Vector3 newPosition = Vector3.MoveTowards(
            rb.position,
            target,
            chaseSpeed * Time.deltaTime
        );

        rb.MovePosition(newPosition);
    }

    private void MoveTowardsAway(Vector3 target)
    {
        // Y축 고정
        target.y = rb.position.y;

        Vector3 direction = (target - rb.position).normalized;
        Vector3 newPosition = rb.position - direction * (chaseSpeed * Time.deltaTime);

        rb.MovePosition(newPosition);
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
}
