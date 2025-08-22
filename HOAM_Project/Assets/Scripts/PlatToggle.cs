using UnityEngine;
using System.Collections;
public class PlatToggle : MonoBehaviour
{
    public float distanciaX = 1.5f;                    
    public OnOffPlatform controladorTiempo;       

    private Vector3 posicionInicialLocal;
    private Vector3 posicionObjetivoLocal;
    private bool moviendo = false;

    void Start()
    {
        posicionInicialLocal = transform.localPosition;
        posicionObjetivoLocal = posicionInicialLocal + new Vector3(-distanciaX, 0f, 0f);
        StartCoroutine(MoverRutina());
    }

    System.Collections.IEnumerator MoverRutina()
    {
        while (true)
        {
            
            yield return MoverA(transform, posicionObjetivoLocal, 0f);
            yield return new WaitForSeconds(controladorTiempo.toggleInterval);

            
            yield return MoverA(transform, posicionInicialLocal, 0);
            yield return new WaitForSeconds(controladorTiempo.toggleInterval);
        }
    }

    IEnumerator MoverA(Transform obj, Vector3 destinoLocal, float duracion)
    {
        Vector3 startpos = obj.localPosition;
        float tiempo = 0f;

        while (tiempo < duracion)
        {
            obj.localPosition = Vector3.Lerp(startpos, destinoLocal, tiempo / duracion);
            tiempo += Time.deltaTime;
            yield return null;
        }

        obj.localPosition = destinoLocal;
    }
}