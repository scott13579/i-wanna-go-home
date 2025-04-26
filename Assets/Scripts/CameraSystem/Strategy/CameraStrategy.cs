using UnityEngine;

public abstract class CameraStrategy : ScriptableObject {
    public abstract void UpdateCamera(Transform cameraTransform, Transform targetTransform);
}
