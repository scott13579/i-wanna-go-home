카메라 사용 방법에 대해서
사용할 "모든 씬"의 카메라에 "모두 할당"

1. CameraHandler: 실질적으로 동작하는 코드
2. CameraManager: 카메라의 동작 방식과 속도 등을 가지는 코드
    ㄴ 코드의 수정은 CameraManager에서 수행

사용법 1. (수동)
CameraHandler 넣기 -> 필수
CameraManager 넣기 -> 선택, CameraStrategy를 수동 할당 가능
CameraStrategy를 Project>폴더>Create>CameraStrategies에서 만들어 할당
: 한번의 정적인 상태를 유지하는 경우

사용법 2. (코드)
CameraHandler 넣기 -> 필수
CameraManager X
외부에서 CameraManager에 new Strategy()로 할당
: 카메라의 형식이 바뀔 수 있는 경우(단순)

사용법 3. (코드+자동)
CameraHandler 넣기 -> 필수
CameraManager (선택)
MainSceneCameraController 할당(특수 씬용)
: 카메라에 유동적인 값을 넣는 경우의 개별적 컨트롤(복잡)