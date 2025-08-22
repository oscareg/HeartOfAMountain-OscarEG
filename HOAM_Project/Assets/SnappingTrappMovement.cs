using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;
public class MovimientoPingPong : MonoBehaviour
{
    public float distancia = 5f;         // Distancia total de movimiento
    public float velocidad = 2f;         // Velocidad de movimiento
    public float tiempoEspera = 1f;      // Tiempo de espera antes de cambiar de dirección

    private Vector3 puntoInicial;
    private Vector3 puntoDestino;
    private bool moviendoADestino = true;
    private bool esperando = false;

    void Start()
    {
        puntoInicial = transform.position;
        puntoDestino = puntoInicial + Vector3.right * distancia;
        StartCoroutine(Mover());
    }

    IEnumerator Mover()
    {
        while (true)
        {
            if (!esperando)
            {
                Vector3 objetivo = moviendoADestino ? puntoDestino : puntoInicial;
                transform.position = Vector3.MoveTowards(transform.position, objetivo, velocidad * Time.deltaTime);

                if (Vector3.Distance(transform.position, objetivo) < 0.01f)
                {
                    esperando = true;
                    yield return new WaitForSeconds(tiempoEspera);
                    moviendoADestino = !moviendoADestino;
                    esperando = false;
                }
            }
            yield return null;
        }
    }
}