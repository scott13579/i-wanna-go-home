using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Toggle))]
public class UIToggleSFX : MonoBehaviour
{
    [SerializeField] private AudioClipType clipType = AudioClipType.Toggle; 

    private void Awake()
    {
        var toggle = GetComponent<Toggle>();
        toggle.onValueChanged.AddListener(_ =>
        {
            AudioManager.Instance.PlaySFX(clipType);
        });
    }
}