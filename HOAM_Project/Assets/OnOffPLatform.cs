using UnityEngine;

public class OnOffPlatform : MonoBehaviour
{
    [Header("ActivationTime")]
    
    public float toggleInterval = 2f;
    public MeshRenderer togglePlat;
    public ButtonActivation activation;
    public bool isButtonPressed;
    public int activeCounter=0;

    public BoxCollider2D collider;

    void Start()
    {
        collider = GetComponent<BoxCollider2D>();
        //StartCoroutine(ToggleColliderRoutine());
        collider.enabled = false;
        togglePlat.enabled = false;
     
    }
    void Update()
    {
        isButtonPressed = activation.buttonPressed;
        Toggle();

    }

    private System.Collections.IEnumerator ToggleColliderRoutine()
    {
        while (true)
        {
            collider.enabled = !collider.enabled;
            togglePlat.enabled = !togglePlat.enabled;
            yield return new WaitForSeconds(toggleInterval);

        }

    }

    public void Toggle()
    {

        if(isButtonPressed==true && activeCounter==0)
        {
            activeCounter++;
            StartCoroutine(ToggleColliderRoutine());
        }
            
        


    }
}
