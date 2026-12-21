using System.Collections;
using UnityEngine;

public enum TipoAnimacionInteractuable
{
    Ninguna,
    Boton,      // Se hunde y vuelve a salir
    Palanca,    // Baja girando desde el pivote y vuelve arriba
    Valvula360  // Gira 360 grados en su eje
}

[RequireComponent(typeof(AudioSource))]
public class AnimacionInteractuable : MonoBehaviour
{
    [Header("Tipo de animación")]
    public TipoAnimacionInteractuable tipo = TipoAnimacionInteractuable.Boton;
    [Tooltip("Objeto que se mueve o gira (si lo dejas vacío, usa este mismo objeto)")]
    public Transform parteMovil;

    [Header("Ajustes Botón")]
    public Vector3 ejePresionBoton = Vector3.down;
    public float distanciaHundimiento = 0.05f;
    public float duracionBoton = 0.25f;

    [Header("Ajustes Palanca")]
    public Vector3 ejeGiroPalanca = Vector3.right;
    public float anguloPalanca = 60f;
    public float duracionPalanca = 0.5f;

    [Header("Ajustes Válvula")]
    public Vector3 ejeGiroValvula = Vector3.forward;
    public float anguloValvula = 360f;
    public float duracionValvula = 0.8f;

    [Header("Audio")]
    public AudioClip sonidoInteraccion;
    [Range(0f, 1f)] public float volumen = 1f;

    private bool animando = false;
    private AudioSource audioSource;
    private Vector3 posInicial;
    private Quaternion rotInicial;

    private void Awake()
    {
        if (parteMovil == null) parteMovil = transform;

        posInicial = parteMovil.localPosition;
        rotInicial = parteMovil.localRotation;

        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 1f; // Sonido 3D para que venga del propio objeto
    }

    public void Reproducir()
    {
        if (sonidoInteraccion != null)
        {
            audioSource.PlayOneShot(sonidoInteraccion, volumen);
        }

        if (animando || tipo == TipoAnimacionInteractuable.Ninguna) return;

        switch (tipo)
        {
            case TipoAnimacionInteractuable.Boton:
                StartCoroutine(AnimarBoton());
                break;
            case TipoAnimacionInteractuable.Palanca:
                StartCoroutine(AnimarPalanca());
                break;
            case TipoAnimacionInteractuable.Valvula360:
                StartCoroutine(AnimarValvula());
                break;
        }
    }

    private IEnumerator AnimarBoton()
    {
        animando = true;
        Vector3 posDestino = posInicial + ejePresionBoton.normalized * distanciaHundimiento;
        float mitad = duracionBoton * 0.5f;

        // Hundir
        float t = 0f;
        while (t < mitad)
        {
            t += Time.deltaTime;
            parteMovil.localPosition = Vector3.Lerp(posInicial, posDestino, t / mitad);
            yield return null;
        }

        // Volver arriba
        t = 0f;
        while (t < mitad)
        {
            t += Time.deltaTime;
            parteMovil.localPosition = Vector3.Lerp(posDestino, posInicial, t / mitad);
            yield return null;
        }

        parteMovil.localPosition = posInicial;
        animando = false;
    }

    private IEnumerator AnimarPalanca()
    {
        animando = true;
        Quaternion rotDestino = rotInicial * Quaternion.AngleAxis(anguloPalanca, ejeGiroPalanca.normalized);
        float mitad = duracionPalanca * 0.5f;

        // Bajar
        float t = 0f;
        while (t < mitad)
        {
            t += Time.deltaTime;
            parteMovil.localRotation = Quaternion.Slerp(rotInicial, rotDestino, t / mitad);
            yield return null;
        }

        // Volver arriba
        t = 0f;
        while (t < mitad)
        {
            t += Time.deltaTime;
            parteMovil.localRotation = Quaternion.Slerp(rotDestino, rotInicial, t / mitad);
            yield return null;
        }

        parteMovil.localRotation = rotInicial;
        animando = false;
    }

    private IEnumerator AnimarValvula()
    {
        animando = true;
        float t = 0f;
        float anguloAnterior = 0f;

        while (t < duracionValvula)
        {
            t += Time.deltaTime;
            float progreso = Mathf.Clamp01(t / duracionValvula);
            // Curva suave (acelera y frena un poco al final)
            float suavizado = Mathf.SmoothStep(0f, 1f, progreso);
            float anguloActual = anguloValvula * suavizado;

            parteMovil.Rotate(ejeGiroValvula.normalized, anguloActual - anguloAnterior, Space.Self);
            anguloAnterior = anguloActual;
            yield return null;
        }

        parteMovil.localRotation = rotInicial;
        animando = false;
    }
}