public static class UIContextProvider
{
    public static IUIPanelProvider GetContextForScene(string sceneName)
    {
        return sceneName switch
        {
            "Main Scene"   => new LobbyUIContext(),
            "Char Select Scene" => new SelectUIContext(),
            "Game Scene"   => new GameUIContext(),
            "End Scene"    => new EndUIContext(),
            _              => null,
        };
    }
}