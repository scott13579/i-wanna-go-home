using UnityEngine;

public class RandomSway : MonoBehaviour
{
    public float intensity = 1f;
    public float frequency = 1f;
    private Vector3 origin;

    void Start() => origin = transform.localRotation.eulerAngles;

    void Update()
    {
        float swayX = Mathf.PerlinNoise(Time.time * frequency, 0f) * intensity;
        float swayY = Mathf.PerlinNoise(0f, Time.time * frequency) * intensity;
        transform.localRotation = Quaternion.Euler(origin + new Vector3(swayX, swayY, 0));
    }
}
