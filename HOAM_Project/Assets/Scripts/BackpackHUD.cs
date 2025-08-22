using UnityEngine;
using UnityEngine.UI;

public class BackpackHUD : MonoBehaviour
{
    public Image mochilaImage;         
    public Sprite[] mochilaSprites;    

    public BackpackHandler contador;   

    void Update()
    {
        int counter = contador.treasuresCollected;

       
        if (counter >= 1 && counter <= 3)
        {
            mochilaImage.sprite = mochilaSprites[counter - 1];
        }
    }
}