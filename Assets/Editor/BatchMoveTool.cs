using UnityEditor;
using UnityEngine;

public class MoveObjectsByInput : EditorWindow {
    float moveX = 0f;
    float moveY = 0f;
    float moveZ = 0f;

    [MenuItem("Tools/Transform/Move Selected Objects")]
    public static void ShowWindow() {
        GetWindow<MoveObjectsByInput>("Move Objects");
    }

    private void OnGUI() {
        GUILayout.Label("이동할 거리 입력", EditorStyles.boldLabel);

        moveX = EditorGUILayout.FloatField("X", moveX);
        moveY = EditorGUILayout.FloatField("Y", moveY);
        moveZ = EditorGUILayout.FloatField("Z", moveZ);

        if (GUILayout.Button("이동하기")) {
            MoveSelectedObjects();
        }
    }

    private void MoveSelectedObjects() {
        foreach (GameObject obj in Selection.gameObjects) {
            Undo.RecordObject(obj.transform, "Move by input");
            obj.transform.position += new Vector3(moveX, moveY, moveZ);
        }

        Debug.Log($"이동 완료: ({moveX}, {moveY}, {moveZ})");
    }
}
