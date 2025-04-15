using UnityEngine;

public class MainPanelController : MonoBehaviour
{
    public void onClickGameStartButton()
    {
        SceneLoader.Instance.LoadScene("TestGameLoadingScene");
    }
}
