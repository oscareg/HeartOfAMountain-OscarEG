using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;


public class SaveManager : MonoBehaviour
{
    private string saveLocation;
    void Start()
    {
        saveLocation = Path.Combine(Application.persistentDataPath, "saveData.json");
        LoadGame();
    }
    //private void OnApplicationQuit()
    //{
    //    SaveGame(); 
       
    //}
    // Update is called once per frame
    public void SaveGame()
    {
        GameObject playerButtonActivation = GameObject.FindGameObjectWithTag("Jugador");
        GameObject respawnManager = GameObject.FindGameObjectWithTag("RespawnManager");
        GameObject playerBackPack = GameObject.FindGameObjectWithTag("Jugador");
        ButtonActivation ButtonScript = playerButtonActivation.GetComponent<ButtonActivation>();
        BackpackHandler currentTreasures = playerBackPack.GetComponent<BackpackHandler>();
        playersRespawnandHealth respawnScript = respawnManager.GetComponent<playersRespawnandHealth>();
        SaveData saveData = new SaveData
        {
            playerPosition = GameObject.FindGameObjectWithTag("Jugador").transform.position,
            treasuresinBackpack = currentTreasures.treasuresCollected,
            lastRespawnPoint = respawnScript.respawnZone,
            wasButtonPressed = ButtonScript.buttonPressed

        };
        File.WriteAllText(saveLocation, JsonUtility.ToJson(saveData));
        Debug.Log(Application.persistentDataPath);
    }

    public void LoadGame()
    {
        if(File.Exists(saveLocation)) 
        {
            SaveData saveData = JsonUtility.FromJson<SaveData>(File.ReadAllText(saveLocation));
            GameObject respawnManager = GameObject.FindGameObjectWithTag("RespawnManager");
            GameObject playerBackPack = GameObject.FindGameObjectWithTag("Jugador");
            GameObject playerButtonActivation = GameObject.FindGameObjectWithTag("Jugador");
            ButtonActivation ButtonScript = playerButtonActivation.GetComponent<ButtonActivation>();
            BackpackHandler currentTreasures = playerBackPack.GetComponent<BackpackHandler>();
            playersRespawnandHealth respawnScript = respawnManager.GetComponent<playersRespawnandHealth>();

            ButtonScript.buttonPressed = saveData.wasButtonPressed;
            currentTreasures.treasuresCollected = saveData.treasuresinBackpack;
            GameObject.FindGameObjectWithTag("Jugador").transform.position = saveData.playerPosition;
            
            if(respawnScript != null) 
            {
                respawnScript.respawnZone = saveData.lastRespawnPoint;
            }
            
           
        }
        else
        {
            SaveGame();
        }
    }
}
