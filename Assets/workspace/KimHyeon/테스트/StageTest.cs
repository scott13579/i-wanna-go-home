using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StageTest : MonoBehaviour
{
    public void TestGameStart()
    {
        GameManager.Instance.SetEnemyData();
        GameManager.Instance.OnNextStageStart();
        gameObject.SetActive(false);
    }
}
