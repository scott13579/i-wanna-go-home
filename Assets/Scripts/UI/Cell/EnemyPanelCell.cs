using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EnemyPanelCell : MonoBehaviour
{
    // 세 Cell이 겹치지만 수정 X -> 추후 유동적 변동을 위해서
    [SerializeField] TMP_Text nameText;
    [SerializeField] Image iconImage;

    public void SetCell(string name, Sprite icon)
    {
        nameText.text = name;
        iconImage.sprite = icon;
    }

}
