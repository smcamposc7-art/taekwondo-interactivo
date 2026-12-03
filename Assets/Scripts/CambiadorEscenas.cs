using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CambiadorEscenas : MonoBehaviour
{
    public float retrasoCambio = 0.15f;

    public void CargarMenuPrincipal()
    {
        StartCoroutine(CargarConRetraso("MenuPrincipal"));
    }

    public void CargarPantallaInicio()
    {
        StartCoroutine(CargarConRetraso("PantallaInicio"));
    }

    public void CargarContenido()
    {
        StartCoroutine(CargarConRetraso("Contenido"));
    }

    private IEnumerator CargarConRetraso(string nombreEscena)
    {
        yield return new WaitForSeconds(retrasoCambio);
        SceneManager.LoadScene(nombreEscena);
    }
}