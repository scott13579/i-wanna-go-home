using System;
using UnityEngine;
using System.IO;
using System.Collections.Generic;
using CsvHelper;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Utilities.Debug;

public static class LoadCSVGeneric
{
    // ============== 동기 로드 메서드 (메인 스레드용) ==============
    // 이 메서드들은 Task.Run 없이 메인 스레드에서 직접 실행할 때 사용합니다.
    #region Sync Load Methods (Main Thread)

    // TextAsset으로 csv 파일을 불러옴
    public static List<Dictionary<string, string>> LoadData(TextAsset csvFile)
    {
        if (csvFile == null) return null;

        List<Dictionary<string, string>> loadedData = new List<Dictionary<string, string>>();

        using (var reader = new StringReader(csvFile.text))
        using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
        {
            try
            {
                var records = csv.GetRecords<dynamic>().ToList();
                foreach (var record in records)
                {
                    var dict = new Dictionary<string, string>();
                    var properties = (IDictionary<string, object>)record;
                    foreach (var prop in properties)
                    {
                        dict[prop.Key] = prop.Value?.ToString() ?? "";
                    }
                    loadedData.Add(dict);
                }
            }
            catch (CsvHelper.MissingFieldException mfEx)
            {
                Debug.LogError($"[LoadCSVGeneric] CSV 읽기 중 필수 필드 누락 오류: {csvFile.name}\n{mfEx.Message}");
                return null;
            }
            catch (HeaderValidationException hvEx)
            {
                Debug.LogError($"[LoadCSVGeneric] CSV 읽기 중 헤더 검증 오류: {csvFile.name}\n{hvEx.Message}");
                return null;
            }
            catch (Exception csvEx)
            {
                Debug.LogError($"[LoadCSVGeneric] CSV 읽기 중 오류: {csvFile.name}\n{csvEx.Message}");
                return null;
            }
        }
        
        return loadedData;
    }

    // 파일 경로로 불러오기
    public static List<Dictionary<string, string>> LoadData(string filePath, string fileName)
    {
        var loadedData = new List<Dictionary<string, string>>();
        using (var reader = new StreamReader(filePath))
        using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
        {
            try
            {
                var records = csv.GetRecords<dynamic>().ToList();
                foreach (var record in records)
                {
                    var dict = new Dictionary<string, string>();
                    var properties = (IDictionary<string, object>)record;
                    foreach (var prop in properties)
                    {
                        dict[prop.Key] = prop.Value?.ToString() ?? "";
                    }
                    loadedData.Add(dict);
                }
            }
            catch (CsvHelper.MissingFieldException mfEx)
            {
                Debug.LogError($"[LoadCSVGeneric] CSV 읽기 중 필수 필드 누락 오류: {fileName}\n{mfEx.Message}");
                return null;
            }
            catch (HeaderValidationException hvEx)
            {
                Debug.LogError($"[LoadCSVGeneric] CSV 읽기 중 헤더 검증 오류: {fileName}\n{hvEx.Message}");
            }
            catch (Exception csvEx)
            {
                Console.WriteLine($"[LoadCSVGeneric] CSV 읽기 중 오류: {filePath}\n{csvEx.Message}");
                return null;
            }
        }

        return loadedData;
    }
    
    /// <summary>
    /// Legacy: CSV 파일 로드 과정을 이해하기 좋다고 생각해 남겨놓습니다.
    /// </summary>
    public static List<Dictionary<string, string>> LegacyLoadData(TextAsset csvFile)
    {
        List<Dictionary<string, string>> loadedData = new List<Dictionary<string, string>>();

        if (csvFile == null || string.IsNullOrEmpty(csvFile.text))
        {
            Debug.LogError("CSV 파일이 비어있거나 null입니다.");
            return loadedData;
        }
        
        try
        {
            using (var reader = new StringReader(csvFile.text)) // TextAsset의 text를 StringReader로 사용
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                // CSV 파일의 헤더(첫 번째 줄)를 읽음.
                csv.Read();
                csv.ReadHeader();
                string[] headers = csv.HeaderRecord;

                // 각 행의 데이터를 읽어와 Dictionary 형태로 저장
                while (csv.Read())
                {
                    var record = new Dictionary<string, string>();
                    // 헤더(Column)들을 순환하며 각 헤더를 key 값으로 value 를 지정함. ex) (이름: 홍길동) => (나이: 30) => (주소: 서울) => (이름: 김철수) => (나이: 25) => (주소: 대전) => \...\  
                    foreach (string header in headers)
                    {
                        record[header] = csv.GetField(header);
                    }
                    loadedData.Add(record);
                }
            }
        }
        catch (Exception err)
        {
            Debug.LogError($"CSV 파일 '{csvFile.name}' 로딩 중 오류 발생: " + err.Message);
        }
        return loadedData;
    }

    #endregion // Sync Load Methods 끝

    // ============== 비동기 로드 작업 (Task.Run 내부 실행용) ==============
    // 이 메서드들은 Task.Run 내부에서 호출됩니다. UnityEngine API 직접 호출 금지.
    #region Task Methods (Background Thread)

    // Task.Run 내부에서 실행할 때 사용되는 함수 UnityEngine API 제거
    // TextAsset으로 csv 파일을 불러옴
    public static List<Dictionary<string, string>> LoadDataTask(string stringText)
    {
        if (stringText == null)
        {
            LogQueueManager.LogBackgroundError("CSV TextAsset이 비어있거나 null입니다.", "LoadCSVGeneric:LoadDataTask(TextAsset)");
            return null;
        }

        List<Dictionary<string, string>> loadedData = new List<Dictionary<string, string>>();

        using (var reader = new StringReader(stringText))
        using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
        {
            try
            {
                // CsvHelper 설정 및 레코드 읽기
                // csv.Configuration.Delimiter = ","; // 필요시 설정 유지 ("," 기본 설정)
                // csv.Configuration.HasHeaderRecord = true; // 필요시 설정 유지 (true 기본 설정)
                // csv.Configuration.MissingFieldFound = null; // 누락 필드 자동 경고 제거 (선택 사항)
                // csv.Configuration.IgnoreHeaderWhiteSpace = true; // 헤더 공백 무시 (선택 사항)
                // csv.Configuration.TrimOptions = TrimOptions.Trim; // 필드 값 공백 제거 (선택 사항)

                var records = csv.GetRecords<dynamic>().ToList();
                foreach (var record in records)
                {
                    var dict = new Dictionary<string, string>();
                    var properties = (IDictionary<string, object>)record;
                    foreach (var prop in properties)
                    {
                        dict[prop.Key] = prop.Value?.ToString() ?? "";
                    }

                    loadedData.Add(dict);
                }
                LogQueueManager.LogBackgroundMessage($"로드 성공 {loadedData.Count} 파일 이름: {stringText}", "LoadCSVGeneric:LoadDataTask(TextAsset)");
            }
            catch (ReaderException csvEx)
            {
                LogQueueManager.LogBackgroundError($"CSV 읽기 중 오류 (ReaderException): {stringText}\n{csvEx.Message}", "LoadCSVGeneric:LoadDataTask(TextAsset)");
                return null;
            }
            catch (HeaderValidationException hvEx)
            {
                LogQueueManager.LogBackgroundError($"CSV 읽기 중 헤더 검증 오류: {stringText}\n{hvEx.Message}", "LoadCSVGeneric:LoadDataTask(TextAsset)");
                return null;
            }
            catch (Exception ex)
            {
                LogQueueManager.LogBackgroundError($"CSV 읽기 중 일반 오류: {stringText}\n{ex.Message}", "LoadCSVGeneric:LoadDataTask(TextAsset)");
                return null;
            }

            return loadedData;
        }
    }

    // Task.Run 내부에서 실행할 때 사용되는 함수 UnityEngine API 제거
    // 파일 경로로 불러오기
    public static List<Dictionary<string, string>> LoadDataTask(string filePath, string fileNameForLog) 
    {
        var loadedData = new List<Dictionary<string, string>>();
        // 이 LoadData(string, string) 메서드 자체는 순수 파일 I/O + 파싱만 하도록 둡니다.
        using (var reader = new StreamReader(filePath)) // 파일 읽기
        using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
        {
            try
            {
                // CsvHelper 설정 및 레코드 읽기
                // csv.Configuration.Delimiter = ","; // 필요시 설정 유지 ("," 기본 설정)
                // csv.Configuration.HasHeaderRecord = true; // 필요시 설정 유지 (true 기본 설정)
                // csv.Configuration.MissingFieldFound = null; // 누락 필드 자동 경고 제거 (선택 사항)
                // csv.Configuration.IgnoreHeaderWhiteSpace = true; // 헤더 공백 무시 (선택 사항)
                // csv.Configuration.TrimOptions = TrimOptions.Trim; // 필드 값 공백 제거 (선택 사항)

                var records = csv.GetRecords<dynamic>().ToList();
                foreach (var record in records)
                {
                    var dict = new Dictionary<string, string>();
                    var properties = (IDictionary<string, object>)record;
                    foreach (var prop in properties)
                    {
                         dict[prop.Key] = prop.Value?.ToString() ?? "";
                    }
                    loadedData.Add(dict);
                }
                LogQueueManager.LogBackgroundMessage($"로드 성공 {loadedData.Count} 행 from: {filePath}", "LoadCSVGeneric:LoadDataTask(FilePath)");
            }
            catch (FileNotFoundException fnfEx)
            {
                LogQueueManager.LogBackgroundError($"CSV 파일 경로 오류 from {filePath}: {fnfEx.Message}", "LoadCSVGeneric:LoadDataTask(FilePath)");
                return null; 
            }
            catch (DirectoryNotFoundException dnfEx)
            {
                LogQueueManager.LogBackgroundError($"CSV 디렉토리 경로 오류 from {filePath}: {dnfEx.Message}", "LoadCSVGeneric:LoadDataTask(FilePath)");
                return null; 
            }
            catch (ReaderException csvEx)
            {
                LogQueueManager.LogBackgroundError($"CSV 읽기 중 오류 (ReaderException) from {filePath}: {csvEx.Message}", "LoadCSVGeneric:LoadDataTask(FilePath)");
                return null; 
            }
            catch (HeaderValidationException hvEx)
            {
                LogQueueManager.LogBackgroundError($"CSV 읽기 중 헤더 검증 오류 from {filePath}: {hvEx.Message}", "LoadCSVGeneric:LoadDataTask(FilePath)");
                return null; 
            }
            catch (Exception ex)
            {
                LogQueueManager.LogBackgroundError($"CSV 읽기 중 일반 오류 from {filePath}: {ex.Message}", "LoadCSVGeneric:LoadDataTask(FilePath)");
                return null; 
            }
        }

        return loadedData;
    }

    #endregion // Async Task Methods 끝
}