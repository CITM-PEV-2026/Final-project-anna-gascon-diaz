using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Video;

public class GestorInicio : MonoBehaviour
{
    public enum Fase { Portada, Cinematica, Instrucciones, Juego }

    [Header("Pantallas")]
    public GameObject panelPortada;
    public GameObject panelInstrucciones;
    public GameObject hud;

    [Header("Jugadora (bloqueada hasta que empieza el juego)")]
    public MovimientoJugadora movimiento;
    public CamaraFollow camara;

    [Header("Cinemática (opcional)")]
    public VideoPlayer video;

    [Header("Música del juego (se silencia hasta acabar la cinemática)")]
    public GameObject[] objetosConMusica;   // arrastra aquí Reactor_música u otros con AudioSource

    Fase fase;
    bool degradacionOriginal;
    AudioSource[] fuentesMusica;

    void Awake()
    {
        if (movimiento != null) movimiento.enabled = false;
        if (camara != null) camara.enabled = false;
        if (hud != null) hud.SetActive(false);
        if (panelInstrucciones != null) panelInstrucciones.SetActive(false);
        if (panelPortada != null) panelPortada.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        fase = Fase.Portada;

        // Recoge y silencia la música del juego
        var lista = new System.Collections.Generic.List<AudioSource>();
        if (objetosConMusica != null)
            foreach (var o in objetosConMusica)
                if (o != null) lista.AddRange(o.GetComponentsInChildren<AudioSource>(true));
        fuentesMusica = lista.ToArray();
        SilenciarMusica(true);
    }

    void Start()
    {
        var wsm = WorldStateManager.Instance;
        if (wsm != null)
        {
            degradacionOriginal = wsm.degradacionPasiva;
            wsm.degradacionPasiva = false;
        }

        if (video != null)
        {
            video.isLooping = false;
            video.loopPointReached += _ => { if (fase == Fase.Cinematica) IrAInstrucciones(); };
        }

        SilenciarMusica(true);   // por si alguna música se activó en su propio Awake/Start
    }

    void SilenciarMusica(bool silenciar)
    {
        if (fuentesMusica == null) return;
        foreach (var a in fuentesMusica)
            if (a != null) a.mute = silenciar;
    }

    void Update()
    {
        // Si el vídeo ya empezó y ha dejado de reproducirse, pasamos a las instrucciones
        if (fase == Fase.Cinematica && video != null && video.frame > 0 && !video.isPlaying)
            IrAInstrucciones();

        if (Keyboard.current == null) return;
        if (!Keyboard.current.spaceKey.wasPressedThisFrame) return;

        switch (fase)
        {
            case Fase.Portada: IrACinematica(); break;
            case Fase.Cinematica: IrAInstrucciones(); break;     // espacio salta la cinemática
            case Fase.Instrucciones: StartCoroutine(Empezar()); break;
        }
    }

    public void Jugar()
    {
        if (fase == Fase.Portada) IrACinematica();
    }

    void IrACinematica()
    {
        if (panelPortada != null) panelPortada.SetActive(false);

        if (video != null && video.clip != null)
        {
            fase = Fase.Cinematica;
            video.Play();
        }
        else
        {
            IrAInstrucciones();
        }
    }

    void IrAInstrucciones()
    {
        if (fase == Fase.Instrucciones || fase == Fase.Juego) return;

        if (video != null) video.Stop();
        fase = Fase.Instrucciones;

        SilenciarMusica(false);                        // ahora suena la música del juego
        if (panelInstrucciones != null) panelInstrucciones.SetActive(true);
        if (camara != null) camara.enabled = true;
        StartCoroutine(LiberarCursor());
    }

    IEnumerator LiberarCursor()
    {
        yield return null;
        if (fase == Fase.Instrucciones)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    IEnumerator Empezar()
    {
        fase = Fase.Juego;
        if (panelInstrucciones != null) panelInstrucciones.SetActive(false);
        if (hud != null) hud.SetActive(true);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        yield return null;
        if (movimiento != null) movimiento.enabled = true;

        var wsm = WorldStateManager.Instance;
        if (wsm != null) wsm.degradacionPasiva = degradacionOriginal;

        enabled = false;
    }
}