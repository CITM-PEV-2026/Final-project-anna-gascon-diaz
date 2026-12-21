using System.Collections;
using UnityEngine;

public class PapeleraInteractuable : MonoBehaviour
{
    public GameObject prefabBolsaBasura;

    [Header("Tiempo de recarga (mismo que en Interactuable)")]
    public float tiempoEspera = 45f;

    [Header("Sonido")]
    public AudioSource audioSource;
    public AudioClip sonidoRecoger;

    [Header("Efecto de suciedad (esporas/humo verde)")]
    public ParticleSystem particulasSuciedad;
    public float duracionDisolucion = 2f; // Segundos que tarda en disolverse suavemente

    private Coroutine rutinaRecarga;
    private float emisionOriginal = 10f;

    void Start()
    {
        if (particulasSuciedad != null)
        {
            emisionOriginal = particulasSuciedad.emission.rateOverTime.constant;
            // Si empieza lista para recoger, activa las partículas
            var emission = particulasSuciedad.emission;
            emission.rateOverTime = emisionOriginal;
            if (!particulasSuciedad.isPlaying) particulasSuciedad.Play();
        }
    }

    public void CogerBasura()
    {
        InventarioBasura inv = FindFirstObjectByType<InventarioBasura>();
        if (inv == null || inv.LlevaBolsa) return;

        inv.RecogerBolsa(prefabBolsaBasura);

        // Reproducir sonido de recoger
        if (audioSource != null && sonidoRecoger != null)
        {
            audioSource.PlayOneShot(sonidoRecoger);
        }

        // Disolver suavemente el humo/esporas verdes y programar que vuelvan en 45s
        if (particulasSuciedad != null)
        {
            if (rutinaRecarga != null) StopCoroutine(rutinaRecarga);
            rutinaRecarga = StartCoroutine(DisolverYRecargar());
        }
    }

    private IEnumerator DisolverYRecargar()
    {
        var emission = particulasSuciedad.emission;
        float rateInicial = emission.rateOverTime.constant;
        float t = 0f;

        // Disolución suave bajando la emisión a 0
        while (t < duracionDisolucion)
        {
            t += Time.deltaTime;
            emission.rateOverTime = Mathf.Lerp(rateInicial, 0f, t / duracionDisolucion);
            yield return null;
        }

        emission.rateOverTime = 0f;

        // Esperar el resto de los 45 segundos
        float esperaRestante = Mathf.Max(0f, tiempoEspera - duracionDisolucion);
        yield return new WaitForSeconds(esperaRestante);

        // Reactivar suavemente el humo verde cuando la papelera vuelve a estar llena
        t = 0f;
        if (!particulasSuciedad.isPlaying) particulasSuciedad.Play();
        while (t < duracionDisolucion)
        {
            t += Time.deltaTime;
            emission.rateOverTime = Mathf.Lerp(0f, emisionOriginal, t / duracionDisolucion);
            yield return null;
        }
        emission.rateOverTime = emisionOriginal;
    }
}