using UnityEngine;

public class JiggleEffect : MonoBehaviour
{
    public float jiggleStrength = 0.1f;
    public float jiggleSpeed = 20f;
    private Vector3 targetPosition;

    void Start() => targetPosition = transform.localPosition;

    void Update()
    {
        Vector3 noise = Random.insideUnitSphere * jiggleStrength;
        transform.localPosition = Vector3.Lerp(transform.localPosition, targetPosition + noise, Time.deltaTime * jiggleSpeed);
    }
}
