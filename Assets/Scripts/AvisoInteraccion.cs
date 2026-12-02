using UnityEngine;
using TMPro;

public class AvisoInteraccion : MonoBehaviour
{
    public TMP_Text textoAviso; // Para arrastrar el texto del Canvas

    void Start()
    {
        // Al empezar la partida no mostramos ningún aviso.
        textoAviso.text = "";
    }

    void Update()
    {
        // Obtenemos el objeto interactuable que está activo.
        Interactuable objeto = Interactuable.Activo;

        // Si hay un objeto cerca, mostramos su nombre de acción.
        if (objeto != null)
        {
            textoAviso.text = "E — " + objeto.nombreAccion;
        }
        else
        {
            // Si la jugadora se aleja, desaparece el texto.
            textoAviso.text = "";
        }
    }
}
