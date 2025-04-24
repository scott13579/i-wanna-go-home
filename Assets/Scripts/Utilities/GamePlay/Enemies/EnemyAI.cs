using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("감지 및 추적 설정")]
    [Tooltip("플레이어를 감지하는 반경")]
    public float detectionRadius = 10f;
    [Tooltip("추적 시 이동 속도")]
    public float chaseSpeed = 3f;
    [Tooltip("회전 속도")]
    public float rotationSpeed = 5f;
    // 플레이어 Transform 캐싱
    private Transform player;

    void Start()
    {
        FindPlayer();
    }

    void Update()
    {
        ChasePlayer();
    }

    void FindPlayer()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            Debug.LogWarning("EnemyAI: 'Player' 태그를 가진 오브젝트를 찾음.");
            player = playerObj.transform;
        }
        else
            Debug.LogWarning("EnemyAI: 'Player' 태그를 가진 오브젝트를 찾지 못했습니다.");
    }

    void ChasePlayer()
    {
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        // 감지 반경 내에 들어오면 무조건 추적
        if (distance <= detectionRadius)
        {
            Vector3 direction = player.position - transform.position;

            // 방향 벡터가 충분히 크면 회전
            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion targetRot = Quaternion.LookRotation(direction.normalized);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    targetRot,
                    rotationSpeed * Time.deltaTime
                );
            }

            // 플레이어 위치로 계속 이동
            transform.position = Vector3.MoveTowards(
                transform.position,
                player.position,
                chaseSpeed * Time.deltaTime
            );
        }
    }

    // 편의용: 에디터에서 감지 반경 확인
    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}
