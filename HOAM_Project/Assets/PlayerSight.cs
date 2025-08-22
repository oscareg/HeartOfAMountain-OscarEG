using UnityEngine;

public class PlayerSight : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Transform character;
    void Start()
    {
        character = GameObject.FindWithTag("Jugador")?.transform;
    }
    void Update()
    {
           transform.LookAt(character);
           
           
           /*
           Vector3 targetPosition = character.position;
            targetPosition.y = transform.position.y; 
            targetPosition.x = transform.position.x; 
            targetPosition.z = transform.position.z; 
            transform.LookAt(targetPosition);
            */
    }
}
