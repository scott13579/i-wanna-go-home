using System.Collections.Generic;
using UnityEngine;
using System;
using System.Globalization; // CultureInfo 사용
using System.Linq; // LINQ 사용

public static class CsvDataMapper
{
    // ============== 공통 헬퍼 메서드: Dictionary에서 안전하게 값 가져오기 및 파싱 ==============

    /// <summary>
    /// Dictionary에서 문자열 값을 안전하게 가져옵니다. 컬럼이 없으면 빈 문자열 반환 및 경고를 출력합니다.
    /// </summary>
    private static string GetStringValue(Dictionary<string, string> row, string headerName, string context = "")
    {
        if (row.TryGetValue(headerName, out string value))
        {
            return value; // 값이 있으면 반환
        }
        else
        {
            // 해당 헤더 이름의 컬럼이 없으면 경고 출력 후 빈 문자열 반환
            Debug.LogWarning($"[CsvDataMapper] '{headerName}' 컬럼이 없습니다. Context: {context}. 빈 문자열 처리.");
            return "";
        }
    }

    /// <summary>
    /// Dictionary에서 정수 값을 안전하게 가져와 파싱합니다. 컬럼 없거나 파싱 실패 시 기본값 반환 및 경고를 출력합니다.
    /// </summary>
    private static int GetIntValue(Dictionary<string, string> row, string headerName, int defaultValue = 0, string context = "")
    {
        if (row.TryGetValue(headerName, out string value))
        {
            // 컬럼은 있으나 파싱 실패 시
            if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int result)) // CultureInfo.InvariantCulture 사용 권장
            {
                return result;
            }
            else
            {
                Debug.LogWarning($"[CsvDataMapper] '{headerName}' 값 '{value}'을 정수로 파싱 실패. Context: {context}. 기본값 {defaultValue} 처리.");
                return defaultValue;
            }
        }
        else
        {
            // 해당 헤더 이름의 컬럼이 없으면 경고 출력 후 기본값 반환
            Debug.LogWarning($"[CsvDataMapper] '{headerName}' 컬럼이 없습니다. Context: {context}. 기본값 {defaultValue} 처리.");
            return defaultValue;
        }
    }

    /// <summary>
    /// Dictionary에서 Float 값을 안전하게 가져와 파싱합니다. 컬럼 없거나 파싱 실패 시 기본값 반환 및 경고를 출력합니다.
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
                Debug.LogWarning($"[CsvDataMapper] '{headerName}' 값 '{value}'을 Float으로 파싱 실패. Context: {context}. 기본값 {defaultValue} 처리.");
                return defaultValue;
            }
        }
        else
        {
            Debug.LogWarning($"[CsvDataMapper] '{headerName}' 컬럼이 없거나 비어 있습니다. Context: {context}. 기본값 {defaultValue} 처리.");
            return defaultValue;
        }
    }

    /// <summary>
    /// Dictionary에서 Vector3 값을 안전하게 가져와 파싱합니다. 컬럼이 없거나 파싱 실패 시 기본값 반환 및 경고를 출력합니다.
    /// 예시 입력 문자열 형식: "(x, y, z)" 또는 "x,y,z"
    /// </summary>
    private static Vector3 GetVector3Value(Dictionary<string, string> row, string headerName, Vector3 defaultValue = default, string context = "")
    {
        if (row.TryGetValue(headerName, out string value) && !string.IsNullOrEmpty(value))
        {
            // 값에서 괄호 제거 및 공백 Trim
            string cleanedValue = value.Trim().Trim('(', ')', '{', '}').Trim(); // {}도 제거할 수 있도록 추가
            // 쉼표로 분리
            string[] parts = cleanedValue.Split(',');

            if (parts.Length == 3)
            {
                // 각 부분을 float으로 파싱
                if (float.TryParse(parts[0].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float x) &&
                    float.TryParse(parts[1].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float y) &&
                    float.TryParse(parts[2].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out float z))
                {
                    return new Vector3(x, y, z);
                }
                else
                {
                     Debug.LogWarning($"[CsvDataMapper] '{headerName}' 값 '{value}'을 Vector3(x, y, z) 형식으로 파싱 실패. Context: {context}. 기본값 {defaultValue} 처리.");
                     return defaultValue;
                }
            }
            else
            {
                 Debug.LogWarning($"[CsvDataMapper] '{headerName}' 값 '{value}'이 Vector3(x, y, z) 형식이 아님 (구성 요소 {parts.Length}개). Context: {context}. 기본값 {defaultValue} 처리.");
                 return defaultValue;
            }
        }
        else
        {
            // 컬럼이 없거나 비어있으면 경고 출력 후 기본값 반환
            Debug.LogWarning($"[CsvDataMapper] '{headerName}' 컬럼이 없거나 비어 있습니다. Context: {context}. 기본값 {defaultValue} 처리.");
            return defaultValue;
        }
    }


    // ============== 특정 데이터 타입 매핑 메서드 (Import용: Dict -> Struct) ==============

    /// <summary>
    /// List<Dictionary<string, string>> 형태의 CSV 원본 데이터를 ItemData 리스트로 변환합니다 (CSV Import용).
    /// </summary>
    /// <param name="csvData">LoadCSVGeneric으로부터 로드된 원본 데이터</param>
    /// <returns>변환된 ItemData 리스트</returns>
    public static List<ItemData> MapDictListToItemDataList(List<Dictionary<string, string>> csvData)
    {
        List<ItemData> itemList = new List<ItemData>();

        if (csvData == null || csvData.Count == 0)
        {
            Debug.LogWarning("[CsvDataMapper] Import용 입력 Item CSV 데이터가 null이거나 비어 있습니다.");
            return itemList; // 데이터가 없으면 빈 리스트 반환
        }

        // 각 행(Dictionary)을 순회하며 ItemData 구조체로 매핑합니다.
        for (int i = 0; i < csvData.Count; i++) // for 루프와 인덱스 사용
        {
            var row = csvData[i];
            // 로그 출력을 위한 컨텍스트 정보. 실제 CSV 파일 로드 시에는 파일명도 추가하면 좋습니다.
            string context = $"Item Row {i + 1}";

            ItemData item = new ItemData();

            // 각 필드를 헬퍼 메서드를 사용하여 안전하게 가져와 할당합니다.
            item.ID = GetIntValue(row, "ID", context: context); // ID는 필수적이지만, 파싱 실패해도 0으로 진행
            item.Name = GetStringValue(row, "Name", context: context);
            item.Description = GetStringValue(row, "Description", context: context);
            item.Value = GetIntValue(row, "Value", context: context);

            // TODO: Item 데이터에 대한 추가 유효성 검사 로직 (예: ID 중복 체크)
            if (item.ID > 0) // 예시: ID가 0보다 큰 경우에만 유효하다고 가정
            {
                itemList.Add(item);
            }
            else
            {
                Debug.LogWarning($"[CsvDataMapper] ID가 유효하지 않은 Item 행(ID: {item.ID}, Name: {item.Name})은 스킵됩니다. Context: {context}.");
            }
        }

        return itemList;
    }

    /// <summary>
    /// List<Dictionary<string, string>> 형태의 CSV 원본 데이터를 MonsterData 리스트로 변환합니다 (CSV Import용).
    /// </summary>
    /// <param name="csvData">LoadCSVGeneric으로부터 로드된 원본 데이터</param>
    /// <returns>변환된 MonsterData 리스트</returns>
    public static List<MonsterData> MapDictListToMonsterDataList(List<Dictionary<string, string>> csvData)
    {
        List<MonsterData> monsterList = new List<MonsterData>();

        if (csvData == null || csvData.Count == 0)
        {
            Debug.LogWarning("[CsvDataMapper] Import용 입력 Monster CSV 데이터가 null이거나 비어 있습니다.");
            return monsterList;
        }

        for (int i = 0; i < csvData.Count; i++)
        {
            var row = csvData[i];
            string context = $"Monster Row {i + 1}"; // 컨텍스트 정보

            MonsterData monster = new MonsterData();

            // 공통 필드 및 Monster 고유 필드 매핑
            monster.ID = GetIntValue(row, "ID", context: context);
            monster.Name = GetStringValue(row, "Name", context: context);
            monster.Description = GetStringValue(row, "Description", context: context);
            monster.Health = GetIntValue(row, "Health", context: context);
            monster.SpawnPosition = GetVector3Value(row, "SpawnPosition", context: context); // Vector3 헬퍼 사용

            // TODO: Monster 데이터에 대한 추가 유효성 검사 로직 (예: ID 중복 체크)
            if (monster.ID > 0) // 예시: ID 유효성 검사
            {
                monsterList.Add(monster);
            }
            else
            {
                Debug.LogWarning($"[CsvDataMapper] ID가 유효하지 않은 Monster 행(ID: {monster.ID}, Name: {monster.Name})은 스킵됩니다. Context: {context}.");
            }
        }

        return monsterList;
    }

    /// <summary>
    /// List<Dictionary<string, string>> 형태의 CSV 원본 데이터를 StageData 리스트로 변환합니다 (CSV Import용).
    /// </summary>
    /// <param name="csvData">LoadCSVGeneric으로부터 로드된 원본 데이터</param>
    /// <returns>변환된 StageData 리스트</returns>
    public static List<StageData> MapDictListToStageDataList(List<Dictionary<string, string>> csvData)
    {
         List<StageData> stageList = new List<StageData>();

        if (csvData == null || csvData.Count == 0)
        {
            Debug.LogWarning("[CsvDataMapper] Import용 입력 Stage CSV 데이터가 null이거나 비어 있습니다.");
            return stageList;
        }

        for (int i = 0; i < csvData.Count; i++)
        {
            var row = csvData[i];
            string context = $"Stage Row {i + 1}"; // 컨텍스트 정보

            StageData stage = new StageData();

            // 공통 필드 및 Stage 고유 필드 매핑
            stage.ID = GetIntValue(row, "ID", context: context);
            stage.Name = GetStringValue(row, "Name", context: context);
            stage.Description = GetStringValue(row, "Description", context: context);
            stage.Position = GetVector3Value(row, "Position", context: context); // Vector3 헬퍼 사용

            // TODO: Stage 데이터에 대한 추가 유효성 검사 로직 (예: ID 중복 체크)
             if (stage.ID > 0) // 예시: ID 유효성 검사
            {
                stageList.Add(stage);
            }
            else
            {
                Debug.LogWarning($"[CsvDataMapper] ID가 유효하지 않은 Stage 행(ID: {stage.ID}, Name: {stage.Name})은 스킵됩니다. Context: {context}.");
            }
        }

        return stageList;
    }


    // ============== 특정 데이터 타입 매핑 메서드 (Export용: Struct -> Dict) ==============

    /// <summary>
    /// ItemData 리스트를 List<Dictionary<string, string>> 형태로 변환합니다 (CSV Export용).
    /// </summary>
    /// <param name="itemList">변환할 ItemData 리스트</param>
    /// <returns>Dictionary 형태로 변환된 리스트</returns>
    public static List<Dictionary<string, string>> MapItemDataListToDictList(List<ItemData> itemList)
    {
        List<Dictionary<string, string>> dictList = new List<Dictionary<string, string>>();

        if (itemList == null)
        {
            Debug.LogWarning("[CsvDataMapper] Export용 ItemData 리스트가 null입니다.");
            return dictList; // null이면 빈 리스트 반환
        }

        // TODO: 향후 MonsterData, StageData 등 다른 데이터 타입에 대한 매핑 메서드 추가
        /*
        public static List<MonsterData> MapDictListToMonsterDataList(List<Dictionary<string, string>> csvData) { ... }
        public static List<StageData> MapDictListToStageDataList(List<Dictionary<string, string>> csvData) { ... }
        */

        foreach (var item in itemList)
        {
            Dictionary<string, string> row = new Dictionary<string, string>();

            // Struct 필드를 Dictionary 항목으로 매핑합니다. CSV 헤더 이름과 일치해야 합니다.
            // 비-문자열 타입은 문자열로 변환합니다. null인 경우 빈 문자열 처리합니다.
            row["ID"] = item.ID.ToString(CultureInfo.InvariantCulture); // 숫자는 문화권 상관없이 '.' 사용하도록 InvariantCulture 적용
            row["Name"] = item.Name ?? "";
            row["Description"] = item.Description ?? "";
            row["Value"] = item.Value.ToString(CultureInfo.InvariantCulture);

            dictList.Add(row);
        }

        return dictList;
    }

    // TODO: 향후 MonsterData, StageData 등을 Struct 리스트로 변환하는 메서드 추가
    /*
    public static List<Dictionary<string, string>> MapMonsterDataListToDictList(List<MonsterData> monsterList)
    {
         List<Dictionary<string, string>> dictList = new List<Dictionary<string, string>>();
         if (monsterList == null) return dictList;

         foreach (var monster in monsterList)
         {
              Dictionary<string, string> row = new Dictionary<string, string>();
              row["ID"] = monster.ID.ToString(CultureInfo.InvariantCulture);
              row["Name"] = monster.Name ?? "";
              row["Description"] = monster.Description ?? "";
              row["Health"] = monster.Health.ToString(CultureInfo.InvariantCulture);
              row["SpawnPosition"] = monster.SpawnPosition.ToString(); // Vector3.ToString()은 "(x.y, z.z)" 형식으로 출력
              dictList.Add(row);
         }
         return dictList;
    }

    public static List<Dictionary<string, string>> MapStageDataListToDictList(List<StageData> stageList)
    {
         List<Dictionary<string, string>> dictList = new List<Dictionary<string, string>>();
         if (stageList == null) return dictList;

          foreach (var stage in stageList)
         {
              Dictionary<string, string> row = new Dictionary<string, string>();
              row["ID"] = stage.ID.ToString(CultureInfo.InvariantCulture);
              row["Name"] = stage.Name ?? "";
              row["Description"] = stage.Description ?? "";
              row["Position"] = stage.Position.ToString(); // Vector3.ToString()
              dictList.Add(row);
         }
         return dictList;
    }
    */
}