using System.Collections;
using System.Collections.Generic;
using DamageNumbersPro;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerTrigger : MonoBehaviour
{
    private PlayerState _playerState;
    
    [Header("플레이어 설정")]
    public float invincibilityTime = 1.0f; // 무적 지속 시간
    private bool isInvincible = false;
    CharacterData characterData;
    GameProgressDataManager gameProgressData;
        
    private void Start()
    {
        characterData = GameManager.Instance.LoadGameProgressDataManager().LoadToDynamicCharacterData();
        gameProgressData = GameManager.Instance.LoadGameProgressDataManager();
        _playerState = GetComponent<PlayerState>();
    }
    
    private void OnTriggerEnter(Collider collision)
    {
        if (collision.CompareTag("Item"))
        {
            //TODO :아이템 획득시 코드 추가
            // Coin 획득 VFX
            int coinAmount = 1;
            //ParticleManager.Instance.Play(ParticleType.Gain, collision.transform.position, Quaternion.identity);
            GameManager.Instance.LoadGameProgressDataManager().AddCoin(coinAmount);
            DamageNumberHelper.ShowNumberInt(FontType.Gold, collision.transform.position, coinAmount);
            collision.gameObject.SetActive(false);
        }
        else if (collision.CompareTag("Effect"))
        {
            var damage = (int)collision.GetComponent<Explosion>().damage;
            gameProgressData.RemoveCurrentPlayerHP(damage);
            
            if (gameProgressData.GetCurrentPlayerHP() > 0)
            {
                Debug.Log("_playerState.hit 동작");
                _playerState.hit();
            }
            else
            {
                _playerState.Dead();
            }
        }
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

        int damageAmount = (int)collision.GetComponent<Enemy>().attackPower;
        Debug.Log($"{gameProgressData.GetCurrentPlayerHP()}가");
        gameProgressData.RemoveCurrentPlayerHP(damageAmount);
        DamageNumberHelper.ShowNumberInt(FontType.DamagePlayer, transform.position, damageAmount);
        Debug.Log($"{gameProgressData.GetCurrentPlayerHP()}로 바뀜");

        StartCoroutine(InvincibilityCoroutine());

        if (gameProgressData.GetCurrentPlayerHP() > 0)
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