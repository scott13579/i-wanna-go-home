using UnityEngine;

[CreateAssetMenu(menuName = "Config/Player Movement")]
public class PlayerMovementConfig : ScriptableObject
{
    public float moveSpeed = 5f;
    public float jumpForce = 5f; // 추가
}
