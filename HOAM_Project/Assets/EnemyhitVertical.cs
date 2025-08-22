using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;

public class EnemyhitVertical : MonoBehaviour
{
    public GameObject character;
    public float forceY;
    public float forceYOriginal;
    public float forceX;
    public Rigidbody2D rb;
    public BackpackHandler Backpack;
    public bool isBackpackFull;


    void Update()
    {
        BackpackHandler();
        isBackpackFull = Backpack.backpackFull;
        
    }


    
   void OnTriggerEnter2D(Collider2D other)
    {   
       
        
        if (other.CompareTag("harmfulObject"))
        {
            Debug.Log("¡Enemigo detectado: " + other.name + "!");
          

           
          StartCoroutine(Knockback());
          
        }

        
    }

    public void BackpackHandler()
    {
        if (isBackpackFull)
        {
            forceY   = forceYOriginal / 2;
        }
        else if (isBackpackFull == false)
        {
            forceY = forceYOriginal;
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
            
           
                
;
            rb.linearVelocity = new Vector2(rb.linearVelocity.y, forceY );
            yield return new WaitForSecondsRealtime(1f*Time.deltaTime);
            
            
        
        }

}
