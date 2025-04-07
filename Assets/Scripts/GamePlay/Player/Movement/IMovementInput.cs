using UnityEngine;

public interface IMovementInput
{
    Vector3 GetInputDirection();
    bool IsJumpPressed();
}
