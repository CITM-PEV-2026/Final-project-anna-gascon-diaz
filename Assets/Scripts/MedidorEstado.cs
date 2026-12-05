using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MedidorEstado : MonoBehaviour
{
    [Header("Interfaz")]
    public Slider medidor;       // Barra del estado del mundo.
    public TMP_Text textoEstado; // Texto que muestra el valor actual.

    void Start()
    {
        // Establecemos los límites del medidor entre -1 y 1.
        medidor.minValue = -1f;
        medidor.maxValue = 1f;

        // Se suscribe al evento para recibir los cambios del estado del mundo.
        WorldStateManager.Instance.OnWorldStateChanged += ActualizarMedidor;

        // Mostramos el estado inicial del mundo.
        ActualizarMedidor(WorldStateManager.Instance.worldState);
    }

    void OnDestroy()
    {
        // Se desuscribe del evento cuando se destruye el objeto.
        if (WorldStateManager.Instance != null)
            WorldStateManager.Instance.OnWorldStateChanged -= ActualizarMedidor;
    }

    void ActualizarMedidor(float estado)
    {
        // Desplazamos el indicador según el estado recibido.
        medidor.value = estado;

        // Mostramos el valor actual con dos decimales.
        textoEstado.text = "Estado del acuario: " + estado.ToString("0.00");
    }
}