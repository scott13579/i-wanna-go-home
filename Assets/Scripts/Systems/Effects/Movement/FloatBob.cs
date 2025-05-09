using UnityEngine;

public class FloatBobEffect : MonoBehaviour, IEffect
{
    [SerializeField] private string effectName = "FloatBob";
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
    public float bobHeight = 0.5f;
    public float bobSpeed = 1f;

    private Vector3 startPos;

    void Awake()
    {
        startPos = transform.localPosition;
        EffectManager.Instance?.RegisterEffect(this);
    }

    void Update()
    {
        if (!isPlaying) return;

        float offset = Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.localPosition = startPos + new Vector3(0, offset, 0);
    }

    public void Play() => isPlaying = true;

    public void Stop()
    {
        isPlaying = false;
        transform.localPosition = startPos;
    }
}