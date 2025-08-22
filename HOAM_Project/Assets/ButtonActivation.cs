using UnityEngine;
using UnityEngine.InputSystem;

public class ButtonActivation : MonoBehaviour
{
    public GameObject activationObjects;
    public GameObject activationObjects2;
    public GameObject activationObjects3;
    public GameObject activationObjects4;
    public GameObject activationObjects5;
    public GameObject activationObjects6;
    public GameObject Button;
    public bool isButtonAvailable;
    public Material activationMaterial;
    public bool buttonPressed;

   
    void Start()
    {
        activationObjects.SetActive(false);
        activationObjects2.SetActive(false);
        activationObjects3.SetActive(false);
        activationObjects4.SetActive(true);
        activationObjects5.SetActive(true);
        activationObjects6.SetActive(true);
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
       
        if(collision.gameObject.CompareTag("Botón"))
        {
            isButtonAvailable = true;
            Button= collision.gameObject;
        }
    }
    public void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Botón"))
        {
            isButtonAvailable = false;
            Button = null;
        }
    }

    public void Interact(InputAction.CallbackContext context)
    {
        //if(context.performed)
        //{
        //    if (isButtonAvailable == true)
        //    {
        //        activationObjects.SetActive(true);
        //        Button.GetComponent<Renderer>().material = activationMaterial;
        //    }
        //}
        if (isButtonAvailable == true)
        {
            activationObjects.SetActive(true);
            activationObjects2.SetActive(true);
            activationObjects3.SetActive(true);
            activationObjects4.SetActive(false);
            activationObjects5.SetActive(false);
            activationObjects6.SetActive(false);
            Button.GetComponent<Renderer>().material = activationMaterial;
            buttonPressed = true;
            Debug.Log("activó el botón");

        }

    }
}
