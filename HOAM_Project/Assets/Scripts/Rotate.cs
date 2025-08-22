

using UnityEngine;

public class Rotate : MonoBehaviour
{
    [Header("Rotación")]
    public float rotationSpeed = 90f;

    [Header("Hover")]
    public float hoverAmplitude = 0.5f; 
    public float hoverFrequency = 1f;   

    private float initialY;

    void Start()
    {
        
        initialY = transform.position.y;
    }

    void Update()
    {
        transform.Rotate(Vector3.right * rotationSpeed * Time.deltaTime);

        
        float newY = initialY + Mathf.Sin(Time.time * hoverFrequency) * hoverAmplitude;
        Vector3 globalPosition = transform.position;
        globalPosition.y = newY;
        transform.position = globalPosition;
    }
}