using UnityEngine;
using Managers.Settings;

public static class UIPanelFactory
{
    public static GameObject Create(UIElementInfo elementInfo, Transform root)
    {
        // 프리팹 로드
        var prefab = Resources.Load<GameObject>(elementInfo.prefabPath);
        if (prefab == null)
        {
            Debug.LogError($"[UIPanelFactory] Failed to load prefab at path: {elementInfo.prefabPath}");
            return null;
        }

        // 부모 설정
        Transform parentTransform = root;
        if (!string.IsNullOrEmpty(elementInfo.parentPath))
        {
            var found = root.Find(elementInfo.parentPath);
            if (found == null)
            {
                Debug.LogError($"[UIPanelFactory] Parent path '{elementInfo.parentPath}' not found under root.");
                return null;
            }
            parentTransform = found;
        }

        // 프리팹 인스턴스화
        var instance = Object.Instantiate(prefab, parentTransform);

        // AnchorPreset 적용
        var rt = instance.GetComponent<RectTransform>();
        if (rt != null)
            UIPositionUtil.ApplyUIElementInfo(rt, elementInfo);

        // ✅ ContentRoot에만 scale 적용
        float scale = SettingsManager.Instance.Settings.uiSettings.uiScale;
        var contentRoot = instance.transform.Find("ContentRoot");
        if (contentRoot != null)
        {
            contentRoot.localScale = Vector3.one * Mathf.Clamp(scale, 0.5f, 2.0f);
            Debug.Log($"[UIPanelFactory] Applied uiScale={scale} to ContentRoot of {elementInfo.prefabPath}");
        }
        else
        {
            Debug.LogWarning($"[UIPanelFactory] ContentRoot not found in {elementInfo.prefabPath}");
        }

        return instance;
    }
}