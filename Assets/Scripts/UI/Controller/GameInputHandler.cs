using UnityEngine;

public class GameInputHandler : MonoBehaviour
{
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            var pauseMenu = UIManager.Instance.GetPanel<PauseMenuController>(UIPanelType.PauseMenuPanel);
            if (pauseMenu != null)
            {
                // TODO: 게임 일시정지
                pauseMenu.Toggle(); // 열려있으면 닫고, 닫혀있으면 열기
            }
        }
    }
}