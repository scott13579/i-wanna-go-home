using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIHoverPopupTrigger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public float popupDelay = 0.2f;
    private Coroutine hoverCoroutine;
    private GameObject currentPopup;

    private void OnDisable()
    {
        ClearPopup();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        hoverCoroutine = StartCoroutine(WaitAndShowPopup());
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (hoverCoroutine != null) StopCoroutine(hoverCoroutine);
        ClearPopup();
    }

    private IEnumerator WaitAndShowPopup()
    {
        float elapsed = 0f;
        while (elapsed < popupDelay)
        {
            if (!Input.GetKey(KeyCode.LeftShift)) yield return null;
            elapsed += Time.deltaTime;
            yield return null;
        }

        var provider = GetComponent<IDetailDataProvider>();
        if (provider == null) yield break;

        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas == null) yield break;

        RectTransform canvasRect = canvas.transform as RectTransform;
        Vector2 localPoint;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect, Input.mousePosition, canvas.worldCamera, out localPoint))
        {
            // 팝업 생성
            currentPopup = DetailPopupManager.Instance.ShowDetailPopup(
                FindParentPanelType(), provider.GetDetailData());

            if (currentPopup != null)
            {
                RectTransform popupRect = currentPopup.GetComponent<RectTransform>();
                popupRect.SetParent(canvas.transform, false);
                popupRect.anchoredPosition = localPoint;
            }
        }
    }

    private void ClearPopup()
    {
        if (currentPopup != null) Destroy(currentPopup);
        currentPopup = null;
    }

    private UIPanelType FindParentPanelType()
    {
        Transform t = transform;
        while (t != null)
        {
            var panel = t.GetComponent<UIPanelTag>();
            if (panel != null) return panel.panelType;
            t = t.parent;
        }

        return UIPanelType.InventoryPanel; // 기본 fallback
    }
}