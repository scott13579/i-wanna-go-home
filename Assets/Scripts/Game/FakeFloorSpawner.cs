using System.Collections.Generic;
using UnityEngine;

public class FakeFloorSpawner : MonoSingleton<FakeFloorSpawner>
{
    [Header("층 프리팹")]
    [SerializeField] private GameObject floorPrefab;

    private int initialFloorCount;

    [Header("층 간의 간격")]
    [SerializeField] private float floorSpacing = 7f;

    [Header("맨 아래에 위치할 오브젝트")]
    [SerializeField] private GameObject bottomObjectPrefab;

    // 생성된 층들을 담는 리스트
    private List<GameObject> spawnedFloors = new();

    // 바닥 오브젝트 인스턴스
    private GameObject bottomObjectInstance;

    private void Start()
    {
        initialFloorCount = GameManager.Instance.currentStage-1;
        GenerateInitialFloors();
    }

    private void GenerateInitialFloors()
    {
        for (int i = 0; i < initialFloorCount; i++)
        {
            Vector3 spawnPosition = transform.position + Vector3.down * floorSpacing * i;
            GameObject floor = Instantiate(floorPrefab, spawnPosition, Quaternion.identity, transform);
            spawnedFloors.Add(floor);
        }

        // 맨 아래 바닥 오브젝트 생성 (한 칸 위에 배치)
        if (bottomObjectPrefab != null)
        {
            Vector3 bottomPosition = transform.position + Vector3.down * floorSpacing * (initialFloorCount - 1); // = initialFloorCount
            bottomObjectInstance = Instantiate(bottomObjectPrefab, bottomPosition, Quaternion.identity, transform);
        }
    }

    /// <summary>
    /// 가장 아래층을 제거합니다.
    /// </summary>
    public void RemoveOneFloor()
    {
        initialFloorCount--;
        if (spawnedFloors.Count == 0) return;

        GameObject floorToRemove = spawnedFloors[0]; // 가장 아래층
        spawnedFloors.RemoveAt(0);
        Destroy(floorToRemove);

        // 모든 층들을 한 칸씩 아래로 이동
        for (int i = 0; i < spawnedFloors.Count; i++)
        {
            Vector3 newPosition = transform.position + Vector3.down * floorSpacing * i;
            spawnedFloors[i].transform.position = newPosition;
        }

        // 바닥 오브젝트 위치도 함께 재조정
        if (bottomObjectInstance != null)
        {
            bottomObjectInstance.transform.position += Vector3.up * floorSpacing;
        }
    }
}
