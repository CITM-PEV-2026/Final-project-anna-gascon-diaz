using System.Collections.Generic;
using UnityEngine;

public class CoralReactor : ReactorEstado
{
    [Header("Corales")]
    public Renderer[] corales;                 // corales sueltos (uno a uno)
    [Tooltip("Padres que contienen muchos corales: cada hijo directo cuenta como un coral")]
    public Transform[] contenedores;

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

    // Datos de cada coral (uno por coral, para que el brillo sea individual)
    class Coral
    {
        public Renderer[] renderers;
        public float brillo;
    }

    readonly List<Coral> lista = new List<Coral>();
    MaterialPropertyBlock propiedades;
    Transform jugador;

    static readonly int ColorId = Shader.PropertyToID("_BaseColor");
    static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

    protected override void Start()
    {
        propiedades = new MaterialPropertyBlock();
        ReunirCorales();   // antes de base.Start, que ya llama a Aplicar
        base.Start();
    }

    // Construye la lista de corales a partir de los sueltos y de los contenedores
    void ReunirCorales()
    {
        lista.Clear();

        if (corales != null)
        {
            foreach (Renderer r in corales)
                if (r != null) Anadir(new Renderer[] { r });
        }

        if (contenedores != null)
        {
            foreach (Transform padre in contenedores)
            {
                if (padre == null) continue;

                foreach (Transform hijo in padre)
                {
                    Renderer[] rs = hijo.GetComponentsInChildren<Renderer>();
                    if (rs.Length > 0) Anadir(rs);
                }
            }
        }
    }

    void Anadir(Renderer[] rs)
    {
        Coral c = new Coral();
        c.renderers = rs;
        lista.Add(c);
    }

    protected override void Aplicar(float valor)
    {
        float t = Normalizar(valor);

        Color color = Color.Lerp(colorDistopia, colorUtopia, t);
        float emision = Mathf.Lerp(emisionDistopia, emisionUtopia, t);

        foreach (Coral c in lista)
        {
            foreach (Renderer r in c.renderers)
            {
                if (r == null) continue;

                r.GetPropertyBlock(propiedades);
                propiedades.SetColor(ColorId, color);
                propiedades.SetColor(EmissionId, colorBrillo * emision * c.brillo);
                r.SetPropertyBlock(propiedades);
            }
        }
    }

    void Update()
    {
        // Suaviza el estado del mundo (la clase base lo hace en un Update privado)
        if (!Mathf.Approximately(estadoActual, estadoObjetivo))
        {
            estadoActual = Mathf.MoveTowards(
                estadoActual, estadoObjetivo, velocidadCambio * Time.deltaTime);
        }

        float t = Normalizar(estadoActual);

        // Busca a la jugadora una sola vez
        if (jugador == null)
        {
            GameObject j = GameObject.FindGameObjectWithTag("Player");
            if (j != null) jugador = j.transform;
        }

        foreach (Coral c in lista)
        {
            // Cada coral brilla solo si la jugadora esta cerca de ESE coral
            float objetivo = 0f;
            if (jugador != null && t > 0.5f && DistanciaA(c) < distanciaBrillo)
                objetivo = 1f;

            c.brillo = Mathf.MoveTowards(c.brillo, objetivo, velocidadBrillo * Time.deltaTime);
        }

        Aplicar(estadoActual);
    }

    // Distancia de la jugadora a la superficie del coral
    float DistanciaA(Coral c)
    {
        bool primero = true;
        Bounds b = new Bounds();

        foreach (Renderer r in c.renderers)
        {
            if (r == null) continue;

            if (primero) { b = r.bounds; primero = false; }
            else b.Encapsulate(r.bounds);
        }

        if (primero) return float.MaxValue;
        return Vector3.Distance(jugador.position, b.ClosestPoint(jugador.position));
    }
}