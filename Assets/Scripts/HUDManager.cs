using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUDManager : MonoBehaviour
{
    public EstadisticasJugador stats;

    [Header("UI Objects (Para encender/apagar)")]
    public GameObject objetoBarraVida;
    public GameObject objetoBarraCordura; // Este es el objeto padre que enciendes/apagas
    public GameObject objetoTextoFrascos;

    [Header("Componentes (Para los datos)")]
    public Slider sliderVida;
    public TextMeshProUGUI textoCordura; // ¡CAMBIADO! Ahora es un texto, no un Slider
    public TextMeshProUGUI textoFrascos;

    void Update()
    {
        // Añadimos esta línea de seguridad por si acaso
        if (stats == null) return; 

        // Ahora usa las variables en inglés de tu script EstadisticasJugador
        if (objetoBarraVida.activeSelf && sliderVida != null)
            sliderVida.value = stats.currentHealth / stats.maxHealth;
        
        // ¡CAMBIADO! Ahora actualiza el número de texto directamente
        if (objetoBarraCordura.activeSelf && textoCordura != null)
            textoCordura.text = stats.currentSanity.ToString();

        if (objetoTextoFrascos.activeSelf && textoFrascos != null)
            textoFrascos.text = "" + stats.currentFlasks;
    }

    public void ActivarVidaYFrascos()
    {
        objetoBarraVida.SetActive(true);
        objetoTextoFrascos.SetActive(true);
    }

    public void ActivarCordura()
    {
        objetoBarraCordura.SetActive(true);
    }
}