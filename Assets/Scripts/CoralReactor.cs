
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

    Renderer[] renderers;
    MaterialPropertyBlock propiedades;

    static readonly int ColorId = Shader.PropertyToID("_BaseColor");
    static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

    float brilloActual;

    protected override void Start()
    {
        base.Start();

        renderers = corales;
        propiedades = new MaterialPropertyBlock();

        if (renderers == null) return;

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
protected virtual void Update()
{

    if (renderers == null) return;

    GameObject jugador = GameObject.FindGameObjectWithTag("Player");

    float brilloObjetivo = 0f;

    if (jugador != null && Normalizar(estadoActual) > 0.5f)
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
