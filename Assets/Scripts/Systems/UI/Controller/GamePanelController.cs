using TMPro;
using UnityEngine;

public class GamePanelController : MonoBehaviour
{
    [Header("타이머 UI")]
    [SerializeField] private TextMeshProUGUI timerText;

    public TextMeshProUGUI TimerText => timerText;
}