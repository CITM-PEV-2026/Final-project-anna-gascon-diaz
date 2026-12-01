using UnityEngine;

public class EfectoArrojarBasura : MonoBehaviour
{
    public GameObject prefabBasura;
    public Transform puntoLanzamiento;
    public Vector3 direccionImpulso = new Vector3(0f, 0.5f, 1f);
    public float fuerza = 5f;

    public void Arrojar()
    {
        if (prefabBasura == null) return;

        Transform origen = puntoLanzamiento != null ? puntoLanzamiento : transform;
        GameObject basura = Instantiate(prefabBasura, origen.position, Random.rotation);

        Rigidbody rb = basura.GetComponent<Rigidbody>();
        if (rb != null)
        {
            Vector3 dirMundial = origen.TransformDirection(direccionImpulso.normalized);
            rb.AddForce(dirMundial * fuerza, ForceMode.Impulse);
        }
    }
}
