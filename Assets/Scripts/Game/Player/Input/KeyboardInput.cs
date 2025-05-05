using GamePlay.Player;
using UnityEngine;

public class KeyboardInput : MonoBehaviour, IMovementInput
{
    public Vector3 GetInputDirection()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        Vector3 direction = new Vector3(x, 0f, z);
        return direction.normalized; // 대각선 속도 보정
    }

    public bool IsJumpPressed()
    {
        return Input.GetKeyDown(KeyCode.Space);
    }
}
