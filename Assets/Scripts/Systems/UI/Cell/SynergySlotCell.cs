using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SynergySlotCell : MonoBehaviour
{
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text ratioText;
    [SerializeField] private Image iconImage;

    public void SetCell(string name, int currentCount, int threshold, Sprite icon = null)
    {
        nameText.text = name;
        ratioText.text = $"{currentCount}/{threshold}";
        iconImage.sprite = icon;
        iconImage.gameObject.SetActive(icon != null);
    }
}