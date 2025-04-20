using System;
using UnityEngine;
using System.IO;
using System.Collections.Generic;
using CsvHelper;
using System.Globalization;
using System.Linq;

public class LoadCSVGeneric : MonoBehaviour
{
    public List<Dictionary<string, string>> LoadData(TextAsset csvFile)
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
}