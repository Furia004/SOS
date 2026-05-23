using UnityEngine;

public class AvisoFlotante : MonoBehaviour
{
    [Header("Texto Flotante")]
    [Tooltip("Arrastra aquí el objeto de texto que has colocado encima de este elemento")]
    public GameObject textoFlotante;

    private void Start()
    {
        // Nos aseguramos de que el aviso esté invisible al empezar el juego
        if (textoFlotante != null)
        {
            textoFlotante.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Si el jugador entra en el área del objeto, enciende el texto flotante
        if (collision.CompareTag("Player") && textoFlotante != null)
        {
            textoFlotante.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        // Si el jugador se aleja, vuelve a apagar el texto
        if (collision.CompareTag("Player") && textoFlotante != null)
        {
            textoFlotante.SetActive(false);
        }
    }
}