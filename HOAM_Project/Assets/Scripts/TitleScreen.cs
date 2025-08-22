using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.SceneManagement;

public class TitleScreen : MonoBehaviour
{
    [SerializeField] private string sceneToLoad = "MainMenu"; // Cambia esto por el nombre real

    private bool hasSwitched = false;

    void Update()
    {
        if (hasSwitched) return;

        if (Keyboard.current.anyKey.wasPressedThisFrame ||
            Mouse.current.leftButton.wasPressedThisFrame ||
            Mouse.current.rightButton.wasPressedThisFrame ||
            
            Gamepad.current !=null && Gamepad.current.allControls.Any(control => control is ButtonControl button && button.wasPressedThisFrame))
        {
            hasSwitched = true;
            SceneManager.LoadScene(sceneToLoad);
        }
    }
}