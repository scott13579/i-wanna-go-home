using System;
using System.Collections.Generic;
using UnityEngine;
using System.Globalization; // CultureInfo 사용
using System.Linq; // List.Select, ToList 사용
using Utilities.Debug;

// 이 클래스는 CSV 파일의 Dictionary<string, string> 형태 데이터와
// 게임 내 데이터 클래스(WeaponData, ItemData, CharacterData, EnemyData, BossData, SynergyData 등) 리스트 형태 간의 변환을 담당합니다.
public static class CsvDataMapper
{
    // ========================================================================================
    // TODO: 새로운 CSV 헤더(컬럼) 추가/변경 시: Ctrl + F 키를 눌러 [Add Header-SheetName] 입력 후 찾아서 변경
    // ========================================================================================

    // ============== 저장 시 사용할 CSV 헤더 순서 정의 ==============
    #region CSV Headers for Export

    // TODO: [Add Header] 새로운 데이터 타입 또는 기존 타입에 필드가 추가되면 여기에 헤더를 정의하세요.
    // CsvWriter 사용 시 이 헤더 순서대로 컬럼이 작성됩니다.
    
    // TODO: [Add Header-Weapon] 
    public static readonly string[] WeaponDataHeaders = {
        "ID", "Weapon_Name", "Weapon_StarLevel", "Weapon_Info",
        "Weapon_Category", "Weapon_Subcategory", "Weapon_Base_Price", "Weapon_Rarity", "Weapon_Attack_Multiplier", "Weapon_Attack_Speed_Multiplier", "Weapon_Range_Multiplier",
        "Weapon_Effect", 
        // List 필드가 있다면 여기에 컬럼 이름 추가 예: "Weapon_Effects", "Weapon_CompatibleCharacterIDs"
    };

    // TODO: [Add Header-Item]
    public static readonly string[] ItemDataHeaders = {
        "ID", "Item_Name", "Item_Info",
        "Item_Base_Price", "Item_Rarity", "Item_Amount", "Item_Stat", 
        "Item_Effect"
        // List 필드가 있다면 여기에 컬럼 이름 추가 예: "Item_Tags"
    };

    // TODO: [Add Header-Character]
    public static readonly string[] CharacterDataHeaders = {
        "ID", "Character_Name", "Character_Info",
        "Character_Health", "Character_HP_Regeneration", "Character_Move_Speed", "Character_Attack_Speed", "Character_Attack_Power", "Character_Range",
        "Character_Default_Weapon_ID"
        // List 필드가 있다면 여기에 컬럼 이름 추가 예: "Character_Skills", "Character_Traits"
    };

    // TODO: [Add Header-Enemy]
    public static readonly string[] EnemyDataHeaders = {
        "ID", "Enemy_Name", "Enemy_StarLevel", "Enemy_HP_Regeneration", "Enemy_Info",
        "Enemy_Rarity", "Enemy_Price", "Enemy_Type", "Enemy_Trait", "Enemy_Effect", "Enemy_Health",
        "Enemy_Move_Speed", "Enemy_Attack_Power", "Enemy_Respawn_Interval", "Enemy_Gold_Drop",
        "Enemy_Two_Star_Effect", "Enemy_Three_Star_Effect"
        // List 필드가 있다면 여기에 컬럼 이름 추가 예: "Enemy_Abilities"
    };

    // TODO: [Add Header-Boss]
    public static readonly string[] BossDataHeaders = {
        "ID", "Boss_Name", "Boss_Info",
        "Boss_Health", "Boss_HP_Regeneration", "Boss_Move_Speed", "Boss_Attack_Power",
        "Boss_Effect"
        // List 필드가 있다면 여기에 컬럼 이름 추가 예: "Boss_Phases"
    };

    // TODO: [Add Header-Synergy]
    public static readonly string[] SynergyDataHeaders = {
        "ID", "Synergy_Type", "Synergy_Name", "Synergy_Info",
        "Synergy_Unit_Count", "Synergy_Level_Count",
        "Synergy_Effect_On_Enemy", "Synergy_Effect_On_Player"
        // List 필드가 있다면 여기에 컬럼 이름 추가 예: "Synergy_Units"
    };
    
    // TODO: [Add Header-Achievement]
    public static readonly string[] AchievementDataHeaders =
    {
        "ID", "Achievement_Name", "Achievement_Info", 
        "Achievement_Type", "Achievement_Goal", "Achievement_Reward_Type", "Achievement_Reward_Value"
        // List 필드가 있다면 여기에 컬럼 이름 추가 예: "Achievement_Units"
    };

    #endregion

    // ============== 공통 헬퍼 메서드: Dictionary 값 가져오기 및 안전한 파싱 ==============
    #region Header Parsing Methods (DebugUtility 사용)

    /// <summary>
    /// Dictionary에서 문자열 값을 안전하게 가져옵니다. 컬럼 없으면 빈 문자열 반환 및 DebugUtility 경고 기록.
    /// </summary>
    private static string GetStringValue(Dictionary<string, string> row, string headerName, string context = "")
    {
        if (row.TryGetValue(headerName, out string value))
        {
            return value ?? "";
        }
        else
        {
            LogQueueManager.LogBackgroundWarning($"'{headerName}' 컬럼 없음. 빈 문자열 처리.", context);
            return "";
        }
    }

    /// <summary>
    /// Dictionary에서 정수 값을 안전하게 가져와 파싱합니다. 컬럼 없거나 파싱 실패 시 기본값 반환 및 DebugUtility 경고 기록.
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
                LogQueueManager.LogBackgroundWarning($"'{headerName}' 값 '{value}' 정수 파싱 실패. 기본값 {defaultValue} 처리.", context);
                return defaultValue;
            }
        }
        else
        {
            LogQueueManager.LogBackgroundWarning($"'{headerName}' 컬럼 없음. 기본값 {defaultValue} 처리.", context);
            return defaultValue;
        }
    }

    /// <summary>
    /// Dictionary에서 Float 값을 안전하게 가져와 파싱합니다. 컬럼 없거나 파싱 실패 시 기본값 반환 및 DebugUtility 경고 기록.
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
                LogQueueManager.LogBackgroundWarning($"'{headerName}' 값 '{value}' Float 파싱 실패. 기본값 {defaultValue} 처리.", context);
                return defaultValue;
            }
        }
        else
        {
            LogQueueManager.LogBackgroundWarning($"'{headerName}' 컬럼 없음. 기본값 {defaultValue} 처리.", context);
            return defaultValue;
        }
    }

    /// <summary>
    /// Dictionary에서 bool 값을 안전하게 가져와 파싱합니다. 컬럼 없거나 파싱 실패 시 기본값 반환 및 DebugUtility 경고 기록.
    /// "true", "false" (대소문자 무관), "1", "0" 등을 인식합니다.
    /// </summary>
    private static bool GetBoolValue(Dictionary<string, string> row, string headerName, bool defaultValue = false, string context = "")
    {
        if (row.TryGetValue(headerName, out string value))
        {
            if (string.IsNullOrEmpty(value))
            {
                LogQueueManager.LogBackgroundWarning($"'{headerName}' 값이 비어 있음. 기본값 {defaultValue} 처리.", context);
                return defaultValue;
            }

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
                LogQueueManager.LogBackgroundWarning($"'{headerName}' 값 '{value}' bool 파싱 실패. 기본값 {defaultValue} 처리.", context);
                return defaultValue;
            }
        }
        else
        {
            LogQueueManager.LogBackgroundWarning($"'{headerName}' 컬럼 없음. 기본값 {defaultValue} 처리.", context);
            return defaultValue;
        }
    }

    /// <summary>
    /// Dictionary에서 Vector3 값을 안전하게 가져와 파싱합니다. 컬럼 없거나 파싱 실패 시 기본값 반환 및 DebugUtility 경고 기록.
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
                    LogQueueManager.LogBackgroundWarning($"'{headerName}' 값 '{value}' Vector3(x, y, z) 파싱 실패. 기본값 {defaultValue} 처리.", context);
                    return defaultValue;
                }
            }
            else
            {
                LogQueueManager.LogBackgroundWarning($"'{headerName}' 값 '{value}' Vector3 형식이 아님 ({parts.Length} 구성 요소). 기본값 {defaultValue} 처리.", context);
                return defaultValue;
            }
        }
        else
        {
            LogQueueManager.LogBackgroundWarning($"'{headerName}' 컬럼 없음. 기본값 {defaultValue} 처리.", context);
            return defaultValue;
        }
    }

    /// <summary>
    /// Dictionary에서 Enum 값을 안전하게 가져와 파싱합니다. 컬럼 없거나 파싱 실패 시 기본값 반환 및 DebugUtility 경고 기록.
    /// 값은 Enum 이름(문자열)과 일치해야 합니다 (대소문자 무관).
    /// </summary>
    /// <typeparam name="TEnum">파싱할 Enum 타입 (struct, Enum 제약조건).</typeparam>
    private static TEnum GetEnumValue<TEnum>(Dictionary<string, string> row, string headerName, TEnum defaultValue = default, string context = "")
        where TEnum : struct, Enum
    {
        if (row.TryGetValue(headerName, out string value) && !string.IsNullOrEmpty(value))
        {
            if (Enum.TryParse(value, true, out TEnum result))
            {
                return result;
            }
            else
            {
                LogQueueManager.LogBackgroundWarning($"'{headerName}' 컬럼의 값 '{value}'을(를) Enum '{typeof(TEnum).Name}'으로 파싱 실패. 기본값 '{defaultValue}' 처리.", context);
                return defaultValue;
            }
        }
        else
        {
            LogQueueManager.LogBackgroundWarning($"'{headerName}' 컬럼 없음 또는 값이 비어 있음. 기본값 '{defaultValue}' 처리.", context);
            return defaultValue;
        }
    }
    
    /// <summary>
    /// Dictionary에서 Enum Flag 값을 안전하게 가져와 파싱합니다.
    /// 값은 Enum 이름(문자열, 쉼표 구분 가능) 또는 정수 값과 일치해야 합니다.
    /// </summary>
    /// <typeparam name="TEnum">파싱할 [Flags] Enum 타입 (struct, Enum 제약조건).</typeparam>
    private static TEnum GetEnumFlagsValue<TEnum>(Dictionary<string, string> row, string headerName, TEnum defaultValue = default, string context = "")
        where TEnum : struct, Enum
    {
        if (row.TryGetValue(headerName, out string value) && !string.IsNullOrEmpty(value))
        {
            // Enum.TryParse는 [Flags] Enum의 정수 값이나 쉼표 구분 문자열도 파싱 시도합니다.
            if (Enum.TryParse(value, true, out TEnum result))
            {
                return result;
            }
            else
            {
                LogQueueManager.LogBackgroundWarning($"'{headerName}' 컬럼의 값 '{value}'을(를) Enum Flag '{typeof(TEnum).Name}'으로 파싱 실패. 기본값 '{defaultValue}' 처리.", context);
                return defaultValue;
            }
        }
        else
        {
            LogQueueManager.LogBackgroundWarning($"'{headerName}' 컬럼 없음 또는 값이 비어 있음. 기본값 '{defaultValue}' 처리.", context);
            return defaultValue;
        }
    }

    /// <summary>
    /// Dictionary에서 구분자로 구분된 문자열 리스트를 안전하게 가져와 파싱합니다.
    /// 컬럼이 없거나 파싱 실패 시 빈 리스트 반환 및 DebugUtility 경고 기록 (선택 사항).
    /// </summary>
    /// <param name="delimiter">값을 구분하는 문자 (기본값: 쉼표 ',').</param>
    private static List<string> GetStringListValue(Dictionary<string, string> row, string headerName, char delimiter = ',', string context = "")
    {
        List<string> resultList = new List<string>();
        if (row.TryGetValue(headerName, out string value) && !string.IsNullOrEmpty(value))
        {
            string[] parts = value.Split(delimiter);
            foreach (var part in parts)
            {
                resultList.Add(part.Trim());
            }
        }
        else
        {
            // DebugUtility.LogBackgroundWarning($"'{headerName}' 컬럼 없음 또는 비어 있음. 빈 리스트 처리.", context);
        }
        return resultList;
    }

    /// <summary>
    /// Dictionary에서 구분자로 구분된 정수 리스트를 안전하게 가져와 파싱합니다.
    /// 컬럼이 없거나 개별 파싱 실패 시 해당 값은 무시하고 DebugUtility 경고 기록.
    /// </summary>
    /// <param name="delimiter">값을 구분하는 문자 (기본값: 쉼표 ',').</param>
    private static List<int> GetIntListValue(Dictionary<string, string> row, string headerName, char delimiter = ',', string context = "")
    {
        List<int> resultList = new List<int>();
        if (row.TryGetValue(headerName, out string value) && !string.IsNullOrEmpty(value))
        {
            string[] parts = value.Split(delimiter);
            foreach (var part in parts)
            {
                 string trimmedPart = part.Trim();
                if (int.TryParse(trimmedPart, NumberStyles.Integer, CultureInfo.InvariantCulture, out int intValue))
                {
                    resultList.Add(intValue);
                }
                else if (!string.IsNullOrEmpty(trimmedPart))
                {
                    LogQueueManager.LogBackgroundWarning($"'{headerName}' 리스트 파싱 중 개별 값 '{trimmedPart}' 정수 파싱 실패. 해당 값 무시.", context);
                }
            }
        }
        else
        {
            // DebugUtility.LogBackgroundWarning($"'{headerName}' 컬럼 없음 또는 비어 있음. 빈 정수 리스트 처리.", context);
        }
        return resultList;
    }

    /// <summary>
    /// Dictionary에서 구분자로 구분된 Float 리스트를 안전하게 가져와 파싱합니다.
    /// 컬럼 없거나 개별 파싱 실패 시 해당 값은 무시하고 DebugUtility 경고 기록.
    /// </summary>
    /// <param name="delimiter">값을 구분하는 문자 (기본값: 쉼표 ',').</param>
    private static List<float> GetFloatListValue(Dictionary<string, string> row, string headerName, char delimiter = ',', string context = "")
    {
        List<float> resultList = new List<float>();
        if (row.TryGetValue(headerName, out string value) && !string.IsNullOrEmpty(value))
        {
            string[] parts = value.Split(delimiter);
            foreach (var part in parts)
            {
                string trimmedPart = part.Trim();
                if (float.TryParse(trimmedPart, NumberStyles.Float, CultureInfo.InvariantCulture, out float floatValue))
                {
                    resultList.Add(floatValue);
                }
                else if (!string.IsNullOrEmpty(trimmedPart))
                {
                    LogQueueManager.LogBackgroundWarning($"'{headerName}' 리스트 파싱 중 개별 값 '{trimmedPart}' Float 파싱 실패. 해당 값 무시.", context);
                }
            }
        }
        else
        {
            // DebugUtility.LogBackgroundWarning($"'{headerName}' 컬럼 없음 또는 비어 있음. 빈 Float 리스트 처리.", context);
        }
        return resultList;
    }

    /// <summary>
    /// Dictionary에서 구분자로 구분된 Bool 리스트를 안전하게 가져와 파싱합니다.
    /// 컬럼 없거나 개별 파싱 실패 시 해당 값은 무시하고 DebugUtility 경고 기록.
    /// "true", "false", "1", "0" 등을 인식합니다 (대소문자 무관).
    /// </summary>
    /// <param name="delimiter">값을 구분하는 문자 (기본값: 쉼표 ',').</param>
    private static List<bool> GetBoolListValue(Dictionary<string, string> row, string headerName, char delimiter = ',', string context = "")
    {
        List<bool> resultList = new List<bool>();
        if (row.TryGetValue(headerName, out string value) && !string.IsNullOrEmpty(value))
        {
            string[] parts = value.Split(delimiter);
            foreach (var part in parts)
            {
                string trimmedPart = part.Trim().ToLower();
                if (trimmedPart == "true" || trimmedPart == "1")
                {
                    resultList.Add(true);
                }
                else if (trimmedPart == "false" || trimmedPart == "0")
                {
                    resultList.Add(false);
                }
                else if (!string.IsNullOrEmpty(trimmedPart))
                {
                    LogQueueManager.LogBackgroundWarning($"'{headerName}' 리스트 파싱 중 개별 값 '{trimmedPart}' Bool 파싱 실패. 해당 값 무시.", context);
                }
            }
        }
        else
        {
            // DebugUtility.LogBackgroundWarning($"'{headerName}' 컬럼 없음 또는 비어 있음. 빈 Bool 리스트 처리.", context);
        }
        return resultList;
    }

    /// <summary>
    /// Dictionary에서 구분자로 구분된 Vector3 리스트를 안전하게 가져와 파싱합니다.
    /// 컬럼 없거나 개별 파싱 실패 시 해당 값은 무시하고 DebugUtility 경고 기록.
    /// 예시 입력 형식: "(x, y, z);(x, y, z)" 또는 "x,y,z;x,y,z". 리스트 구분자는 기본적으로 세미콜론입니다.
    /// </summary>
    /// <param name="listDelimiter">Vector3 문자열들을 구분하는 문자 (기본값: 세미콜론 ';').</param>
    /// <param name="componentDelimiter">Vector3 문자열 내 x,y,z 컴포넌트를 구분하는 문자 (기본값: 쉼표 ',').</param>
    private static List<Vector3> GetVector3ListValue(Dictionary<string, string> row, string headerName, char listDelimiter = ';', char componentDelimiter = ',', string context = "")
    {
        List<Vector3> resultList = new List<Vector3>();
        if (row.TryGetValue(headerName, out string value) && !string.IsNullOrEmpty(value))
        {
            string[] vectorStrings = value.Split(listDelimiter);
            foreach (var vecStr in vectorStrings)
            {
                string trimmedVecStr = vecStr.Trim();
                if (string.IsNullOrEmpty(trimmedVecStr)) continue;

                string cleanedVecStr = trimmedVecStr.Trim('(', ')', '{', '}').Trim();
                string[] parts = cleanedVecStr.Split(componentDelimiter);

                if (parts.Length == 3)
                {
                    if (float.TryParse(parts[0].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float x) &&
                        float.TryParse(parts[1].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float y) &&
                        float.TryParse(parts[2].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float z))
                    {
                        resultList.Add(new Vector3(x, y, z));
                    }
                    else
                    {
                        LogQueueManager.LogBackgroundWarning($"'{headerName}' 리스트 파싱 중 개별 Vector3 값 '{trimmedVecStr}' 파싱 실패 (컴포넌트 오류). 해당 값 무시.", context);
                    }
                }
                else
                {
                    LogQueueManager.LogBackgroundWarning($"'{headerName}' 리스트 파싱 중 개별 Vector3 값 '{trimmedVecStr}' 형식이 올바르지 않음 ({parts.Length} 컴포넌트). 해당 값 무시.", context);
                }
            }
        }
        else
        {
            // DebugUtility.LogBackgroundWarning($"'{headerName}' 컬럼 없음 또는 비어 있음. 빈 Vector3 리스트 처리.", context);
        }
        return resultList;
    }

    /// <summary>
    /// Dictionary에서 구분자로 구분된 Enum 리스트를 안전하게 가져와 파싱합니다.
    /// 컬럼 없거나 개별 파싱 실패 시 해당 값은 무시하고 DebugUtility 경고 기록.
    /// 값은 Enum 이름(문자열)과 일치해야 합니다 (대소문자 무관).
    /// </summary>
    /// <typeparam name="TEnum">파싱할 Enum 타입 (struct, Enum 제약조건).</typeparam>
    /// <param name="delimiter">값을 구분하는 문자 (기본값: 쉼표 ',').</param>
    private static List<TEnum> GetEnumListValue<TEnum>(Dictionary<string, string> row, string headerName, char delimiter = ',', string context = "")
        where TEnum : struct, Enum
    {
        List<TEnum> resultList = new List<TEnum>();
        if (row.TryGetValue(headerName, out string value) && !string.IsNullOrEmpty(value))
        {
            string[] parts = value.Split(delimiter);
            foreach (var part in parts)
            {
                string trimmedPart = part.Trim();
                if (string.IsNullOrEmpty(trimmedPart)) continue;

                if (Enum.TryParse(trimmedPart, true, out TEnum enumValue))
                {
                    resultList.Add(enumValue);
                }
                else
                {
                    LogQueueManager.LogBackgroundWarning($"'{headerName}' 리스트 파싱 중 개별 값 '{trimmedPart}' Enum '{typeof(TEnum).Name}' 파싱 실패. 해당 값 무시.", context);
                }
            }
        }
        else
        {
            // DebugUtility.LogBackgroundWarning($"'{headerName}' 컬럼 없음 또는 비어 있음. 빈 Enum 리스트 처리.", context);
        }
        return resultList;
    }

    #endregion // Header Parsing Methods 끝
    
    
    // ============== 특정 데이터 타입 매핑 메서드 (Import용: Dict -> Class) ==============
    // Dictionary<string, string> 리스트를 각 데이터 클래스 리스트로 변환
    // DebugUtility 사용
    #region Import용 (CSV -> Class 리스트 변환) (DebugUtility 사용)

    /// <summary>
    /// List<Dictionary<string, string>> 형태의 CSV 데이터를 WeaponData 리스트로 변환합니다 (CSV Import).
    /// 헬퍼 메서드를 사용하여 안전하게 파싱하고, ID 중복을 제거합니다. DebugUtility 경고 기록.
    /// </summary>
    public static List<WeaponData> MapDictListToWeaponDataList(List<Dictionary<string, string>> csvData)
    {
        List<WeaponData> weaponList = new List<WeaponData>();
        if (csvData == null || csvData.Count == 0) return weaponList;

        HashSet<int> seenIds = new HashSet<int>();
        int duplicateCount = 0;

        for (int i = 0; i < csvData.Count; i++)
        {
            var row = csvData[i];
            string context = $"CsvDataMapper:WeaponData Row {i + 1}";

            // TODO: [Add Header-Weapon] 
            WeaponData weapon = new WeaponData
            {
                ID = GetIntValue(row, "ID", context: context),
                Weapon_Name = GetStringValue(row, "Weapon_Name", context: context),
                Weapon_StarLevel = GetIntValue(row, "StarLevel", context: context),
                Weapon_Info = GetStringValue(row, "Weapon_Info", context: context),

                Weapon_Category = GetStringValue(row, "Weapon_Category", context: context),
                Weapon_Subcategory = GetStringValue(row, "Weapon_Subcategory", context: context),
                Weapon_Base_Price = GetFloatValue(row, "Weapon_Base_Price", context: context),
                Weapon_Rarity = GetIntValue(row, "Weapon_Rarity", context: context),
                Weapon_Attack_Multiplier = GetFloatValue(row, "Weapon_Attack_Multiplier", context: context),
                Weapon_Attack_Speed_Multiplier = GetFloatValue(row, "Weapon_Attack_Speed_Multiplier", context: context),
                Weapon_Range_Multiplier = GetFloatValue(row, "Weapon_Range_Multiplier", context: context),
                Weapon_Effect = GetStringValue(row, "Weapon_Effect", context: context)

                // List 필드가 있다면 여기서 Get...!ListValue 사용 예:
                // public List<string> Effects; 필드가 WeaponData에 있을 경우
                // Effects = GetStringListValue(row, "Weapon_Effects", ';', context: context),
            };

            // --- ID 유효성 및 중복 체크 ---
            if (weapon.ID > 0)
            {
                if (!seenIds.Add(weapon.ID))
                {
                    duplicateCount++;
                    LogQueueManager.LogBackgroundWarning($"중복 ID 발견 (스킵). ID: {weapon.ID}.", context);
                }
                else
                {
                    weaponList.Add(weapon);
                }
            }
            else
            {
                LogQueueManager.LogBackgroundWarning($"ID 유효하지 않은 행 스킵. ID: {weapon.ID}. ID는 0보다 커야 합니다.", context);
            }
        }
        if (duplicateCount > 0)
        {
            LogQueueManager.LogBackgroundWarning($"총 {duplicateCount}개의 중복 ID 항목이 스킵되었습니다.", "CsvDataMapper:WeaponData Summary");
        }
        return weaponList;
    }

    /// <summary>
    /// List<Dictionary<string, string>> 형태의 CSV 데이터를 ItemData 리스트로 변환합니다 (CSV Import).
    /// 헬퍼 메서드를 사용하여 안전하게 파싱하고, ID 중복을 제거합니다. DebugUtility 경고 기록.
    /// </summary>
    public static List<ItemData> MapDictListToItemDataList(List<Dictionary<string, string>> csvData)
    {
        List<ItemData> itemList = new List<ItemData>();
        if (csvData == null || csvData.Count == 0) return itemList;

        HashSet<int> seenIds = new HashSet<int>();
        int duplicateCount = 0;

        for (int i = 0; i < csvData.Count; i++)
        {
            var row = csvData[i];
            string context = $"CsvDataMapper:ItemData Row {i + 1}";

            // TODO: [Add Header-Item] 
            ItemData item = new ItemData
            {
                ID = GetIntValue(row, "ID", context: context),
                Item_Name = GetStringValue(row, "Item_Name", context: context),
                Item_Info = GetStringValue(row, "Item_Info", context: context),

                Item_Base_Price = GetFloatValue(row, "Item_Base_Price", context: context),
                Item_Rarity = GetIntValue(row, "Item_Rarity", context: context),
                Item_Amount = GetIntValue(row, "Item_Amount", context: context),
                Item_Stat = GetStringValue(row, "Item_Stat", context: context),
                Item_Effect = GetStringValue(row, "Item_Effect", context: context)

                // List 필드가 있다면 여기서 Get...!ListValue 사용
            };

            // --- ID 유효성 및 중복 체크 ---
            if (item.ID > 0)
            {
                if (!seenIds.Add(item.ID))
                {
                    duplicateCount++;
                    LogQueueManager.LogBackgroundWarning($"중복 ID 발견 (스킵). ID: {item.ID}.", context);
                }
                else
                {
                    itemList.Add(item);
                }
            }
            else
            {
                LogQueueManager.LogBackgroundWarning($"ID 유효하지 않은 행 스킵. ID: {item.ID}. ID는 0보다 커야 합니다.", context);
            }
        }
        if (duplicateCount > 0)
        {
            LogQueueManager.LogBackgroundWarning($"총 {duplicateCount}개의 중복 ID 항목이 스킵되었습니다.", "CsvDataMapper:ItemData Summary");
        }
        return itemList;
    }

    /// <summary>
    /// List<Dictionary<string, string>> 형태의 CSV 데이터를 CharacterData 리스트로 변환합니다 (CSV Import).
    /// 헬퍼 메서드를 사용하여 안전하게 파싱하고, ID 중복을 제거합니다. DebugUtility 경고 기록.
    /// </summary>
    public static List<CharacterData> MapDictListToCharacterDataList(List<Dictionary<string, string>> csvData)
    {
        List<CharacterData> characterList = new List<CharacterData>();
        if (csvData == null || csvData.Count == 0) return characterList;

        HashSet<int> seenIds = new HashSet<int>();
        int duplicateCount = 0;

        for (int i = 0; i < csvData.Count; i++)
        {
            var row = csvData[i];
            string context = $"CsvDataMapper:CharacterData Row {i + 1}";

            // TODO: [Add Header-Character] 
            CharacterData character = new CharacterData
            {
                ID = GetIntValue(row, "ID", context: context),
                Character_Name = GetStringValue(row, "Character_Name", context: context),
                Character_Info = GetStringValue(row, "Character_Info", context: context),

                Character_Health = GetFloatValue(row, "Character_Health", context: context),
                Character_HP_Regeneration = GetFloatValue(row, "Character_HP_Regeneration", context: context),
                Character_Move_Speed = GetFloatValue(row, "Character_Move_Speed", context: context),
                Character_Attack_Speed = GetFloatValue(row, "Character_Attack_Speed", context: context),
                Character_Attack_Power = GetFloatValue(row, "Character_Attack_Power", context: context),
                Character_Range = GetFloatValue(row, "Character_Range", context: context),
                Character_Default_Weapon_ID = GetIntValue(row, "Character_Default_Weapon_ID", context: context)

                // List 필드가 있다면 여기서 Get...!ListValue 사용
                // Enum 필드가 있다면 여기서 GetEnumValue 사용 예:
                // public ECharacterType Character_Type; 필드가 있을 경우
                // Character_Type = GetEnumValue<ECharacterType>(row, "Character_Type", defaultValue: ECharacterType.None, context: context),
            };

            // --- ID 유효성 및 중복 체크 ---
            if (character.ID > 0)
            {
                if (!seenIds.Add(character.ID))
                {
                    duplicateCount++;
                    LogQueueManager.LogBackgroundWarning($"중복 ID 발견 (스킵). ID: {character.ID}.", context);
                }
                else
                {
                    characterList.Add(character);
                }
            }
            else
            {
                LogQueueManager.LogBackgroundWarning($"ID 유효하지 않은 행 스킵. ID: {character.ID}. ID는 0보다 커야 합니다.", context);
            }
        }
        if (duplicateCount > 0)
        {
            LogQueueManager.LogBackgroundWarning($"총 {duplicateCount}개의 중복 ID 항목이 스킵되었습니다.", "CsvDataMapper:CharacterData Summary");
        }
        return characterList;
    }

    /// <summary>
    /// List<Dictionary<string, string>> 형태의 CSV 데이터를 EnemyData 리스트로 변환합니다 (CSV Import).
    /// 헬퍼 메서드를 사용하여 안전하게 파싱하고, ID 중복을 제거합니다. DebugUtility 경고 기록.
    /// </summary>
    public static List<EnemyData> MapDictListToEnemyDataList(List<Dictionary<string, string>> csvData)
    {
        List<EnemyData> enemyList = new List<EnemyData>();
        if (csvData == null || csvData.Count == 0) return enemyList;

        HashSet<int> seenIds = new HashSet<int>();
        int duplicateCount = 0;

        for (int i = 0; i < csvData.Count; i++)
        {
            var row = csvData[i];
            string context = $"CsvDataMapper:EnemyData Row {i + 1}";

            // TODO: [Add Header-Enemy]
            EnemyData enemy = new EnemyData
            {
                ID = GetIntValue(row, "ID", context: context),
                Enemy_Name = GetStringValue(row, "Enemy_Name", context: context),
                Enemy_StarLevel = GetIntValue(row, "Enemy_StarLevel", context: context),
                Enemy_HP_Regeneration = GetFloatValue(row, "Enemy_HP_Regeneration", context: context),
                Enemy_Info = GetStringValue(row, "Enemy_Info", context: context),

                Enemy_Rarity = GetIntValue(row, "Enemy_Rarity", context: context),
                Enemy_Price = GetFloatValue(row, "Enemy_Price", context: context),
                Enemy_Type = GetStringValue(row, "Enemy_Type", context: context),
                Enemy_Trait = GetStringValue(row, "Enemy_Trait", context: context),
                Enemy_Effect = GetBoolValue(row, "Enemy_Effect", context: context),
                Enemy_Health = GetFloatValue(row, "Enemy_Health", context: context),
                Enemy_Move_Speed = GetFloatValue(row, "Enemy_Move_Speed", context: context),
                Enemy_Attack_Power = GetFloatValue(row, "Enemy_Attack_Power", context: context),
                Enemy_Respawn_Interval = GetFloatValue(row, "Enemy_Respawn_Interval", context: context),
                Enemy_Gold_Drop = GetFloatValue(row, "Enemy_Gold_Drop", context: context),
                Enemy_Two_Star_Effect = GetStringValue(row, "Enemy_Two_Star_Effect", context: context),
                Enemy_Three_Star_Effect = GetStringValue(row, "Enemy_Three_Star_Effect", context: context)

                // List 필드가 있다면 여기서 Get...!ListValue 사용
                // Enum 필드가 있다면 여기서 GetEnumValue 사용
            };

            // --- ID 유효성 및 중복 체크 ---
            if (enemy.ID > 0)
            {
                if (!seenIds.Add(enemy.ID))
                {
                    duplicateCount++;
                    LogQueueManager.LogBackgroundWarning($"중복 ID 발견 (스킵). ID: {enemy.ID}.", context);
                }
                else
                {
                    enemyList.Add(enemy);
                }
            }
            else
            {
                LogQueueManager.LogBackgroundWarning($"ID 유효하지 않은 행 스킵. ID: {enemy.ID}. ID는 0보다 커야 합니다.", context);
            }
        }
        if (duplicateCount > 0)
        {
            LogQueueManager.LogBackgroundWarning($"총 {duplicateCount}개의 중복 ID 항목이 스킵되었습니다.", "CsvDataMapper:EnemyData Summary");
        }
        return enemyList;
    }

    /// <summary>
    /// List<Dictionary<string, string>> 형태의 CSV 데이터를 BossData 리스트로 변환합니다 (CSV Import).
    /// 헬퍼 메서드를 사용하여 안전하게 파싱하고, ID 중복을 제거합니다. DebugUtility 경고 기록.
    /// </summary>
    public static List<BossData> MapDictListToBossDataList(List<Dictionary<string, string>> csvData)
    {
        List<BossData> bossList = new List<BossData>();
        if (csvData == null || csvData.Count == 0) return bossList;

        HashSet<int> seenIds = new HashSet<int>();
        int duplicateCount = 0;

        for (int i = 0; i < csvData.Count; i++)
        {
            var row = csvData[i];
            string context = $"CsvDataMapper:BossData Row {i + 1}";

            // TODO: [Add Header-Boss] 
            BossData boss = new BossData
            {
                ID = GetIntValue(row, "ID", context: context),
                Boss_Name = GetStringValue(row, "Boss_Name", context: context),
                Boss_Info = GetStringValue(row, "Boss_Info", context: context),

                Boss_Health = GetFloatValue(row, "Boss_Health", context: context),
                Boss_HP_Regeneration = GetFloatValue(row, "Boss_HP_Regeneration", context: context),
                Boss_Move_Speed = GetFloatValue(row, "Boss_Move_Speed", context: context),
                Boss_Attack_Power = GetFloatValue(row, "Boss_Attack_Power", context: context),
                Boss_Effect = GetStringValue(row, "Boss_Effect", context: context)

                // List 필드가 있다면 여기서 Get...!ListValue 사용
                // Enum 필드가 있다면 여기서 GetEnumValue 사용
            };

            // --- ID 유효성 및 중복 체크 ---
            if (boss.ID > 0)
            {
                if (!seenIds.Add(boss.ID))
                {
                    duplicateCount++;
                    LogQueueManager.LogBackgroundWarning($"중복 ID 발견 (스킵). ID: {boss.ID}.", context);
                }
                else
                {
                    bossList.Add(boss);
                }
            }
            else
            {
                LogQueueManager.LogBackgroundWarning($"ID 유효하지 않은 행 스킵. ID: {boss.ID}. ID는 0보다 커야 합니다.", context);
            }
        }
        if (duplicateCount > 0)
        {
            LogQueueManager.LogBackgroundWarning($"총 {duplicateCount}개의 중복 ID 항목이 스킵되었습니다.", "CsvDataMapper:BossData Summary");
        }
        return bossList;
    }

    /// <summary>
    /// List<Dictionary<string, string>> 형태의 CSV 데이터를 SynergyData 리스트로 변환합니다 (CSV Import).
    /// 헬퍼 메서드를 사용하여 안전하게 파싱하고, ID 중복을 제거합니다. DebugUtility 경고 기록.
    /// </summary>
    public static List<SynergyData> MapDictListToSynergyDataList(List<Dictionary<string, string>> csvData)
    {
        List<SynergyData> synergyList = new List<SynergyData>();
        if (csvData == null || csvData.Count == 0) return synergyList;

        HashSet<int> seenIds = new HashSet<int>();
        int duplicateCount = 0;

        for (int i = 0; i < csvData.Count; i++)
        {
            var row = csvData[i];
            string context = $"CsvDataMapper:SynergyData Row {i + 1}";

            // TODO: [Add Header-Synergy] 
            SynergyData synergy = new SynergyData
            {
                ID = GetIntValue(row, "ID", context: context),
                Synergy_Type = GetStringValue(row, "Synergy_Type", context: context),
                Synergy_Name = GetStringValue(row, "Synergy_Name", context: context),
                Synergy_Info = GetStringValue(row, "Synergy_Info", context: context),

                Synergy_Unit_Count = GetIntValue(row, "Synergy_Unit_Count", context: context),
                Synergy_Level_Count = GetIntValue(row, "Synergy_Level_Count", context: context),
                Synergy_Effect_On_Enemy = GetStringValue(row, "Synergy_Effect_On_Enemy", context: context),
                Synergy_Effect_On_Player = GetStringValue(row, "Synergy_Effect_On_Player", context: context)

                // List 필드가 있다면 여기서 Get...!ListValue 사용
                // Enum 필드가 있다면 여기서 GetEnumValue 사용
            };

            // --- ID 유효성 및 중복 체크 ---
            if (synergy.ID > 0)
            {
                if (!seenIds.Add(synergy.ID))
                {
                    duplicateCount++;
                    LogQueueManager.LogBackgroundWarning($"중복 ID 발견 (스킵). ID: {synergy.ID}.", context);
                }
                else
                {
                    synergyList.Add(synergy);
                }
            }
            else
            {
                LogQueueManager.LogBackgroundWarning($"ID 유효하지 않은 행 스킵. ID: {synergy.ID}. ID는 0보다 커야 합니다.", context);
            }
        }
        if (duplicateCount > 0)
        {
            LogQueueManager.LogBackgroundWarning($"총 {duplicateCount}개의 중복 ID 항목이 스킵되었습니다.", "CsvDataMapper:SynergyData Summary");
        }
        return synergyList;
    }
    
    /// <summary>
    /// List<Dictionary<string, string>> 형태의 CSV 데이터를 AchievementData 리스트로 변환합니다 (CSV Import).
    /// 헬퍼 메서드를 사용하여 안전하게 파싱하고, ID 중복을 제거합니다. DebugUtility 경고 기록.
    /// </summary>
    public static List<AchievementData> MapDictListToAchievementDataList(List<Dictionary<string, string>> csvData)
    {
        List<AchievementData> synergyList = new List<AchievementData>();
        if (csvData == null || csvData.Count == 0) return synergyList;

        HashSet<int> seenIds = new HashSet<int>();
        int duplicateCount = 0;

        for (int i = 0; i < csvData.Count; i++)
        {
            var row = csvData[i];
            string context = $"CsvDataMapper:AchievementData Row {i + 1}";

            // TODO: [Add Header-Achievement] 
            AchievementData synergy = new AchievementData
            {
                ID = GetIntValue(row, "ID", context: context),
                Achievement_Name = GetStringValue(row, "Achievement_Name", context: context),
                Achievement_Info = GetStringValue(row, "Achievement_Info", context: context),
                
                Achievement_Type = GetEnumValue<AchievementType>(row, "Achievement_Type", context: context),
                Achievement_Goal = GetFloatValue(row, "Achievement_Goal", context: context),
                Achievement_Reward_Type = GetEnumValue<AchievementRewardType>(row, "Achievement_Reward_Type", context: context),
                Achievement_Reward_Value = GetIntValue(row, "Achievement_Reward_Value", context: context)

                // List 필드가 있다면 여기서 Get...!ListValue 사용
                // Enum 필드가 있다면 여기서 GetEnumValue 사용
            };

            // --- ID 유효성 및 중복 체크 ---
            if (synergy.ID > 0)
            {
                if (!seenIds.Add(synergy.ID))
                {
                    duplicateCount++;
                    LogQueueManager.LogBackgroundWarning($"중복 ID 발견 (스킵). ID: {synergy.ID}.", context);
                }
                else
                {
                    synergyList.Add(synergy);
                }
            }
            else
            {
                LogQueueManager.LogBackgroundWarning($"ID 유효하지 않은 행 스킵. ID: {synergy.ID}. ID는 0보다 커야 합니다.", context);
            }
        }
        if (duplicateCount > 0)
        {
            LogQueueManager.LogBackgroundWarning($"총 {duplicateCount}개의 중복 ID 항목이 스킵되었습니다.", "CsvDataMapper:AchievementData Summary");
        }
        return synergyList;
    }

    #endregion // Import용 (CSV -> Class 리스트 변환) 끝


    // ============== Export 헬퍼 메서드: Class 필드 -> String 변환 ==============
    // 클래스의 리스트/배열 필드를 CSV 셀에 저장할 문자열로 변환합니다.
    #region Export Helper Methods

    /// <summary>
    /// 문자열 리스트를 지정된 구분자로 연결하여 하나의 문자열로 만듭니다 (CSV Export용).
    /// 리스트가 null이거나 비어있으면 빈 문자열을 반환합니다.
    /// </summary>
    /// <param name="delimiter">값을 구분하는 문자 (기본값: 쉼표 ',').</param>
    public static string JoinStringList(List<string> list, char delimiter = ',')
    {
        if (list == null || list.Count == 0)
        {
            return "";
        }
        return string.Join(delimiter, list);
    }

    /// <summary>
    /// 정수 리스트를 지정된 구분자로 연결하여 하나의 문자열로 만듭니다 (CSV Export용).
    /// 리스트가 null이거나 비어있으면 빈 문자열을 반환합니다.
    /// </summary>
    /// <param name="delimiter">값을 구분하는 문자 (기본값: 쉼표 ',').</param>
    public static string JoinIntList(List<int> list, char delimiter = ',')
    {
        if (list == null || list.Count == 0)
        {
            return "";
        }
        return string.Join(delimiter, list);
    }

    /// <summary>
    /// Float 리스트를 지정된 구분자로 연결하여 하나의 문자열로 만듭니다 (CSV Export용).
    /// 각 Float는 CultureInfo.InvariantCulture를 사용하여 포맷팅합니다.
    /// 리스트가 null이거나 비어있으면 빈 문자열을 반환합니다.
    /// </summary>
    /// <param name="delimiter">값을 구분하는 문자 (기본값: 쉼표 ',').</param>
    public static string JoinFloatList(List<float> list, char delimiter = ',')
    {
        if (list == null || list.Count == 0)
        {
            return "";
        }
        return string.Join(delimiter, list.Select(f => f.ToString(CultureInfo.InvariantCulture)));
    }

    /// <summary>
    /// Bool 리스트를 지정된 구분자로 연결하여 하나의 문자열로 만듭니다 (CSV Export용).
    /// 리스트가 null이거나 비어있으면 빈 문자열을 반환합니다.
    /// </summary>
    /// <param name="delimiter">값을 구분하는 문자 (기본값: 쉼표 ',').</param>
    public static string JoinBoolList(List<bool> list, char delimiter = ',')
    {
        if (list == null || list.Count == 0)
        {
            return "";
        }
        return string.Join(delimiter, list);
    }

    /// <summary>
    /// Vector3 리스트를 지정된 구분자로 연결하여 하나의 문자열로 만듭니다 (CSV Export용).
    /// 각 Vector3는 Vector3ToStringInvariantCulture 헬퍼를 사용하여 포맷팅합니다.
    /// 리스트가 null이거나 비어있으면 빈 문자열을 반환합니다.
    /// </summary>
    /// <param name="delimiter">Vector3 문자열들을 구분하는 문자 (기본값: 세미콜론 ';').</param>
    public static string JoinVector3List(List<Vector3> list, char delimiter = ';')
    {
        if (list == null || list.Count == 0)
        {
            return "";
        }
        return string.Join(delimiter, list.Select(Vector3ToStringInvariantCulture));
    }

    /// <summary>
    /// Vector3를 CultureInfo.InvariantCulture를 사용하여 "x, y, z" 형식의 문자열로 포맷팅합니다.
    /// </summary>
    private static string Vector3ToStringInvariantCulture(Vector3 vector)
    {
        return $"{vector.x.ToString(CultureInfo.InvariantCulture)},{vector.y.ToString(CultureInfo.InvariantCulture)},{vector.z.ToString(CultureInfo.InvariantCulture)}";
    }

    /// <summary>
    /// Enum Flag 값(이름)을 쉼표로 구분된 문자열로 만듭니다 (CSV Export용).
    /// </summary>
    /// <typeparam name="TEnum">변환할 [Flags] Enum 타입 (struct, Enum 제약조건).</typeparam>
    public static string JoinEnumFlags<TEnum>(TEnum flags)
        where TEnum : struct, Enum
    {
        return flags.ToString();
    }
    
    /// <summary>
    /// Enum 리스트를 지정된 구분자로 연결하여 하나의 문자열로 만듭니다 (CSV Export용).
    /// 리스트가 null이거나 비어있으면 빈 문자열을 반환합니다.
    /// </summary>
    /// <typeparam name="TEnum">조인할 Enum 타입 (struct, Enum 제약조건).</typeparam>
    /// <param name="delimiter">값을 구분하는 문자 (기본값: 쉼표 ',').</param>
    public static string JoinEnumList<TEnum>(List<TEnum> list, char delimiter = ',')
        where TEnum : struct, Enum
    {
        if (list == null || list.Count == 0)
        {
            return "";
        }
        return string.Join(delimiter, list);
    }

    #endregion // Export Helper Methods 끝


    // ============== 특정 데이터 타입 매핑 메서드 (Export용: Class -> Dict) ==============
    // 각 데이터 클래스 리스트를 Dictionary<string, string> 리스트로 변환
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
            Dictionary<string, string> row = new Dictionary<string, string>
            {
                // TODO: [Add Header-Weapon] 새로운 필드가 추가되면 여기에 매핑 로직을 추가하세요. {String 변환}
                // 예: ["NewHeader"] = weapon.NewField.ToString();
                ["ID"] = weapon.ID.ToString(),
                ["Weapon_Name"] = weapon.Weapon_Name ?? "",
                ["Weapon_StarLevel"] = weapon.Weapon_StarLevel.ToString(),
                ["Weapon_Info"] = weapon.Weapon_Info ?? "",

                ["Weapon_Category"] = weapon.Weapon_Category ?? "",
                ["Weapon_Subcategory"] = weapon.Weapon_Subcategory ?? "",
                ["Weapon_Base_Price"] = weapon.Weapon_Base_Price.ToString(CultureInfo.InvariantCulture),
                ["Weapon_Rarity"] = weapon.Weapon_Rarity.ToString(),
                ["Weapon_Attack_Multiplier"] = weapon.Weapon_Attack_Multiplier.ToString(CultureInfo.InvariantCulture),
                ["Weapon_Attack_Speed_Multiplier"] = weapon.Weapon_Attack_Speed_Multiplier.ToString(CultureInfo.InvariantCulture),
                ["Weapon_Range_Multiplier"] = weapon.Weapon_Range_Multiplier.ToString(CultureInfo.InvariantCulture),
                ["Weapon_Effect"] = weapon.Weapon_Effect ?? ""

                // List 필드가 있다면 여기서 Join...!List 사용 예:
                // public List<string> Effects; 필드가 WeaponData에 있을 경우
                // ["Weapon_Effects"] = JoinStringList(weapon.Effects, ';'), // 세미콜론으로 구분 예시
                // public List<int> CompatibleCharacterIDs; 필드가 WeaponData에 있을 경우
                // ["Weapon_CompatibleCharacterIDs"] = JoinIntList(weapon.CompatibleCharacterIDs, ','), // 쉼표로 구분 예시
            };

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
            Dictionary<string, string> row = new Dictionary<string, string>
            {
                // TODO: [Add Header-Item] 새로운 필드가 추가되면 여기에 매핑 로직을 추가하세요. {String 변환}
                // 예: ["NewHeader"] = item.NewField.ToString();
                ["ID"] = item.ID.ToString(),
                ["Item_Name"] = item.Item_Name ?? "",
                ["Item_Info"] = item.Item_Info ?? "",

                ["Item_Base_Price"] = item.Item_Base_Price.ToString(CultureInfo.InvariantCulture),
                ["Item_Rarity"] = item.Item_Rarity.ToString(),
                ["Item_Amount"] = item.Item_Amount.ToString(),
                ["Item_Stat"] = item.Item_Stat ?? "",
                ["Item_Effect"] = item.Item_Effect ?? ""

                // List 필드가 있다면 여기서 Join...!List 사용
            };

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
            Dictionary<string, string> row = new Dictionary<string, string>
            {
                // TODO: [Add Header-Character] 새로운 필드가 추가되면 여기에 매핑 로직을 추가하세요. {String 변환}
                // 예: ["NewHeader"] = character.NewField.ToString();
                ["ID"] = character.ID.ToString(),
                ["Character_Name"] = character.Character_Name ?? "",
                ["Character_Info"] = character.Character_Info ?? "",

                ["Character_Health"] = character.Character_Health.ToString(CultureInfo.InvariantCulture),
                ["Character_HP_Regeneration"] = character.Character_HP_Regeneration.ToString(CultureInfo.InvariantCulture),
                ["Character_Move_Speed"] = character.Character_Move_Speed.ToString(CultureInfo.InvariantCulture),
                ["Character_Attack_Speed"] = character.Character_Attack_Speed.ToString(CultureInfo.InvariantCulture),
                ["Character_Attack_Power"] = character.Character_Attack_Power.ToString(CultureInfo.InvariantCulture),
                ["Character_Range"] = character.Character_Range.ToString(CultureInfo.InvariantCulture),
                ["Character_Default_Weapon_ID"] = character.Character_Default_Weapon_ID.ToString()

                 // List 필드가 있다면 여기서 Join...!List 사용
                 // Enum 필드가 있다면 Enum.ToString() 사용
                 // 예: public ECharacterType Character_Type; 필드가 있을 경우
                 // ["Character_Type"] = character.Character_Type.ToString(),
            };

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
            Dictionary<string, string> row = new Dictionary<string, string>
            {
                // TODO: [Add Header-Enemy] 새로운 필드가 추가되면 여기에 매핑 로직을 추가하세요. {String 변환}
                ["ID"] = enemy.ID.ToString(),
                ["Enemy_Name"] = enemy.Enemy_Name ?? "",
                ["Enemy_StarLevel"] = enemy.Enemy_StarLevel.ToString(),
                ["Enemy_HP_Regeneration"] = enemy.Enemy_HP_Regeneration.ToString(CultureInfo.InvariantCulture),
                ["Enemy_Info"] = enemy.Enemy_Info ?? "",

                ["Enemy_Rarity"] = enemy.Enemy_Rarity.ToString(),
                ["Enemy_Price"] = enemy.Enemy_Price.ToString(CultureInfo.InvariantCulture),
                ["Enemy_Type"] = enemy.Enemy_Type ?? "",
                ["Enemy_Trait"] = enemy.Enemy_Trait ?? "",
                ["Enemy_Effect"] = enemy.Enemy_Effect.ToString(), // bool은 "True"/"False"로 변환
                ["Enemy_Health"] = enemy.Enemy_Health.ToString(CultureInfo.InvariantCulture),
                ["Enemy_Move_Speed"] = enemy.Enemy_Move_Speed.ToString(CultureInfo.InvariantCulture),
                ["Enemy_Attack_Power"] = enemy.Enemy_Attack_Power.ToString(CultureInfo.InvariantCulture),
                ["Enemy_Respawn_Interval"] = enemy.Enemy_Respawn_Interval.ToString(CultureInfo.InvariantCulture),
                ["Enemy_Gold_Drop"] = enemy.Enemy_Gold_Drop.ToString(CultureInfo.InvariantCulture),
                ["Enemy_Two_Star_Effect"] = enemy.Enemy_Two_Star_Effect ?? "",
                ["Enemy_Three_Star_Effect"] = enemy.Enemy_Three_Star_Effect ?? ""

                // List 필드가 있다면 여기서 Join...!List 사용
                // Enum 필드가 있다면 Enum.ToString() 사용
            };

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
            Dictionary<string, string> row = new Dictionary<string, string>
            {
                // TODO: [Add Header-Boss] 새로운 필드가 추가되면 여기에 매핑 로직을 추가하세요. {String 변환}
                ["ID"] = boss.ID.ToString(),
                ["Boss_Name"] = boss.Boss_Name ?? "",
                ["Boss_Info"] = boss.Boss_Info ?? "",

                ["Boss_Health"] = boss.Boss_Health.ToString(CultureInfo.InvariantCulture),
                ["Boss_HP_Regeneration"] = boss.Boss_HP_Regeneration.ToString(CultureInfo.InvariantCulture),
                ["Boss_Move_Speed"] = boss.Boss_Move_Speed.ToString(CultureInfo.InvariantCulture),
                ["Boss_Attack_Power"] = boss.Boss_Attack_Power.ToString(CultureInfo.InvariantCulture),
                ["Boss_Effect"] = boss.Boss_Effect ?? ""

                 // List 필드가 있다면 여기서 Join...!List 사용
                 // Enum 필드가 있다면 Enum.ToString() 사용
            };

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
            Dictionary<string, string> row = new Dictionary<string, string>
            {
                // TODO: [Add Header-Synergy] 새로운 필드가 추가되면 여기에 매핑 로직을 추가하세요. {String 변환}
                ["ID"] = synergy.ID.ToString(),
                ["Synergy_Type"] = synergy.Synergy_Type ?? "",
                ["Synergy_Name"] = synergy.Synergy_Name ?? "",
                ["Synergy_Info"] = synergy.Synergy_Info ?? "",

                ["Synergy_Unit_Count"] = synergy.Synergy_Unit_Count.ToString(),
                ["Synergy_Level_Count"] = synergy.Synergy_Level_Count.ToString(),
                ["Synergy_Effect_On_Enemy"] = synergy.Synergy_Effect_On_Enemy ?? "",
                ["Synergy_Effect_On_Player"] = synergy.Synergy_Effect_On_Player ?? ""

                 // List 필드가 있다면 여기서 Join...!List 사용
                 // Enum 필드가 있다면 Enum.ToString() 사용
            };

            dictList.Add(row);
        }
        return dictList;
    }
    
    /// <summary>
    /// AchievementData 리스트를 List<Dictionary<string, string>> 형태로 변환합니다 (CSV Export).
    /// </summary>
    public static List<Dictionary<string, string>> MapAchievementDataListToDictList(List<AchievementData> achievementList)
    {
        List<Dictionary<string, string>> dictList = new List<Dictionary<string, string>>();
        if (achievementList == null) return dictList;

        foreach (var achievement in achievementList)
        {
            Dictionary<string, string> row = new Dictionary<string, string>
            {
                // TODO: [Add Header-Achievement] 새로운 필드가 추가되면 여기에 매핑 로직을 추가하세요. {String 변환}
                ["ID"] = achievement.ID.ToString(),
                ["Achievement_Name"] = achievement.Achievement_Name ?? "",
                ["Achievement_Info"] = achievement.Achievement_Info ?? "",
                
                ["Achievement_Type"] = achievement.Achievement_Type.ToString(),
                ["Achievement_Goal"] = achievement.Achievement_Goal.ToString(CultureInfo.InvariantCulture),
                ["Achievement_Reward_Type"] = achievement.Achievement_Reward_Type.ToString(),
                ["Achievement_Reward_Value"] = achievement.Achievement_Reward_Value.ToString(),

                // List 필드가 있다면 여기서 Join...!List 사용
                // Enum 필드가 있다면 Enum.ToString() 사용
            };

            dictList.Add(row);
        }
        return dictList;
    }

    #endregion // Export용 (Class 리스트 -> CSV 변환) 끝
    
    
    // ============== 영구적 플레이어 데이터 ==============
    // TODO: PlayerData 리스트 <-> Dictionary 리스트 변환 메서드 추가
    // Player 데이터는 보통 1개의 객체이지만, CsvHelper 및 기존 헬퍼와의 일관성을 위해
    // 0개 또는 1개의 요소를 가지는 리스트로 처리함.
    #region 영구적 플레이어 데이터

    /* // 주석 해제하고 PlayerData 클래스 및 SO 정의 후 구현
    public static List<PlayerData> MapDictListToPlayerDataList(List<Dictionary<string, string>> csvData)
    {
        List<PlayerData> playerDataList = new List<PlayerData>();
        if (csvData == null || csvData.Count == 0) return playerDataList; // Raw 데이터 없으면 빈 리스트 반환

        // 첫 번째 행만 읽어서 PlayerData 객체로 변환한다고 가정
        var row = csvData[0]; // 첫 번째 행 (Dictionary)
        string context = "CsvDataMapper:PlayerData Row 1"; // Context 추가

        // TODO: PlayerData 클래스를 실제 생성하고 필드 정의 필요
        PlayerData playerData = new PlayerData(); // 새 PlayerData 객체 생성

        // TODO: [Add Header-Player] PlayerData 클래스의 필드에 맞게 Dictionary 값을 읽어와 매핑
        // Get...Value 또는 Get...!ListValue, GetEnumValue 헬퍼 사용
        // 예: playerData.Currency = GetIntValue(row, "Currency", context: context);
        // 예: playerData.Level = GetIntValue(row, "Level", context: context);
        // ... 다른 필드 매핑 ...

        playerDataList.Add(playerData); // 1개 요소 리스트에 추가

        // Player 데이터는 중복 ID 같은 개념이 보통 없으므로 별도 중복 체크는 필요 없을 수 있습니다.
        // 만약 여러 플레이어 데이터를 저장한다면 (ex: 다중 프로필), ID 중복 체크 로직이 필요합니다.
        // 현재는 단일 플레이어 데이터라고 가정합니다.
        // ID가 필요하다면 GetIntValue 등을 사용하여 ID를 읽고 유효성/중복 체크 로직 추가

        return playerDataList; // 0개 또는 1개 요소를 가진 리스트 반환
    }

    public static List<Dictionary<string, string>> MapPlayerDataListToDictList(List<PlayerData> playerDataList)
    {
        List<Dictionary<string, string>> dictList = new List<Dictionary<string, string>>();
        if (playerDataList == null || playerDataList.Count == 0) return dictList; // 데이터 없으면 빈 리스트 반환

        // 첫 번째 (또는 유일한) PlayerData 객체를 Dictionary로 변환
        var playerData = playerDataList[0]; // 첫 번째 (또는 유일한) PlayerData 객체
        Dictionary<string, string> row = new Dictionary<string, string>();

        // TODO: [Add Header-Player] PlayerData 클래스의 필드 값을 String으로 변환하여 Dictionary에 추가
        // .ToString(), Join...!List 헬퍼 사용
        // 예: row["Currency"] = playerData.Currency.ToString();
        // 예: row["Level"] = playerData.Level.ToString();
        // ... 다른 필드 매핑 ...

        dictList.Add(row); // 1개 요소 리스트에 추가

        return dictList; // 0개 또는 1개 요소를 가진 리스트 반환
    }

    // TODO: PlayerData 저장 시 사용할 CSV 헤더 순서 정의
    public static readonly string[] PlayerDataHeaders = { "Currency", "Level" }; // 다른 필드 이름...

    // TODO: PlayerData 클래스 정의 (TODO: 이 클래스를 실제 생성하고 필드 정의 필요)
    // [System.Serializable] // JsonUtility를 사용할 거라면 필요
    public class PlayerData
    {
        public int ID; // ID가 필요하다면
        public int Currency;
        public int Level;
        // ... 다른 Value Type/String 필드 ...

        // List<string> 필드 예시
        public List<string> UnlockedItems; // 잠금 해제된 아이템 ID 목록 (string으로 저장된다고 가정)

        // 다른 클래스 필드 예시 (Inventory 클래스가 별도로 정의되어 있다고 가정)
        // public Inventory InventoryData; // Inventory 클래스도 깊은 복사 필요

        // 이 PlayerData 객체를 '깊은 복사'하는 메서드
        // PlayerData가 클래스라면 필요
        public PlayerData DeepCopy()
        {
            // 새로운 PlayerData 객체 생성
            PlayerData destination = new PlayerData
            {
                ID = this.ID, // Value type - simple assignment
                Currency = this.Currency,
                Level = this.Level,
                // ... 다른 Value Type/String 필드도 동일하게 복사 ...

                // --- List<string> 필드 깊은 복사 ---
                // 새로운 List<string> 객체를 만들고 원본 List의 요소들을 복사
                // string은 불변(immutable) 타입이므로 new List<string>(sourceList) 만으로도 깊은 복사와 같은 효과
                UnlockedItems = (this.UnlockedItems == null) ? null : new List<string>(this.UnlockedItems),
                // 만약 List<MyClass> 였다면: UnlockedItems = (this.UnlockedItems == null) ? null : this.UnlockedItems.Select(item => item.DeepCopy()).ToList(), // MyClass에도 DeepCopy 메서드 필요

                // --- 다른 클래스 필드 깊은 복사 (Inventory가 클래스라면) ---
                // InventoryData = (this.InventoryData == null) ? null : this.InventoryData.DeepCopy(), // Inventory 클래스에도 DeepCopy 메서드 필요
            };
            return destination;
        }
    }
    
    // TODO: PlayerDataSO 클래스 정의 (TODO: 이 클래스를 실제 생성하고 필드 정의 필요)
    // [CreateAssetMenu(fileName = "PlayerDataSO", menuName = "ScriptableObjects/Player Data SO")]
    // public class PlayerDataSO : ScriptableObject
    // {
    //     // 플레이어 데이터는 보통 단일 객체로 관리되므로 리스트가 아닌 단일 필드를 가집니다.
    //     public PlayerData playerData; // [System.Serializable] 필요

    //     // 필요시 초기값 설정을 위한 메서드나 기본 필드 정의 가능
    // }

    // CsvDataMapper.cs 하단 TODO 영역 등에 PlayerData 클래스 정의
    // PlayerDataSO 클래스 정의
    // CopyPlayerData static 메서드 구현 (PlayerData.DeepCopy()를 호출하는 형태로)
    /*
    public static PlayerData CopyPlayerData(PlayerData source) // static 메서드로 만들면 호출 시 편리
    {
         if (source == null) return null;
         return source.DeepCopy(); // PlayerData 클래스의 DeepCopy 메서드를 호출
    }
    * /


    */

    #endregion // 영구적 플레이어 데이터 끝
}