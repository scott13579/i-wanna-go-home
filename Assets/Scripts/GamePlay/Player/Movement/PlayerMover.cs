using System;
using GamePlay.Player;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMover : MonoBehaviour
{
    private IMovementInput movementInput;
    private Rigidbody rb;

    private bool isGrounded;

    private CharacterData characterData;
    
    Animator playerAnimator;
    
    //TODO: 일단 임시로 플레이어 무버에서 데이터를 저장
    public int ID;
    public string Character_Name;
    public string Character_Info;
    public float Character_FullHealth;
    public float Character_Health;
    public float Character_Move_Speed;
    public float Character_Attack_Speed;
    public float Character_Attack_Power;
    public float Character_Range;
    public string Character_Default_Weapon;
    
    public void Init(CharacterData characterData)
    {
        ID = characterData.ID;
        Character_Name = characterData.Character_Name;
        Character_Info = characterData.Character_Info;   
        Character_FullHealth = characterData.Character_Health;
        Character_Health = characterData.Character_Health;
        Character_Move_Speed = characterData.Character_Move_Speed;
        Character_Attack_Speed = characterData.Character_Attack_Speed;
        Character_Attack_Power = characterData.Character_Attack_Power;
        Character_Range = characterData.Character_Range;
        Character_Default_Weapon = characterData.Character_Default_Weapon;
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
        characterData = DataManager.Instance.SoContainer.characterData.FindCharacter(3001);
        Init(characterData);

        rb = GetComponent<Rigidbody>();
        movementInput = GetComponent<IMovementInput>();
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        playerAnimator = GetComponentInChildren<Animator>();
    }

    private void Move()
    {
        if (movementInput == null) return;

        // 방향 입력 가져오기
        Vector3 inputDir = movementInput.GetInputDirection();

        // 방향 벡터가 0이 아닐 때만 이동
        if (inputDir.sqrMagnitude > 0.01f)
        {
            inputDir = inputDir.normalized;

            // 목표 위치 계산 및 부드럽게 이동
            Vector3 move = inputDir * Character_Move_Speed * Time.fixedDeltaTime;
            rb.MovePosition(rb.position + move);
            
            transform.LookAt(transform.position + move);
            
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
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Item"))
        {
            Destroy(other.gameObject);
        }
    }
}
