using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class CellLayout : MonoBehaviour
{
    #region 패널 추가 방법
    // 1. 패널을 씬에 구현
    // 2. 패널에 "ㅇㅇPanel" 스크립트 작성 및 부착, CellLayout 상속, awake와 start 오버라이드, 셀 초기화용 OnCellCreated 오버라이드 작성
    // 3. 패널에 사용될 셀 프리팹 구현, "ㅇㅇPanel" 인스펙터에 알맞은 타입과 해당 셀 프리팹 할당
    // 4. 셀 프리팹에 "ㅇㅇCell" 스크립트 작성 및 부착, 셀에 필요한 UI요소 추가 및 인스펙터 할당, UI 초기화 함수 추가
    // 5. "ㅇㅇPanel" 에 작성했던 OnCellCreated 에서 각 셀별 초기화 실행
    #endregion

    public enum CellSetType { Normal, Honeycomb_A, Honeycomb_B };

    [Header("셀이 정렬될 범위 이미지 할당")]
    [SerializeField] Image contentRange_Image;

    [Header("패널의 타입 할당")]
    [SerializeField] UIPanelType panelType;

    [Header("표기될 셀 행과 열, 간격 지정")]
    [SerializeField] int rowNum;
    [SerializeField] int colNum;
    [SerializeField] float spacing;

    [Header("셀 정렬 방식 지정")]
    [SerializeField] CellSetType setType; // 셀 정렬 방식(지그재그등)

    [Header("셀 프리팹 할당")]
    [SerializeField] GameObject cellPrefab;

    GridLayoutGroup gridLayoutGroup;
    List<GameObject> cellObjList = new(); // 생성한 셀 리스트


    protected virtual void Awake()
    {
        SetGridLayoutGroup(); // 그리드 레이아웃 세팅

        CleanCell(); // 기존 셀 제거
    }

    protected virtual void Start()
    {
        GenerateCells();
    }

    void SetGridLayoutGroup()
    {
        // GridLayoutGroup 기본 설정
        if (!contentRange_Image.gameObject.TryGetComponent(out gridLayoutGroup))
        {
            // 없으면 새로 추가
            gridLayoutGroup = contentRange_Image.gameObject.AddComponent<GridLayoutGroup>();
        }

        gridLayoutGroup.childAlignment = TextAnchor.MiddleCenter;
        gridLayoutGroup.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        gridLayoutGroup.constraintCount = colNum;
    }

    void CleanCell()
    {
        // 기존 셀 제거
        foreach (var cell in cellObjList)
        {
            Destroy(cell);
        }
        cellObjList.Clear();
    }

    void GenerateCells() // 셀 생성
    {      
        // 패널 영역 사이즈
        RectTransform rect = contentRange_Image.rectTransform;
        float width = rect.rect.width;
        float height = rect.rect.height;
        Debug.Log($"배경 범위: {width}, {height}");

        // 셀 크기 계산 (가장자리 spacing 포함)
        float cellWidth = (width - (colNum + 1) * spacing) / colNum;
        float cellHeight = (height - (rowNum + 1) * spacing) / rowNum;
        gridLayoutGroup.cellSize = new Vector2(cellWidth, cellHeight);
        gridLayoutGroup.spacing = new Vector2(spacing, spacing);

        Debug.Log($"셀 크기: {gridLayoutGroup.cellSize}, 간격: {gridLayoutGroup.spacing}");

        // 지그재그나 중앙 정렬 때문에 수동 배치 필요할 수 있음
        if (setType == CellSetType.Normal)
        {
            gridLayoutGroup.enabled = true;

            for (int i = 0; i < rowNum * colNum; i++)
            {
                GameObject cell = Instantiate(cellPrefab, contentRange_Image.transform);
                cellObjList.Add(cell);

                OnCellCreated(cell, i);
            }
        }
        else
        {
            gridLayoutGroup.enabled = false;

            for (int row = 0; row < rowNum; row++)
            {
                int currentColNum = colNum;

                if (setType == CellSetType.Honeycomb_A && row % 2 == 0)
                    currentColNum = colNum - 1; // A 타입: 위아래 짧은 줄
                else if (setType == CellSetType.Honeycomb_B && row % 2 == 1)
                    currentColNum = colNum - 1; // B 타입: 가운데 짧은 줄

               // float xOffset = (width - (currentColNum * cellWidth + (currentColNum - 1) * spacing)) / 2;
               // float yOffset = -row * (cellHeight + spacing);

                // 수정
                float xOffset = spacing + (width - (currentColNum * cellWidth + (currentColNum + 1) * spacing)) / 2;
                float yOffset = -spacing - row * (cellHeight + spacing);

                for (int col = 0; col < currentColNum; col++)
                {
                    GameObject cell = Instantiate(cellPrefab, contentRange_Image.transform);
                    cellObjList.Add(cell);

                    RectTransform rt = cell.GetComponent<RectTransform>();
                    rt.anchorMin = new Vector2(0, 1);
                    rt.anchorMax = new Vector2(0, 1);
                    rt.pivot = new Vector2(0, 1);

                    float x = xOffset + col * (cellWidth + spacing);
                    float y = yOffset;

                    rt.anchoredPosition = new Vector2(x, y);
                    rt.sizeDelta = new Vector2(cellWidth, cellHeight);

                    OnCellCreated(cell, cellObjList.Count - 1);
                }
            }
        }
    }


    protected virtual void OnCellCreated(GameObject cell, int index) { } // 자식 클래스에서 오버라이드, 셀별 초기화 실행


}
