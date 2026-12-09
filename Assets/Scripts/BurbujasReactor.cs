using UnityEngine;

public class BurbujasReactor : ReactorEstado
{
    [Header("Referencia")]
    [SerializeField] private ParticleSystem sistemaParticulas;

    [Header("Cantidad de burbujas (rateOverTime)")]
    [SerializeField] private float emisionDistopia = 2f;
    [SerializeField] private float emisionUtopia = 60f;

    [Header("Velocidad de subida (startSpeed)")]
    [SerializeField] private float velocidadDistopia = 0.3f;
    [SerializeField] private float velocidadUtopia = 2.5f;

    [Header("Tamaño en Distopía (uniformes y visibles)")]
    [SerializeField] private float tamMinDistopia = 0.18f;
    [SerializeField] private float tamMaxDistopia = 0.24f;

    [Header("Tamaño en Utopía (muy variadas y grandes)")]
    [SerializeField] private float tamMinUtopia = 0.15f;
    [SerializeField] private float tamMaxUtopia = 0.65f;

    [Header("Color de las burbujas (calibrado para Additive)")]
    [SerializeField] private Color colorDistopia = new Color32(60, 75, 60, 110);    // Gris verdoso tenue
    [SerializeField] private Color colorUtopia = new Color32(110, 210, 255, 200);   // Azul celeste luminoso

    protected override void Aplicar(float estado)
    {
        if (sistemaParticulas == null)
            sistemaParticulas = GetComponentInChildren<ParticleSystem>();

        if (sistemaParticulas == null) return;

        var emision = sistemaParticulas.emission;
        var main = sistemaParticulas.main;

        // Convierte [-1, 1] a [0, 1] (0 = distopía, 1 = utopía)
        float t = Mathf.InverseLerp(-1f, 1f, estado);

        // 1. Cantidad y velocidad
        emision.rateOverTime = Mathf.Lerp(emisionDistopia, emisionUtopia, t);
        main.startSpeed = Mathf.Lerp(velocidadDistopia, velocidadUtopia, t);

        // 2. Variación de tamaño (en distopía casi iguales; en utopía muy distintas)
        float minSize = Mathf.Lerp(tamMinDistopia, tamMinUtopia, t);
        float maxSize = Mathf.Lerp(tamMaxDistopia, tamMaxUtopia, t);
        main.startSize = new ParticleSystem.MinMaxCurve(minSize, maxSize);

        // 3. Color (oscuro/apagado en distopía, azulado limpio en utopía)
        main.startColor = Color.Lerp(colorDistopia, colorUtopia, t);
    }
}
