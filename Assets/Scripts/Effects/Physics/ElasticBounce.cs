using UnityEngine;

public class ElasticBounce : MonoBehaviour
{
    public float bounceHeight = 1f;
    public float bounceSpeed = 3f;
    private Vector3 startPosition;

    void Start() => startPosition = transform.localPosition;

    void Update()
    {
        float offset = Mathf.Abs(Mathf.Sin(Time.time * bounceSpeed)) * bounceHeight;
        transform.localPosition = startPosition + new Vector3(0, offset, 0);
    }
}
