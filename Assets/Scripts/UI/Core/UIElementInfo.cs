using UnityEngine;

public enum AnchorPreset {
    
    // 1. TMP_Compatibility.AnchorPositions.BottomLeft 의 기능 여부? 텍스트라서 안되려나
    
    TopLeft, TopCenter, TopRight,
    MiddleLeft, MiddleCenter, MiddleRight,
    BottomLeft, BottomCenter, BottomRight
}

public class UIElementInfo {
    public string prefabPath;    // Addressables 키 또는 Resources 경로
    public string parentPath;    // 어디에 붙일지 (예: "UIRoot/MainArea")
    public AnchorPreset anchorPreset;
    public int offsetX;
    public int offsetY;

    public UIElementInfo(string prefabPath, string parentPath, AnchorPreset anchorPreset, int offsetX = 0, int offsetY = 0) {
        this.prefabPath = prefabPath;
        this.parentPath = parentPath;
        this.anchorPreset = anchorPreset;
        this.offsetX = offsetX;
        this.offsetY = offsetY;
    }

    public Vector2 GetAnchorVector() {
        return anchorPreset switch {
            AnchorPreset.TopLeft => new Vector2(0, 1),
            AnchorPreset.TopCenter => new Vector2(0.5f, 1),
            AnchorPreset.TopRight => new Vector2(1, 1),
            AnchorPreset.MiddleLeft => new Vector2(0, 0.5f),
            AnchorPreset.MiddleCenter => new Vector2(0.5f, 0.5f),
            AnchorPreset.MiddleRight => new Vector2(1, 0.5f),
            AnchorPreset.BottomLeft => new Vector2(0, 0),
            AnchorPreset.BottomCenter => new Vector2(0.5f, 0),
            AnchorPreset.BottomRight => new Vector2(1, 0),
            _ => Vector2.zero
        };
    }
}