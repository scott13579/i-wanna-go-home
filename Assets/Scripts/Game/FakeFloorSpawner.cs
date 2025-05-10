using System.Collections.Generic;
using UnityEngine;

public class 
    FakeFloorSpawner : MonoSingleton<FakeFloorSpawner>
{
    [Header("층 프리팹")]
    [SerializeField] private GameObject floorPrefab;

    [Header("생성할 층 수")]
    [SerializeField] private int initialFloorCount = 19;

    [Header("층 간의 간격")]
    [SerializeField] private float floorSpacing = 4.5f;

    // 생성된 층들을 담는 리스트
    private List<GameObject> spawnedFloors = new();

    // 프리팹 내에 있는 FakeFloor 부모 객체
    private Transform fakeFloorParent;

    private void Start()
    {
        Debug.Log("<UNK> <UNK> <UNK> <UNK> <UNK> <UNK> <UNK> <UNK> <UNK>");
        CacheFakeFloorParent();
        GenerateInitialFloors();
    }

    private void CacheFakeFloorParent()
    {
        if (fakeFloorParent == null)
        {
            Debug.LogError("FakeFloor 자식 오브젝트를 찾을 수 없습니다. FakeFloorSpawner 오브젝트 하위에 'FakeFloor'라는 GameObject를 추가해주세요.");
        }
    }

    private void GenerateInitialFloors()
    {
        for (int i = 0; i < initialFloorCount; i++)
        {
            Vector3 spawnPosition = transform.position + Vector3.down * floorSpacing * i;
            GameObject floor = Instantiate(floorPrefab, spawnPosition, Quaternion.identity, fakeFloorParent);
            spawnedFloors.Add(floor);
        }
    }

    /// <summary>
    /// 가장 아래층을 제거합니다.
    /// </summary>
    public void RemoveOneFloor()
    {
        if (spawnedFloors.Count == 0) return;

        int lastIndex = spawnedFloors.Count - 1;
        GameObject floorToRemove = spawnedFloors[lastIndex];
        spawnedFloors.RemoveAt(lastIndex);
        Destroy(floorToRemove);
    }
}