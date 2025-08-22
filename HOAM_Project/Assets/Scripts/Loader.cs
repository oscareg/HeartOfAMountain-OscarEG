using UnityEngine;
using UnityEngine.SceneManagement;

public class Loader : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SceneManager.LoadScene(Random.Range(1,5),LoadSceneMode.Additive);
        SceneManager.LoadScene(Random.Range(1,5),LoadSceneMode.Additive);
        SceneManager.LoadScene(Random.Range(1,5),LoadSceneMode.Additive);
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            for (int i=1; i<10; i++)
            {
                loadRandomScene();
                
            }
           
            
                SceneManager.LoadScene(Random.Range(1,5),LoadSceneMode.Additive);
                SceneManager.LoadScene(Random.Range(1,5),LoadSceneMode.Additive);
                SceneManager.LoadScene(Random.Range(1,5),LoadSceneMode.Additive);
            
           
            
        
        
        }

    }

    void loadRandomScene()
    {
        for (int i=1; i<SceneManager.sceneCount; i++)
            {
                Scene scene = SceneManager.GetSceneAt(i);
                Debug.Log("Escena eliminada:"+ scene);
                SceneManager.UnloadSceneAsync(scene);
                
            }
        
    }
}

