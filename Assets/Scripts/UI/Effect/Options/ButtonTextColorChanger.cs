using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class ButtonTextColorChanger : MonoBehaviour
{
    private Button _button;
    private TextMeshProUGUI _text;

    private Color _defaultColor = new Color32(0x5D, 0x56, 0x6A, 0xFF); // #5D566A
    private Color _selectedColor = Color.white;

    void Awake()
    {
        _button = GetComponent<Button>();
        _text = GetComponentInChildren<TextMeshProUGUI>();
        _text.color = _defaultColor;
    }

    void Update()
    {
        if (EventSystem.current.currentSelectedGameObject == gameObject)
        {
            _text.color = _selectedColor;
        }
        else
        {
            _text.color = _defaultColor;
        }
    }
}