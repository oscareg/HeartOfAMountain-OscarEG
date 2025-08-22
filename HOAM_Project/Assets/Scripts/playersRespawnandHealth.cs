using UnityEngine;
using System.Collections;

public class playersRespawnandHealth : MonoBehaviour
{
    public ParticleSystem failedParticle;
    public GameObject character;
    private SpriteRenderer characterSprite;
    public float failedStateTime= 3f;
    private int playerHealth;
    public GameObject respawnZone;
    public Rigidbody2D rb;
    public int failed;
    void Start()
    {
        characterSprite = character.GetComponent<SpriteRenderer>();


    }

    // Update is called once per frame
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("SpawnPoint"))
        {
            respawnZone=collision.gameObject;
        }
        if(collision.gameObject.CompareTag("harmfulObject") || collision.gameObject.CompareTag("harmfulObjectNonParry"))
        {
            Invoke("FailedParticleSystem", failedStateTime*Time.deltaTime);
            StartCoroutine(EjecutarConEspera());
            
        }
    }


   private void lost()
   {
          
          rb.transform.position = respawnZone.transform.position;
        
   }

   private void FailedParticleSystem()
   {
          failedParticle.Play();
   }
    
   
    IEnumerator EjecutarConEspera()
    {
        Vector2 originalVelocity =rb.linearVelocity;
        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Static;
        characterSprite.enabled = false;
        failed ++ ;
        yield return new WaitForSecondsRealtime(0f);
        failed--;
        yield return new WaitForSecondsRealtime(failedStateTime);
        

        characterSprite.enabled= true;
        rb.bodyType = RigidbodyType2D.Dynamic; // Restaurar la f�sica normal
        rb.linearVelocity = originalVelocity;
        lost();
        
       
    }

}
