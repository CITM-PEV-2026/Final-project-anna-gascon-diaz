
using UnityEngine;

public class CoralAnimacion : MonoBehaviour
{
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (animator == null || WorldStateManager.Instance == null)
            return;

        animator.SetFloat("EstadoMundo", WorldStateManager.Instance.worldState);
    }
}
