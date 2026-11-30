using UnityEngine;

public class EfectoPlantarCoral : MonoBehaviour
{
    public GameObject prefabCoral;
    public Transform puntoPlantado;
    bool plantado = false;

    public void Plantar()
    {
        if (plantado || prefabCoral == null) return;
        plantado = true;

        Vector3 posicion = puntoPlantado != null ? puntoPlantado.position : transform.position;
        Instantiate(prefabCoral, posicion, Quaternion.identity);

        // Apaga solo los colliders de esta zona para no volver a detectar al jugador,
        // pero deja Interactuable encendido para que la tecla E siga viva en otras zonas
        foreach (Collider col in GetComponents<Collider>())
        {
            col.enabled = false;
        }
    }
}