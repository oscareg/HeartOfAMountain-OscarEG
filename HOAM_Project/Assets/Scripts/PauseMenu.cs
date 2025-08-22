using UnityEngine;
using Unity.Collections;
using UnityEngine.InputSystem;
using System.Collections;

public class PauseMenu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public GameObject PauseCanvas;
    public bool isPaused=false;
    public GameObject PauseVolume;

    [SerializeField] private SaveManager saveManager;

    void Update()
    {
        Pause();
    }

    public void PauseGame(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            //PauseCanvas.SetActive(true);
            //Time.timeScale = 0;
            isPaused = !isPaused;
           
        }
        //StartCoroutine(EjecutarConEspera());
        //if(context.performed && isPaused) 
        //{
        //    PauseCanvas.SetActive(false);
        //    Time.timeScale = 1; 
        //    isPaused = false;
        //    Debug.Log("Isnt paused");
        //}
    }

    public void Jump(InputAction.CallbackContext context)
    {
        if (context.performed && isPaused==true)
        {
            saveManager.SaveGame();
            
        }
    }
    IEnumerator EjecutarConEspera()
    {
        yield return new WaitForSeconds(0.1f);
    }
    public void Pause()
    {
        if (isPaused)
        {
            PauseCanvas.SetActive(true);
            PauseVolume.SetActive(true);    
            Time.timeScale = 0;
            //Debug.Log("Is paused");

        }
        if (!isPaused)
        {
            PauseCanvas.SetActive(false);
            PauseVolume.SetActive(false);

            Time.timeScale = 1;
            //Debug.Log("Isnt paused");

        }
    }



}
