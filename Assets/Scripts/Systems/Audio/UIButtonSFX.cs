using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class UIButtonSFX : MonoBehaviour
{
    [SerializeField] private AudioClipType clipType = AudioClipType.ButtonClick;

    private void Awake()
    {
        var btn = GetComponent<Button>();
        btn.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlaySFX(clipType);
        });
    }
}