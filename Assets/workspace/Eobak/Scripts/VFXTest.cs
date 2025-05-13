using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VFXTest : MonoBehaviour
{
    // Start is called before the first frame update
    public ParticleType[] particleTypes;
    private bool isDone = false;
    void Start()
    {
        StartCoroutine(VFXTestCoroutine());
    }

    IEnumerator VFXTestCoroutine()
    {
        for (int i = 0; i < particleTypes.Length; i++)
        {
            yield return new WaitForSeconds(2f);
            ParticleManager.Instance.Play(particleTypes[i], transform.position, Quaternion.identity);
            Debug.Log($"대상 타입: {particleTypes[i].ToString()}");
        }
        isDone = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isDone == true)
        {
            isDone = false;
            Debug.Log("Space 입력: VFXTest 재시작");
            StartCoroutine(VFXTestCoroutine());
        }
    }
}
