using UnityEngine;

public class MainSceneInitializer : MonoBehaviour
{
    private void Awake()
    {
        UIManager.Instance.SetContext(new LobbyUIContext());
    }
}
