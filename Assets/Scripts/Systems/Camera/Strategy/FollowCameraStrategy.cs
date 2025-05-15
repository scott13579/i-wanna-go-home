using UnityEngine;

[CreateAssetMenu(menuName = "CameraStrategies/FollowCamera")]
public class FollowCameraStrategy : CameraStrategy {
    public Vector3 offset = new Vector3(0, 8, -6);
    public static Vector3 defaultPos = Vector3.zero;

    public float smoothTime = .1f;
    public float rotationSmoothTime = 0.8f;
    public float wallCheckDistance = 26f;
    public float pushBackStrength = 5f;

    public float cameraDistance = 17f;

    public Transform target;
    private Vector3 currentVelocity = Vector3.zero;

    private LayerMask wallLayer;

    public override void UpdateCamera(Transform cameraTransform) {
        if (target == null) return;

        // 1. Wall 레이어 자동 설정
        if (wallLayer == 0)
            wallLayer = 1 << LayerMask.NameToLayer("Wall");

        // 2. 기본 카메라 위치
        Vector3 desiredPosition = target.position + offset;
        Vector3 pushDirection = Vector3.zero;

        // 3. 절대 상하좌우 방향에서 벽 확인 (월드 기준)
        Vector3[] directions = new Vector3[] {
            Vector3.right,   // 오른쪽 (월드 +X)
            Vector3.left,    // 왼쪽   (월드 -X)
            Vector3.forward, // 앞     (월드 +Z)
            Vector3.back     // 뒤     (월드 -Z)
        };

        foreach (Vector3 dir in directions) {
            Ray ray = new Ray(target.position, dir);

            if (Physics.Raycast(ray, out RaycastHit hit, wallCheckDistance, wallLayer)) {
                float t = hit.distance / wallCheckDistance; // 0(가까움) ~ 1(멀리 있음)
                float distanceFactor = (1 - t) * (1 - t);   // (1 - t)^2
                pushDirection -= dir.normalized * distanceFactor;
            }
        }

        // 4. 밀어내기 적용
        desiredPosition += pushDirection * pushBackStrength;

        // 5. 위치 이동
        // cameraTransform.position = Vector3.SmoothDamp(
        //     cameraTransform.position,
        //     desiredPosition,
        //     ref currentVelocity,
        //     smoothTime
        // );
        cameraTransform.position = desiredPosition;
        
        // 6. 회전
        Vector3 directionToTarget = target.position - cameraTransform.position;
        if (directionToTarget.sqrMagnitude > 0.01f) {
            Quaternion targetRotation = Quaternion.LookRotation(directionToTarget.normalized);
            cameraTransform.rotation = Quaternion.Slerp(
                cameraTransform.rotation,
                targetRotation,
                Time.deltaTime / rotationSmoothTime
            );
        }
        
        Vector3 lookDir = (cameraTransform.position - target.position).normalized;
        cameraTransform.position = target.position + lookDir * cameraDistance;
    }

    public void SetTarget(Transform target) {
        this.target = target;
    }
}
