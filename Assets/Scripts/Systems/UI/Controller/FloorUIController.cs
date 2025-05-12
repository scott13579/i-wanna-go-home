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

    private void Start()
    {
        UpdateFloor(); // 씬 시작 시 초기 표시
    }
}
