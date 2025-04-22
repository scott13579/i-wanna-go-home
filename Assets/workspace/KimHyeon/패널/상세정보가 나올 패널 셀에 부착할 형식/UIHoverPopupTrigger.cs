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
        /* 쉬프트 관련
        float elapsed = 0f;

        while (elapsed < popupDelay)
        {
            if (Input.GetKey(KeyCode.LeftShift))
            {
                elapsed += Time.deltaTime;
            }
            else
            {
                elapsed = 0f; // Shift 안 누르면 시간 초기화 (계속 누르고 있어야 함)
            }

            yield return null;
        }*/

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
            currentPopup = GameManager.Instance.ShowDetailPopup(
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