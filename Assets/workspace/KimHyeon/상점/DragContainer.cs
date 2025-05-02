using UnityEngine;


public class DragContainer
{
    public Sprite dragSprite;
    public int dragIndex; // 드래그 & 드랍을 위한 인데스
    public int soIndex; // 데이터를 불러올 SO의 인덱스
    public DragSourceType type; // 드래그 & 드랍 영역을 구분하기 위한 타입

    public void Reset()
    {
        dragSprite = null;
        dragIndex = -1;
        soIndex = -1;
        type = DragSourceType.None;
    }
}

public enum DragSourceType { None, Item, Weapon, Enemy, PlacedEnemy } // 드래그 & 드랍 구분
