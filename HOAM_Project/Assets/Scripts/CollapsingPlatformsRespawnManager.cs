using UnityEngine;
using System.Collections;


public class CollapsingPlatformRespawnManager : MonoBehaviour
{
   
    public GameObject activeObject;
    public GameObject replacementPrefab;
    public Transform spawnPoint;
    public playersRespawnandHealth hasfailed;
    public int failedstate;
    public float failedStateTime = 1f;
    public bool hasInstantieted;
    public float x;
    public float y;
    public float z;

    void Update()
    {
        failedstate = hasfailed.failed;
        OnFail();
    }

    public void OnFail()
    {
        
        if (failedstate == 1 && !hasInstantieted)
        {

             
            StartCoroutine(EjecutarConEspera());
            Destroy(activeObject);
            Vector3 spawnPosition = new Vector3(x, y, z); 
            Instantiate(replacementPrefab, spawnPosition, Quaternion.identity);
            activeObject = replacementPrefab.gameObject;
            hasInstantieted = true;
            
        }
        else if(failedstate != 0)
        {
            hasInstantieted = false;
        }
        
    }

    IEnumerator EjecutarConEspera()
    {
        
       
        yield return new WaitForSecondsRealtime(failedStateTime);
       
        

    }
}
