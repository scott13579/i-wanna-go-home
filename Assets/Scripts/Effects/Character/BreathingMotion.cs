using UnityEngine;

public class BreathingMotion : MonoBehaviour
{
    public float inhaleAmount = 0.02f;
    public float breathSpeed = 1f;
    private Vector3 startScale;

    void Start() => startScale = transform.localScale;

    void Update()
    {
        float scale = 1 + Mathf.Sin(Time.time * breathSpeed) * inhaleAmount;
        transform.localScale = startScale * scale;
    }
}
