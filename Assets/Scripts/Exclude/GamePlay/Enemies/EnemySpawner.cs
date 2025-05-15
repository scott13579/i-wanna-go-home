using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    private Dictionary<int, ObjectPool<Enemy>> enemyPools = new Dictionary<int, ObjectPool<Enemy>>();
    private Transform enemyParent;

    List<EnemyData> defaultEnemyDatas = new List<EnemyData>(); // 스테이지별 기본 적
    List<EnemyData> plusEnemyDatas = new List<EnemyData>(); // 추가된 적

    List<EnemyData> spawnEnemyNameList = new List<EnemyData>(); // 스폰할 몬스터 리스트


    private ObjectPool<EnemySpawnNotify> spawnNotifyPool;
    [SerializeField] private string notifyPrefabPath = "Prefabs/EnemySpawnNotify/EnemySpawnNotify";

    [SerializeField] int enemyPoolMaxNum = 50;

    GameProgressDataManager currentGameProgressDataManager;

    void Awake()
    {
        EnemyLoad();
    }

    void EnemyLoad()    // 모든 적 풀링을 위한 로드
    {     
        enemyParent = new GameObject("EnemyPoolParent").transform;

        List<EnemyData> enemyDataList = DataManager.Instance.SoContainer.enemyData.enemyList;
        List<int> enemyIDs = new List<int>();

        foreach (EnemyData enemyData in enemyDataList)
        {
            enemyIDs.Add(enemyData.ID);
        }

        foreach (var id in enemyIDs) // 경로 탐색 후 적 프리팹에 부착된 Enemy 딕셔너리 저장 (ID 키값)
        {
            Enemy prefab = Resources.Load<Enemy>($"Prefabs/Enemies/{id}");
            if (prefab != null)
            {
                enemyPools[id] = new ObjectPool<Enemy>(prefab, enemyPoolMaxNum, enemyParent);
            }
            else
            {
                Debug.LogWarning($"Could not load prefab for enemy: {id}");
            }
        }


        // 알림 프리팹 로드 및 풀 생성
        EnemySpawnNotify notifyPrefab = Resources.Load<EnemySpawnNotify>(notifyPrefabPath);
        if (notifyPrefab != null)
        {
            int totalNotifyPoolSize = enemyIDs.Count * enemyPoolMaxNum; // 적 종류 수 * 각 적당 최대 수
            spawnNotifyPool = new ObjectPool<EnemySpawnNotify>(notifyPrefab, totalNotifyPoolSize, enemyParent);
        }
        else
        {
            Debug.LogError("EnemySpawnNotify 프리팹을 불러올 수 없습니다.");
        }
    }


    // 전체 스폰 시작. Default/Plus 세팅과 Coroutine 시작 
    public void SpawnEnemies(GameProgressDataManager gameProgressDataManager, int currentStage, Vector3 spawnRange)
    {
        Debug.Log($"Spawn enemies for stage {currentStage}");
        currentGameProgressDataManager = gameProgressDataManager;

        DefaultEnemySet(currentStage);
        PlusEnemySet(gameProgressDataManager);



        for (int i = 0; i < spawnEnemyNameList.Count; i++)
        {
            EnemyData enemyData = spawnEnemyNameList[i];
            StartCoroutine(SpawnEnemyRoutine(enemyData, 1, spawnRange)); // 한 개씩 스폰하도록 개수는 1
        }
    }

    IEnumerator SpawnEnemyRoutine(EnemyData enemyData, int spawnCount, Vector3 spawnRange) // 적 이름, 동시 스폰 개수
    {
        while (spawnCount > 0)
        {
            // 풀에 여유가 없다면 대기
            if (enemyPools[enemyData.ID].IsFull())
            {
                Debug.Log($"No space in pool for {enemyData.Enemy_Name}, waiting...");
                yield return new WaitUntil(() => !enemyPools[enemyData.ID].IsFull()); // 풀에 여유가 생길 때까지 대기
            }

            for (int i = 0; i < spawnCount; i++)
            {
                if (!enemyPools[enemyData.ID].IsFull())
                {
                    Vector3 spawnPoint = GetRandomSpawnPoint(spawnRange);

                    // 알림 먼저 보여주고
                    SpawnNotify(spawnPoint);

                    // 1.5초 대기 후 적 스폰
                    yield return new WaitForSeconds(1.5f);

                    Enemy enemy = SpawnEnemy(enemyData, spawnPoint);
                    //Debug.Log($"{enemyData.Enemy_Name} 스폰 완료 (체력:{enemyData.Enemy_Health}, 리스폰 쿨타임:{enemyData.Enemy_Respawn_Interval}초)");
                }
            }


            // 일정 시간 후 다음 스폰
            yield return new WaitForSeconds(enemyData.Enemy_Respawn_Interval);
        }
    }

    // 풀에서 적 가져오기
    public Enemy SpawnEnemy(EnemyData enemyData, Vector3 position)
    {
        if (!enemyPools.ContainsKey(enemyData.ID))
        {
            Debug.LogError($"No pool found for enemy: {enemyData.Enemy_Name}");
            return null;
        }

        Enemy enemy = enemyPools[enemyData.ID].Get(); // 아이디로 적 생성, 적 프리팹 Enemy 접근
        enemy.transform.position = position; // 적 위치 지정
        enemy.Init(enemyData); // 적 스탯 초기화
        enemy.OnSpawn();
        // TODO: 현재 Spawn 소리가 진동이 너무 심해서 에셋 교체해야될 거 같음.
        // ParticleManager.Instance.Play(ParticleType.Spawn, enemy.transform.position, Quaternion.identity);

        return enemy;
    }

    void SpawnNotify(Vector3 position)
    {
        if (spawnNotifyPool == null) return;

        EnemySpawnNotify notify = spawnNotifyPool.Get();
        notify.Init(position, this);
    }

    public void ReturnNotify(EnemySpawnNotify notify) // 반환
    {
        notify.gameObject.SetActive(false);
        spawnNotifyPool.ReturnToPool(notify);
    }


    Vector3 GetRandomSpawnPoint(Vector3 spawnRange) // 전체 맵에서 랜덤 좌표
    {
        float safeWallDistance = 1f; // 벽으로부터의 거리 이격

        return new Vector3(
        Random.Range(-spawnRange.x + safeWallDistance, -safeWallDistance),
        0,
        Random.Range(safeWallDistance, spawnRange.z - safeWallDistance)
        );
    }




    #region 배치된 적 기물 세팅
    void DefaultEnemySet(int stage) // 기본 적 구성 (스테이지 기반) TODO 스테이지SO 데이터 불러오기
    {
        Debug.Log($"Setting default enemies for stage {stage}");

        spawnEnemyNameList.Clear();

        defaultEnemyDatas = currentGameProgressDataManager.LoadToDefaultEnemyDataSO().enemyList;
    

        foreach (EnemyData enemyData in defaultEnemyDatas)
        {
            if (enemyData.ID != 0) // ID가 0인 적 제외
                spawnEnemyNameList.Add(enemyData);
        }      
    }

    void PlusEnemySet(GameProgressDataManager gameProgressDataManager)  // 추가 적 구성(플레이어 선택 기반)
    {
        // 플레이어의 적 기물 배치 목록 불러오기
        plusEnemyDatas = gameProgressDataManager.LoadToPlacedEnemySO().enemyList;


        foreach (EnemyData enemyData in plusEnemyDatas)
        {
            if (enemyData.ID != 0) // ID가 0인 적 제외
                spawnEnemyNameList.Add(enemyData);
        }
    }
    #endregion






    public void Cleanup()
    {
        StopAllCoroutines();

        // 모든 풀링된 적 반환 및 클리어
        foreach (var pool in enemyPools.Values)
        {
            pool.ClearPool();
        }
        enemyPools.Clear();

        // 부모 오브젝트 제거
        if (enemyParent != null)
        {
            Destroy(enemyParent.gameObject);
        }
    }



    // 적 디스폰 (보류?)
    /*
    public void DespawnEnemy(Enemy enemy)
    {
        enemy.OnDespawn();
        enemyPools[enemy.enemyName].ReturnToPool(enemy);
    }*/
}
