using UnityEngine;

public class SuscriptorEstado : MonoBehaviour
{
    public string nombreElemento = "Agua";   // qué elemento del acuario representa

    void Start()
    {
        // Se apunta al evento del World Manager
        WorldStateManager.Instance.OnWorldStateChanged += Reaccionar;
    }

    void OnDestroy()
    {
        // Se desapunta al desaparecer, para evitar errores
        if (WorldStateManager.Instance != null)
            WorldStateManager.Instance.OnWorldStateChanged -= Reaccionar;
    }

    void Reaccionar(float estado)
    {
        Debug.Log(nombreElemento + " ha recibido el estado: " + estado.ToString("0.00"));
        // Entrega 3: aquí irá la reacción visual de cada elemento
    }
}