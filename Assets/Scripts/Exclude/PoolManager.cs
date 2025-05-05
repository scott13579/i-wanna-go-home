using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoolManager : Singleton<PoolManager>
{
    Dictionary<string, Queue<GameObject>> pools = new();

    public GameObject Get(string id) { /* ... */ return null; }
    public void Return(string id, GameObject go) { /* ... */ }
}
