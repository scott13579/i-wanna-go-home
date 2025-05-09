using UnityEngine;

public class TailFollowEffect : MonoBehaviour, IEffect
{
    [SerializeField] private string effectName = "TailFollow";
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
    public Transform target;
    public float followSpeed = 5f;

    private Vector3 offset;

    void Awake()
    {
        if (target == null)
            Debug.LogWarning($"{EffectKey}: 타겟이 설정되지 않았습니다.");

        offset = transform.position - (target != null ? target.position : Vector3.zero);
        EffectManager.Instance?.RegisterEffect(this);
    }

    void Update()
    {
        if (!isPlaying || target == null) return;

        Vector3 desiredPosition = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, desiredPosition, followSpeed * Time.deltaTime);
    }

    public void Play() => isPlaying = true;

    public void Stop()
    {
        isPlaying = false;
        // 필요 시 정지 시 위치 고정 등 로직 추가
    }
}