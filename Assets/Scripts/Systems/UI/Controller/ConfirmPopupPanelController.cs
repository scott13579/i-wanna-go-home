using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class ConfirmPopupPanelController : MonoBehaviour
{
    [Header("UI 요소")]
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI messageText;
    public Button confirmButton;
    public Button cancelButton;
    public TextMeshProUGUI confirmButtonText;
    public TextMeshProUGUI cancelButtonText;

    private Action onConfirm;
    private Action onCancel;

    private void Awake()
    {
        confirmButton.onClick.AddListener(() =>
        {
            onConfirm?.Invoke();
            gameObject.SetActive(false);
        });

        cancelButton.onClick.AddListener(() =>
        {
            onCancel?.Invoke();
            gameObject.SetActive(false);
        });
    }

    public void Show(string title, string message, Action onConfirm, Action onCancel = null,
        string confirmText = "확인", string cancelText = "취소")
    {
        titleText.text = title;
        messageText.text = message;
        confirmButtonText.text = confirmText;
        cancelButtonText.text = cancelText;

        this.onConfirm = onConfirm;
        this.onCancel = onCancel;

        gameObject.SetActive(true);
    }
}
