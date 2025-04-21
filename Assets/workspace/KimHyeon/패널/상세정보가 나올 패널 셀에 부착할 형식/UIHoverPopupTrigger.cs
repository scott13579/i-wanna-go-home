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

        UIPanelType panelType = FindParentPanelType(); // 아래에서 설명
        Vector3 popupPosition = Input.mousePosition;

        currentPopup = DetailPopupManager.Instance.ShowDetailPopup(panelType, popupPosition, provider.GetDetailData());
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
            var panel = t.GetComponent<UIPanelTag>(); // 패널 타입 표시용 컴포넌트
            if (panel != null) return panel.panelType;
            t = t.parent;
        }

        return UIPanelType.InventoryPanel; // fallback or throw
    }
}