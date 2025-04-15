using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class PanelSet
{
    public UIPanelType panelType;
    public GameObject cellPrefab;               // 셀 프리팹
}

public class PanelManager : MonoBehaviour
{
    #region 싱글톤
    
    public static PanelManager Instance { get; private set; }

    private void Awake()
    {
        // 중복 인스턴스 방지
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject); // 필요시: 씬 전환 유지
    }

    #endregion

    #region 패널 추가 방법
    // 1. 패널을 씬에 구현
    // 2. 패널에 "ㅇㅇPanel" 스크립트 작성 및 부착, PanelInfo 상속, awake와 start 오버라이드, 셀 초기화용 OnCellCreated 오버라이드 작성
    // 3. 패널에 사용될 셀 프리팹 구현, PanelManager 인스펙터에 알맞은 타입과 해당 셀 프리팹 할당
    // 4. 셀 프리팹에 "ㅇㅇCell" 스크립트 작성 및 부착, 셀에 필요한 UI요소 추가 및 인스펙터 할당, UI 초기화 함수 추가
    // 5. "ㅇㅇPanel" 에 작성했던 OnCellCreated 에서 각 셀별 초기화 실행
    #endregion

    [Header("패널 타입별 셀 할당")]
    public List<PanelSet> panelSets = new List<PanelSet>();

    // 패널 타입에 따라 세트 가져오기
    public PanelSet GetPanelSet(UIPanelType panelType)
    {
        if (panelSets != null)
        {
            return panelSets.Find(set => set.panelType == panelType);
        }
          
        else
        {
            return null;
        }
          
    }
}
