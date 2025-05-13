using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class GameManager : PersistentMonoSingleton<GameManager>
{
    
    public enum GameState { Wait, Playing, Shop, Paused }
    public GameState currentState { get; private set; } = GameState.Wait;
    GameState previousState;


    // 게임 시작 시(하나의 회차) 관리를 위해 생성되는 객체들
    CharacterSelectManager characterSelectManager;  // 최초 캐릭터 선택 객체 생성
    GameProgressDataManager gameProgressDataManager; // 한 회차의 게임의 재화 및 정보를 관리할 객체
    synergyManager synergyManager; // 한 회차의 게임의 시너지를 관리할 객체
    GameEndHandler gameEndHandler; // 한 회차 종료를 관리할 객체
    DetailPopupManager detailPopupManager; // 상세 팝업을 관리할 객체
    int currentStage; // 현재 스테이지 관리

    // 스테이지 시작 시 관리를 위해 생성되는 객체들
    StageManager currentStageManager; // 하나의 스테이지를 관리할 객체
    ShopManager shopManager; // 스테이지 별로 새롭게 생성될 상점 매니저
    
    public StageClearType stageClearType;
      

    #region 메인 타이틀 -> 게임 시작 초기화 (CharacterSelectManager 에서 최초 생성)

    private void Start() // 메인 메뉴에서 게임 시작 누름 (게임 매니저 객체 생성 필요)
    {
        GameStart();
        // CharacterSelectShowBeforeStart();
    }

    async void GameStart()
    {
        // 게임 초기화
        DestroyMonoManager(ref characterSelectManager); // 캐릭터 선택 매니저 제거
        gameProgressDataManager = null; // 이번 회차 정보 데이터 제거
        gameEndHandler = null; // 게임 종료 핸들러 제거
        synergyManager = null;
        DestroyMonoManager(ref detailPopupManager); // 상세 팝업 관리자 제거
        currentStage = 21; // 스테이지 진행도 초기화
        
        gameProgressDataManager = new GameProgressDataManager(); // 한 회차의 게임의 재화 및 정보를 관리할 객체 생성
        await gameProgressDataManager.InitAsync();
        
        //ResetProgressData();
        await gameProgressDataManager.ResetAllDynamicData();
        gameProgressDataManager.GetEnemiesForLevel(); // 1스테이지 디폴트 적 SO 등록
        
        gameEndHandler = new GameEndHandler(); // 한 회차 종료를 관리할 객체 생성
        synergyManager = new synergyManager();
        synergyManager.synergyList = DataManager.Instance.SoContainer.synergyData;
        synergyManager.Initialize();
        synergyManager.UpdateSynergies(gameProgressDataManager);

        // 상세 팝업 관리자 객체 생성 
        detailPopupManager = CreateMonoManagerObject<DetailPopupManager>("DetailPopupManager");

        currentState = GameState.Playing; // 게임 시작됨

        //TestCoinPlus(); //TODO 테스트 코드 제거
    }
    #endregion

    #region 게임 시작 처리

    public void SetSelectedCharacter(CharacterData characterData) // 캐릭터 선택
    {
        gameProgressDataManager.SetCharacter(characterData);
        
        WeaponData default_Weapon = new WeaponData();
        for (int i = 0; i < DataManager.Instance.SoContainer.weaponData.weaponList.Count; i++)
        {
            if (DataManager.Instance.SoContainer.weaponData.weaponList[i].ID == characterData.Character_Default_Weapon_ID)
            {
                default_Weapon = DataManager.Instance.SoContainer.weaponData.weaponList[i];
            }
        }

        if (default_Weapon != null)
        {
            gameProgressDataManager.WeaponCreate_In_Inventory(default_Weapon);
        }
        else
        {
            Debug.Log($"{default_Weapon}이 null임");
        }

        Debug.Log($"[GameManager] 선택된 캐릭터 설정: {characterData.Character_Name}");
    }

    public void StageSceneLoaded() // 최초 스테이지 씬 로딩 완료
    {
        UIManager.Instance.TryFindCoinUIController(); // 👈 이 시점에 CoinUI 연결 시도
        OnNextStageManagerCreate(); // 스테이지 매니저 생성
    }

    #endregion



    #region 게임 종료 처리


    public void OnGameEnd(StageClearType stageClearType) // 게임 종료(회차)
    {
        SceneLoader.Instance.LoadScene("End Scene");
        this.stageClearType = stageClearType;  
        gameEndHandler.SaveRewardAndQuit(stageClearType);
    }

    public void RestartGameToSameCharacter() // 동일 캐릭터 게임 재시작 -> TODO 비정상 작동 가능성 높음
    {
        GameStart();
        OnNextStageManagerCreate();
    }

    public void RestartGameToCharacterSelect() // 캐릭터 선택부터 재시작
    {
        GameStart();
        //CharacterSelectShowBeforeStart();
    }

    public void ThisGameIsOver()
    {
        // TODO 게임 타이틀로 종료 시 추가로 리셋해야될거 있으면 여기 작성
        Debug.Log("게임 매니저 초기화");
        Destroy(gameObject); // 본인 파괴(GameManager)
    }


    #endregion



    #region 개별 스테이지 시작과 종료

    public void OnNextStageManagerCreate() // 다음 스테이지 매니저 생성
    {
        if(currentStageManager == null)
        {
            currentStage--;

            currentStageManager = CreateMonoManagerObject<StageManager>("StageManager");  // 해당 스테이지 매니저 생성
            currentStageManager.currentStage = currentStage; // 플레이 하는 스테이지 단계 전달

            OnStageStart();
        }

        else
        {
            Debug.Log("스테이지 제거중...");
        }
    }

    void OnStageStart() // 스테이지가 시작됨
    {
        // TODO 게임 씬으로 이동(로딩 필요시 호출 시점 변경)
        currentStageManager.StartStage(gameProgressDataManager); // 스테이지 시작, 스테이지 매니저에서 스테이지 관리 시작
        
        synergyManager.UpdateSynergies(gameProgressDataManager);
    }


    public void OnStageEnd(StageClearType resultType) // 스테이지 종료
    {
        Debug.Log($"스테이지 결과: {resultType}");

        if (resultType == StageClearType.StageWin)  // 스테이지 승리 시
        {
            // RewardManager.GiveStageClearReward(gameProgressDataManager); // 게임 진행 데이터 보상 지급

            OpenShop();
        }

        else // 게임 승/패
        {
            OnGameEnd(resultType);
        }

        currentStageManager.StageDestroy(); // 스테이지 초기화

        DestroyMonoManager(ref currentStageManager); // 스테이지 매니저 제거
    }

    #endregion

   

    #region 상점 시작과 종료
    public void OpenShop()
    {
        currentState = GameState.Shop;
        

        // 상점 매니저 생성
        shopManager = CreateMonoManagerObject<ShopManager>("ShopManager");
        shopManager.Init(gameProgressDataManager, UIManager.Instance.GetComponentFromPanel<ShopPanelController>(UIPanelType.ShopPanel), currentStage);

        
        shopManager.ShopOpen(); // 상점 열기
    }

    public void CloseShop()
    {
        currentState = GameState.Playing;

        shopManager.ShopDestroy(); // 상점 초기화

        DestroyMonoManager(ref shopManager);


        // 스테이지 전환
        OnNextStageManagerCreate();
    }


    #endregion



    public void TogglePause() // 일시정지 토글
    {
        if (currentState != GameState.Paused)
        {
            // 퍼즈가 아니었으면, 현재 상태 저장 후 퍼즈
            previousState = currentState;
            Time.timeScale = 0f;
            currentState = GameState.Paused;
            Debug.Log("게임 일시정지 됨");
            
            UIManager.Instance.ShowPanel(UIPanelType.PauseMenuPanel);
        }
        else
        {
            // 퍼즈 상태면, 이전 상태로 복원
            Time.timeScale = 1f;
            currentState = previousState;
            Debug.Log("게임 일시정지 해제");
            
            UIManager.Instance.HidePanel(UIPanelType.PauseMenuPanel);
        }
    }


    public GameObject ShowDetailPopup(UIPanelType panelType, object detailData)
    {
        return detailPopupManager.ShowDetailPopup(
                panelType, detailData);
    }
    
    //데이터를 초기화 해주는 함수
    void ResetProgressData()
    {
        for (int i = gameProgressDataManager.LoadToInventoryItemSO().itemList.Count-1; i >= 0; i--)
        {
            gameProgressDataManager.RemoveItemFromInventory(i);
        }
        
        for (int i = gameProgressDataManager.LoadToInventoryWeaponSO().weaponList.Count-1; i >= 0; i--)
        {
            gameProgressDataManager.RemoveWeaponFromInventory(i);
        }
        
        for (int i = gameProgressDataManager.LoadToInventoryEnemySO().enemyList.Count-1; i >= 0; i--)
        {
            gameProgressDataManager.RemoveEnemyFromInventory(i);
        }
        
        for (int i = gameProgressDataManager.LoadToPlacedEnemySO().enemyList.Count-1; i >= 0; i--)
        {
            gameProgressDataManager.RemovePlacedEnemy(i);
        }
        
        for (int i = gameProgressDataManager.LoadToDefaultEnemyDataSO().enemyList.Count-1; i >= 0; i--)
        {
            gameProgressDataManager.RemoveDefaultEnemy(i);
        }
    }








    // GameObject를 생성하고, 원하는 컴포넌트를 붙여서 반환하는 유틸 함수
    public T CreateMonoManagerObject<T>(string objectName) where T : Component
    {
        GameObject obj = new GameObject(objectName);
        return obj.AddComponent<T>();
    }

    public void DestroyMonoManager<T>(ref T manager) where T : Component
    {
        Debug.Log($"{manager}오브젝트 제거");
        if (manager != null)
        {
            Destroy(manager.gameObject);
            manager = null;
        }
    }

    public GameProgressDataManager LoadGameProgressDataManager()
    {
        return gameProgressDataManager;
    }
    
    public synergyManager LoadGamesynergyManager()
    {
        return synergyManager;
    }




    #region 테스트 코드

    public void TestSetEnemyData() // TODO 적 기물 배치 시 이런식으로 사용
    {
        
       gameProgressDataManager.EnemyCreate_In_BattlePlaced(DataManager.Instance.SoContainer.enemyData.FindEnemy(4001));
       gameProgressDataManager.EnemyCreate_In_BattlePlaced(DataManager.Instance.SoContainer.enemyData.FindEnemy(4002));
       gameProgressDataManager.EnemyCreate_In_BattlePlaced(DataManager.Instance.SoContainer.enemyData.FindEnemy(4003));
       gameProgressDataManager.EnemyCreate_In_BattlePlaced(DataManager.Instance.SoContainer.enemyData.FindEnemy(4004));
       gameProgressDataManager.EnemyCreate_In_BattlePlaced(DataManager.Instance.SoContainer.enemyData.FindEnemy(4005));
       gameProgressDataManager.EnemyCreate_In_BattlePlaced(DataManager.Instance.SoContainer.enemyData.FindEnemy(4006));
       gameProgressDataManager.EnemyCreate_In_BattlePlaced(DataManager.Instance.SoContainer.enemyData.FindEnemy(4007));
       gameProgressDataManager.EnemyCreate_In_BattlePlaced(DataManager.Instance.SoContainer.enemyData.FindEnemy(4008));
       gameProgressDataManager.EnemyCreate_In_BattlePlaced(DataManager.Instance.SoContainer.enemyData.FindEnemy(4009));
       gameProgressDataManager.EnemyCreate_In_BattlePlaced(DataManager.Instance.SoContainer.enemyData.FindEnemy(4010));
       
    }
    
    

    void TestCoinPlus() // TODO 테스트 코드 코인증가
    {
        gameProgressDataManager.AddCoin(500);
    }

    #endregion
    
    
   
}

public enum StageClearType
{
    None,
    StageWin,
    GameWin,
    Lose
}