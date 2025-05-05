using UnityEngine;

public class SpringSway : MonoBehaviour
{
    public float springFactor = 0.5f;
    public float damping = 2f;
    private Vector3 velocity;
    private Vector3 targetPosition;

    void Start() => targetPosition = transform.localPosition;

    void Update()
    {
        Vector3 displacement = targetPosition - transform.localPosition;
        velocity += displacement * springFactor * Time.deltaTime;
        velocity *= Mathf.Exp(-damping * Time.deltaTime);
        transform.localPosition += velocity * Time.deltaTime;
    }
}
