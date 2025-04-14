using UnityEngine;

public interface IDataSO
{
    int ID { get; set; }
    string Name { get; set; }
    string Description { get; set; }
}

[System.Serializable]
public struct ItemData : IDataSO
{
    public int ID { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public int Value;
    
}

[System.Serializable]
public struct MonsterData : IDataSO
{
    public int ID { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public int Health;
    public Vector3 SpawnPosition;
    
}

[System.Serializable]
public struct StageData : IDataSO
{
    public int ID { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public Vector3 Position;
}