using UnityEngine;
using System.Collections.Generic;
using System.Collections;

[System.Serializable]
public class SaveData 
{
    public Vector2 playerPosition;
    public GameObject lastRespawnPoint;
    public int treasuresinBackpack;
    public bool wasButtonPressed;
}
