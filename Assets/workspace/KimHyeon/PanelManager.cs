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
    // 싱글톤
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

    // 모든 패널 프리팹 초기저장
    // 모든 셀 프리팹 초기저장
    // -> 패널과 해당 패널의 셀은 세트로 묶어서 인스펙터에서 할당 가능하게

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
