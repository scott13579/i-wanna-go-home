using UnityEngine;

[CreateAssetMenu(menuName = "CameraStrategies/FollowCamera")]
public class FollowCameraStrategy : CameraStrategy {
    // 카메라 기본 설정
    public Vector3 offset = new Vector3(0, 8, -6); // 카메라의 기본 위치 설정 (대상과의 상대적 위치)
    public float smoothTime = 0.1f; // 카메라 이동의 부드러움 설정
    public float rotationSmoothTime = 0.8f; // 카메라 회전의 부드러움 설정

    // 벽 감지 설정
    public float wallCheckDistance = 20f; // 벽을 감지할 최대 거리
    public float pushBackStrength = 5f; // 벽과 충돌했을 때 카메라 밀어내는 강도

    // 밀어내기 거리 설정
    public float minPushDistance = 0.1f; // 벽과의 최소 거리 (이 값 이하일 때 밀어내기 효과 강하게 적용)
    public float maxPushDistance = 1f; // 벽과의 최대 거리 (이 값 이상일 때 밀어내기 효과 약하게 적용)

    // 대상 설정
    public Transform target; // 카메라가 따라갈 대상 객체

    // 내부 변수들
    private Vector3 currentVelocity = Vector3.zero; // 카메라의 현재 속도 (SmoothDamp 함수에서 사용)
    private LayerMask wallLayer; // 벽 감지 레이어

    // 벽 감지 방향 설정 (월드 좌표 기준)
    private Vector3[] directions = new Vector3[] {
        Vector3.right,   // 오른쪽 (월드 +X)
        Vector3.left,    // 왼쪽   (월드 -X)
        Vector3.forward, // 앞     (월드 +Z)
        Vector3.back     // 뒤     (월드 -Z)
    };

    // 카메라 업데이트 메서드
    public override void UpdateCamera(Transform cameraTransform) {
        if (target == null) return; // 대상이 없으면 업데이트 하지 않음

        // 1. Wall 레이어 자동 설정
        if (wallLayer == 0)
            wallLayer = 1 << LayerMask.NameToLayer("Wall");

        // 2. 기본 카메라 위치 계산
        Vector3 desiredPosition = target.position + offset;
        Vector3 pushDirection = Vector3.zero;

        // 3. 벽 감지 및 밀어내기 계산 (월드 기준으로)
        foreach (Vector3 dir in directions) {
            Ray ray = new Ray(target.position, dir);
            Debug.DrawRay(target.position, dir * wallCheckDistance, Color.red); // 디버깅용 레이

            // 벽을 감지했을 때
            if (Physics.Raycast(ray, out RaycastHit hit, wallCheckDistance, wallLayer)) {
                // 거리 비율 계산 (minPushDistance와 maxPushDistance 사이에서 값이 매핑됨)
                float t = Mathf.InverseLerp(minPushDistance, maxPushDistance, hit.distance); 
                
                // 비선형 거리 강도 적용 (거리 비율을 제곱하여, 벽에 가까울수록 더 강하게 밀어내기)
                float distanceFactor = Mathf.Pow(1 - t, 2);

                // 벽의 방향에 따라 밀어내기 방향 결정
                pushDirection -= dir.normalized * distanceFactor;
            }
        }

        // 4. 밀어내기 효과를 적용
        desiredPosition += pushDirection * pushBackStrength;

        // 5. 카메라 위치를 부드럽게 이동
        cameraTransform.position = Vector3.SmoothDamp(
            cameraTransform.position,
            desiredPosition,
            ref currentVelocity,
            smoothTime
        );

        // 6. 카메라 회전
        Vector3 directionToTarget = target.position - cameraTransform.position;
        if (directionToTarget.sqrMagnitude > 0.01f) { // 대상이 충분히 멀리 있을 경우만 회전
            Quaternion targetRotation = Quaternion.LookRotation(directionToTarget.normalized);
            cameraTransform.rotation = Quaternion.Slerp(
                cameraTransform.rotation,
                targetRotation,
                Time.deltaTime / rotationSmoothTime
            );
        }
    }

    // 카메라의 대상 설정
    public void SetTarget(Transform target) {
        this.target = target; // 카메라가 따라갈 대상을 설정
    }
}
