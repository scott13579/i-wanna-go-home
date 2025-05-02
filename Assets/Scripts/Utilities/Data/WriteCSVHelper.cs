using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using CsvHelper;
using UnityEngine;

public static class WriteCSVHelper 
{
    /// <summary>
    /// List<Dictionary<string, string>> 형태의 데이터를 지정된 경로에 CSV 파일로 저장합니다.
    /// 헤더 정보가 필요합니다.
    /// </summary>
    /// <param name="dataToSave">저장할 Raw 데이터 리스트.</param>
    /// <param name="filePath">저장할 파일의 전체 경로.</param>
    /// <param name="fileNameForLog">로그에 사용할 파일 이름 (확장자 포함 또는 제외).</param>
    /// <param name="headers">CSV 파일에 작성할 헤더 순서 배열.</param>
    public static void SaveDictListToCSV(List<Dictionary<string, string>> dataToSave, string filePath,
        string fileNameForLog, string[] headers)
    {
        if (dataToSave == null)
        {
            Debug.LogWarning($"[WriteCSVHelper] 저장 스킵: {fileNameForLog} 데이터 리스트가 null입니다.");
            return;
        }

        // 저장 폴더 경로 확인 및 생성
        string folderPath = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(folderPath) && !Directory.Exists(folderPath))
        {
            try
            {
                Directory.CreateDirectory(folderPath);
                Debug.LogError($"[WriteCSVHelper] 저장 폴더 생성 성공: {folderPath}\n");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[WriteCSVHelper] 저장 폴더 생성 실패: {folderPath}\n{ex.Message}");
                return;
            }
        }


        Debug.Log($"[WriteCSVHelper] {fileNameForLog} 데이터 저장 시작: {filePath}, {dataToSave.Count} 행.");
        try
        {
            using (var writer = new StreamWriter(filePath))
            using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
            {
                // 헤더 작성
                if (headers != null && headers.Length > 0)
                {
                    foreach (var header in headers)
                    {
                        csv.WriteField(header);
                    }

                    csv.NextRecord(); // 헤더 행 마침
                }
                else
                {
                    Debug.LogWarning($"[WriteCSVHelper] {fileNameForLog}: 저장 시 헤더 정보가 제공되지 않았거나 비어 있습니다. 헤더 없이 저장됩니다.");
                }


                // 데이터 작성
                foreach (var row in dataToSave) // Dictionary 리스트 순회
                {
                    if (headers != null && headers.Length > 0)
                    {
                        // 헤더 순서대로 필드 작성
                        foreach (var header in headers)
                        {
                            // Dictionary에 해당 키가 없으면 빈 문자열 저장 (안전)
                            row.TryGetValue(header, out string value); // value는 null 또는 실제 값
                            csv.WriteField(value ?? ""); // CsvHelper가 자동으로 따옴표 처리 및 이스케이프
                        }
                    }
                    else
                    {
                        foreach (var pair in row)
                        {
                            csv.WriteField(pair.Value ?? "");
                        }
                    }

                    csv.NextRecord(); // 데이터 행 마침
                }
            }

            Debug.Log($"[WriteCSVHelper] {fileNameForLog} 데이터 저장 완료: {filePath}");
        }
        catch (Exception ex) // 파일 쓰기 오류, CsvHelper 오류 등 모든 예외 처리
        {
            Debug.LogError($"[WriteCSVHelper] {fileNameForLog} CSV 파일 저장 중 오류 발생: {filePath}\n{ex.Message}");
        }
    }
}
