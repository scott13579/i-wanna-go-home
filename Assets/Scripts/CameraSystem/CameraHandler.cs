using System;
using UnityEngine;

public class CameraHandler : MonoBehaviour {

    [SerializeField] private CameraManager cameraManager;

    private void Start() {
        cameraManager = CameraManager.Instance;
    }

    private void LateUpdate() {
        var strategy = cameraManager.GetCurrentStrategy();
        if (strategy != null) {
            strategy.UpdateCamera(transform, cameraManager.GetTarget());
        }
    }
}
