
using System.Collections.Generic;
using UnityEngine;

public class EditorDB_Item
{
    public int ID { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public int Value { get; set; }
}

public class EditorDB_Monster
{
    public int ID { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public int Health { get; set; }
    public Vector3 SpawnPosition { get; set; }
}

public class EditorDB_Stage
{
    public int ID { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public Vector3 Position { get; set; }
}

