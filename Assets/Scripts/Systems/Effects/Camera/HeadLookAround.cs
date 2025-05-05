using UnityEngine;

public class HeadLookAround : MonoBehaviour
{
    [Header("활성화 여부")]
    public bool isEnabled = true;

    [Header("자동 회전 범위 (도)")]
    public float autoLookAngle = 7f;

    [Header("자동 회전 속도")]
    public float autoLookSpeed = 0.2f;

    [Header("마우스 영향도")]
    public float mouseSensitivity = 0.2f;

    [Header("마우스 누적 각도 제한")]
    public float mouseClampAngle = 30f;

    private Quaternion initialRotation;
    private Vector2 accumulatedMouseRotation; // 누적 마우스 회전
    private float timeOffset;

    void Start()
    {
        initialRotation = transform.localRotation;
        timeOffset = Random.Range(0f, 100f);
    }

    void Update()
    {
        if (!isEnabled) return;

        // 마우스 이동 누적 (1/6 감도 적용)
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * 0.166f; // 1/6
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * 0.166f;

        accumulatedMouseRotation.x += mouseX;
        accumulatedMouseRotation.y += mouseY;

        // 제한 각도 적용
        accumulatedMouseRotation.x = Mathf.Clamp(accumulatedMouseRotation.x, -mouseClampAngle, mouseClampAngle);
        accumulatedMouseRotation.y = Mathf.Clamp(accumulatedMouseRotation.y, -mouseClampAngle, mouseClampAngle);

        // 마우스 회전값 → Yaw(Pan), Pitch(Tilt)
        float mouseYaw = accumulatedMouseRotation.x;
        float mousePitch = -accumulatedMouseRotation.y;

        // 자동 회전
        float time = Time.time + timeOffset;
        float autoYaw = (Mathf.PerlinNoise(time * autoLookSpeed, 0f) * 2f - 1f) * autoLookAngle;
        float autoPitch = (Mathf.PerlinNoise(0f, time * autoLookSpeed) * 2f - 1f) * autoLookAngle * 0.5f;

        // 롤 효과 추가 (고개가 기울어지는 느낌)
        float rollAngle = Mathf.Lerp(5f, -5f, (mouseYaw + mouseClampAngle) / (mouseClampAngle * 2f)); // 좌우에 따라 -5~5도

        Quaternion mouseRotation = Quaternion.Euler(mousePitch, mouseYaw, rollAngle);
        Quaternion autoRotation = Quaternion.Euler(autoPitch, autoYaw, 0f);

        transform.localRotation = initialRotation * mouseRotation * autoRotation;
    }

}