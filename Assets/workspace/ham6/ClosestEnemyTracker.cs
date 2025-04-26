using UnityEngine;


public class ClosestEnemyTracker : MonoBehaviour
{
    [Header("탐지 설정")]
    public float detectionRadius = 100f;
    [Tooltip("공격 사정거리 반경")]
    public float Weapon_Range_Radius = 10f;

    [Tooltip("가장 가까운 적을 바라보는 회전 속도")]
    public float rotationSpeed = 5f; 
    
    [Header("실시간 표시 필드")]
    [Tooltip("탐지 반경 내 가장 가까운 적")]
    public Transform nearestEnemy;  
    
    [Tooltip("경고 반경 내에 적이 있는지 여부")]
    public bool isEnemyInAlertRange;

    private Weapon _weapon;
    private Weapon_State _weapon_State;
    
    void Awake()
    {
        _weapon = GetComponentInChildren<Weapon>();
        _weapon_State = GetComponent<Weapon_State>();
        //Weapon_Range_Radius = _weapon.Weapon_Range_Multiplier * 플레이어 정보
    }
    
    void Update()
    {
        UpdateNearestEnemy();
        if (_weapon_State.currentState == Weapon_State.State.Searching)
        {
            RotateTowardsNearest();
        }
    }

    private void UpdateNearestEnemy()
    {
        // 1) 반경 내 모든 Enemy 레이어 Collider 검색
        Collider[] hits = Physics.OverlapSphere(
            transform.position,
            detectionRadius,
            LayerMask.GetMask("Enemy")
        );  // OverlapSphere docs 

        Transform closest = null;
        float minDist = Mathf.Infinity;
        Vector3 pos = transform.position;

        // 2) 각 적과의 거리 계산 후 최소값 비교
        foreach (var col in hits)
        {
            float d = Vector3.Distance(transform.position, col.transform.position);  
            // Distance docs 
            if (d < minDist)
            {
                minDist     = d;
                closest     = col.transform;
            }
        }

        // 3) Inspector 필드에 할당
        nearestEnemy = closest;
        
        if (closest && minDist <= Weapon_Range_Radius)
        {
            isEnemyInAlertRange = true;
        }
        else
        {
            isEnemyInAlertRange = false;
        }
    }
    
    private void RotateTowardsNearest()
    {
        if (!nearestEnemy) return;

        // 바라볼 방향 계산 (Y축 고정)
        Vector3 lookPos = nearestEnemy.position;
        lookPos.y = transform.position.y;
        transform.LookAt(lookPos);
    }

    // Inspector에서 항상 반경 시각화
    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);  
        
        // 경고 반경 (파란색)
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, Weapon_Range_Radius);
        
        if (nearestEnemy != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(transform.position, nearestEnemy.position);
        }
    }
}