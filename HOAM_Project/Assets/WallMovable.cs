using UnityEngine;

public class WallMovable : MonoBehaviour
{
    public Transform pos1;
    public Transform pos2;
    public float movingSpeed = 3f;
    private Vector3 nextPos;
    void Start()
    {
        nextPos = pos2.position;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, nextPos, movingSpeed * Time.deltaTime);
        if (transform.position == nextPos)
        {
            nextPos = (nextPos == pos1.position) ? pos2.position : pos1.position;
        }
    }

    //private void OnCollisionEnter2D(Collision2D collision)
    //{
    //    if (collision.gameObject.CompareTag("Jugador"))
    //    {
    //        collision.gameObject.transform.parent = transform;
    //    }
    //}
    //private void OnCollisionExit2D(Collision2D collision)
    //{
    //    if (collision.gameObject.CompareTag("Jugador"))
    //    {
    //        collision.gameObject.transform.parent = null;
    //    }
    //}
}
