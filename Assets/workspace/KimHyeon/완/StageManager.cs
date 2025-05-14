using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class StageManager : MonoSingleton<StageManager>
{
    public int currentStage { get; set; }
    Vector3 enemySpawnRangeValue;

    GameProgressDataManager currentGameProgressDataManager; // 이번 회차 데이터를 참조할 변수
    
    GameObject weaponManagerGameObjectbj;
    WeaponManager weaponManager;
    
    GameObject itemSpawnerGameObjectbj;
    ItemSpawner itemSpawner;
    
    GameObject projectileSpawnerGameObjectbj;
    ProjectileSpawner projectileSpawner;
    
    private GameObject currentWeapon;

    Timer timer; // 타이머 객체
    
    EnemySpawner enemySpawner;
    
    private GameObject currentPlayer;
    public Transform playerTransform;

    StageClearType clearType; // 상태 저장

    public void StartStage(GameProgressDataManager gameProgressDataManager) // 해당 스테이지 시작
    {
        clearType = StageClearType.None; // 클리어 상태 초기화
        currentGameProgressDataManager = gameProgressDataManager;

        currentGameProgressDataManager.LastPlayedStageRecord(currentStage); // 해당 스테이지 진행도 기록
        currentGameProgressDataManager.KillCountReset(); // 킬수 리셋

        //TODO: 캐릭터 정보 + 구매한 아이템 정보를 담아 매번 리셋

        var gamePanelController = GameObject.FindObjectOfType<GamePanelController>();
        if (gamePanelController == null)
        {
            Debug.LogError("GamePanelController를 찾을 수 없습니다!");
            return;
        }
        
        // Timer 생성 및 Init
        timer = GameManager.Instance.CreateMonoManagerObject<Timer>("Timer");  // 해당 스테이지 타이머 생성
        timer.Init(this, gamePanelController.TimerText);

        // 스테이지 생성
        StageInit();
        

        //카메라에 플레이를 넣는다.
        CameraManager.Instance.SetStrategy(ScriptableObject.CreateInstance<FollowCameraStrategy>(),playerTransform);
        
        
        // 적 생성
        enemySpawner = GameManager.Instance.CreateMonoManagerObject<EnemySpawner>("EnemySpawner");
        enemySpawner.SpawnEnemies(gameProgressDataManager, currentStage, enemySpawnRangeValue);
        
        // 스테이지 시작 시 UI 초기화
        UIManager.Instance.GetComponentFromPanel<FloorUIController>(UIPanelType.GamePanel)?.UpdateFloor();
        UIManager.Instance.GetComponentFromPanel<CoinUIController>(UIPanelType.GamePanel)?.UpdateCoin();
        UIManager.Instance.GetComponentFromPanel<DifficultyUIController>(UIPanelType.GamePanel)?.UpdateDifficulty();

        // 타이머 작동
        timer.StartTimer();

    }

    void StageInit()
    {
        // TODO 스테이지 생성 - 리소시즈 방식으로
        SpawnPlayerPrefab();

        if (!weaponManagerGameObjectbj)
        {
            weaponManagerGameObjectbj = new GameObject("WeaponManager"); // 새 GameObject 생성
        }
        weaponManager = weaponManagerGameObjectbj.AddComponent<WeaponManager>();
        weaponManager.CreateOrActivateSlotGroup();
        weaponManager.LoadWeaponData(currentGameProgressDataManager);
        currentWeapon = weaponManager.weaponSlotGroupPrefab;
        
        if (!itemSpawnerGameObjectbj)
        {
            itemSpawnerGameObjectbj = new GameObject("ItemSpawner"); // 새 GameObject 생성
        }
        itemSpawner = itemSpawnerGameObjectbj.AddComponent<ItemSpawner>();
        
        if (!projectileSpawnerGameObjectbj)
        {
            projectileSpawnerGameObjectbj = new GameObject("ProjectileSpawner"); // 새 GameObject 생성
        }
        projectileSpawner = projectileSpawnerGameObjectbj.AddComponent<ProjectileSpawner>();

        enemySpawnRangeValue = new Vector3(80f, 0, 80f);
    }
    
    public void SpawnPlayerPrefab()
    {
        // 이미 생성된 플레이어가 있다면 제거
        if (currentPlayer)
            Destroy(currentPlayer);

        // Resources 폴더에서 프리팹 로드
        GameObject playerPrefab = Resources.Load<GameObject>("Prefabs/InGame/Player");
        if (!playerPrefab)
        {
            Debug.LogError("플레이어 프리팹을 찾을 수 없습니다: " + "Prefabs/InGame/Player");
            return;
        }
        
        // 프리팹을 생성하고 위치 지정
        currentPlayer = Instantiate(playerPrefab, new Vector3(-40, 0, 40), Quaternion.identity);
        playerTransform = currentPlayer.GetComponent<Transform>();
        CameraManager.Instance.SetStrategy(new FollowCameraStrategy(), playerTransform);
    }


    #region 스테이지 종료 처리

    public void StageDestroy()
    {
        // 적 스포너에 풀 정리 요청
        if (enemySpawner != null)
        {
            enemySpawner.Cleanup();
            GameManager.Instance.DestroyMonoManager(ref enemySpawner);
        }
        
        // 기타 맵 오브젝트 제거 (추후 추가)
        Destroy(currentPlayer);
        Destroy(currentWeapon);
        Destroy(itemSpawnerGameObjectbj);
        Destroy(weaponManagerGameObjectbj);
        Destroy(projectileSpawnerGameObjectbj);

        if (timer != null) // 타이머 제거
        {
            GameManager.Instance.DestroyMonoManager(ref timer);
        }
        
        // 한 층 내리기: 비쥬얼 -> 나중에 다른 코드로 권한 이전
        FakeFloorSpawner.Instance.RemoveOneFloor();
    }

    public void EndStage(StageClearType stageClearType) // 스테이지 종료 처리와 처리에 필요한 결과 전달
    {
        if(clearType == StageClearType.None) // 클리어 상태 중복 처리 방지
        {
            clearType = stageClearType;
            //GameManager.Instance.DestroyMonoManager(ref timer); // 스테이지 타이머 제거
            GameManager.Instance.OnStageEnd(stageClearType);
        }
       
    }

    public void BossIsDead(Enemy enemy) // 보스 처치 시 실행할 함수
    {
        if(enemy.enemyName == "최종보스") // TODO: 최종 보스 할당
        {
            EndStage(StageClearType.GameWin);
        }

        else
        {
            EndStage(StageClearType.StageWin);
        }
    }

    public void PlayerIsDead() // 캐릭터 사망 시 실행할 함수
    {
        EndStage(StageClearType.Lose);
    }
    
    

    // 종료 판정 유형
    // 타이머 종료 판정 (일반 스테이지 : 승리, 보스 스테이지 : 패배)
    // 그외 실시간 판정 (보스 처치 : 승리, 캐릭터 사망 : 패배, 최종 보스 처치 : 게임 승리)

    #endregion



    #region 스테이지 진행 중 저장 데이터 변동 처리

    // TODO currentGameProgressDataManager 의 함수 사용
    public void CoinPlus(int coinValue) // 스테이지 중 실시간 코인 획득 저장
    {
        currentGameProgressDataManager.AddCoin(coinValue);
    }

    #endregion



    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            GameManager.Instance.TogglePause();
        }
    }
}
