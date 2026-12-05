using UnityEngine;

// Clase base de todos los elementos que reaccionan al estado del mundo.
// Se suscribe al WorldStateManager y suaviza el cambio con el tiempo,
// así la reacción es gradual y continua (no salta de golpe).
public abstract class ReactorEstado : MonoBehaviour
{
    [Header("Reacción")]
    public float velocidadCambio = 0.3f;   // cuánto se mueve el valor por segundo

    protected float estadoObjetivo;        // valor real del World Manager
    protected float estadoActual;          // valor suavizado que se muestra

    protected virtual void Start()
    {
        var wsm = WorldStateManager.Instance;
        if (wsm == null) return;

        wsm.OnWorldStateChanged += RecibirEstado;

        // Empieza ya en el valor actual, sin saltos al arrancar
        estadoObjetivo = estadoActual = wsm.worldState;
        Aplicar(estadoActual);
    }

    protected virtual void OnDestroy()
    {
        if (WorldStateManager.Instance != null)
            WorldStateManager.Instance.OnWorldStateChanged -= RecibirEstado;
    }

    void RecibirEstado(float valor)
    {
        estadoObjetivo = valor;
    }

    void Update()
    {
        if (Mathf.Approximately(estadoActual, estadoObjetivo)) return;

        estadoActual = Mathf.MoveTowards(estadoActual, estadoObjetivo,
                                         velocidadCambio * Time.deltaTime);
        Aplicar(estadoActual);
    }

    // Convierte -1..1 en 0..1 (0 = distopía, 1 = utopía)
    protected static float Normalizar(float valor)
    {
        return (valor + 1f) * 0.5f;
    }

    // Cada reactor define aquí qué cambia visualmente
    protected abstract void Aplicar(float valor);
}