using UnityEngine;

public class RotationCorrection : MonoBehaviour
{
public float rotation;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   void Start()
{
    transform.localRotation = Quaternion.Euler(0f, rotation, 0f);
}



}
