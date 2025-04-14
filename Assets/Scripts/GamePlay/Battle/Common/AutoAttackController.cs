using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoAttackController : MonoBehaviour
{
    // (근접/원거리 자동 공격)

    public float interval = 1f;
    float timer;
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= interval)
        {
            timer = 0;
            // attack logic
        }
    }
}
