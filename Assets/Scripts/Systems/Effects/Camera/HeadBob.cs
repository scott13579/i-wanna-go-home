using UnityEngine;

public class HeadBobEffect : MonoBehaviour, IEffect
{
    [SerializeField] private string effectName = "HeadBob";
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
    public float bobAmount = 0.05f;
    public float bobSpeed = 10f;

    private Vector3 initialPos;

    private void Awake()
    {
        initialPos = transform.localPosition;
        EffectManager.Instance?.RegisterEffect(this);
    }

    private void Update()
    {
        if (!isPlaying) return;

        float bob = Mathf.Sin(Time.time * bobSpeed) * bobAmount;
        transform.localPosition = initialPos + new Vector3(0, bob, 0);
    }

    public void Play() => isPlaying = true;
    public void Stop()
    {
        isPlaying = false;
        transform.localPosition = initialPos;
    }
}