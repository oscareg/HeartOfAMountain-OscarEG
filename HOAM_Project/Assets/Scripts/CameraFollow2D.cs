using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    public Transform target;       // El objeto a seguir, normalmente el jugador
    public Vector3 offset;         // Desfase opcional para ajustar la posición de la cámara
    public float smoothSpeed = 0.125f; // Suavidad del seguimiento

    void LateUpdate()
    {
        if (target != null)
        {
            Vector3 desiredPosition = new Vector3(target.position.x, target.position.y, transform.position.z) + offset;
            Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
            transform.position = smoothedPosition;
        }
    }
}