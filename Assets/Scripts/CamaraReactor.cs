using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class CamaraReactor : ReactorEstado
{
    public Volume volumen;

    [Header("Saturación")]
    public float saturacionDistopia = -60f;
    public float saturacionUtopia = 25f;

    [Header("Viñeta")]
    public float vinetaDistopia = 0.45f;
    public float vinetaUtopia = 0.15f;

    [Header("Bloom (brillos)")]
    public float bloomDistopia = 0.2f;
    public float bloomUtopia = 0.5f;
    public float umbralDistopia = 1.2f;
    public float umbralUtopia = 1.0f;

    [Header("Tinte de color")]
    public Color tinteDistopia = new Color(0.8f, 0.85f, 0.75f);
    public Color tinteUtopia = new Color(0.85f, 1f, 1f);

    ColorAdjustments color;
    Vignette vineta;
    Bloom bloom;

    protected override void Aplicar(float valor)
    {
        if (volumen == null) return;
        if (color == null)
        {
            volumen.profile.TryGet(out color);
            volumen.profile.TryGet(out vineta);
            volumen.profile.TryGet(out bloom);
        }

        float t = Normalizar(valor);

        if (color != null)
        {
            color.saturation.value = Mathf.Lerp(saturacionDistopia, saturacionUtopia, t);
            color.colorFilter.value = Color.Lerp(tinteDistopia, tinteUtopia, t);
        }
        if (vineta != null)
            vineta.intensity.value = Mathf.Lerp(vinetaDistopia, vinetaUtopia, t);
        if (bloom != null)
        {
            bloom.intensity.value = Mathf.Lerp(bloomDistopia, bloomUtopia, t);
            bloom.threshold.value = Mathf.Lerp(umbralDistopia, umbralUtopia, t);
        }
    }
}