using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public enum TipoAccionAlarma
{
    ActivarBiofiltros,
    EncenderLuz,
    AbrirValvulasOxigeno
}

public class AlarmaRojaManager : MonoBehaviour
{
    public static AlarmaRojaManager Instance { get; private set; }

    [Header("Activación")]
    [Tooltip("El estado del mundo tiene que bajar hasta este valor o menos para saltar la alarma")]
    public float umbralActivacion = -0.5f;
    [Tooltip("Valor al que pasa el mundo si supera el reto")]
    public float valorSiExito = 0f;
    [Tooltip("Valor al que pasa el mundo si NO supera el reto")]
    public float valorSiFallo = -1f;

    [Header("Tiempo")]
    public float tiempoLimite = 20f;

    [Header("Efectos visuales y Audio (Sincronizados)")]
    public Light[] lucesAlarma;
    public Image overlayRojoUI;
    public float maxAlphaOverlay = 0.35f;
    [Tooltip("Segundos que dura cada ciclo de parpadeo+sonido (ajústalo a lo que dura tu pitido)")]
    public float intervaloPulso = 1.0f;
    public AudioSource audioAlarma;

    [Header("UI de Misión (Opcionales)")]
    public GameObject panelAvisoAlarma;
    public TMP_Text textoAccion;
    public TMP_Text textoTiempo;

    [Header("Estado (solo lectura para debug)")]
    public bool alarmaActiva = false;
    public bool alarmaArmada = true;
    public TipoAccionAlarma accionRequerida;
    public float tiempoRestante;

    private float temporizadorPulso;
    private Color colorBaseOverlay = Color.red;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        if (overlayRojoUI != null)
        {
            colorBaseOverlay = overlayRojoUI.color;
            SetAlphaOverlay(0f);
        }

        if (panelAvisoAlarma != null) panelAvisoAlarma.SetActive(false);
        SetLucesEncendidas(false);
    }

    private void Update()
    {
        if (WorldStateManager.Instance == null) return;

        float estadoActual = WorldStateManager.Instance.worldState;

        if (!alarmaActiva)
        {
            // Se vuelve a armar solo cuando el mundo ha subido por encima del umbral (-0.5)
            if (!alarmaArmada)
            {
                if (estadoActual > umbralActivacion)
                {
                    alarmaArmada = true;
                }
                return;
            }

            if (estadoActual <= umbralActivacion)
            {
                IniciarAlarma();
            }
        }
        else
        {
            ActualizarAlarmaActiva();
        }
    }

    private void IniciarAlarma()
    {
        alarmaActiva = true;
        alarmaArmada = false;
        tiempoRestante = tiempoLimite;
        // Al ponerlo igual al intervalo, dispara el primer pulso y sonido en el primer frame y no se repite
        temporizadorPulso = intervaloPulso;

        Array valores = Enum.GetValues(typeof(TipoAccionAlarma));
        accionRequerida = (TipoAccionAlarma)valores.GetValue(UnityEngine.Random.Range(0, valores.Length));

        if (panelAvisoAlarma != null) panelAvisoAlarma.SetActive(true);
        if (textoAccion != null) textoAccion.text = ObtenerTextoAccion(accionRequerida);

        if (audioAlarma != null) audioAlarma.loop = false;

        Debug.Log($"[RED ALERT] Activated! Required action: {accionRequerida}");
    }

    private void ActualizarAlarmaActiva()
    {
        tiempoRestante -= Time.deltaTime;
        temporizadorPulso += Time.deltaTime;

        if (temporizadorPulso >= intervaloPulso)
        {
            temporizadorPulso = 0f;
            if (audioAlarma != null)
            {
                audioAlarma.Stop();
                audioAlarma.Play();
            }
        }

        float progreso = Mathf.Clamp01(temporizadorPulso / Mathf.Max(0.1f, intervaloPulso));
        float pulso = 1f - progreso;

        if (overlayRojoUI != null)
        {
            SetAlphaOverlay(pulso * maxAlphaOverlay);
        }

        if (lucesAlarma != null)
        {
            for (int i = 0; i < lucesAlarma.Length; i++)
            {
                if (lucesAlarma[i] != null)
                {
                    lucesAlarma[i].enabled = true;
                    lucesAlarma[i].intensity = pulso * 2f;
                }
            }
        }

        if (textoTiempo != null)
        {
            textoTiempo.text = $"{Mathf.Max(0f, tiempoRestante):0.0}s";
        }

        if (tiempoRestante <= 0f)
        {
            FinalizarAlarma(false);
        }
    }

    public void NotificarAccionCompletada(TipoAccionAlarma accionRealizada)
    {
        if (!alarmaActiva) return;

        if (accionRealizada == accionRequerida)
        {
            FinalizarAlarma(true);
        }
    }

    private void FinalizarAlarma(bool exito)
    {
        alarmaActiva = false;

        if (WorldStateManager.Instance != null)
        {
            float valorObjetivo = exito ? valorSiExito : valorSiFallo;
            float diferencia = valorObjetivo - WorldStateManager.Instance.worldState;
            WorldStateManager.Instance.AddModifier(diferencia);
        }

        SetAlphaOverlay(0f);
        SetLucesEncendidas(false);
        if (panelAvisoAlarma != null) panelAvisoAlarma.SetActive(false);
        if (audioAlarma != null) audioAlarma.Stop();

        Debug.Log(exito
            ? "[RED ALERT] Cleared! World state set to 0."
            : "[RED ALERT] Time's up! World state set to -1.");
    }

    private void SetAlphaOverlay(float alpha)
    {
        if (overlayRojoUI == null) return;
        Color c = colorBaseOverlay;
        c.a = alpha;
        overlayRojoUI.color = c;
    }

    private void SetLucesEncendidas(bool encendidas)
    {
        if (lucesAlarma == null) return;
        foreach (var luz in lucesAlarma)
        {
            if (luz != null) luz.enabled = encendidas;
        }
    }

    private string ObtenerTextoAccion(TipoAccionAlarma accion)
    {
        switch (accion)
        {
            case TipoAccionAlarma.ActivarBiofiltros: return "WARNING: Activate the Biofilters";
            case TipoAccionAlarma.EncenderLuz: return "WARNING: Turn on the Lights";
            case TipoAccionAlarma.AbrirValvulasOxigeno: return "WARNING: Open the Oxygen Valves";
            default: return "RED ALERT!";
        }
    }
}