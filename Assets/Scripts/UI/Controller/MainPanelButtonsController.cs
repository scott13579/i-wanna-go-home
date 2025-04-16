using UnityEngine;

public class MainPanelButtonsController : MonoBehaviour
{
    public void onClickGameStartButton()
    {
        SceneLoader.Instance.LoadScene("TestGameLoadingScene");
    }
}
