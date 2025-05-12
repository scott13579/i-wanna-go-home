using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SceneBGMMapper
{
    private static readonly Dictionary<string, string> sceneToBGM = new Dictionary<string, string>()
    {
        { "MainMenu", "MainTheme" },
        {"MainScene", "Main"},
        {"GameScene", "Game"},
        {"CharSelectScene", "CharSelect"},
        {"EndScene", "EndGame"}
        // { "BattleScene", "BattleTheme" },
        // { "TownScene", "TownTheme" },
        // 여기에 씬과 BGM 이름을 계속 추가
    };

    public static string GetBGMForCurrentScene()
    {
        string sceneName = SceneManager.GetActiveScene().name;

        if (sceneToBGM.TryGetValue(sceneName, out string bgmName))
        {
            return bgmName;
        }

        return null; // 또는 기본 BGM 반환
    }
}
