using UnityEngine;

public class DroneNavigation : MonoBehaviour
{
    
  
    public Transform character;
    public UnityEngine.AI.NavMeshAgent agent;
    void Start()
    {
        character = GameObject.FindWithTag("Jugador")?.transform;    
    }
    void Update()
    {
        agent.SetDestination(character.position);
    }
}
