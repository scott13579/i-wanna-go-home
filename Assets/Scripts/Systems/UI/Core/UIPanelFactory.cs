using UnityEngine;
using Managers.Settings;

public static class UIPanelFactory
{
    public static GameObject Create(UIElementInfo elementInfo, Transform root)
    {
        // 🔹 1. 프리팹 로드
        // TODO: 크래시 디버깅용 제거할 것
        Debug.Log($"[UIPanelFactory] Attempting to load prefab at path: {elementInfo.prefabPath}");
        // TODO: 크래시 디버깅용 제거할 것
        //var prefab = Resources.Load<GameObject>(elementInfo.prefabPath);
        var prefab = UIPrefabManager.Instance.GetPrefab(elementInfo.prefabPath);
        if (prefab == null)
        {
            Debug.LogError($"[UIPanelFactory] Failed to load prefab at path: {elementInfo.prefabPath}");
            return null;
        }

        // 🔹 2. 부모 Transform 설정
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

        // 🔹 3. 프리팹 인스턴스화
        // TODO Instantiate 직전 추가 로그 / 크래시 디버깅용 제거할 것
        // 프리팹이 null이 아님을 확인하는 로그 추가

        GameObject instance = null;

        if (!prefab)
        {
            Debug.LogError("[UIPanelFactory] Prefab is unexpectedly null before instantiating!");
        }
        else
        {
            Debug.Log($"[UIPanelFactory] Prefab loaded successfully. Name: {prefab.name}, IsValid: {(prefab != null)}");
            Debug.Log($"[UIPanelFactory] Prefab GameObject reference: {prefab.ToString()}");

            // 인스턴스화
            instance = Object.Instantiate(prefab, parentTransform);

            if (instance == null)
            {
                Debug.LogError("[UIPanelFactory] Instantiate returned null object!");
            }
            else
            {
                Debug.Log($"[UIPanelFactory] Prefab Instance ID: {instance.GetInstanceID()}");
            }
        }

        if (instance != null) 
        {
            // 🔹 4. 위치 설정 적용
            var rt = instance.GetComponent<RectTransform>();
            if (rt != null)
                UIPositionUtil.ApplyUIElementInfo(rt, elementInfo);

            // 🔹 5. UI 스케일 가져오기
            float scale = Mathf.Clamp(SettingsManager.Instance.Settings.uiSettings.UIScale, 0.5f, 2.0f);

            // 🔹 6. Game Panel일 경우 → 내부 자식 패널에만 스케일 적용
            if (elementInfo.prefabPath.Contains("Game Panel"))
            {
                string[] scalableChildren = {
                "Top Panel/Stage Panel",
                "Top Panel/Timer Panel",
                "Top Panel/Difficulty Level Panel",
                "Top Panel/GoldPanel",
                "Side Panel" // ← 사이드 패널 전체도 축소
            };

                foreach (var path in scalableChildren)
                {
                    var target = instance.transform.Find(path);
                    if (target != null)
                    {
                        target.localScale = Vector3.one * scale;
                        Debug.Log($"[UIPanelFactory] Scaled {path} → {scale}");
                    }
                    else
                    {
                        Debug.LogWarning($"[UIPanelFactory] Not found: {path}");
                    }
                }
            }
            else
            {
                // 🔹 7. 일반 패널은 ContentRoot 전체에만 scale 적용
                var contentRoot = instance.transform.Find("ContentRoot");
                if (contentRoot != null)
                {
                    contentRoot.localScale = Vector3.one * scale;
                    Debug.Log($"[UIPanelFactory] Applied uiScale={scale} to ContentRoot of {elementInfo.prefabPath}");
                }
                else
                {
                    Debug.LogWarning($"[UIPanelFactory] ContentRoot not found in {elementInfo.prefabPath}");
                }
            }

            // 🔹 8. 월드 공간 UI인 경우, 위치/회전/스케일 적용
            if (elementInfo.isWorldSpace)
            {
                var t = instance.transform;
                t.localPosition = elementInfo.pos ?? Vector3.zero;
                t.localRotation = elementInfo.rot.HasValue ? Quaternion.Euler(elementInfo.rot.Value) : Quaternion.identity;
                t.localScale = elementInfo.scale ?? Vector3.one;

                Debug.Log($"[UIPanelFactory] Applied world-space transform to {elementInfo.prefabPath}");
            }
        }
        

        return instance;
    }
}
