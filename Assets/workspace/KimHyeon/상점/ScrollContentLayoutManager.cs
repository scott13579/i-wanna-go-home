using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using static ShopManager;

public class ScrollContentLayoutManager : MonoBehaviour
{
    // 본 스크립트는 On 되있는 매니저에 부착할 것
    [Header("필수 할당")]
    [SerializeField] GameObject cellPrefab; // content 셀 프리팹
    RectTransform cellRect;
    float cellWidth;  // 각 셀의 너비
    float cellHeight; // 각 셀의 높이

    [SerializeField] GameObject content; // content (부모 오브젝트)
    [SerializeField] RectTransform contentRectTransform;

    [SerializeField] ScrollRect scrollRect;

    List<GameObject> pool = new List<GameObject>(); // 오브젝트 풀링 리스트


    [Header("필수 입력")]
    [SerializeField, Tooltip("가로 셀 개수")] int cellRowCount;
    [SerializeField, Tooltip("세로 줄 개수")] int cellColCount;
    [SerializeField] float spacing;     // 셀 간의 간격

    int totalCells;
    Image[] createCell_ImageArray;
    int createCellCount;


    private float contentWidth; // 콘텐츠 너비
    private float contentHeight; // 콘텐츠 높이
    int lastStartIndex;


    

    [Header("추가 필요 정보")]
    ShopPanelController shopPanelController;
    bool needMore;
    // [SerializeField] Sprite normalClear, perfectClear; // 클리어 상태 아이콘

    private void Start()
    {
        scrollRect.onValueChanged.AddListener(OnScroll);

        // StageSelectPopSet(); //테스트
    }

    public void Init(ShopPanelController shopPanelController)
    {
        this.shopPanelController = shopPanelController;
    }

    public void StageSelectPopSet(int maxCellNum, Image[] createCell_ImageArray) // 최초 외부 호출
    {
        scrollRect.verticalNormalizedPosition = 1f;

        totalCells = maxCellNum;

        //createCellCount = cellColCount * cellRowCount;
        this.createCell_ImageArray = createCell_ImageArray;
        createCellCount = createCell_ImageArray.Length;

        if (totalCells > 0)
        {
            CellInfoSet();

            UpdateStages(GetStartIndex());
        }
    }


    void CellInfoSet()
    {
        cellRect = cellPrefab.GetComponent<RectTransform>();

        // 셀 정보
        cellWidth = cellRect.sizeDelta.x;
        cellHeight = cellRect.sizeDelta.y;

        // 셀 좌상단 정렬
        cellRect.anchorMin = new Vector2(0, 1);
        cellRect.anchorMax = new Vector2(0, 1);
        cellRect.pivot = new Vector2(0, 1);

        // 코드 지정(인스펙터 할당 가능)
        if (totalCells <= 0)
        {
            Debug.LogError("TotalCells value is 0, Auto Set 1");
            totalCells = 1;
        }

        if (cellRowCount <= 0)
        {
            Debug.LogWarning("CellRowCount value is 0, Auto Set 1");
            cellRowCount = 1;
        }

        //if (createCellCount <= 0)
        //{
        //    Debug.LogWarning("CreateCellCount value is 0, Auto Set 1");
        //    createCellCount = 1;
        //}

        ContentSizeSet(); // 스크롤 사이즈 재적용
    }

    void ContentSizeSet()
    {
        contentWidth = (cellWidth + spacing) * cellRowCount - spacing; // 가로 크기 계산 (마지막 열 spacing 제거)

        int totalRows = Mathf.CeilToInt((float)totalCells / cellRowCount);
        contentHeight = (cellHeight + spacing) * totalRows - spacing; // 마지막 줄 아래쪽에 불필요한 spacing 제거


        // content 상단 정렬
        contentRectTransform.anchorMin = new Vector2(0.5f, 1);
        contentRectTransform.anchorMax = new Vector2(0.5f, 1);
        contentRectTransform.pivot = new Vector2(0.5f, 1);

        contentRectTransform.sizeDelta = new Vector2(contentWidth, contentHeight);
        contentRectTransform.anchoredPosition = new Vector2(0, 0);



        //if (createCellCount > totalCells) // 생성 셀 개수 보정
        //{
        //    createCellCount = totalCells;
        //}

        InitPool();
    }

    void InitPool()
    {
        pool.Clear();

        for (int i = 0; i < createCell_ImageArray.Length; i++) // 위 1줄 아래 2줄 버퍼
        {
            GameObject stageObj = createCell_ImageArray[i].transform.parent.parent.gameObject;//Instantiate(cellPrefab, content.transform);
            stageObj.SetActive(false); // 초기에는 비활성화
            pool.Add(stageObj);
        }

        CellPositionSet(0);
    }

    void CellPositionSet(int startRow)
    {
        // 셀들 위치 설정

        for (int i = 0; i < pool.Count; i++)
        {
            int row = (i + startRow * cellRowCount) / cellRowCount; // 시작 행을 기준으로 행 계산
            int col = (i + startRow * cellRowCount) % cellRowCount; // 열 계산

            float xPos = col * (cellWidth + spacing);   // 가로 위치
            float yPos = -row * (cellHeight + spacing); // 세로 위치 (위 → 아래)

            RectTransform rect = pool[i].GetComponent<RectTransform>();
            rect.anchoredPosition = new Vector2(xPos, yPos);
            pool[i].SetActive(true); // 초기 화면에 보이도록 활성화


            DragZone dragZone = pool[i].GetComponentInChildren<DragZone>(); // 드래그 관리를 위해
            if (dragZone != null)
                dragZone.Init(shopPanelController);
            DropZone dropZone = pool[i].GetComponentInChildren<DropZone>(); // 드랍 관리
            if (dropZone != null)
                dropZone.Init(shopPanelController);
            ShopDetailPopShow detailPop = pool[i].GetComponentInChildren<ShopDetailPopShow>(); // 상세팝업 관리
            if (detailPop != null)
                detailPop.Init(shopPanelController, i);
        }


    }




    private void OnScroll(Vector2 scrollPos)
    {
        // 기존의 시작 인덱스 계산 방식을 그대로 유지
        var startIndex = GetStartIndex();

        // 이전 인덱스와 같으면 아무 것도 하지 않음
        if (startIndex == lastStartIndex)
            return;

        // 항상 풀 전체를 재배치 - 셀 하나씩 이동시키지 않고 항상 전체 재배치
        ResetPoolLayout(startIndex);

        lastStartIndex = startIndex;
    }

    // 풀 전체를 해당 시작 인덱스에 맞게 재배치하는 단순 메서드
    private void ResetPoolLayout(int startIndex)
    {
        int startRow = startIndex / cellRowCount;

        // 각 셀을 직접 배치
        for (int i = 0; i < pool.Count; i++)
        {
            int globalIndex = startIndex + i;
            int row = (globalIndex) / cellRowCount;
            int col = (globalIndex) % cellRowCount;

            float xPos = col * (cellWidth + spacing);
            float yPos = -row * (cellHeight + spacing);

            RectTransform rect = pool[i].GetComponent<RectTransform>();
            rect.anchoredPosition = new Vector2(xPos, yPos);

            // 셀 내용 업데이트
            GameObject stageObj = pool[i];

            if (globalIndex >= totalCells)
            {
                stageObj.SetActive(false);
            }
            else
            {
                stageObj.SetActive(true);
                shopPanelController.ItemInventoryImageSet(startIndex, i);
                shopPanelController.ImageArrayReOrder(stageObj.transform.GetChild(0).GetChild(0).GetComponent<Image>(), stageObj.transform.GetChild(0).GetChild(1).GetComponent<TextMeshProUGUI>(), i);
            }
        }
    }

    int GetStartIndex() // 보일 셀 시작 인덱스 얻기
    {
        // 기존 코드 그대로 유지

        // 보이는 영역의 Rect
        Rect visibleRect = new Rect(
            scrollRect.content.anchoredPosition.x,
            scrollRect.content.anchoredPosition.y,
            contentRectTransform.rect.width,
            contentRectTransform.rect.height
        );

        // 셀 높이와 간격을 반영하여 보이는 영역에서 몇 번째 셀부터 시작하는지 계산
        float totalCellHeight = cellHeight + spacing;
        var startIndex = Mathf.FloorToInt(visibleRect.y / totalCellHeight);

        // 셀의 시작 인덱스를 cellRowCount에 맞게 조정
        startIndex = startIndex * cellRowCount;

        // 맨 위가 아니면 위쪽 버퍼 1줄을 반영 (시작 인덱스 조정)
        startIndex = Mathf.Max(0, startIndex - cellRowCount);

        // 맨 아래가 아니면 아래쪽 버퍼 1줄을 반영
        int totalRows = Mathf.CeilToInt((float)totalCells / cellRowCount);
        int maxStartIndex = Mathf.Max(0, (totalRows - (createCell_ImageArray.Length / cellRowCount)) * cellRowCount);
        startIndex = Mathf.Min(startIndex, maxStartIndex);

        return startIndex;
    }


    

    private void UpdateStages(int startIndex)
    {
        for (int i = 0; i < pool.Count; i++)
        {
            int stageLevel = startIndex + i;

            if (stageLevel >= totalCells)
            {
                pool[i].SetActive(false);
                continue;
            }

            GameObject stageObj = pool[i];

            stageObj.SetActive(true); // 현재 스테이지는 활성화

            shopPanelController.ItemInventoryImageSet(startIndex, i);
            shopPanelController.ImageArrayReOrder(stageObj.transform.GetChild(0).GetChild(0).GetComponent<Image>(), stageObj.transform.GetChild(0).GetChild(1).GetComponent<TextMeshProUGUI>(), i);
        }
    }







}
