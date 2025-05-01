using UnityEngine;

public class TailFollow : MonoBehaviour
{
    public Transform target;
    public float followSpeed = 5f;
    private Vector3 offset;

    void Start() => offset = transform.position - target.position;

    void Update()
    {
        Vector3 desiredPosition = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, desiredPosition, followSpeed * Time.deltaTime);
    }
}
