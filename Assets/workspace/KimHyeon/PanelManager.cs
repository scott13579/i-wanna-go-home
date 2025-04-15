using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class PanelSet
{
    public UIPanelType panelType;              
    public GameObject panelPrefab;              // 패널 프리팹
    public GameObject cellPrefab;               // 셀 프리팹
}

public class PanelManager : Singleton<PanelManager>
{
    // 모든 패널 프리팹 초기저장
    // 모든 셀 프리팹 초기저장
    // -> 패널과 해당 패널의 셀은 세트로 묶어서 인스펙터에서 할당 가능하게

}
