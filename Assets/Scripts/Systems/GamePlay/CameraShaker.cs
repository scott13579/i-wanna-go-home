using UnityEngine;

public class CameraShaker : MonoBehaviour
{
    public static CameraShaker Instance { get; private set; }

    [SerializeField] private float shakeDuration = 0.3f;
    [SerializeField] private float shakeMagnitude = 0.2f;

    private Vector3 originalPos;
    private float currentShakeTime = 0f;
    private bool isEnabled = true;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        originalPos = transform.localPosition;
    }

    private void Update()
    {
        if (!isEnabled) return;

        if (currentShakeTime > 0)
        {
            transform.localPosition = originalPos + Random.insideUnitSphere * shakeMagnitude;
            currentShakeTime -= Time.deltaTime;
        }
        else
        {
            transform.localPosition = originalPos;
        }
    }

    public void Shake()
    {
        if (!isEnabled) return;

        currentShakeTime = shakeDuration;
    }

    public void SetEnabled(bool enable)
    {
        isEnabled = enable;

        if (!enable)
        {
            currentShakeTime = 0;
            transform.localPosition = originalPos;
        }
    }
}