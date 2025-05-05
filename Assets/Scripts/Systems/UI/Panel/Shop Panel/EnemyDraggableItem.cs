using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;

public class EnemyDraggableItem : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IDragHandler, IBeginDragHandler, IEndDragHandler
{
    [Header("프리뷰 프리팹 (마우스 오버시 보여줄 것)")]
    public GameObject previewPrefab;

    [Header("드롭될 실제 아이템 프리팹")]
    public EnemyDraggableItem itemPrefabToDrop; // 실제 Content에 들어갈 프리팹

    public GameObject dragPrefab; // 드래그할 때 보여줄 프리팹
    public static EnemyDraggableItem currentDraggingItem;
    public static Transform originSlot;

    private GameObject previewInstance;
    private RectTransform previewRect;
    private Canvas canvas;
    private CanvasGroup canvasGroup;
    private RectTransform rectTransform;

    public GameObject dragInstance; // 드래그 복제본
    public RectTransform dragRectTransform;

    private Image itemImage; // 원본 슬롯의 이미지
    private bool dropSucceeded = false; // 드롭 성공 여부 체크

    private Vector2 dragOffset; // 마우스와 드래그 오브젝트의 오프셋
    private Tween returnTween; // 트윈 객체 저장용

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        itemImage = GetComponentInChildren<Image>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (currentDraggingItem != null)
            return; // 드래그 중이면 프리뷰 만들지 않기

        currentDraggingItem = this; // 자기 자신을 기록

        if (previewInstance == null)
        {
            previewInstance = Instantiate(previewPrefab, canvas.transform);
            previewRect = previewInstance.GetComponent<RectTransform>();
            previewRect.pivot = new Vector2(0.5f, 0.5f); // 마우스 중심 기준

            foreach (var g in previewInstance.GetComponentsInChildren<Graphic>())
                g.raycastTarget = false; // 프리뷰가 Raycast 막지 않게

            var previewImage = previewInstance.GetComponentInChildren<Image>();
            if (previewImage != null && itemImage != null)
                previewImage.sprite = itemImage.sprite;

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
        originSlot = this.transform.parent; // 드래그 시작할 때 슬롯 저장

        dragInstance = Instantiate(dragPrefab, canvas.transform);
        dragRectTransform = dragInstance.GetComponent<RectTransform>();

        dragRectTransform.pivot = new Vector2(0.5f, 0.5f);

        foreach (var g in dragInstance.GetComponentsInChildren<Graphic>())
        {
            g.raycastTarget = false;
        }

        UpdateDragPosition(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        UpdateDragPosition(eventData);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        ClearDragInstance();

        originSlot = null;
        currentDraggingItem = null;
        dropSucceeded = false;
    }

    private void ClearDragInstance()
    {
        if (dragInstance != null)
        {
            if (returnTween != null && returnTween.IsActive())
            {
                returnTween.Kill();
                returnTween = null;
            }

            Destroy(dragInstance);
            dragInstance = null;
            dragRectTransform = null;
        }
    }

    private void UpdatePreviewPosition(PointerEventData eventData)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            previewRect.parent as RectTransform,
            eventData.position,
            null,
            out Vector2 localPos);

        previewRect.anchoredPosition = localPos;
    }

    private void UpdateDragPosition(PointerEventData eventData)
    {
        Vector3 globalMousePos;
        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(
                canvas.transform as RectTransform,
                eventData.position,
                null,
                out globalMousePos))
        {
            if (dragRectTransform != null)
            {
                dragRectTransform.position = globalMousePos;
            }
        }
    }

    // 드롭 성공했을 때 호출 (DropTarget에서 호출 예정)
    public void NotifyDropSuccess()
    {
        dropSucceeded = true;
    }

    // 드롭 실패시 인스턴스 원위치로 이동 후 파괴
    private void ReturnToOriginAndDestroy()
    {
        if (dragInstance == null || originSlot == null)
        {
            if (dragInstance != null)
                Destroy(dragInstance);
            return;
        }

        returnTween = dragInstance.transform.DOMove(originSlot.position, 0.3f)
            .SetEase(Ease.InOutQuad)
            .OnComplete(() =>
            {
                if (dragInstance != null)
                {
                    Destroy(dragInstance);
                    dragInstance = null;
                    dragRectTransform = null;
                }
            });
    }
}