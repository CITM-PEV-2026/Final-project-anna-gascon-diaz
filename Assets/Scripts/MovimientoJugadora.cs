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
    public float multiplicadorVelocidad = 1f;   // lo controla PersonajeReactor según el estado
    public float estadoMinimoParaCorrer = -0.3f; // por debajo de este estado no puede correr

    [Header("Orientación del modelo")]
    public Transform modeloVisual;            // Arrastra aquí Pez_Visual
    public float velocidadGiroModelo = 540f;  // Grados por segundo al girar hacia la dirección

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

        // Velocidad normal; si se mantiene la acción Run (Shift), velocidad de carrera
        float velocidadActual = velocidad * multiplicadorVelocidad;

        // En distopía no puede correr: solo caminar
        bool puedeCorrer = WorldStateManager.Instance == null
                           || WorldStateManager.Instance.worldState > estadoMinimoParaCorrer;

        if (puedeCorrer && runAction != null && runAction.action.IsPressed())
            velocidadActual = velocidadCarrera * multiplicadorVelocidad;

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

        // Dirección en la que quiere moverse (respecto a hacia donde mira la jugadora)
        Vector3 direccion = transform.forward * input.y + transform.right * input.x;
        if (direccion.magnitude > 1f) direccion.Normalize();   // evita ir más rápido en diagonal

        // Gira el modelo para que mire hacia donde se mueve
        if (modeloVisual != null)
        {
            if (direccion.sqrMagnitude > 0.01f)
            {
                // Se mueve: el modelo mira hacia donde va
                Quaternion destino = Quaternion.LookRotation(direccion, Vector3.up);
                modeloVisual.rotation = Quaternion.RotateTowards(
                    modeloVisual.rotation, destino, velocidadGiroModelo * Time.deltaTime);
            }
            else
            {
                // Parado: vuelve a mirar hacia delante (hacia donde apunta la cámara)
                modeloVisual.rotation = Quaternion.RotateTowards(
                    modeloVisual.rotation, transform.rotation, velocidadGiroModelo * Time.deltaTime);
            }
        }

        Vector3 movimiento = direccion * velocidadActual + Vector3.up * velocidadVertical;

        cc.Move(movimiento * Time.deltaTime);
    }
}