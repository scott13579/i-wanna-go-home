using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CharacterSelectControllerTest : MonoBehaviour
{
    [SerializeField] private Button character1Button;

    private void Start()
    {
        character1Button.onClick.AddListener(() => OnCharacterSelected("Char1"));
    }

    private void OnCharacterSelected(string characterId)
    {
        SceneLoader.Instance.LoadScene("Prototype Loading"); // 로딩씬(2차) 호출
    }
}
