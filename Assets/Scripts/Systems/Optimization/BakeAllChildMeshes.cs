using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;

#if UNITY_EDITOR

public class BakeAllChildMeshes : MonoBehaviour
{
    [ContextMenu("🔧 Bake And Create Prefab (Safe Material Mapping + Collider)")]
    public void BakeAndCreatePrefab()
    {
        MeshFilter[] meshFilters = GetComponentsInChildren<MeshFilter>(true);
        Dictionary<Material, List<CombineInstance>> materialToCombines = new();
        List<CombineInstance> colliderCombines = new(); // MeshCollider 용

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

            // MeshCollider가 붙어 있으면 collider용 리스트에 추가
            if (mf.GetComponent<MeshCollider>() != null)
            {
                CombineInstance colliderCI = new CombineInstance
                {
                    mesh = mf.sharedMesh,
                    subMeshIndex = 0,
                    transform = mf.transform.localToWorldMatrix
                };
                colliderCombines.Add(colliderCI);
            }
        }

        if (materialToCombines.Count == 0)
        {
            Debug.LogWarning("❌ 병합할 메시가 없습니다.");
            return;
        }

        // 머티리얼별로 메시 병합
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
        combinedMesh.CombineMeshes(finalCombineList.ToArray(), false, false); // 서브메시 유지

        // 콜라이더 메시 병합
        Mesh colliderMesh = null;
        if (colliderCombines.Count > 0)
        {
            colliderMesh = new Mesh();
            colliderMesh.name = gameObject.name + "_Collider";
            colliderMesh.CombineMeshes(colliderCombines.ToArray(), true, true);
        }

        // 저장
        string folder = "Assets/Models";
        if (!Directory.Exists(folder))
            Directory.CreateDirectory(folder);

        string meshPath = $"{folder}/{combinedMesh.name}.asset";
        AssetDatabase.CreateAsset(combinedMesh, meshPath);

        if (colliderMesh != null)
        {
            string colliderPath = $"{folder}/{colliderMesh.name}.asset";
            AssetDatabase.CreateAsset(colliderMesh, colliderPath);
        }

        GameObject bakedGO = new GameObject(combinedMesh.name);
        bakedGO.transform.position = transform.position;

        var mfFinal = bakedGO.AddComponent<MeshFilter>();
        var mrFinal = bakedGO.AddComponent<MeshRenderer>();

        mfFinal.sharedMesh = combinedMesh;
        mrFinal.sharedMaterials = finalMaterialList.ToArray();

        // 콜라이더 생성
        if (colliderMesh != null)
        {
            var meshCol = bakedGO.AddComponent<MeshCollider>();
            meshCol.sharedMesh = colliderMesh;
            meshCol.convex = false; // 필요 시 true로
        }

        string prefabPath = $"{folder}/{combinedMesh.name}.prefab";
        PrefabUtility.SaveAsPrefabAsset(bakedGO, prefabPath);

        GameObject.DestroyImmediate(bakedGO);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"✅ 프리팹 저장 완료: {prefabPath}");
    }
}
#endif
