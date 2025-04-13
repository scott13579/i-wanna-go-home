using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class OutlineGlowEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    private Outline outline;

    // 황금색 계열
    private Color goldenColor = new Color(1f, 0.84f, 0.2f, 1f);

    private void Awake()
    {
        outline = GetComponent<Outline>();
        if (outline != null)
        {
            outline.effectDistance = Vector2.zero;
            outline.enabled = false;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (outline != null)
        {
            outline.enabled = true;
            outline.effectColor = goldenColor;
            outline.effectDistance = new Vector2(5f, 5f); // 반짝이는 효과
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (outline != null)
        {
            outline.enabled = false;
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (outline != null)
        {
            // 클릭 시 더 진하거나 넓게 퍼지게
            outline.effectColor = new Color(1f, 0.9f, 0.3f, 1f); // 더 빛나는 황금
            outline.effectDistance = new Vector2(5f, 5f);
        }
    }
}
