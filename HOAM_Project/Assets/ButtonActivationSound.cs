using UnityEngine;

public class ButtonActivationSound : MonoBehaviour
{

    public GameObject player;
    public bool isButtonActive;
    public AudioSource audioSource;
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Jugador");

    }

    // Update is called once per frame
    void Update()
    {
        isButtonActive = player.GetComponent<ButtonActivation>().buttonPressed;
        if (isButtonActive)
        {
            audioSource.Play();
        }
    }
}
