using UnityEngine;
using TMPro;

public class ControladorContenido : MonoBehaviour
{
    public TextMeshProUGUI textoUI;
    private int indiceTema = 0;

    private string[] temas = new string[]
    {
        "<b>Ap Chagi (Patada Frontal)</b>\n\nEs una de las técnicas fundamentales del Taekwondo. Consiste en elevar la rodilla y extender la pierna rápidamente impactando con el metatarso del pie.\n\n<b>Reglamento:</b>\n• Permitida al tronco (1 punto) y a la cabeza (3 puntos).\n• Debe realizarse con la parte del pie adecuada para ser puntuada.",
        
        "<b>Dollyo Chagi (Patada Circular)</b>\n\nEs la patada más ejecutada en combate de Taekwondo. Se gira la cadera y se efectúa un impacto con el empeine hacia el costado del peto o casco.\n\n<b>Reglamento:</b>\n• Impacto directo al protector de tronco o casco.\n• Las patadas con giro añaden puntos extra en competición oficial.",
        
        "<b>Área de Combate y Puntuación</b>\n\nEl tapiz oficial mide 8x8 metros en un área octogonal o cuadrada.\n\n<b>Puntuación oficial:</b>\n• Puñetazo al peto: 1 Punto\n• Patada directa al peto: 2 Puntos\n• Patada a la cabeza: 3 Puntos\n• Patada con giro al peto: 4 Puntos\n• Patada con giro a la cabeza: 5 Puntos"
    };

    void Start()
    {
        MostrarTemaActual();
    }

    public void SiguienteTema()
    {
        indiceTema = (indiceTema + 1) % temas.Length;
        MostrarTemaActual();
    }

    // Muestra el tema anterior (y da la vuelta al llegar al primero).
    public void TemaAnterior()
    {
        if (temas == null || temas.Length == 0)
        {
            return;
        }

        indiceTema = (indiceTema - 1 + temas.Length) % temas.Length;
        MostrarTemaActual();
    }

    // Muestra un tema concreto por su posicion (0, 1, 2...).
    // Lo usa el cuestionario en el boton "Repasar tecnica".
    public void MostrarTema(int indice)
    {
        if (temas == null || temas.Length == 0)
        {
            return;
        }

        indiceTema = Mathf.Clamp(indice, 0, temas.Length - 1);
        MostrarTemaActual();
    }

    private void MostrarTemaActual()
    {
        if (textoUI != null)
        {
            textoUI.text = temas[indiceTema];
        }
    }
}