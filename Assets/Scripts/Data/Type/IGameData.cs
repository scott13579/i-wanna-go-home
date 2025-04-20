using UnityEngine;

public interface IGameData
{
    int ID { get; set; }
    string Name { get; set; }
    string Description { get; set; }
}

[System.Serializable]
public class ItemData : IGameData
{
    public int ID { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public int Value;
}

[System.Serializable]
public class MonsterData : IGameData
{
    public int ID { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public int Health;
    public Vector3 SpawnPosition;
}

[System.Serializable]
public class StageData : IGameData
{
    public int ID { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public Vector3 Position;
}