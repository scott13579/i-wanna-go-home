using System.Collections.Generic;
using UnityEngine;

public class CameraManager : MonoSingleton<CameraManager>
{
    [SerializeField] private CameraStrategy cameraStrategy; // 내부적으로 전략만 관리
    [SerializeField] private Transform target; // 타겟 (또는 Manager한테 물어볼 수도 있음)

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