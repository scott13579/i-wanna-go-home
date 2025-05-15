using System.Collections.Generic;
using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    private Dictionary<ItemType, GameObject> itemPrefabs = new Dictionary<ItemType, GameObject>();
    List<GameObject>[] pools;
    
    public enum ItemType
    {
        money
    }
    
    public static ItemSpawner Instance { get; private set; }
    
    [SerializeField]
    private int initialPoolSize = 50; // 풀 초기 크기
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        
        LoadItemPrefabs();
        
        pools = new List<GameObject>[itemPrefabs.Count];
        
        int index = 0;
        foreach (var kvp in itemPrefabs)
        {
            pools[index] = new List<GameObject>();

            for (int i = 0; i < initialPoolSize; i++)
            {
                GameObject obj = Instantiate(kvp.Value, transform);
                obj.SetActive(false);
                pools[index].Add(obj);
            }

            index++;
        }
        
    }
    
    private void LoadItemPrefabs()
    {
        foreach (ItemType type in System.Enum.GetValues(typeof(ItemType)))
        {
            GameObject prefab = Resources.Load<GameObject>($"Prefabs/InGame/{type}");

            if (prefab != null)
            {
                itemPrefabs[type] = prefab;
            }
            else
            {
                Debug.LogWarning($"{type} 프리팹을 찾을 수 없습니다. Resources/Items 폴더를 확인하세요.");
            }
        }
    }

    /// <summary>
    /// 아이템을 지정 위치에 퍼지게 스폰한다.
    /// </summary>
    public void SpawnItem(ItemType type, Vector3 spawnCenter, float spreadRadius = 1.5f)
    {
        // 퍼지는 범위 적용
        Vector2 randomOffset = Random.insideUnitCircle * spreadRadius;
        Vector3 spawnPos = spawnCenter + new Vector3(randomOffset.x, 0f, randomOffset.y);

        GameObject select = null;
        
        foreach (GameObject item in pools[(int)type])
        {
            if (!item.activeSelf)
            {
                select = item;
                select.transform.position = spawnPos;
                select.SetActive(true);
                break;
            }
        }

        if (select == null)
        {
            if (itemPrefabs.TryGetValue(type, out GameObject prefab))
            {
                select = Instantiate(prefab, spawnPos, Quaternion.identity, transform);
                pools[(int)type].Add(select);
            }
            else
            {
                Debug.LogWarning($"{type} 아이템 프리팹이 등록되어 있지 않습니다.");
            }
        }
    }
}