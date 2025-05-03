using UnityEngine;

[CreateAssetMenu(menuName = "CameraStrategies/FollowCamera")]
public class FollowCameraStrategy : CameraStrategy {
    public Vector3 offset = new Vector3(0, 15, -15);
    // 수치 높은게 더 몰입감있어보여서 다시 올림 
    public float smoothTime = 1f;
    public float rotationSmoothTime = 0.2f; // 회전 부드럽기
    public Transform target;

    private Vector3 currentVelocity = Vector3.zero;
    private Quaternion currentRotationVelocity;

    public override void UpdateCamera(Transform cameraTransform) {
        if (target == null) return;

        // 위치 계산
        Vector3 desiredPosition = target.position + offset;
        cameraTransform.position = Vector3.SmoothDamp(
            cameraTransform.position,
            desiredPosition,
            ref currentVelocity,
            smoothTime
        );

        // 회전 방향 계산
        Vector3 directionToTarget = target.position - cameraTransform.position;
        if (directionToTarget.sqrMagnitude > 0.001f) {
            Quaternion targetRotation = Quaternion.LookRotation(directionToTarget.normalized);
            cameraTransform.rotation = Quaternion.Slerp(
                cameraTransform.rotation,
                targetRotation,
                Time.deltaTime / rotationSmoothTime
            );
        }
    }

    public void SetTarget(Transform target)
    {
        this.target = target;
    }
}