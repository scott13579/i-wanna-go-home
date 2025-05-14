using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyTrigger : MonoBehaviour
{
    private Enemy _enemy;
    private EnemyState _enemyState;
    
    private void Awake()
    {
        _enemy = GetComponent<Enemy>();
        _enemyState = GetComponent<EnemyState>();
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("Weapon"))
        {
            _enemy.Hp -= (int)collision.GetComponentInParent<Weapon>().attackDamage;
            
            // 몬스터 피격 VFX
            ParticleManager.Instance.Play(ParticleType.NormalHit, transform.position, Quaternion.identity);
            // ParticleManager.Instance.Play(ParticleType.CriticalHit, transform.position, Quaternion.identity);
            
            // 찌르기 VFX 
            ParticleManager.Instance.Play(ParticleType.Stab, transform.position, Quaternion.identity);

            if (_enemy.Hp > 0)
            {
                _enemyState.hit();
            }
            else
            {
                _enemyState.Dead();
            }
        }
        else if (collision.gameObject.CompareTag("Bullet"))
        {
            _enemy.Hp -= (int)collision.GetComponent<Bullet>().damage;

            // 몬스터 피격 VFX
            ParticleManager.Instance.Play(ParticleType.NormalHit, transform.position, Quaternion.identity);
            // ParticleManager.Instance.Play(ParticleType.CriticalHit, transform.position, Quaternion.identity);
            
            // 찌르기 VFX 
            ParticleManager.Instance.Play(ParticleType.Stab, transform.position, Quaternion.identity);
            
            if (_enemy.Hp > 0)
            {
                _enemyState.hit();
            }
            else
            {
                _enemyState.Dead();
            }
        }
    }
}
