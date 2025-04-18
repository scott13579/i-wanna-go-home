using UnityEngine;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using CsvHelper;
using System.IO;
using UnityEngine.Serialization;

public class DataManager : MonoBehaviour
{
    
    // 1. 기능상 static class 구현 고려
    
    [SerializeField] private LoadCSVGeneric loadCSVGeneric;
    [SerializeField] private SOContainer soContainer; // 컨테이너 ScriptableObject 연결
    [SerializeField] private GameObject testCubePrefab; // 테스트용 Cube 프리팹을 연결할 변수

    [SerializeField] private TextAsset[] csvFiles; // 에디터에서 CSV 파일을 할당할 변수

    private Dictionary<string, List<Dictionary<string, string>>> _loadedCsvData = new Dictionary<string, List<Dictionary<string, string>>>();

    void Start()
    {
        LoadAllCsvData();
        ApplyDataToScriptableObjects();
    }

    private void LoadAllCsvData()
    {
        _loadedCsvData.Clear();
        foreach (var csvFile in csvFiles)
        {
            if (csvFile != null)
            {
                string fileName = Path.GetFileNameWithoutExtension(csvFile.name);
                _loadedCsvData[fileName] = loadCSVGeneric.LoadData(csvFile);
            }
            else
            {
                Debug.LogError("할당되지 않은 CSV 파일이 있습니다.");
            }
        }
    }

    private void ApplyDataToScriptableObjects()
    {
        if (soContainer == null)
        {
            Debug.LogError("GameDataContainerSO ScriptableObject가 연결되지 않았습니다.");
            return;
        }

        LoadItemData();
        LoadMonsterData();
        LoadStageData();
    }

    private void LoadItemData()
    {
        if (soContainer.itemData == null) return;
        soContainer.itemData.itemList = new List<ItemData>();

        if (_loadedCsvData.ContainsKey("Item")) // CSV 파일 이름에 맞춰 변경
        {
            foreach (var row in _loadedCsvData["Item"])
            {
                if (row.ContainsKey("ID") && row.ContainsKey("Name") && row.ContainsKey("Value"))
                {
                    int id = int.Parse(row["ID"]);
                    string name = row["Name"];
                    string description = row["Description"];
                    int value = int.Parse(row["Value"]);
                    soContainer.itemData.itemList.Add(new ItemData { ID = id, Name = name, Description = description, Value = value });
                }
                else
                {
                    Debug.LogWarning("ItemData CSV에 필요한 컬럼이 없습니다.");
                }
            }
        }
    }

    private void LoadMonsterData()
    {
        if (soContainer.monsterData == null) return;
        soContainer.monsterData.monsterList = new List<MonsterData>();

        if (_loadedCsvData.ContainsKey("Monster")) // CSV 파일 이름에 맞춰 변경
        {
            foreach (var row in _loadedCsvData["Monster"])
            {
                if (row.ContainsKey("ID") && row.ContainsKey("Name") && row.ContainsKey("Description") && row.ContainsKey("Health") && row.ContainsKey("SpawnPosition"))
                {
                    int id = int.Parse(row["ID"]);
                    string name = row["Name"];
                    string description = row["Description"];
                    int health = int.Parse(row["Health"]);
                    Vector3 spawnPos = ParseVector3(row["SpawnPosition"]);
                    soContainer.monsterData.monsterList.Add(new MonsterData { ID = id, Name = name, Description = description, Health = health, SpawnPosition = spawnPos });
                }
                else
                {
                    Debug.LogWarning("MonsterData CSV에 필요한 컬럼이 없습니다.");
                }
            }
        }
    }

    private void LoadStageData()
    {
        if (soContainer.stageData == null) return;
        soContainer.stageData.stageList = new List<StageData>();

        if (_loadedCsvData.ContainsKey("Stage")) // CSV 파일 이름에 맞춰 변경
        {
            foreach (var row in _loadedCsvData["Stage"])
            {
                if (row.ContainsKey("ID") && row.ContainsKey("Name") && row.ContainsKey("Description") && row.ContainsKey("Position"))
                {
                    int id = int.Parse(row["ID"]);
                    string name = row["Name"];
                    string description = row["Description"];
                    Vector3 position = ParseVector3(row["Position"]);
                    soContainer.stageData.stageList.Add(new StageData { ID = id, Name = name, Description = description, Position = position});
                }
                else
                {
                    Debug.LogWarning("StageData CSV에 필요한 컬럼이 없습니다.");
                }
            }
        }
    }

    private Vector3 ParseVector3(string vector3String)
    {
        // "(x, y, z)" 형태의 문자열을 Vector3로 파싱하는 함수
        if (string.IsNullOrEmpty(vector3String)) return Vector3.zero;
        vector3String = vector3String.Trim('(', ')');
        string[] values = vector3String.Split(',');
        if (values.Length == 3)
        {
            if (float.TryParse(values[0].Trim(), out float x) &&
                float.TryParse(values[1].Trim(), out float y) &&
                float.TryParse(values[2].Trim(), out float z))
            {
                return new Vector3(x, y, z);
            }
        }
        Debug.LogError($"Vector3 파싱 실패: {vector3String}");
        return Vector3.zero;
    }
}