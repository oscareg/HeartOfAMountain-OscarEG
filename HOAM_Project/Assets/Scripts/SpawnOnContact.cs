using UnityEngine;

public class SpawnOnContact : MonoBehaviour
{
    [SerializeField] private GameObject objectPrefab; 
    public GameObject currentInstance;
    public playersRespawnandHealth failState;
    public Transform respawnPos;
    public int playerFailed;

    private void Update()
    {
        playerFailed = failState.failed;
        EnemyDestroyer();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Jugador") && currentInstance == null)
        {
            currentInstance = Instantiate(objectPrefab, respawnPos.position, Quaternion.identity);
        }
        
    }
    void EnemyDestroyer()
    {
        if (playerFailed == 1 && currentInstance != null)
        {
            Destroy(currentInstance);
        }
    }
}