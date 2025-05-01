using UnityEngine;
using System.Collections.Generic;
using System.IO;

public class DataManager : MonoSingleton<DataManager>
{
    
    // 1. 기능상 static class 구현 고려
    
    [SerializeField] private LoadCSVGeneric loadCSVGeneric;
    public SOContainer SoContainer => soContainer;
    [SerializeField] private SOContainer soContainer; // 모든 데이터 SO를 담는 컨테이너
    [SerializeField] private TextAsset[] csvFiles; // 에디터에서 할당할 CSV 파일들

    // 로드된 원본 CSV 데이터를 임시로 저장하는 딕셔너리
    // 파일 이름(확장자 제외)을 키로 사용
    // DataManager는 로드까지만 하고 매퍼에게 넘기므로, ApplyDataToScriptableObjects 호출 후에 클리어 가능
    private Dictionary<string, List<Dictionary<string, string>>> _loadedCsvData = new Dictionary<string, List<Dictionary<string, string>>>();

    protected override void Awake()
    {
        base.Awake();
        // ✅ 씬이 바뀌어도 이 오브젝트가 유지되도록 설정
        DontDestroyOnLoad(this.gameObject);
        Debug.Log("DataManager Awake");
        LoadAllCsvData();
        ApplyDataToSO();
        _loadedCsvData.Clear(); // 데이터 적용 후 원본 CSV 데이터 임시 저장소는 비워줘도 됩니다. 메모리 절약.
    }

    /// <summary>
    /// 할당된 모든 TextAsset CSV 파일을 읽어와 _loadedCsvData에 저장합니다.
    /// </summary>
    private void LoadAllCsvData()
    {
        if (loadCSVGeneric == null)
        {
             Debug.LogError("[DataManager] 로드 실패: LoadCSVGeneric 오브젝트가 할당되지 않았습니다. CSV 로딩 불가.");
             return;
        }

        _loadedCsvData.Clear(); // 이전 로드 데이터 클리어
        Debug.Log("[DataManager] CSV 파일 로딩 시작...");

        foreach (var csvFile in csvFiles)
        {
            if (csvFile != null)
            {
                string fileName = Path.GetFileNameWithoutExtension(csvFile.name);
                Debug.Log($"[DataManager] '{csvFile.name}' 파일 로딩 중...");
                List<Dictionary<string, string>> loadedData = loadCSVGeneric.LoadData(csvFile);
                if(loadedData != null)
                {
                    _loadedCsvData[fileName] = loadedData;
                     Debug.Log($"[DataManager] '{csvFile.name}' 파일 로딩 완료. {loadedData.Count} 행 읽음.");
                }
                else
                {
                    Debug.LogError($"[DataManager] '{csvFile.name}' 파일 로드 실패.");
                }

            }
            else
            {
                Debug.LogWarning("[DataManager] 할당되지 않은 CSV 파일 슬롯이 있습니다.");
            }
        }
        Debug.Log("[DataManager] 모든 CSV 파일 로딩 완료.");
    }

    /// <summary>
    /// 로드된 원본 CSV 데이터를 ScriptableObject 컨테이너에 적용합니다.
    /// 각 데이터 타입별 매핑은 CsvDataMapper를 사용합니다.
    /// </summary>
    private void ApplyDataToSO()
    {
        if (soContainer == null)
        {
            Debug.LogError("[DataManager] 적용 실패: SOContainer ScriptableObject가 할당되지 않았습니다. 데이터 적용 불가.");
            return;
        }

        Debug.Log("[DataManager] 로드된 데이터를 SO에 적용 시작...");

        // 각 데이터 타입별 로딩 메서드 호출.
        // 각 메서드는 _loadedCsvData에서 해당 데이터를 찾아 매퍼를 통해 변환/할당합니다.
        
        // ==================================================================================
        // TODO: CSV 파일 데이터를 에디터로 적용하지 않고 런타임 되자마자 바로 SO에 적용되는 방식
            LoadWeaponData();
            LoadItemData();
            LoadCharacterData();
            LoadEnemyData();
            LoadBossData();
            LoadSynergyData();
            LoadAchievementData();
         Debug.Log("[DataManager] 로드된 데이터를 SO에 적용 완료.");
        // ==================================================================================
    }

    /// <summary>
    /// 로드된 원본 CSV 데이터에서 Item 데이터를 추출하여 ItemDataSO에 적용합니다.
    /// CsvDataMapper를 사용하여 변환합니다.
    /// </summary>
    private void LoadItemData()
    {
        // SOContainer에 해당 데이터 SO가 할당되어 있는지 확인
        if (soContainer.itemData == null)
        {
            Debug.LogWarning("[DataManager] ItemDataSO가 soContainer에 할당되지 않았습니다. Item 데이터 로드 스킵.");
            return;
        }

        // _loadedCsvData에서 "Item" 키에 해당하는 원본 Dictionary 리스트를 가져옵니다.
        if (_loadedCsvData.TryGetValue("Item", out List<Dictionary<string, string>> itemCsvData))
        {
            Debug.Log("[DataManager] Item 데이터 매핑 및 적용 시작...");
            // CsvDataMapper를 사용하여 Dictionary 리스트를 ItemData 리스트로 변환합니다.
            List<ItemData> itemList = CsvDataMapper.MapDictListToItemDataList(itemCsvData);

            // 변환된 ItemData 리스트를 ItemDataSO의 itemList에 할당합니다.
            soContainer.itemData.itemList = itemList;

            Debug.Log($"[DataManager] Item 데이터 매핑 및 적용 완료. 총 {itemList.Count}개 아이템.");
        }
        else
        {
            Debug.LogWarning("[DataManager] '_loadedCsvData'에 'Item' 키가 없습니다. 'Item.csv' 파일이 로드되지 않았거나 이름이 잘못되었습니다.");
        }
    }
    
    
    /// <summary>
    /// 로드된 원본 CSV 데이터에서 Weapon 데이터를 추출하여 WeaponDataSO에 적용합니다.
    /// CsvDataMapper를 사용하여 변환합니다.
    /// </summary>
    private void LoadWeaponData()
    {
        // SOContainer에 해당 데이터 SO가 할당되어 있는지 확인
        if (soContainer.weaponData == null)
        {
            Debug.LogWarning("[DataManager] WeaponDataSO가 soContainer에 할당되지 않았습니다. Weapon 데이터 로드 스킵.");
            return;
        }

        // _loadedCsvData에서 "Weapon" 키에 해당하는 원본 Dictionary 리스트를 가져옵니다.
        if (_loadedCsvData.TryGetValue("Weapon", out List<Dictionary<string, string>> weaponCsvData))
        {
            Debug.Log("[DataManager] Weapon 데이터 매핑 및 적용 시작...");
            // CsvDataMapper를 사용하여 Dictionary 리스트를 WeaponData 리스트로 변환합니다.
            List<WeaponData> weaponList = CsvDataMapper.MapDictListToWeaponDataList(weaponCsvData);

            // 변환된 WeaponData 리스트를 WeaponDataSO의 weaponList에 할당합니다.
            soContainer.weaponData.weaponList = weaponList;

            Debug.Log($"[DataManager] Weapon 데이터 매핑 및 적용 완료. 총 {weaponList.Count}개 아이템.");
        }
        else
        {
            Debug.LogWarning("[DataManager] '_loadedCsvData'에 'Weapon' 키가 없습니다. 'Weapon.csv' 파일이 로드되지 않았거나 이름이 잘못되었습니다.");
        }
    }
    
    /// <summary>
    /// 로드된 원본 CSV 데이터에서 Character 데이터를 추출하여 CharacterDataSO에 적용합니다.
    /// CsvDataMapper를 사용하여 변환합니다.
    /// </summary>
    private void LoadCharacterData()
    {
        // SOContainer에 해당 데이터 SO가 할당되어 있는지 확인
        if (soContainer.characterData == null)
        {
            Debug.LogWarning("[DataManager] CharacterDataSO가 soContainer에 할당되지 않았습니다. Character 데이터 로드 스킵.");
            return;
        }

        // _loadedCsvData에서 "Character" 키에 해당하는 원본 Dictionary 리스트를 가져옵니다.
        if (_loadedCsvData.TryGetValue("Character", out List<Dictionary<string, string>> characterCsvData))
        {
            Debug.Log("[DataManager] Character 데이터 매핑 및 적용 시작...");
            // CsvDataMapper를 사용하여 Dictionary 리스트를 CharacterData 리스트로 변환합니다.
            List<CharacterData> characterList = CsvDataMapper.MapDictListToCharacterDataList(characterCsvData);

            // 변환된 CharacterData 리스트를 CharacterDataSO의 characterList에 할당합니다.
            soContainer.characterData.characterList = characterList;

            Debug.Log($"[DataManager] Character 데이터 매핑 및 적용 완료. 총 {characterList.Count}개 아이템.");
        }
        else
        {
            Debug.LogWarning("[DataManager] '_loadedCsvData'에 'Character' 키가 없습니다. 'Character.csv' 파일이 로드되지 않았거나 이름이 잘못되었습니다.");
        }
    }
    
    /// <summary>
    /// 로드된 원본 CSV 데이터에서 Enemy 데이터를 추출하여 EnemyDataSO에 적용합니다.
    /// CsvDataMapper를 사용하여 변환합니다.
    /// </summary>
    private void LoadEnemyData()
    {
         // SOContainer에 해당 데이터 SO가 할당되어 있는지 확인
         if (soContainer.enemyData == null)
        {
            Debug.LogWarning("[DataManager] EnemyDataSO가 soContainer에 할당되지 않았습니다. Enemy 데이터 로드 스킵.");
            return;
        }

        // _loadedCsvData에서 "Enemy" 키에 해당하는 원본 Dictionary 리스트를 가져옵니다.
        if (_loadedCsvData.TryGetValue("Enemy", out List<Dictionary<string, string>> enemyCsvData))
        {
             Debug.Log("[DataManager] Enemy 데이터 매핑 및 적용 시작...");
            // CsvDataMapper를 사용하여 Dictionary 리스트를 EnemyData 리스트로 변환합니다.
            List<EnemyData> enemyList = CsvDataMapper.MapDictListToEnemyDataList(enemyCsvData); // CsvDataMapper에 새로 추가된 메서드 사용

            // 변환된 EnemyData 리스트를 EnemyDataSO의 enemyList에 할당합니다.
            soContainer.enemyData.enemyList = enemyList;

             Debug.Log($"[DataManager] Enemy 데이터 매핑 및 적용 완료. 총 {enemyList.Count}개 몬스터.");
        }
        else
        {
            Debug.LogWarning("[DataManager] '_loadedCsvData'에 'Enemy' 키가 없습니다. 'Enemy.csv' 파일이 로드되지 않았거나 이름이 잘못되었습니다.");
        }
    }
    
    /// <summary>
    /// 로드된 원본 CSV 데이터에서 Boss 데이터를 추출하여 BossDataSO에 적용합니다.
    /// CsvDataMapper를 사용하여 변환합니다.
    /// </summary>
    private void LoadBossData()
    {
        // SOContainer에 해당 데이터 SO가 할당되어 있는지 확인
        if (soContainer.bossData == null)
        {
            Debug.LogWarning("[DataManager] BossDataSO가 soContainer에 할당되지 않았습니다. Boss 데이터 로드 스킵.");
            return;
        }

        // _loadedCsvData에서 "Boss" 키에 해당하는 원본 Dictionary 리스트를 가져옵니다.
        if (_loadedCsvData.TryGetValue("Boss", out List<Dictionary<string, string>> bossCsvData))
        {
            Debug.Log("[DataManager] Boss 데이터 매핑 및 적용 시작...");
            // CsvDataMapper를 사용하여 Dictionary 리스트를 BossData 리스트로 변환합니다.
            List<BossData> bossList = CsvDataMapper.MapDictListToBossDataList(bossCsvData);

            // 변환된 BossData 리스트를 BossDataSO의 bossList에 할당합니다.
            soContainer.bossData.bossList = bossList;

            Debug.Log($"[DataManager] Boss 데이터 매핑 및 적용 완료. 총 {bossList.Count}개 아이템.");
        }
        else
        {
            Debug.LogWarning("[DataManager] '_loadedCsvData'에 'Boss' 키가 없습니다. 'Boss.csv' 파일이 로드되지 않았거나 이름이 잘못되었습니다.");
        }
    }
    
    /// <summary>
    /// 로드된 원본 CSV 데이터에서 Synergy 데이터를 추출하여 SynergyDataSO에 적용합니다.
    /// CsvDataMapper를 사용하여 변환합니다.
    /// </summary>
    private void LoadSynergyData()
    {
        // SOContainer에 해당 데이터 SO가 할당되어 있는지 확인
        if (soContainer.synergyData == null)
        {
            Debug.LogWarning("[DataManager] SynergyDataSO가 soContainer에 할당되지 않았습니다. Synergy 데이터 로드 스킵.");
            return;
        }

        // _loadedCsvData에서 "Synergy" 키에 해당하는 원본 Dictionary 리스트를 가져옵니다.
        if (_loadedCsvData.TryGetValue("Synergy", out List<Dictionary<string, string>> synergyCsvData))
        {
            Debug.Log("[DataManager] Synergy 데이터 매핑 및 적용 시작...");
            // CsvDataMapper를 사용하여 Dictionary 리스트를 SynergyData 리스트로 변환합니다.
            List<SynergyData> synergyList = CsvDataMapper.MapDictListToSynergyDataList(synergyCsvData);

            // 변환된 SynergyData 리스트를 SynergyDataSO의 synergyList에 할당합니다.
            soContainer.synergyData.synergyList = synergyList;

            Debug.Log($"[DataManager] Synergy 데이터 매핑 및 적용 완료. 총 {synergyList.Count}개 아이템.");
        }
        else
        {
            Debug.LogWarning("[DataManager] '_loadedCsvData'에 'Synergy' 키가 없습니다. 'Synergy.csv' 파일이 로드되지 않았거나 이름이 잘못되었습니다.");
        }
    }
    
    /// <summary>
    /// 로드된 원본 CSV 데이터에서 Achievement 데이터를 추출하여 AchievementDataSO에 적용합니다.
    /// CsvDataMapper를 사용하여 변환합니다.
    /// </summary>
    private void LoadAchievementData()
    {
        // SOContainer에 해당 데이터 SO가 할당되어 있는지 확인
        if (soContainer.achievementData == null)
        {
            Debug.LogWarning("[DataManager] AchievementDataSO가 soContainer에 할당되지 않았습니다. Achievement 데이터 로드 스킵.");
            return;
        }

        // _loadedCsvData에서 "Achievement" 키에 해당하는 원본 Dictionary 리스트를 가져옵니다.
        if (_loadedCsvData.TryGetValue("Achievement", out List<Dictionary<string, string>> achievementCsvData))
        {
            Debug.Log("[DataManager] Achievement 데이터 매핑 및 적용 시작...");

            // CsvDataMapper를 사용하여 Dictionary 리스트를 AchievementData 리스트로 변환합니다.
            List<AchievementData> achievementList = CsvDataMapper.MapDictListToAchievementDataList(achievementCsvData);

            // 변환된 AchievementData 리스트를 AchievementDataSO에 할당합니다.
            soContainer.achievementData.achievementList = achievementList;

            Debug.Log($"[DataManager] Achievement 데이터 매핑 및 적용 완료. 총 {achievementList.Count}개 업적.");
        }
        else
        {
            Debug.LogWarning("[DataManager] '_loadedCsvData'에 'Achievement' 키가 없습니다. 'Achievement.csv' 파일이 로드되지 않았거나 이름이 잘못되었습니다.");
        }
    }

}