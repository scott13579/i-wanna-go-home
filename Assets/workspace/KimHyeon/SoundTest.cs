using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundTest : MonoBehaviour
{
    IEnumerator Start()
    {
        SoundManager.PlayBGM(SoundManager.testBGM);

        yield return new WaitForSeconds(1f);
        SoundManager.PlaySFX(SoundManager.testSFX);

        yield return new WaitForSeconds(1f);
        SoundManager.PlaySFX(SoundManager.testSFX);

        yield return new WaitForSeconds(1f);
        SoundManager.PlaySFX(SoundManager.testSFX);

        yield return new WaitForSeconds(1f);
        SoundManager.PlaySFX(SoundManager.testSFX);

        yield return new WaitForSeconds(1f);
        SoundManager.PlaySFX(SoundManager.testSFX);
    }
}
