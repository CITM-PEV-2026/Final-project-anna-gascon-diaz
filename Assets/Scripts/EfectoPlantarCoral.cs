using System.Collections;
using UnityEngine;

public class EfectoPlantarCoral : MonoBehaviour
{
    [Header("Configuración de Corales")]
    public GameObject[] prefabsCorales;
    public Transform puntoPlantado;

    [Tooltip("Sube el coral para que su base apoye sobre la roca y no se hunda")]
    public float alturaExtra = 0.5f;

    [Header("Duración del coral (en segundos)")]
    [Tooltip("Tiempo que el coral permanece plantado antes de desaparecer")]
    public float duracionVida = 90f; // 1 minuto y medio

    [Header("Sonido")]
    public AudioSource audioSource;
    public AudioClip sonidoPlantar;
    [Range(0f, 1f)] public float volumen = 1f;

    private bool yaPlantado = false;
    private GameObject coralActual;
    private Interactuable interactuable;
    private Collider[] collidersZona;

    private void Awake()
    {
        interactuable = GetComponent<Interactuable>();
        collidersZona = GetComponents<Collider>();
    }

    public void Plantar()
    {
        if (yaPlantado || prefabsCorales == null || prefabsCorales.Length == 0) return;

        if (audioSource != null && sonidoPlantar != null)
        {
            audioSource.PlayOneShot(sonidoPlantar, volumen);
        }

        int indiceAleatorio = Random.Range(0, prefabsCorales.Length);
        GameObject coralElegido = prefabsCorales[indiceAleatorio];

        Transform origen = puntoPlantado != null ? puntoPlantado : transform;

        Vector3 posicionFinal = origen.position + Vector3.up * alturaExtra;
        Quaternion rotacionAleatoria = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

        coralActual = Instantiate(coralElegido, posicionFinal, rotacionAleatoria);
        yaPlantado = true;

        CambiarEstadoZona(false);
        StartCoroutine(CicloDeVidaCoral());
    }

    private IEnumerator CicloDeVidaCoral()
    {
        yield return new WaitForSeconds(duracionVida);

        if (coralActual != null)
        {
            Destroy(coralActual);
        }

        coralActual = null;
        yaPlantado = false;

        CambiarEstadoZona(true);
    }

    private void CambiarEstadoZona(bool activo)
    {
        if (interactuable != null)
        {
            interactuable.enabled = activo;
        }

        if (collidersZona != null)
        {
            foreach (Collider col in collidersZona)
            {
                if (col != null) col.enabled = activo;
            }
        }
    }
}