using UnityEngine;
using UnityEngine.Events;

public class ContenedorBasura : MonoBehaviour
{
    [Header("Sonido")]
    public AudioSource audioSource;
    public AudioClip sonidoArrojar;

    [Header("Qué pasa SOLO si llevaba bolsa")]
    public UnityEvent alTirarBolsaConExito;

    public void TirarBolsa()
    {
        InventarioBasura inv = FindFirstObjectByType<InventarioBasura>();
        if (inv == null || !inv.LlevaBolsa)
        {
            Debug.Log("No llevas bolsa: no pasa nada y no sube el estado del mundo.");
            return;
        }

        // 1. Soltar y destruir la bolsa de la mano
        GameObject bolsaEnMano = inv.SoltarBolsa();
        if (bolsaEnMano != null)
        {
            Destroy(bolsaEnMano);
        }

        // 2. Reproducir el sonido
        if (audioSource != null && sonidoArrojar != null)
        {
            audioSource.PlayOneShot(sonidoArrojar);
        }

        // 3. SOLO aquí (cuando SÍ había bolsa) se ejecuta el cambio de estado del mundo
        alTirarBolsaConExito?.Invoke();
    }
}