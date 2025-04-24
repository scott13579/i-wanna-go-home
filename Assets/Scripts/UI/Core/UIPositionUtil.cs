using UnityEngine;

public static class UIPositionUtil
{
    public static void ApplyUIElementInfo(RectTransform rt, UIElementInfo info)
    {
        var (anchorMin, anchorMax, pivot) = info.GetAnchorData();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = pivot;
        rt.anchoredPosition = new Vector2(info.offsetX, info.offsetY);
    }
}