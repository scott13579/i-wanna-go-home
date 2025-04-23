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
            Enemy prefab = Resources.Load<Enemy>($"Enemies/{name}");
            if (prefab != null)
            {
                enemyPools[name] = new ObjectPool<Enemy>(prefab, enemyPoolMaxNum, enemyParent);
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

        StartCoroutine(EnemySpawnSystem());
    }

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
        spawnEnemyNameList.Add("Test_Goblin"); // 예시: 유저 커스터마이징
    }

    // 주기별 스폰 (오브젝트 풀에서 꺼내 사용)
    IEnumerator EnemySpawnSystem()
    {
        foreach (var enemyName in spawnEnemyNameList)
        {
            SpawnEnemy(enemyName, GetRandomSpawnPoint());
            yield return new WaitForSeconds(1.0f);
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

    Vector3 GetRandomSpawnPoint() // 위치 샘플
    {
        return new Vector3(Random.Range(-5f, 5f), 0, Random.Range(-5f, 5f));
    }



    public void DespawnEnemy(Enemy enemy)
    {
        enemy.OnDespawn();
        enemyPools[enemy.enemyName].ReturnToPool(enemy);
    }
}
