using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;      // 따라갈 대상 (플레이어)
    [SerializeField] private Vector3 offset = new Vector3(0, 15, -10);  // 카메라 위치 오프셋

    void LateUpdate()
    {
        if (target == null) return;

        // 위치 이동
        transform.position = target.position + offset;

        // 항상 타겟 바라보기 (선택)
        transform.LookAt(target);
    }
}