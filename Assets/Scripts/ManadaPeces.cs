
using UnityEngine;

public class ManadaPeces : MonoBehaviour
{
    [Header("Referencias")]
    public Transform jugador;
    public Transform[] puntosRecorrido;

    [Header("Deteccion")]
    public float distanciaDeteccion = 6f;
    public float distanciaSalida = 8f;

    [Header("Movimiento")]
    public float velocidad = 2f;
    public float velocidadHuida = 3f;
    public float velocidadGiro = 3f;
    public float distanciaHuida = 4f;

    private int puntoActual = 0;
    private bool huyendo = false;

    private Transform[] renderizados;
    private Vector3 destinoHuida;

    void Start()
    {
        // Guardamos los objetos visuales de los peces
        Renderer[] renderers =
            GetComponentsInChildren<Renderer>();

        renderizados = new Transform[renderers.Length];

        for (int i = 0; i < renderers.Length; i++)
        {
            renderizados[i] = renderers[i].transform;
        }
    }

    void Update()
    {
        if (jugador == null) return;

        float distancia = DistanciaAlJugador();

        // Empezar a huir
        if (!huyendo && distancia <= distanciaDeteccion)
        {
            huyendo = true;

            // Dirección contraria al jugador
            Vector3 direccion =
                transform.position - jugador.position;

            if (direccion.sqrMagnitude < 0.001f)
                direccion = -transform.forward;

            direccion.Normalize();

            // Guardamos un destino fijo para la huida
            destinoHuida =
                transform.position + direccion * distanciaHuida;
        }

        // Dejar de huir cuando el jugador se aleja
        if (huyendo && distancia >= distanciaSalida)
        {
            huyendo = false;
        }

        // Movimiento
        if (huyendo)
        {
            MoverHacia(destinoHuida, velocidadHuida);
        }
        else
        {
            SeguirRecorrido();
        }
    }

    float DistanciaAlJugador()
    {
        if (renderizados == null || renderizados.Length == 0)
        {
            return Vector3.Distance(
                transform.position,
                jugador.position
            );
        }

        float distanciaMinima = Mathf.Infinity;

        foreach (Transform objeto in renderizados)
        {
            if (objeto == null) continue;

            Renderer r = objeto.GetComponent<Renderer>();
            if (r == null) continue;

            Vector3 puntoCercano =
                r.bounds.ClosestPoint(jugador.position);

            float distancia = Vector3.Distance(
                jugador.position,
                puntoCercano
            );

            if (distancia < distanciaMinima)
                distanciaMinima = distancia;
        }

        return distanciaMinima;
    }

    void SeguirRecorrido()
    {
        if (puntosRecorrido == null ||
            puntosRecorrido.Length == 0) return;

        Transform destino = puntosRecorrido[puntoActual];

        if (destino == null) return;

        MoverHacia(destino.position, velocidad);

        if (Vector3.Distance(
            transform.position,
            destino.position) < 0.3f)
        {
            puntoActual++;

            if (puntoActual >= puntosRecorrido.Length)
                puntoActual = 0;
        }
    }

    void MoverHacia(Vector3 destino, float velocidadActual)
    {
        Vector3 direccion = destino - transform.position;

        if (direccion.sqrMagnitude < 0.01f) return;

        Quaternion rotacion =
            Quaternion.LookRotation(direccion);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            rotacion,
            velocidadGiro * Time.deltaTime
        );

        transform.position = Vector3.MoveTowards(
            transform.position,
            destino,
            velocidadActual * Time.deltaTime
        );
    }
}
