using UnityEngine;

[CreateAssetMenu(menuName = "CameraStrategies/FollowCamera")]
public class FollowCameraStrategy : CameraStrategy {
    public Vector3 offset = new Vector3(0, 15, -8); // 카메라와 타겟 사이의 오프셋 
    public float smoothSpeed = 10f; // 부드럽게 따라가는 속도
    public Transform target;
    
    // 추가적인 부드러운 이동을 위한 속도
    private Vector3 currentVelocity = Vector3.zero;
    
    public override void UpdateCamera(Transform cameraTransform) {
        if (target == null) return;

        // 타겟 위치에 오프셋을 더한 원하는 카메라 위치
        Vector3 desiredPosition = target.position + offset;

        // 부드럽게 카메라를 이동시킴 (SmoothDamp 사용)
        cameraTransform.position = Vector3.SmoothDamp(
            cameraTransform.position, 
            desiredPosition, 
            ref currentVelocity, 
            smoothSpeed * Time.deltaTime
        );

        // 카메라가 타겟을 부드럽게 바라보도록 회전 (Slerp 사용)
        Quaternion desiredRotation = Quaternion.LookRotation(target.position - cameraTransform.position);
        cameraTransform.rotation = Quaternion.Slerp(cameraTransform.rotation, desiredRotation, smoothSpeed * Time.deltaTime);
    }

    public void SetTarget(Transform newTarget) {
        target = newTarget;   
    }
}