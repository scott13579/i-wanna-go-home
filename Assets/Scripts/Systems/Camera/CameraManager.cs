using System.Collections.Generic;
using UnityEngine;

public class CameraManager : MonoSingleton<CameraManager>
{
    [SerializeField] private CameraStrategy cameraStrategy; // 내부적으로 전략만 관리
    [SerializeField] private Transform target; // 타겟 (또는 Manager한테 물어볼 수도 있음)
    public float moveSpeed = 1f;
    public float rotateSpeed = 1f;

    public float MoveSpeed
    {
        get => moveSpeed;
        set => moveSpeed = Mathf.Max(0f, value);  // 음수 값을 방지하고, 최소 0으로 제한
    }

    public float RotateSpeed
    {
        get => rotateSpeed;
        set => rotateSpeed = Mathf.Max(0f, value); // 음수 값을 방지하고, 최소 0으로 제한
    }

    public CameraStrategy GetCurrentStrategy()
    {
        return cameraStrategy;
    }

    public void SetStrategy(CameraStrategy newStrategy, List<Transform> path = null)
    {
        cameraStrategy = newStrategy;

        if (newStrategy is CinematicCameraStrategy cinematicStrategy && path != null)
        {
            // cinematicStrategy.SetPath(path);
        }
    }

    public void SetStrategy(CameraStrategy newStrategy, Transform target = null)
    {
        cameraStrategy = newStrategy;

        if (newStrategy is FollowCameraStrategy followCameraStrategy && target != null )
        {
            followCameraStrategy.SetTarget(target);
        }
    }
}