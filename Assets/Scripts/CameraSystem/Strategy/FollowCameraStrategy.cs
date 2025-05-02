using UnityEngine;

[CreateAssetMenu(menuName = "CameraStrategies/FollowCamera")]
public class FollowCameraStrategy : CameraStrategy {
    public Vector3 offset = new Vector3(0, 5, -8); // 카메라와 타겟 사이의 오프셋
    
    public float smoothSpeed = 10f; // 부드럽게 따라가는 속도
    private Transform target;
    
    public override void UpdateCamera(Transform cameraTransform) {
        // 타겟 위치에 오프셋을 더한 원하는 카메라 위치
        Vector3 desiredPosition = target.position + offset;

        // 부드럽게 카메라를 이동시킴
        cameraTransform.position = Vector3.Lerp(cameraTransform.position, desiredPosition, Time.deltaTime * smoothSpeed);

        // 카메라가 항상 타겟을 바라보도록 설정
        cameraTransform.LookAt(target);
    }

    public void SetTarget(Transform target)
    {
        this.target = target;   
    }
}
