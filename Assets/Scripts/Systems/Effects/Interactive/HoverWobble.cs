using UnityEngine;
using UnityEngine.EventSystems;

public class HoverWobble : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public float wobbleAmount = 10f;
    public float wobbleSpeed = 5f;
    private bool isHovering;
    private Quaternion initialRotation;

    void Start() => initialRotation = transform.localRotation;

    void Update()
    {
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

    public void OnPointerEnter(PointerEventData eventData) => isHovering = true;
    public void OnPointerExit(PointerEventData eventData) => isHovering = false;
}
