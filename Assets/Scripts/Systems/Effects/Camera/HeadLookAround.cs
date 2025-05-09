using UnityEngine;

public class HeadLookAroundEffect : MonoBehaviour, IEffect
{
    [SerializeField] private string effectName = "HeadLookAround";
    public string EffectKey => $"{gameObject.name}.{effectName}";

    [Header("초기 실행 여부")]
    [SerializeField] private bool isPlaying = false;
    public bool IsPlaying
    {
        get => isPlaying;
        set
        {
            isPlaying = value;
            if (isPlaying) Play();
            else Stop();
        }
    }

    [Header("설정")]
    public float autoLookAngle = 7f;
    public float autoLookSpeed = 0.2f;
    public float mouseSensitivity = 0.2f;
    public float mouseClampAngle = 30f;

    private Quaternion initialRotation;
    private Vector2 accumulatedMouseRotation;
    private float timeOffset;

    private void Awake()
    {
        initialRotation = transform.localRotation;
        timeOffset = Random.Range(0f, 100f);
        EffectManager.Instance?.RegisterEffect(this);
    }

    private void Update()
    {
        if (!isPlaying) return;

        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * 0.166f;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * 0.166f;

        accumulatedMouseRotation.x += mouseX;
        accumulatedMouseRotation.y += mouseY;

        accumulatedMouseRotation.x = Mathf.Clamp(accumulatedMouseRotation.x, -mouseClampAngle, mouseClampAngle);
        accumulatedMouseRotation.y = Mathf.Clamp(accumulatedMouseRotation.y, -mouseClampAngle, mouseClampAngle);

        float mouseYaw = accumulatedMouseRotation.x;
        float mousePitch = -accumulatedMouseRotation.y;

        float time = Time.time + timeOffset;
        float autoYaw = (Mathf.PerlinNoise(time * autoLookSpeed, 0f) * 2f - 1f) * autoLookAngle;
        float autoPitch = (Mathf.PerlinNoise(0f, time * autoLookSpeed) * 2f - 1f) * autoLookAngle * 0.5f;

        float rollAngle = Mathf.Lerp(5f, -5f, (mouseYaw + mouseClampAngle) / (mouseClampAngle * 2f));

        Quaternion mouseRotation = Quaternion.Euler(mousePitch, mouseYaw, rollAngle);
        Quaternion autoRotation = Quaternion.Euler(autoPitch, autoYaw, 0f);

        transform.localRotation = initialRotation * mouseRotation * autoRotation;
    }

    public void Play() => isPlaying = true;

    public void Stop()
    {
        isPlaying = false;
        accumulatedMouseRotation = Vector2.zero;
        transform.localRotation = initialRotation;
    }
}
