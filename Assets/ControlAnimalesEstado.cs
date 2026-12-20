
using UnityEngine;

[System.Serializable]
public class AnimalPorFase
{
    public GameObject animal;

    [Header("En qué fases aparece")]
    public bool distopico;
    public bool neutral;
    public bool utopico;
}

public class ControlAnimalesEstado : MonoBehaviour
{
    [Header("Animales del acuario")]
    public AnimalPorFase[] animales;

    private WorldStateManager manager;

    void Start()
    {
        manager = WorldStateManager.Instance;

        if (manager == null)
        {
            Debug.LogError("No se encuentra WorldStateManager");
            return;
        }

        manager.OnWorldStateChanged += ActualizarAnimales;

        // Aplicar el estado inicial al comenzar el juego
        ActualizarAnimales(manager.worldState);
    }

    void OnDestroy()
    {
        if (manager != null)
            manager.OnWorldStateChanged -= ActualizarAnimales;
    }

    void ActualizarAnimales(float estado)
    {
        foreach (AnimalPorFase elemento in animales)
        {
            if (elemento.animal == null) continue;

            bool activo;

            if (estado <= -0.34f)
                activo = elemento.distopico;
            else if (estado >= 0.34f)
                activo = elemento.utopico;
            else
                activo = elemento.neutral;

            elemento.animal.SetActive(activo);
        }
    }
}
