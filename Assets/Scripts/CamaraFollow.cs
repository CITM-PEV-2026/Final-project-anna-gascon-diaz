using UnityEngine;
using UnityEngine.InputSystem;

public class CameraFollow : MonoBehaviour
{
    public Transform player;          // Personaje al que sigue la cámara
    public float distancia = 5f;      // Distancia entre la cámara y el personaje
    public float altura = 1.5f;       // Altura del punto al que mira la cámara
    public float sensibilidad = 0.15f; // Velocidad de giro con el ratón

    float giroX = 0f;
    float giroY = 20f;

    void Start()
    {
        // Bloqueamos el cursor en el centro de la pantalla y lo ocultamos.
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void LateUpdate()
    {
        if (player == null) return;

        // Leemos el desplazamiento del ratón.
        if (Mouse.current != null)
        {
            Vector2 raton = Mouse.current.delta.ReadValue();

            // Movimiento horizontal y vertical de la cámara.
            giroX += raton.x * sensibilidad;
            giroY -= raton.y * sensibilidad;
        }

        // Limitamos el giro vertical para evitar que la cámara
        // se coloque debajo del suelo o dé una vuelta completa.
        giroY = Mathf.Clamp(giroY, 10f, 60f);

        // Calculamos la rotación de la cámara.
        Quaternion rotacion = Quaternion.Euler(giroY, giroX, 0f);

        // Punto del personaje al que queremos mirar.
        Vector3 objetivo = player.position + Vector3.up * altura;

        // Colocamos la cámara detrás del punto objetivo según su rotación.
        transform.position = objetivo + rotacion * new Vector3(0, 0, -distancia);

        // La cámara siempre mira hacia el personaje.
        transform.LookAt(objetivo);

        // Pulsando Escape podemos liberar el cursor.
        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}