using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StageTest : PersistentMonoSingleton<StageTest>
{
    private void Start()
    {
        GameManager gameManager = GameManager.Instance;
    }

    public void TestGameStart()
    {
        GameManager.Instance.TestSetEnemyData();
        GameManager.Instance.OnNextStageStart();
        gameObject.SetActive(false);
    }
}
