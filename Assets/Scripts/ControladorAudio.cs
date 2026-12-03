using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// Control general del audio: silencia o activa TODO (musica y efectos)
// y recuerda la eleccion entre escenas y al recargar la pagina en WebGL.
public class ControladorAudio : MonoBehaviour
{
    private const string ClaveGuardado = "audio_activo";
    private static ControladorAudio instancia;

    public static event Action AlCambiarSonido;
    public static bool SonidoActivo { get; private set; }

    public static ControladorAudio Instancia
    {
        get
        {
            if (instancia == null)
            {
                GameObject nuevo = new GameObject("ControladorAudio");
                instancia = nuevo.AddComponent<ControladorAudio>();
            }
            return instancia;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Arrancar()
    {
        ControladorAudio gestor = Instancia;
        if (gestor != null)
        {
            AplicarVolumen();
        }
    }

    private void Awake()
    {
        if (instancia != null && instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        instancia = this;
        DontDestroyOnLoad(gameObject);
        SonidoActivo = PlayerPrefs.GetInt(ClaveGuardado, 1) == 1;
        AplicarVolumen();
        SceneManager.sceneLoaded += AlCargarEscena;
    }

    private void OnDestroy()
    {
        if (instancia == this)
        {
            SceneManager.sceneLoaded -= AlCargarEscena;
            instancia = null;
        }
    }

    private void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        AplicarVolumen();
    }

    public static void Alternar()
    {
        SonidoActivo = !SonidoActivo;
        PlayerPrefs.SetInt(ClaveGuardado, SonidoActivo ? 1 : 0);
        PlayerPrefs.Save();
        AplicarVolumen();
        if (AlCambiarSonido != null)
        {
            AlCambiarSonido();
        }
    }

    private static void AplicarVolumen()
    {
        AudioListener.volume = SonidoActivo ? 1f : 0f;
    }
}
