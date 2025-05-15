using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerState : MonoBehaviour
{
    private PlayerMover _player;
    Material material;
    
    private void Awake()
    {
        _player = GetComponent<PlayerMover>();
        //TODO: 사용에 문제가 있음
        material = GetComponentInChildren<SkinnedMeshRenderer>().sharedMaterial;
        material.color = Color.white;
    }

    public void hit()
    {
        StartCoroutine(OnDamage());
    }

    IEnumerator OnDamage()
    {
        material.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        material.color = Color.white;
    }

    public void Dead()
    {
        GameManager.Instance.OnGameEnd(StageClearType.Lose);
        //TODO : 플레이어 죽음에 관한 스크립트 작성
        Debug.Log("플레이어 사망");
        StageManager.Instance.PlayerIsDead();
    }
}
