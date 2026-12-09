using UnityEngine;
using TMPro;

public class AvisoInteraccion : MonoBehaviour
{
    public TMP_Text textoAviso;
    public GameObject fondoAviso;

    void Start()
    {
        textoAviso.text = "";
        fondoAviso.SetActive(false);
    }

    void Update()
    {
        Interactuable objeto = Interactuable.Activo;

        if (objeto != null)
        {
            textoAviso.text = "E — " + objeto.nombreAccion;
            fondoAviso.SetActive(true);
        }
        else
        {
            textoAviso.text = "";
            fondoAviso.SetActive(false);
        }
    }
}