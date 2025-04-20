using UnityEngine;
using System.Collections.Generic;

// 스테이지 데이터를 관리하는 ScriptableObject 클래스
[CreateAssetMenu(fileName = "StageData", menuName = "ScriptableObjects/StageData")]
public class StageDataSO : ScriptableObject
{
    public List<StageData> stageList = new List<StageData>();

    // ID로 스테이지를 찾는 메서드
    public StageData FindStage(int id)
    {
        if (stageList == null)
        {
            Debug.LogWarning("[StageDataSO] Stage list is null when trying to find stage with ID: " + id);
            return null;
        }
        return stageList.Find(stage => stage.ID == id);
    }
}