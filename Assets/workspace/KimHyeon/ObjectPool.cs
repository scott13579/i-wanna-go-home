using System.Collections;
using System.Collections.Generic;
using System.Linq;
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

        // 초기 풀 크기만큼 객체를 생성해서 풀에 추가
        for (int i = 0; i < maxSize; i++)
        {
            T obj = GameObject.Instantiate(prefab, parent);
            obj.gameObject.SetActive(false);
            pool.Enqueue(obj);
            totalCreated++;
        }
    }

    // 객체를 풀에서 가져오기
    public T Get()
    {
        // 풀에 여유 있는 객체가 있으면 반환
        foreach (var obj in pool)
        {
            if (!obj.gameObject.activeSelf)
            {
                obj.gameObject.SetActive(true);
                return obj;
            }
        }

        // 풀에 여유가 없다면, 생성해서 반환
        if (totalCreated < maxSize)
        {
            T obj = GameObject.Instantiate(prefab, parent);
            obj.gameObject.SetActive(true);
            totalCreated++;
            return obj;
        }

        // 풀의 최대 크기를 초과하면 경고 출력하고 null 반환
        Debug.LogWarning($"[ObjectPool] Max pool size reached for {prefab.name}");
        return null; // 예외 처리 또는 다른 방식으로 대응할 수 있음
    }

    // 객체를 풀에 반환하기
    public void ReturnToPool(T obj)
    {
        obj.gameObject.SetActive(false);
        pool.Enqueue(obj);
    }

    // 풀에 여유가 있는지 확인하는 메서드 (여유가 있으면 true, 없으면 false)
    public bool IsFull()
    {
        // 풀에 활성화된 객체가 maxSize만큼 있으면 꽉 찬 상태
        return pool.Count == maxSize && pool.All(obj => obj.gameObject.activeSelf);
    }

    // 풀에 남은 여유 개수
    public int GetRemainingSpace()
    {
        // 비활성화된 객체 수를 반환
        return pool.Count(obj => !obj.gameObject.activeSelf);
    }



    // 풀 전부 초기화
    public void ClearPool()
    {
        while (pool.Count > 0)
        {
            T obj = pool.Dequeue();
            if (obj != null)
            {
                GameObject.Destroy(obj.gameObject);
            }
        }
        totalCreated = 0;
    }
}
