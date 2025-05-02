using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class MainSceneCameraController :MonoSingleton<MainSceneCameraController> {
    
    //컨트롤러를 외부(UI)에서 제어하기 위해서 Singleton으로의 수정의 소요가 있음.

    public List<Transform> GameStartPath;
    public List<Transform> SettingPath;
    
    // 초기 카메라 상태 저장용
    private Vector3 initialCameraPosition;
    private Quaternion initialCameraRotation;
    
    // 경로를 수동으로 추가할 경우에는 이런식으로, 다른 방식으로도 사용 가능
    // TODO: 이건 메인 화면 좌측 버튼 패널에 연결하면 되는 요소.
    private void Start() {
        // TODO: 속도 조절도 여기서 가능하게 할 수 있음.
        // 아래는 확인용으로 일단 남겨둠
        // CameraManager.Instance.SetStrategy(ScriptableObject.CreateInstance<CinematicCameraStrategy>(), GameStartPath);
        
        Camera mainCam = Camera.main;
        
        if (mainCam != null) {
            initialCameraPosition = mainCam.transform.position;
            initialCameraRotation = mainCam.transform.rotation;
            Debug.Log("초기 카메라 위치 저장 완료");
        }
    }

    public void ChangeStrategygameStartPath() {
        CameraManager.Instance.SetStrategy(ScriptableObject.CreateInstance<CinematicCameraStrategy>(), GameStartPath);
    }

    public void ChangeStrategySettingPath(){
        CameraManager.Instance.SetStrategy(ScriptableObject.CreateInstance<CinematicCameraStrategy>(), SettingPath);

    }
    
    
    public void MoveToInitialCameraPosition() {
        var strategy = ScriptableObject.CreateInstance<CinematicCameraStrategy>();
        
        // 초기 위치용 Transform을 하나 생성해서 설정
        GameObject tempTarget = new GameObject("InitialCameraTarget");
        tempTarget.transform.position = initialCameraPosition;
        tempTarget.transform.rotation = initialCameraRotation;

        strategy.SetPath(new List<Transform> { tempTarget.transform });
        CameraManager.Instance.SetStrategy(strategy, new List<Transform>());
    }
    
}
