using UnityEngine;

[System.Serializable]
public class AnimalPorFase
{
    public GameObject animal;   // plantilla: el original de la escena (se queda apagado y se clona)

    [Header("En que fases aparece")]
    public bool distopico;
    public bool neutral;
    public bool utopico;

    // Datos internos (no se ven en el Inspector)
    [System.NonSerialized] public GameObject instancia;   // el clon que esta en juego ahora
    [System.NonSerialized] public float umbral;           // cuanto "estado" necesita este animal para aparecer
}

[DefaultExecutionOrder(-100)] // para que Start se ejecute antes que el de los animales
public class ControlAnimalesEstado : MonoBehaviour
{
    [Header("Animales del acuario")]
    public AnimalPorFase[] animales;

    [Header("Aparicion progresiva")]
    public float rango = 0.7f;               // estado (en valor absoluto) con el que aparecen todos
    public float velocidadEstado = 0.15f;    // suaviza los saltos del estado del mundo
    public float histeresis = 0.03f;         // margen para que no parpadeen al borde del umbral

    private WorldStateManager manager;
    private float estadoObjetivo;
    private float estadoSuave;

    void Start()
    {
        manager = WorldStateManager.Instance;

        if (manager == null)
        {
            Debug.LogError("No se encuentra WorldStateManager");
            return;
        }

        estadoObjetivo = estadoSuave = manager.worldState;
        manager.OnWorldStateChanged += RecibirEstado;

        foreach (AnimalPorFase e in animales)
        {
            if (e.animal == null) continue;

            e.umbral = Random.Range(0.05f, 0.95f);

            // El original solo sirve de plantilla: se apaga y se clonan copias
            Transform t = e.animal.transform;
            e.animal.SetActive(false);

            // Estado inicial: los que tocan aparecen ya
            if (DebeEstar(e, estadoSuave))
                Crear(e);
        }
    }

    void OnDestroy()
    {
        if (manager != null)
            manager.OnWorldStateChanged -= RecibirEstado;
    }

    void RecibirEstado(float estado)
    {
        estadoObjetivo = estado;
    }

    void Update()
    {
        // El estado se acerca poco a poco al valor real
        estadoSuave = Mathf.MoveTowards(estadoSuave, estadoObjetivo, velocidadEstado * Time.deltaTime);

        foreach (AnimalPorFase e in animales)
        {
            if (e.animal == null) continue;

            bool debeEstar = DebeEstar(e, estadoSuave);

            if (debeEstar && e.instancia == null)
            {
                Crear(e);                       // aparece al instante
            }
            else if (!debeEstar && e.instancia != null)
            {
                Destroy(e.instancia);           // desaparece al instante
                e.instancia = null;
            }
        }
    }

    // Cuanto "encaja" este animal con el estado actual (0 a 1)
    float Presencia(AnimalPorFase e, float estado)
    {
        float fuerza = Mathf.Clamp01(Mathf.Abs(estado) / rango); // 0 = centro, 1 = extremo
        float p = 0f;

        if (e.neutral) p += 1f - fuerza;
        if (e.utopico && estado > 0f) p += fuerza;
        if (e.distopico && estado < 0f) p += fuerza;

        return Mathf.Clamp01(p);
    }

    bool DebeEstar(AnimalPorFase e, float estado)
    {
        // Si ya existe, le damos un pequeño margen para que no aparezca y desaparezca sin parar
        float margen = (e.instancia != null) ? -histeresis : 0f;
        return Presencia(e, estado) > e.umbral + margen;
    }

    void Crear(AnimalPorFase e)
    {
        Transform t = e.animal.transform;

        e.instancia = Instantiate(e.animal, t.position, t.rotation, t.parent);
        e.instancia.name = e.animal.name + " (clon)";
        e.instancia.SetActive(true); // el clon de un objeto apagado nace apagado
    }
}