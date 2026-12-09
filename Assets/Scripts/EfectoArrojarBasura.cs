using System.Collections;
using UnityEngine;

public class EfectoArrojarBasura : MonoBehaviour
{
    public GameObject prefabBasura;
    public Transform puntoLanzamiento;
    public float distancia = 4f;
    public float alturaArco = 1.8f;
    public float duracionVuelo = 0.7f;
    public float radioDispersion = 1.2f;

    public void Arrojar()
    {
        if (prefabBasura == null) return;

        Transform origen = puntoLanzamiento != null ? puntoLanzamiento : transform;
        Vector3 inicio = origen.position + Vector3.up * 0.6f;

        // Dispersión en círculo amplio (1.2m) para que no caigan todos en el mismo punto
        Vector2 circulo = Random.insideUnitCircle * radioDispersion;
        Vector3 puntoHorizontal = inicio + origen.forward * distancia + new Vector3(circulo.x, 0f, circulo.y);

        // Detectamos la altura real del suelo ignorando triggers
        Vector3 origenRayo = new Vector3(puntoHorizontal.x, origen.position.y + 1.5f, puntoHorizontal.z);
        float alturaSuelo = transform.position.y;
        if (Physics.Raycast(origenRayo, Vector3.down, out RaycastHit hit, 10f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            alturaSuelo = hit.point.y;
        }

        // Terminamos la parábola 0.5m por encima del suelo para que caiga los últimos centímetros por gravedad
        Vector3 destino = new Vector3(puntoHorizontal.x, alturaSuelo + 0.5f, puntoHorizontal.z);

        GameObject basura = Instantiate(prefabBasura, inicio, Random.rotation);
        StartCoroutine(MoverEnParabola(basura, inicio, destino));
    }

    private IEnumerator MoverEnParabola(GameObject obj, Vector3 inicio, Vector3 destino)
    {
        Rigidbody rb = obj.GetComponent<Rigidbody>();
        Collider col = obj.GetComponentInChildren<Collider>();

        // Desactivamos colisión solo durante el vuelo inicial para que no choque al salir del lanzador
        if (col != null) col.enabled = false;
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        float tiempo = 0f;
        while (tiempo < duracionVuelo && obj != null)
        {
            tiempo += Time.deltaTime;
            float t = Mathf.Clamp01(tiempo / duracionVuelo);

            Vector3 pos = Vector3.Lerp(inicio, destino, t);
            pos.y += Mathf.Sin(t * Mathf.PI) * alturaArco;

            obj.transform.position = pos;
            obj.transform.Rotate(Vector3.one * (180f * Time.deltaTime));
            yield return null;
        }

        if (obj == null) yield break;

        yield return new WaitForFixedUpdate();

        // Reactivamos colisión y físicas en el aire: caerá recto, chocará con otros cubos y apoyará plano
        if (col != null) col.enabled = true;
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
            rb.linearVelocity = Vector3.down * 1.5f;
        }
    }
}