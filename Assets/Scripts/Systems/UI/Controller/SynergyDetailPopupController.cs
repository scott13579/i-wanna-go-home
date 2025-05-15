using UnityEngine;
using TMPro;

public class SynergyDetailPopupController : MonoBehaviour
{
    [SerializeField] private TMP_Text synergyNameText;
    [SerializeField] private TMP_Text playerEffectText;
    [SerializeField] private TMP_Text enemyEffectText;

    public void Show(string name, string playerEffect, string enemyEffect, Vector2 screenPosition)
    {
        synergyNameText.text = name;
        playerEffectText.text = $"[플레이어 효과]\n{playerEffect}";
        enemyEffectText.text = $"[적 효과]\n{enemyEffect}";

        transform.position = screenPosition;
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}