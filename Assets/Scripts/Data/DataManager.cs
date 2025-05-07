using System;
using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Utilities.Debug; // Task, Task.Run 사용 시 필요

public class DataManager : PersistentMonoSingleton<DataManager>
{
    public SOContainer SoContainer => soContainer;
    [SerializeField] private SOContainer soContainer; // 정적 데이터를 가지고 있는 SO를 담는 컨테이너
    public DynamicSOContainer DynamicSoContainer => dynamicSoContainer; 
    [SerializeField] private DynamicSOContainer dynamicSoContainer; // 동적 데이터를 가지고 있는 SO를 담는 컨테이너

    [SerializeField] private TextAsset[] staticCsvFiles; // 에디터에서 할당할 CSV 파일들

    // 런타임 변동 데이터 저장을 위한 CSV 파일 경로 변수
    private string _runtimeSaveFolderPath;
    
    protected override async void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(gameObject);
        
        // try
        // {
        //     base.Awake();
        //     Debug.Log("DataManager Awake");
        //
        //     // 런타임 변동 데이터 저장 경로 설정
        //     InitializeRuntimeSaveLoadPath();
        //
        //     // DebugUtility 로그 플러싱 코루틴 시작
        //     StartCoroutine(LogFlushCoroutine());
        //     Debug.Log("DataManager 초기화 완료. LogFlushCoroutine 시작.");
        //
        //     LogQueueManager.LogBackgroundMessage("전체 비동기 데이터 로딩 시작 지점.", "DataManager:Start");
        //
        //     // --- Step 1: 정적 데이터 로딩 시작 및 완료 대기 ---
        //     LogQueueManager.LogBackgroundMessage("정적 데이터 비동기 로딩 시작.", "DataManager:Start");
        //     await LoadAndApplyAllStaticDataAsync(null);
        //
        //     LogQueueManager.LogBackgroundMessage("정적 데이터 비동기 로딩 완료.", "DataManager:Start");
        //
        //
        //     // --- Step 2: 동적 데이터 로딩 시작 및 완료 대기 ---
        //     LogQueueManager.LogBackgroundMessage("동적 데이터 비동기 로딩 시작.", "DataManager:Start");
        //     await LoadAllRuntimeDataFromCSVAsync(null);
        //
        //     LogQueueManager.LogBackgroundMessage("동적 데이터 비동기 로딩 완료.", "DataManager:Start");
        //
        //
        //     // --- Step 3: 전체 로딩 완료 후 처리 ---
        //     LogQueueManager.LogBackgroundMessage("전체 데이터 비동기 로딩 프로세스 성공적으로 완료됨.", "DataManager:Start");
        //
        //     // TODO: 로딩 완료 후 게임 시작 준비 완료 알림, 로딩 스크린 숨기기 등 최종 완료 로직
        // }
        // catch (Exception e)
        // {
        //     throw; // TODO 예외 처리
        // }
    }
    
    private IEnumerator LogFlushCoroutine()
    {
        // 0.1초 간격으로 DebugUtility.FlushMessages()를 호출
        WaitForSeconds delay = new WaitForSeconds(0.1f);

        while (true)
        {
            // DebugUtility 큐에 쌓인 메시지를 메인 스레드에서 처리하여 콘솔에 출력
            LogQueueManager.FlushMessages();
            
            yield return delay;
        }
    }

    // ==== 1. 게임 데이터 저장 및 불러오기 로직 (런타임 변동 데이터) ==== //
    #region 게임 데이터 저장 및 불러오기 로직

    /// <summary>
    /// 런타임 변동 데이터 저장/로드 관련 초기 설정을 수행합니다.
    /// 게임 시작 시 호출되어야 합니다.
    /// </summary>
    private void InitializeRuntimeSaveLoadPath()
    {
        // 런타임 변동 데이터 저장을 위한 기본 경로 설정 (Application.persistentDataPath 사용) - 빌드시 실행 환경(Window, Mac, Android 등)에 맞게 달라지는 특징을 지님.
        _runtimeSaveFolderPath = Path.Combine(Application.persistentDataPath, "GameData/SaveDynamicDataToCsv/");
        //_runtimeSaveFolderPath = Path.Combine(Application.persistentDataPath, "GameData/Test/SaveDynamicDataToCsv/"); // 테스트용 폴더 경로
        // 지정한 경로에 폴더가 없으면 만들기
        if (!Directory.Exists(_runtimeSaveFolderPath))
        {
            try
            {
                Directory.CreateDirectory(_runtimeSaveFolderPath);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[DataManager] 런타임 저장 폴더 생성 실패: {_runtimeSaveFolderPath}\n{ex.Message}");
            }
        }
        else
        {
            Debug.Log($"[DataManager] 런타임 저장 경로 설정됨: {_runtimeSaveFolderPath}");
        }
    }

    /// <summary>
    /// 저장된 모든 런타임 변동 데이터를 CSV 파일에서 비동기적으로 불러와 해당 SO 객체에 적용합니다.
    /// 게임 시작 시 호출되어 마지막 저장 상태를 복원합니다.
    /// 이 메서드 안에서 각 동적 데이터 타입별 개별 로드 메서드를 비동기적으로 호출하고 완료를 기다립니다.
    /// (SO 할당 널 체크는 개별 로드/리셋 메서드에서 이루어집니다.)
    /// </summary>
    /// <param name="progress">로딩 진행률을 보고할 IProgress 객체 (0.0f ~ 1.0f).</param>
    /// <returns>정적 데이터 로드 및 적용 작업의 완료를 나타내는 Task.</returns>
    public async Task LoadAllRuntimeDataFromCSVAsync(IProgress<float> progress = null)
    {
        LogQueueManager.LogBackgroundMessage("모든 런타임 데이터 비동기 로드 시작...", "DataManager:LoadAllRuntimeDataFromCSVAsync");

        if (dynamicSoContainer == null)
        {
            LogQueueManager.LogBackgroundError("로드 실패: DynamicSOContainer ScriptableObject가 할당되지 않았습니다. 런타임 데이터 로드 불가.", "DataManager:LoadAllRuntimeDataFromCSVAsync");
            // TODO: SO 할당 실패 시 로딩 실패 처리 로직
            progress?.Report(1.0f); // 오류 발생 시에도 완료 보고
            return;
        }

        // 각 동적 데이터 타입별 개별 로드 함수 호출 Task 리스트
        List<Task> loadTasks = new List<Task>();

        // --- Step 1: 모든 개별 로드 Task 시작 및 리스트에 추가 ---
        // 각 비동기 로드 메서드를 호출하고 반환되는 Task 객체를 리스트에 추가
        
        // Load 시에도 초기값 SO를 넘겨서 파일 없을 때 초기화에 사용합니다.
        loadTasks.Add(LoadDynamicCharacterDataAsync(DynamicSOContainer.DynamicCharacterFileName, dynamicSoContainer.dynamicCharacterData, dynamicSoContainer.dynamicInitCharacterData));
        loadTasks.Add(LoadDynamicWeaponDataAsync(DynamicSOContainer.InventoryWeaponFileName, dynamicSoContainer.inventory_WeaponData, dynamicSoContainer.inventory_InitWeaponData));
        loadTasks.Add(LoadDynamicItemDataAsync(DynamicSOContainer.InventoryItemFileName, dynamicSoContainer.inventory_ItemData, dynamicSoContainer.inventory_InitItemData));
        loadTasks.Add(LoadDynamicEnemyDataAsync(DynamicSOContainer.InventoryEnemyFileName, dynamicSoContainer.inventory_EnemyData, dynamicSoContainer.inventory_InitEnemyData));
        loadTasks.Add(LoadDynamicEnemyDataAsync(DynamicSOContainer.DefaultEnemyFileName, dynamicSoContainer.default_EnemyData, dynamicSoContainer.default_InitEnemyData));
        loadTasks.Add(LoadDynamicEnemyDataAsync(DynamicSOContainer.PlacedEnemyFileName, dynamicSoContainer.placed_EnemyData, dynamicSoContainer.placed_InitEnemyData));
        // --- ▲ 사용중
        loadTasks.Add(LoadDynamicBossDataAsync(DynamicSOContainer.ExBossFileName, dynamicSoContainer.exBossData, dynamicSoContainer.exInitBossData));
        loadTasks.Add(LoadDynamicSynergyDataAsync(DynamicSOContainer.ExSynergyFileName, dynamicSoContainer.exSynergyData, dynamicSoContainer.exInitSynergyData));

        
        int totalTasks = loadTasks.Count;
        int completedTasks = 0; // 완료된 Task 개수 추적 변수


        // --- Step 2: 모든 로드 Task 완료 대기 및 예외 처리 ---
        // Task.WhenAll을 사용하여 모든 Task가 완료될 때까지 기다립니다.
        // Task.WhenAll 자체는 진행률을 보고하지 않으므로, 별도의 방식으로 진행률을 계산해야 합니다.
        LogQueueManager.LogBackgroundMessage($"모든 {totalTasks}개 로드 Task 완료 대기 중...", "DataManager:LoadAllRuntimeDataFromCSVAsync");

        // 개별 Task의 완료를 감지하여 진행률을 보고하는 방법 (좀 더 복잡하지만 정확)
        var progressMonitorTasks = loadTasks.Select(task => task.ContinueWith(_ =>
        {
            Interlocked.Increment(ref completedTasks);
            progress?.Report((float)completedTasks / totalTasks);
             LogQueueManager.LogBackgroundMessage($"Task 완료. 완료 개수: {completedTasks}/{totalTasks}", "DataManager:LoadAllRuntimeDataFromCSVAsync");
        })).ToList();


        try
        {
            await Task.WhenAll(loadTasks);
            LogQueueManager.LogBackgroundMessage("모든 런타임 데이터 비동기 로드 및 적용 완료.", "DataManager:LoadAllRuntimeDataFromCSVAsync");

        }
        catch (Exception ex)
        {
            // 하나 이상의 Task에서 예외가 발생한 경우 이 블록이 실행됩니다.
            // Task.WhenAll은 하나 이상의 예외가 발생하면 AggregateException을 던집니다.
            // AggregateException.InnerExceptions 컬렉션에서 모든 예외를 확인할 수 있습니다.
            if (ex is AggregateException aggEx)
            {
                 LogQueueManager.LogBackgroundError($"런타임 데이터 로드 중 여러 예외 발생 ({aggEx.InnerExceptions.Count}개).", "DataManager:LoadAllRuntimeDataFromCSVAsync");
                 foreach (var innerEx in aggEx.InnerExceptions)
                 {
                     LogQueueManager.LogBackgroundError($"로드 중 예외: {innerEx.Message}\nStackTrace: {innerEx.StackTrace}", "DataManager:LoadAllRuntimeDataFromCSVAsync");
                     // TODO: 개별 예외에 따른 추가 처리 로직
                 }
            }
            else
            {
                // AggregateException이 아닌 다른 단일 예외가 발생한 경우 (거의 발생하지 않음, 보통 Task.WhenAll은 AggregateException 반환)
                 LogQueueManager.LogBackgroundError($"런타임 데이터 로드 중 예외 발생: {ex.Message}\nStackTrace: {ex.StackTrace}", "DataManager:LoadAllRuntimeDataFromCSVAsync");
                 // TODO: 단일 예외에 따른 추가 처리 로직
            }

            // TODO: 로딩 중 예외 발생 시 전체 로딩 실패 처리 로직
            // 예: 오류 상태 UI 표시 등
        }
        finally
        {
            await Task.WhenAll(progressMonitorTasks);
             progress?.Report(1.0f);
             LogQueueManager.LogBackgroundMessage("Task 진행률 보고 Task 완료.", "DataManager:LoadAllRuntimeDataFromCSVAsync");
        }


        // TODO: 로딩 완료 후 추가 로직 (성공/실패 관계없이 실행될 부분)
        // 예: 로딩 완료 콜백 호출, 초기 로딩 스크린 숨기기 등
    }

    /// <summary>
    /// 현재 모든 런타임 변동 데이터를 CSV 파일로 비동기적으로 저장합니다.
    /// 이 메서드 안에서 각 동적 데이터 타입별 개별 저장 메서드를 비동기적으로 호출하고 완료를 기다립니다.
    /// </summary>
    public async Task SaveAllRuntimeDataToCSVAsync()
    {
        LogQueueManager.LogBackgroundMessage("모든 런타임 데이터 비동기 저장 시작...", "DataManager:SaveAllRuntimeDataToCSVAsync");

        if (dynamicSoContainer == null)
        {
            LogQueueManager.LogBackgroundError("저장 실패: DynamicSOContainer ScriptableObject가 할당되지 않았습니다. 런타임 데이터 저장 불가.", "DataManager:SaveAllRuntimeDataToCSVAsync");
            // TODO: SO 할당 실패 시 저장 실패 처리 로직
            return;
        }

        // 각 동적 데이터 타입별 개별 저장 함수 호출 Task 리스트
        List<Task> saveTasks = new List<Task>();

        // --- Step 1: 모든 개별 저장 Task 시작 및 리스트에 추가 ---
        // 각 비동기 저장 메서드를 호출하고 반환되는 Task 객체를 리스트에 추가
        saveTasks.Add(SaveDynamicCharacterDataAsync(DynamicSOContainer.DynamicCharacterFileName, dynamicSoContainer.dynamicCharacterData));
        saveTasks.Add(SaveDynamicWeaponDataAsync(DynamicSOContainer.InventoryWeaponFileName, dynamicSoContainer.inventory_WeaponData));
        saveTasks.Add(SaveDynamicItemDataAsync(DynamicSOContainer.InventoryItemFileName, dynamicSoContainer.inventory_ItemData));
        saveTasks.Add(SaveDynamicEnemyDataAsync(DynamicSOContainer.InventoryEnemyFileName, dynamicSoContainer.inventory_EnemyData));
        saveTasks.Add(SaveDynamicEnemyDataAsync(DynamicSOContainer.DefaultEnemyFileName, dynamicSoContainer.default_EnemyData));
        saveTasks.Add(SaveDynamicEnemyDataAsync(DynamicSOContainer.PlacedEnemyFileName, dynamicSoContainer.placed_EnemyData));

        saveTasks.Add(SaveDynamicBossDataAsync(DynamicSOContainer.ExBossFileName, dynamicSoContainer.exBossData));
        saveTasks.Add(SaveDynamicSynergyDataAsync(DynamicSOContainer.ExSynergyFileName, dynamicSoContainer.exSynergyData));

        // --- Step 2: 모든 저장 Task 완료 대기 및 예외 처리 ---
        // Task.WhenAll을 사용하여 모든 Task가 완료될 때까지 기다립니다.
        LogQueueManager.LogBackgroundMessage($"모든 {saveTasks.Count}개 저장 Task 완료 대기 중...", "DataManager:SaveAllRuntimeDataToCSVAsync");

        try
        {
            await Task.WhenAll(saveTasks);
            LogQueueManager.LogBackgroundMessage("모든 런타임 데이터 비동기 저장 완료.", "DataManager:SaveAllRuntimeDataToCSVAsync");

        }
        catch (Exception ex)
        {
            // 하나 이상의 Task에서 예외가 발생한 경우 이 블록이 실행됩니다.
            // Task.WhenAll은 하나 이상의 예외가 발생하면 AggregateException을 던집니다.
            // AggregateException.InnerExceptions 컬렉션에서 모든 예외를 확인할 수 있습니다.
            if (ex is AggregateException aggEx)
            {
                 LogQueueManager.LogBackgroundError($"런타임 데이터 저장 중 여러 예외 발생 ({aggEx.InnerExceptions.Count}개).", "DataManager:SaveAllRuntimeDataToCSVAsync");
                 foreach (var innerEx in aggEx.InnerExceptions)
                 {
                     LogQueueManager.LogBackgroundError($"저장 중 예외: {innerEx.Message}\nStackTrace: {innerEx.StackTrace}", "DataManager:SaveAllRuntimeDataToCSVAsync");
                     // TODO: 개별 예외에 따른 추가 처리 로직
                 }
            }
            else
            {
                // AggregateException이 아닌 다른 단일 예외가 발생한 경우 (거의 발생하지 않음, 보통 Task.WhenAll은 AggregateException 반환)
                 LogQueueManager.LogBackgroundError($"런타임 데이터 저장 중 예외 발생: {ex.Message}\nStackTrace: {ex.StackTrace}", "DataManager:SaveAllRuntimeDataToCSVAsync");
                 // TODO: 단일 예외에 따른 추가 처리 로직
            }

            // TODO: 저장 중 예외 발생 시 전체 저장 실패 처리 로직
            // 예: 오류 상태 UI 표시 등
        }

        // TODO: 저장 완료 후 추가 로직 (성공/실패 관계없이 실행될 부분)
        // 예: 저장 완료 알림 표시 등
    }

    /// <summary>
    /// 모든 런타임 변동 데이터를 초기 상태로 비동기적으로 만들고 해당 CSV 파일도 초기 상태로 저장합니다.
    /// 이 메서드 안에서 각 동적 데이터 타입별 개별 초기화 메서드를 비동기적으로 호출하고 완료를 기다립니다.
    /// (SO 할당 널 체크는 개별 초기화 메서드에서 이루어집니다.)
    /// </summary>
    public async Task ResetAllRuntimeDataAsync()
    {
        LogQueueManager.LogBackgroundMessage("모든 런타임 데이터 비동기 초기화 시작...", "DataManager:ResetAllRuntimeDataAsync");

        if (dynamicSoContainer == null)
        {
            LogQueueManager.LogBackgroundError("초기화 실패: DynamicSOContainer ScriptableObject가 할당되지 않았습니다.", "DataManager:ResetAllRuntimeDataAsync");
            // TODO: SO 할당 실패 시 초기화 실패 처리 로직
            return;
        }

        // 각 동적 데이터 타입별 개별 초기화 함수 호출 Task 리스트
        List<Task> resetTasks = new List<Task>();

        // --- Step 1: 모든 개별 초기화 Task 시작 및 리스트에 추가 ---
        // 각 비동기 초기화 메서드를 호출하고 반환되는 Task 객체를 리스트에 추가
        // 개별 SO의 널 체크는 각 Reset 메서드 내부에서 처리됩니다.

        // 각 개별 Reset 함수에 런타임 SO, 초기값 SO, 파일 이름을 전달합니다.
        resetTasks.Add(ResetDynamicCharacterDataAsync(DynamicSOContainer.DynamicCharacterFileName, dynamicSoContainer.dynamicCharacterData, dynamicSoContainer.dynamicInitCharacterData));
        resetTasks.Add(ResetDynamicWeaponDataAsync(DynamicSOContainer.InventoryWeaponFileName, dynamicSoContainer.inventory_WeaponData, dynamicSoContainer.inventory_InitWeaponData));
        resetTasks.Add(ResetDynamicItemDataAsync(DynamicSOContainer.InventoryItemFileName, dynamicSoContainer.inventory_ItemData, dynamicSoContainer.inventory_InitItemData));
        resetTasks.Add(ResetDynamicEnemyDataAsync(DynamicSOContainer.InventoryEnemyFileName, dynamicSoContainer.inventory_EnemyData, dynamicSoContainer.inventory_InitEnemyData));
        resetTasks.Add(ResetDynamicEnemyDataAsync(DynamicSOContainer.DefaultEnemyFileName, dynamicSoContainer.default_EnemyData, dynamicSoContainer.default_InitEnemyData));
        resetTasks.Add(ResetDynamicEnemyDataAsync(DynamicSOContainer.PlacedEnemyFileName, dynamicSoContainer.placed_EnemyData, dynamicSoContainer.placed_InitEnemyData));

        resetTasks.Add(ResetDynamicBossDataAsync(DynamicSOContainer.ExBossFileName, dynamicSoContainer.exBossData, dynamicSoContainer.exInitBossData));
        resetTasks.Add(ResetDynamicSynergyDataAsync(DynamicSOContainer.ExSynergyFileName, dynamicSoContainer.exSynergyData, dynamicSoContainer.exInitSynergyData));

        
        // --- Step 2: 모든 초기화 Task 완료 대기 및 예외 처리 ---
        // Task.WhenAll을 사용하여 모든 Task가 완료될 때까지 기다립니다.
        LogQueueManager.LogBackgroundMessage($"모든 {resetTasks.Count}개 초기화 Task 완료 대기 중...", "DataManager:ResetAllRuntimeDataAsync");

        try
        {
            await Task.WhenAll(resetTasks);
            LogQueueManager.LogBackgroundMessage("모든 런타임 데이터 비동기 초기화 완료.", "DataManager:ResetAllRuntimeDataAsync");

        }
        catch (Exception ex)
        {
            // 하나 이상의 Task에서 예외가 발생한 경우 이 블록이 실행됩니다.
            // Task.WhenAll은 하나 이상의 예외가 발생하면 AggregateException을 던집니다.
            // AggregateException.InnerExceptions 컬렉션에서 모든 예외를 확인할 수 있습니다.
            if (ex is AggregateException aggEx)
            {
                 LogQueueManager.LogBackgroundError($"런타임 데이터 초기화 중 여러 예외 발생 ({aggEx.InnerExceptions.Count}개).", "DataManager:ResetAllRuntimeDataAsync");
                 foreach (var innerEx in aggEx.InnerExceptions)
                 {
                     LogQueueManager.LogBackgroundError($"초기화 중 예외: {innerEx.Message}\nStackTrace: {innerEx.StackTrace}", "DataManager:ResetAllRuntimeDataAsync");
                     // TODO: 개별 예외에 따른 추가 처리 로직
                 }
            }
            else
            {
                // AggregateException이 아닌 다른 단일 예외가 발생한 경우 (거의 발생하지 않음, 보통 Task.WhenAll은 AggregateException 반환)
                 LogQueueManager.LogBackgroundError($"런타임 데이터 초기화 중 예외 발생: {ex.Message}\nStackTrace: {ex.StackTrace}", "DataManager:ResetAllRuntimeDataAsync");
                 // TODO: 단일 예외에 따른 추가 처리 로직
            }

            // TODO: 초기화 중 예외 발생 시 전체 초기화 실패 처리 로직
            // 예: 오류 상태 UI 표시 등
        }

        // TODO: 초기화 완료 후 추가 로직 (성공/실패 관계없이 실행될 부분)
        // 예: UI 상태 업데이트 등
    }

    #region 동적 데이터 타입별 로드/저장/초기화 메서드

    // --- Weapon 데이터 메서드 ---

    #region Weapon 데이터 메서드

    /// <summary> WeaponDataSO 인스턴스에 저장된 Weapon 런타임 데이터를 비동기적으로 로드합니다. </summary>
    public async Task LoadDynamicWeaponDataAsync(string fileName, WeaponDataSO weaponSo, WeaponDataSO initWeaponSo)
    {
        LogQueueManager.LogBackgroundMessage($"{fileName} 동적 데이터 비동기 로딩 시작.", "DataManager:LoadDynamicWeaponDataAsync");

        if (!weaponSo)
        {
            LogQueueManager.LogBackgroundWarning($"{fileName}: 대상 WeaponDataSO가 null입니다. 로드 스킵.", "DataManager:LoadDynamicWeaponDataAsync");
            return;
        }

        string filePath = Path.Combine(_runtimeSaveFolderPath, fileName + ".csv");

        // --- Step 1: Raw CSV 데이터 로드 (백그라운드 Task) ---
        LogQueueManager.LogBackgroundMessage($"{fileName} Raw CSV 데이터 백그라운드 로딩 중.", "DataManager:LoadDynamicWeaponDataAsync");
        List<Dictionary<string, string>> rawData = await Task.Run(() => LoadCSVGeneric.LoadDataTask(filePath, fileName));
        LogQueueManager.LogBackgroundMessage($"{fileName} Raw CSV 데이터 로드 완료. rawData == null ? {rawData == null}", "DataManager:LoadDynamicWeaponDataAsync");


        if (rawData == null || rawData.Count == 0)
        {
            LogQueueManager.LogBackgroundWarning($"{fileName} 파일 로드 실패 또는 비어 있음. 초기 데이터로 리셋합니다.", "DataManager:LoadDynamicWeaponDataAsync");
            await ResetDynamicWeaponDataAsync(fileName, weaponSo, initWeaponSo);
            return;
        }

        // --- Step 2: Raw 데이터 맵핑 (백그라운드 Task) ---
        LogQueueManager.LogBackgroundMessage($"{fileName} Raw 데이터 백그라운드 맵핑 중.", "DataManager:LoadDynamicWeaponDataAsync");
        List<WeaponData> weaponList = await Task.Run(() =>
        {
            return CsvDataMapper.MapDictListToWeaponDataList(rawData);
        });
        LogQueueManager.LogBackgroundMessage($"{fileName} 데이터 맵핑 완료. weaponList == null ? {weaponList == null}", "DataManager:LoadDynamicWeaponDataAsync");


        if (weaponList == null)
        {
            LogQueueManager.LogBackgroundError($"{fileName} 데이터 맵핑 실패 또는 null 반환. 데이터 적용 안 함.", "DataManager:LoadDynamicWeaponDataAsync");
            await ResetDynamicWeaponDataAsync(fileName, weaponSo, initWeaponSo);
            return;
        }

        // --- Step 3: 맵핑된 데이터 SO에 할당 (메인 스레드) ---
        LogQueueManager.LogBackgroundMessage($"{fileName} 맵핑된 데이터 SO에 할당 중.", "DataManager:LoadDynamicWeaponDataAsync");
        weaponSo.weaponList = weaponList;

        LogQueueManager.LogBackgroundMessage($"{fileName} 동적 데이터 로드 및 적용 성공. 개수: {weaponSo.weaponList.Count}", "DataManager:LoadDynamicWeaponDataAsync");

        // TODO: 전체 로딩 진행률 계산 및 보고 로직 (LoadAllDynamicDataAsync에서 관리)
        // progress?.Report(currentProgress);
    }
    
    
    /// <summary> WeaponDataSO 인스턴스에 저장된 Weapon 런타임 데이터를 비동기적으로 저장합니다. </summary>
    public async Task SaveDynamicWeaponDataAsync(string fileName, WeaponDataSO weaponSo)
    {
        LogQueueManager.LogBackgroundMessage($"{fileName} 동적 데이터 비동기 저장 시작.", "DataManager:SaveDynamicWeaponDataAsync");

        if (!weaponSo || weaponSo.weaponList == null)
        {
            LogQueueManager.LogBackgroundWarning($"{fileName}: 대상 WeaponDataSO 또는 리스트가 null입니다. 저장 스킵.", "DataManager:SaveDynamicDataAsync");
            return;
        }

        if (string.IsNullOrEmpty(_runtimeSaveFolderPath) || !Directory.Exists(_runtimeSaveFolderPath))
        {
            LogQueueManager.LogBackgroundError($"저장 실패: 유효한 저장 경로가 설정되지 않았습니다: {_runtimeSaveFolderPath}", "DataManager:SaveDynamicDataAsync");
            return;
        }

        // --- Step 1: 데이터 맵핑 및 파일 저장 (백그라운드 Task) ---
        LogQueueManager.LogBackgroundMessage($"{fileName} 데이터 백그라운드 맵핑 및 파일 저장 중.", "DataManager:SaveDynamicDataAsync");

        await Task.Run(() =>
        {
            List<WeaponData> dataToSave = weaponSo.weaponList;
            List<Dictionary<string, string>> saveCsvData = CsvDataMapper.MapWeaponDataListToDictList(dataToSave);

            if (saveCsvData == null)
            {
                LogQueueManager.LogBackgroundError($"{fileName} 저장 맵핑 실패. 파일 저장 스킵.", "DataManager:SaveDynamicDataAsync");
                return;
            }

            string currentFilePath = Path.Combine(_runtimeSaveFolderPath, fileName + ".csv");
            string[] headers = CsvDataMapper.WeaponDataHeaders;

            WriteCSVHelper.SaveDictListToCSV(saveCsvData, currentFilePath, fileName, headers);
        });

        LogQueueManager.LogBackgroundMessage($"{fileName} 동적 데이터 비동기 저장 완료.", "DataManager:SaveDynamicDataAsync");
    }

    /// <summary> WeaponDataSO 인스턴스에 저장된 Weapon 런타임 데이터를 초기 상태로 만들고 해당 CSV 파일도 초기 상태로 저장합니다.  </summary>
    public async Task ResetDynamicWeaponDataAsync(string fileName, WeaponDataSO weaponSo, WeaponDataSO initWeaponSo)
    {
        LogQueueManager.LogBackgroundMessage($"{fileName} 동적 데이터 리셋 시작.", "DataManager:ResetDynamicWeaponDataAsync");

        if (!weaponSo || !initWeaponSo)
        {
            LogQueueManager.LogBackgroundWarning($"{fileName}: 대상/초기 WeaponDataSO가 null입니다. 리셋 스킵.", "DataManager:ResetDynamicDataAsync");
            return;
        }

        List<WeaponData> initialDataDeepCopy = null;

        // --- Step 1: 초기 데이터 깊은 복사 (백그라운드 Task) ---
        LogQueueManager.LogBackgroundMessage($"{fileName} 초기 데이터 깊은 복사 중.", "DataManager:ResetDynamicDataAsync");

        initialDataDeepCopy = await Task.Run(() =>
        {
            List<WeaponData> sourceList = initWeaponSo.weaponList;
            if (sourceList == null)
            {
                 LogQueueManager.LogBackgroundWarning($"{fileName}: 초기값 SO의 리스트가 null입니다. 빈 리스트로 복사합니다.", "DataManager:ResetDynamicDataAsync");
                 return new List<WeaponData>();
            }

            List<WeaponData> newList = new List<WeaponData>(sourceList.Count);
            foreach (var item in sourceList)
            {
                if (item != null)
                {
                     newList.Add(new WeaponData(item));
                }
                else
                {
                     LogQueueManager.LogBackgroundWarning($"{fileName}: 초기 데이터 리스트에 null 객체가 포함되어 있습니다. 해당 객체는 복사하지 않습니다.", "DataManager:ResetDynamicDataAsync");
                }
            }
            LogQueueManager.LogBackgroundMessage($"{fileName} 초기 데이터 깊은 복사 Task 완료. 복사된 개수: {newList.Count}", "DataManager:ResetDynamicDataAsync");
            return newList;
        });


        LogQueueManager.LogBackgroundMessage($"{fileName} 초기 데이터 깊은 복사 완료.", "DataManager:ResetDynamicWeaponDataAsync");


        if (initialDataDeepCopy == null) // 안전 장치 (현재 람다 구현상 null이 될 가능성은 낮음)
        {
            LogQueueManager.LogBackgroundError($"{fileName} 초기 데이터 깊은 복사 실패.", "DataManager:ResetDynamicDataAsync");
            return;
        }

        // --- Step 2: 깊은 복사된 데이터를 런타임 SO에 할당 (메인 스레드) ---
        LogQueueManager.LogBackgroundMessage($"{fileName} 깊은 복사 데이터 런타임 SO에 할당 중.", "DataManager:ResetDynamicDataAsync");
        weaponSo.weaponList = initialDataDeepCopy;

        // --- Step 3: 리셋된 데이터 저장 (비동기 Task 호출) ---
        LogQueueManager.LogBackgroundMessage($"{fileName} 리셋된 데이터 저장 시작.", "DataManager:ResetDynamicDataAsync");
        await SaveDynamicWeaponDataAsync(fileName, weaponSo);

        LogQueueManager.LogBackgroundMessage($"{fileName} 동적 데이터 리셋 및 저장 완료.", "DataManager:ResetDynamicDataAsync");

        // TODO: 필요시 리셋 완료 관련 추가 로직
    }

    #endregion

    // --- Item 데이터 메서드 ---

    #region Item 데이터 메서드

    /// <summary> ItemDataSO 인스턴스에 저장된 Item 런타임 데이터를 비동기적으로 로드합니다. </summary>
    public async Task LoadDynamicItemDataAsync(string fileName, ItemDataSO itemSo, ItemDataSO initItemSo)
    {
        LogQueueManager.LogBackgroundMessage($"{fileName} 동적 데이터 비동기 로딩 시작.", "DataManager:LoadDynamicItemDataAsync");

        if (!itemSo)
        {
            LogQueueManager.LogBackgroundWarning($"{fileName}: 대상 ItemDataSO가 null입니다. 로드 스킵.", "DataManager:LoadDynamicItemDataAsync");
            return;
        }

        string filePath = Path.Combine(_runtimeSaveFolderPath, fileName + ".csv");

        // --- Step 1: Raw CSV 데이터 로드 (백그라운드 Task) ---
        LogQueueManager.LogBackgroundMessage($"{fileName} Raw CSV 데이터 백그라운드 로딩 중.", "DataManager:LoadDynamicItemDataAsync");
        List<Dictionary<string, string>> rawData = await Task.Run(() => LoadCSVGeneric.LoadDataTask(filePath, fileName));
        LogQueueManager.LogBackgroundMessage($"{fileName} Raw CSV 데이터 로드 완료. rawData == null ? {rawData == null}", "DataManager:LoadDynamicItemDataAsync");


        if (rawData == null || rawData.Count == 0)
        {
            LogQueueManager.LogBackgroundWarning($"{fileName} 파일 로드 실패 또는 비어 있음. 초기 데이터로 리셋합니다.", "DataManager:LoadDynamicItemDataAsync");
            // Reset 함수 호출 (async Task)
            await ResetDynamicItemDataAsync(fileName, itemSo, initItemSo);
            return;
        }

        // --- Step 2: Raw 데이터 맵핑 (백그라운드 Task) ---
        LogQueueManager.LogBackgroundMessage($"{fileName} Raw 데이터 백그라운드 맵핑 중.", "DataManager:LoadDynamicItemDataAsync");
        List<ItemData> itemList = await Task.Run(() =>
        {
            return CsvDataMapper.MapDictListToItemDataList(rawData);
        });
        LogQueueManager.LogBackgroundMessage($"{fileName} 데이터 맵핑 완료. itemList == null ? {itemList == null}", "DataManager:LoadDynamicItemDataAsync");


        if (itemList == null) 
        {
            LogQueueManager.LogBackgroundError($"{fileName} 데이터 맵핑 실패 또는 null 반환. 데이터 적용 안 함.", "DataManager:LoadDynamicItemDataAsync");
            // 맵핑 실패 시 초기 데이터로 리셋 (async Task)
            await ResetDynamicItemDataAsync(fileName, itemSo, initItemSo);
            return;
        }

        // --- Step 3: 맵핑된 데이터 SO에 할당 (메인 스레드) ---
        LogQueueManager.LogBackgroundMessage($"{fileName} 맵핑된 데이터 SO에 할당 중.", "DataManager:LoadDynamicItemDataAsync");
        itemSo.itemList = itemList;

        LogQueueManager.LogBackgroundMessage($"{fileName} 동적 데이터 로드 및 적용 성공. 개수: {itemSo.itemList.Count}", "DataManager:LoadDynamicItemDataAsync");

        // TODO: 전체 로딩 진행률 계산 및 보고 로직 (LoadAllRuntimeDataFromCSVAsync에서 관리)
        // progress?.Report(currentProgress);
    }

    /// <summary> ItemDataSO 인스턴스에 저장된 Item 런타임 데이터를 비동기적으로 저장합니다. </summary>
    public async Task SaveDynamicItemDataAsync(string fileName, ItemDataSO itemSo)
    {
        LogQueueManager.LogBackgroundMessage($"{fileName} 동적 데이터 비동기 저장 시작.", "DataManager:SaveDynamicItemDataAsync");

        if (!itemSo || itemSo.itemList == null) // SO 또는 리스트가 null이면 저장할 데이터 없음
        {
            LogQueueManager.LogBackgroundWarning($"{fileName}: 대상 ItemDataSO 또는 리스트가 null입니다. 저장 스킵.", "DataManager:SaveDynamicItemDataAsync");
            return;
        }

        if (string.IsNullOrEmpty(_runtimeSaveFolderPath) || !Directory.Exists(_runtimeSaveFolderPath))
        {
            LogQueueManager.LogBackgroundError($"저장 실패: 유효한 저장 경로가 설정되지 않았습니다: {_runtimeSaveFolderPath}", "DataManager:SaveDynamicItemDataAsync");
            return;
        }

        // --- Step 1: 데이터 맵핑 및 파일 저장 (백그라운드 Task) ---
        LogQueueManager.LogBackgroundMessage($"{fileName} 데이터 백그라운드 맵핑 및 파일 저장 중.", "DataManager:SaveDynamicItemDataAsync");

        await Task.Run(() =>
        {
            List<ItemData> dataToSave = itemSo.itemList;
            List<Dictionary<string, string>> saveCsvData = CsvDataMapper.MapItemDataListToDictList(dataToSave);

            if (saveCsvData == null)
            {
                LogQueueManager.LogBackgroundError($"{fileName} 저장 맵핑 실패. 파일 저장 스킵.", "DataManager:SaveDynamicItemDataAsync");
                return;
            }

            string currentFilePath = Path.Combine(_runtimeSaveFolderPath, fileName + ".csv");
            string[] headers = CsvDataMapper.ItemDataHeaders;

            WriteCSVHelper.SaveDictListToCSV(saveCsvData, currentFilePath, fileName, headers);
        });

        LogQueueManager.LogBackgroundMessage($"{fileName} 동적 데이터 비동기 저장 완료.", "DataManager:SaveDynamicItemDataAsync");
    }

    /// <summary> Item 런타임 데이터를 초기 데이터로 리셋하고 저장합니다. </summary>
    public async Task ResetDynamicItemDataAsync(string fileName, ItemDataSO itemSo, ItemDataSO initItemSo)
    {
        LogQueueManager.LogBackgroundMessage($"{fileName} 동적 데이터 리셋 시작.", "DataManager:ResetDynamicItemDataAsync");

        if (!itemSo || !initItemSo)
        {
            LogQueueManager.LogBackgroundWarning($"{fileName}: 대상/초기 ItemDataSO가 null입니다. 리셋 스킵.", "DataManager:ResetDynamicItemDataAsync");
            return;
        }

        List<ItemData> initialDataDeepCopy = null;

        // --- Step 1: 초기 데이터 깊은 복사 (백그라운드 Task) ---
        LogQueueManager.LogBackgroundMessage($"{fileName} 초기 데이터 깊은 복사 중.", "DataManager:ResetDynamicItemDataAsync");

        initialDataDeepCopy = await Task.Run(() =>
        {
            List<ItemData> sourceList = initItemSo.itemList;
            if (sourceList == null)
            {
                 LogQueueManager.LogBackgroundWarning($"{fileName}: 초기값 SO의 리스트가 null입니다. 빈 리스트로 복사합니다.", "DataManager:ResetDynamicItemDataAsync");
                 return new List<ItemData>();
            }

            List<ItemData> newList = new List<ItemData>(sourceList.Count);
            foreach (var item in sourceList)
            {
                if (item != null)
                {
                     newList.Add(new ItemData(item));
                }
                else
                {
                     LogQueueManager.LogBackgroundWarning($"{fileName}: 초기 데이터 리스트에 null 객체가 포함되어 있습니다. 해당 객체는 복사하지 않습니다.", "DataManager:ResetDynamicItemDataAsync");
                }
            }
            LogQueueManager.LogBackgroundMessage($"{fileName} 초기 데이터 깊은 복사 Task 완료. 복사된 개수: {newList.Count}", "DataManager:ResetDynamicItemDataAsync");
            return newList;
        });


        LogQueueManager.LogBackgroundMessage($"{fileName} 초기 데이터 깊은 복사 완료.", "DataManager:ResetDynamicItemDataAsync");


        if (initialDataDeepCopy == null) // 안전 장치 (현재 람다 구현상 null이 될 가능성은 낮음)
        {
            LogQueueManager.LogBackgroundError($"{fileName} 초기 데이터 깊은 복사 실패.", "DataManager:ResetDynamicItemDataAsync");
            return;
        }

        // --- Step 2: 깊은 복사된 데이터를 런타임 SO에 할당 (메인 스레드) ---
        LogQueueManager.LogBackgroundMessage($"{fileName} 깊은 복사 데이터 런타임 SO에 할당 중.", "DataManager:ResetDynamicItemDataAsync");
        itemSo.itemList = initialDataDeepCopy;

        // --- Step 3: 리셋된 데이터 저장 (비동기 Task 호출) ---
        LogQueueManager.LogBackgroundMessage($"{fileName} 리셋된 데이터 저장 시작.", "DataManager:ResetDynamicItemDataAsync");
        await SaveDynamicItemDataAsync(fileName, itemSo);

        LogQueueManager.LogBackgroundMessage($"{fileName} 동적 데이터 리셋 및 저장 완료.", "DataManager:ResetDynamicItemDataAsync");

        // TODO: 필요시 리셋 완료 관련 추가 로직
    }
    #endregion

    // --- Character 데이터 메서드 ---

    #region Character 데이터 메서드

    /// <summary> CharacterDataSO 인스턴스에 저장된 Character 런타임 데이터를 비동기적으로 로드합니다. </summary>
    public async Task LoadDynamicCharacterDataAsync(string fileName, CharacterDataSO characterSo, CharacterDataSO initCharacterSo)
    {
        LogQueueManager.LogBackgroundMessage($"{fileName} 동적 데이터 비동기 로딩 시작.", "DataManager:LoadDynamicCharacterDataAsync");

        if (!characterSo)
        {
            LogQueueManager.LogBackgroundWarning($"{fileName}: 대상 CharacterDataSO가 null입니다. 로드 스킵.", "DataManager:LoadDynamicCharacterDataAsync");
            return;
        }

        string filePath = Path.Combine(_runtimeSaveFolderPath, fileName + ".csv");

        // --- Step 1: Raw CSV 데이터 로드 (백그라운드 Task) ---
        LogQueueManager.LogBackgroundMessage($"{fileName} Raw CSV 데이터 백그라운드 로딩 중.", "DataManager:LoadDynamicCharacterDataAsync");
        List<Dictionary<string, string>> rawData = await Task.Run(() => LoadCSVGeneric.LoadDataTask(filePath, fileName));
        LogQueueManager.LogBackgroundMessage($"{fileName} Raw CSV 데이터 로드 완료. rawData == null ? {rawData == null}", "DataManager:LoadDynamicCharacterDataAsync");


        if (rawData == null || rawData.Count == 0)
        {
            LogQueueManager.LogBackgroundWarning($"{fileName} 파일 로드 실패 또는 비어 있음. 초기 데이터로 리셋합니다.", "DataManager:LoadDynamicCharacterDataAsync");
            // Reset 함수 호출 (async Task)
            await ResetDynamicCharacterDataAsync(fileName, characterSo, initCharacterSo);
            return;
        }

        // --- Step 2: Raw 데이터 맵핑 (백그라운드 Task) ---
        LogQueueManager.LogBackgroundMessage($"{fileName} Raw 데이터 백그라운드 맵핑 중.", "DataManager:LoadDynamicCharacterDataAsync");
        List<CharacterData> characterList = await Task.Run(() =>
        {
            return CsvDataMapper.MapDictListToCharacterDataList(rawData);
        });
        LogQueueManager.LogBackgroundMessage($"{fileName} 데이터 맵핑 완료. characterList == null ? {characterList == null}", "DataManager:LoadDynamicCharacterDataAsync");


        if (characterList == null) 
        {
            LogQueueManager.LogBackgroundError($"{fileName} 데이터 맵핑 실패 또는 null 반환. 데이터 적용 안 함.", "DataManager:LoadDynamicCharacterDataAsync");
            // 맵핑 실패 시 초기 데이터로 리셋 (async Task)
            await ResetDynamicCharacterDataAsync(fileName, characterSo, initCharacterSo);
            return;
        }

        // --- Step 3: 맵핑된 데이터 SO에 할당 (메인 스레드) ---
        LogQueueManager.LogBackgroundMessage($"{fileName} 맵핑된 데이터 SO에 할당 중.", "DataManager:LoadDynamicCharacterDataAsync");
        characterSo.characterList = characterList;

        LogQueueManager.LogBackgroundMessage($"{fileName} 동적 데이터 로드 및 적용 성공. 개수: {characterSo.characterList.Count}", "DataManager:LoadDynamicCharacterDataAsync");

        // TODO: 전체 로딩 진행률 계산 및 보고 로직 (LoadAllRuntimeDataFromCSVAsync에서 관리)
        // progress?.Report(currentProgress);
    }

    /// <summary> CharacterDataSO 인스턴스에 저장된 Character 런타임 데이터를 비동기적으로 저장합니다. </summary>
    public async Task SaveDynamicCharacterDataAsync(string fileName, CharacterDataSO characterSo)
    {
        LogQueueManager.LogBackgroundMessage($"{fileName} 동적 데이터 비동기 저장 시작.", "DataManager:SaveDynamicCharacterDataAsync");

        if (!characterSo || characterSo.characterList == null)
        {
            LogQueueManager.LogBackgroundWarning($"{fileName}: 대상 CharacterDataSO 또는 리스트가 null입니다. 저장 스킵.", "DataManager:SaveDynamicCharacterDataAsync");
            return;
        }

        if (string.IsNullOrEmpty(_runtimeSaveFolderPath) || !Directory.Exists(_runtimeSaveFolderPath))
        {
             LogQueueManager.LogBackgroundError($"저장 실패: 유효한 저장 경로가 설정되지 않았습니다: {_runtimeSaveFolderPath}", "DataManager:SaveDynamicCharacterDataAsync");
             return;
        }

        // --- Step 1: 데이터 맵핑 및 파일 저장 (백그라운드 Task) ---
        LogQueueManager.LogBackgroundMessage($"{fileName} 데이터 백그라운드 맵핑 및 파일 저장 중.", "DataManager:SaveDynamicCharacterDataAsync");

        await Task.Run(() =>
        {
            List<CharacterData> dataToSave = characterSo.characterList;
            List<Dictionary<string, string>> saveCsvData = CsvDataMapper.MapCharacterDataListToDictList(dataToSave);

            if (saveCsvData == null)
            {
                 LogQueueManager.LogBackgroundError($"{fileName} 저장 맵핑 실패. 파일 저장 스킵.", "DataManager:SaveDynamicCharacterDataAsync");
                 return;
            }

            string currentFilePath = Path.Combine(_runtimeSaveFolderPath, fileName + ".csv");
            string[] headers = CsvDataMapper.CharacterDataHeaders;

            WriteCSVHelper.SaveDictListToCSV(saveCsvData, currentFilePath, fileName, headers);
        });

        LogQueueManager.LogBackgroundMessage($"{fileName} 동적 데이터 비동기 저장 완료.", "DataManager:SaveDynamicCharacterDataAsync");
    }

    /// <summary> Character 런타임 데이터를 초기 데이터로 리셋하고 저장합니다. </summary>
    public async Task ResetDynamicCharacterDataAsync(string fileName, CharacterDataSO characterSo, CharacterDataSO initCharacterSo)
    {
        LogQueueManager.LogBackgroundMessage($"{fileName} 동적 데이터 리셋 시작.", "DataManager:ResetDynamicCharacterDataAsync");

        if (!characterSo || !initCharacterSo)
        {
            LogQueueManager.LogBackgroundWarning($"{fileName}: 대상/초기 CharacterDataSO가 null입니다. 리셋 스킵.", "DataManager:ResetDynamicCharacterDataAsync");
            return;
        }

        List<CharacterData> initialDataDeepCopy = null;

        // --- Step 1: 초기 데이터 깊은 복사 (백그라운드 Task) ---
        LogQueueManager.LogBackgroundMessage($"{fileName} 초기 데이터 깊은 복사 중.", "DataManager:ResetDynamicCharacterDataAsync");

        initialDataDeepCopy = await Task.Run(() =>
        {
            List<CharacterData> sourceList = initCharacterSo.characterList;
            if (sourceList == null)
            {
                 LogQueueManager.LogBackgroundWarning($"{fileName}: 초기값 SO의 리스트가 null입니다. 빈 리스트로 복사합니다.", "DataManager:ResetDynamicCharacterDataAsync");
                 return new List<CharacterData>();
            }

            List<CharacterData> newList = new List<CharacterData>(sourceList.Count);
            foreach (var item in sourceList)
            {
                if (item != null)
                {
                    newList.Add(new CharacterData(item)); 
                }
                else
                {
                     LogQueueManager.LogBackgroundWarning($"{fileName}: 초기 데이터 리스트에 null 객체가 포함되어 있습니다. 해당 객체는 복사하지 않습니다.", "DataManager:ResetDynamicCharacterDataAsync");
                }
            }
            LogQueueManager.LogBackgroundMessage($"{fileName} 초기 데이터 깊은 복사 Task 완료. 복사된 개수: {newList.Count}", "DataManager:ResetDynamicCharacterDataAsync");
            return newList;
        });


        LogQueueManager.LogBackgroundMessage($"{fileName} 초기 데이터 깊은 복사 완료.", "DataManager:ResetDynamicCharacterDataAsync");


        if (initialDataDeepCopy == null) // 안전 장치 (현재 람다 구현상 null이 될 가능성은 낮음)
        {
            LogQueueManager.LogBackgroundError($"{fileName} 초기 데이터 깊은 복사 실패.", "DataManager:ResetDynamicCharacterDataAsync");

            return;
        }

        // --- Step 2: 깊은 복사된 데이터를 런타임 SO에 할당 (메인 스레드) ---
        LogQueueManager.LogBackgroundMessage($"{fileName} 깊은 복사 데이터 런타임 SO에 할당 중.", "DataManager:ResetDynamicCharacterDataAsync");
        characterSo.characterList = initialDataDeepCopy;

        // --- Step 3: 리셋된 데이터 저장 (비동기 Task 호출) ---
        LogQueueManager.LogBackgroundMessage($"{fileName} 리셋된 데이터 저장 시작.", "DataManager:ResetDynamicCharacterDataAsync");
        await SaveDynamicCharacterDataAsync(fileName, characterSo);

        LogQueueManager.LogBackgroundMessage($"{fileName} 동적 데이터 리셋 및 저장 완료.", "DataManager:ResetDynamicCharacterDataAsync");

        // TODO: 필요시 리셋 완료 관련 추가 로직
    }

    #endregion
    
    // --- Enemy 데이터 메서드 ---

    #region Enemy 데이터 메서드

    /// <summary> EnemyDataSO 인스턴스에 저장된 Enemy 런타임 데이터를 비동기적으로 로드합니다. </summary>
    // 예외 처리는 LoadCSVGeneric/CsvDataMapper 내부 또는 상위 호출자에서 처리됩니다.
    public async Task LoadDynamicEnemyDataAsync(string fileName, EnemyDataSO enemySo, EnemyDataSO initEnemySo)
    {
        LogQueueManager.LogBackgroundMessage($"{fileName} 동적 데이터 비동기 로딩 시작.", "DataManager:LoadDynamicEnemyDataAsync");

        if (!enemySo)
        {
            LogQueueManager.LogBackgroundWarning($"{fileName}: 대상 EnemyDataSO가 null입니다. 로드 스킵.", "DataManager:LoadDynamicEnemyDataAsync");
            return;
        }

        string filePath = Path.Combine(_runtimeSaveFolderPath, fileName + ".csv");

        // --- Step 1: Raw CSV 데이터 로드 (백그라운드 Task) ---
        LogQueueManager.LogBackgroundMessage($"{fileName} Raw CSV 데이터 백그라운드 로딩 중.", "DataManager:LoadDynamicEnemyDataAsync");
        List<Dictionary<string, string>> rawData = await Task.Run(() => LoadCSVGeneric.LoadDataTask(filePath, fileName));
        LogQueueManager.LogBackgroundMessage($"{fileName} Raw CSV 데이터 로드 완료. rawData == null ? {rawData == null}", "DataManager:LoadDynamicEnemyDataAsync");


        if (rawData == null || rawData.Count == 0)
        {
            LogQueueManager.LogBackgroundWarning($"{fileName} 파일 로드 실패 또는 비어 있음. 초기 데이터로 리셋합니다.", "DataManager:LoadDynamicEnemyDataAsync");
            // Reset 함수 호출 (async Task)
            await ResetDynamicEnemyDataAsync(fileName, enemySo, initEnemySo);
            return;
        }

        // --- Step 2: Raw 데이터 맵핑 (백그라운드 Task) ---
        LogQueueManager.LogBackgroundMessage($"{fileName} Raw 데이터 백그라운드 맵핑 중.", "DataManager:LoadDynamicEnemyDataAsync");
        List<EnemyData> enemyList = await Task.Run(() =>
        {
            return CsvDataMapper.MapDictListToEnemyDataList(rawData);
        });
        LogQueueManager.LogBackgroundMessage($"{fileName} 데이터 맵핑 완료. enemyList == null ? {enemyList == null}", "DataManager:LoadDynamicEnemyDataAsync");


        if (enemyList == null) 
        {
            LogQueueManager.LogBackgroundError($"{fileName} 데이터 맵핑 실패 또는 null 반환. 데이터 적용 안 함.", "DataManager:LoadDynamicEnemyDataAsync");
            await ResetDynamicEnemyDataAsync(fileName, enemySo, initEnemySo);
            return;
        }

        // --- Step 3: 맵핑된 데이터 SO에 할당 (메인 스레드) ---
        LogQueueManager.LogBackgroundMessage($"{fileName} 맵핑된 데이터 SO에 할당 중.", "DataManager:LoadDynamicEnemyDataAsync");
        enemySo.enemyList = enemyList; // 맵핑된 리스트를 EnemyDataSO 필드에 할당 (필드명 확인 필요)

        LogQueueManager.LogBackgroundMessage($"{fileName} 동적 데이터 로드 및 적용 성공. 개수: {enemySo.enemyList.Count}", "DataManager:LoadDynamicEnemyDataAsync");

        // TODO: 전체 로딩 진행률 계산 및 보고 로직 (LoadAllRuntimeDataFromCSVAsync에서 관리)
        // progress?.Report(currentProgress);
    }

    /// <summary> EnemyDataSO 인스턴스에 저장된 Enemy 런타임 데이터를 비동기적으로 저장합니다. </summary>
    public async Task SaveDynamicEnemyDataAsync(string fileName, EnemyDataSO enemySo)
    {
        LogQueueManager.LogBackgroundMessage($"{fileName} 동적 데이터 비동기 저장 시작.", "DataManager:SaveDynamicEnemyDataAsync");

        if (!enemySo || enemySo.enemyList == null) // SO 또는 리스트가 null이면 저장할 데이터 없음
        {
            LogQueueManager.LogBackgroundWarning($"{fileName}: 대상 EnemyDataSO 또는 리스트가 null입니다. 저장 스킵.", "DataManager:SaveDynamicEnemyDataAsync");
            return;
        }

        if (string.IsNullOrEmpty(_runtimeSaveFolderPath) || !Directory.Exists(_runtimeSaveFolderPath))
        {
            LogQueueManager.LogBackgroundError($"저장 실패: 유효한 저장 경로가 설정되지 않았습니다: {_runtimeSaveFolderPath}", "DataManager:SaveDynamicEnemyDataAsync");
            return;
        }

        // --- Step 1: 데이터 맵핑 및 파일 저장 (백그라운드 Task) ---
        LogQueueManager.LogBackgroundMessage($"{fileName} 데이터 백그라운드 맵핑 및 파일 저장 중.", "DataManager:SaveDynamicEnemyDataAsync");

        await Task.Run(() =>
        {
            List<EnemyData> dataToSave = enemySo.enemyList;
            List<Dictionary<string, string>> saveCsvData = CsvDataMapper.MapEnemyDataListToDictList(dataToSave);

            if (saveCsvData == null)
            {
                LogQueueManager.LogBackgroundError($"{fileName} 저장 맵핑 실패. 파일 저장 스킵.", "DataManager:SaveDynamicEnemyDataAsync");
                return;
            }

            string currentFilePath = Path.Combine(_runtimeSaveFolderPath, fileName + ".csv");
            string[] headers = CsvDataMapper.EnemyDataHeaders;

            WriteCSVHelper.SaveDictListToCSV(saveCsvData, currentFilePath, fileName, headers);
        });

        LogQueueManager.LogBackgroundMessage($"{fileName} 동적 데이터 비동기 저장 완료.", "DataManager:SaveDynamicEnemyDataAsync");
    }

    /// <summary> Enemy 런타임 데이터를 초기 데이터로 리셋하고 저장합니다. </summary>
    public async Task ResetDynamicEnemyDataAsync(string fileName, EnemyDataSO enemySo, EnemyDataSO initEnemySo)
    {
        LogQueueManager.LogBackgroundMessage($"{fileName} 동적 데이터 리셋 시작.", "DataManager:ResetDynamicEnemyDataAsync");

        if (!enemySo || !initEnemySo)
        {
            LogQueueManager.LogBackgroundWarning($"{fileName}: 대상/초기 EnemyDataSO가 null입니다. 리셋 스킵.", "DataManager:ResetDynamicEnemyDataAsync");
            return;
        }

        List<EnemyData> initialDataDeepCopy = null;

        // --- Step 1: 초기 데이터 깊은 복사 (백그라운드 Task) ---
        LogQueueManager.LogBackgroundMessage($"{fileName} 초기 데이터 깊은 복사 중.", "DataManager:ResetDynamicEnemyDataAsync");

        initialDataDeepCopy = await Task.Run(() =>
        {
            List<EnemyData> sourceList = initEnemySo.enemyList;
            if (sourceList == null)
            {
                 LogQueueManager.LogBackgroundWarning($"{fileName}: 초기값 SO의 리스트가 null입니다. 빈 리스트로 복사합니다.", "DataManager:ResetDynamicEnemyDataAsync");
                 return new List<EnemyData>();
            }

            List<EnemyData> newList = new List<EnemyData>(sourceList.Count);
            foreach (var item in sourceList)
            {
                if (item != null)
                {
                    newList.Add(new EnemyData(item)); 
                }
                else
                {
                     LogQueueManager.LogBackgroundWarning($"{fileName}: 초기 데이터 리스트에 null 객체가 포함되어 있습니다. 해당 객체는 복사하지 않습니다.", "DataManager:ResetDynamicEnemyDataAsync");
                }
            }
            LogQueueManager.LogBackgroundMessage($"{fileName} 초기 데이터 깊은 복사 Task 완료. 복사된 개수: {newList.Count}", "DataManager:ResetDynamicEnemyDataAsync");
            return newList;
        });


        LogQueueManager.LogBackgroundMessage($"{fileName} 초기 데이터 깊은 복사 완료.", "DataManager:ResetDynamicEnemyDataAsync");


        if (initialDataDeepCopy == null) // 안전 장치 (현재 람다 구현상 null이 될 가능성은 낮음)
        {
            LogQueueManager.LogBackgroundError($"{fileName} 초기 데이터 깊은 복사 실패.", "DataManager:ResetDynamicEnemyDataAsync");

            return;
        }

        // --- Step 2: 깊은 복사된 데이터를 런타임 SO에 할당 (메인 스레드) ---
        LogQueueManager.LogBackgroundMessage($"{fileName} 깊은 복사 데이터 런타임 SO에 할당 중.", "DataManager:ResetDynamicEnemyDataAsync");
        enemySo.enemyList = initialDataDeepCopy;

        // --- Step 3: 리셋된 데이터 저장 (비동기 Task 호출) ---
        LogQueueManager.LogBackgroundMessage($"{fileName} 리셋된 데이터 저장 시작.", "DataManager:ResetDynamicEnemyDataAsync");
        await SaveDynamicEnemyDataAsync(fileName, enemySo);

        LogQueueManager.LogBackgroundMessage($"{fileName} 동적 데이터 리셋 및 저장 완료.", "DataManager:ResetDynamicEnemyDataAsync");

        // TODO: 필요시 리셋 완료 관련 추가 로직
    }

    #endregion

    // --- Boss 데이터 메서드 ---

    #region Boss 데이터 메서드

    /// <summary> BossDataSO 인스턴스에 저장된 Boss 런타임 데이터를 비동기적으로 로드합니다. </summary>
    // 예외 처리는 LoadCSVGeneric/CsvDataMapper 내부 또는 상위 호출자에서 처리됩니다.
    public async Task LoadDynamicBossDataAsync(string fileName, BossDataSO bossSo, BossDataSO initBossSo)
    {
        LogQueueManager.LogBackgroundMessage($"{fileName} 동적 데이터 비동기 로딩 시작.", "DataManager:LoadDynamicBossDataAsync");

        if (!bossSo)
        {
            LogQueueManager.LogBackgroundWarning($"{fileName}: 대상 BossDataSO가 null입니다. 로드 스킵.", "DataManager:LoadDynamicBossDataAsync");
            return;
        }

        string filePath = Path.Combine(_runtimeSaveFolderPath, fileName + ".csv");

        // --- Step 1: Raw CSV 데이터 로드 (백그라운드 Task) ---
        LogQueueManager.LogBackgroundMessage($"{fileName} Raw CSV 데이터 백그라운드 로딩 중.", "DataManager:LoadDynamicBossDataAsync");
        List<Dictionary<string, string>> rawData = await Task.Run(() => LoadCSVGeneric.LoadDataTask(filePath, fileName));
        LogQueueManager.LogBackgroundMessage($"{fileName} Raw CSV 데이터 로드 완료. rawData == null ? {rawData == null}", "DataManager:LoadDynamicBossDataAsync");


        if (rawData == null || rawData.Count == 0)
        {
            LogQueueManager.LogBackgroundWarning($"{fileName} 파일 로드 실패 또는 비어 있음. 초기 데이터로 리셋합니다.", "DataManager:LoadDynamicBossDataAsync");
            // Reset 함수 호출 (async Task)
            await ResetDynamicBossDataAsync(fileName, bossSo, initBossSo);
            return;
        }

        // --- Step 2: Raw 데이터 맵핑 (백그라운드 Task) ---
        LogQueueManager.LogBackgroundMessage($"{fileName} Raw 데이터 백그라운드 맵핑 중.", "DataManager:LoadDynamicBossDataAsync");
        List<BossData> bossList = await Task.Run(() =>
        {
            return CsvDataMapper.MapDictListToBossDataList(rawData);
        });
        LogQueueManager.LogBackgroundMessage($"{fileName} 데이터 맵핑 완료. bossList == null ? {bossList == null}", "DataManager:LoadDynamicBossDataAsync");


        if (bossList == null) 
        {
            LogQueueManager.LogBackgroundError($"{fileName} 데이터 맵핑 실패 또는 null 반환. 데이터 적용 안 함.", "DataManager:LoadDynamicBossDataAsync");
            // 맵핑 실패 시 초기 데이터로 리셋 (async Task)
            await ResetDynamicBossDataAsync(fileName, bossSo, initBossSo);
            return;
        }

        // --- Step 3: 맵핑된 데이터 SO에 할당 (메인 스레드) ---
        LogQueueManager.LogBackgroundMessage($"{fileName} 맵핑된 데이터 SO에 할당 중.", "DataManager:LoadDynamicBossDataAsync");
        bossSo.bossList = bossList;

        LogQueueManager.LogBackgroundMessage($"{fileName} 동적 데이터 로드 및 적용 성공. 개수: {bossSo.bossList.Count}", "DataManager:LoadDynamicBossDataAsync");

        // TODO: 전체 로딩 진행률 계산 및 보고 로직 (LoadAllRuntimeDataFromCSVAsync에서 관리)
        // progress?.Report(currentProgress);
    }

    /// <summary> BossDataSO 인스턴스에 저장된 Boss 런타임 데이터를 비동기적으로 저장합니다. </summary>
    public async Task SaveDynamicBossDataAsync(string fileName, BossDataSO bossSo)
    {
        LogQueueManager.LogBackgroundMessage($"{fileName} 동적 데이터 비동기 저장 시작.", "DataManager:SaveDynamicBossDataAsync");

        if (!bossSo || bossSo.bossList == null) // SO 또는 리스트가 null이면 저장할 데이터 없음
        {
            LogQueueManager.LogBackgroundWarning($"{fileName}: 대상 BossDataSO 또는 리스트가 null입니다. 저장 스킵.", "DataManager:SaveDynamicDataAsync");
            return;
        }

        if (string.IsNullOrEmpty(_runtimeSaveFolderPath) || !Directory.Exists(_runtimeSaveFolderPath))
        {
            LogQueueManager.LogBackgroundError($"저장 실패: 유효한 저장 경로가 설정되지 않았습니다: {_runtimeSaveFolderPath}", "DataManager:SaveDynamicDataAsync");
            return;
        }

        // --- Step 1: 데이터 맵핑 및 파일 저장 (백그라운드 Task) ---
        LogQueueManager.LogBackgroundMessage($"{fileName} 데이터 백그라운드 맵핑 및 파일 저장 중.", "DataManager:SaveDynamicDataAsync");

        await Task.Run(() =>
        {
            List<BossData> dataToSave = bossSo.bossList;
            List<Dictionary<string, string>> saveCsvData = CsvDataMapper.MapBossDataListToDictList(dataToSave);

            if (saveCsvData == null)
            {
                LogQueueManager.LogBackgroundError($"{fileName} 저장 맵핑 실패. 파일 저장 스킵.", "DataManager:SaveDynamicDataAsync");
                return;
            }

            string currentFilePath = Path.Combine(_runtimeSaveFolderPath, fileName + ".csv");
            string[] headers = CsvDataMapper.BossDataHeaders;

            WriteCSVHelper.SaveDictListToCSV(saveCsvData, currentFilePath, fileName, headers);
        });

        LogQueueManager.LogBackgroundMessage($"{fileName} 동적 데이터 비동기 저장 완료.", "DataManager:SaveDynamicDataAsync");
    }

    /// <summary> Boss 런타임 데이터를 초기 데이터로 리셋하고 저장합니다. </summary>
    public async Task ResetDynamicBossDataAsync(string fileName, BossDataSO bossSo, BossDataSO initBossSo)
    {
        LogQueueManager.LogBackgroundMessage($"{fileName} 동적 데이터 리셋 시작.", "DataManager:ResetDynamicBossDataAsync");

        if (!bossSo || !initBossSo)
        {
            LogQueueManager.LogBackgroundWarning($"{fileName}: 대상/초기 BossDataSO가 null입니다. 리셋 스킵.", "DataManager:ResetDynamicBossDataAsync");
            return;
        }

        List<BossData> initialDataDeepCopy = null;

        // --- Step 1: 초기 데이터 깊은 복사 (백그라운드 Task) ---
        LogQueueManager.LogBackgroundMessage($"{fileName} 초기 데이터 깊은 복사 중.", "DataManager:ResetDynamicBossDataAsync");

        initialDataDeepCopy = await Task.Run(() =>
        {
            List<BossData> sourceList = initBossSo.bossList;
            if (sourceList == null)
            {
                 LogQueueManager.LogBackgroundWarning($"{fileName}: 초기값 SO의 리스트가 null입니다. 빈 리스트로 복사합니다.", "DataManager:ResetDynamicBossDataAsync");
                 return new List<BossData>();
            }

            List<BossData> newList = new List<BossData>(sourceList.Count);
            foreach (var item in sourceList)
            {
                if (item != null)
                {
                    newList.Add(new BossData(item)); 
                }
                else
                {
                     LogQueueManager.LogBackgroundWarning($"{fileName}: 초기 데이터 리스트에 null 객체가 포함되어 있습니다. 해당 객체는 복사하지 않습니다.", "DataManager:ResetDynamicBossDataAsync");
                }
            }
            LogQueueManager.LogBackgroundMessage($"{fileName} 초기 데이터 깊은 복사 Task 완료. 복사된 개수: {newList.Count}", "DataManager:ResetDynamicBossDataAsync");
            return newList;
        });


        LogQueueManager.LogBackgroundMessage($"{fileName} 초기 데이터 깊은 복사 완료.", "DataManager:ResetDynamicBossDataAsync");


        if (initialDataDeepCopy == null) // 안전 장치 (현재 람다 구현상 null이 될 가능성은 낮음)
        {
            LogQueueManager.LogBackgroundError($"{fileName} 초기 데이터 깊은 복사 실패.", "DataManager:ResetDynamicBossDataAsync");

            return;
        }

        // --- Step 2: 깊은 복사된 데이터를 런타임 SO에 할당 (메인 스레드) ---
        LogQueueManager.LogBackgroundMessage($"{fileName} 깊은 복사 데이터 런타임 SO에 할당 중.", "DataManager:ResetDynamicBossDataAsync");
        bossSo.bossList = initialDataDeepCopy;

        // --- Step 3: 리셋된 데이터 저장 (비동기 Task 호출) ---
        LogQueueManager.LogBackgroundMessage($"{fileName} 리셋된 데이터 저장 시작.", "DataManager:ResetDynamicBossDataAsync");
        await SaveDynamicBossDataAsync(fileName, bossSo);

        LogQueueManager.LogBackgroundMessage($"{fileName} 동적 데이터 리셋 및 저장 완료.", "DataManager:ResetDynamicBossDataAsync");

        // TODO: 필요시 리셋 완료 관련 추가 로직
    }

    #endregion

    // --- Synergy 데이터 메서드 ---

    #region Synergy 데이터 메서드

    /// <summary> SynergyDataSO 인스턴스에 저장된 Synergy 런타임 데이터를 비동기적으로 로드합니다. </summary>
    // 예외 처리는 LoadCSVGeneric/CsvDataMapper 내부 또는 상위 호출자에서 처리됩니다.
    public async Task LoadDynamicSynergyDataAsync(string fileName, SynergyDataSO synergySo, SynergyDataSO initSynergySo)
    {
        LogQueueManager.LogBackgroundMessage($"{fileName} 동적 데이터 비동기 로딩 시작.", "DataManager:LoadDynamicSynergyDataAsync");

        if (!synergySo)
        {
            LogQueueManager.LogBackgroundWarning($"{fileName}: 대상 SynergyDataSO가 null입니다. 로드 스킵.", "DataManager:LoadDynamicSynergyDataAsync");
            return;
        }

        string filePath = Path.Combine(_runtimeSaveFolderPath, fileName + ".csv");

        // --- Step 1: Raw CSV 데이터 로드 (백그라운드 Task) ---
        LogQueueManager.LogBackgroundMessage($"{fileName} Raw CSV 데이터 백그라운드 로딩 중.", "DataManager:LoadDynamicSynergyDataAsync");
        List<Dictionary<string, string>> rawData = await Task.Run(() => LoadCSVGeneric.LoadDataTask(filePath, fileName));
        LogQueueManager.LogBackgroundMessage($"{fileName} Raw CSV 데이터 로드 완료. rawData == null ? {rawData == null}", "DataManager:LoadDynamicSynergyDataAsync");


        if (rawData == null || rawData.Count == 0)
        {
            LogQueueManager.LogBackgroundWarning($"{fileName} 파일 로드 실패 또는 비어 있음. 초기 데이터로 리셋합니다.", "DataManager:LoadDynamicSynergyDataAsync");
            // Reset 함수 호출 (async Task)
            await ResetDynamicSynergyDataAsync(fileName, synergySo, initSynergySo);
            return;
        }

        // --- Step 2: Raw 데이터 맵핑 (백그라운드 Task) ---
        LogQueueManager.LogBackgroundMessage($"{fileName} Raw 데이터 백그라운드 맵핑 중.", "DataManager:LoadDynamicSynergyDataAsync");
        List<SynergyData> synergyList = await Task.Run(() =>
        {
            return CsvDataMapper.MapDictListToSynergyDataList(rawData);
        });
        LogQueueManager.LogBackgroundMessage($"{fileName} 데이터 맵핑 완료. synergyList == null ? {synergyList == null}", "DataManager:LoadDynamicSynergyDataAsync");


        if (synergyList == null) 
        {
            LogQueueManager.LogBackgroundError($"{fileName} 데이터 맵핑 실패 또는 null 반환. 데이터 적용 안 함.", "DataManager:LoadDynamicSynergyDataAsync");
            // 맵핑 실패 시 초기 데이터로 리셋 (async Task)
            await ResetDynamicSynergyDataAsync(fileName, synergySo, initSynergySo);
            return;
        }

        // --- Step 3: 맵핑된 데이터 SO에 할당 (메인 스레드) ---
        LogQueueManager.LogBackgroundMessage($"{fileName} 맵핑된 데이터 SO에 할당 중.", "DataManager:LoadDynamicSynergyDataAsync");
        synergySo.synergyList = synergyList;

        LogQueueManager.LogBackgroundMessage($"{fileName} 동적 데이터 로드 및 적용 성공. 개수: {synergySo.synergyList.Count}", "DataManager:LoadDynamicSynergyDataAsync");

        // TODO: 전체 로딩 진행률 계산 및 보고 로직 (LoadAllRuntimeDataFromCSVAsync에서 관리)
        // progress?.Report(currentProgress);
    }

    /// <summary> SynergyDataSO 인스턴스에 저장된 Synergy 런타임 데이터를 비동기적으로 저장합니다. </summary>
    public async Task SaveDynamicSynergyDataAsync(string fileName, SynergyDataSO synergySo)
    {
        LogQueueManager.LogBackgroundMessage($"{fileName} 동적 데이터 비동기 저장 시작.", "DataManager:SaveDynamicSynergyDataAsync");

        if (!synergySo || synergySo.synergyList == null) // SO 또는 리스트가 null이면 저장할 데이터 없음
        {
            LogQueueManager.LogBackgroundWarning($"{fileName}: 대상 SynergyDataSO 또는 리스트가 null입니다. 저장 스킵.", "DataManager:SaveDynamicDataAsync");
            return;
        }

        if (string.IsNullOrEmpty(_runtimeSaveFolderPath) || !Directory.Exists(_runtimeSaveFolderPath))
        {
            LogQueueManager.LogBackgroundError($"저장 실패: 유효한 저장 경로가 설정되지 않았습니다: {_runtimeSaveFolderPath}", "DataManager:SaveDynamicDataAsync");
            return;
        }

        // --- Step 1: 데이터 맵핑 및 파일 저장 (백그라운드 Task) ---
        LogQueueManager.LogBackgroundMessage($"{fileName} 데이터 백그라운드 맵핑 및 파일 저장 중.", "DataManager:SaveDynamicDataAsync");

        await Task.Run(() =>
        {
            List<SynergyData> dataToSave = synergySo.synergyList;
            List<Dictionary<string, string>> saveCsvData = CsvDataMapper.MapSynergyDataListToDictList(dataToSave);

            if (saveCsvData == null)
            {
                LogQueueManager.LogBackgroundError($"{fileName} 저장 맵핑 실패. 파일 저장 스킵.", "DataManager:SaveDynamicDataAsync");
                return;
            }

            string currentFilePath = Path.Combine(_runtimeSaveFolderPath, fileName + ".csv");
            string[] headers = CsvDataMapper.SynergyDataHeaders;

            WriteCSVHelper.SaveDictListToCSV(saveCsvData, currentFilePath, fileName, headers);
        });

        LogQueueManager.LogBackgroundMessage($"{fileName} 동적 데이터 비동기 저장 완료.", "DataManager:SaveDynamicDataAsync");
    }

    /// <summary> Synergy 런타임 데이터를 초기 데이터로 리셋하고 저장합니다. </summary>
    public async Task ResetDynamicSynergyDataAsync(string fileName, SynergyDataSO synergySo, SynergyDataSO initSynergySo)
    {
        LogQueueManager.LogBackgroundMessage($"{fileName} 동적 데이터 리셋 시작.", "DataManager:ResetDynamicSynergyDataAsync");

        if (!synergySo || !initSynergySo)
        {
            LogQueueManager.LogBackgroundWarning($"{fileName}: 대상/초기 SynergyDataSO가 null입니다. 리셋 스킵.", "DataManager:ResetDynamicSynergyDataAsync");
            return;
        }

        List<SynergyData> initialDataDeepCopy = null;

        // --- Step 1: 초기 데이터 깊은 복사 (백그라운드 Task) ---
        LogQueueManager.LogBackgroundMessage($"{fileName} 초기 데이터 깊은 복사 중.", "DataManager:ResetDynamicSynergyDataAsync");

        initialDataDeepCopy = await Task.Run(() =>
        {
            List<SynergyData> sourceList = initSynergySo.synergyList;
            if (sourceList == null)
            {
                 LogQueueManager.LogBackgroundWarning($"{fileName}: 초기값 SO의 리스트가 null입니다. 빈 리스트로 복사합니다.", "DataManager:ResetDynamicSynergyDataAsync");
                 return new List<SynergyData>();
            }

            List<SynergyData> newList = new List<SynergyData>(sourceList.Count);
            foreach (var item in sourceList)
            {
                if (item != null)
                {
                    newList.Add(new SynergyData(item)); 
                }
                else
                {
                     LogQueueManager.LogBackgroundWarning($"{fileName}: 초기 데이터 리스트에 null 객체가 포함되어 있습니다. 해당 객체는 복사하지 않습니다.", "DataManager:ResetDynamicSynergyDataAsync");
                }
            }
            LogQueueManager.LogBackgroundMessage($"{fileName} 초기 데이터 깊은 복사 Task 완료. 복사된 개수: {newList.Count}", "DataManager:ResetDynamicSynergyDataAsync");
            return newList;
        });


        LogQueueManager.LogBackgroundMessage($"{fileName} 초기 데이터 깊은 복사 완료.", "DataManager:ResetDynamicSynergyDataAsync");


        if (initialDataDeepCopy == null) // 안전 장치 (현재 람다 구현상 null이 될 가능성은 낮음)
        {
            LogQueueManager.LogBackgroundError($"{fileName} 초기 데이터 깊은 복사 실패.", "DataManager:ResetDynamicSynergyDataAsync");

            return;
        }

        // --- Step 2: 깊은 복사된 데이터를 런타임 SO에 할당 (메인 스레드) ---
        LogQueueManager.LogBackgroundMessage($"{fileName} 깊은 복사 데이터 런타임 SO에 할당 중.", "DataManager:ResetDynamicSynergyDataAsync");
        synergySo.synergyList = initialDataDeepCopy;

        // --- Step 3: 리셋된 데이터 저장 (비동기 Task 호출) ---
        LogQueueManager.LogBackgroundMessage($"{fileName} 리셋된 데이터 저장 시작.", "DataManager:ResetDynamicSynergyDataAsync");
        await SaveDynamicSynergyDataAsync(fileName, synergySo);

        LogQueueManager.LogBackgroundMessage($"{fileName} 동적 데이터 리셋 및 저장 완료.", "DataManager:ResetDynamicSynergyDataAsync");

        // TODO: 필요시 리셋 완료 관련 추가 로직
    }

    #endregion

    #endregion

    #endregion

    // ==== 2. 정적 데이터 로드 로직 (에디터 할당 CSV -> SO) ==== //
    #region 정적 데이터 로드 로직
    
    /// <summary>
    /// 모든 정적 데이터를 비동기적으로 로드하고 SO 객체에 적용하는 통합 메서드입니다.
    /// 로딩 매니저에서 이 메서드를 호출합니다.
    /// 전체 로딩 작업의 일부로 진행률 보고 로직을 추가할 수 있습니다.
    /// </summary>
    /// <param name="progress">로딩 진행률을 보고할 IProgress 객체 (0.0f ~ 1.0f).</param>
    /// <returns>정적 데이터 로드 및 적용 작업의 완료를 나타내는 Task.</returns>
    public async Task LoadAndApplyAllStaticDataAsync(IProgress<float> progress = null)
    {
        LogQueueManager.LogBackgroundMessage("모든 정적 데이터 로드 및 적용 시작 (통합 비동기)...", "DataManager:LoadAndApplyAllStaticDataAsync");

        // 정적 데이터 로드는 크게 두 단계: Raw CSV 읽기 & 파싱 -> Raw 데이터 SO에 매핑/적용
        // 각 단계의 진행률을 합산하여 전체 진행률을 계산합니다.
        // 예: Raw 데이터 로드 (0% ~ 50%), SO 적용 (50% ~ 100%)

        float rawLoadProgressWeight = 0.5f; // Raw 데이터 로드 비중 (0.0 ~ 0.5)
        float applyProgressWeight = 0.5f; // SO 적용 비중 (0.5 ~ 1.0)

        // --- Step 1: Raw CSV 데이터를 비동기적으로 읽어옵니다. (TextAsset 읽기 및 파싱) ---
        // LoadAllCsvRawAsync 메서드 내에서 파일별 로드 진행률(0~1)을 보고하면,
        // 아래 rawLoadProgress 어댑터가 전체 정적 로딩 비중(0~0.5)으로 변환하여 최종 progress에 보고합니다.
        LogQueueManager.LogBackgroundMessage("Raw CSV 데이터 비동기 로딩 시작.", "DataManager:LoadAndApplyAllStaticDataAsync");
        var rawLoadProgress = new Progress<float>(p =>
        {
            // p는 LoadAllCsvRawAsync에서 넘어온 파일 로드 진행률 (0~1)
            // 전체 정적 로딩에서의 진행률로 변환하여 보고
            progress?.Report(p * rawLoadProgressWeight);
        });

        Dictionary<string, List<Dictionary<string, string>>> rawData = null;
        rawData = await LoadAllCsvRawAsync(rawLoadProgress);

        // 로드 실패 시 처리 (예: null 반환 시 또는 위에서 예외 발생 시)
        if (rawData == null)
        {
            LogQueueManager.LogBackgroundError("Raw 정적 데이터 로드 실패. SO 적용 건너킵니다.", "DataManager:LoadAndApplyAllStaticDataAsync");
            // TODO: LoadingManager에게 오류 알림
            progress?.Report(1.0f); // 실패했더라도 로딩 바 100%로 채우거나 오류 상태 표시
            return; // 작업 중단
        }
        LogQueueManager.LogBackgroundMessage("Raw 정적 데이터 로드 완료.", "DataManager:LoadAndApplyAllStaticDataAsync");


        // --- Step 2: 로드된 Raw 데이터를 비동기적으로 SO에 적용합니다. (매핑 및 SO 할당) ---
        // ApplyAllStaticDataToSOAsync 메서드 내에서 데이터 타입별 적용 진행률(0~1)을 보고하면,
        // 아래 applyProgress 어댑터가 전체 정적 로딩 비중(0.5~1)으로 변환하여 최종 progress에 보고합니다.
         LogQueueManager.LogBackgroundMessage("로드된 Raw 데이터 SO 적용 시작.", "DataManager:LoadAndApplyAllStaticDataAsync");
        var applyProgress = new Progress<float>(p =>
        {
            // p는 ApplyAllStaticDataToSOAsync에서 넘어온 SO 적용 진행률 (0~1)
            // 전체 정적 로딩에서의 진행률로 변환하여 보고 (rawLoadProgressWeight만큼 오프셋 적용)
            progress?.Report(rawLoadProgressWeight + p * applyProgressWeight);
        });

        bool applySuccess = false;
        try
        {
            await ApplyAllStaticDataToSOAsync(rawData, applyProgress); // SO 적용 메서드 호출
            applySuccess = true;
        }
        catch (Exception ex)
        {
            LogQueueManager.LogBackgroundError($"로드된 Raw 데이터 SO 적용 중 처리되지 않은 예외 발생: {ex.Message}\nStackTrace: {ex.StackTrace}", "DataManager:LoadAndApplyAllStaticDataAsync");
            // TODO: SO 적용 중 예외 발생 시 전체 로딩 실패 처리 로직
        }


        if (applySuccess)
        {
            LogQueueManager.LogBackgroundMessage("모든 정적 데이터 로드 및 적용 완료 (통합 비동기).", "DataManager:LoadAndApplyAllStaticDataAsync");
            // TODO: 로딩 완료 후 추가 로직 (성공 시 실행될 부분)
        }
        else
        {
             LogQueueManager.LogBackgroundError("정적 데이터 SO 적용 실패.", "DataManager:LoadAndApplyAllStaticDataAsync");
             // TODO: 로딩 완료 후 추가 로직 (실패 시 실행될 부분)
        }


        progress?.Report(1.0f); // 최종 완료 보고 (성공/실패 관계없이)

        // TODO: 로딩 완료 후 추가 로직 (성공/실패 관계없이 실행될 부분)
        // 예: 로딩 완료 콜백 호출, 초기 로딩 스크린 숨기기 등
    }
    
    /// <summary>
    /// 할당된 모든 TextAsset CSV 파일을 비동기적으로 읽어 Raw 데이터(List<Dictionary<string, string>>)를 반환합니다.
    /// TextAsset 읽기 및 CsvHelper 파싱 작업을 백그라운드 스레드에서 수행합니다.
    /// </summary>
    /// <param name="progress">파일 로딩 진행률을 보고할 IProgress 객체 (0~1).</param>
    /// <returns>로드된 Raw 데이터 딕셔너리 또는 오류 발생 시 null.</returns>
    private async Task<Dictionary<string, List<Dictionary<string, string>>>> LoadAllCsvRawAsync(IProgress<float> progress = null)
    {
        var loadedRawData = new Dictionary<string, List<Dictionary<string, string>>>();
        LogQueueManager.LogBackgroundMessage("[DataManager] CSV 파일 로딩 시작 (비동기)...", "DataManager:LoadAllCsvRawAsync");

        if (staticCsvFiles == null || staticCsvFiles.Length == 0)
        {
             LogQueueManager.LogBackgroundWarning("[DataManager] staticCsvFiles 배열이 비어 있습니다. 로드할 정적 CSV 파일이 없습니다.", "DataManager:LoadAllCsvRawAsync");
             progress?.Report(1.0f);
             return loadedRawData;
        }

        int totalFiles = staticCsvFiles.Length;
        int completedFiles = 0;

        foreach (var csvFile in staticCsvFiles)
        {
            // TODO: 취소 요청 처리 (CancellationToken)

            if (csvFile != null)
            {
                string fileName = Path.GetFileNameWithoutExtension(csvFile.name);
                LogQueueManager.LogBackgroundMessage($"[DataManager] '{csvFile.name}' 파일 로딩 중 (비동기)...", "DataManager:LoadAllCsvRawAsync");

                string csvText = null;
                try
                {
                    csvText = csvFile.text;
                }
                catch (Exception ex)
                {
                     // TextAsset 읽기 중 발생한 예외 (파일 손상 등)
                     LogQueueManager.LogBackgroundError($"[DataManager] '{csvFile.name}' 파일 TextAsset 읽기 중 예외 발생: {ex.Message}", "DataManager:LoadAllCsvRawAsync");
                     // 이 파일 로드는 실패한 것으로 간주하고 건너뜁니다.
                     completedFiles++;
                     progress?.Report((float)completedFiles / totalFiles);
                     continue;
                }


                if (csvText != null)
                {
                     List<Dictionary<string, string>> loadedData = null;
                     try
                     {
                        // --- 이 부분이 백그라운드 스레드에서 실행 ---
                        // 순수 텍스트 데이터(string)를 LoadCSVGeneric에 전달하여 파싱 작업을 백그라운드로 옮김
                        loadedData = await Task.Run(() =>
                        {
                             return LoadCSVGeneric.LoadDataTask(csvText);
                        });
                        // --------------------------------------

                        if (loadedData != null)
                        {
                            loadedRawData[fileName] = loadedData;
                            LogQueueManager.LogBackgroundMessage($"'{csvFile.name}' 파일 로딩 완료 (비동기). {loadedData.Count} 행 읽음.", "DataManager:LoadAllCsvRawAsync"); 
                        }
                        else
                        {

                            LogQueueManager.LogBackgroundError($"'{csvFile.name}' 파일 파싱 실패 (비동기). LoadCSVGeneric의 로그 확인 필요.", "DataManager:LoadAllCsvRawAsync"); 
                            // TODO: 오류 발생 시 전체 로드 중단 또는 경고 누적 처리
                        }
                     }
                     catch (Exception ex)
                     {
                         LogQueueManager.LogBackgroundError($"'{csvFile.name}' 파일 파싱 중 예외 발생: {ex.Message}\nStackTrace: {ex.StackTrace}", "DataManager:LoadAllCsvRawAsync"); 
                         // TODO: 오류 처리
                     }
                }
                else
                {
                    LogQueueManager.LogBackgroundWarning($"'{csvFile.name}' 파일에서 텍스트를 읽어오지 못했습니다.", "DataManager:LoadAllCsvRawAsync"); 
                }
            }
            else
            {
                LogQueueManager.LogBackgroundWarning("할당되지 않은 CSV 파일 슬롯이 있습니다.", "DataManager:LoadAllCsvRawAsync"); 
            }

            completedFiles++;
            // 파일 로드 진행률 보고 (0~1 범위)
            progress?.Report((float)completedFiles / totalFiles);
        }

        LogQueueManager.LogBackgroundMessage("[DataManager] 모든 CSV 파일 로딩 완료 (비동기).", "DataManager:LoadAllCsvRawAsync"); 
        return loadedRawData; // 로드된 Raw 데이터 딕셔너리 반환
    }


    /// <summary>
    /// 로드된 원본 CSV 데이터를 ScriptableObject 컨테이너에 비동기적으로 적용합니다.
    /// 각 데이터 타입별 매핑(CsvDataMapper) 및 SO 할당 작업을 수행합니다.
    /// </summary>
    /// <param name="loadedRawData">LoadAllCsvRawAsync에서 반환된 Raw 데이터 딕셔너리.</param>
    /// <param name="progress">SO 적용 진행률을 보고할 IProgress 객체 (0~1).</param>
    /// <returns>SO 적용 작업의 완료를 나타내는 Task.</returns>
    private async Task ApplyAllStaticDataToSOAsync(Dictionary<string, List<Dictionary<string, string>>> loadedRawData, IProgress<float> progress = null)
    {
        if (soContainer == null)
        {
            Debug.LogError("[DataManager] 적용 실패: SOContainer ScriptableObject가 할당되지 않았습니다. 데이터 적용 불가.");
            progress?.Report(1.0f); // 오류 발생 시에도 완료 보고
            // TODO: 비동기 작업 실패 처리 (LoadingManager에게 알림 등)
            return;
        }

        if (loadedRawData == null || loadedRawData.Count == 0)
        {
             Debug.LogWarning("[DataManager] 적용 스킵: 로드된 원본 데이터가 비어 있거나 로드에 실패했습니다.");
             progress?.Report(1.0f); // 스킵 시에도 완료 보고
             return;
        }

        Debug.Log("[DataManager] 로드된 데이터를 SO에 적용 시작 (비동기)...");

        // 데이터 타입의 총 개수를 세어 진행률 계산에 활용
        int totalDataTypes = loadedRawData.Count;
        // 또는 명시적 정의: int totalDataTypes = 6; // Item, Weapon, Character, Enemy, Boss, Synergy (필요에 따라 수정)

        int completedDataTypes = 0;

        // 파일명과 로드 함수 매핑
        var loadMethods = new Dictionary<string, Func<Dictionary<string, List<Dictionary<string, string>>>, Task>>()
        {
            { "Weapon", LoadWeaponDataAsync },
            { "Item", LoadItemDataAsync },
            { "Character", LoadCharacterDataAsync },
            { "Enemy", LoadEnemyDataAsync },
            { "Boss", LoadBossDataAsync },
            { "Synergy", LoadSynergyDataAsync },
            { "Achievement", LoadAchievementDataAsync }
            // TODO: 여기에 추가적인 정적 데이터 타입과 해당 비동기 로드 메서드를 추가
        };

        // Raw 데이터 딕셔너리에 있는 키들을 기반으로 로드/적용 진행
        foreach (var kvp in loadedRawData)
        {
            string fileName = kvp.Key; // 파일 이름 (예: "Item", "Weapon")

            if (loadMethods.TryGetValue(fileName, out var loadMethod))
            {
                Debug.Log($"[DataManager] '{fileName}' 데이터 매핑 및 적용 시작 (비동기)...");
                try
                {
                    // 해당 데이터 타입의 비동기 로드 메서드 호출
                    await loadMethod.Invoke(loadedRawData);
                    Debug.Log($"[DataManager] '{fileName}' 데이터 매핑 및 적용 완료 (비동기).");
                }
                catch(Exception ex)
                {
                     Debug.LogError($"[DataManager] '{fileName}' 데이터 매핑 및 적용 중 예외 발생: {ex.Message}");
                     // TODO: 오류 처리
                }
            }
            else
            {
                Debug.LogWarning($"[DataManager] 지원하지 않는 정적 데이터 타입 '{fileName}' 입니다. 매핑/적용 스킵.");
                // TODO: 오류 처리 (지원하지 않는 파일이 staticCsvFiles에 할당된 경우)
            }

            completedDataTypes++;
            // SO 적용 진행률 보고 (0~1 범위)
            progress?.Report((float)completedDataTypes / totalDataTypes);
        }

        Debug.Log("[DataManager] 로드된 데이터를 SO에 적용 완료 (비동기).");
        progress?.Report(1.0f); // 최종 완료 보고
    }

    #region 정적 데이터 비동기 로드 (각 타입별)
    
    #region Weapon 데이터 비동기 로드
    
    /// <summary>
    /// 로드된 원본 CSV 데이터에서 Weapon 데이터를 비동기적으로 추출하여 WeaponDataSO에 적용합니다.
    /// CsvDataMapper를 사용하여 변환합니다. 매핑 작업을 백그라운드에서 수행합니다.
    /// </summary>
    /// <param name="loadedRawData">LoadAllCsvRawAsync에서 반환된 Raw 데이터 딕셔너리.</param>
    /// <returns>해당 데이터 타입의 로드 및 적용 작업 완료를 나타내는 Task.</returns>
    private async Task LoadWeaponDataAsync(Dictionary<string, List<Dictionary<string, string>>> loadedRawData)
    {
        // SOContainer에 해당 데이터 SO가 할당되어 있는지 확인
        if (soContainer.weaponData == null)
        {
            Debug.LogWarning("[DataManager] WeaponDataSO가 soContainer에 할당되지 않았습니다. Weapon 데이터 로드 스킵.");
            return;
        }

        // loadedRawData에서 해당 데이터 가져오기
        if (loadedRawData.TryGetValue("Weapon", out List<Dictionary<string, string>> weaponCsvData) && weaponCsvData != null)
        {
            // --- 이 부분이 백그라운드 스레드에서 실행 ---
            // Dictionary 리스트를 WeaponData 리스트로 매핑하는 작업을 Task.Run으로 백그라운드로 옮김
            List<WeaponData> weaponList = await Task.Run(() =>
            {
                 List<WeaponData> result = CsvDataMapper.MapDictListToWeaponDataList(weaponCsvData);
                 return result;
            });
            // --------------------------------------

            if (weaponList != null)
            {
                 // 변환된 WeaponData 리스트를 WeaponDataSO의 weaponList에 할당 (SO 접근은 메인 스레드에서)
                 // Task.Run 후 await가 완료되면 자동으로 메인 스레드 컨텍스트로 돌아옴
                 soContainer.weaponData.weaponList = weaponList;
            }
            else
            {
                Debug.LogError("[DataManager] Weapon 데이터 매핑 실패. CsvDataMapper의 로그 확인 필요.");
                // TODO: 오류 처리 (해당 데이터 타입 로드 실패)
            }
        }
        else
        {
            // TODO: 오류 처리 (해당 데이터 타입 로드 스킵)
        }
    }
    
    #endregion

    #region Item 데이터 비동기 로드

    /// <summary>
    /// 로드된 원본 CSV 데이터에서 Item 데이터를 비동기적으로 추출하여 ItemDataSO에 적용합니다.
    /// CsvDataMapper를 사용하여 변환합니다. 매핑 작업을 백그라운드에서 수행합니다.
    /// </summary>
    /// <param name="loadedRawData">LoadAllCsvRawAsync에서 반환된 Raw 데이터 딕셔너리.</param>
    /// <returns>해당 데이터 타입의 로드 및 적용 작업 완료를 나타내는 Task.</returns>
    private async Task LoadItemDataAsync(Dictionary<string, List<Dictionary<string, string>>> loadedRawData)
    {
        if (soContainer.itemData == null)
        {
            Debug.LogWarning("[DataManager] ItemDataSO가 soContainer에 할당되지 않았습니다. Item 데이터 로드 스킵.");
        }
        
        if (loadedRawData.TryGetValue("Item", out List<Dictionary<string, string>> itemCsvData) && itemCsvData != null)
        {
            List<ItemData> itemList = await Task.Run(() =>
            {
                 List<ItemData> result = CsvDataMapper.MapDictListToItemDataList(itemCsvData);
                 return result;
            });

            if (itemList != null)
            {
                 soContainer.itemData.itemList = itemList;
            }
            else
            {
                Debug.LogError("[DataManager] Item 데이터 매핑 실패. CsvDataMapper의 로그 확인 필요.");
                // TODO: 오류 처리 (해당 데이터 타입 로드 실패)
            }
        }
        else
        {
            // TODO: 오류 처리 (해당 데이터 타입 로드 스킵)
        }
    }

    #endregion

    #region Character 데이터 비동기 로드

    /// <summary>
    /// 로드된 원본 CSV 데이터에서 Character 데이터를 비동기적으로 추출하여 CharacterDataSO에 적용합니다.
    /// CsvDataMapper를 사용하여 변환합니다. 매핑 작업을 백그라운드에서 수행합니다.
    /// </summary>
    /// <param name="loadedRawData">LoadAllCsvRawAsync에서 반환된 Raw 데이터 딕셔너리.</param>
    /// <returns>해당 데이터 타입의 로드 및 적용 작업 완료를 나타내는 Task.</returns>
    private async Task LoadCharacterDataAsync(Dictionary<string, List<Dictionary<string, string>>> loadedRawData)
    {
        if (soContainer.characterData == null)
        {
            Debug.LogWarning("[DataManager] CharacterDataSO가 soContainer에 할당되지 않았습니다. Character 데이터 로드 스킵.");
            return;
        }
        
        if (loadedRawData.TryGetValue("Character", out List<Dictionary<string, string>> characterCsvData) && characterCsvData != null)
        {
            List<CharacterData> characterList = await Task.Run(() =>
            {
                 List<CharacterData> result = CsvDataMapper.MapDictListToCharacterDataList(characterCsvData);
                 return result;
            });

            if (characterList != null)
            {
                 soContainer.characterData.characterList = characterList;
            }
            else
            {
                Debug.LogError("[DataManager] Character 데이터 매핑 실패. CsvDataMapper의 로그 확인 필요.");
                // TODO: 오류 처리 (해당 데이터 타입 로드 실패)
            }
        }
        else
        {
            // TODO: 오류 처리 (해당 데이터 타입 로드 스킵)
        }
    }

    #endregion // Character 데이터 비동기 로드

    #region Enemy 데이터 비동기 로드

    /// <summary>
    /// 로드된 원본 CSV 데이터에서 Enemy 데이터를 비동기적으로 추출하여 EnemyDataSO에 적용합니다.
    /// CsvDataMapper를 사용하여 변환합니다. 매핑 작업을 백그라운드에서 수행합니다.
    /// </summary>
    /// <param name="loadedRawData">LoadAllCsvRawAsync에서 반환된 Raw 데이터 딕셔너리.</param>
    /// <returns>해당 데이터 타입의 로드 및 적용 작업 완료를 나타내는 Task.</returns>
    private async Task LoadEnemyDataAsync(Dictionary<string, List<Dictionary<string, string>>> loadedRawData)
    {
        if (soContainer.enemyData == null)
        {
            Debug.LogWarning("[DataManager] EnemyDataSO가 soContainer에 할당되지 않았습니다. Enemy 데이터 로드 스킵.");
            return;
        }
        
        if (loadedRawData.TryGetValue("Enemy", out List<Dictionary<string, string>> enemyCsvData) && enemyCsvData != null)
        {
            List<EnemyData> enemyList = await Task.Run(() =>
            {
                List<EnemyData> result = CsvDataMapper.MapDictListToEnemyDataList(enemyCsvData);
                return result;
            });

            if (enemyList != null)
            {
                soContainer.enemyData.enemyList = enemyList;
            }
            else
            {
                Debug.LogError("[DataManager] Enemy 데이터 매핑 실패. CsvDataMapper의 로그 확인 필요.");
                // TODO: 오류 처리 (해당 데이터 타입 로드 실패)
            }
        }
        else
        {
            // TODO: 오류 처리 (해당 데이터 타입 로드 스킵)
        }
    }

    #endregion // Enemy 데이터 비동기 로드
    
    #region Boss 데이터 비동기 로드

    /// <summary>
    /// 로드된 원본 CSV 데이터에서 Boss 데이터를 비동기적으로 추출하여 BossDataSO에 적용합니다.
    /// CsvDataMapper를 사용하여 변환합니다. 매핑 작업을 백그라운드에서 수행합니다.
    /// </summary>
    /// <param name="loadedRawData">LoadAllCsvRawAsync에서 반환된 Raw 데이터 딕셔너리.</param>
    /// <returns>해당 데이터 타입의 로드 및 적용 작업 완료를 나타내는 Task.</returns>
    private async Task LoadBossDataAsync(Dictionary<string, List<Dictionary<string, string>>> loadedRawData)
    {
        if (soContainer.bossData == null)
        {
            Debug.LogWarning("[DataManager] BossDataSO가 soContainer에 할당되지 않았습니다. Boss 데이터 로드 스킵.");
            return;
        }
        
        if (loadedRawData.TryGetValue("Boss", out List<Dictionary<string, string>> bossCsvData) && bossCsvData != null)
        {
            List<BossData> bossList = await Task.Run(() =>
            {
                 List<BossData> result = CsvDataMapper.MapDictListToBossDataList(bossCsvData);
                 return result;
            });

            if (bossList != null)
            {
                 soContainer.bossData.bossList = bossList;
            }
            else
            {
                Debug.LogError("[DataManager] Boss 데이터 매핑 실패. CsvDataMapper의 로그 확인 필요.");
                // TODO: 오류 처리 (해당 데이터 타입 로드 실패)
            }
        }
        else
        {
            // TODO: 오류 처리 (해당 데이터 타입 로드 스킵)
        }
    }

    #endregion // Boss 데이터 비동기 로드

    #region Synergy 데이터 비동기 로드

    /// <summary>
    /// 로드된 원본 CSV 데이터에서 Synergy 데이터를 비동기적으로 추출하여 SynergyDataSO에 적용합니다.
    /// CsvDataMapper를 사용하여 변환합니다. 매핑 작업을 백그라운드에서 수행합니다.
    /// </summary>
    /// <param name="loadedRawData">LoadAllCsvRawAsync에서 반환된 Raw 데이터 딕셔너리.</param>
    /// <returns>해당 데이터 타입의 로드 및 적용 작업 완료를 나타내는 Task.</returns>
    private async Task LoadSynergyDataAsync(Dictionary<string, List<Dictionary<string, string>>> loadedRawData)
    {
        if (soContainer.synergyData == null)
        {
            Debug.LogWarning("[DataManager] SynergyDataSO가 soContainer에 할당되지 않았습니다. Synergy 데이터 로드 스킵.");
            return;
        }
        
        if (loadedRawData.TryGetValue("Synergy", out List<Dictionary<string, string>> synergyCsvData) && synergyCsvData != null)
        {
            List<SynergyData> synergyList = await Task.Run(() =>
            {
                List<SynergyData> result = CsvDataMapper.MapDictListToSynergyDataList(synergyCsvData);
                return result;
            });

            if (synergyList != null)
            {
                soContainer.synergyData.synergyList = synergyList;
            }
            else
            {
                Debug.LogError("[DataManager] Synergy 데이터 매핑 실패. CsvDataMapper의 로그 확인 필요.");
                // TODO: 오류 처리 (해당 데이터 타입 로드 실패)
            }
        }
        else
        {
            // TODO: 오류 처리 (해당 데이터 타입 로드 스킵)
        }
    }

    #endregion // Synergy 데이터 비동기 로드
    
    #region Achievement 데이터 비동기 로드
    
    
    /// <summary>
    /// 로드된 원본 CSV 데이터에서 Achievement 데이터를 비동기적으로 추출하여 AchievementDataSO에 적용합니다.
    /// CsvDataMapper를 사용하여 변환합니다. 매핑 작업을 백그라운드에서 수행합니다.
    /// </summary>
    /// <param name="loadedRawData">LoadAllCsvRawAsync에서 반환된 Raw 데이터 딕셔너리.</param>
    /// <returns>해당 데이터 타입의 로드 및 적용 작업 완료를 나타내는 Task.</returns>
    private async Task LoadAchievementDataAsync(Dictionary<string, List<Dictionary<string, string>>> loadedRawData)
    {
        if (soContainer.achievementData == null)
        {
            Debug.LogWarning("[DataManager] AchievementDataSO가 soContainer에 할당되지 않았습니다. Achievement 데이터 로드 스킵.");
            return;
        }
        
        if (loadedRawData.TryGetValue("Achievement", out List<Dictionary<string, string>> achievementCsvData) && achievementCsvData != null)
        {
            List<AchievementData> achievementList = await Task.Run(() =>
            {
                List<AchievementData> result = CsvDataMapper.MapDictListToAchievementDataList(achievementCsvData);
                return result;
            });

            if (achievementList != null)
            {
                soContainer.achievementData.achievementList = achievementList;
            }
            else
            {
                Debug.LogError("[DataManager] Achievement 데이터 매핑 실패. CsvDataMapper의 로그 확인 필요.");
                // TODO: 오류 처리 (해당 데이터 타입 로드 실패)
            }
        }
        else
        {
            // TODO: 오류 처리 (해당 데이터 타입 로드 스킵)
        }
    }

    #endregion
    
    #endregion
    
    #endregion
    
    
    private async void OnApplicationQuit()
    {
        // Debug.Log("[DataManager] OnApplicationQuit called. 데이터를 저장합니다.");
        // TODO: 영구적인 데이터 저장
        
        // Debug.Log("[DataManager] 데이터 저장 완료");
    }
}
// --- Player 데이터 메서드 (TODO: 이 메서드들을 완성해야 합니다) ---
#region Player 데이터 메서드
//
//  /// <summary>
//  /// PlayerDataSO 인스턴스에 저장된 Player 런타임 데이터를 로드합니다. 
//  /// </summary>
//  /// <param name="fileName">로드할 파일 이름 지정(확장자 없이).</param>
//  /// <param name="playerSo">dynamicSoContainer.PlayerDataSO의 인스턴스.</param>
//  /// <param name="initPlayerSo">파일 없을 때 초기화에 사용할 초기값 SO 인스턴스.</param>
//  public void LoadDynamicPlayerData(string fileName, PlayerDataSO playerSo, PlayerDataSO initPlayerSo)
//  {
//      if (!playerSo)
//      {
//          Debug.LogWarning($"[DataManager] {fileName}: 대상 PlayerDataSO가 null입니다. 로드 스킵.");
//          return;
//      }
//
//      string filePath = Path.Combine(_runtimeSaveFolderPath, fileName + ".csv");
//
//      // Raw 데이터 로드 헬퍼 사용
//      List<Dictionary<string, string>> rawData = LoadCSVGeneric.LoadData(filePath, fileName);
//
//      if (rawData != null && rawData.Count > 0) // Raw 데이터가 있고 비어있지 않으면
//      {
//          Debug.Log($"[DataManager] Player 런타임 데이터 로드 및 적용 시작 ({fileName})...");
//          // CsvDataMapper를 사용하여 Raw 데이터를 스트롱 타입 리스트(1개 요소 예상)로 변환
//          List<PlayerData> playerDataList = CsvDataMapper.MapDictListToPlayerDataList(rawData); // TODO: CsvDataMapper 메서드 구현 필요
//
//          if (playerDataList != null && playerDataList.Count > 0) // 변환된 리스트에 데이터가 있으면
//          {
//              // 첫 번째(유일한) 플레이어 데이터 객체를 SO 필드에 복사
//              CopyPlayerData(playerDataList[0], playerSo.playerData); // TODO: CopyPlayerData 헬퍼 또는 PlayerData 클래스 메서드 구현 필요
//              Debug.Log($"[DataManager] Player 런타임 데이터 로드 및 적용 완료 ({fileName}).");
//          }
//          else // Raw 데이터는 있었지만 매핑 결과가 비어있거나 null인 경우
//          {
//              Debug.LogWarning($"[DataManager] {fileName} 파일 로드 실패 또는 매핑 결과가 비어 있습니다. Player 리스트 초기화 처리.");
//              ResetDynamicPlayerData(fileName, playerSo, initPlayerSo); // 초기화 함수 호출
//          }
//      }
//      else // 파일이 없거나 Raw 데이터가 비어있는 경우
//      {
//          Debug.LogWarning($"[DataManager] {fileName} 파일 로드 실패 또는 없음. Player 리스트 초기화 처리.");
//          ResetDynamicPlayerData(fileName, playerSo, initPlayerSo); // 초기화 함수 호출
//      }
//  }
//
//  /// <summary>
//  /// PlayerDataSO 인스턴스에 저장된 Player 런타임 데이터를 CSV 파일로 저장합니다. 
//  /// </summary>
//  /// <param name="fileName">저장 파일 이름 지정(확장자 없이).</param>
//  /// <param name="playerSo">dynamicSoContainer.PlayerDataSO의 인스턴스.</param>
//  public void SaveDynamicPlayerData(string fileName, PlayerDataSO playerSo)
//  {
//      if (!playerSo)
//      {
//          Debug.LogWarning($"[DataManager] {fileName}: 대상 PlayerDataSO가 null입니다. 저장 스킵.");
//          return;
//      }
//
//      if (string.IsNullOrEmpty(_runtimeSaveFolderPath) || !Directory.Exists(_runtimeSaveFolderPath))
//      {
//          Debug.LogError("[DataManager] 저장 실패: 유효한 저장 경로가 설정되지 않았습니다.");
//          return;
//      }
//
//      string filePath = Path.Combine(_runtimeSaveFolderPath, fileName + ".csv");
//      
//      // 단일 PlayerData 객체를 저장하기 위해 1개 요소 리스트로 감쌉니다.
//      List<PlayerData> dataToSaveList = new List<PlayerData>();
//      if (playerSo.playerData != null)
//      {
//          dataToSaveList.Add(playerSo.playerData);
//      }
//
//      // CsvDataMapper를 사용하여 스트롱 타입 리스트(1개 요소 예상)를 Raw 데이터 리스트로 변환
//      List<Dictionary<string, string>> saveCsvData = CsvDataMapper.MapPlayerDataListToDictList(dataToSaveList); // TODO: CsvDataMapper 메서드 구현 필요
//
//      // Raw 데이터 저장 헬퍼 사용 (헤더는 CsvDataMapper에서 가져옴)
//      WriteCSVHelper.SaveDictListToCSV(saveCsvData, filePath, fileName, CsvDataMapper.PlayerDataHeaders); // TODO: CsvDataMapper 헤더 정의 필요
//  }
//
//  /// <summary>
//  /// PlayerDataSO 인스턴스에 저장된 Player 런타임 데이터를 초기 상태로 만들고 해당 CSV 파일도 초기 상태로 저장합니다. 
//  /// </summary>
//  /// <param name="fileName">초기화 후 저장할 파일 이름.</param>
//  /// <param name="playerSo">dynamicSoContainer.PlayerDataSO의 인스턴스.</param>
//  /// <param name="initPlayerSo">초기값 SO 인스턴스.</param>
//  public void ResetDynamicPlayerData(string fileName, PlayerDataSO playerSo, PlayerDataSO initPlayerSo)
//  {
//      if (!playerSo || !initPlayerSo)
//      {
//          Debug.LogWarning($"[DataManager] {fileName}: 대상 PlayerDataSO 또는 초기값 SO가 null입니다. 초기화 스킵.");
//          return;
//      }
//
//      Debug.Log($"[DataManager] Player 런타임 데이터 초기화 시작 ({fileName})...");
//
//      // 1. SO 필드에 초기값 SO의 데이터를 복사 (초기화)
//      if (initPlayerSo.playerData != null)
//      {
//          // 여기서는 클래스라고 가정하고 값 복사 헬퍼를 호출합니다.
//          CopyPlayerData(initPlayerSo.playerData, playerSo.playerData); // TODO: CopyPlayerData 헬퍼 또는 PlayerData 클래스 메서드 구현 필요
//      }
//      else
//      {
//          // 초기값 SO 자체도 비어있다면, 대상 SO의 PlayerData 객체를 새로 생성하거나 null 처리 (설계에 따라)
//          playerSo.playerData = new PlayerData(); // 빈 PlayerData 객체 생성 (예시)
//          // 또는 playerSo.playerData = null; // null로 초기화 (예시)
//          Debug.LogWarning($"[DataManager] {fileName}: 초기값 PlayerDataSO ({initPlayerSo.name})에 데이터가 없습니다. 대상 SO를 빈 상태로 초기화합니다.");
//      }
//
//
//      // 2. 초기화된 상태를 저장 (Save 함수 재사용)
//      SaveDynamicPlayerData(fileName, playerSo); // Save 함수 호출 (내부에서 헬퍼 사용)
//
//      Debug.Log($"[DataManager] Player 런타임 데이터 초기화 완료 ({fileName}).");
//  }

#endregion

// 인스턴스 및 자료형 타입, 클래스등을 Config에 정의하여 설정된 값을 불러와 함수를 실행하는 고급 기술
// 아직 이 구조에 대해 숙지하지 못하여, 추후 리팩토링 가능성에 대비해 남겨둡니다.

#region 고급 기술이 들어간 LoadData 기능

/************************************************************

// 정적 데이터를 로드하기 위한 설정 목록
[Header("Static Data Load Configurations")]
[SerializeField] private List<StaticDataLoadConfig> staticLoadConfigs;

// ==== 2. 정적 데이터 로드 로직 (TextAsset CSV -> SO) ==== //
#region 정적 데이터 로드 로직 (TextAsset CSV -> SO)

/// <summary>
/// 할당된 모든 TextAsset CSV 파일을 읽어와 _loadedStaticCsvData에 저장합니다.
/// StaticDataLoadConfig 목록의 csvFile 필드를 사용합니다.
/// </summary>
public void LoadAllRawCsvData()
{
    _loadedStaticCsvData.Clear(); // 이전 로드 데이터 클리어
    Debug.Log("[DataManager] 정적 Raw CSV 파일 로딩 시작...");

    if (staticLoadConfigs == null || staticLoadConfigs.Count == 0)
    {
         Debug.LogWarning("[DataManager] 정적 CSV 로드 설정이 없습니다 (staticLoadConfigs 목록이 비어있습니다).");
         return;
    }

    foreach (var config in staticLoadConfigs)
    {
        if (config.csvFile != null && !string.IsNullOrEmpty(config.rawDataKey))
        {
            string fileName = config.csvFile.name; // TextAsset 이름 사용 (RawDataKey와 일치해야 함)
            Debug.Log($"[DataManager] '{fileName}' 파일 로딩 중... (키: '{config.rawDataKey}')");

            // LoadCSVGeneric의 TextAsset 버전 LoadData 사용
            List<Dictionary<string, string>> loadedData = LoadCSVGeneric.LoadData(config.csvFile);

            if(loadedData != null)
            {
                _loadedStaticCsvData[config.rawDataKey] = loadedData;
                 Debug.Log($"[DataManager] '{fileName}' 파일 로딩 완료. {loadedData.Count} 행 읽음.");
            }
            else
            {
                Debug.LogError($"[DataManager] '{fileName}' 파일 로드 실패.");
            }
        }
        else
        {
            Debug.LogWarning("[DataManager] 불완전한 정적 CSV 로드 설정이 있습니다 (TextAsset 또는 RawDataKey 누락).");
        }
    }
    Debug.Log($"[DataManager] 모든 정적 Raw CSV 파일 로딩 완료. 총 {_loadedStaticCsvData.Count}개 파일 로드됨.");
}


/// <summary>
/// 로드된 원본 CSV 데이터를 ScriptableObject 컨테이너에 동적으로 적용합니다.
/// StaticDataLoadConfig 목록을 기반으로 CsvDataMapper를 사용합니다.
/// 이 메서드가 각 타입별 'Load...Data()' 메서드를 대체합니다.
/// </summary>
public void ApplyAllStaticDataToSO()
{
    if (soContainer == null)
    {
        Debug.LogError("[DataManager] 적용 실패: SOContainer ScriptableObject가 할당되지 않았습니다. 정적 데이터 적용 불가.");
        return;
    }

    Debug.Log("[DataManager] 로드된 Raw 데이터를 SO에 동적으로 적용 시작...");

     if (_loadedStaticCsvData == null || _loadedStaticCsvData.Count == 0)
     {
          Debug.LogWarning("[DataManager] 적용할 Raw 데이터가 없습니다 (_loadedStaticCsvData가 비어있습니다). Raw 로딩을 먼저 수행해야 합니다.");
          return;
     }
    if (staticLoadConfigs == null || staticLoadConfigs.Count == 0)
    {
         Debug.LogWarning("[DataManager] 정적 CSV 로드 설정이 없습니다 (staticLoadConfigs 목록이 비어있습니다). 적용할 대상을 알 수 없습니다.");
         return;
    }


    // CsvDataMapper에서 MapDictListTo...DataList 메서드를 가져오기 위한 준비
    Type csvDataMapperType = typeof(CsvDataMapper);

    foreach (var config in staticLoadConfigs)
    {
        // 설정 유효성 기본 체크 (Raw 로딩에서 일부 체크하지만 여기서 다시 확인)
         if (string.IsNullOrEmpty(config.rawDataKey) || string.IsNullOrEmpty(config.dataTypeName) || string.IsNullOrEmpty(config.soContainerFieldName) || string.IsNullOrEmpty(config.soListFieldName))
        {
            Debug.LogWarning("[DataManager] 불완전한 정적 CSV 로드 설정이 있습니다. 건너뜜.");
            continue;
        }

        // 1. Raw 데이터 가져오기
        if (!_loadedStaticCsvData.TryGetValue(config.rawDataKey, out List<Dictionary<string, string>> rawCsvData))
        {
            Debug.LogWarning($"[DataManager] Raw 데이터 없음: '{config.rawDataKey}' 키에 해당하는 Raw 데이터가 로드되지 않았습니다. '{config.dataTypeName}' 적용 스킵.");
            continue;
        }

        try
        {
            // 2. 대상 타입(T) 가져오기 (예: ItemData, WeaponData)
            Type dataType = Type.GetType(config.dataTypeName);
            if (dataType == null)
            {
                Debug.LogError($"[DataManager] 오류: 설정된 데이터 타입 이름 '{config.dataTypeName}'를 찾을 수 없습니다. 전체 이름(네임스페이스 포함)인지 확인하세요. '{config.rawDataKey}' 적용 스킵.");
                continue;
            }
            if (!dataType.IsClass) // CsvDataMapper는 클래스 리스트를 기대
            {
                 Debug.LogError($"[DataManager] 오류: 설정된 데이터 타입 '{config.dataTypeName}'는 클래스가 아닙니다. '{config.rawDataKey}' 적용 스킵.");
                 continue;
            }


            // 3. CsvDataMapper에서 해당 타입의 MapDictListTo...DataList 메서드 찾기
            // 메서드 이름 규칙 가정: "MapDictListTo" + 데이터 타입 이름 + "List" (예: "MapDictListToItemDataList")
            string mapperMethodName = "MapDictListTo" + dataType.Name + "List";
            MethodInfo mapperMethod = csvDataMapperType.GetMethod(
                mapperMethodName,
                BindingFlags.Public | BindingFlags.Static // Public Static 메서드를 찾습니다.
            

            if (mapperMethod == null)
            {
                Debug.LogError($"[DataManager] 오류: CsvDataMapper에서 메서드 '{mapperMethodName}'를 찾을 수 없습니다. 이름 규칙 및 Public Static 여부를 확인하세요. '{config.rawDataKey}' 적용 스킵.");
                continue;
            }

            // 4. CsvDataMapper 메서드 호출 (Raw 데이터를 스트롱 타입 리스트로 변환)
            // Invoke의 첫 번째 매개변수는 static 메서드이므로 null, 두 번째는 매개변수 배열 { rawCsvData }
            // 반환 값은 object이므로 List<T> 형태로 캐스팅될 수 있어야 합니다.
            object mappedListObject = mapperMethod.Invoke(null, new object[] { rawCsvData });

            if (mappedListObject == null) // 매퍼에서 null을 반환했다면 변환 실패
            {
                Debug.LogError($"[DataManager] 오류: CsvDataMapper.{mapperMethodName} 호출 결과가 null입니다. 변환 실패. '{config.rawDataKey}' 적용 스킵.");
                continue;
            }


            // 5. 데이터를 할당할 SOContainer 하위의 SO 필드 및 리스트 필드 찾기
            // soContainer 인스턴스에서 설정된 필드 이름(soContainerFieldName)으로 SO를 찾습니다.
            FieldInfo soField = soContainer.GetType().GetField(config.soContainerFieldName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic); // private 필드도 찾기 위해 NonPublic 추가

            if (soField == null)
            {
                Debug.LogError($"[DataManager] 오류: SOContainer에서 Public 필드 '{config.soContainerFieldName}'를 찾을 수 없습니다. '{config.rawDataKey}' 적용 스킵.");
                continue;
            }

            // 찾은 SO 인스턴스 가져오기 (soContainer.itemData, soContainer.weaponData 등)
            object targetSOInstance = soField.GetValue(soContainer);

            if (targetSOInstance == null)
            {
                Debug.LogWarning($"[DataManager] 경고: SOContainer의 '{config.soContainerFieldName}' 필드(SO)가 null입니다. 인스펙터에서 할당되었는지 확인하세요. '{config.rawDataKey}' 적용 스킵.");
                continue;
            }

            // 찾은 SO 인스턴스에서 설정된 리스트 필드 이름(soListFieldName)으로 리스트 필드 정보 가져오기
            FieldInfo listField = targetSOInstance.GetType().GetField(config.soListFieldName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);

            if (listField == null)
            {
                Debug.LogError($"[DataManager] 오류: SO '{config.soContainerFieldName}'에서 Public 필드 '{config.soListFieldName}'를 찾을 수 없습니다. '{config.rawDataKey}' 적용 스킵.");
                continue;
            }

            // 리스트 필드의 타입이 CsvDataMapper에서 반환된 리스트 타입과 호환되는지 확인
            // CsvDataMapper는 List<T>를 반환하므로, 여기서 기대하는 타입은 typeof(List<>).MakeGenericType(dataType) 입니다.
            Type expectedListType = typeof(List<>).MakeGenericType(dataType);

            Type ListFieldType = listField.FieldType;

            if (!expectedListType.IsAssignableFrom(ListFieldType)) // 기대하는 리스트 타입과 할당 대상 필드 타입이 호환되는지 확인
            {
                Debug.LogError($"[DataManager] 오류: SO '{config.soContainerFieldName}.{config.soListFieldName}' 필드 타입('{ListFieldType.Name}')이 로드된 데이터 타입('{dataType.Name}'의 List)과 일치하지 않습니다. '{config.rawDataKey}' 적용 스킵.");
                continue;
            }
            
            // 6. SO의 리스트 필드에 로드된 데이터 할당
            listField.SetValue(targetSOInstance, mappedListObject); // 필드에 할당

            Debug.Log($"[DataManager] '{config.rawDataKey}' ({config.dataTypeName}) 데이터 SO에 적용 완료.");

        }
        catch (TargetInvocationException invokeEx) // Invoke 중 발생한 실제 예외 (보통 CsvDataMapper 내부 예외)
        {
            Debug.LogError($"[DataManager] 데이터 적용 중 CsvDataMapper 메서드 호출 오류 발생: '{config.rawDataKey}' ({config.dataTypeName})\n실제 오류: {invokeEx.InnerException?.Message}");
        }
        catch (Exception err) // 그 외 리플렉션 또는 일반 오류
        {
             Debug.LogError($"[DataManager] 데이터 적용 중 오류 발생: '{config.rawDataKey}' ({config.dataTypeName})\n{err.Message}");
        }
    }

    Debug.Log("[DataManager] 로드된 Raw 데이터를 SO에 동적으로 적용 완료.");
}

#endregion
*************************************************/

#endregion

#region 고급 기술이 들어간 DataLoad 기능 기본 설정

// // --- Static 데이터 로드 설정 클래스 ---
// // DataManager 인스펙터에서 각 정적 CSV 파일을 어떻게 로드할지 설정합니다.
// [Serializable]
// public class StaticDataLoadConfig
// {
//     [Tooltip("인스펙터에서 할당할 정적 CSV 파일 (TextAsset)")]
//     public TextAsset csvFile;
//
//     [Tooltip("이 CSV 파일의 Raw 데이터가 DataManager에서 저장될 때 사용될 딕셔너리 키")]
//     // 보통 파일 이름(확장자 제외)과 동일하게 설정합니다. 예: "Item", "Weapon"
//     public string rawDataKey;
//
//     [Tooltip("이 Raw 데이터를 매핑할 C# 데이터 클래스의 전체 이름 (네임스페이스 포함)")]
//     // 예: "YourNamespace.ItemData", "YourNamespace.WeaponData"
//     public string dataTypeName;
//
//     [Tooltip("매핑된 데이터 리스트를 할당할 SOContainer 하위 SO 필드의 이름")]
//     // 예: "itemData", "weaponData" - SOContainer 클래스에 정의된 필드 이름
//     public string soContainerFieldName; // 예: soContainer.itemData
//
//     [Tooltip("매핑된 데이터 리스트를 할당할 SO 하위 리스트 필드의 이름")]
//     // 예: "itemList", "weaponList" - ItemDataSO, WeaponDataSO 클래스에 정의된 리스트 필드 이름
//     public string soListFieldName; // 예: soContainer.itemData.itemList
// }

#endregion

