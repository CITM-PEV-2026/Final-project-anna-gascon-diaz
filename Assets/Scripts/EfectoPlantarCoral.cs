
using UnityEngine;

public class EfectoPlantarCoral : MonoBehaviour
{
    [Header("Configuración de Corales")]
    public GameObject[] prefabsCorales;
    public Transform puntoPlantado;

    [Tooltip("Sube el coral para que su base apoye sobre la roca y no se hunda")]
    public float alturaExtra = 0.5f;

    private bool yaPlantado = false;

    public void Plantar()
    {
        if (yaPlantado || prefabsCorales == null || prefabsCorales.Length == 0) return;

        int indiceAleatorio = Random.Range(0, prefabsCorales.Length);
        GameObject coralElegido = prefabsCorales[indiceAleatorio];

        Transform origen = puntoPlantado != null ? puntoPlantado : transform;

        Vector3 posicionFinal = origen.position + Vector3.up * alturaExtra;
        Quaternion rotacionAleatoria = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

        // Creamos el coral
        GameObject coralInstanciado = Instantiate(
            coralElegido,
            posicionFinal,
            rotacionAleatoria
        );

        // Añadimos el reactor automáticamente
        CoralReactor reactor = coralInstanciado.GetComponent<CoralReactor>();

        if (reactor == null)
        {
            reactor = coralInstanciado.AddComponent<CoralReactor>();
        }

        // Asignamos todos los Renderer del modelo
        reactor.corales = coralInstanciado.GetComponentsInChildren<Renderer>();

        Debug.Log("Coral plantado con CoralReactor: " + coralInstanciado.name);

        yaPlantado = true;
    }
}
