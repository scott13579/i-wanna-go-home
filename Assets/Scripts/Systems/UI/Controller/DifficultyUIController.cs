using TMPro;
using UnityEngine;

public class DifficultyUIController : MonoBehaviour
{
    [SerializeField] private TMP_Text difficultyText;

    public void UpdateDifficulty()
    {
        int level = GameManager.Instance.LoadGameProgressDataManager().StageDifficultyLevel;
        difficultyText.text = $"입사 {level}년차";
    }
}
