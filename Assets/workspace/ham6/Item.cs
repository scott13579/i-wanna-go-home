using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item : MonoBehaviour
{
    public float floatStrength = 0.5f; // 위아래로 움직이는 범위
    public float verticalSpeed = 1f;           // 속도
    public float rotationSpeed = 10f;          // 속도
    
    private Vector3 originalPosition;
    
    void Start()
    {
        
    }

    void Update()
    {
        float newY = ((Mathf.Sin(Time.time * verticalSpeed) + 1f) / 2f) * floatStrength;
        transform.position = originalPosition + new Vector3(0, newY, 0);
        transform.Rotate(Vector3.up * (Time.deltaTime * rotationSpeed));  
    }

    private void OnEnable()
    {
        originalPosition = transform.position;
    }
}
