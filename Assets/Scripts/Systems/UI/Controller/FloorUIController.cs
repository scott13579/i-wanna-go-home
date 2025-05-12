using TMPro;
using UnityEngine;

public class FloorUIController : MonoBehaviour
{
    [SerializeField] private TMP_Text floorText;

    public void UpdateFloor()
    {
        int stage = StageManager.Instance.currentStage;
        floorText.text = $"{stage}층";
    }
}
