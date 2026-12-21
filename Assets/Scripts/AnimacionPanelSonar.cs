using System.Collections;
using UnityEngine;

public class AnimacionPanelSonar : MonoBehaviour
{
    [Header("Piezas del panel")]
    [Tooltip("Las 4 luces/botones de colores que brillarán")]
    public Renderer[] lucesColores;
    [Tooltip("Los 4 botones grises que se hundirán y brillarán")]
    public Transform[] botonesGrises;

    [Header("Ajustes de luz y movimiento")]
    public float duracionEfecto = 3f;
    public float intervaloParpadeo = 0.15f;
    public float intensidadEmision = 3f;
    public float distanciaHundimiento = 0.03f;
    public float duracionHundimiento = 0.25f;

    [Header("Brillo de los botones grises")]
    public Color colorBrilloBotones = new Color(0.2f, 0.9f, 1f); // Cian estilo sonar
    public float intensidadBrilloBotones = 2.5f;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip sonidoSonar;
    [Range(0f, 1f)] public float volumen = 1f;

    private Vector3[] posInicialesBotones;
    private Material[] materialesLuces;
    private Color[] coloresBase;
    private Material[] materialesBotones;
    private bool animando = false;

    private void Awake()
    {
        // Guardamos posiciones y preparamos materiales de los botones grises
        if (botonesGrises != null)
        {
            posInicialesBotones = new Vector3[botonesGrises.Length];
            materialesBotones = new Material[botonesGrises.Length];

            for (int i = 0; i < botonesGrises.Length; i++)
            {
                if (botonesGrises[i] == null) continue;

                posInicialesBotones[i] = botonesGrises[i].localPosition;

                Renderer r = botonesGrises[i].GetComponent<Renderer>();
                if (r != null)
                {
                    materialesBotones[i] = r.material;
                    materialesBotones[i].EnableKeyword("_EMISSION");
                    materialesBotones[i].SetColor("_EmissionColor", Color.black);
                }
            }
        }

        // Preparamos los materiales de las luces de colores
        if (lucesColores != null)
        {
            materialesLuces = new Material[lucesColores.Length];
            coloresBase = new Color[lucesColores.Length];

            for (int i = 0; i < lucesColores.Length; i++)
            {
                if (lucesColores[i] != null)
                {
                    materialesLuces[i] = lucesColores[i].material;
                    coloresBase[i] = materialesLuces[i].color;
                    materialesLuces[i].EnableKeyword("_EMISSION");
                    materialesLuces[i].SetColor("_EmissionColor", Color.black);
                }
            }
        }
    }

    public void ActivarSonar()
    {
        if (audioSource != null && sonidoSonar != null)
        {
            audioSource.PlayOneShot(sonidoSonar, volumen);
        }

        if (animando) return;
        StartCoroutine(SecuenciaSonar());
    }

    private IEnumerator SecuenciaSonar()
    {
        animando = true;

        // 1. Hundir los 4 botones grises en ola y encender su brillo
        StartCoroutine(HundirBotonesEnOla());

        // 2. Parpadear aleatoriamente las 4 luces de colores
        float tiempoTranscurrido = 0f;
        while (tiempoTranscurrido < duracionEfecto)
        {
            for (int i = 0; i < materialesLuces.Length; i++)
            {
                if (materialesLuces[i] == null) continue;
                bool encendida = Random.value > 0.45f;
                Color colorEmision = encendida ? coloresBase[i] * intensidadEmision : Color.black;
                materialesLuces[i].SetColor("_EmissionColor", colorEmision);
            }

            yield return new WaitForSeconds(intervaloParpadeo);
            tiempoTranscurrido += intervaloParpadeo;
        }

        // 3. Apagar las luces de colores al terminar
        for (int i = 0; i < materialesLuces.Length; i++)
        {
            if (materialesLuces[i] != null)
                materialesLuces[i].SetColor("_EmissionColor", Color.black);
        }

        // 4. Apagar el brillo de los botones grises
        for (int i = 0; i < materialesBotones.Length; i++)
        {
            if (materialesBotones[i] != null)
                materialesBotones[i].SetColor("_EmissionColor", Color.black);
        }

        animando = false;
    }

    private IEnumerator HundirBotonesEnOla()
    {
        for (int i = 0; i < botonesGrises.Length; i++)
        {
            if (botonesGrises[i] == null) continue;
            StartCoroutine(AnimarUnBoton(i));
            yield return new WaitForSeconds(0.08f); // Pequeño retraso para hacer efecto ola
        }
    }

    private IEnumerator AnimarUnBoton(int i)
    {
        float mitad = duracionHundimiento * 0.5f;
        float t = 0f;
        Vector3 destino = posInicialesBotones[i] + Vector3.down * distanciaHundimiento;

        // Enciende el brillo cian al pulsarse
        if (materialesBotones[i] != null)
        {
            materialesBotones[i].SetColor("_EmissionColor", colorBrilloBotones * intensidadBrilloBotones);
        }

        // Bajar
        while (t < mitad)
        {
            t += Time.deltaTime;
            botonesGrises[i].localPosition = Vector3.Lerp(posInicialesBotones[i], destino, t / mitad);
            yield return null;
        }

        // Subir
        t = 0f;
        while (t < mitad)
        {
            t += Time.deltaTime;
            botonesGrises[i].localPosition = Vector3.Lerp(destino, posInicialesBotones[i], t / mitad);
            yield return null;
        }

        botonesGrises[i].localPosition = posInicialesBotones[i];
    }
}
