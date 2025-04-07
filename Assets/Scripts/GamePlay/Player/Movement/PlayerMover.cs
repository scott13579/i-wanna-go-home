using GamePlay.Player;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMover : MonoBehaviour
{
    [SerializeField] private PlayerMovementConfig movementConfig;
    private IMovementInput movementInput;
    private Rigidbody rb;

    private bool isGrounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        movementInput = GetComponent<IMovementInput>();
        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    private void FixedUpdate()
    {
        if (movementInput == null || movementConfig == null) return;

        // ✅ 방향 입력 가져오기
        Vector3 inputDir = movementInput.GetInputDirection();

        // ✅ 방향 벡터가 0이 아닐 때만 이동
        if (inputDir.sqrMagnitude > 0.01f)
        {
            inputDir = inputDir.normalized;

            // ✅ 목표 위치 계산 및 부드럽게 이동
            Vector3 move = inputDir * movementConfig.moveSpeed * Time.fixedDeltaTime;
            rb.MovePosition(rb.position + move);
        }

        // ✅ 점프 처리
        if (isGrounded && movementInput.IsJumpPressed())
        {
            rb.AddForce(Vector3.up * movementConfig.jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.contacts[0].normal.y > 0.5f)
        {
            isGrounded = true;
        }
    }
}
