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

        // Sumamos alturaExtra en Y para compensar que el pivote del 3D está en el centro
        Vector3 posicionFinal = origen.position + Vector3.up * alturaExtra;
        Quaternion rotacionAleatoria = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

        Instantiate(coralElegido, posicionFinal, rotacionAleatoria);
        yaPlantado = true;
    }
}