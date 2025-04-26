# 카메라 역할은 카메라가
카메라 내에 넣는 코드
Camera 내에 CameraController만 할당

## Camera System (Strategy Pattern)

이 시스템은 Unity에서 다양한 카메라 동작을 전략 패턴으로 구현하여, 씬에 따라 카메라 동작을 유연하게 변경할 수 있도록 설계된 시스템입니다.

## 폴더 구조

/CameraSystem <br>├── CameraController.cs // 카메라 제어를 담당하는 스크립트 <br>├── CameraStrategy.cs // 전략의 base 클래스 (추상 클래스) <br>├── FollowCameraStrategy.cs // 플레이어를 따라가는 카메라 전략 <br>├── FixedCameraStrategy.cs // 고정된 위치에서 바라보는 카메라 전략 <br>└── ... (다른 전략들)


## 사용 방법

### 1. 전략 스크립트 생성

먼저, `CameraStrategy`를 상속받은 카메라 전략을 생성합니다. 예를 들어, `FollowCameraStrategy`는 플레이어를 따라가는 카메라를 구현합니다.

```csharp
[CreateAssetMenu(menuName = "CameraStrategies/FollowCamera")]
public class FollowCameraStrategy : CameraStrategy
{
    public Vector3 offset = new Vector3(0, 5, -8);
    public float smoothSpeed = 10f;

    public override void UpdateCamera(Transform cameraTransform, Transform targetTransform)
    {
        Vector3 desiredPosition = targetTransform.position + offset;
        cameraTransform.position = Vector3.Lerp(cameraTransform.position, desiredPosition, Time.deltaTime * smoothSpeed);
        cameraTransform.LookAt(targetTransform);
    }
}
```

