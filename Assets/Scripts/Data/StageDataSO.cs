using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "TestData", menuName = "Scripts/Data/ScriptableObjects/GameData", order = 1)]
public class StageDataSO : ScriptableObject
{
    [System.Serializable]
    public struct ObjectData
    {
        public int stageID;
        public string objectName;
        public Vector3 position;
    }

    public List<ObjectData> objectDataList;

    public void ClearData()
    {
        objectDataList.Clear();
    }

    public void AddObjectData(int stageID, string objectName, Vector3 pos)
    {
        if (objectDataList == null)
        {
            objectDataList = new List<ObjectData>();
        }
        objectDataList.Add(new ObjectData { stageID = stageID, objectName = objectName, position = pos });
    }
}