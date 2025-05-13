using UnityEngine;
using DG.Tweening;

public class PauseMenuController : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup; // 투명도와 입력처리용
    [SerializeField] private float duration = 0.25f;

    private bool isOpen = false;

    private void Awake()
    {
        // canvasGroup.alpha = 0f;
        // canvasGroup.interactable = false;
        // canvasGroup.blocksRaycasts = false;
        // gameObject.SetActive(false); // 확실히 꺼두기
    }

    public void Open()
    {
        gameObject.SetActive(true);
        canvasGroup.DOFade(1f, duration);
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
        isOpen = true;
    }

    public void Close()
    {
        // canvasGroup.DOFade(0f, duration).OnComplete(() =>
        // {
        //     canvasGroup.interactable = false;
        //     canvasGroup.blocksRaycasts = false;
        //     gameObject.SetActive(false);
        // });
        // isOpen = false;

        GameManager.Instance.TogglePause();
    }

    public void Toggle()
    {
        if (isOpen) Close();
        else Open();
    }
}