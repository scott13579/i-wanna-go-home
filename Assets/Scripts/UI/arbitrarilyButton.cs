using UnityEngine;

public class arbitrarilyButton : MonoBehaviour{
    public void OpenMainScene() {
        SceneLoader.Instance.LoadScene("TestMainScene", new LobbyUIContext());
    }
    public void OpenTestGameScene() {
        SceneLoader.Instance.LoadScene("TestGameScene", new GameUIContext());
    }
}
