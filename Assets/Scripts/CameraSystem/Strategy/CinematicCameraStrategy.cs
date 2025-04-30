using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "CameraStrategies/CinematicCamera")]
public class CinematicCameraStrategy : CameraStrategy {
    public float moveSpeed = 10f; // 이동 속도
    public float rotateSpeed = 5f; // 회전 속도

    public List<Transform> pathList = new(); // 외부에서 설정 또는 스크립트에서 설정 가능
    public void SetPath(List<Transform> path) => pathList = path;

    private int currentIndex = 0; // 현재 타겟 인덱스
    private Transform currentTarget; // 현재 타겟
    
    public System.Action OnPathFinished; // 콜백 등록

    public override void UpdateCamera(Transform cameraTransform, Transform unusedTarget) {
        if (pathList.Count == 0 || currentIndex >= pathList.Count) return;
        // 이동 시작을 위한 초기화 (최초 1번만)
        currentTarget = pathList[currentIndex];

        // 카메라 이동
        cameraTransform.position = Vector3.Lerp(cameraTransform.position, currentTarget.position, Time.deltaTime * moveSpeed);
        cameraTransform.rotation = Quaternion.Slerp(cameraTransform.rotation, currentTarget.rotation, Time.deltaTime * rotateSpeed);

        // 타겟에 도달하면 이동을 멈추고, 마지막 지점에서는 더 이상 이동하지 않음
        if (HasReachedTarget(cameraTransform)) {
            cameraTransform.position = currentTarget.position;
            cameraTransform.rotation = currentTarget.rotation;

            // 경로의 끝에 도달하면 멈춤
            currentIndex++;
            
            // 마지막 타겟까지 도달했으면 콜백 실행
            if (currentIndex >= pathList.Count && OnPathFinished != null) {
                OnPathFinished.Invoke();
                OnPathFinished = null; // 중복 호출 방지
            }
        }
    }

    private bool HasReachedTarget(Transform cameraTransform) {
        // 타겟에 도달한 조건을 간단히 체크
        return Vector3.Distance(cameraTransform.position, currentTarget.position) < 0.05f &&
               Quaternion.Angle(cameraTransform.rotation, currentTarget.rotation) < 5f;
    }
    
    
}


