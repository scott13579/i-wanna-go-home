using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIPrefabManager : MonoBehaviour
{
    private static UIPrefabManager _instance;
    public static UIPrefabManager Instance
    {
        get
        {
            if (_instance == null)
            {
                var go = new GameObject("UIPrefabManager");
                _instance = go.AddComponent<UIPrefabManager>();
                DontDestroyOnLoad(go);
            }
            return _instance;
        }
    }

    private Dictionary<string, GameObject> _prefabCache = new Dictionary<string, GameObject>();

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;

        // 모든 UIContext에서 필요한 프리팹 경로를 자동으로 수집해서 로드
        var allPaths = CollectAllUIPrefabPaths();
        PreloadPrefabs(allPaths);
        Debug.Log($"<color=cyan>프리팹 미리 로드 완료</color>");
    }

    /// <summary>
    /// 모든 UIContext에서 필요한 프리팹 경로들을 수집
    /// </summary>
    private List<string> CollectAllUIPrefabPaths()
    {
        var allPaths = new HashSet<string>();

        var contexts = new List<IUIPanelProvider>
        {
            new LobbyUIContext(),
            new SelectUIContext(),
            new GameUIContext(),
            new EndUIContext()
        };

        foreach (var context in contexts)
        {
            var panelDefs = context.GetPanelDefinitions();
            foreach (var def in panelDefs.Values)
            {
                if (!string.IsNullOrEmpty(def.prefabPath))
                    allPaths.Add(def.prefabPath);
            }
        }

        return new List<string>(allPaths);
    }

    public void PreloadPrefabs(List<string> prefabPaths)
    {
        foreach (var path in prefabPaths)
        {
            if (!_prefabCache.ContainsKey(path))
            {
                var prefab = Resources.Load<GameObject>(path);
                if (prefab != null)
                {
                    _prefabCache[path] = prefab;
                    Debug.Log($"[UIPrefabManager] 프리팹 미리 로드: {path}");
                }
                else
                {
                    Debug.LogError($"[UIPrefabManager] 프리팹 미리 로드 실패: {path}");
                }
            }
        }
    }

    public GameObject GetPrefab(string path)
    {
        if (_prefabCache.TryGetValue(path, out GameObject prefab))
        {
            Debug.Log($"[UIPrefabManager] <color=cyan>캐시된 프리팹 반환</color>: {path}");
            return prefab;
        }

        prefab = Resources.Load<GameObject>(path);
        if (prefab != null)
        {
            Debug.Log($"[UIPrefabManager] <color=cyan>Resources에서 프리팹 로드 후 캐싱</color>: {path}");
            _prefabCache[path] = prefab;
            return prefab;
        }

        Debug.LogError($"[UIPrefabManager] 프리팹을 찾을 수 없음: {path}");
        return null;
    }

    public void ClearCache()
    {
        _prefabCache.Clear();
        Resources.UnloadUnusedAssets();
        System.GC.Collect();
    }
}
