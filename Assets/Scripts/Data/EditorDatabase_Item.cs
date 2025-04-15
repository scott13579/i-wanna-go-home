using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "NewDB_Item", menuName = "SB/Item")]
public class EditorDatabase_Item : ScriptableObject
{
    public List<EditorDB_Item> db = new();
}

