using UnityEngine;

public class LlaveFinal : MonoBehaviour
{
    // Variable global que recordará si tenemos la llave del jefe
    public static bool tieneLlaveFinal = false;

    [Header("Texto de Victoria")]
    [TextArea(2, 4)]
    public string mensajeAlRecoger = "¡Has obtenido la Llave del Destino! La gran puerta al final del pasillo ahora puede abrirse.";

    [Header("Sonido (2D)")] 
    public AudioClip sonidoLlave;
    [Range(0f, 1f)] public float volumenLlave = 1f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            tieneLlaveFinal = true;
            
            // REPRODUCCIÓN 2D
            if (sonidoLlave != null && Camera.main != null)
            {
                Camera.main.GetComponent<AudioSource>().PlayOneShot(sonidoLlave, volumenLlave);
            }

            // Mostramos el mensaje en la pantalla del jugador
            GestorMensajes gestor = FindFirstObjectByType<GestorMensajes>();
            if (gestor != null)
            {
                gestor.ShowMessage(mensajeAlRecoger);
            }

            Debug.Log("¡Llave final recogida! El camino al desenlace está listo.");
            
            // Hacemos que la llave desaparezca del suelo
            gameObject.SetActive(false);
        }
    }
}