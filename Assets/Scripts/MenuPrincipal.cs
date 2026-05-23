using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    [Header("Configuración de Escenas")]
    [Tooltip("Escribe el nombre EXACTO de la escena de tu nivel de juego")]
    public string nombreEscenaJuego = "SampleScene";

    public void JugarFacil()
    {
        ConfigJuego.dificultad = "Facil";
        EmpezarJuego();
    }

    public void JugarNormal()
    {
        ConfigJuego.dificultad = "Normal";
        EmpezarJuego();
    }

    public void JugarDificil()
    {
        ConfigJuego.dificultad = "Dificil";
        EmpezarJuego();
    }

    public void JugarInsanidad()
    {
        ConfigJuego.dificultad = "Insanidad";
        EmpezarJuego();
    }

    private void EmpezarJuego()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nombreEscenaJuego);
    }

    public void SalirJuego()
    {
        Debug.Log("Don Quijote ha cerrado el juego.");
        Application.Quit();
    }
}