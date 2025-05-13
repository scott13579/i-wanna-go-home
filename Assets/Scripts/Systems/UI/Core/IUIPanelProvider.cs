using System.Collections.Generic;
using UnityEngine;

public interface IUIPanelProvider
{
    Dictionary<UIPanelType, UIElementInfo> GetPanelDefinitions();
}
