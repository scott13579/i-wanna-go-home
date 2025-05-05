using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndPanelController : MonoBehaviour
{
    [SerializeField] private Button restartButton;
    [SerializeField] private Button exitButton;
    [SerializeField] private Button optionsButton;
    [SerializeField] private Button mainButton;

    private void Start()
    {
        restartButton.onClick.AddListener(OnRestartClicked);
        exitButton.onClick.AddListener(OnExitClicked);
        optionsButton.onClick.AddListener(OnOptionsClicked);
        mainButton.onClick.AddListener(OnMainClicked);
    }

    private void OnRestartClicked()
    {
        SceneTransitionData.NextScene = "Game Scene";
        SceneManager.LoadScene("Loading Scene");
    }

    private void OnExitClicked()
    {
        Debug.Log("게임 종료");
        // TODO: 게임 종료
    }

    private void OnOptionsClicked()
    {
        Debug.Log("옵션 패널 열기 (미구현)");
        // TODO: 옵션 패널이 구현되면 UI 패널 관리 코드 추가
    }
    
    private void OnMainClicked()
    {
        SceneTransitionData.NextScene = "Main Scene";
        SceneManager.LoadScene("Loading Scene");
    }
}