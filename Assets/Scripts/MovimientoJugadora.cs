using UnityEngine;
using UnityEngine.InputSystem;

public class MovimientoJugadora : MonoBehaviour
{
    [Header("Input")]
    public InputActionReference moveAction;   // Player/Move
    public InputActionReference runAction;    // Player/Run
    public InputActionReference jumpAction;   // Player/Jump

    [Header("Movimiento")]
    public float velocidad = 4f;              // Metros por segundo al avanzar, en la entrega final cambiará según el estado
    public float velocidadGiro = 120f;        // Grados por segundo al girar
    public float velocidadCarrera = 7f;       // Metros por segundo al correr
    public float fuerzaSalto = 5f;            // Velocidad vertical inicial al saltar
    public float gravedad = -9.8f;            // Gravedad que hace que el personaje vuelva al suelo

    CharacterController cc;
    float velocidadVertical;

    void OnEnable()
    {
        if (moveAction != null) moveAction.action.Enable();
        if (runAction != null) runAction.action.Enable();
        if (jumpAction != null) jumpAction.action.Enable();
    }

    void OnDisable()
    {
        if (moveAction != null) moveAction.action.Disable();
        if (runAction != null) runAction.action.Disable();
        if (jumpAction != null) jumpAction.action.Disable();
    }

    void Start() { cc = GetComponent<CharacterController>(); }

    void Update()
    {
        if (moveAction == null) return;
        Vector2 input = moveAction.action.ReadValue<Vector2>();   // x = A/D, y = W/S

        // A/D gira, W/S avanza o retrocede
        transform.Rotate(0, input.x * velocidadGiro * Time.deltaTime, 0);

        // Velocidad normal; si se mantiene la acción Run (Shift), velocidad de carrera
        float velocidadActual = velocidad;
        if (runAction != null && runAction.action.IsPressed())
            velocidadActual = velocidadCarrera;

        if (cc.isGrounded)
        {
            // Empujoncito hacia abajo para mantenerla pegada al suelo
            velocidadVertical = -1f;

            // Solo puede saltar cuando toca el suelo
            if (jumpAction != null && jumpAction.action.WasPressedThisFrame())
                velocidadVertical = fuerzaSalto;
        }
        else
        {
            // En el aire, la gravedad reduce la velocidad vertical cada frame
            velocidadVertical += gravedad * Time.deltaTime;
        }

        Vector3 movimiento = transform.forward * input.y * velocidadActual
                           + Vector3.up * velocidadVertical;

        cc.Move(movimiento * Time.deltaTime);
    }
}