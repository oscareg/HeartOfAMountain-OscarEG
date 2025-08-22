using UnityEngine;
using UnityEngine.UI;

public class HoverBackpack : MonoBehaviour
{
    public float amplitude = 10f;  
    public float speed = 2f;       

    private RectTransform rectTransform;
    private Vector2 originalPos;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        originalPos = rectTransform.anchoredPosition;
    }

    void Update()
    {
        float offsetY = Mathf.Sin(Time.time * speed) * amplitude;
        rectTransform.anchoredPosition = originalPos + new Vector2(0f, offsetY);
    }
}
