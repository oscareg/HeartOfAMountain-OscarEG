using UnityEngine;

public class PlataformaFragil : MonoBehaviour
{
   
    public float tiempoAntesDeCaer = 2f; 
    public Rigidbody2D rb;               

    private float tiempoEncima = 0f;
    private bool jugadorEncima = false;

    void Start()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody2D>();

        rb.bodyType = RigidbodyType2D.Kinematic; 
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Jugador"))
        {
            jugadorEncima = true;
            tiempoEncima += Time.deltaTime;

            if (tiempoEncima >= tiempoAntesDeCaer)
            {
                rb.bodyType = RigidbodyType2D.Dynamic; 
            }
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Jugador"))
        {
            jugadorEncima = false;
            tiempoEncima = 0f; 
        }
    }


}