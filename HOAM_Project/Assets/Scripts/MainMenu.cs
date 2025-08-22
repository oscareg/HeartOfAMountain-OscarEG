using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using System.IO;

public class MainMenu : MonoBehaviour
{
    public GameObject settingsMenu;
    public GameObject mainMenu;
    private string savePath => Path.Combine(Application.persistentDataPath, "saveData.json");
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void PlayGame()
    {
        if(File.Exists(savePath))
        {
            File.Delete(savePath);
            Debug.Log("SaveData Deleted");
        }
        else
        {
            Debug.Log("No SaveData");
        }
        SceneManager.LoadScene("Level_1");
        
    }

    public void Load()
    {
        SceneManager.LoadScene("Level_1");
    }
    public void BacktoMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
    Application.Quit();
#endif
    }
    public void Settings()
    {
        settingsMenu.SetActive(true);
        mainMenu.SetActive(false);
    }
    public void backFromSettings()
    {
        settingsMenu.SetActive(false);
        mainMenu.SetActive(true);
    }

    public void Credits()
    {
        SceneManager.LoadScene("Credits");
    }


}
