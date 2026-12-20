using UnityEngine;

public class Music : MonoBehaviour
{
    [Header("Musica")]
    public AudioSource musicaDistopia;
    public AudioSource musicaTransicion;
    public AudioSource musicaUtopia;

    [Header("Transicion")]
    public float velocidadCambio = 0.3f;

    [Header("Volumen")]
    [Range(0f, 1f)] public float volumenGeneral = 0.35f;

    float mezclaActual = 0f;
    float mezclaObjetivo = 0f;

    void Start()
    {
        // Configuramos las tres pistas.
        musicaDistopia.loop = true;
        musicaTransicion.loop = true;
        musicaUtopia.loop = true;

        // Empezamos con volumen cero.
        musicaDistopia.volume = 0f;
        musicaTransicion.volume = 0f;
        musicaUtopia.volume = 0f;

        // Reproducimos las tres pistas simultaneamente.
        musicaDistopia.Play();
        musicaTransicion.Play();
        musicaUtopia.Play();

        // Obtenemos el estado actual del mundo.
        var wsm = WorldStateManager.Instance;

        if (wsm != null)
        {
            mezclaActual = mezclaObjetivo =
                wsm.worldState;

            AplicarVolumen();

            wsm.OnWorldStateChanged += CambiarEstado;
        }
    }

    void CambiarEstado(float valor)
    {
        mezclaObjetivo = valor;
    }

    void Update()
    {
        mezclaActual = Mathf.MoveTowards(
            mezclaActual,
            mezclaObjetivo,
            velocidadCambio * Time.deltaTime
        );

        AplicarVolumen();
    }

    void AplicarVolumen()
    {
        // Convertimos el estado de -1..1 a 0..1.
        float t = Mathf.Clamp01((mezclaActual + 1f) / 2f);

        float volumenDistopia = 0f;
        float volumenTransicion = 0f;
        float volumenUtopia = 0f;

        if (t <= 0.5f)
        {
            volumenDistopia = 1f - (t * 2f);
            volumenTransicion = t * 2f;
        }
        else
        {
            volumenTransicion = 1f - ((t - 0.5f) * 2f);
            volumenUtopia = (t - 0.5f) * 2f;
        }

        musicaDistopia.volume = volumenDistopia * volumenGeneral;
        musicaTransicion.volume = volumenTransicion * volumenGeneral;
        musicaUtopia.volume = volumenUtopia * volumenGeneral;
    }

    void OnDestroy()
    {
        if (WorldStateManager.Instance != null)
        {
            WorldStateManager.Instance.OnWorldStateChanged
                -= CambiarEstado;
        }
    }
}