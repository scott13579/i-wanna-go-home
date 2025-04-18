using UnityEngine;

public static class UIPositionUtil
{
    public static void ApplyUIElementInfo(RectTransform rt, UIElementInfo info)
    {
        Vector2 anchor = info.GetAnchorVector();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = anchor;
        rt.anchoredPosition = new Vector2(info.offsetX, info.offsetY);
    }
}