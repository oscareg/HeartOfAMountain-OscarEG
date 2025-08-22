using UnityEngine;
using UnityEngine.UIElements;

public class BackgroundControll : MonoBehaviour
{
    private float startPos;
    private float startHeight;
    public GameObject cam;
    public float horizontalParallaxEffect;
    public float verticalParallaxEffect;
    public float length;
    public GameObject spriteRender;

    void Start()
    {
        startPos=transform.position.x;
        startHeight=transform.position.y;
        length=spriteRender.GetComponent<SpriteRenderer>().bounds.size.x;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        float distance = cam.transform.position.x* horizontalParallaxEffect;
        float height = cam.transform.position.y * verticalParallaxEffect;
        float movement = cam.transform.position.x*(1 - horizontalParallaxEffect);
        transform.position =new Vector3(startPos + distance, startHeight + height, transform.position.z);

        if(movement>startPos + length)
        {
            startPos += length;
        }
        else if(movement < startPos-length)
        {
            startPos-= length;
        }
    }
}
