using System;
using System.Collections;
using System.Collections.Generic;
using DamageNumbersPro;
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
            var damage = (int)collision.GetComponentInParent<Weapon>().attackDamage;
            _enemy.Hp -= damage;
            DamageNumberHelper.ShowNumberInt(FontType.DamageEnemy, transform.position, damage);
            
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
            var damage = (int)collision.GetComponent<Bullet>().damage;
            _enemy.Hp -= damage;
            DamageNumberHelper.ShowNumberInt(FontType.DamageEnemy, transform.position, damage);
            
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
        else if (collision.gameObject.CompareTag("Effect"))
        {
            var damage = (int)collision.GetComponent<Explosion>().damage;
            _enemy.Hp -= damage;
            DamageNumberHelper.ShowNumberInt(FontType.DamageEnemy, transform.position, damage);
            
            // 몬스터 피격 VFX
            ParticleManager.Instance.Play(ParticleType.NormalHit, transform.position, Quaternion.identity);
            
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
