using Unity.Cinemachine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class PlatformCollapsable : MonoBehaviour
{
    public float fallTimer = 2f;
    public float destroyTimer = 1f;
    bool isFalling;
    Rigidbody2D rb;
    public AudioSource audioSource;
    void Start()
    {
        rb=GetComponent<Rigidbody2D>(); 
    }

    
    void Update()
    {
        
    }
     void OnCollisionEnter2D(Collision2D collision)
    {
        if(!isFalling && collision.gameObject.CompareTag("Jugador"))
        {
            StartCoroutine(DropDown());
        }
    }
    private IEnumerator DropDown()
    {
        isFalling = true;
        yield return new WaitForSeconds(fallTimer);
        rb.bodyType = RigidbodyType2D.Dynamic;
        audioSource.Play();
        Destroy(gameObject, destroyTimer);
    }
}
