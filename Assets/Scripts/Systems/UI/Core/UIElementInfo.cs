using UnityEngine;

public enum AnchorPreset {
    
    // 1. TMP_Compatibility.AnchorPositions.BottomLeft 의 기능 여부? 텍스트라서 안되려나
    
    TopLeft, TopCenter, TopRight,
    MiddleLeft, MiddleCenter, MiddleRight,
    BottomLeft, BottomCenter, BottomRight,
    StretchAll,
    StretchHorizontalTop, StretchHorizontalMiddle, StretchHorizontalBottom,
    StretchVerticalLeft, StretchVerticalCenter, StretchVerticalRight 
}

public class UIElementInfo {
    public string prefabPath;    // Addressables 키 또는 Resources 경로
    public string parentPath;    // 어디에 붙일지 (예: "UIRoot/MainArea")
    public AnchorPreset anchorPreset;
    public int offsetX;
    public int offsetY;
    public bool startActive;     // 시작 시 패널의 활성화 여부
    public bool isWorldSpace;    // WorldCanvas에 표시되는지 여부
    public string worldCanvasKey; // WorldCanvas 프리셋 키 (예: "Computer", "Board")
    public Vector3? pos;
    public Vector3? rot;
    public Vector3? scale;

    public UIElementInfo(string prefabPath, string parentPath, AnchorPreset anchorPreset, int offsetX = 0, int offsetY = 0, bool startActive = true) {
        this.prefabPath = prefabPath;
        this.parentPath = parentPath;
        this.anchorPreset = anchorPreset;
        this.offsetX = offsetX;
        this.offsetY = offsetY;
        this.startActive = startActive;
        this.isWorldSpace = false;
        this.worldCanvasKey = null;
        this.pos = null;
        this.rot = null;
        this.scale = null;
    }

    public (Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot) GetAnchorData()
    {
        return anchorPreset switch {
            AnchorPreset.TopLeft => (new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1)),
            AnchorPreset.TopCenter => (new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1)),
            AnchorPreset.TopRight => (new Vector2(1, 1), new Vector2(1, 1), new Vector2(1, 1)),

            AnchorPreset.MiddleLeft => (new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0, 0.5f)),
            AnchorPreset.MiddleCenter => (new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f)),
            AnchorPreset.MiddleRight => (new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(1, 0.5f)),

            AnchorPreset.BottomLeft => (new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 0)),
            AnchorPreset.BottomCenter => (new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0)),
            AnchorPreset.BottomRight => (new Vector2(1, 0), new Vector2(1, 0), new Vector2(1, 0)),

            AnchorPreset.StretchAll => (Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f)),

            AnchorPreset.StretchHorizontalTop => (new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1)),
            AnchorPreset.StretchHorizontalMiddle => (new Vector2(0, 0.5f), new Vector2(1, 0.5f), new Vector2(0.5f, 0.5f)),
            AnchorPreset.StretchHorizontalBottom => (new Vector2(0, 0), new Vector2(1, 0), new Vector2(0.5f, 0)),

            AnchorPreset.StretchVerticalLeft => (new Vector2(0, 0), new Vector2(0, 1), new Vector2(0, 0.5f)),
            AnchorPreset.StretchVerticalCenter => (new Vector2(0.5f, 0), new Vector2(0.5f, 1), new Vector2(0.5f, 0.5f)),
            AnchorPreset.StretchVerticalRight => (new Vector2(1, 0), new Vector2(1, 1), new Vector2(1, 0.5f)),

            _ => (Vector2.zero, Vector2.zero, Vector2.zero)
        };
    }
}
