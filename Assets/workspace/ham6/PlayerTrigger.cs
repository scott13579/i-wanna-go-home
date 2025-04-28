using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerTrigger : MonoBehaviour
{
    private PlayerMover _player;
    private PlayerState _playerState;
    
    [Header("플레이어 설정")]
    public float invincibilityTime = 1.0f; // 무적 지속 시간
    private bool isInvincible = false;

    private void Awake()
    {
        _player = GetComponent<PlayerMover>();
        _playerState = GetComponent<PlayerState>();
    }

    private void OnTriggerStay(Collider collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            TryTakeDamage(collision);
        }
    }
    
    private void TryTakeDamage(Collider collision)
    {
        if (isInvincible) return; // 무적 중이면 데미지 무시
        
        _player.Character_Health -= (int)collision.GetComponent<Enemy>().attackPower;
        
        StartCoroutine(InvincibilityCoroutine());

        if (_player.Character_Health > 0)
        {
            Debug.Log("_playerState.hit 동작");
            _playerState.hit();
        }
        else
        {
            _playerState.Dead();
        }
    }
    
    private IEnumerator InvincibilityCoroutine()
    {
        isInvincible = true;

        yield return new WaitForSeconds(invincibilityTime); // 무적시간 대기

        isInvincible = false;
    }
}