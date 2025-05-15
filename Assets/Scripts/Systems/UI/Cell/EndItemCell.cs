using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EndItemCell : MonoBehaviour
{
    [Header("UI 참조")]
    [SerializeField] private Image iconImage;             // 아이템 아이콘
    [SerializeField] private TMP_Text nameText;           // 아이템 이름
    [SerializeField] private TMP_Text infoText;           // 아이템 설명
    [SerializeField] private TMP_Text[] statTexts;        // [0]: 개수, [1]: 적용 스탯, [2]: 효과

    public void Setup(ItemData data)
    {
        if (data == null)
        {
            Debug.LogWarning("[EndItemCell] 전달된 ItemData가 null입니다.");
            return;
        }

        nameText.text = data.Item_Name ?? "이름 없음";
        infoText.text = data.Item_Info ?? "";

        if (statTexts.Length < 3)
        {
            Debug.LogWarning("[EndItemCell] statTexts 배열의 길이가 부족합니다. 최소 3개 필요.");
            return;
        }

        statTexts[0].text = $"{data.Item_Amount}개";
        statTexts[1].text = data.Item_Stat ?? "적용 -";
        statTexts[2].text = data.Item_Effect ?? "효과 -";

        // 아이콘 설정 예시
        if (iconImage != null)
        {
            iconImage.sprite = Resources.Load<Sprite>($"Sprites/Item/{data.ID}");
        }
    }
}