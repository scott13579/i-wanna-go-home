using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public static class JsonDataHandler
{
    // JSON으로 저장
    public static void Save<T>(T data, string fileName)
    {
        string path = GetPath(fileName);
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(path, json);
        //Debug.Log($"저장됨: {path}");
    }


    // JSON 데이터 로드, 실패 시 기본값 반환    
    public static T Load<T>(string fileName) where T : new()
    {
        string path = GetPath(fileName);

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            return JsonUtility.FromJson<T>(json);
        }
        else
        {
            Debug.LogWarning($"파일 없음: {path}, 기본값 생성");
            return new T(); // 기본 생성자로 빈 객체 반환
        }
    }

    // JSON 파일 전체 경로 반환
    private static string GetPath(string fileName)
    {
        return Path.Combine(Application.persistentDataPath, $"{fileName}.json");
    }
}
