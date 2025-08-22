using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;


public class Parry : MonoBehaviour
{
    [Header("AudioManagement")]
    public AudioSource slash;
    


    [Header("HitHandle")]
     public GameObject attackCircleNorth;
     public GameObject attackCircleSouth;
     public GameObject attackCircleForward;
     
     private InputAction parryAction;
     public float   parryTime = 0.5f;
     public bool isAttacking;

     public bool pointingvertical;

    void Start()
    {
        slash = GetComponent<AudioSource>();
        attackCircleForward.SetActive(false);
        
        attackCircleNorth.SetActive(false);
        attackCircleSouth.SetActive(false);

        pointingvertical=false;

    }
     void Awake()
    {
        parryAction = new InputAction(type: InputActionType.Button, binding: "<Keyboard>/j");
        parryAction.performed += ParryActivate;
        parryAction.Enable();
    }


   
    void Update()
    {
    /*
        if(Input.GetKey(KeyCode.W))
        {
            pointingUp=true;
        }
        */
    }

    public void ParryActivate(InputAction.CallbackContext context)
    {   
        
        
        if(context.performed && Input.GetKey(KeyCode.W))
        {
            //Debug.Log("Parry performed");
            pointingvertical=true;

            //slash.Play();
           StartCoroutine(ParrySlashNorth());

            
        }
        if(context.performed && Input.GetKey(KeyCode.S))
        {
            //Debug.Log("Parry performed");
            pointingvertical=true;
            //slash.Play();
            StartCoroutine(ParrySlashSouth());

            
        }
        if(context.performed && !pointingvertical)
        {
            //Debug.Log("Parry performed");
            //slash.Play();
            StartCoroutine(ParrySlashFwd());

            
        }
        /*
        if(context.performed && Input.GetKey(KeyCode.W))
        {
            Debug.Log("Parry performed");
           StartCoroutine(ParrySlashNorth());

            
        }
        */
        

    }

    IEnumerator  ParrySlashFwd()
    {
        
        attackCircleForward.SetActive(true);
        //slash.Play();
        yield return new WaitForSecondsRealtime(parryTime);
        attackCircleForward.SetActive(false);
             
    }



    IEnumerator  ParrySlashNorth()
    {
        
        attackCircleNorth.SetActive(true);
        yield return new WaitForSecondsRealtime(parryTime);
        attackCircleNorth.SetActive(false);
        pointingvertical=false;
             
    }

    IEnumerator  ParrySlashSouth()
    {
        
        attackCircleSouth.SetActive(true);
        yield return new WaitForSecondsRealtime(parryTime);
        attackCircleSouth.SetActive(false);
        pointingvertical=false;
             
    }

   
}
