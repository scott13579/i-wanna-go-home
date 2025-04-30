using UnityEngine;

public class ObjectWiggle : MonoBehaviour
{
    public float wiggleAngle = 5f;
    public float wiggleSpeed = 3f;
    private Quaternion initialRotation;

    void Start() => initialRotation = transform.localRotation;

    void Update()
    {
        float angle = Mathf.Sin(Time.time * wiggleSpeed) * wiggleAngle;
        transform.localRotation = initialRotation * Quaternion.Euler(0, angle, 0);
    }
}
