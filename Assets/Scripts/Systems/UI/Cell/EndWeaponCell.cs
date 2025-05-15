using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EndWeaponCell : MonoBehaviour
{
    [Header("UI 참조")]
    [SerializeField] private Image iconImage;             // 무기 아이콘
    [SerializeField] private TMP_Text nameText;           // 무기 이름
    [SerializeField] private TMP_Text levelText;          // 무기 레벨
    [SerializeField] private TMP_Text infoText;           // 무기 설명
    [SerializeField] private TMP_Text[] statTexts;        // [0]: 공격력, [1]: 공격속도, [2]: 사거리

    public void Setup(WeaponData data)
    {
        if (data == null)
        {
            Debug.LogWarning("[EndWeaponCell] 전달된 WeaponData가 null입니다.");
            return;
        }

        nameText.text = data.Weapon_Name ?? "이름 없음";
        levelText.text = $"★ {data.Weapon_StarLevel}";
        infoText.text = data.Weapon_Info ?? "";

        if (statTexts.Length < 3)
        {
            Debug.LogWarning("[EndWeaponCell] statTexts 배열의 길이가 부족합니다. 최소 3개 필요.");
            return;
        }

        statTexts[0].text = $"x{data.Weapon_Attack_Multiplier:F1}";       // 공격력
        statTexts[1].text = $"x{data.Weapon_Attack_Speed_Multiplier:F1}"; // 공격속도
        statTexts[2].text = $"x{data.Weapon_Range_Multiplier:F1}";        // 사거리

        // 아이콘 로딩
        if (iconImage != null)
        {
            iconImage.sprite = Resources.Load<Sprite>($"Sprites/Weapon/{data.ID}");
        }
    }
}