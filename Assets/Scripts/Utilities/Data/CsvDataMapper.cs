using System.Collections.Generic;
using UnityEngine;
using System;
using System.Globalization; // CultureInfo 사용
using System.Linq; // LINQ 사용
using System.Dynamic; // dynamic 타입 사용 시 필요

// 이 클래스는 CSV 파일의 Dictionary<string, string> 형태 데이터와
// 게임 내 데이터 클래스(ItemData, MonsterData, StageData 등) 리스트 형태 간의 변환을 담당합니다.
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

            // TODO: [ItemData] 새로운 필드가 추가되면 여기에 매핑 로직을 추가하세요.
            // 예: item.NewField = GetNewFieldType(row, "NewHeader", context: context);
            item.ID = GetIntValue(row, "ID", context: context);
            item.Name = GetStringValue(row, "Name", context: context);
            item.Description = GetStringValue(row, "Description", context: context);
            item.Value = GetIntValue(row, "Value", context: context);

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
    /// List<Dictionary<string, string>> 형태의 CSV 데이터를 MonsterData 리스트로 변환합니다 (CSV Import).
    /// 헬퍼 메서드를 사용하여 안전하게 파싱합니다.
    /// </summary>
    public static List<MonsterData> MapDictListToMonsterDataList(List<Dictionary<string, string>> csvData)
    {
        List<MonsterData> monsterList = new List<MonsterData>();
        if (csvData == null || csvData.Count == 0) return monsterList;

        for (int i = 0; i < csvData.Count; i++)
        {
            var row = csvData[i];
            string context = $"Monster Row {i + 1}";
            MonsterData monster = new MonsterData();

            // TODO: [MonsterData] 새로운 필드가 추가되면 여기에 매핑 로직을 추가하세요.
            monster.ID = GetIntValue(row, "ID", context: context);
            monster.Name = GetStringValue(row, "Name", context: context);
            monster.Description = GetStringValue(row, "Description", context: context);
            monster.Health = GetIntValue(row, "Health", context: context);
            monster.SpawnPosition = GetVector3Value(row, "SpawnPosition", context: context);

            // TODO: [MonsterData] 추가 유효성 검사 로직을 여기에 추가하세요.
             if (monster.ID >= 0)
            {
                if (monsterList.Any(existingMonster => existingMonster.ID == monster.ID))
                {
                    Debug.LogWarning($"[CsvDataMapper] 중복 Monster ID 스킵. ID: {monster.ID}. Context: {context}.");
                }
                else
                {
                    monsterList.Add(monster);
                }
            }
            else
            {
                Debug.LogWarning($"[CsvDataMapper] ID 유효하지 않은 Monster 행 스킵. ID: {monster.ID}. Context: {context}.");
            }
        }
        return monsterList;
    }

    /// <summary>
    /// List<Dictionary<string, string>> 형태의 CSV 데이터를 StageData 리스트로 변환합니다 (CSV Import).
    /// 헬퍼 메서드를 사용하여 안전하게 파싱합니다.
    /// </summary>
    public static List<StageData> MapDictListToStageDataList(List<Dictionary<string, string>> csvData)
    {
         List<StageData> stageList = new List<StageData>();
        if (csvData == null || csvData.Count == 0) return stageList;

        for (int i = 0; i < csvData.Count; i++)
        {
            var row = csvData[i];
            string context = $"Stage Row {i + 1}";
            StageData stage = new StageData();

            // TODO: [StageData] 새로운 필드가 추가되면 여기에 매핑 로직을 추가하세요.
            stage.ID = GetIntValue(row, "ID", context: context);
            stage.Name = GetStringValue(row, "Name", context: context);
            stage.Description = GetStringValue(row, "Description", context: context);
            stage.Position = GetVector3Value(row, "Position", context: context);

            // TODO: [StageData] 추가 유효성 검사 로직을 여기에 추가하세요.
             if (stage.ID >= 0)
            {
                if (stageList.Any(existingStage => existingStage.ID == stage.ID))
                {
                    Debug.LogWarning($"[CsvDataMapper] 중복 Stage ID 스킵. ID: {stage.ID}. Context: {context}.");
                }
                else
                {
                    stageList.Add(stage);
                }
            }
            else
            {
                Debug.LogWarning($"[CsvDataMapper] ID 유효하지 않은 Stage 행 스킵. ID: {stage.ID}. Context: {context}.");
            }
        }
        return stageList;
    }
    #endregion

    // ============== 특정 데이터 타입 매핑 메서드 (Export용: Class -> Dict) ==============
    #region Export용 (Class 리스트 -> CSV 변환)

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

            // TODO: [Add Header] 새로운 필드가 추가되면 여기에 매핑 로직을 추가하세요.
            // 예: row["NewHeader"] = item.NewField.ToString();
            row["ID"] = item.ID.ToString();
            row["Name"] = item.Name ?? "";
            row["Description"] = item.Description ?? "";
            row["Value"] = item.Value.ToString();

            dictList.Add(row);
        }
        return dictList;
    }

    /// <summary>
    /// MonsterData 리스트를 List<Dictionary<string, string>> 형태로 변환합니다 (CSV Export).
    /// </summary>
    public static List<Dictionary<string, string>> MapMonsterDataListToDictList(List<MonsterData> monsterList)
    {
         List<Dictionary<string, string>> dictList = new List<Dictionary<string, string>>();
         if (monsterList == null) return dictList;

         foreach (var monster in monsterList)
         {
              Dictionary<string, string> row = new Dictionary<string, string>();
              // TODO: [Add Header] 새로운 필드가 추가되면 여기에 매핑 로직을 추가하세요.
              row["ID"] = monster.ID.ToString();
              row["Name"] = monster.Name ?? "";
              row["Description"] = monster.Description ?? "";
              row["Health"] = monster.Health.ToString();
              row["SpawnPosition"] = monster.SpawnPosition.ToString(); // Vector3.ToString() 기본 포맷 사용
              dictList.Add(row);
         }
         return dictList;
    }

    /// <summary>
    /// StageData 리스트를 List<Dictionary<string, string>> 형태로 변환합니다 (CSV Export).
    /// </summary>
    public static List<Dictionary<string, string>> MapStageDataListToDictList(List<StageData> stageList)
    {
         List<Dictionary<string, string>> dictList = new List<Dictionary<string, string>>();
         if (stageList == null) return dictList;

          foreach (var stage in stageList)
         {
              Dictionary<string, string> row = new Dictionary<string, string>();
               // TODO: [Add Header] 새로운 필드가 추가되면 여기에 매핑 로직을 추가하세요.
              row["ID"] = stage.ID.ToString();
              row["Name"] = stage.Name ?? "";
              row["Description"] = stage.Description ?? "";
              row["Position"] = stage.Position.ToString(); // Vector3.ToString()
              dictList.Add(row);
         }
         return dictList;
    }

    #endregion
}