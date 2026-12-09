using UnityEngine;

// Pasa el movimiento de la jugadora a los parámetros del Animator del pez.
public class AnimacionJugadora : MonoBehaviour
{
    public Animator animator;
    public float umbralMovimiento = 0.1f;
    public float umbralCarrera = 5.5f;   // entre la velocidad de caminar (4) y la de correr (7)

    CharacterController cc;

    void Start()
    {
        cc = GetComponent<CharacterController>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        if (animator == null || cc == null) return;

        float velocidad = new Vector3(cc.velocity.x, 0f, cc.velocity.z).magnitude;

        animator.SetBool("IsMoving", velocidad > umbralMovimiento);
        animator.SetBool("IsFast", velocidad > umbralCarrera);
        animator.SetBool("IsJumping", !cc.isGrounded && Mathf.Abs(cc.velocity.y) > 0.5f);
    }
}