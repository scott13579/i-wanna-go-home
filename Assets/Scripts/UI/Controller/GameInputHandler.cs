using UnityEngine;

public class GameInputHandler : MonoBehaviour
{
    private void Update()
    {
        // 일시정지 메뉴 열고 닫기
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            var pauseMenu = UIManager.Instance.GetPanel<PauseMenuController>(UIPanelType.PauseMenuPanel);
            if (pauseMenu != null)
            {
                // TODO: 게임 일시정지
                pauseMenu.Toggle(); // 열려있으면 닫고, 닫혀있으면 열기
            }
        }
        
        // test용으로 상점 열고 닫기
        if (Input.GetKeyDown(KeyCode.Space))
        {
            var shopPanel = UIManager.Instance.GetPanel<ShopPanelController>(UIPanelType.ShopPanel);
            if (shopPanel != null)
            {
                shopPanel.Toggle();
            }
        }
    }
}