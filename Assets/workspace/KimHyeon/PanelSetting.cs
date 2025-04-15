using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class PanelInfo : MonoBehaviour
{
    [Header("셀이 정렬될 범위 이미지 할당")]
    [SerializeField] Image contentRange_Image;

    [Header("패널의 타입 할당")]
    [SerializeField] UIPanelType panelType;

    [Header("표기될 셀 행과 열, 간격 지정")]
    [SerializeField] int rowNum;
    [SerializeField] int colNum;
    [SerializeField] float spacing;

    GridLayoutGroup gridLayoutGroup;
    List<GameObject> cellObjList = new(); // 생성한 셀 리스트

    // 셀 사이즈 구하기

    private void Awake()
    {
        // GridLayoutGroup이 있는지 확인
        if (!contentRange_Image.gameObject.TryGetComponent(out gridLayoutGroup))
        {
            // 없으면 새로 추가
            gridLayoutGroup = contentRange_Image.gameObject.AddComponent<GridLayoutGroup>();
        }

        gridLayoutGroup.childAlignment = TextAnchor.MiddleCenter;
        gridLayoutGroup.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        gridLayoutGroup.constraintCount = 4;
    }

}
