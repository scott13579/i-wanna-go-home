// SynergySlotCell.cs
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SynergySlotCell : MonoBehaviour
{
    [SerializeField] private TMP_Text synergyNameText;
    [SerializeField] private TMP_Text countText;
    [SerializeField] private Image backgroundImage; // ✅ 배경 강조용 (선택 사항)

    // 슬롯 UI에 시너지 정보를 표시하는 메서드
    public void SetCell(string name, int currentCount, int requiredCount)
    {
        synergyNameText.text = name;
        countText.text = $"{currentCount} / {requiredCount}";

        bool isMaxed = currentCount >= requiredCount;

        // ✅ 텍스트 색상 강조
        countText.color = isMaxed ? Color.green : Color.white;

        // ✅ 배경 강조도 원하면 아래 활성화
        if (backgroundImage != null) 
            backgroundImage.color = isMaxed ? new Color(0.8f, 1f, 0.8f, 1f) : Color.white;
    }
}