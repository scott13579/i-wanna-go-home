using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPool<T> where T : MonoBehaviour
{
    private T prefab;
    private Transform parent;
    private Queue<T> pool = new Queue<T>();

    private int maxSize;
    private int totalCreated = 0;

    public ObjectPool(T prefab, int maxSize, Transform parent = null)
    {
        this.prefab = prefab;
        this.parent = parent;
        this.maxSize = maxSize;

        for (int i = 0; i < maxSize; i++)
        {
            T obj = GameObject.Instantiate(prefab, parent);
            obj.gameObject.SetActive(false);
            pool.Enqueue(obj);
            totalCreated++;
        }
    }

    public T Get()
    {
        if (pool.Count > 0)
        {
            T obj = pool.Dequeue();
            obj.gameObject.SetActive(true);
            return obj;
        }
        else if (totalCreated < maxSize)
        {
            T obj = GameObject.Instantiate(prefab, parent);
            obj.gameObject.SetActive(true);
            totalCreated++;
            return obj;
        }
        else
        {
            Debug.LogWarning($"[ObjectPool] Max pool size reached for {prefab.name}");
            return null; // 또는 예외 처리
        }
    }

    public void ReturnToPool(T obj)
    {
        obj.gameObject.SetActive(false);
        pool.Enqueue(obj);
    }

}
