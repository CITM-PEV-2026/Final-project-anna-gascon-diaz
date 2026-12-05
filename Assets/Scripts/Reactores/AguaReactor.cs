using UnityEngine;

public class AguaReactor : MonoBehaviour
{
    void Start()
    {
        // Se suscribe al evento del World Manager para recibir
        // los cambios del estado del mundo.
        WorldStateManager.Instance.OnWorldStateChanged += Reaccionar;
    }

    void OnDestroy()
    {
        // Se desuscribe del evento cuando desaparece el objeto
        // para evitar errores.
        if (WorldStateManager.Instance != null)
            WorldStateManager.Instance.OnWorldStateChanged -= Reaccionar;
    }

    void Reaccionar(float estado)
    {
        // Mostramos en la consola el nuevo estado recibido.
        Debug.Log("El agua ha recibido el estado: " + estado.ToString("0.00"));

        // Entrega 3: aquí cambiará el color y la transparencia del agua.
    }
}