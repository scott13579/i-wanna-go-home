using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PanelManager : Singleton<PanelManager>
{
    [System.Serializable]
    public class PanelPrefabEntry
    {
        public PanelType type;
        public GameObject prefab;
    }

    [SerializeField] private List<PanelPrefabEntry> panelPrefabs;
    [SerializeField] private Transform panelRoot;

    private Dictionary<PanelType, GameObject> prefabDict = new Dictionary<PanelType, GameObject>();
    private Stack<PanelBase> panelStack = new Stack<PanelBase>();


    // 패널 프리팹 스크립트에 PanelBase 상속, PanelManager 인스펙터에 타입과 프리팹 등록

    private void Awake()
    {
        foreach (var entry in panelPrefabs)
        {
            prefabDict[entry.type] = entry.prefab;
        }
    }

    private void OnEnable()
    {
        UIEvents.OnShowPanel += Show;
        UIEvents.OnHidePanel += Hide;
    }

    private void OnDisable()
    {
        UIEvents.OnShowPanel -= Show;
        UIEvents.OnHidePanel -= Hide;
    }

    public void Show(PanelType type)
    {
        if (!prefabDict.ContainsKey(type))
        {
            Debug.LogWarning($"패널 프리팹이 없습니다: {type}");
            return;
        }

        GameObject newPanel = Instantiate(prefabDict[type], panelRoot);
        PanelBase panelBase = newPanel.GetComponent<PanelBase>();
        panelBase.panelType = type;
        panelStack.Push(panelBase);

        panelBase.Init(); // 타입별 초기화 실행
    }

    public void Hide(PanelBase panel)
    {
        if (panelStack.Count == 0) return;

        PanelBase top = panelStack.Peek();
        if (top == panel)
        {
            panelStack.Pop();
            Destroy(panel.gameObject);
        }
        else
        {
            Debug.LogWarning("가장 위의 패널이 아니면 닫을 수 없습니다.");
        }
    }


    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (panelStack.Count == 0) return;

            PanelBase top = panelStack.Peek();
            Hide(top);
        }
    }

}
