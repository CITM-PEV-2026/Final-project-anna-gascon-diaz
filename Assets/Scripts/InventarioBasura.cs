using UnityEngine;

public class InventarioBasura : MonoBehaviour
{
    public Transform puntoMano; // Arrastrarás PuntoBolsa aquí
    private GameObject bolsaActual;

    public bool LlevaBolsa => bolsaActual != null;

    public void RecogerBolsa(GameObject prefabBolsa)
    {
        if (LlevaBolsa || prefabBolsa == null) return;

        bolsaActual = Instantiate(prefabBolsa, puntoMano.position, puntoMano.rotation, puntoMano);

        // Desactivamos físicas y colisiones mientras la lleva en la mano
        Rigidbody rb = bolsaActual.GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = true;

        Collider col = bolsaActual.GetComponent<Collider>();
        if (col != null) col.enabled = false;
    }

    public GameObject SoltarBolsa()
    {
        if (!LlevaBolsa) return null;

        GameObject bolsa = bolsaActual;
        bolsaActual = null;
        bolsa.transform.SetParent(null); // La separamos del jugador para que vuele libre
        return bolsa;
    }
}