using UnityEngine;

public class AlgasReactor : MonoBehaviour
{
    [Header("Colores (Distopía -> Utopía)")]
    public Color colorDistopia = new Color(0.22f, 0.23f, 0.18f);
    public Color colorUtopia = new Color(0.05f, 0.95f, 0.30f);

    [Header("Brillo / Emisión en Utopía")]
    public bool usarEmisionEnUtopia = true;
    public Color colorEmisionUtopia = new Color(0.0f, 0.35f, 0.10f);

    [Header("Curvatura en Distopía (-1 a 0)")]
    [Tooltip("Ángulo máximo (grados) que se dobla cada HingeJoint en -1")]
    public float anguloCaidaDistopia = 35f;

    [Header("Onda en 'S' en Utopía (0 a 1)")]
    public float amplitudMinUtopia = 4f;
    public float amplitudMaxUtopia = 18f;
    public float velocidadMinUtopia = 0.8f;
    public float velocidadMaxUtopia = 3.5f;
    public float desfaseSegmentos = 0.9f;

    [Header("Fuerza del muelle (HingeJoint Spring)")]
    public float fuerzaMuelle = 80f;
    public float amortiguacionMuelle = 8f;

    [Header("Estado actual (-1 Distopía a 1 Utopía)")]
    [Range(-1f, 1f)]
    public float estadoActual = 0f;

    private HingeJoint[] joints;
    private Renderer[] renderersAlgas;
    private MaterialPropertyBlock propBlock;
    private float faseTiempo;
    private float desfaseAleatorio;

    private void Awake()
    {
        propBlock = new MaterialPropertyBlock();
        desfaseAleatorio = Random.Range(0f, Mathf.PI * 2f);

        // Coge automáticamente todos los HingeJoint de Pivote_1, Pivote_2, Pivote_3
        joints = GetComponentsInChildren<HingeJoint>();
        renderersAlgas = GetComponentsInChildren<Renderer>();

        foreach (var joint in joints)
        {
            joint.useSpring = true;
        }
    }

    private void Start()
    {
        if (WorldStateManager.Instance != null)
        {
            estadoActual = WorldStateManager.Instance.worldState;
        }
        ActualizarVisual();
    }

    public void ActualizarEstado(float nuevoEstado)
    {
        estadoActual = Mathf.Clamp(nuevoEstado, -1f, 1f);
        ActualizarVisual();
    }

    private void Update()
    {
        if (WorldStateManager.Instance != null)
        {
            estadoActual = WorldStateManager.Instance.worldState;
        }
        ActualizarVisual();
    }

    private void FixedUpdate()
    {
        if (joints == null || joints.Length == 0) return;

        if (estadoActual > 0f)
        {
            float vel = Mathf.Lerp(velocidadMinUtopia, velocidadMaxUtopia, estadoActual);
            faseTiempo += Time.fixedDeltaTime * vel;
        }

        for (int i = 0; i < joints.Length; i++)
        {
            HingeJoint joint = joints[i];
            if (joint == null) continue;

            // Factor de altura: los pivotes de arriba se doblan un poco más
            float factorAltura = (float)(i + 1) / joints.Length;
            float anguloObjetivo = 0f;

            if (estadoActual < 0f)
            {
                // De 0 a -1: curva progresiva y quieta
                float cantidadDistopia = -estadoActual;
                anguloObjetivo = -anguloCaidaDistopia * cantidadDistopia * factorAltura;
            }
            else if (estadoActual > 0f)
            {
                // De 0 a +1: onda en 'S' con desfase por pivote
                float amplitud = Mathf.Lerp(amplitudMinUtopia, amplitudMaxUtopia, estadoActual);
                float onda = Mathf.Sin(faseTiempo + desfaseAleatorio - (i * desfaseSegmentos));
                anguloObjetivo = onda * amplitud * factorAltura;
            }

            JointSpring muelle = joint.spring;
            muelle.spring = fuerzaMuelle;
            muelle.damper = amortiguacionMuelle;
            muelle.targetPosition = Mathf.Clamp(anguloObjetivo, joint.limits.min, joint.limits.max);
            joint.spring = muelle;
        }
    }

    private void ActualizarVisual()
    {
        float t = Mathf.InverseLerp(-1f, 1f, estadoActual);
        Color colorFinal = Color.Lerp(colorDistopia, colorUtopia, t);
        Color emisionFinal = usarEmisionEnUtopia
            ? Color.Lerp(Color.black, colorEmisionUtopia, t)
            : Color.black;

        foreach (var rend in renderersAlgas)
        {
            if (rend == null) continue;
            rend.GetPropertyBlock(propBlock);
            propBlock.SetColor("_BaseColor", colorFinal);     // URP
            propBlock.SetColor("_Color", colorFinal);         // Standard
            propBlock.SetColor("_EmissionColor", emisionFinal);
            rend.SetPropertyBlock(propBlock);
        }
    }
}