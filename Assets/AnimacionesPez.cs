
using UnityEngine;
using UnityEngine.InputSystem;

public class MovimientoPez : MonoBehaviour
{
    [Header("Input")]
    public InputActionReference moveAction;
    public InputActionReference runAction;
    public InputActionReference jumpAction;

    [Header("Movimiento")]
    public float velocidad = 4f;
    public float velocidadCarrera = 7f;
    public float fuerzaSalto = 5f;
    public float gravedad = -9.8f;

    [Header("Camara")]
    public Transform cameraPivot;
    public float sensibilidadRaton = 0.15f;
    public float anguloMinimo = -60f;
    public float anguloMaximo = 60f;
    public float alturaCamara = 1.5f;

    [Header("Colision Camara")]
    public float distanciaCamara = 5f;
    public float distanciaMinima = 0.3f;
    public float radioCamara = 0.2f;
    public float velocidadCamara = 10f;
    public LayerMask capasCamara = ~0;

    [Header("Animaciones")]
    public Animator animator;

    CharacterController cc;
    float velocidadVertical;
    float cameraPitch;

    Camera camaraJugador;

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

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Start()
    {
        cc = GetComponent<CharacterController>();

        if (animator == null)
            animator = GetComponent<Animator>();

        if (cameraPivot != null)
            camaraJugador = cameraPivot.GetComponentInChildren<Camera>();

        if (camaraJugador != null)
        {
            camaraJugador.transform.localPosition =
                new Vector3(0, 0, -distanciaCamara);
        }

        if (cameraPivot != null)
        {
            cameraPivot.localPosition =
                new Vector3(
                    cameraPivot.localPosition.x,
                    alturaCamara,
                    cameraPivot.localPosition.z
                );
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (moveAction == null || cc == null) return;

        // CAMARA CON EL RATON
        if (Mouse.current != null)
        {
            Vector2 lookInput = Mouse.current.delta.ReadValue();

            transform.Rotate(
                0,
                lookInput.x * sensibilidadRaton,
                0
            );

            cameraPitch -= lookInput.y * sensibilidadRaton;

            cameraPitch = Mathf.Clamp(
                cameraPitch,
                anguloMinimo,
                anguloMaximo
            );

            if (cameraPivot != null)
            {
                cameraPivot.localRotation =
                    Quaternion.Euler(cameraPitch, 0, 0);
            }
        }

        // MOVIMIENTO
        Vector2 input = moveAction.action.ReadValue<Vector2>();

        bool estaMoviendose = input.magnitude > 0.1f;

        bool correRapido = estaMoviendose &&
            runAction != null && runAction.action.IsPressed();

        if (animator != null)
        {
            animator.SetBool("IsMoving", estaMoviendose);
            animator.SetBool("IsFast", correRapido);
        }

        float velocidadActual = correRapido
            ? velocidadCarrera
            : velocidad;

        Vector3 movimiento =
            transform.forward * input.y +
            transform.right * input.x;

        movimiento = movimiento.normalized * velocidadActual;

        // SALTO Y GRAVEDAD
        if (cc.isGrounded)
        {
            if (velocidadVertical < 0)
                velocidadVertical = -1f;

            if (jumpAction != null &&
                jumpAction.action.WasPressedThisFrame())
            {
                velocidadVertical = fuerzaSalto;

                if (animator != null)
                    animator.SetBool("IsJumping", true);
            }
        }
        else
        {
            velocidadVertical += gravedad * Time.deltaTime;
        }

        movimiento.y = velocidadVertical;

        cc.Move(movimiento * Time.deltaTime);

        if (cc.isGrounded && velocidadVertical <= 0)
        {
            if (animator != null)
                animator.SetBool("IsJumping", false);
        }

        // COLISION DE LA CAMARA
        ActualizarDistanciaCamara();
    }

    void ActualizarDistanciaCamara()
    {
        if (cameraPivot == null || camaraJugador == null)
            return;

        Vector3 origen = cameraPivot.position;
        Vector3 direccion = -cameraPivot.forward;

        float distanciaFinal = distanciaCamara;

        if (Physics.SphereCast(
            origen,
            radioCamara,
            direccion,
            out RaycastHit hit,
            distanciaCamara,
            capasCamara,
            QueryTriggerInteraction.Ignore))
        {
            distanciaFinal = Mathf.Max(
                distanciaMinima,
                hit.distance - radioCamara
            );
        }

        Vector3 posicionObjetivo =
            new Vector3(0, 0, -distanciaFinal);

        camaraJugador.transform.localPosition =
            Vector3.Lerp(
                camaraJugador.transform.localPosition,
                posicionObjetivo,
                velocidadCamara * Time.deltaTime
            );
    }

    // ANIMACION DE INTERACCION
    public void ActivarInteraccion()
    {
        if (animator != null)
            animator.SetTrigger("Interact");
    }
}
