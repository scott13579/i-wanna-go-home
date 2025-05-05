using UnityEngine;

public class HeadBob : MonoBehaviour
{
    public float bobAmount = 0.05f;
    public float bobSpeed = 10f;
    private Vector3 initialPos;

    void Start() => initialPos = transform.localPosition;

    void Update()
    {
        float bob = Mathf.Sin(Time.time * bobSpeed) * bobAmount;
        transform.localPosition = initialPos + new Vector3(0, bob, 0);
    }
}
