using System;
using GamePlay.Player;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMover : MonoBehaviour
{
    private IMovementInput movementInput;
    private Rigidbody rb;

    private bool isGrounded;[SerializeField]
    // private PlayerMovementConfig movementConfig;

    private CharacterData characterData;
    
    Animator playerAnimator;
    
    //TODO: 일단 임시로 플레이어 무버에서 데이터를 저장
    public float Character_Move_Speed;
    public float Character_Current_HP;
    
    public void Init(CharacterData characterData)
    {
        Character_Move_Speed = 1f + (characterData.Character_Move_Speed / 100f);
        GameManager.Instance.LoadGameProgressDataManager().SetCurrentPlayerHP(characterData.Character_Health);
    }
    
    private void Awake()
    {
       
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void Start()
    {
        Cache();
    }

    private void Cache()
    {
        //characterData = DataManager.Instance.SoContainer.characterData.FindCharacter(3001);
        characterData = GameManager.Instance.LoadGameProgressDataManager().LoadToDynamicCharacterData();
        
        Init(characterData);

        rb = GetComponent<Rigidbody>();
        movementInput = GetComponent<IMovementInput>();
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        playerAnimator = GetComponentInChildren<Animator>();
    }

    private void Move()
    {
        if (movementInput == null) return;

        Vector3 inputDir = movementInput.GetInputDirection();

        if (inputDir.sqrMagnitude > 0.01f)
        {
            inputDir = inputDir.normalized;
            Vector3 move = inputDir * 5 * Character_Move_Speed * Time.fixedDeltaTime;

            // 벽 충돌 검사 추가 (선택 사항)
            if (!Physics.Raycast(rb.position, inputDir, out RaycastHit hit, move.magnitude + 1f, LayerMask.GetMask("Wall")))
            {
                rb.MovePosition(rb.position + move);
            }

            Quaternion targetRotation = Quaternion.LookRotation(move, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 10f * Time.fixedDeltaTime);

            playerAnimator.SetFloat("Speed_f", inputDir.sqrMagnitude);
        }
        else
        {
            playerAnimator.SetFloat("Speed_f", 0);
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
