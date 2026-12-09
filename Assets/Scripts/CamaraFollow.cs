using UnityEngine;
using UnityEngine.InputSystem;

public class CamaraFollow : MonoBehaviour
{
    public Transform player;           // Personaje al que sigue la cámara
    public float distancia = 8f;       // Distancia entre la cámara y el personaje
    public float altura = 2f;          // Altura del punto al que mira la cámara
    public float sensibilidad = 0.15f; // Sensibilidad del ratón

    float giroY = 15f;                 // Inclinación vertical

    void Start()
    {
        // Esconde el cursor y lo mantiene en el centro de la pantalla.
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void LateUpdate()
    {
        if (player == null) return;

        // Con Escape se libera el cursor para poder salir del juego.
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (Mouse.current != null && Cursor.lockState == CursorLockMode.Locked)
        {
            Vector2 raton = Mouse.current.delta.ReadValue();

            // El ratón en horizontal gira al personaje (y la cámara con él).
            player.Rotate(0f, raton.x * sensibilidad, 0f);

            // El ratón en vertical inclina la cámara.
            giroY -= raton.y * sensibilidad;
            giroY = Mathf.Clamp(giroY, 10f, 60f);
        }

        Quaternion rotacion = Quaternion.Euler(giroY, player.eulerAngles.y, 0f);
        Vector3 objetivo = player.position + Vector3.up * altura;

        transform.position = objetivo + rotacion * new Vector3(0, 0, -distancia);
        transform.LookAt(objetivo);
    }
}