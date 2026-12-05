using UnityEngine;
using UnityEngine.InputSystem;

public class MovimientoJugadora : MonoBehaviour
{
    [Header("Input")]
    public InputActionReference moveAction;   // Para arrastrar el Player/Move

    [Header("Movimiento")]
    public float velocidad = 4f;              // Metros por segundo al avanzar, en la entrega final cambiará según el estado
    public float velocidadGiro = 120f;        // Son los grados por segundo al girar
    public float velocidadCarrera = 7f;       // Metros por segundo al correr
    public float fuerzaSalto = 5f;             // Velocidad vertical inicial al saltar
    public float gravedad = -9.8f;             // Gravedad que hace que el personaje vuelva al suelo

    CharacterController cc;
    float velocidadVertical;

    void OnEnable() { if (moveAction != null) moveAction.action.Enable(); }
    void OnDisable() { if (moveAction != null) moveAction.action.Disable(); }

    void Start() { cc = GetComponent<CharacterController>(); }

    void Update()
    {
        if (moveAction == null) return;
        Vector2 input = moveAction.action.ReadValue<Vector2>();   // x = A/D, y = W/S

        // A/D gira, W/S avanza o retrocede
        transform.Rotate(0, input.x * velocidadGiro * Time.deltaTime, 0);

        // Por defecto el personaje se mueve a la velocidad normal.
        // Si mantenemos pulsado Shift izquierdo, se utiliza la velocidad de carrera.
        float velocidadActual = velocidad;

        if (Keyboard.current != null &&
            Keyboard.current.leftShiftKey.isPressed)
        {
            velocidadActual = velocidadCarrera;
        }

        // Si toca el suelo (isGrounded), la velocidad vertical es -1,
        // un empujoncito hacia abajo para mantener al personaje en el suelo.
        if (cc.isGrounded)
        {
            velocidadVertical = -1f;

            // Si pulsamos Espacio mientras está en el suelo,
            // le damos una velocidad vertical positiva para que salte.
            // Solo puede saltar cuando está tocando el suelo.
            if (Keyboard.current != null &&
                Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                velocidadVertical = fuerzaSalto;
            }
        }
        else
        {
            // Si está en el aire, la gravedad reduce la velocidad vertical
            // cada frame hasta que el personaje vuelve a caer al suelo.
            velocidadVertical += gravedad * Time.deltaTime;
        }

        // transform.forward: hacia delante según hacia dónde mira el personaje.
        // Utilizamos velocidadActual para diferenciar entre caminar y correr.
        // Vector3.up permite añadir el movimiento vertical del salto y la gravedad.
        Vector3 movimiento = transform.forward * input.y * velocidadActual
                            + Vector3.up * velocidadVertical;

        // Movemos el CharacterController teniendo en cuenta el tiempo
        // entre frames para que el movimiento no dependa de los FPS.
        cc.Move(movimiento * Time.deltaTime);
    }
}