using UnityEngine;
using UnityEngine.UI;

public class TransparentText : MonoBehaviour
{
    public Text text;         
    public float speed = 2f;  
    public float minAlpha = 0.2f;
    public float maxAlpha = 1f;

    private Color originalColor;

    void Start()
    {
        if (text == null) text = GetComponent<Text>();
        originalColor = text.color;
    }

    void Update()
    {
        float alpha = Mathf.Lerp(minAlpha, maxAlpha, (Mathf.Sin(Time.time * speed) + 1f) / 2f);
        text.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
    }
}
