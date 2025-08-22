using UnityEngine;

public class PlatformMovableWithplayer : MonoBehaviour
{
    public Transform pos1;
    public Transform pos2;
    public float movingSpeed = 3f;
    private Vector3 nextPos;
    private Vector3 targetPos;
    public bool playerOnPlatform = false;
    public bool reachedPos2 = false;
    void Start()
    {
         targetPos= pos2.position;
        transform.position= targetPos;
    }

    // Update is called once per frame
    void Update()
    {
        
        if (playerOnPlatform && !reachedPos2)
        {
            targetPos = pos2.position;
            MovePlatform();
        }
       
        else if (!playerOnPlatform && !reachedPos2)
        {
            targetPos = pos1.position;
            MovePlatform();
        }
        
        else if (reachedPos2 && !playerOnPlatform)
        {
            
        }


    }
   

    void MovePlatform()
    {
        transform.position = Vector3.MoveTowards(transform.position, targetPos, movingSpeed * Time.deltaTime);

       
        if (transform.position == pos2.position)
        {
            reachedPos2 = true;
        }
      
        else if (transform.position == pos1.position)
        {
            reachedPos2 = false;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Jugador"))
        {
            playerOnPlatform = true;
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Jugador"))
        {
            playerOnPlatform = false;
        }
    }


}
