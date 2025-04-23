using DG.Tweening;
using UnityEngine;

public class MainPanelButtonsController : MonoBehaviour
{
    // private RectTransform inventoryPanel;
    // private RectTransform settingsPanel;
    //
    //
    // [SerializeField] private float slideDistance = 2000f;
    // [SerializeField] private float duration = 0.3f;
    //
    // private void Start()
    // {
    //     // UIManager로부터 RectTransform 받아오기
    //     inventoryPanel = UIManager.Instance.GetPanel<RectTransform>(UIPanelType.InventoryPanel);
    //     settingsPanel = UIManager.Instance.GetPanel<RectTransform>(UIPanelType.SettingsPanel);
    // }
    //
    // public void onClickGameStartButton()
    // {
    //     SceneLoader.Instance.LoadScene("TestGameLoadingScene");
    // }
    //
    // public void onClickInventoryButton()
    // {
    //     inventoryPanel.DOAnchorPos(Vector2.zero, duration)
    //         .SetEase(Ease.OutBack, overshoot: 1.0f); // 패널 튕기는 강도 조절
    // }
    //
    // public void onClickSettingsButton()
    // {
    //     settingsPanel.DOAnchorPos(Vector2.zero, duration)
    //         .SetEase(Ease.OutBack, overshoot: 1.0f);
    // }
    
    private void Update()
    {
        // 마우스 or 키보드 어떤 것이든 입력을 받으면 메인 패널 변환
        if (Input.anyKeyDown || Input.GetMouseButtonDown(0) || Input.touchCount > 0)
        {
            // TODO: Touch to Start! --> 메인 메뉴 UI표시
            // 일단은 LoadingScene이후 게임 씬으로 전환으로 구현
            Debug.Log("씬 전환");
            SceneLoader.Instance.LoadScene("Prototype Loading");
        }
    }
}