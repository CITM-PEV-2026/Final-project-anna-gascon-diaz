using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class Interactuable : MonoBehaviour
{
    [Header("Input")]
    public InputActionReference interactAction;   // Player/Interact

    [Header("Acción")]
    public string nombreAccion = "Activar bio-filtros";
    public float valor = 0.2f;          // positivo = utopía, negativo = distopía
    public float tiempoEspera = 5f;     // segundos antes de poder repetirla

    [Header("Requisitos (opcional)")]
    public bool requiereBolsaEnMano = false;

    [Header("Efecto local (se conecta desde el inspector)")]
    public UnityEvent alInteractuar;

    [Header("Alarma Roja (opcional)")]
    public bool completaAccionAlarma = false;
    public TipoAccionAlarma tipoAccionAlarma;

    // Guarda cuál es el ÚNICO interactuable activo en este momento
    static Interactuable interactuableActivo = null;
    // Permite que el aviso contextual consulte qué objeto está activo.
    public static Interactuable Activo => interactuableActivo;

    bool jugadoraCerca = false;
    float ultimoUso = -999f;

    void OnEnable()
    {
        if (interactAction != null) interactAction.action.Enable();
    }

    void OnDisable()
    {
        // No desactivamos la acción de la tecla E porque la comparten todos los interactuables:
        // si la desactiváramos aquí, la E dejaría de funcionar en todos los demás
        jugadoraCerca = false;
        if (interactuableActivo == this) interactuableActivo = null;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        jugadoraCerca = true;
        interactuableActivo = this;
        Debug.Log("E — " + nombreAccion);
    }

    void OnTriggerStay(Collider other)
    {
        // Si la jugadora sigue dentro de esta zona y no hay ningún interactuable activo
        // (por ejemplo, porque acaba de salir de otra zona que se solapaba), este pasa a ser el activo
        if (other.CompareTag("Player") && interactuableActivo == null)
        {
            jugadoraCerca = true;
            interactuableActivo = this;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        jugadoraCerca = false;
        if (interactuableActivo == this) interactuableActivo = null;
    }

    void Update()
    {
        // Solo se ejecuta si ESTE es el interactuable activo y la jugadora sigue cerca
        if (interactuableActivo != this || !jugadoraCerca || interactAction == null) return;

        // Por seguridad, si algo ha desactivado la acción de la tecla E, la volvemos a activar
        if (!interactAction.action.enabled) interactAction.action.Enable();
        if (!interactAction.action.WasPressedThisFrame()) return;

        if (Time.time - ultimoUso < tiempoEspera)
        {
            Debug.Log(nombreAccion + ": todavía no se puede repetir");
            return;
        }

        // Comprobación: si exige bolsa y no la lleva, se corta todo aquí
        if (requiereBolsaEnMano)
        {
            InventarioBasura inv = FindFirstObjectByType<InventarioBasura>();
            if (inv == null || !inv.LlevaBolsa)
            {
                Debug.Log(nombreAccion + ": necesitas una bolsa de basura en la mano.");
                return;
            }
        }

        ultimoUso = Time.time;

        AnimacionInteractuable anim = GetComponent<AnimacionInteractuable>();
        if (anim != null) anim.Reproducir();

        alInteractuar.Invoke();                              // efecto local
        WorldStateManager.Instance.AddModifier(valor);       // efecto global

        if (completaAccionAlarma && AlarmaRojaManager.Instance != null)
        {
            AlarmaRojaManager.Instance.NotificarAccionCompletada(tipoAccionAlarma);
        }

        Debug.Log($"[INTERACCIÓN] {gameObject.name} ({nombreAccion}) -> Valor: {valor:+0.00;-0.00}");
    }
}