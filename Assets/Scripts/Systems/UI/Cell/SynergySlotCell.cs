// SynergySlotCell.cs
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SynergySlotCell : MonoBehaviour
{
    [SerializeField] private TMP_Text synergyNameText;
    [SerializeField] private TMP_Text countText;
    [SerializeField] private Image backgroundImage; // ✅ 배경 강조용 (선택 사항)
    [SerializeField] private Image iconImage; // 시너지 아이콘용

    // 색상 정의
    private static readonly Color bronzeColor = new Color32(205, 127, 50, 255);   // 브론즈 (동색)
    private static readonly Color silverColor = new Color32(192, 192, 192, 255);  // 실버 (은색)
    private static readonly Color goldColor   = new Color32(255, 215, 0, 255);    // 골드 (금색)
    private static readonly Color grayColor   = Color.gray;                      // 미발동 (회색)

    // 슬롯 UI에 시너지 정보를 표시하는 메서드
    public void SetCell(string name, int currentCount, int requiredCount, Sprite icon, int stage)
    {
        synergyNameText.text = name;
        countText.text = $"{currentCount} / {requiredCount}";

        // 단계에 따라 색상 설정
        Color stageColor = stage switch
        {
            1 => bronzeColor,
            2 => silverColor,
            3 => goldColor,
            _ => grayColor
        };

        synergyNameText.color = stageColor;
        countText.color = stageColor;

        if (iconImage != null && icon != null)
        {
            iconImage.sprite = icon;
        }
    }
}