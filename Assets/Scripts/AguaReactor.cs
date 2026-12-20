using UnityEngine;

public class AguaReactor : ReactorEstado
{
    public Material materialAgua;   // MAT_Agua (con el shader SG_Agua)

    [Header("Color")]
    public Color colorDistopia = new Color(0.25f, 0.3f, 0.12f);
    public Color colorUtopia = new Color(0.1f, 0.85f, 1f);

    [Header("Turbidez (0 limpia, 1 turbia)")]
    public float turbidezDistopia = 0.95f;
    public float turbidezUtopia = 0.1f;

    [Header("Fuerza de las ondas")]
    public float ondasDistopia = 0.15f;
    public float ondasUtopia = 1f;

    [Header("Emisión")]
    public float emisionDistopia = 0.05f;
    public float emisionUtopia = 1f;

    static readonly int ColorId = Shader.PropertyToID("_ColorAgua");
    static readonly int TurbidezId = Shader.PropertyToID("_Turbidez");
    static readonly int NormalId = Shader.PropertyToID("_FuerzaNormal");
    static readonly int EmisionId = Shader.PropertyToID("_Emission");

    Color colorOriginal;
    float turbidezOriginal, normalOriginal, emisionOriginal;

    void Awake()
    {
        if (materialAgua == null) return;
        colorOriginal = materialAgua.GetColor(ColorId);
        turbidezOriginal = materialAgua.GetFloat(TurbidezId);
        normalOriginal = materialAgua.GetFloat(NormalId);
        emisionOriginal = materialAgua.GetFloat(EmisionId);
    }

    // Deja el material como estaba al parar el juego (para no ensuciar Git)
    void OnDisable()
    {
        if (materialAgua == null) return;
        materialAgua.SetColor(ColorId, colorOriginal);
        materialAgua.SetFloat(TurbidezId, turbidezOriginal);
        materialAgua.SetFloat(NormalId, normalOriginal);
        materialAgua.SetFloat(EmisionId, emisionOriginal);
    }

    protected override void Aplicar(float valor)
    {
        if (materialAgua == null) return;
        float t = Normalizar(valor);   // 0 distopía, 1 utopía

        materialAgua.SetColor(ColorId, Color.Lerp(colorDistopia, colorUtopia, t));
        materialAgua.SetFloat(TurbidezId, Mathf.Lerp(turbidezDistopia, turbidezUtopia, t));
        materialAgua.SetFloat(NormalId, Mathf.Lerp(ondasDistopia, ondasUtopia, t));
        materialAgua.SetFloat(EmisionId, Mathf.Lerp(emisionDistopia, emisionUtopia, t));
    }
}