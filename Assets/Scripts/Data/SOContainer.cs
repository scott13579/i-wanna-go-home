using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Serialization;

// 아이템 데이터를 관리하는 ScriptableObject
[CreateAssetMenu(fileName = "ItemData", menuName = "ScriptableObjects/ItemData")]
public class ItemDataSO : ScriptableObject
{
    public List<ItemData> itemList;

    public ItemData FindItem(int id)
    {
        return itemList.Find(item => item.ID == id);
    }
}

// 적 데이터를 관리하는 ScriptableObject
[CreateAssetMenu(fileName = "MonsterData", menuName = "ScriptableObjects/MonsterData")]
public class MonsterDataSO : ScriptableObject
{
    public List<MonsterData> monsterList;

    public MonsterData FindMonster(int id)
    {
        return monsterList.Find(monster => monster.ID == id);
    }
}

// 스테이지 데이터를 관리하는 ScriptableObject
[CreateAssetMenu(fileName = "StageData", menuName = "ScriptableObjects/StageData")]
public class StageDataSO : ScriptableObject
{
    public List<StageData> stageList;

    public StageData FindStage(int id)
    {
        return stageList.Find(stage => stage.ID == id);
    }
}

// 모든 데이터 ScriptableObject들을 담는 컨테이너
[CreateAssetMenu(fileName = "Container", menuName = "ScriptableObjects/Container")]
public class SOContainer : ScriptableObject
{
    public ItemDataSO itemData;
    public MonsterDataSO monsterData;
    public StageDataSO stageData;
}