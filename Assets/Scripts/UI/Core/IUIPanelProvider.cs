using System.Collections.Generic;

public interface IUIPanelProvider {
    Dictionary<UIPanelType, UIElementInfo> GetPanelDefinitions();
}
