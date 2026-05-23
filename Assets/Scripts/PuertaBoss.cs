using UnityEngine;

public class PuertaBoss : MonoBehaviour
{
    [Header("Interacción con el jugador")]
    [TextArea(2, 4)]
    public string mensajeMisterioso = "Qué raro se siente... como que esta puerta no existe.";

    [Header("Sonido")]
    public AudioClip sonidoAbrir; // <--- Aquí arrastrarás el sonido desde Unity
    [Range(0f, 1f)] public float volumenAbrir = 1f; // <--- AÑADIDO: Control de volumen

    private bool jugadorCerca = false;

    void Update()
    {
        // Si el jugador está frente a la puerta y pulsa la 'E'
        if (jugadorCerca && Input.GetKeyDown(KeyCode.E))
        {
            GestorMensajes gestor = FindFirstObjectByType<GestorMensajes>();
            if (gestor != null)
            {
                // Mostramos el mensaje (lo que congelará el juego mágicamente)
                gestor.ShowMessage(mensajeMisterioso);
            }
        }
    }

    // Función pública que llamará el Boss al morir (¡ESTO NO LO TOCAMOS!)
    public void AbrirPuerta()
    {
        Debug.Log("¡El Boss ha muerto! La puerta se abre.");
        
        // Reproducimos el sonido justo antes de que la puerta desaparezca (AHORA EN 2D ESTÉREO)
        if (sonidoAbrir != null && Camera.main != null)
        {
            Camera.main.GetComponent<AudioSource>().PlayOneShot(sonidoAbrir, volumenAbrir);
        }
        
        // Desactivamos el objeto por completo para que desaparezca y puedas pasar
        gameObject.SetActive(false); 
    }

    // Detectamos si el jugador entra en la zona de la puerta
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            jugadorCerca = true;
        }
    }

    // Detectamos si el jugador se aleja
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            jugadorCerca = false;
        }
    }
}