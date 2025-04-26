using UnityEngine;

public class CameraController : MonoBehaviour {
    [SerializeField] private CameraStrategy cameraStrategy; // 사용할 카메라 전략
    [SerializeField] private Transform target; // 카메라가 따라갈 타겟

    private void LateUpdate() {
        // 카메라 전략과 타겟이 설정되어 있다면 카메라 업데이트
        if (cameraStrategy != null && target != null) {
            cameraStrategy.UpdateCamera(transform, target);
        }
    }

    // 카메라 전략을 변경하는 함수
    public void SetStrategy(CameraStrategy newStrategy) {
        cameraStrategy = newStrategy;
    }

    // 타겟을 설정하는 함수
    public void SetTarget(Transform newTarget) {
        target = newTarget;
    }
}
