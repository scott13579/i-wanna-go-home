using System;
using System.Collections.Generic;
using System.IO;
using DamageNumbersPro;
using UnityEngine;

public enum FontType
{
    DamagePlayer,
    DamageEnemy,
    Critical,
    Gold,
    // 필요한 다른 타입 추가
}

public static class DamageNumberHelper
{
    private const string ResourcePath = "FontPrefabs/DamageNumber";

    // 로드된 DamageNumber 프리팹들을 저장할 Dictionary
    private static Dictionary<FontType, DamageNumber> loadedPrefabs = new Dictionary<FontType, DamageNumber>();

    // 초기 로드 함수 (게임 시작 시 한 번 호출)
    public static void LoadAllPrefabs()
    {
        foreach (FontType type in Enum.GetValues(typeof(FontType)))
        {
            string path = Path.Combine(ResourcePath, type.ToString());
            DamageNumber prefab = Resources.Load<DamageNumber>(path);

            if (prefab != null)
            {
                loadedPrefabs[type] = prefab;
                Debug.Log($"Loaded Damage Number Prefab: {type} from {path}");
            }
            else
            {
                Debug.LogError($"Failed to load Damage Number Prefab: {type} from {path}");
            }
        }
    }

    // 데미지 숫자를 띄우는 스태틱 함수
    public static DamageNumber ShowNumberInt(FontType type, Vector3 worldPosition, int value)
    {
        if (loadedPrefabs.TryGetValue(type, out DamageNumber prefab))
        {
            // 로드된 프리팹의 Spawn 함수를 호출합니다.
            return prefab.Spawn(worldPosition, value);
        }
        else
        {
            Debug.LogError($"Damage Number Prefab '{type}' is not loaded.");
            return null; // 로드되지 않았으면 null 반환
        }
    }

    // 소수점용 오버로드 추가
    public static DamageNumber ShowNumberFloat(FontType type, Vector3 worldPosition, float value)
    {
         if (loadedPrefabs.TryGetValue(type, out DamageNumber prefab))
         {
             return prefab.Spawn(worldPosition, value);
         }
         else
         {
             Debug.LogError($"Damage Number Prefab '{type}' is not loaded.");
             return null;
         }
    }
}
