using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.PlayerSettings;

public class EnemySpawner : MonoBehaviour
{
    private Dictionary<string, ObjectPool<Enemy>> enemyPools = new Dictionary<string, ObjectPool<Enemy>>();
    private Transform enemyParent;

    List<EnemyInfoData> defaultEnemyDatas = new List<EnemyInfoData>(); // 스테이지별 기본 적
    List<EnemyInfoData> plusEnemyDatas = new List<EnemyInfoData>(); // 추가된 적

    List<EnemyInfoData> spawnEnemyNameList = new List<EnemyInfoData>(); // 스폰할 몬스터 리스트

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
            EnemyInfoData enemyData = spawnEnemyNameList[i];
            StartCoroutine(SpawnEnemyRoutine(enemyData, 1)); // 한 개씩 스폰하도록 개수는 1
        }
    }

    IEnumerator SpawnEnemyRoutine(EnemyInfoData enemyData, int spawnCount) // 적 이름, 동시 스폰 개수
    {
        while (spawnCount > 0)
        {
            // 풀에 여유가 없다면 대기
            if (enemyPools[enemyData.enemyName].IsFull())
            {
                Debug.Log($"No space in pool for {enemyData.enemyName}, waiting...");
                yield return new WaitUntil(() => !enemyPools[enemyData.enemyName].IsFull()); // 풀에 여유가 생길 때까지 대기
            }

            // 풀에 여유가 있으면 스폰
            for (int i = 0; i < spawnCount; i++)
            {
                if (!enemyPools[enemyData.enemyName].IsFull()) // 여유가 있을 경우에만 스폰
                {
                    Enemy enemy = SpawnEnemy(enemyData, GetRandomSpawnPoint());
                    Debug.Log($"{enemyData.enemyName} 스폰 완료");
                }
            }

            // 일정 시간 후 다음 스폰
            yield return new WaitForSeconds(enemyData.spawnCoolTime);
        }
    }

    // 풀에서 적 가져오기
    public Enemy SpawnEnemy(EnemyInfoData enemyData, Vector3 position)
    {
        if (!enemyPools.ContainsKey(enemyData.enemyName))
        {
            Debug.LogError($"No pool found for enemy: {enemyData.enemyName}");
            return null;
        }

        Enemy enemy = enemyPools[enemyData.enemyName].Get(); // 적 생성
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
            defaultEnemyDatas = new List<EnemyInfoData>
    {
        new EnemyInfoData { enemyName = "Test_Goblin", maxHp = 100, attackPower = 10, spawnCoolTime = 2f },
        new EnemyInfoData { enemyName = "Test_Orc", maxHp = 150, attackPower = 20, spawnCoolTime = 3f  },
        new EnemyInfoData { enemyName = "Test_Slime", maxHp = 80, attackPower = 5, spawnCoolTime = 1f  }
    };
        }

        else
        {
            defaultEnemyDatas = new List<EnemyInfoData>
    {
        new EnemyInfoData { enemyName = "Test_Goblin", maxHp = 100, attackPower = 10, spawnCoolTime = 2f },
        new EnemyInfoData { enemyName = "Test_Orc", maxHp = 150, attackPower = 20, spawnCoolTime = 3f  },
        new EnemyInfoData { enemyName = "Test_Slime", maxHp = 80, attackPower = 5, spawnCoolTime = 1f  }
    };
        }

        foreach(EnemyInfoData enemyData in defaultEnemyDatas)
        {
            spawnEnemyNameList.Add(enemyData);
        }      
    }

    void PlusEnemySet(GameProgressDataManager gameProgressDataManager)  // 추가 적 구성(플레이어 선택 기반) // TODO gameProgressDataManager 데이터 안 적 기물 등록 정보 불러오기
    {
        Debug.Log("Adding player-selected enemies");
        // 예시: 유저 커스터마이징
        //spawnEnemyNameList.Add("Test_Goblin");
        //spawnEnemyNameList.Add("Test_Goblin");
        //spawnEnemyNameList.Add("Test_Orc");



        plusEnemyDatas = new List<EnemyInfoData>
    {
        new EnemyInfoData { enemyName = "Test_Slime", maxHp = 200, attackPower = 30 , spawnCoolTime = 0.5f }
    };


        foreach (EnemyInfoData enemyData in plusEnemyDatas)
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
