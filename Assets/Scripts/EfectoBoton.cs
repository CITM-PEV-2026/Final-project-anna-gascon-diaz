using UnityEngine;

public class EfectoBoton : MonoBehaviour
{
    public float hundimiento = 0.05f;
    public Color colorActivo = Color.green;   // Por defecto verde, pero editable en el Inspector
    bool pulsado = false;

    public void Pulsar()
    {
        if (pulsado) return;
        pulsado = true;
        transform.localPosition += Vector3.down * hundimiento;   // el botón se hunde
        GetComponent<Renderer>().material.color = colorActivo;   // y cambia al color elegido
    }
}