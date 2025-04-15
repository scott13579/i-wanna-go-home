using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class PanelInfo : MonoBehaviour
{
    public enum CellSetType { None,A,B };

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

    GridLayoutGroup gridLayoutGroup;
    [SerializeField] GameObject cellPrefabObj;
    List<GameObject> cellObjList = new(); // 생성한 셀 리스트

    
    private void Awake()
    {
        // GridLayoutGroup 기본 설정
        if (!contentRange_Image.gameObject.TryGetComponent(out gridLayoutGroup))
        {
            // 없으면 새로 추가
            gridLayoutGroup = contentRange_Image.gameObject.AddComponent<GridLayoutGroup>();
        }

        gridLayoutGroup.childAlignment = TextAnchor.MiddleCenter;
        gridLayoutGroup.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        gridLayoutGroup.constraintCount = 4;


        // 기존 셀 제거
        foreach (var cell in cellObjList)
        {
            Destroy(cell);
        }
        cellObjList.Clear();
    }

    protected virtual void Start()
    {
        // 타입에 맞는 셀 프리팹 가져오기
        cellPrefabObj = PanelManager.Instance.GetPanelSet(panelType).cellPrefab;


        GenerateCells();
    }

    void GenerateCells()
    {      
        // 패널 영역 사이즈
        RectTransform rect = contentRange_Image.rectTransform;
        float width = rect.rect.width;
        float height = rect.rect.height;
        Debug.Log($"배경 범위: {width}, {height}");

        // 최소 셀 크기 (너무 작아지면 UI가 망가지니까 최소 한도 정함)
        float minCellSize = 30f;

        // 셀 크기 계산
        float availableWidth = width - (colNum + 1) * spacing;
        float availableHeight = height - (rowNum + 1) * spacing;

        float cellWidth = Mathf.Floor(availableWidth / colNum);
        float cellHeight = Mathf.Floor(availableHeight / rowNum);

        // 너무 작아지면 최소 크기로 제한
        cellWidth = Mathf.Max(cellWidth, minCellSize);
        cellHeight = Mathf.Max(cellHeight, minCellSize);

        // 셀 크기 적용
        gridLayoutGroup.cellSize = new Vector2(cellWidth, cellHeight);
        gridLayoutGroup.spacing = new Vector2(spacing, spacing);

        Debug.Log($"셀 크기: {gridLayoutGroup.cellSize}, 간격: {gridLayoutGroup.spacing}");



        // 지그재그나 중앙 정렬 때문에 수동 배치 필요할 수 있음
        if (setType == CellSetType.None)
        {
            gridLayoutGroup.enabled = true;

            for (int i = 0; i < rowNum * colNum; i++)
            {
                GameObject cell = Instantiate(cellPrefabObj, contentRange_Image.transform);
                cellObjList.Add(cell);
            }
        }
        else
        {
            gridLayoutGroup.enabled = false;

            for (int row = 0; row < rowNum; row++)
            {
                int currentColNum = colNum;

                if (setType == CellSetType.A && row % 2 == 0)
                    currentColNum = colNum - 1; // A 타입: 위아래 짧은 줄
                else if (setType == CellSetType.B && row % 2 == 1)
                    currentColNum = colNum - 1; // B 타입: 가운데 짧은 줄

               // float xOffset = (width - (currentColNum * cellWidth + (currentColNum - 1) * spacing)) / 2;
               // float yOffset = -row * (cellHeight + spacing);

                // 수정
                float xOffset = spacing + (width - (currentColNum * cellWidth + (currentColNum + 1) * spacing)) / 2;
                float yOffset = -spacing - row * (cellHeight + spacing);

                for (int col = 0; col < currentColNum; col++)
                {
                    GameObject cell = Instantiate(cellPrefabObj, contentRange_Image.transform);
                    cellObjList.Add(cell);

                    RectTransform rt = cell.GetComponent<RectTransform>();
                    rt.anchorMin = new Vector2(0, 1);
                    rt.anchorMax = new Vector2(0, 1);
                    rt.pivot = new Vector2(0, 1);

                    float x = xOffset + col * (cellWidth + spacing);
                    float y = yOffset;

                    rt.anchoredPosition = new Vector2(x, y);
                    rt.sizeDelta = new Vector2(cellWidth, cellHeight);
                }
            }
        }
    }
    // 셀 사이즈 구해서 저장하는 함수
    // contentRange_Image의 크기안에 셀 사이즈에 맞게 행열과 간격 맞춰서 셀 생성
    // CellSetType에 따라 정렬 형태 변경
    /* 예시
    None
    ㅁㅁㅁㅁ
    ㅁㅁㅁㅁ
    ㅁㅁㅁㅁ

    A
     ㅁㅁㅁ
    ㅁㅁㅁㅁ
     ㅁㅁㅁ

    B
    ㅁㅁㅁㅁ
     ㅁㅁㅁ
    ㅁㅁㅁㅁ
    */

}
