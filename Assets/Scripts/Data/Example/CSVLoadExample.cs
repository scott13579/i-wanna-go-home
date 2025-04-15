using UnityEngine;
using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using CsvHelper;
using CsvHelper.Configuration.Attributes;
using CsvHelper.Configuration;

[System.Serializable] 
public class ExStageData
{
    // 지역 변수로 할 시 매핑이 제대로 되지 않는 문제가 있음.
    // 해결법 1. 프로퍼티화 
    public int stageID { get; set; }
    public string stageName { get; set; }
    public int x { get; set; }
    public int y { get; set; }
    public int z { get; set; }
    public string description { get; set; }
}

// 해결법 2. CsvHelper의 ClassMap 기능 이용한 명시적 매핑
// 장점: 프로퍼티화 하지 않은 변수를 쓸 수 있음.
// 단점: Class를 하나 더 만들게 돼서 번거로움
public sealed class StageDataMap : ClassMap<ExStageData>
{
    public StageDataMap()
    {
        // 명시적으로 컬럼|Column|을 매핑함
        Map(m => m.stageID).Name("stageID");
        Map(m => m.stageName).Name("stageName");
        Map(m => m.x).Name("x");
        Map(m => m.y).Name("y");
        Map(m => m.z).Name("z");
        Map(m => m.description).Name("description");
    }
}

public class CSVLoadExample : MonoBehaviour
{
    // 불러올 CSV 파일 (인스펙터 창에서 Csv 파일 드래그 앤 드롭)
    [SerializeField] private TextAsset csvFileName;

    // 불러온 데이터를 저장할 리스트
    public List<ExStageData> data = new List<ExStageData>();
    
    void Start()
    {
        LoadData();
        PrintData();
    }

    // CSV 파일의 데이터 로드
    void LoadData()
    {
        try
        {
            // 파일을 읽기 위한 StringReader 생성
            using (var reader = new StringReader(csvFileName.text))
                // CsvReader 생성 (데이터 일관성: CultureInfo.InvariantCulture는 숫자 및 날짜 형식의 일관성을 유지하는 데 도움이 됩니다.)
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                // 불러온 데이터를 리스트 형태로 저장
                data = csv.GetRecords<ExStageData>().ToList();
            }
        }
        catch (Exception err)
        {
            Debug.LogError("CSV 파일 로딩 중 오류 발생: " + err.Message);
        }
    }

    // 불러온 CSV 파일 출력
    void PrintData()
    {
        foreach (var item in data)
        {
            Debug.Log(
                $"stageID: {item.stageID}, stageName: {item.stageName}, x: {item.x}, y: {item.y}, z: {item.z} description: {item.description}");
        }
    }
}
