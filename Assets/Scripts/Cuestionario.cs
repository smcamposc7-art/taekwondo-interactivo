using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Cuestionario de 3 preguntas con retroalimentacion clara y contador de aciertos.
public class Cuestionario : MonoBehaviour
{
    [System.Serializable]
    public class Pregunta
    {
        public string enunciado;
        public string[] opciones = new string[3];
        public int correcta;
        public int tema;
    }

    public Pregunta[] preguntas;
    public Button botonAbrir;

    [Header("Referencias de la interfaz")]
    public GameObject panel;
    public TextMeshProUGUI textoProgreso;
    public TextMeshProUGUI textoPregunta;
    public TextMeshProUGUI textoRetroalimentacion;
    public TextMeshProUGUI textoResultado;
    public Button[] botonesOpcion;
    public TextMeshProUGUI[] etiquetasOpcion;
    public Button botonAccion;
    public TextMeshProUGUI etiquetaAccion;
    public Button botonRepasar;
    public Button botonSalir;
    public ControladorContenido controladorContenido;
    public AudioSource sonidoClic;

    private static readonly Color ColorOpcion = new Color(0.16f, 0.18f, 0.26f, 1f);
    private static readonly Color ColorCorrecta = new Color(0.16f, 0.52f, 0.29f, 1f);
    private static readonly Color ColorIncorrecta = new Color(0.62f, 0.19f, 0.19f, 1f);
    private static readonly Color ColorTextoBien = new Color(0.55f, 0.95f, 0.62f, 1f);
    private static readonly Color ColorTextoMal = new Color(1f, 0.66f, 0.58f, 1f);

    private int indicePregunta;
    private int aciertos;
    private bool respondida;
    private bool enResultados;
    private int temaParaRepasar;

    private void Awake()
    {
        if (botonAbrir != null)
        {
            botonAbrir.onClick.AddListener(Abrir);
        }

        if (botonesOpcion != null)
        {
            for (int i = 0; i < botonesOpcion.Length; i++)
            {
                int indice = i;
                if (botonesOpcion[i] != null)
                {
                    botonesOpcion[i].onClick.AddListener(delegate { Responder(indice); });
                }
            }
        }

        if (botonAccion != null) botonAccion.onClick.AddListener(Accion);
        if (botonRepasar != null) botonRepasar.onClick.AddListener(Repasar);
        if (botonSalir != null) botonSalir.onClick.AddListener(Cerrar);

        if (panel != null) panel.SetActive(false);
    }

    public void Abrir()
    {
        if (panel == null || preguntas == null || preguntas.Length == 0)
        {
            return;
        }

        if (controladorContenido == null)
        {
            controladorContenido = Object.FindObjectOfType<ControladorContenido>();
        }

        panel.SetActive(true);
        Reiniciar();
    }

    public void Cerrar()
    {
        if (panel != null) panel.SetActive(false);
    }

    public void Reiniciar()
    {
        indicePregunta = 0;
        aciertos = 0;
        enResultados = false;
        if (textoResultado != null) textoResultado.gameObject.SetActive(false);
        MostrarPregunta(0);
    }

    private void MostrarPregunta(int indice)
    {
        respondida = false;
        indicePregunta = indice;
        Pregunta p = preguntas[indice];

        if (textoPregunta != null)
        {
            textoPregunta.gameObject.SetActive(true);
            textoPregunta.text = p.enunciado;
        }

        if (textoRetroalimentacion != null) textoRetroalimentacion.text = "";
        ActualizarProgreso();

        for (int i = 0; i < botonesOpcion.Length; i++)
        {
            bool hay = i < p.opciones.Length;
            if (botonesOpcion[i] == null) continue;

            botonesOpcion[i].gameObject.SetActive(hay);
            if (!hay) continue;

            botonesOpcion[i].interactable = true;
            Image img = botonesOpcion[i].GetComponent<Image>();
            if (img != null) img.color = ColorOpcion;

            if (etiquetasOpcion != null && i < etiquetasOpcion.Length && etiquetasOpcion[i] != null)
            {
                etiquetasOpcion[i].text = Letra(i) + ")  " + p.opciones[i];
                etiquetasOpcion[i].color = Color.white;
            }
        }

        if (botonAccion != null) botonAccion.gameObject.SetActive(false);
        if (botonRepasar != null) botonRepasar.gameObject.SetActive(false);
        if (textoResultado != null) textoResultado.gameObject.SetActive(false);
    }

    private void Responder(int opcion)
    {
        if (respondida || enResultados) return;

        respondida = true;
        Pregunta p = preguntas[indicePregunta];
        bool acierto = (opcion == p.correcta);

        if (acierto) aciertos++;

        for (int i = 0; i < botonesOpcion.Length; i++)
        {
            if (botonesOpcion[i] != null) botonesOpcion[i].interactable = false;
        }

        Image imgCorrecta = botonesOpcion[p.correcta] != null ? botonesOpcion[p.correcta].GetComponent<Image>() : null;
        if (imgCorrecta != null) imgCorrecta.color = ColorCorrecta;

        if (!acierto && opcion < botonesOpcion.Length && botonesOpcion[opcion] != null)
        {
            Image imgMal = botonesOpcion[opcion].GetComponent<Image>();
            if (imgMal != null) imgMal.color = ColorIncorrecta;
        }

        if (textoRetroalimentacion != null)
        {
            textoRetroalimentacion.color = acierto ? ColorTextoBien : ColorTextoMal;
            textoRetroalimentacion.text = acierto
                ? "Muy bien, respuesta correcta."
                : "Incorrecto. La respuesta correcta era: " + p.opciones[p.correcta];
        }

        ActualizarProgreso();

        temaParaRepasar = p.tema;
        if (botonRepasar != null) botonRepasar.gameObject.SetActive(!acierto);

        bool esUltima = indicePregunta >= preguntas.Length - 1;
        if (etiquetaAccion != null) etiquetaAccion.text = esUltima ? "Ver resultado" : "Siguiente pregunta";
        if (botonAccion != null) botonAccion.gameObject.SetActive(true);

        if (sonidoClic != null) sonidoClic.Play();
    }

    private void Accion()
    {
        if (enResultados)
        {
            Reiniciar();
            return;
        }

        if (indicePregunta < preguntas.Length - 1)
        {
            MostrarPregunta(indicePregunta + 1);
            return;
        }

        MostrarResultado();
    }

    private void MostrarResultado()
    {
        enResultados = true;

        if (textoPregunta != null) textoPregunta.gameObject.SetActive(false);
        if (textoRetroalimentacion != null) textoRetroalimentacion.text = "";
        if (botonRepasar != null) botonRepasar.gameObject.SetActive(false);

        for (int i = 0; i < botonesOpcion.Length; i++)
        {
            if (botonesOpcion[i] != null) botonesOpcion[i].gameObject.SetActive(false);
        }

        if (textoProgreso != null) textoProgreso.text = "RESULTADO";

        string mensaje;
        if (aciertos == preguntas.Length)
        {
            mensaje = "Perfecto, acertaste todas.";
        }
        else if (aciertos >= preguntas.Length - 1)
        {
            mensaje = "Muy bien, casi todas.";
        }
        else
        {
            mensaje = "Sigue practicando: repasa los temas y vuelve a intentarlo.";
        }

        if (textoResultado != null)
        {
            textoResultado.gameObject.SetActive(true);
            textoResultado.text = "Acertaste " + aciertos + " de " + preguntas.Length + "\n\n" + mensaje;
        }

        if (etiquetaAccion != null) etiquetaAccion.text = "Volver a intentar";
        if (botonAccion != null) botonAccion.gameObject.SetActive(true);
    }

    private void Repasar()
    {
        Cerrar();
        if (controladorContenido != null)
        {
            controladorContenido.MostrarTema(temaParaRepasar);
        }
    }

    private void ActualizarProgreso()
    {
        if (textoProgreso != null)
        {
            textoProgreso.text = "Pregunta " + (indicePregunta + 1) + " de " + preguntas.Length + "   |   Aciertos: " + aciertos;
        }
    }

    private static string Letra(int indice)
    {
        return ((char)('A' + indice)).ToString();
    }
}
