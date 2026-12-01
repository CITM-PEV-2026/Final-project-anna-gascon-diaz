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

        // Desactiva el Interactuable de esta zona (ya está plantado y no se puede repetir).
        // Al desactivarlo se ejecuta su OnDisable, que libera la tecla E para las demás zonas.
        // GetComponentInParent lo busca en este objeto o en su padre, por si el script está en un hijo.
        Interactuable accion = GetComponentInParent<Interactuable>();
        if (accion != null) accion.enabled = false;
    }
}