using System.Collections.Generic;
using UnityEngine;
using System;
using System.Globalization; // CultureInfo 사용
using System.Linq; // LINQ 사용
using System.Dynamic; // dynamic 타입 사용 시 필요

// 이 클래스는 CSV 파일의 Dictionary<string, string> 형태 데이터와
// 게임 내 데이터 클래스(WeaponData, ItemData, CharacterData, EnemyData, BossData, SynergyData 등) 리스트 형태 간의 변환을 담당합니다.
public static class CsvDataMapper
{
    // ========================================================================================
    // TODO: 새로운 CSV 헤더(컬럼) 추가/변경 시: Ctrl + F 키를 눌러 [Add Header] 입력 후 찾아서 변경 
    // ========================================================================================

    // ============== 공통 헬퍼 메서드: Dictionary 값 가져오기 및 파싱 ==============
    #region Header Parsing Methods
    
    // (기본 타입에 대한 안전한 값 가져오기/파싱 기능 제공)

    /// <summary>
    /// Dictionary에서 문자열 값을 안전하게 가져옵니다. 컬럼 없으면 빈 문자열 반환 및 경고 출력.
    /// </summary>
    private static string GetStringValue(Dictionary<string, string> row, string headerName, string context = "")
    {
        if (row.TryGetValue(headerName, out string value))
        { 
            return value ?? "";
        }
        else
        {
            Debug.LogWarning($"[CsvDataMapper] '{headerName}' 컬럼 없음. Context: {context}. 빈 문자열 처리.");
            return "";
        }
    }

    /// <summary>
    /// Dictionary에서 정수 값을 안전하게 가져와 파싱합니다. 컬럼 없거나 파싱 실패 시 기본값 반환 및 경고 출력.
    /// </summary>
    private static int GetIntValue(Dictionary<string, string> row, string headerName, int defaultValue = 0, string context = "")
    {
        if (row.TryGetValue(headerName, out string value))
        {
            if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int result))
            {
                return result;
            }
            else
            {
                Debug.LogWarning($"[CsvDataMapper] '{headerName}' 값 '{value}' 정수 파싱 실패. Context: {context}. 기본값 {defaultValue} 처리.");
                return defaultValue;
            }
        }
        else
        {
            Debug.LogWarning($"[CsvDataMapper] '{headerName}' 컬럼 없음. Context: {context}. 기본값 {defaultValue} 처리.");
            return defaultValue;
        }
    }

    /// <summary>
    /// Dictionary에서 Float 값을 안전하게 가져와 파싱합니다. 컬럼 없거나 파싱 실패 시 기본값 반환 및 경고 출력.
    /// </summary>
     private static float GetFloatValue(Dictionary<string, string> row, string headerName, float defaultValue = 0f, string context = "")
    {
        if (row.TryGetValue(headerName, out string value))
        {
            if (float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out float result))
            {
                return result;
            }
            else
            {
                Debug.LogWarning($"[CsvDataMapper] '{headerName}' 값 '{value}' Float 파싱 실패. Context: {context}. 기본값 {defaultValue} 처리.");
                return defaultValue;
            }
        }
        else
        {
            Debug.LogWarning($"[CsvDataMapper] '{headerName}' 컬럼 없음. Context: {context}. 기본값 {defaultValue} 처리.");
            return defaultValue;
        }
    }
    
    /// <summary>
    /// Dictionary에서 bool 값을 안전하게 가져와 파싱합니다. 컬럼 없거나 파싱 실패 시 기본값 반환 및 경고 출력.
    /// "true", "false" (대소문자 무관), "1", "0" 등을 인식합니다.
    /// </summary>
    private static bool GetBoolValue(Dictionary<string, string> row, string headerName, bool defaultValue = false, string context = "")
    {
        if (row.TryGetValue(headerName, out string value))
        {
            if (string.IsNullOrEmpty(value))
            {
                Debug.LogWarning($"[CsvDataMapper] '{headerName}' 값이 비어 있음. Context: {context}. 기본값 {defaultValue} 처리.");
                return defaultValue;
            }

            // bool.TryParse는 "true", "false" 문자열만 파싱하므로, "1", "0" 처리를 위해 추가 로직 필요
            string lowerValue = value.Trim().ToLower();
            if (lowerValue == "true" || lowerValue == "1")
            {
                return true;
            }
            else if (lowerValue == "false" || lowerValue == "0")
            {
                return false;
            }
            else
            {
                Debug.LogWarning($"[CsvDataMapper] '{headerName}' 값 '{value}' bool 파싱 실패. Context: {context}. 기본값 {defaultValue} 처리.");
                return defaultValue;
            }
        }
        else
        {
            Debug.LogWarning($"[CsvDataMapper] '{headerName}' 컬럼 없음. Context: {context}. 기본값 {defaultValue} 처리.");
            return defaultValue;
        }
    }

    /// <summary>
    /// Dictionary에서 Vector3 값을 안전하게 가져와 파싱합니다. 컬럼 없거나 파싱 실패 시 기본값 반환 및 경고 출력.
    /// 예시 입력 형식: "(x, y, z)" 또는 "x,y,z".
    /// </summary>
    private static Vector3 GetVector3Value(Dictionary<string, string> row, string headerName, Vector3 defaultValue = default, string context = "")
    {
        if (row.TryGetValue(headerName, out string value) && !string.IsNullOrEmpty(value))
        {
            string cleanedValue = value.Trim().Trim('(', ')', '{', '}').Trim();
            string[] parts = cleanedValue.Split(',');

            if (parts.Length == 3)
            {
                if (float.TryParse(parts[0].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float x) &&
                    float.TryParse(parts[1].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float y) &&
                    float.TryParse(parts[2].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float z))
                {
                    return new Vector3(x, y, z);
                }
                else
                {
                     Debug.LogWarning($"[CsvDataMapper] '{headerName}' 값 '{value}' Vector3(x, y, z) 파싱 실패. Context: {context}. 기본값 {defaultValue} 처리.");
                     return defaultValue;
                }
            }
            else
            {
                 Debug.LogWarning($"[CsvDataMapper] '{headerName}' 값 '{value}' Vector3 형식이 아님 ({parts.Length} 구성 요소). Context: {context}. 기본값 {defaultValue} 처리.");
                 return defaultValue;
            }
        }
        else
        {
            Debug.LogWarning($"[CsvDataMapper] '{headerName}' 컬럼 없거나 비어 있음. Context: {context}. 기본값 {defaultValue} 처리.");
            return defaultValue;
        }
    }

    #endregion
    
    // ============== 특정 데이터 타입 매핑 메서드 (Import용: Dict -> Class) ==============
    #region Import용 (CSV -> Class 리스트 변환)

    /// <summary>
    /// List<Dictionary<string, string>> 형태의 CSV 데이터를 WeaponData 리스트로 변환합니다 (CSV Import).
    /// 헬퍼 메서드를 사용하여 안전하게 파싱합니다.
    /// </summary>
    public static List<WeaponData> MapDictListToWeaponDataList(List<Dictionary<string, string>> csvData)
    {
        List<WeaponData> weaponList = new List<WeaponData>();
        if (csvData == null || csvData.Count == 0) return weaponList;

        for (int i = 0; i < csvData.Count; i++)
        {
            var row = csvData[i];
            string context = $"Weapon Row {i + 1}";
            WeaponData weapon = new WeaponData();

            // TODO: [Add Header-Weapon] 새로운 필드가 추가되면 여기에 매핑 로직을 추가하세요. {자료형 매핑}
            // 예: weapon.NewField = GetNewFieldType(row, "NewHeader", context: context);
            weapon.ID = GetIntValue(row, "ID", context: context);
            weapon.Weapon_Name = GetStringValue(row, "Weapon_Name", context: context);
            weapon.Weapon_Info = GetStringValue(row, "Weapon_Info", context: context);
            
            weapon.Weapon_Category = GetStringValue(row, "Weapon_Category", context: context);
            weapon.Weapon_Subcategory = GetStringValue(row, "Weapon_Subcategory", context: context);
            weapon.Weapon_Base_Price = GetFloatValue(row, "Weapon_Base_Price", context: context);
            weapon.Weapon_Rarity = GetIntValue(row, "Weapon_Rarity", context: context);
            weapon.Weapon_Attack_Multiplier = GetFloatValue(row, "Weapon_Attack_Multiplier", context: context);
            weapon.Weapon_Attack_Speed_Multiplier = GetFloatValue(row, "Weapon_Attack_Speed_Multiplier", context: context);
            weapon.Weapon_Range_Multiplier = GetFloatValue(row, "Weapon_Range_Multiplier", context: context);
            weapon.Weapon_Effect = GetStringValue(row, "Weapon_Effect", context: context);

            // TODO: [WeaponData] 추가 유효성 검사 로직 (예: ID 중복 체크 등)을 여기에 추가하세요.
            if (weapon.ID >= 0)
            {
                if (weaponList.Any(existingWeapon => existingWeapon.ID == weapon.ID))
                {
                    Debug.LogWarning($"[CsvDataMapper] 중복 Weapon ID 스킵. ID: {weapon.ID}. Context: {context}.");
                }
                else
                {
                    weaponList.Add(weapon);
                }
            }
            else
            {
                Debug.LogWarning($"[CsvDataMapper] ID 유효하지 않은 Weapon 행 스킵. ID: {weapon.ID}. Context: {context}.");
            }
        }
        return weaponList;
    }
    
    /// <summary>
    /// List<Dictionary<string, string>> 형태의 CSV 데이터를 ItemData 리스트로 변환합니다 (CSV Import).
    /// 헬퍼 메서드를 사용하여 안전하게 파싱합니다.
    /// </summary>
    public static List<ItemData> MapDictListToItemDataList(List<Dictionary<string, string>> csvData)
    {
        List<ItemData> itemList = new List<ItemData>();
        if (csvData == null || csvData.Count == 0) return itemList;

        for (int i = 0; i < csvData.Count; i++)
        {
            var row = csvData[i];
            string context = $"Item Row {i + 1}";
            ItemData item = new ItemData();

            // TODO: [Add Header-Item] 새로운 필드가 추가되면 여기에 매핑 로직을 추가하세요. {자료형 매핑}
            // 예: item.NewField = GetNewFieldType(row, "NewHeader", context: context);
            item.ID = GetIntValue(row, "ID", context: context);
            item.Item_Name = GetStringValue(row, "Item_Name", context: context);
            item.Item_Info = GetStringValue(row, "Item_Info", context: context);
            item.Item_Base_Price = GetFloatValue(row, "Item_Base_Price", context: context);
            item.Item_Rarity = GetIntValue(row, "Item_Rarity", context: context);
            item.Item_Stat = GetStringValue(row, "Item_Stat", context: context);
            item.Item_Effect = GetStringValue(row, "Item_Effect", context: context);

            // TODO: [ItemData] 추가 유효성 검사 로직 (예: ID 중복 체크 등)을 여기에 추가하세요.
            if (item.ID >= 0)
            {
                if (itemList.Any(existingItem => existingItem.ID == item.ID))
                {
                    Debug.LogWarning($"[CsvDataMapper] 중복 Item ID 스킵. ID: {item.ID}. Context: {context}.");
                }
                else
                {
                    itemList.Add(item);
                }
            }
            else
            {
                Debug.LogWarning($"[CsvDataMapper] ID 유효하지 않은 Item 행 스킵. ID: {item.ID}. Context: {context}.");
            }
        }
        return itemList;
    }
    
    /// <summary>
    /// List<Dictionary<string, string>> 형태의 CSV 데이터를 CharacterData 리스트로 변환합니다 (CSV Import).
    /// 헬퍼 메서드를 사용하여 안전하게 파싱합니다.
    /// </summary>
    public static List<CharacterData> MapDictListToCharacterDataList(List<Dictionary<string, string>> csvData)
    {
        List<CharacterData> characterList = new List<CharacterData>();
        if (csvData == null || csvData.Count == 0) return characterList;

        for (int i = 0; i < csvData.Count; i++)
        {
            var row = csvData[i];
            string context = $"Character Row {i + 1}";
            CharacterData character = new CharacterData();

            // TODO: [Add Header-Character] 새로운 필드가 추가되면 여기에 매핑 로직을 추가하세요. {자료형 매핑}
            // 예: character.NewField = GetNewFieldType(row, "NewHeader", context: context);
            character.ID = GetIntValue(row, "ID", context: context);
            character.Character_Name = GetStringValue(row, "Character_Name", context: context);
            character.Character_Info = GetStringValue(row, "Character_Info", context: context);
            
            character.Character_Health = GetFloatValue(row, "Character_Health", context: context);
            character.Character_Move_Speed = GetFloatValue(row, "Character_Move_Speed", context: context);
            character.Character_Attack_Speed = GetFloatValue(row, "Character_Attack_Speed", context: context);
            character.Character_Attack_Power = GetFloatValue(row, "Character_Attack_Power", context: context);
            character.Character_Range = GetFloatValue(row, "Character_Range", context: context);
            character.Character_Default_Weapon = GetStringValue(row, "Character_Default_Weapon", context: context);
            
            // TODO: [CharacterData] 추가 유효성 검사 로직 (예: ID 중복 체크 등)을 여기에 추가하세요.
            if (character.ID >= 0)
            {
                if (characterList.Any(existingCharacter => existingCharacter.ID == character.ID))
                {
                    Debug.LogWarning($"[CsvDataMapper] 중복 Character ID 스킵. ID: {character.ID}. Context: {context}.");
                }
                else
                {
                    characterList.Add(character);
                }
            }
            else
            {
                Debug.LogWarning($"[CsvDataMapper] ID 유효하지 않은 Character 행 스킵. ID: {character.ID}. Context: {context}.");
            }
        }
        return characterList;
    }

    /// <summary>
    /// List<Dictionary<string, string>> 형태의 CSV 데이터를 EnemyData 리스트로 변환합니다 (CSV Import).
    /// 헬퍼 메서드를 사용하여 안전하게 파싱합니다.
    /// </summary>
    public static List<EnemyData> MapDictListToEnemyDataList(List<Dictionary<string, string>> csvData)
    {
        List<EnemyData> enemyList = new List<EnemyData>();
        if (csvData == null || csvData.Count == 0) return enemyList;

        for (int i = 0; i < csvData.Count; i++)
        {
            var row = csvData[i];
            string context = $"Enemy Row {i + 1}";
            EnemyData enemy = new EnemyData();

            // TODO: [Add Header-Enemy] 새로운 필드가 추가되면 여기에 매핑 로직을 추가하세요. {자료형 매핑}
            enemy.ID = GetIntValue(row, "ID", context: context);
            enemy.Enemy_Name = GetStringValue(row, "Enemy_Name", context: context);
            enemy.Enemy_Info = GetStringValue(row, "Enemy_Info", context: context);
            
            enemy.Enemy_Rarity = GetIntValue(row, "Enemy_Rarity", context: context);
            enemy.Enemy_Price = GetFloatValue(row, "Enemy_Price", context: context);
            enemy.Enemy_Type = GetStringValue(row, "Enemy_Type", context: context);
            enemy.Enemy_Trait = GetStringValue(row, "Enemy_Trait", context: context);
            enemy.Enemy_Effect = GetBoolValue(row, "Enemy_Effect", context: context);
            enemy.Enemy_Health = GetFloatValue(row, "Enemy_Health", context: context);
            enemy.Enemy_Move_Speed = GetFloatValue(row, "Enemy_Move_Speed", context: context);
            enemy.Enemy_Attack_Power = GetFloatValue(row, "Enemy_Attack_Power", context: context);
            enemy.Enemy_Respawn_Interval = GetFloatValue(row, "Enemy_Respawn_Interval", context: context);
            enemy.Enemy_Gold_Drop = GetFloatValue(row, "Enemy_Gold_Drop", context: context);
            enemy.Enemy_Two_Star_Effect = GetStringValue(row, "Enemy_Two_Star_Effect", context: context);
            enemy.Enemy_Three_Star_Effect = GetStringValue(row, "Enemy_Three_Star_Effect", context: context);
                											

            // TODO: [EnemyData] 추가 유효성 검사 로직을 여기에 추가하세요.
             if (enemy.ID >= 0)
            {
                if (enemyList.Any(existingEnemy => existingEnemy.ID == enemy.ID))
                {
                    Debug.LogWarning($"[CsvDataMapper] 중복 Enemy ID 스킵. ID: {enemy.ID}. Context: {context}.");
                }
                else
                {
                    enemyList.Add(enemy);
                }
            }
            else
            {
                Debug.LogWarning($"[CsvDataMapper] ID 유효하지 않은 Enemy 행 스킵. ID: {enemy.ID}. Context: {context}.");
            }
        }
        return enemyList;
    }
    
    /// <summary>
    /// List<Dictionary<string, string>> 형태의 CSV 데이터를 BossData 리스트로 변환합니다 (CSV Import).
    /// 헬퍼 메서드를 사용하여 안전하게 파싱합니다.
    /// </summary>
    public static List<BossData> MapDictListToBossDataList(List<Dictionary<string, string>> csvData)
    {
        List<BossData> bossList = new List<BossData>();
        if (csvData == null || csvData.Count == 0) return bossList;

        for (int i = 0; i < csvData.Count; i++)
        {
            var row = csvData[i];
            string context = $"Boss Row {i + 1}";
            BossData boss = new BossData();

            // TODO: [Add Header-Boss] 새로운 필드가 추가되면 여기에 매핑 로직을 추가하세요. {자료형 매핑}
            // 예: boss.NewField = GetNewFieldType(row, "NewHeader", context: context);
            boss.ID = GetIntValue(row, "ID", context: context);
            boss.Boss_Name = GetStringValue(row, "Boss_Name", context: context);
            boss.Boss_Info = GetStringValue(row, "Boss_Info", context: context);
            
            boss.Boss_Health = GetFloatValue(row, "Boss_Health", context: context);
            boss.Boss_Move_Speed = GetFloatValue(row, "Boss_Move_Speed", context: context);
            boss.Boss_Attack_Power = GetFloatValue(row, "Boss_Attack_Power", context: context);
            boss.Boss_Effect = GetStringValue(row, "Boss_Effect", context: context);
            
            // TODO: [BossData] 추가 유효성 검사 로직 (예: ID 중복 체크 등)을 여기에 추가하세요.
            if (boss.ID >= 0)
            {
                if (bossList.Any(existingBoss => existingBoss.ID == boss.ID))
                {
                    Debug.LogWarning($"[CsvDataMapper] 중복 Boss ID 스킵. ID: {boss.ID}. Context: {context}.");
                }
                else
                {
                    bossList.Add(boss);
                }
            }
            else
            {
                Debug.LogWarning($"[CsvDataMapper] ID 유효하지 않은 Boss 행 스킵. ID: {boss.ID}. Context: {context}.");
            }
        }
        return bossList;
    }
    
    /// <summary>
    /// List<Dictionary<string, string>> 형태의 CSV 데이터를 SynergyData 리스트로 변환합니다 (CSV Import).
    /// 헬퍼 메서드를 사용하여 안전하게 파싱합니다.
    /// </summary>
    public static List<SynergyData> MapDictListToSynergyDataList(List<Dictionary<string, string>> csvData)
    {
        List<SynergyData> synergyList = new List<SynergyData>();
        if (csvData == null || csvData.Count == 0) return synergyList;

        for (int i = 0; i < csvData.Count; i++)
        {
            var row = csvData[i];
            string context = $"Synergy Row {i + 1}";
            SynergyData synergy = new SynergyData();

            // TODO: [Add Header-Synergy] 새로운 필드가 추가되면 여기에 매핑 로직을 추가하세요. {자료형 매핑}
            // 예: synergy.NewField = GetNewFieldType(row, "NewHeader", context: context);
            synergy.ID = GetIntValue(row, "ID", context: context);
            synergy.Synergy_Name = GetStringValue(row, "Synergy_Name", context: context);
            synergy.Synergy_Info = GetStringValue(row, "Synergy_Info", context: context);
            
            synergy.Synergy_Unit_Count = GetIntValue(row, "Synergy_Unit_Count", context: context);
            synergy.Synergy_Effect_On_Enemy = GetStringValue(row, "Synergy_Effect_On_Enemy", context: context);
            synergy.Synergy_Effect_On_Player = GetStringValue(row, "Synergy_Effect_On_Player", context: context);
            
            // TODO: [SynergyData] 추가 유효성 검사 로직 (예: ID 중복 체크 등)을 여기에 추가하세요.
            if (synergy.ID >= 0)
            {
                if (synergyList.Any(existingSynergy => existingSynergy.ID == synergy.ID))
                {
                    Debug.LogWarning($"[CsvDataMapper] 중복 Synergy ID 스킵. ID: {synergy.ID}. Context: {context}.");
                }
                else
                {
                    synergyList.Add(synergy);
                }
            }
            else
            {
                Debug.LogWarning($"[CsvDataMapper] ID 유효하지 않은 Synergy 행 스킵. ID: {synergy.ID}. Context: {context}.");
            }
        }
        return synergyList;
    }
    
    /// <summary>
    /// List&lt;Dictionary&lt;string, string&gt;&gt; 형태의 CSV 데이터를 AchievementData 리스트로 변환합니다 (CSV Import).
    /// </summary>
    /// <param name="csvData">CSV 데이터를 담은 Dictionary 리스트</param>
    /// <returns>AchievementData 리스트</returns>
    public static List<AchievementData> MapDictListToAchievementDataList(List<Dictionary<string, string>> csvData)
    {
        List<AchievementData> list = new List<AchievementData>();

        foreach (var row in csvData)
        {
            AchievementData data = new AchievementData();
            data.ID = int.Parse(row["ID"]);
            data.Achievement_name = row["Achievement_name"];
            data.Description = row["Description"];
            data.Type = Enum.Parse<AchievementType>(row["Type"]);
            data.Goals = int.Parse(row["Goals"]);
            data.RewardType = Enum.Parse<RewardType>(row["RewardType"]);
            data.RewardValue = int.Parse(row["RewardValue"]);
            list.Add(data);
        }

        return list;
    }

    
    #endregion

    // ============== 특정 데이터 타입 매핑 메서드 (Export용: Class -> Dict) ==============
    #region Export용 (Class 리스트 -> CSV 변환)

    /// <summary>
    /// WeaponData 리스트를 List<Dictionary<string, string>> 형태로 변환합니다 (CSV Export).
    /// </summary>
    public static List<Dictionary<string, string>> MapWeaponDataListToDictList(List<WeaponData> weaponList)
    {
        List<Dictionary<string, string>> dictList = new List<Dictionary<string, string>>();
        if (weaponList == null) return dictList;

        foreach (var weapon in weaponList)
        {
            Dictionary<string, string> row = new Dictionary<string, string>();

            // TODO: [Add Header-Weapon] 새로운 필드가 추가되면 여기에 매핑 로직을 추가하세요. {String 변환}
            // 예: row["NewHeader"] = weapon.NewField.ToString();
            row["ID"] = weapon.ID.ToString();
            row["Weapon_Name"] = weapon.Weapon_Name ?? "";
            row["Weapon_Info"] = weapon.Weapon_Info ?? "";
            
            row["Weapon_Category"] = weapon.Weapon_Category ?? "";
            row["Weapon_Subcategory"] = weapon.Weapon_Subcategory ?? "";
            row["Weapon_Base_Price"] = weapon.Weapon_Base_Price.ToString();
            row["Weapon_Rarity"] = weapon.Weapon_Rarity.ToString();
            row["Weapon_Attack_Multiplier"] = weapon.Weapon_Attack_Multiplier.ToString();
            row["Weapon_Attack_Speed_Multiplier"] = weapon.Weapon_Attack_Speed_Multiplier.ToString();
            row["Weapon_Range_Multiplier"] = weapon.Weapon_Range_Multiplier.ToString();
            row["Weapon_Effect"] = weapon.Weapon_Effect ?? "";

            dictList.Add(row);
        }
        return dictList;
    }
    
    /// <summary>
    /// ItemData 리스트를 List<Dictionary<string, string>> 형태로 변환합니다 (CSV Export).
    /// </summary>
    public static List<Dictionary<string, string>> MapItemDataListToDictList(List<ItemData> itemList)
    {
        List<Dictionary<string, string>> dictList = new List<Dictionary<string, string>>();
        if (itemList == null) return dictList;

        foreach (var item in itemList)
        {
            Dictionary<string, string> row = new Dictionary<string, string>();

            // TODO: [Add Header-Item] 새로운 필드가 추가되면 여기에 매핑 로직을 추가하세요. {String 변환}
            // 예: row["NewHeader"] = item.NewField.ToString();
            row["ID"] = item.ID.ToString();
            row["Item_Name"] = item.Item_Name ?? "";
            row["Item_Info"] = item.Item_Info ?? "";
            
            row["Item_Base_Price"] = item.Item_Base_Price.ToString();
            row["Item_Rarity"] = item.Item_Rarity.ToString();
            row["Item_Stat"] = item.Item_Stat ?? "";
            row["Item_Effect"] = item.Item_Effect ?? "";

            dictList.Add(row);
        }
        return dictList;
    }
    
    /// <summary>
    /// CharacterData 리스트를 List<Dictionary<string, string>> 형태로 변환합니다 (CSV Export).
    /// </summary>
    public static List<Dictionary<string, string>> MapCharacterDataListToDictList(List<CharacterData> characterList)
    {
        List<Dictionary<string, string>> dictList = new List<Dictionary<string, string>>();
        if (characterList == null) return dictList;

        foreach (var character in characterList)
        {
            Dictionary<string, string> row = new Dictionary<string, string>();

            // TODO: [Add Header-Character] 새로운 필드가 추가되면 여기에 매핑 로직을 추가하세요. {String 변환}
            // 예: row["NewHeader"] = character.NewField.ToString();
            row["ID"] = character.ID.ToString();
            row["Character_Name"] = character.Character_Name ?? "";
            row["Character_Info"] = character.Character_Info ?? "";
            
            row["Character_Health"] = character.Character_Health.ToString();
            row["Character_Move_Speed"] = character.Character_Move_Speed.ToString();
            row["Character_Attack_Speed"] = character.Character_Attack_Speed.ToString();
            row["Character_Attack_Power"] = character.Character_Attack_Power.ToString();
            row["Character_Range"] = character.Character_Range.ToString();
            row["Character_Default_Weapon"] = character.Character_Default_Weapon ?? "";

            dictList.Add(row);
        }
        return dictList;
    }

    /// <summary>
    /// EnemyData 리스트를 List<Dictionary<string, string>> 형태로 변환합니다 (CSV Export).
    /// </summary>
    public static List<Dictionary<string, string>> MapEnemyDataListToDictList(List<EnemyData> enemyList)
    {
         List<Dictionary<string, string>> dictList = new List<Dictionary<string, string>>();
         if (enemyList == null) return dictList;

         foreach (var enemy in enemyList)
         {
              Dictionary<string, string> row = new Dictionary<string, string>();
              // TODO: [Add Header-Enemy] 새로운 필드가 추가되면 여기에 매핑 로직을 추가하세요. {String 변환}
              row["ID"] = enemy.ID.ToString();
              row["Enemy_Name"] = enemy.Enemy_Name ?? "";
              row["Enemy_Info"] = enemy.Enemy_Info ?? "";
              
              row["Enemy_Rarity"] = enemy.Enemy_Rarity.ToString();
              row["Enemy_Price"] = enemy.Enemy_Price.ToString();
              row["Enemy_Type"] = enemy.Enemy_Type ?? "";
              row["Enemy_Trait"] = enemy.Enemy_Trait ?? "";
              row["Enemy_Effect"] = enemy.Enemy_Effect.ToString();
              row["Enemy_Health"] = enemy.Enemy_Health.ToString();
              row["Enemy_Move_Speed"] = enemy.Enemy_Move_Speed.ToString();
              row["Enemy_Attack_Power"] = enemy.Enemy_Attack_Power.ToString();
              row["Enemy_Respawn_Interval"] = enemy.Enemy_Respawn_Interval.ToString();
              row["Enemy_Gold_Drop"] = enemy.Enemy_Gold_Drop.ToString();
              row["Enemy_Two_Star_Effect"] = enemy.Enemy_Two_Star_Effect ?? "";
              row["Enemy_Three_Star_Effect"] = enemy.Enemy_Three_Star_Effect ?? "";
              
              dictList.Add(row);
         }
         return dictList;
    }
    
    /// <summary>
    /// BossData 리스트를 List<Dictionary<string, string>> 형태로 변환합니다 (CSV Export).
    /// </summary>
    public static List<Dictionary<string, string>> MapBossDataListToDictList(List<BossData> bossList)
    {
        List<Dictionary<string, string>> dictList = new List<Dictionary<string, string>>();
        if (bossList == null) return dictList;

        foreach (var boss in bossList)
        {
            Dictionary<string, string> row = new Dictionary<string, string>();
            // TODO: [Add Header-Boss] 새로운 필드가 추가되면 여기에 매핑 로직을 추가하세요. {String 변환}
            row["ID"] = boss.ID.ToString();
            row["Boss_Name"] = boss.Boss_Name ?? "";
            row["Boss_Info"] = boss.Boss_Info ?? "";
            
            row["Boss_Health"] = boss.Boss_Health.ToString();
            row["Boss_Move_Speed"] = boss.Boss_Move_Speed.ToString();
            row["Boss_Attack_Power"] = boss.Boss_Attack_Power.ToString();
            row["Boss_Effect"] = boss.Boss_Effect ?? "";
              
            dictList.Add(row);
        }
        return dictList;
    }
    
    /// <summary>
    /// SynergyData 리스트를 List<Dictionary<string, string>> 형태로 변환합니다 (CSV Export).
    /// </summary>
    public static List<Dictionary<string, string>> MapSynergyDataListToDictList(List<SynergyData> synergyList)
    {
        List<Dictionary<string, string>> dictList = new List<Dictionary<string, string>>();
        if (synergyList == null) return dictList;

        foreach (var synergy in synergyList)
        {
            Dictionary<string, string> row = new Dictionary<string, string>();
            // TODO: [Add Header-Synergy] 새로운 필드가 추가되면 여기에 매핑 로직을 추가하세요. {String 변환}
            row["ID"] = synergy.ID.ToString();
            row["Synergy_Name"] = synergy.Synergy_Name ?? "";
            row["Synergy_Info"] = synergy.Synergy_Info ?? "";
              
            row["Synergy_Unit_Count"] = synergy.Synergy_Unit_Count.ToString();
            row["Synergy_Effect_On_Enemy"] = synergy.Synergy_Effect_On_Enemy ?? "";
            row["Synergy_Effect_On_Player"] = synergy.Synergy_Effect_On_Player ?? "";
            		
            dictList.Add(row);
        }
        return dictList;
    }
    
    /// <summary>
    /// AchievementData 리스트를 List&lt;Dictionary&lt;string, string&gt;&gt; 형태로 변환합니다 (CSV Export).
    /// </summary>
    /// <param name="achievementList">AchievementData 리스트</param>
    /// <returns>CSV 저장용 Dictionary 리스트</returns>
    public static List<Dictionary<string, string>> MapAchievementDataListToDictList(List<AchievementData> achievementList)
    {
        List<Dictionary<string, string>> dictList = new List<Dictionary<string, string>>();
        if (achievementList == null) return dictList;

        foreach (var achievement in achievementList)
        {
            Dictionary<string, string> row = new Dictionary<string, string>();

            // TODO: [Add Header-Achievement] 새로운 필드가 생기면 여기에 추가
            row["ID"] = achievement.ID.ToString();
            row["Achievement_name"] = achievement.Achievement_name ?? "";
            row["Description"] = achievement.Description ?? "";
            row["Type"] = achievement.Type.ToString();
            row["Goals"] = achievement.Goals.ToString();
            row["RewardType"] = achievement.RewardType.ToString();
            row["RewardValue"] = achievement.RewardValue.ToString();

            dictList.Add(row);
        }

        return dictList;
    }


    #endregion
}