using System.Collections.Generic;
using UnityEngine;

// El agua pasa de turbia y verdosa (distopía) a limpia y azulada (utopía).
public class AguaReactor : ReactorEstado
{
    [Header("Colores")]
    public Color colorTurbio = new Color(0.20f, 0.18f, 0.05f, 0.95f);   // marrón verdoso, casi opaco
    public Color colorLimpio = new Color(0.10f, 0.80f, 1.00f, 0.35f);   // azul brillante, transparente

    [Header("Brillo propio (se ve aunque haya poca luz)")]
    public Color emisionTurbia = Color.black;
    public Color emisionLimpia = new Color(0.00f, 0.25f, 0.35f);

    readonly List<Material> materiales = new List<Material>();

    protected override void Start()
    {
        foreach (var r in FindObjectsByType<Renderer>(FindObjectsSortMode.None))
        {
            if (r.sharedMaterial != null && r.sharedMaterial.name == "MAT_Agua")
            {
                Material m = r.material;       // copia propia: no modifica el asset
                m.EnableKeyword("_EMISSION");
                materiales.Add(m);
            }
        }

        base.Start();
    }

    protected override void Aplicar(float valor)
    {
        float t = Normalizar(valor);
        Color color = Color.Lerp(colorTurbio, colorLimpio, t);
        Color emision = Color.Lerp(emisionTurbia, emisionLimpia, t);

        foreach (var m in materiales)
        {
            m.SetColor("_BaseColor", color);
            m.SetColor("_EmissionColor", emision);
        }
    }
}