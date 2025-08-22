using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.SceneManagement;

public class BackpackHandler : MonoBehaviour
{
    public int maxCapacity=3;
    public int treasuresCollected = 0;
    public bool backpackFull;
    public bool isStorage;

    public Collider2D currentTreasure;
    private InputAction gettingTreasureAction;
    public bool isTreasure;

    void Awake()
    {
        gettingTreasureAction = new InputAction(type: InputActionType.Button, binding: "<Keyboard>/f", interactions: "hold(duration=0.3)");
        gettingTreasureAction.performed += TreasureCollect;
        gettingTreasureAction.Enable();
    }
    void Update()
    {
        //Backpack capacity flag
        if (treasuresCollected == maxCapacity)
        {
            backpackFull = true;
        }
        else
        {
            backpackFull= false;
        }
        
    }
    public void TreasureCollect(InputAction.CallbackContext context)
    {
        if(context.performed)
        {
            if ( isTreasure==true)
            {
                if (treasuresCollected < maxCapacity)
                {
                    treasuresCollected++;
                    Debug.Log("Tesoros: " + treasuresCollected);
                    Destroy(currentTreasure.gameObject);
                    currentTreasure = null;
                }
                else
                {
                    Debug.Log("MochilaLlena");
                    
                }
            }
            if(isStorage==true && isTreasure==false)
            {
                if(treasuresCollected == maxCapacity)
                {
                    treasuresCollected = treasuresCollected - maxCapacity;
                    SceneManager.LoadScene("ThanksforPlaying");
                }
            }
        }
        
        
    }
    public void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Tesoro"))
        {
            currentTreasure = other;
            isTreasure=true;
        }
        if(other.CompareTag("Paloma"))
        {
            isStorage = true;
        }
    }
    public void OnTriggerExit2D(Collider2D other)
    {
        if(other==currentTreasure)
        {
            currentTreasure=null;
            isTreasure = false;
        }
        if(other.CompareTag("Paloma"))
        {
            isStorage=false;
        }
    }
    public void TreasureDestroyer()
    {
        if (isTreasure==true)
        {
            //currentTreasure = other;
        }
    }
}
