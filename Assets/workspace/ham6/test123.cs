using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class test123 : MonoBehaviour
{
    // Start is called before the first frame update
    public void TestStart()
    {
        GameManager.Instance.gameProgressDataManager.GetEnemiesForLevel();
        
        GameManager.Instance.synergyManager.UpdateSynergies(GameManager.Instance.gameProgressDataManager);
    }
}
