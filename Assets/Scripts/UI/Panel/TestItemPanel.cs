using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TestItemPanel : CellLayout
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
        List<string> names = new List<string> { "I1", "I2", "I3" };
        List<Sprite> icons = new List<Sprite> { null, null, null };

        ItemPanelCell enemyCell = cell.GetComponent<ItemPanelCell>();

        if (enemyCell != null && index < names.Count && index < icons.Count)
        {
            // 셀에 데이터 설정
            enemyCell.SetCell(names[index], icons[index]);
        }
        #endregion
    }
}
