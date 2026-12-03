using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Boton que muestra y cambia el estado del sonido (ON / OFF).
[RequireComponent(typeof(Button))]
public class BotonAudio : MonoBehaviour
{
    public TextMeshProUGUI etiqueta;

    private Button boton;
    private Image fondo;

    private static readonly Color ColorActivo = new Color(0.16f, 0.52f, 0.29f, 0.95f);
    private static readonly Color ColorSilencio = new Color(0.35f, 0.35f, 0.35f, 0.95f);

    private void Awake()
    {
        boton = GetComponent<Button>();
        fondo = GetComponent<Image>();

        if (boton != null)
        {
            boton.onClick.AddListener(ControladorAudio.Alternar);
        }

        ControladorAudio.AlCambiarSonido += Refrescar;
        Refrescar();
    }

    private void OnDestroy()
    {
        if (boton != null)
        {
            boton.onClick.RemoveListener(ControladorAudio.Alternar);
        }

        ControladorAudio.AlCambiarSonido -= Refrescar;
    }

    private void Refrescar()
    {
        bool activo = ControladorAudio.SonidoActivo;

        if (etiqueta != null)
        {
            etiqueta.text = activo ? "Sonido: ON" : "Sonido: OFF";
        }

        if (fondo != null)
        {
            fondo.color = activo ? ColorActivo : ColorSilencio;
        }
    }
}
