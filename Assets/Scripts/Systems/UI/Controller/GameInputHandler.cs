// using UnityEngine;
// using UnityEngine.SceneManagement;
//
// public class GameInputHandler : MonoBehaviour
// {
//     private void Update()
//     {
//         // ESC → 일시정지 메뉴
//         if (Input.GetKeyDown(KeyCode.Escape))
//         {
//             // TODO: 게임 일시정지 시키기
//             var pauseMenu = UIManager.Instance.GetComponentFromPanel<PauseMenuController>(UIPanelType.PauseMenuPanel);
//             if (pauseMenu != null)
//                 pauseMenu.Toggle();
//         }
//
//         // FIXME: Space → 상점
//         if (Input.GetKeyDown(KeyCode.Space))
//         {
//             var shopPanel = UIManager.Instance.GetComponentFromPanel<ShopPanelController>(UIPanelType.ShopPanel);
//             if (shopPanel != null)
//                 shopPanel.Toggle();
//         }
//     }
// }