using UnityEngine;

public class PersonajeReactor : ReactorEstado
{
    public MovimientoJugadora movimiento;

    [Header("Velocidad según el estado")]
    public float multiplicadorDistopia = 0.5f;
    public float multiplicadorUtopia = 1.3f;

    [Header("Opcional: Animator (parámetro float de -1 a 1)")]
    public Animator animator;
    public string parametroEstado = "Estado";

    bool comprobado;
    bool tieneParametro;

    protected override void Aplicar(float valor)
    {
        if (movimiento != null)
            movimiento.multiplicadorVelocidad =
                Mathf.Lerp(multiplicadorDistopia, multiplicadorUtopia, Normalizar(valor));

        if (animator != null)
        {
            if (!comprobado)
            {
                comprobado = true;
                foreach (var p in animator.parameters)
                    if (p.name == parametroEstado) tieneParametro = true;
            }
            if (tieneParametro)
                animator.SetFloat(parametroEstado, valor);
        }
    }
}