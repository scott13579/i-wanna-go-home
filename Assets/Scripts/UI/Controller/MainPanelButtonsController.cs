using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainPanelButtonsController : MonoBehaviour
{
    private void Update()
    {
        // FIXME: 마우스, 키보드, 터치 아무 입력이나 감지 시
        if (Input.anyKeyDown || Input.GetMouseButtonDown(0) || Input.touchCount > 0)
        {
            Debug.Log("씬 전환");

            // 다음 목적지 설정 (ex: select 씬, game 씬, end 씬)
            SceneTransitionData.NextScene = "Char Select Scene";

            // 로딩씬 호출
            SceneManager.LoadScene("Loading Scene");
        }
    }
}