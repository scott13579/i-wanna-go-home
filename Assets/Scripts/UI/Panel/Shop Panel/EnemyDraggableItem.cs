using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class EnemyDraggableItem : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IDragHandler
{
    [Header("프리뷰 프리팹 (마우스 오버시 보여줄 것)")]
    public GameObject enemyPreviewPrefab;
    
    [Header("드롭될 실제 아이템 프리팹")]
    public EnemyDraggableItem enemyItemPrefabToDrop;

    public GameObject enemyDragPrefab;
    public static EnemyDraggableItem currentEnemyDraggingItem;
    public static Transform enemyOriginSlot;

    private GameObject enemyPreviewInstance;
    private RectTransform enemyPreviewRect;
    private Canvas enemyCanvas;
    private CanvasGroup enemyCanvasGroup;
    private RectTransform enemyRectTransform;

    private GameObject enemyDragInstance;
    private RectTransform enemyDragRectTransform;

    private Image enemyItemImage;
    private bool enemyDropSucceeded = false;

    private Vector2 enemyDragOffset;

    void Awake()
    {
        enemyCanvasGroup = GetComponent<CanvasGroup>();
        if (enemyCanvasGroup == null)
            enemyCanvasGroup = gameObject.AddComponent<CanvasGroup>();

        enemyRectTransform = GetComponent<RectTransform>();
        enemyCanvas = GetComponentInParent<Canvas>();
        enemyItemImage = GetComponentInChildren<Image>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        currentEnemyDraggingItem = this;

        if (enemyPreviewInstance == null)
        {
            enemyPreviewInstance = Instantiate(enemyPreviewPrefab, enemyCanvas.transform);
            enemyPreviewRect = enemyPreviewInstance.GetComponent<RectTransform>();
            enemyPreviewRect.pivot = new Vector2(0.5f, 0.5f);

            foreach (var g in enemyPreviewInstance.GetComponentsInChildren<Graphic>())
                g.raycastTarget = false;

            var previewImage = enemyPreviewInstance.GetComponentInChildren<Image>();
            if (previewImage != null && enemyItemImage != null)
                previewImage.sprite = enemyItemImage.sprite;

            UpdateEnemyPreviewPosition(eventData);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (enemyPreviewInstance != null)
        {
            Destroy(enemyPreviewInstance);
            enemyPreviewInstance = null;
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        enemyOriginSlot = this.transform.parent;

        enemyDragInstance = Instantiate(enemyDragPrefab, enemyCanvas.transform);
        enemyDragRectTransform = enemyDragInstance.GetComponent<RectTransform>();

        enemyDragRectTransform.pivot = new Vector2(0.5f, 0.5f);

        UpdateEnemyDragPosition(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        UpdateEnemyDragPosition(eventData);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        enemyOriginSlot = null;

        if (enemyDragInstance != null)
        {
            Destroy(enemyDragInstance);
        }
    }

    private void UpdateEnemyPreviewPosition(PointerEventData eventData)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            enemyPreviewRect.parent as RectTransform,
            eventData.position,
            null,
            out Vector2 localPos);

        enemyPreviewRect.anchoredPosition = localPos;
    }

    private void UpdateEnemyDragPosition(PointerEventData eventData)
    {
        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            enemyCanvas.transform as RectTransform,
            eventData.position,
            null,
            out localPoint);

        if (enemyDragRectTransform != null)
        {
            enemyDragRectTransform.anchoredPosition = localPoint;
        }
    }

    public void NotifyEnemyDropSuccess()
    {
        enemyDropSucceeded = true;
    }
}
