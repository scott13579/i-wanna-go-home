using System;
using System.Collections.Generic;
using UnityEngine;

public class AttentionSeekerSynergyEffect : ISynergyEffect
{
    private Dictionary<EnemyState, Action<GameObject>> registeredCallbacks = new();
    
    private float lastAppliedSpeed = 0f;

    public float cachedDamage = 0f;
    public float cachedRadius = 0f;
    
    float EXPLOSION_DAMAGE_MULTIPLIER = 1;
    float SPEED_MULTIPLIER = 1;

    public void ApplyToPlayer(GameObject player, int unitCount)
    {
        var playerStats = player.GetComponent<PlayerMover>();

        if (unitCount >= 5) lastAppliedSpeed = 30f;
        else if (unitCount >= 3) lastAppliedSpeed = 20f;
        else if (unitCount >= 1) lastAppliedSpeed = 10f;

        //TODO: 나중에 스탯 대입 방식을 수정 할 수 있음
        playerStats.Character_Move_Speed += lastAppliedSpeed;
    }

    public void ApplyToEnemy(GameObject enemy, int unitCount)
    {
        var stats = enemy.GetComponent<EnemyState>();
        var _enemy = enemy.GetComponent<Enemy>();
        var _enemyData = enemy.GetComponent<Enemy>()._enemyData;
        if (stats == null || registeredCallbacks.ContainsKey(stats)) return;
        if (_enemyData.Enemy_Trait != "관종")
        {        
            Debug.Log($"{enemy.name}의 타입이{_enemyData.Enemy_Trait}라서 관종 시너지 적용 안 됨");
            return;
        }

        Debug.Log($"{enemy.name} → 시너지 적용됨: 관종 | 유닛 수: {unitCount}");
        
        if (unitCount >= 5) EXPLOSION_DAMAGE_MULTIPLIER = 0.6f;
        else if (unitCount >= 3) EXPLOSION_DAMAGE_MULTIPLIER = 0.3f;
        else if (unitCount >= 1) EXPLOSION_DAMAGE_MULTIPLIER = 0.1f;
        
        if (unitCount >= 5) SPEED_MULTIPLIER = 100f;
        else if (unitCount >= 3) SPEED_MULTIPLIER = 50f;
        else if (unitCount >= 1) SPEED_MULTIPLIER = 30f;
        
        Debug.Log($"{enemy}의 이동속도가 {_enemy.move_Speed}에서");
        _enemy.setSpeed(SPEED_MULTIPLIER);
        Debug.Log($"{_enemy.move_Speed}로 바뀜");

        cachedRadius = 1;

        // 죽을 때 폭발시키는 이벤트 콜백 등록
        Action<GameObject> onDeath = (deadEnemy) =>
        {
            GameObject playedParticle;
            ParticleManager.Instance.Play(ParticleType.Explosion, enemy.transform.position, Quaternion.identity,out playedParticle);
            if (playedParticle != null)
            {
                var explosion = playedParticle.GetComponent<Explosion>();
                if (explosion != null)
                {
                    explosion.setExplosion(cachedDamage, cachedRadius);
                }
            }
            Debug.Log("폭발 시너지 발동!");
        };

        stats.OnDeath += onDeath;
        registeredCallbacks[stats] = onDeath;
    }

    public void Clear()
    {
        foreach (var kvp in registeredCallbacks)
        {
            var stats = kvp.Key;
            var callback = kvp.Value;

            if (stats)
                stats.OnDeath -= callback;
        }
        
        //TODO: 나중에 수정
        var player = GameObject.FindWithTag("Player");
        var playerStats = player?.GetComponent<PlayerMover>();
        if (playerStats != null)
        {
            playerStats.Character_Move_Speed -= lastAppliedSpeed;
            lastAppliedSpeed = 0f;
        }

        registeredCallbacks.Clear();
    }
}