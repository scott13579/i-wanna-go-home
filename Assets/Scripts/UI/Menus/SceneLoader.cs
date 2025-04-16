// using System.Collections;
// using TMPro;
// using UnityEngine;
// using UnityEngine.SceneManagement;
// using UnityEngine.UI;
//
// public class SceneLoader : MonoBehaviour
// {
//     public static string NextSceneName;
//
//     [Header("UI References")]
//     [SerializeField] private Slider loadingBar; // 로딩바 슬라이더
//     [SerializeField] private TMP_Text loadingText;  // (선택) 로딩 텍스트
//
//     private void Start()
//     {
//         StartCoroutine(LoadTargetScene());
//     }
//
//     private IEnumerator LoadTargetScene()
//     {
//         yield return new WaitForSeconds(0.5f);
//
//         AsyncOperation op = SceneManager.LoadSceneAsync(NextSceneName);
//         op.allowSceneActivation = false;
//
//         while (op.progress < 0.9f)
//         {
//             float progress = Mathf.Clamp01(op.progress / 0.9f); // 0~1로 정규화
//             loadingBar.value = progress;
//
//             if (loadingText != null)
//                 loadingText.text = $"Loading . . . {Mathf.RoundToInt(progress * 100)}%";
//
//             yield return null;
//         }
//
//         loadingBar.value = 1f;
//         if (loadingText != null)
//             loadingText.text = "Loading Complete!!";
//
//         yield return new WaitForSeconds(1f);
//         op.allowSceneActivation = true;
//     }
// }