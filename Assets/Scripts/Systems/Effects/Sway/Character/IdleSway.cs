using UnityEngine;

public class IdleSway : MonoBehaviour
{
    public float swayAmount = 1f;
    public float swaySpeed = 1f;
    private Vector3 initialPosition;

    void Start() => initialPosition = transform.localPosition;

    void Update()
    {
        float sway = Mathf.Sin(Time.time * swaySpeed) * swayAmount;
        transform.localPosition = initialPosition + new Vector3(0, sway, 0);
    }
}
