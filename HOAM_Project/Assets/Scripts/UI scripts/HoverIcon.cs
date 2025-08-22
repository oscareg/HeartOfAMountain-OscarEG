using UnityEngine;

public class HoverIcon : MonoBehaviour
{

    public GameObject icon;
     void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Jugador"))
        { 
            icon.SetActive(true);
        }
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Jugador"))
        {
            icon.SetActive(false);
        }
    }
}
