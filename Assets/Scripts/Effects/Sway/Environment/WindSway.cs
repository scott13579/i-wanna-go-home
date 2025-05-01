using UnityEngine;

public class WindSway : MonoBehaviour
{
    public float swayAmount = 5f;
    public float swaySpeed = 2f;

    private Quaternion initialRotation;

    void Start()
    {
        initialRotation = transform.localRotation;
    }

    void Update()
    {
        float sway = Mathf.Sin(Time.time * swaySpeed) * swayAmount;
        transform.localRotation = initialRotation * Quaternion.Euler(0, 0, sway);
    }
}
