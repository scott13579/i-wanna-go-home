using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DraggableItem : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IDragHandler
{
    public GameObject previewPrefab;
    public GameObject itemPrefabToDrop; // 실제 Content에 들어갈 프리팹

    public static GameObject currentDraggedItem; // 실제 드롭될 대상 전달용

    private GameObject previewInstance;
    private RectTransform previewRect;
    private Canvas canvas;
    
    private CanvasGroup canvasGroup;
    private RectTransform rectTransform;
    

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (previewInstance == null)
        {
            previewInstance = Instantiate(previewPrefab, canvas.transform);
            previewRect = previewInstance.GetComponent<RectTransform>();
            previewRect.pivot = new Vector2(0.5f, 0.5f); // 마우스 중심 기준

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
    
  
    
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (previewInstance != null)
            previewInstance.SetActive(false); // 프리뷰 숨김

        canvasGroup.blocksRaycasts = false;

        currentDraggedItem = itemPrefabToDrop; // 드롭할 대상 기억
    }

    public void OnDrag(PointerEventData eventData)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvas.transform as RectTransform,
            eventData.position,
            canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera,
            out Vector2 localPos);

        rectTransform.anchoredPosition = localPos;
    }
    
    public void OnEndDrag(PointerEventData eventData)
    {
        if (previewInstance != null)
        {
            Destroy(previewInstance);
            previewInstance = null;
        }

        currentDraggedItem = null;
        
        canvasGroup.blocksRaycasts = true;
        Debug.Log("드래그 끝");
    }

    private void UpdatePreviewPosition(PointerEventData eventData)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            previewRect.parent as RectTransform,
            eventData.position,
            null, // Overlay 모드일 땐 camera = null
            out Vector2 localPos);

        previewRect.anchoredPosition = localPos;
    }
}