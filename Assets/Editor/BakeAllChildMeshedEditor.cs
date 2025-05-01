// Assets/Editor/BakeAllChildMeshesEditor.cs
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(BakeAllChildMeshes))]
public class BakeAllChildMeshesEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        if (GUILayout.Button("Bake Skinned Meshes"))
        {
            BakeAllChildMeshes baker = (BakeAllChildMeshes)target;
            baker.BakeAndCreatePrefab();
        }
    }
}
