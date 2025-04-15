using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TestTopItemPanel : CellLayout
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
        List<string> names = new List<string> { "T1", "T2", "T3" };
        List<Sprite> icons = new List<Sprite> { null, null, null };

        TopItemPanelCell enemyCell = cell.GetComponent<TopItemPanelCell>();

        if (enemyCell != null && index < names.Count && index < icons.Count)
        {
            // 셀에 데이터 설정
            enemyCell.SetCell(names[index], icons[index]);
        }
        #endregion
    }
}
