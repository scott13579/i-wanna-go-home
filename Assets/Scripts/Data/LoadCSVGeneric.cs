using System;
using UnityEngine;
using System.IO;
using System.Collections.Generic;
using CsvHelper;
using System.Globalization;
using System.Linq;

public class LoadCSVGeneric : MonoBehaviour
{
    [SerializeField] private TextAsset csvFile; // 에디터에서 CSV 파일을 할당할 변수
    [SerializeField] private DataManager dataManager; // DataManager 스크립트를 연결할 변수

    private readonly List<Dictionary<string, string>> _loadedData = new List<Dictionary<string, string>>();

    void Start()
    {
        if (csvFile == null)
        {
            Debug.LogError("CSV 파일이 할당되지 않았습니다.");
            return;
        }

        if (dataManager == null)
        {
            Debug.LogError("DataManager 스크립트가 연결되지 않았습니다.");
            return;
        }

        LoadData();
        dataManager.SetCSVData(_loadedData); // DataManager에 로드된 데이터 전달
    }

    void LoadData()
    {
        _loadedData.Clear(); // 기존 데이터 초기화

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
                    // 헤더들을 순환하며 각 헤더를 key 값으로 value 를 지정함. ex) 이름: 홍길동, 나이: 30, 주소: 서울 | 이름: 김철수, 나이: 25, 주소: 대전 |...  
                    foreach (string header in headers)
                    {
                        record[header] = csv.GetField(header);
                    }
                    _loadedData.Add(record);
                }
            }
        }
        catch (Exception err)
        {
            Debug.LogError("CSV 파일 로딩 중 오류 발생: " + err.Message);
        }
    }

    // DataManager에서 로드된 데이터를 가져갈 수 있도록 public 메서드 추가
    public List<Dictionary<string, string>> GetLoadedData()
    {
        return _loadedData;
    }
}