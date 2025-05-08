using System;
using UnityEngine;

public class FollowPlayerPosition : MonoBehaviour
{
    [SerializeField] private Transform player;

    private void Start()
    {
        FindPlayer();
    }

    private void LateUpdate()
    {
        if (player)
        {
            transform.position = new Vector3(player.position.x, 1.5f ,player.position.z);
        }
    }

    private void FindPlayer()
    {
        player = StageManager.Instance.playerTransform;
    }
}