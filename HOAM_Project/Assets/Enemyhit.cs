using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;

public class Enemyhit : MonoBehaviour
{
    public GameObject character;
    public float forceY;
    public float forceX;
    public Rigidbody2D rb;
    public PlayerControl isFlippedex;
    public bool characterflipped;

    public void Start()
    {
        
    }
    void Update()
    {
        characterflipped= isFlippedex.isFlipped;
    }
   void OnTriggerEnter2D(Collider2D other)
    {   
       
        
        if (other.CompareTag("harmfulObject"))
        {
            Debug.Log("¡Enemigo detectado: " + other.name + "!");
          

            ParryForce();
          StartCoroutine(Knockback());
           
            
            

            
        }

        
    }

    IEnumerator Knockback()
        {
            /*
        Rigidbody2D rb = character.GetComponent<Rigidbody2D>();
            rb.isKinematic = true;

            character.transform.Translate(new Vector3(forceX, forceY, 0) * Time.deltaTime);
             yield return new WaitForSeconds(0.1f);

            rb.isKinematic = false;
            */
            
            //ParryForce();
            //rb.bodyType = RigidbodyType2D.Kinematic;
            bool characterflipped;
            characterflipped= isFlippedex.isFlipped;
            if (!characterflipped)
            {
                character.transform.Translate(Vector3.right * forceX,Space.Self);
;
            rb.linearVelocity = new Vector2(rb.linearVelocity.y, forceY );
            yield return new WaitForSecondsRealtime(1f);
            }
            if (characterflipped)
            {
                character.transform.Translate(Vector3.right * -forceX,Space.Self);
;
            rb.linearVelocity = new Vector2(rb.linearVelocity.y, forceY );
            yield return new WaitForSecondsRealtime(1f);
            }
            
            //rb.bodyType = RigidbodyType2D.Dynamic;
        }
   public void ParryForce()
   {
        /*
         Vector3 bckforce =new Vector3(-forceX,forceY,0);
        //rb.AddForce(bckforce, ForceMode2D.Impulse);
        character.transform.Translate(bckforce * Time.deltaTime);
        */
        //rb.isKinematic = true;
        
        
        //yield return new WaitForSecondsRealtime(1f);
        
       // rb.isKinematic = false;
   }

}
