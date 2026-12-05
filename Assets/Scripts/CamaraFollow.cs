using UnityEngine;
using UnityEngine.InputSystem;

public class CamaraFollow : MonoBehaviour
{
    public Transform player;          // Personaje al que sigue la cámara
    public float distancia = 8f;      // Distancia entre la cámara y el personaje
    public float altura = 2f;         // Altura del punto al que mira la cámara
    public float sensibilidad = 0.15f; // Sensibilidad del ratón

    float giroX = 0f;
    float giroY = 35f;

    void LateUpdate()
    {
        if (player == null) return;

        // Solo podemos girar libremente la cámara
        // mientras mantenemos pulsado el botón derecho del ratón.
        if (Mouse.current != null &&
            Mouse.current.rightButton.isPressed)
        {
            Vector2 raton = Mouse.current.delta.ReadValue();

            giroX += raton.x * sensibilidad;
            giroY -= raton.y * sensibilidad;

            // Limitamos la inclinación vertical de la cámara.
            giroY = Mathf.Clamp(giroY, 10f, 60f);
        }

        // Sumamos el giro del personaje para que la cámara
        // siga su dirección cuando se mueve.
        Quaternion rotacion = Quaternion.Euler(
            giroY, player.eulerAngles.y + giroX, 0f);

        // Punto del personaje al que mira la cámara.
        Vector3 objetivo = player.position + Vector3.up * altura;

        // Colocamos la cámara a la distancia establecida.
        transform.position = objetivo +
            rotacion * new Vector3(0, 0, -distancia);

        // La cámara siempre mira hacia el personaje.
        transform.LookAt(objetivo);
    }
}