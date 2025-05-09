using UnityEngine;

public class ElasticBounceEffect : MonoBehaviour, IEffect
{
    [SerializeField] private string effectName = "ElasticBounce";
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
    public float bounceHeight = 1f;
    public float bounceSpeed = 3f;

    private Vector3 startPosition;

    void Awake()
    {
        startPosition = transform.localPosition;
        EffectManager.Instance?.RegisterEffect(this);
    }

    void Update()
    {
        if (!isPlaying) return;

        float offset = Mathf.Abs(Mathf.Sin(Time.time * bounceSpeed)) * bounceHeight;
        transform.localPosition = startPosition + new Vector3(0, offset, 0);
    }

    public void Play() => isPlaying = true;

    public void Stop()
    {
        isPlaying = false;
        transform.localPosition = startPosition;
    }
}