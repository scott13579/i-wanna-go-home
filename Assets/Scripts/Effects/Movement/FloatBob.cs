using UnityEngine;

public class FloatBob : MonoBehaviour
{
    public float bobHeight = 0.5f;
    public float bobSpeed = 1f;
    private Vector3 startPos;

    void Start() => startPos = transform.localPosition;

    void Update()
    {
        float offset = Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.localPosition = startPos + new Vector3(0, offset, 0);
    }
}
