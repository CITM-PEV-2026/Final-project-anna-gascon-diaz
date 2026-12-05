using UnityEngine;

public class BurbujasReactor : MonoBehaviour
{
    void Start()
    {
        // Se suscribe al evento para recibir los cambios del estado del mundo.
        WorldStateManager.Instance.OnWorldStateChanged += Reaccionar;
    }

    void OnDestroy()
    {
        // Se desuscribe del evento cuando se destruye el objeto.
        if (WorldStateManager.Instance != null)
            WorldStateManager.Instance.OnWorldStateChanged -= Reaccionar;
    }

    void Reaccionar(float estado)
    {
        // Mostramos en la consola el nuevo estado recibido.
        Debug.Log("Las burbujas han recibido el estado: " + estado.ToString("0.00"));
    }
}
