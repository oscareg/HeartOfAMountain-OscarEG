using UnityEngine;

public class FailScript : MonoBehaviour
{
    public GameObject Player;
    public GameObject RespawnZoneA;
    public GameObject RespawnZoneB;


    void Start()
    {
        Player = GameObject.FindGameObjectWithTag("MainPlayer");
    }

    
    void Update()
    {
       
    }

    public void OntriggerEnter(Collider other)
    {
        if(other.tag == "DangerZone")
        {
            Destroy(Player);
        }
    }
}
