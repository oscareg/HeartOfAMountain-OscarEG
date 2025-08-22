using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;

public class MapCameraManager : MonoBehaviour
{
    public PolygonCollider2D newCollider;  
    public CinemachineCamera Camera;
    // Update is called once per frame
    private void OnTriggerStay2D(Collider2D collision)
    {
        if(collision.CompareTag("BoundingShape"))
        {
            
            var confiner = Camera.GetComponent<CinemachineConfiner2D>();
            newCollider=collision.GetComponent<PolygonCollider2D>();
            if(confiner != null && newCollider != null)
            {
                confiner.BoundingShape2D = newCollider;
                confiner.InvalidateBoundingShapeCache();


            }
        }
    }
}
