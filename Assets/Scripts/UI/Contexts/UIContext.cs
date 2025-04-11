using System.Collections.Generic;
using UnityEngine;

public abstract class UIContext
{
    // UIManager에 필요한 패널만 알려주는 함수
    public abstract Dictionary<UIPanelType, GameObject> GetPanelPrefabs();
}
