using UnityEngine;

public interface IGameDataSO
{
    int ID { get; set; }
    string Name { get; set; }
    string Description { get; set; }
}

[System.Serializable]
public class ItemData : IGameDataSO
{
    public int ID { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public int Value;
}

[System.Serializable]
public class MonsterData : IGameDataSO
{
    public int ID { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public int Health;
    public Vector3 SpawnPosition;
}

[System.Serializable]
public class StageData : IGameDataSO
{
    public int ID { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public Vector3 Position;
}