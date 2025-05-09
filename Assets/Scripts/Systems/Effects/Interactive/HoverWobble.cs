using UnityEngine;
using UnityEngine.EventSystems;

public class HoverWobbleEffect : MonoBehaviour, IEffect, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private string effectName = "HoverWobble";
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
    public float wobbleAmount = 10f;
    public float wobbleSpeed = 5f;
    
    private bool isHovering;
    private Quaternion initialRotation;

    void Start()
    {
        initialRotation = transform.localRotation;
        EffectManager.Instance?.RegisterEffect(this);
    }

    void Update()
    {
        if (!isPlaying) return;

        if (isHovering)
        {
            float angle = Mathf.Sin(Time.time * wobbleSpeed) * wobbleAmount;
            transform.localRotation = initialRotation * Quaternion.Euler(0, 0, angle);
        }
        else
        {
            transform.localRotation = Quaternion.Lerp(transform.localRotation, initialRotation, Time.deltaTime * 5f);
        }
    }

    public void Play() => isPlaying = true;

    public void Stop()
    {
        isPlaying = false;
        transform.localRotation = initialRotation; // 초기 회전값으로 복원
    }

    public void OnPointerEnter(PointerEventData eventData) => isHovering = true;
    public void OnPointerExit(PointerEventData eventData) => isHovering = false;
}