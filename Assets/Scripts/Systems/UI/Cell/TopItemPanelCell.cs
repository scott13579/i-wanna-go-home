using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TopItemPanelCell : MonoBehaviour
{
    [SerializeField] TMP_Text nameText;
    [SerializeField] Image iconImage;

    public void SetCell(string name, Sprite icon)
    {
        nameText.text = name;
        iconImage.sprite = icon;
    }


}
