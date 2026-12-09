using UnityEngine;

// Heredamos de ReactorEstado para utilizar el cambio gradual
// del estado del mundo que ya ha programado Anna.
public class MuroReactor : ReactorEstado
{
    // Elementos del muro que conectaremos desde el Inspector.
    [Header("Elementos del muro")]
    public Renderer[] franjas;
    public Light[] luces;

    // Colores correspondientes a los dos estados del acuario.
    [Header("Colores")]
    public Color colorDistopia = Color.red;
    public Color colorUtopia = Color.cyan;

    // Intensidad mínima y máxima de la iluminación.
    [Header("Intensidad")]
    public float intensidadMin = 0.1f;
    public float intensidadMax = 5f;

    // Función que aplica los cambios visuales según el estado.
    protected override void Aplicar(float valor)
    {
        // Convertimos el estado de [-1, 1] a [0, 1].
        float t = Normalizar(valor);

        // Cambiamos progresivamente el color de rojo a turquesa.
        Color color = Color.Lerp(colorDistopia, colorUtopia, t);

        // Calculamos la intensidad según el estado del acuario.
        float intensidad = Mathf.Lerp(intensidadMin, intensidadMax, t);

        // Recorremos todas las franjas del muro y modificamos
        // el color y la intensidad de emisión del material.
        foreach (Renderer franja in franjas)
        {
            franja.material.SetColor("_EmissionColor", color * intensidad);
        }

        // Recorremos todas las luces y modificamos
        // su color e intensidad.
        foreach (Light luz in luces)
        {
            luz.color = color;
            luz.intensity = intensidad;
        }
    }
}
