
using UnityEngine;

public class CoralReactor : ReactorEstado
{
    [Header("Corales")]
    public Renderer[] corales;

    [Header("Color")]
    public Color colorDistopia = new Color(0.25f, 0.28f, 0.27f);
    public Color colorUtopia = new Color(1f, 0.25f, 0.55f);

    [Header("Emision")]
    public Color colorBrillo = new Color(0.1f, 1f, 0.65f);
    public float emisionDistopia = 0f;
    public float emisionUtopia = 2f;

    [Header("Brillo al acercarse")]
    public float velocidadBrillo = 2f;
    public float distanciaBrillo = 3f;

    [Header("Tamaño del coral")]
    public float escalaDistopia = 0.5f;
    public float escalaUtopia = 3.5f;
    public float velocidadEscala = 1.5f;    

    Renderer[] renderers;
    MaterialPropertyBlock propiedades;

    Vector3[] escalasOriginales;

    static readonly int ColorId = Shader.PropertyToID("_BaseColor");
    static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

    float brilloActual;

    protected override void Start()
{
    base.Start();

    renderers = corales;
    propiedades = new MaterialPropertyBlock();

    if (renderers == null) return;

    escalasOriginales = new Vector3[renderers.Length];

    for (int i = 0; i < renderers.Length; i++)
    {
        if (renderers[i] != null)
        {
            escalasOriginales[i] = renderers[i].transform.localScale;
        }
    }

    Aplicar(estadoActual);
}

    protected override void Aplicar(float valor)
    {
        float t = Normalizar(valor);

        if (renderers == null) return;

        foreach (Renderer r in renderers)
        {
            if (r == null) continue;

            r.GetPropertyBlock(propiedades);

            Color color = Color.Lerp(colorDistopia, colorUtopia, t);
            float emision = Mathf.Lerp(emisionDistopia, emisionUtopia, t);

            propiedades.SetColor(ColorId, color);
            propiedades.SetColor(EmissionId, colorBrillo * emision * brilloActual);

            r.SetPropertyBlock(propiedades);
        }
    }
void Update()
{
    // Actualizamos el estado del mundo suavemente.
    if (!Mathf.Approximately(estadoActual, estadoObjetivo))
    {
        estadoActual = Mathf.MoveTowards(
            estadoActual,
            estadoObjetivo,
            velocidadCambio * Time.deltaTime
        );

        Aplicar(estadoActual);
    }

    if (renderers == null || escalasOriginales == null) return;

    float t = Normalizar(estadoActual);

    // CAMBIO DE TAMAÑO
    float escala;

    if (t <= 0.5f)
    {
        escala = Mathf.Lerp(escalaDistopia, 1f, t * 2f);
    }
    else
    {
        escala = Mathf.Lerp(1f, escalaUtopia, (t - 0.5f) * 2f);
    }

    for (int i = 0; i < renderers.Length; i++)
    {
        if (renderers[i] == null) continue;

        Vector3 escalaObjetivo = escalasOriginales[i] * escala;

        renderers[i].transform.localScale = Vector3.Lerp(
            renderers[i].transform.localScale,
            escalaObjetivo,
            velocidadEscala * Time.deltaTime
        );
    }

    // BRILLO AL ACERCARSE
    GameObject jugador = GameObject.FindGameObjectWithTag("Player");

    float brilloObjetivo = 0f;

    if (jugador != null && t > 0.5f)
    {
        foreach (Renderer r in renderers)
        {
            if (r == null) continue;

            float distancia = Vector3.Distance(
                jugador.transform.position,
                r.bounds.center
            );

            if (distancia < distanciaBrillo)
            {
                brilloObjetivo = 1f;
                break;
            }
        }
    }

    brilloActual = Mathf.MoveTowards(
        brilloActual,
        brilloObjetivo,
        velocidadBrillo * Time.deltaTime
    );

    Aplicar(estadoActual);
}
    
}
