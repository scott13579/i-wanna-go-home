using UnityEngine;

public static class UIPanelFactory
{
    public static GameObject Create(UIElementInfo elementInfo, Transform root)
    {
        // prefabPath로 프리팹 로드
        var prefab = Resources.Load<GameObject>(elementInfo.prefabPath);
        if (prefab == null)
        {
            Debug.LogError($"Failed to load prefab at path: {elementInfo.prefabPath}");
            return null;
        }

        // parentPath로 부모 위치 찾기
        Transform parentTransform = root;
        if (!string.IsNullOrEmpty(elementInfo.parentPath))
        {
            var found = root.Find(elementInfo.parentPath);
            if (found == null)
            {
                Debug.LogError($"Parent path '{elementInfo.parentPath}' not found under root.");
                return null;
            }
            parentTransform = found;
        }

        // prefab을 parentTransform 아래에 인스턴스화
        var instance = Object.Instantiate(prefab, parentTransform);

        // 🔹 위치 적용 (AnchorPreset + Offset 기반)
        var rt = instance.GetComponent<RectTransform>();
        if (rt != null)
            UIPositionUtil.ApplyUIElementInfo(rt, elementInfo);

        // prefab을 parentTransform 아래에 인스턴스화
        
        return instance;
    }
}