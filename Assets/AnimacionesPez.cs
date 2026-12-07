
using UnityEngine;
using UnityEngine.InputSystem;

public class MovimientoPez : MonoBehaviour
{
    [Header("Input")]
    public InputActionReference moveAction;   // Player/Move
    public InputActionReference runAction;    // Player/Run
    public InputActionReference jumpAction;   // Player/Jump

    [Header("Movimiento")]
    public float velocidad = 4f;
    public float velocidadGiro = 120f;
    public float velocidadCarrera = 7f;
    public float fuerzaSalto = 5f;
    public float gravedad = -9.8f;

    [Header("Animaciones")]
    public Animator animator;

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

    void Start()
    {
        cc = GetComponent<CharacterController>();

        if (animator == null)
            animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (moveAction == null || cc == null) return;

        Vector2 input = moveAction.action.ReadValue<Vector2>();

        // ANIMACIONES: Idle o Run
        bool estaCorriendo = Mathf.Abs(input.y) > 0.1f;

        if (animator != null)
            animator.SetBool("IsRunning", estaCorriendo);

        // A/D gira, W/S avanza o retrocede
        transform.Rotate(0, input.x * velocidadGiro * Time.deltaTime, 0);

        // Velocidad normal o carrera con Shift
        float velocidadActual = velocidad;

        if (runAction != null && runAction.action.IsPressed())
            velocidadActual = velocidadCarrera;

        if (cc.isGrounded)
        {
            velocidadVertical = -1f;

            // Salto con espacio
            if (jumpAction != null && jumpAction.action.WasPressedThisFrame())
                velocidadVertical = fuerzaSalto;
        }
        else
        {
            velocidadVertical += gravedad * Time.deltaTime;
        }

        Vector3 movimiento = transform.forward * input.y * velocidadActual
                           + Vector3.up * velocidadVertical;

        cc.Move(movimiento * Time.deltaTime);
    }
}
