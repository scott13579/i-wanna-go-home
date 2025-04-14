public class UIElementInfo {
    public string prefabPath;    // Addressables 키 또는 Resources 경로
    public string parentPath;    // 어디에 붙일지 (예: "UIRoot/MainArea")

    public UIElementInfo(string prefabPath, string parentPath) {
        this.prefabPath = prefabPath;
        this.parentPath = parentPath;
    }
}
