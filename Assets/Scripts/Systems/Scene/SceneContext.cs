using UnityEngine;

public static class SceneContext
{
    public static string NextScene;

    public static void Reset()
    {
        NextScene = null;
    }
}

