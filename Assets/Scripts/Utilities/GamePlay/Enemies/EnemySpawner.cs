using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.PlayerSettings;

public class EnemySpawner : MonoBehaviour
{
    private Dictionary<string, ObjectPool<Enemy>> enemyPools = new Dictionary<string, ObjectPool<Enemy>>();
    private Transform enemyParent;

    List<string> spawnEnemyNameList = new List<string>(); // 스폰할 몬스터 리스트

    [SerializeField] int enemyPoolMaxNum = 10;

    void Awake()
    {
        enemyParent = new GameObject("EnemyPoolParent").transform;

        string[] enemyNames = { "Test_Slime", "Test_Goblin", "Test_Orc" };

        foreach (var name in enemyNames)
        {
            Enemy prefab = Resources.Load<Enemy>($"Prefabs/Enemies/{name}");
            if (prefab != null)
            {
                enemyPools[name] = new ObjectPool<Enemy>(prefab, enemyPoolMaxNum, enemyParent);
                Debug.Log("적 풀링 오브젝트 생성");
            }
            else
            {
                Debug.LogWarning($"Could not load prefab for enemy: {name}");
            }
        }
    }


    // 전체 스폰 시작. Default/Plus 세팅과 Coroutine 시작 
    public void SpawnEnemies(GameProgressDataManager gameProgressDataManager, int currentStage)
    {
        Debug.Log($"Spawn enemies for stage {currentStage}");

        DefaultEnemySet(currentStage);
        PlusEnemySet(gameProgressDataManager);

        // 적 이름별 개수 집계
        Dictionary<string, int> enemySpawnCounts = new Dictionary<string, int>();
        foreach (var enemyName in spawnEnemyNameList)
        {
            if (enemySpawnCounts.ContainsKey(enemyName))
                enemySpawnCounts[enemyName]++;
            else
                enemySpawnCounts[enemyName] = 1;
        }

        // 각 적에 대해 개별 코루틴 시작
        foreach (var kvp in enemySpawnCounts)
        {
            StartCoroutine(SpawnEnemyRoutine(kvp.Key, kvp.Value));
        }
    }

    IEnumerator SpawnEnemyRoutine(string enemyName, int spawnCount) // 적 이름, 동시 스폰 개수
    {
        float spawnInterval = 3.0f; // TODO: 적별 설정이 필요하면 추후 변경

        while (spawnCount > 0)
        {
            // 풀에 여유가 없다면 대기
            if (enemyPools[enemyName].IsFull())
            {
                Debug.Log($"No space in pool for {enemyName}, waiting...");
                yield return new WaitUntil(() => !enemyPools[enemyName].IsFull()); // 풀에 여유가 생길 때까지 대기
            }

            // 풀에 여유가 있으면 스폰
            for (int i = 0; i < spawnCount; i++)
            {
                if (!enemyPools[enemyName].IsFull()) // 여유가 있을 경우에만 스폰
                {
                    Enemy enemy = SpawnEnemy(enemyName, GetRandomSpawnPoint());
                    Debug.Log($"{enemyName} 스폰 완료");
                }
            }

            // 일정 시간 후 다음 스폰
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    // 풀에서 적 가져오기
    public Enemy SpawnEnemy(string enemyName, Vector3 position)
    {
        if (!enemyPools.ContainsKey(enemyName))
        {
            Debug.LogError($"No pool found for enemy: {enemyName}");
            return null;
        }

        Enemy enemy = enemyPools[enemyName].Get();
        enemy.transform.position = position;
        enemy.Init(enemyName); // TODO SO 데이터 초기화 가능 enemy.Init(EnemyDatabase.Get(enemyName));
        enemy.OnSpawn();
        return enemy;
    }




    Vector3 GetRandomSpawnPoint() // TODO 전체 맵에서 랜덤 좌표 - 맵 크기 유동적
    {
        return new Vector3(Random.Range(-5f, 5f), 0, Random.Range(-5f, 5f));
    }




    #region 배치된 적 기물 세팅
    void DefaultEnemySet(int stage) // 기본 적 구성 (스테이지 기반) TODO 스테이지SO 데이터 불러오기
    {
        Debug.Log($"Setting default enemies for stage {stage}");

        spawnEnemyNameList.Clear();

        if (stage == 1)
            spawnEnemyNameList.Add("Test_Slime");
        else if (stage == 2)
            spawnEnemyNameList.AddRange(new[] { "Test_Slime", "Test_Goblin" });
        else
            spawnEnemyNameList.AddRange(new[] { "Test_Slime", "Test_Goblin", "Test_Orc" });
    }

    void PlusEnemySet(GameProgressDataManager gameProgressDataManager)  // 추가 적 구성(플레이어 선택 기반) // TODO gameProgressDataManager 데이터 안 적 기물 등록 정보 불러오기
    {
        Debug.Log("Adding player-selected enemies");
        // 예시: 유저 커스터마이징
        spawnEnemyNameList.Add("Test_Goblin");
        spawnEnemyNameList.Add("Test_Goblin");
        spawnEnemyNameList.Add("Test_Orc");
    }
    #endregion





    // 적 디스폰 (보류?)
    public void DespawnEnemy(Enemy enemy)
    {
        enemy.OnDespawn();
        enemyPools[enemy.enemyName].ReturnToPool(enemy);
    }
}
