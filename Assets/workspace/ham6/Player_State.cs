using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_State : MonoBehaviour
{
    private PlayerMover _player;
    Material material;
    
    private void Awake()
    {
        _player = GetComponent<PlayerMover>();
        material = GetComponentInChildren<SkinnedMeshRenderer>().sharedMaterial;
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
        //TODO : 플레이어 죽음에 관한 스크립트 작성
        Debug.Log("플레이어 사망");
    }
}
