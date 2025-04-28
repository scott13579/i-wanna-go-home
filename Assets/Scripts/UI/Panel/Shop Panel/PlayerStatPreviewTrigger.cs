using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PlayerStatPreviewTrigger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("플레이어 스탯 프리뷰 프리팹")]
    public GameObject playerStatPreviewPrefab;

    private GameObject previewInstance;
    private RectTransform previewRect;
    private Canvas canvas;
    private RectTransform rectTransform;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (previewInstance == null && playerStatPreviewPrefab != null)
        {
            previewInstance = Instantiate(playerStatPreviewPrefab, canvas.transform);
            previewRect = previewInstance.GetComponent<RectTransform>();
            previewRect.pivot = new Vector2(0.5f, 0.5f);

            foreach (var g in previewInstance.GetComponentsInChildren<Graphic>())
            {
                g.raycastTarget = false;
            }

            UpdatePreviewPosition(eventData);
        }
    }


    public void OnPointerExit(PointerEventData eventData)
    {
        if (previewInstance != null)
        {
            Destroy(previewInstance);
            previewInstance = null;
        }
    }

    private void UpdatePreviewPosition(PointerEventData eventData)
    {
        if (previewRect == null)
            return;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvas.transform as RectTransform,
            eventData.position,
            null,
            out Vector2 localPos);

        previewRect.anchoredPosition = localPos;
    }
}