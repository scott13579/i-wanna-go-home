using UnityEngine;

public class BreathingMotionEffect : MonoBehaviour, IEffect
{
    [SerializeField] private string effectName = "BreathingMotion";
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
    public float inhaleAmount = 0.02f;
    public float breathSpeed = 1f;

    private Vector3 startScale;

    private void Awake()
    {
        startScale = transform.localScale;
        EffectManager.Instance?.RegisterEffect(this);
    }

    private void Update()
    {
        if (!isPlaying) return;

        float scale = 1f + Mathf.Sin(Time.time * breathSpeed) * inhaleAmount;
        transform.localScale = startScale * scale;
    }

    public void Play() => isPlaying = true;

    public void Stop()
    {
        isPlaying = false;
        transform.localScale = startScale;
    }
}