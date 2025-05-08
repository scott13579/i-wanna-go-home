using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class MainSceneCameraController : MonoSingleton<MainSceneCameraController>
{
    public Transform InitPosition;
    public List<Transform> GameStartPath;
    public List<Transform> MyPath;
    public List<Transform> ShopPath;
    public List<Transform> OptionPath;

    public void ChangeStrategygameStartPath()
    {
        CameraManager.Instance.SetStrategy(ScriptableObject.CreateInstance<CinematicCameraStrategy>(), GameStartPath);
    }

    public void ChangeStrategyMyPath()
    {
         CameraManager.Instance.SetStrategy(ScriptableObject.CreateInstance<CinematicCameraStrategy>(), MyPath);
    }

    public void ChangeStrategyShopPath()
    {
        CameraManager.Instance.SetStrategy(ScriptableObject.CreateInstance<CinematicCameraStrategy>(), ShopPath);
    }

    public void ChangeStrategySettingPath()
    {
        CameraManager.Instance.SetStrategy(ScriptableObject.CreateInstance<CinematicCameraStrategy>(), OptionPath);
    }


    public void MoveToInitialCameraPosition()
    {
        var strategy = ScriptableObject.CreateInstance<CinematicCameraStrategy>();

        // 초기 위치용 Transform을 하나 생성해서 설정
        GameObject tempTarget = new GameObject("InitialCameraTarget");
        tempTarget.transform.position = InitPosition.position;
        tempTarget.transform.rotation = InitPosition.rotation;

        strategy.SetPath(new List<Transform> { tempTarget.transform });
        CameraManager.Instance.SetStrategy(strategy, new List<Transform>());
    }
}