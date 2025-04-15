using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TestEnemyPanel : CellLayout
{

    protected override void Awake()
    {
        base.Awake();        
    }

    protected override void Start()
    {
        base.Start();
    }

    protected override void OnCellCreated(GameObject cell, int index)
    {
        // 각 셀별 초기화



        #region 예시
        List<string> enemyNames = new List<string> { "E1", "E2", "E3" };
        List<Sprite> enemyIcons = new List<Sprite> { null, null, null };

        EnemyPanelCell enemyCell = cell.GetComponent<EnemyPanelCell>();

        if (enemyCell != null && index < enemyNames.Count && index < enemyIcons.Count)
        {
            // 셀에 데이터 설정
            enemyCell.SetCell(enemyNames[index], enemyIcons[index]);
        }
        #endregion
    }
}
