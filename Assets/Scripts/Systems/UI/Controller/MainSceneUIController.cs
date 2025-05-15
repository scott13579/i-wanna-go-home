using UnityEngine;

namespace Systems.UI.Controller
{
    public class MainSceneUIController:MonoBehaviour
    {
        private void Start()
        {
            UIManager.Instance.ShowPanel(UIPanelType.MainMenuPanel);
            UIManager.Instance.ShowPanel(UIPanelType.Logo);
        }

    }
}