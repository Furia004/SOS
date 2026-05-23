using UnityEngine;
using TMPro;
using System.Collections;

public class GestorMensajes : MonoBehaviour
{
    // --- CANDADO ABSOLUTO PARA EL RESTO DE SCRIPTS ---
    public static bool leyendoMensaje = false; 

    [Header("UI del Gestor")]
    public GameObject messagePanel;
    public TextMeshProUGUI tutorialText;
    public float typingSpeed = 0.05f; 

    private bool isMessageActive = false;
    private bool isTyping = false; 
    private string fullText;
    
    // Variable para guardar en qué momento cerramos el último mensaje
    private float tiempoUltimoCierre = 0f;

    void Update()
    {
        if (isMessageActive && !isTyping && Input.GetKeyDown(KeyCode.E))
        {
            // 1. Apagamos el panel
            messagePanel.SetActive(false);
            isMessageActive = false;
            
            leyendoMensaje = false; // <-- ABRIMOS EL CANDADO
            
            // 2. ¡DESCONGELAMOS EL JUEGO!
            Time.timeScale = 1f; 
            
            // 3. Registramos la hora exacta (real) a la que hemos cerrado el mensaje
            tiempoUltimoCierre = Time.realtimeSinceStartup;
        }
    }

    public void ShowMessage(string content)
    {
        // Si hace menos de 0.2 segundos que cerramos un mensaje, lo ignoramos.
        // Esto evita el bucle infinito al pulsar la E.
        if (Time.realtimeSinceStartup - tiempoUltimoCierre < 0.2f) return;

        leyendoMensaje = true; // <-- CERRAMOS EL CANDADO
        fullText = content;
        messagePanel.SetActive(true);
        isMessageActive = true;
        
        // ¡CONGELAMOS EL JUEGO!
        Time.timeScale = 0f; 
        
        StopAllCoroutines();
        StartCoroutine(TypewriterEffect());
    }

    IEnumerator TypewriterEffect()
    {
        isTyping = true; 
        tutorialText.text = "";
        
        foreach (char letter in fullText.ToCharArray())
        {
            tutorialText.text += letter;
            yield return new WaitForSecondsRealtime(typingSpeed);
        }
        
        isTyping = false; 
    }
}