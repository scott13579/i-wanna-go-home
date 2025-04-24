using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.PlayerSettings;

public class EnemySpawner : MonoBehaviour
{
    private Dictionary<string, ObjectPool<Enemy>> enemyPools = new Dictionary<string, ObjectPool<Enemy>>();
    private Transform enemyParent;

    List<EnemyData> defaultEnemyDatas = new List<EnemyData>(); // 스테이지별 기본 적
    List<EnemyData> plusEnemyDatas = new List<EnemyData>(); // 추가된 적

    List<EnemyData> spawnEnemyNameList = new List<EnemyData>(); // 스폰할 몬스터 리스트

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
        /*
        Dictionary<string, int> enemySpawnCounts = new Dictionary<string, int>();
        foreach (var enemyData in spawnEnemyNameList)
        {
            if (enemySpawnCounts.ContainsKey(enemyData.enemyName))
                enemySpawnCounts[enemyData.enemyName]++;
            else
                enemySpawnCounts[enemyData.enemyName] = 1;
        }

        // 각 적에 대해 개별 코루틴 시작
        foreach (var kvp in enemySpawnCounts)
        {
            StartCoroutine(SpawnEnemyRoutine(kvp.Key, kvp.Value));
        }*/

        for (int i = 0; i < spawnEnemyNameList.Count; i++)
        {
            EnemyData enemyData = spawnEnemyNameList[i];
            StartCoroutine(SpawnEnemyRoutine(enemyData, 1)); // 한 개씩 스폰하도록 개수는 1
        }
    }

    IEnumerator SpawnEnemyRoutine(EnemyData enemyData, int spawnCount) // 적 이름, 동시 스폰 개수
    {
        while (spawnCount > 0)
        {
            // 풀에 여유가 없다면 대기
            if (enemyPools[enemyData.Enemy_Name].IsFull())
            {
                Debug.Log($"No space in pool for {enemyData.Enemy_Name}, waiting...");
                yield return new WaitUntil(() => !enemyPools[enemyData.Enemy_Name].IsFull()); // 풀에 여유가 생길 때까지 대기
            }

            // 풀에 여유가 있으면 스폰
            for (int i = 0; i < spawnCount; i++)
            {
                if (!enemyPools[enemyData.Enemy_Name].IsFull()) // 여유가 있을 경우에만 스폰
                {
                    Enemy enemy = SpawnEnemy(enemyData, GetRandomSpawnPoint());
                    Debug.Log($"{enemyData.Enemy_Name} 스폰 완료 (체력:{enemyData.Enemy_Health}, 리스폰 쿨타임:{enemyData.Enemy_Respawn_Interval}초)");
                }
            }

            // 일정 시간 후 다음 스폰
            yield return new WaitForSeconds(enemyData.Enemy_Respawn_Interval);
        }
    }

    // 풀에서 적 가져오기
    public Enemy SpawnEnemy(EnemyData enemyData, Vector3 position)
    {
        if (!enemyPools.ContainsKey(enemyData.Enemy_Name))
        {
            Debug.LogError($"No pool found for enemy: {enemyData.Enemy_Name}");
            return null;
        }

        Enemy enemy = enemyPools[enemyData.Enemy_Name].Get(); // 적 생성
        enemy.transform.position = position; // 적 위치 지정
        enemy.Init(enemyData); // TODO SO 데이터 초기화 가능 enemy.Init(EnemyDatabase.Get(enemyName));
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

        //if (stage == 1)
        //    spawnEnemyNameList.Add("Test_Slime");
        //else if (stage == 2)
        //    spawnEnemyNameList.AddRange(new[] { "Test_Slime", "Test_Goblin" });
        //else
        //    spawnEnemyNameList.AddRange(new[] { "Test_Slime", "Test_Goblin", "Test_Orc" });

        if (stage == 1)
        {
            defaultEnemyDatas = new List<EnemyData>
    {
                new EnemyData { ID = 0000, Enemy_Name = "Test_Goblin", Enemy_Info = "테스트 고블린 디폴트", Enemy_Health = 100, Enemy_Attack_Power=10, Enemy_Respawn_Interval = 2f },
                new EnemyData { ID = 0000, Enemy_Name = "Test_Orc", Enemy_Info = "테스트 오크 디폴트", Enemy_Health = 300, Enemy_Attack_Power=20, Enemy_Respawn_Interval = 3f },
    };
        }

        else
        {
            defaultEnemyDatas = new List<EnemyData>
    {
                new EnemyData { ID = 0000, Enemy_Name = "Test_Goblin", Enemy_Info = "테스트 고블린 디폴트", Enemy_Health = 100, Enemy_Attack_Power=10, Enemy_Respawn_Interval = 2f },
                new EnemyData { ID = 0000, Enemy_Name = "Test_Orc", Enemy_Info = "테스트 오크 디폴트", Enemy_Health = 300, Enemy_Attack_Power=20, Enemy_Respawn_Interval = 3f },
                new EnemyData { ID = 0000, Enemy_Name = "Test_Slime", Enemy_Info = "테스트 슬라임 디폴트", Enemy_Health = 80, Enemy_Attack_Power=2, Enemy_Respawn_Interval = 1f },
    };
        }

        foreach(EnemyData enemyData in defaultEnemyDatas)
        {
            spawnEnemyNameList.Add(enemyData);
        }      
    }

    void PlusEnemySet(GameProgressDataManager gameProgressDataManager)  // 추가 적 구성(플레이어 선택 기반)
    {
        // 플레이어의 적 기물 배치 목록 불러오기
        plusEnemyDatas = gameProgressDataManager.placedEnemyDatas;


        foreach (EnemyData enemyData in plusEnemyDatas)
        {
            spawnEnemyNameList.Add(enemyData);
        }
    }
    #endregion





    // 적 디스폰 (보류?)
    public void DespawnEnemy(Enemy enemy)
    {
        enemy.OnDespawn();
        enemyPools[enemy.enemyName].ReturnToPool(enemy);
    }
}
