using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawnNotify : MonoBehaviour
{
    private EnemySpawner spawner;

    public void Init(Vector3 position, EnemySpawner caller)
    {
        transform.position = position;
        gameObject.SetActive(true);
        spawner = caller;

        StartCoroutine(AutoReturn());
    }

    IEnumerator AutoReturn()
    {
        yield return new WaitForSeconds(1.5f);
        spawner.ReturnNotify(this);
    }
}
