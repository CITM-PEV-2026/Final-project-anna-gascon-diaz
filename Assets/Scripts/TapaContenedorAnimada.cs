using UnityEngine;

public class TapaContenedorAnimada : MonoBehaviour
{
    [Header("Referencia de la tapa")]
    public Transform tapa;                  // Arrastra aquí el objeto hijo de la tapa

    [Header("Ángulo y velocidad")]
    public Vector3 rotacionAbierta = new Vector3(-35f, 0f, 0f); // Cambia el eje (-35 en X o Z) según cómo esté orientado tu modelo
    public float velocidad = 5f;

    [Header("Solo abrir si lleva bolsa")]
    public bool soloConBolsa = true;

    private Quaternion rotacionCerrada;
    private Quaternion rotacionObjetivo;
    private bool jugadoraCerca = false;

    void Start()
    {
        if (tapa == null) return;
        rotacionCerrada = tapa.localRotation;
        rotacionObjetivo = rotacionCerrada;
    }

    void Update()
    {
        if (tapa == null) return;

        bool debeAbrir = jugadoraCerca;

        if (debeAbrir && soloConBolsa)
        {
            InventarioBasura inv = FindFirstObjectByType<InventarioBasura>();
            if (inv == null || !inv.LlevaBolsa)
            {
                debeAbrir = false;
            }
        }

        rotacionObjetivo = debeAbrir
            ? rotacionCerrada * Quaternion.Euler(rotacionAbierta)
            : rotacionCerrada;

        // Movimiento suave de apertura/cierre
        tapa.localRotation = Quaternion.Slerp(tapa.localRotation, rotacionObjetivo, Time.deltaTime * velocidad);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) jugadoraCerca = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) jugadoraCerca = false;
    }
}