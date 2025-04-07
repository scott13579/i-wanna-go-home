using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;

public class BakeAllChildMeshes : MonoBehaviour
{
    [ContextMenu("🔧 Bake And Create Prefab (Safe Material Mapping)")]
    public void BakeAndCreatePrefab()
    {
        MeshFilter[] meshFilters = GetComponentsInChildren<MeshFilter>(true);
        Dictionary<Material, List<CombineInstance>> materialToCombines = new();

        foreach (var mf in meshFilters)
        {
            var mr = mf.GetComponent<MeshRenderer>();
            if (mf.sharedMesh == null || mr == null) continue;

            var sharedMaterials = mr.sharedMaterials;
            int subMeshCount = mf.sharedMesh.subMeshCount;

            for (int i = 0; i < Mathf.Min(subMeshCount, sharedMaterials.Length); i++)
            {
                Material mat = sharedMaterials[i];
                if (mat == null) continue;

                CombineInstance ci = new CombineInstance
                {
                    mesh = mf.sharedMesh,
                    subMeshIndex = i,
                    transform = mf.transform.localToWorldMatrix
                };

                if (!materialToCombines.ContainsKey(mat))
                    materialToCombines[mat] = new List<CombineInstance>();

                materialToCombines[mat].Add(ci);
            }
        }

        if (materialToCombines.Count == 0)
        {
            Debug.LogWarning("❌ 병합할 메시가 없습니다.");
            return;
        }

        // 서브메시 단위로 머티리얼 분리하여 병합
        List<CombineInstance> finalCombineList = new();
        List<Material> finalMaterialList = new();

        foreach (var kvp in materialToCombines)
        {
            Mesh subMesh = new Mesh();
            subMesh.CombineMeshes(kvp.Value.ToArray(), true, true);
            CombineInstance ci = new CombineInstance
            {
                mesh = subMesh,
                transform = Matrix4x4.identity
            };
            finalCombineList.Add(ci);
            finalMaterialList.Add(kvp.Key);
        }

        Mesh combinedMesh = new Mesh();
        combinedMesh.name = gameObject.name + "_Combined";
        combinedMesh.CombineMeshes(finalCombineList.ToArray(), false, false); // false: 서브메쉬 분리 유지

        // 저장
        string folder = "Assets/Models";
        if (!Directory.Exists(folder))
            Directory.CreateDirectory(folder);

        string meshPath = $"{folder}/{combinedMesh.name}.asset";
        AssetDatabase.CreateAsset(combinedMesh, meshPath);

        GameObject bakedGO = new GameObject(combinedMesh.name);
        var mfFinal = bakedGO.AddComponent<MeshFilter>();
        var mrFinal = bakedGO.AddComponent<MeshRenderer>();

        mfFinal.sharedMesh = combinedMesh;
        mrFinal.sharedMaterials = finalMaterialList.ToArray();

        string prefabPath = $"{folder}/{combinedMesh.name}.prefab";
        PrefabUtility.SaveAsPrefabAsset(bakedGO, prefabPath);

        GameObject.DestroyImmediate(bakedGO);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"✅ 프리팹 저장 완료: {prefabPath}");
    }
}
