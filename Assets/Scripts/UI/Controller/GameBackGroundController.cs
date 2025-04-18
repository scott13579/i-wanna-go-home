using UnityEngine;
using DG.Tweening;

public class GameBackGroundController : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private float duration = 0.3f;

    private bool isVisible = false;

    private void Start()
    {
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        FindObjectOfType<ShopUIManager>()?.RegisterBackground(this);
    }


    public void Toggle()
    {
        if (isVisible)
        {
            canvasGroup.DOFade(0f, duration).OnComplete(() =>
            {
                canvasGroup.interactable = false;
                canvasGroup.blocksRaycasts = false;
            });
        }
        else
        {
            canvasGroup.DOFade(1f, duration).OnStart(() =>
            {
                canvasGroup.interactable = true;
                canvasGroup.blocksRaycasts = true;
            });
        }

        isVisible = !isVisible;
    }
}