using UnityEngine;

public class PasarelaReactor : ReactorEstado
{
    [Header("Elementos de las pasarelas")]
    public Transform grupoLuces;

    [Header("Colores")]
    public Color colorDistopia = Color.red;
    public Color colorUtopia = Color.cyan;

    [Header("Emision")]
    public float intensidadEmision = 4f;

    private Renderer[] franjas;
    private Light[] luces;

    private Color[] emisionesOriginales;
    private Color[] coloresOriginales;

    private MaterialPropertyBlock propiedades;

    protected override void Start()
    {
        if (grupoLuces == null)
        {
            Debug.LogWarning("Falta asignar el grupo de luces.");
            return;
        }

        // Buscamos las franjas y las luces.
        franjas = grupoLuces.GetComponentsInChildren<Renderer>();
        luces = grupoLuces.GetComponentsInChildren<Light>();

        emisionesOriginales = new Color[franjas.Length];
        coloresOriginales = new Color[luces.Length];

        propiedades = new MaterialPropertyBlock();

        // Guardamos la emision original de las franjas.
        for (int i = 0; i < franjas.Length; i++)
        {
            emisionesOriginales[i] =
                franjas[i].sharedMaterial.GetColor("_EmissionColor");
        }

        // Guardamos el color original de las luces.
        for (int i = 0; i < luces.Length; i++)
        {
            coloresOriginales[i] = luces[i].color;
        }

        base.Start();
    }

    protected override void Aplicar(float valor)
    {
        Color destino = valor < 0
            ? colorDistopia
            : colorUtopia;

        // Cambiamos la emision de las franjas LED.
        for (int i = 0; i < franjas.Length; i++)
        {
            float progreso = CalcularProgreso(
                valor, i, franjas.Length);

            Color emision = Color.Lerp(
                emisionesOriginales[i],
                destino * intensidadEmision,
                progreso
            );

            franjas[i].GetPropertyBlock(propiedades);
            propiedades.SetColor("_EmissionColor", emision);
            franjas[i].SetPropertyBlock(propiedades);
        }

        // Cambiamos el color de las luces reales.
        for (int i = 0; i < luces.Length; i++)
        {
            float progreso = CalcularProgreso(
                valor, i, luces.Length);

            luces[i].color = Color.Lerp(
                coloresOriginales[i],
                destino,
                progreso
            );
        }
    }

    private float CalcularProgreso(float valor, int indice, int total)
    {
        return Mathf.Clamp01(Mathf.Abs(valor));
    }
}