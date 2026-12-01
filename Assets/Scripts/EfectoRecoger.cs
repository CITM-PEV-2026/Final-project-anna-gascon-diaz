using UnityEngine;

public class EfectoRecoger : MonoBehaviour
{
    public void Recoger()
    {
        // Desactiva el objeto para que desaparezca de la escena sin romper el evento de Interactuable
        gameObject.SetActive(false);
    }
}
