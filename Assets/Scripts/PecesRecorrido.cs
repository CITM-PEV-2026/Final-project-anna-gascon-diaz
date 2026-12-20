
using UnityEngine;

public class PecesRecorrido : MonoBehaviour
{
    [Header("Puntos del recorrido")]
    public Transform[] puntos;

    [Header("Movimiento")]
    public float velocidad = 1f;
    public float velocidadGiro = 2f;

    private int puntoActual = 0;

    void Update()
    {
        if (puntos == null || puntos.Length == 0)
            return;

        Transform destino = puntos[puntoActual];

        if (destino == null)
            return;

        // Direccion hacia el siguiente punto
        Vector3 direccion =
            destino.position - transform.position;

        // Girar hacia el destino
        if (direccion.sqrMagnitude > 0.001f)
        {
            Quaternion rotacion =
                Quaternion.LookRotation(direccion);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                rotacion,
                velocidadGiro * Time.deltaTime
            );
        }

        // Mover la manada
        transform.position = Vector3.MoveTowards(
            transform.position,
            destino.position,
            velocidad * Time.deltaTime
        );

        // Comprobar si ha llegado
        if (Vector3.Distance(
            transform.position,
            destino.position) < 0.3f)
        {
            puntoActual++;

            if (puntoActual >= puntos.Length)
            {
                puntoActual = 0;
            }
        }
    }
}
