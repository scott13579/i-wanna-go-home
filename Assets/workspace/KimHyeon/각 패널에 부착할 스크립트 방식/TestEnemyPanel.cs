using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TestEnemyPanel : PanelInfo
{
    [Header("적의 이름과 아이콘 데이터")]
    [SerializeField] List<string> enemyNames;
    [SerializeField] List<Sprite> enemyIcons;


    protected override void Awake()
    {
        base.Awake();

        // 적의 이름과 아이콘 데이터 설정 (예시)
        enemyNames = new List<string> { "Goblin", "Orc", "Dragon" };
        enemyIcons = new List<Sprite> { null, null, null };
    }

    protected override void Start()
    {
        base.Start();
    }

    protected override void OnCellCreated(GameObject cell, int index)
    {
        base.OnCellCreated(cell, index);  // 부모 클래스의 기본 동작 호출

        // `EnemyPanelCell` 컴포넌트를 가져옴
        EnemyPanelCell enemyCell = cell.GetComponent<EnemyPanelCell>();

        if (enemyCell != null && index < enemyNames.Count && index < enemyIcons.Count)
        {
            // 셀에 데이터 설정
            enemyCell.SetCell(enemyNames[index], enemyIcons[index]);
        }
    }
}
